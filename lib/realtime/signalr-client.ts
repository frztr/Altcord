import * as signalR from "@microsoft/signalr"

import { getApiBaseUrl } from "@/lib/config"
import { fetchServerInfo } from "@/lib/api/servers"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { notifySuccess } from "@/lib/notify"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { useRealtimeClientStore } from "@/hooks/realtime/client-state"

import { unwrapGuid } from "./ids"

let connection: signalR.HubConnection | null = null
let connectGeneration = 0
let activeAccessToken: string | null = null
let reconnectTimer: ReturnType<typeof setTimeout> | null = null
let reconnectAttempts = 0

const MAX_RECONNECT_ATTEMPTS = 12

function clearReconnectTimer() {
  if (reconnectTimer) {
    clearTimeout(reconnectTimer)
    reconnectTimer = null
  }
}

function reconnectDelayMs(attempt: number) {
  return Math.min(30_000, 500 * 2 ** Math.min(attempt, 6))
}

function scheduleRealtimeReconnect(reason: string) {
  clearReconnectTimer()
  const token = activeAccessToken
  if (!token) return
  reconnectAttempts += 1
  if (reconnectAttempts > MAX_RECONNECT_ATTEMPTS) {
    console.error("[SignalR] reconnect attempts exhausted", reason)
    return
  }
  const delay = reconnectDelayMs(reconnectAttempts)
  reconnectTimer = setTimeout(() => {
    reconnectTimer = null
    if (!activeAccessToken) return
    startHubConnection(activeAccessToken, connectGeneration)
  }, delay)
}

function createNegotiationAwareLogger(): signalR.ILogger {
  return {
    log(level, message) {
      if (message.includes("stopped during negotiation")) return
      if (message.includes("Failed to start") && message.includes("negotiation")) return
      if (level >= signalR.LogLevel.Error) console.error(message)
      else if (level >= signalR.LogLevel.Warning) console.warn(message)
    }
  }
}

const chatMessageListeners = new Set<(payload: unknown) => void>()

export function subscribeChatMessageCreated(handler: (payload: unknown) => void): () => void {
  chatMessageListeners.add(handler)
  return () => {
    chatMessageListeners.delete(handler)
  }
}

function emitChatMessageCreated(payload: unknown) {
  for (const cb of chatMessageListeners) {
    try {
      cb(payload)
    } catch {
      console.error("Error in chat message created listener")
    }
  }
}

function refreshFriendsAndWorkspace() {
  void refreshUserWorkspace().catch(() => { })
}

function socketChannelTypeToKind(channelType: string): "text" | "voice" {
  const t = channelType.toLowerCase()
  if (t.includes("voice")) return "voice"
  return "text"
}

function readServerDeletedPayload(raw: unknown): string | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>
  return unwrapGuid(o.serverId ?? o.ServerId)
}

function readUserDisplayName(raw: unknown): string | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>
  const candidate = o.userName ?? o.UserName ?? o.name ?? o.Name ?? o.fromUserName ?? o.FromUserName
  if (typeof candidate === "string" && candidate.trim().length > 0) return candidate.trim()
  return null
}

function readChannelCreatedPayload(raw: unknown): {
  serverId: string
  id: string
  name: string
  kind: "text" | "voice"
} | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>
  const id = unwrapGuid(o.id ?? o.Id)
  const serverId = unwrapGuid(o.serverId ?? o.ServerId)
  const name =
    typeof o.name === "string"
      ? o.name
      : typeof o.Name === "string"
        ? o.Name
        : ""
  const channelType =
    typeof o.channelType === "string"
      ? o.channelType
      : typeof o.ChannelType === "string"
        ? o.ChannelType
        : "textchannel"
  if (!id || !serverId) return null
  return {
    serverId,
    id,
    name: name || "channel",
    kind: socketChannelTypeToKind(channelType),
  }
}

function readChannelDeletedPayload(raw: unknown): { serverId: string; channelId: string } | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>
  const serverId = unwrapGuid(o.serverId ?? o.ServerId)
  const channelId = unwrapGuid(o.channelId ?? o.ChannelId)
  if (!serverId || !channelId) return null
  return { serverId, channelId }
}

function readVoiceMemberPayload(raw: unknown): { voiceChatId: string } | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>
  const voiceChatId = unwrapGuid(o.voiceChatId ?? o.VoiceChatId)
  if (!voiceChatId) return null
  return { voiceChatId }
}

function refreshVoicePresenceFromSocket(payload: unknown) {
  const parsed = readVoiceMemberPayload(payload)
  const serverId = useNavStore.getState().selectedServerId
  if (!serverId) return

  if (parsed) {
    const channels = useWorkspaceStore.getState().channelsByServerId[serverId] ?? []
    const voiceChatKey = parsed.voiceChatId.trim().toLowerCase()
    const isKnownVoiceChannel = channels.some(
      (ch) => ch.kind === "voice" && ch.id.trim().toLowerCase() === voiceChatKey,
    )
    if (!isKnownVoiceChannel) return
  }

  void fetchServerInfo(serverId)
    .then((info) => {
      useWorkspaceStore
        .getState()
        .setServerMembers(serverId, info.members ?? [], info.voiceClientsByChannelId ?? {})
    })
    .catch(() => {})
}

