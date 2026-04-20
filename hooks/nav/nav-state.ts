import { create } from "zustand"
import { createJSONStorage, persist } from "zustand/middleware"
import type { NavState } from "@/app/custom/nav-store-type"

export type { NavState } from "@/app/custom/nav-store-type"

export const useNavStore = create<NavState>()(
  persist(
    (set) => ({
      mainView: "friends",
      selectedServerId: null,
      selectedChannelId: null,
      selectedChannelKind: null,
      selectedDmChatId: null,
      menuValue: "",

      setMainView: (view) => set({ mainView: view }),
      setSelectedServerId: (id) => {
        if (id === null) {
          set({
            mainView: "friends",
            selectedServerId: null,
            selectedChannelId: null,
            selectedChannelKind: null,
            selectedDmChatId: null,
          })
        } else {
          set({
            mainView: "chat",
            selectedServerId: id,
            selectedChannelId: null,
            selectedChannelKind: null,
            selectedDmChatId: null,
          })
        }
      },
      setSelectedChannel: (channelId, kind) =>
        set({
          mainView: "chat",
          selectedChannelId: channelId,
          selectedChannelKind: kind,
          selectedDmChatId: null,
        }),
      setSelectedDmChat: (chatId) => {
        if (chatId === null) {
          set({ mainView: "friends", selectedDmChatId: null })
          return
        }
        set({
          mainView: "chat",
          selectedDmChatId: chatId,
          selectedServerId: null,
          selectedChannelId: null,
          selectedChannelKind: null,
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
          menuValue: "",
        }),
    }),
    {
      name: "altcord.nav.v1",
      storage: createJSONStorage(() => localStorage),
      partialize: (state) => ({
        mainView: state.mainView,
        selectedServerId: state.selectedServerId,
        selectedChannelId: state.selectedChannelId,
        selectedChannelKind: state.selectedChannelKind,
        selectedDmChatId: state.selectedDmChatId,
      }),
    },
  ),
)
