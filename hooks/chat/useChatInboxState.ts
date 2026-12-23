import { create } from "zustand"
import { createJSONStorage, persist } from "zustand/middleware"

type ChatPreview = {
  text: string
  sentAt: string
  fromSelf: boolean
  author?: string
}

type UseChatInboxState = {
  unreadByChatId: Record<string, number>
  lastReadAtByChatId: Record<string, string>
  previewByChatId: Record<string, ChatPreview>
  bumpUnread: (chatId: string) => void
  setPreview: (chatId: string, preview: ChatPreview) => void
  markRead: (chatId: string, readAt?: string) => void
}

function normalizeChatId(chatId: string): string {
  return chatId.trim().toLowerCase()
}

export const useChatInboxStore = create<UseChatInboxState>()(
  persist(
    (set) => ({
      unreadByChatId: {},
      lastReadAtByChatId: {},
      previewByChatId: {},
      bumpUnread: (chatId) => {
        const key = normalizeChatId(chatId)
        if (!key) return
        set((state) => ({
          unreadByChatId: {
            ...state.unreadByChatId,
            [key]: (state.unreadByChatId[key] ?? 0) + 1,
          },
        }))
      },
      setPreview: (chatId, preview) => {
        const key = normalizeChatId(chatId)
        if (!key) return
        set((state) => ({
          previewByChatId: {
            ...state.previewByChatId,
            [key]: preview,
          },
        }))
      },
      markRead: (chatId, readAt) => {
        const key = normalizeChatId(chatId)
        if (!key) return
        set((state) => ({
          unreadByChatId: {
            ...state.unreadByChatId,
            [key]: 0,
          },
          lastReadAtByChatId: {
            ...state.lastReadAtByChatId,
            [key]: readAt ?? new Date().toISOString(),
          },
        }))
      },
    }),
    {
      name: "altcord.chat-inbox.v1",
      storage: createJSONStorage(() => localStorage),
    },
  ),
)