function wireHubHandlers(next: signalR.HubConnection) {
  next.on("chat.message.created", (payload: unknown) => {
    emitChatMessageCreated(payload)
  })

  next.on("client.registered", (id: string) => {
    useRealtimeClientStore.getState().setClientId(id)
  })

  const friendRefresh = () => refreshFriendsAndWorkspace()
  next.on("friends.request.received", friendRefresh)
  next.on("friends.request.accepted", (payload: unknown) => {
    friendRefresh()
    const who = readUserDisplayName(payload)
    notifySuccess(
      who ? `${who} принял(а) вашу заявку в друзья` : "Вашу заявку в друзья приняли",
      "Дружба",
    )
  })
  next.on("friends.request.declined", friendRefresh)
  next.on("friends.request.cancelled", friendRefresh)
  next.on("friends.request.canceled", friendRefresh)

  next.on("server.deleted", (payload: unknown) => {
    const serverId = readServerDeletedPayload(payload)
    if (!serverId) return
    useWorkspaceStore.getState().removeServer(serverId)
    const nav = useNavStore.getState()
    if (nav.selectedServerId === serverId) {
      useNavStore.setState({
        selectedServerId: null,
        selectedChannelId: null,
        selectedChannelKind: null,
      })
    }
  })

  next.on("channel.created", (payload: unknown) => {
    const parsed = readChannelCreatedPayload(payload)
    if (!parsed) return
    useWorkspaceStore.getState().addChannel(parsed.serverId, {
      id: parsed.id,
      name: parsed.name,
      kind: parsed.kind,
    })
  })

  next.on("channel.deleted", (payload: unknown) => {
    const parsed = readChannelDeletedPayload(payload)
    if (!parsed) return
    useWorkspaceStore.getState().removeChannel(parsed.serverId, parsed.channelId)
    const nav = useNavStore.getState()
    if (
      nav.selectedServerId === parsed.serverId &&
      nav.selectedChannelId === parsed.channelId
    ) {
      useNavStore.setState({
        selectedChannelId: null,
        selectedChannelKind: null,
      })
    }
  })

  next.on("server.member.joined", () => {
    refreshFriendsAndWorkspace()
  })

  next.on("chat.message.deleted", (payload: unknown) => {
    emitChatMessageDeleted(payload)
  })

  next.on("server.member.left", () => {
    refreshFriendsAndWorkspace()
  })

  next.on("group.created", () => {
    refreshFriendsAndWorkspace()
  })

  const onVoiceMemberChange = (payload: unknown) => {
    refreshVoicePresenceFromSocket(payload)
  }
  next.on("voice.member.connected", onVoiceMemberChange)
  next.on("voice.member.disconnected", onVoiceMemberChange)
  next.on("voice.member.state", onVoiceMemberChange)
}

function startHubConnection(token: string, myGen: number) {
  const hub = connection
  if (!hub || myGen !== connectGeneration) return
  void hub
    .start()
    .then(() => {
      if (myGen !== connectGeneration) {
        void hub.stop().catch(() => {})
        return
      }
      reconnectAttempts = 0
    })
    .catch((err: unknown) => {
      if (myGen !== connectGeneration) return
      const msg = err instanceof Error ? err.message : String(err)
      if (msg.includes("stopped during negotiation")) return
      console.error("[SignalR] start failed", err)
      scheduleRealtimeReconnect("start-failed")
    })
}

export function ensureRealtimeConnected(accessToken: string) {
  if (typeof window === "undefined") return
  const token = accessToken.trim()
  if (!token) return
  if (
    connection &&
    (connection.state === signalR.HubConnectionState.Connected ||
      connection.state === signalR.HubConnectionState.Connecting ||
      connection.state === signalR.HubConnectionState.Reconnecting)
  ) {
    return
  }
  connectRealtime(token)
}

export function connectRealtime(accessToken: string) {
  if (typeof window === "undefined") return
  const token = accessToken.trim()
  if (!token) return

  disconnectRealtime()

  activeAccessToken = token
  reconnectAttempts = 0
  clearReconnectTimer()

  const myGen = connectGeneration

  const base = getApiBaseUrl().replace(/\/+$/, "")
  const url = `${base}/hubs/socketConnect`

  const next = new signalR.HubConnectionBuilder()
    .withUrl(url, {
      accessTokenFactory: () => token,
      transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.ServerSentEvents,
    })
    .configureLogging(createNegotiationAwareLogger())
    .withAutomaticReconnect([0, 2000, 5000, 10000, 20000])
    .build()

  wireHubHandlers(next)

  next.onreconnected(() => {
    if (myGen !== connectGeneration) return
    reconnectAttempts = 0
    refreshFriendsAndWorkspace()
  })

  next.onclose(() => {
    if (myGen !== connectGeneration) return
    useRealtimeClientStore.getState().setClientId(null)
    scheduleRealtimeReconnect("closed")
  })

  connection = next
  startHubConnection(token, myGen)
}

export function disconnectRealtime() {
  connectGeneration += 1
  activeAccessToken = null
  reconnectAttempts = 0
  clearReconnectTimer()
  useRealtimeClientStore.getState().setClientId(null)
  if (!connection) return
  const c = connection
  connection = null
  void c.stop().catch(() => {})
}

const chatMessageDeletedListeners = new Set<(payload: unknown) => void>()

export function subscribeChatMessageDeleted(handler: (payload: unknown) => void): () => void {
  chatMessageDeletedListeners.add(handler)
  return () => chatMessageDeletedListeners.delete(handler)
}

function emitChatMessageDeleted(payload: unknown) {
  for (const cb of chatMessageDeletedListeners) {
    try {
      cb(payload)
    } catch {
      console.error("Error in chat message deleted listener")
    }
  }
}
