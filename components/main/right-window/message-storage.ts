import type { UiMessage } from "@/components/chat/message-list/MessageList/MessageList"

function messageStorageKey(channelId: string): string {
  return `altcord.messages.v1:${channelId}`
}

export function readStoredMessages(channelId: string): UiMessage[] {
  if (typeof window === "undefined") return []
  try {
    const raw = localStorage.getItem(messageStorageKey(channelId))
    if (!raw) return []
    const parsed = JSON.parse(raw) as unknown
    if (!Array.isArray(parsed)) return []
    return parsed as UiMessage[]
  } catch {
    return []
  }
}

export function clearStoredMessages(channelId: string) {
  if (typeof window === "undefined") return
  try {
    localStorage.removeItem(messageStorageKey(channelId))
  } catch {}
}

export function writeStoredMessages(channelId: string, messages: UiMessage[]) {
  if (typeof window === "undefined") return
  try {
    // храним только хвост чтобы localstorage не разрастался и быстрее читался при старте
    const MAX_STORED_MESSAGES = 200
    const compact = messages.slice(-MAX_STORED_MESSAGES)
    localStorage.setItem(messageStorageKey(channelId), JSON.stringify(compact))
  } catch {
  }
}
