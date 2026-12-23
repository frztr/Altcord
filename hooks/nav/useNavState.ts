import { create } from "zustand"
import { createJSONStorage, persist } from "zustand/middleware"

import type { LastHomeNavSnapshot, NavState } from "@/app/custom/nav-store-type"

export type { NavState } from "@/app/custom/nav-store-type"

const defaultLastHomeState: LastHomeNavSnapshot = {
  mainView: "friends",
  dmChatId: null,
}

function rememberServerChannel(
  map: NavState["lastChannelByServerId"],
  serverId: string,
  channelId: string,
  kind: "text" | "voice",
): NavState["lastChannelByServerId"] {
  return { ...map, [serverId]: { channelId, kind } }
}

export const useNavStore = create<NavState>()(
  persist(
    (set) => ({
      mainView: "friends",
      selectedServerId: null,
      selectedChannelId: null,
      selectedChannelKind: null,
      selectedDmChatId: null,
      lastChannelByServerId: {},
      lastHomeState: defaultLastHomeState,
      menuValue: "",

      setMainView: (view) =>
        set((state) => {
          const next = { mainView: view }
          if (state.selectedServerId === null) {
            return {
              ...next,
              lastHomeState: { mainView: view, dmChatId: state.selectedDmChatId },
            }
          }
          return next
        }),

      setSelectedServerId: (id) => {
        if (id === null) {
          set((state) => {
            const home = state.lastHomeState
            let map = { ...state.lastChannelByServerId }
            const prev = state.selectedServerId
            if (prev && state.selectedChannelId && state.selectedChannelKind) {
              map = rememberServerChannel(map, prev, state.selectedChannelId, state.selectedChannelKind)
            }

            const dm = home.dmChatId?.trim() ?? null
            if (dm) {
              return {
                ...state,
                lastChannelByServerId: map,
                selectedServerId: null,
                selectedChannelId: null,
                selectedChannelKind: null,
                selectedDmChatId: dm,
                mainView: "chat",
              }
            }
            return {
              ...state,
              lastChannelByServerId: map,
              selectedServerId: null,
              selectedChannelId: null,
              selectedChannelKind: null,
              selectedDmChatId: null,
              mainView: home.mainView === "friends" ? "friends" : "chat",
            }
          })
          return
        }

        set((state) => {
          if (id === state.selectedServerId) {
            return state
          }
          let map = { ...state.lastChannelByServerId }
          const prevServer = state.selectedServerId
          if (prevServer && state.selectedChannelId && state.selectedChannelKind) {
            map = rememberServerChannel(map, prevServer, state.selectedChannelId, state.selectedChannelKind)
          }
          const saved = map[id]
          return {
            ...state,
            lastChannelByServerId: map,
            mainView: "chat",
            selectedServerId: id,
            selectedChannelId: saved?.channelId ?? null,
            selectedChannelKind: saved?.kind ?? null,
            selectedDmChatId: null,
          }
        })
      },

      setSelectedChannel: (channelId, kind) =>
        set((state) => {
          const serverId = state.selectedServerId
          const base = {
            mainView: "chat" as const,
            selectedChannelId: channelId,
            selectedChannelKind: kind,
            selectedDmChatId: null as string | null,
          }
          if (serverId && channelId && kind) {
            return {
              ...base,
              lastChannelByServerId: rememberServerChannel(
                state.lastChannelByServerId,
                serverId,
                channelId,
                kind,
              ),
            }
          }
          return base
        }),

      setSelectedDmChat: (chatId) => {
        if (chatId === null) {
          set((state) => {
            const patch = { mainView: "friends" as const, selectedDmChatId: null as string | null }
            if (state.selectedServerId === null) {
              return { ...patch, lastHomeState: { mainView: "friends", dmChatId: null } }
            }
            return patch
          })
          return
        }
        set((state) => {
          let map = { ...state.lastChannelByServerId }
          const prev = state.selectedServerId
          if (prev && state.selectedChannelId && state.selectedChannelKind) {
            map = rememberServerChannel(map, prev, state.selectedChannelId, state.selectedChannelKind)
          }
          return {
            ...state,
            lastChannelByServerId: map,
            mainView: "chat",
            selectedDmChatId: chatId,
            selectedServerId: null,
            selectedChannelId: null,
            selectedChannelKind: null,
            lastHomeState: { mainView: "chat", dmChatId: chatId },
          }
        })
      },

      setMenuValue: (value: string) => set({ menuValue: value }),
      resetMenuValue: () => set({ menuValue: "" }),
      resetNavigation: () =>
        set({
          mainView: "friends",
          selectedServerId: null,
          selectedChannelId: null,
          selectedChannelKind: null,
          selectedDmChatId: null,
          lastChannelByServerId: {},
          lastHomeState: defaultLastHomeState,
          menuValue: "",
        }),
    }),
    {
      name: "altcord.nav.v1",
      storage: createJSONStorage(() => localStorage),
      merge: (persisted, current) => {
        const p = persisted as Partial<NavState>
        return {
          ...current,
          ...p,
          lastChannelByServerId: { ...current.lastChannelByServerId, ...p.lastChannelByServerId },
          lastHomeState: p.lastHomeState ?? current.lastHomeState,
        }
      },
      partialize: (state) => ({
        mainView: state.mainView,
        selectedServerId: state.selectedServerId,
        selectedChannelId: state.selectedChannelId,
        selectedChannelKind: state.selectedChannelKind,
        selectedDmChatId: state.selectedDmChatId,
        lastChannelByServerId: state.lastChannelByServerId,
        lastHomeState: state.lastHomeState,
      }),
    },
  ),
)
