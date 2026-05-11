import * as signalR from "@microsoft/signalr"

import { getApiBaseUrl } from "@/lib/config"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { notifySuccess } from "@/lib/notify"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { useRealtimeClientStore } from "@/hooks/realtime/client-state"

import { unwrapGuid } from "./ids"

let connection: signalR.HubConnection | null = null
let connectGeneration = 0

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

export function connectRealtime(accessToken: string) {
  if (typeof window === "undefined") return
  const token = accessToken.trim()
  if (!token) return

  disconnectRealtime()

  const myGen = connectGeneration

  const base = getApiBaseUrl().replace(/\/+$/, "")
  const url = `${base}/hubs/socketConnect`

  const next = new signalR.HubConnectionBuilder()
    .withUrl(url, {
      accessTokenFactory: () => token,
      transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.ServerSentEvents,
    })
    .configureLogging(createNegotiationAwareLogger())
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .build()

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

  connection = next
  void next
    .start()
    .then(() => {
      if (myGen !== connectGeneration) {
        void next.stop().catch(() => { })
      }
    })
    .catch((err: unknown) => {
      if (myGen !== connectGeneration) return
      const msg = err instanceof Error ? err.message : String(err)
      if (msg.includes("stopped during negotiation")) return
      console.error("[SignalR]", err)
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
}

export function disconnectRealtime() {
  connectGeneration += 1
  useRealtimeClientStore.getState().setClientId(null)
  if (!connection) return
  const c = connection
  connection = null
  void c.stop().catch(() => { })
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
