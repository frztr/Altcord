import { create } from "zustand"
import { createJSONStorage, persist } from "zustand/middleware"

type NavState = {
  mainView: "chat" | "friends"
  selectedServerId: string | null
  selectedChannelId: string | null
  selectedChannelKind: "text" | "voice" | null
  selectedDmChatId: string | null
  menuValue: string
  setMainView: (view: "chat" | "friends") => void
  setSelectedServerId: (id: string | null) => void
  setSelectedChannel: (
    id: string | null,
    kind: "text" | "voice" | null,
  ) => void
  setSelectedDmChat: (chatId: string | null) => void
  setMenuValue: (value: string) => void
  resetMenuValue: () => void
  resetNavigation: () => void
}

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
