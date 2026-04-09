import { create } from "zustand"
import { createJSONStorage, persist } from "zustand/middleware"

type NavState = {
  selectedServerId: string | null
  selectedChannelId: string | null
  selectedChannelKind: "text" | "voice" | null
  selectedDmChatId: string | null
  menuValue: string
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
      selectedServerId: null,
      selectedChannelId: null,
      selectedChannelKind: null,
      selectedDmChatId: null,
      menuValue: "",

      setSelectedServerId: (id) => {
        if (id === null) {
          set({
            selectedServerId: null,
            selectedChannelId: null,
            selectedChannelKind: null,
          })
        } else {
          set({
            selectedServerId: id,
            selectedChannelId: null,
            selectedChannelKind: null,
            selectedDmChatId: null,
          })
        }
      },
      setSelectedChannel: (channelId, kind) =>
        set({
          selectedChannelId: channelId,
          selectedChannelKind: kind,
          selectedDmChatId: null,
        }),
      setSelectedDmChat: (chatId) =>
        set({
          selectedDmChatId: chatId,
          selectedServerId: null,
          selectedChannelId: null,
          selectedChannelKind: null,
        }),
      setMenuValue: (value: string) => set({ menuValue: value }),
      resetMenuValue: () => set({ menuValue: "" }),
      resetNavigation: () =>
        set({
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
        selectedServerId: state.selectedServerId,
        selectedChannelId: state.selectedChannelId,
        selectedChannelKind: state.selectedChannelKind,
        selectedDmChatId: state.selectedDmChatId,
      }),
    },
  ),
)
