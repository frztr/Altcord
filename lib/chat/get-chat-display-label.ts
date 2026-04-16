import type { SimpleChatDto } from "@/lib/api/dto"
import { getLocalGroupTitle } from "@/lib/chat/local-group-titles"

export function getChatDisplayLabel(chat: SimpleChatDto, selfUserId: string): string {
  const normalizedSelfUserId = selfUserId.trim().toLowerCase()
  const chatType = (chat.chatType ?? "").trim().toLowerCase()
  const groupTitle = chat.title?.trim()

  if (chatType === "group") {
    const names = chat.users
      .filter((u) => u.id.trim().toLowerCase() !== normalizedSelfUserId)
      .map((u) => u.name.trim())
      .filter(Boolean)
      .slice(0, 4)
      .join(", ")
    return names || groupTitle || getLocalGroupTitle(chat.chatId) || `${chat.chatId.slice(0, 8)}`
  }

  const names = chat.users
    .filter((u) => u.id.trim().toLowerCase() !== normalizedSelfUserId)
    .map((u) => u.name)
    .join(", ")

  return names || chat.chatId.slice(0, 8)
}
