import {
  mapChatMessageToServerItem,
  type ChatMessageJson,
  type ServerMessageHistoryItem,
} from "@/lib/api/messages"

import { unwrapGuid } from "./ids"

function readString(o: Record<string, unknown>, camel: string, pascal: string): string | null {
  const a = o[camel]
  const b = o[pascal]
  if (typeof a === "string") return a
  if (typeof b === "string") return b
  return null
}

function normalizeAttachments(
  raw: unknown,
): { type: "image" | "file" | "audio"; src: string; size: number }[] {
  if (!Array.isArray(raw)) return []
  const out: { type: "image" | "file" | "audio"; src: string; size: number }[] = []
  for (const a of raw) {
    if (!a || typeof a !== "object") continue
    const o = a as Record<string, unknown>
    const typeRaw = readString(o, "type", "Type") ?? "file"
    const src = readString(o, "src", "Src") ?? ""
    const sizeRaw = o.size ?? o.Size
    const size = typeof sizeRaw === "number" ? sizeRaw : Number(sizeRaw) || 0
    const type =
      typeRaw === "image" || typeRaw === "file" || typeRaw === "audio" ? typeRaw : "file"
    out.push({ type, src, size })
  }
  return out
}


export function mapChatMessageDeletedPayload(raw: unknown): { chatId: string; messageId: string } | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>

  const chatId = unwrapGuid(o.chatId ?? o.ChatId)
  const messageId = unwrapGuid(o.messageId ?? o.MessageId)
  
  if (!chatId || !messageId) return null
  return { chatId, messageId }
}

export function mapChatMessageCreatedPayload(raw: unknown): ServerMessageHistoryItem | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>

  const chatId = unwrapGuid(o.chatId ?? o.ChatId)
  const fromUserId = unwrapGuid(o.userId ?? o.UserId)
  const messageIdRaw = o.messageId ?? o.MessageId
  const messageId = typeof messageIdRaw === "string" ? messageIdRaw : null
  const kind = readString(o, "kind", "Kind") ?? "text"
  const text = readString(o, "text", "Text")
  const author = readString(o, "userName", "UserName")
    ?? readString(o, "author", "Author")
    ?? readString(o, "name", "Name")

  const dateRaw =
    o.dateTimeSent ??
    o.DateTimeSent ??
    o.dateTime ??
    o.DateTime ??
    o.sentAt ??
    o.SentAt
  let dateTimeSent: string | undefined
  if (typeof dateRaw === "string") {
    dateTimeSent = dateRaw
  } else if (dateRaw instanceof Date) {
    dateTimeSent = dateRaw.toISOString()
  }

  if (!chatId || !fromUserId || !messageId) return null

  const dto: ChatMessageJson = {
    id: messageId,
    fromUserId,
    kind,
    text: text ?? null,
    author,
    attachments: normalizeAttachments(o.attachments ?? o.Attachments),
  }
  if (dateTimeSent) {
    dto.dateTimeSent = dateTimeSent
  }

  return mapChatMessageToServerItem(dto)
}

export function extractChatIdFromMessageCreatedPayload(raw: unknown): string | null {
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>
  return unwrapGuid(o.chatId ?? o.ChatId)
}
