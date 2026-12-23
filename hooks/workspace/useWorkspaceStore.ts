import { create } from "zustand"
import type { ChannelRow, WorkspaceState } from "@/app/custom/workspace-type"

const CHANNELS_LS_KEY = "altcord.channels.v1"

export type { ChannelRow, WorkspaceState } from "@/app/custom/workspace-type"

function readChannelsFromStorage(): Record<string, ChannelRow[]> {
  if (typeof window === "undefined") return {}
  try {
    const raw = localStorage.getItem(CHANNELS_LS_KEY)
    if (!raw) return {}
    const parsed = JSON.parse(raw) as unknown
    if (!parsed || typeof parsed !== "object") return {}
    return parsed as Record<string, ChannelRow[]>
  } catch {
    return {}
  }
}

function writeChannelsToStorage(map: Record<string, ChannelRow[]>) {
  if (typeof window === "undefined") return
  try {
    localStorage.setItem(CHANNELS_LS_KEY, JSON.stringify(map))
  } catch {
  }
}

function mergeChannelLists(
  a: ChannelRow[] | undefined,
  b: ChannelRow[] | undefined,
): ChannelRow[] {
  const byId = new Map<string, ChannelRow>()
  for (const c of [...(a ?? []), ...(b ?? [])]) {
    byId.set(c.id, c)
  }
  return [...byId.values()]
}

export const useWorkspaceStore = create<WorkspaceState>((set, get) => ({
  servers: [],
  friends: [],
  chats: [],
  incomingFriendRequests: [],
  outgoingFriendRequests: [],
  channelsByServerId: {},
  loadError: null,
  serverInfoById: {},

  setServerMembers: (serverId, members, voiceClientsByChannelId) =>
    set((s) => {
      const prev = s.serverInfoById[serverId]
      const fallbackName =
        s.servers.find((x) => x.id === serverId)?.name ?? prev?.name ?? "Server"
      const nextVoice =
        voiceClientsByChannelId !== undefined
          ? voiceClientsByChannelId
          : (prev?.voiceClientsByChannelId ?? {})
      return {
        serverInfoById: {
          ...s.serverInfoById,
          [serverId]: {
            id: serverId,
            name: fallbackName,
            members,
            voiceClientsByChannelId: nextVoice,
          },
        },
      }
    }),

  clearServerMembers: (serverId) =>
    set((s) => {
      const next = { ...s.serverInfoById }
      delete next[serverId]
      return { serverInfoById: next }
    }),

  hydrateFromUserInfo: (info) => {
    set({
      servers: info.servers ?? [],
      friends: info.friends ?? [],
      chats: info.chats ?? [],
    })
  },

  setFriendRequests: (dto) =>
    set({
      incomingFriendRequests: dto.incoming ?? [],
      outgoingFriendRequests: dto.outgoing ?? [],
    }),

  mergeStoredChannels: () => {
    const { servers, channelsByServerId } = get()
    const stored = readChannelsFromStorage()
    const serverIds = new Set(servers.map((s) => s.id))
    const merged: Record<string, ChannelRow[]> = { ...channelsByServerId }
    for (const sid of serverIds) {
      merged[sid] = mergeChannelLists(merged[sid], stored[sid])
    }
    set({ channelsByServerId: merged })
  },

  syncServerChannels: (serverId, channels) => {
    set((s) => {
      const nextMap = {
        ...s.channelsByServerId,
        [serverId]: mergeChannelLists(channels, s.channelsByServerId[serverId]),
      }
      writeChannelsToStorage(nextMap)
      return { channelsByServerId: nextMap }
    })
  },

  addServer: (server) =>
    set((s) => ({
      servers: [...s.servers.filter((x) => x.id !== server.id), server],
    })),

  removeServer: (serverId) => {
    const next = { ...get().channelsByServerId }
    delete next[serverId]
    const nextServerInfo = { ...get().serverInfoById }
    delete nextServerInfo[serverId]
    writeChannelsToStorage(next)
    set((s) => ({
      servers: s.servers.filter((x) => x.id !== serverId),
      channelsByServerId: next,
      serverInfoById: nextServerInfo,
    }))
  },

  addChannel: (serverId, channel) => {
    set((s) => {
      const prev = s.channelsByServerId[serverId] ?? []
      const nextMap = {
        ...s.channelsByServerId,
        [serverId]: mergeChannelLists(prev, [channel]),
      }
      writeChannelsToStorage(nextMap)
      return { channelsByServerId: nextMap }
    })
  },

  removeChannel: (serverId, channelId) => {
    set((s) => {
      const prev = s.channelsByServerId[serverId] ?? []
      const nextMap = {
        ...s.channelsByServerId,
        [serverId]: prev.filter((c) => c.id !== channelId),
      }
      writeChannelsToStorage(nextMap)
      return { channelsByServerId: nextMap }
    })
  },

  setLoadError: (message) => set({ loadError: message }),
  clearLoadError: () => set({ loadError: null }),

  reset: () =>
    set({
      servers: [],
      friends: [],
      chats: [],
      incomingFriendRequests: [],
      outgoingFriendRequests: [],
      channelsByServerId: {},
      loadError: null,
      serverInfoById: {},
    }),
}))
