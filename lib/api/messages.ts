import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import { isAudioAttachmentUrl } from "@/lib/chat/attachment-utils"

export type ServerMessageHistoryItem = {
  id: string
  fromUserId: string
  author?: string
  text: string
  dateTimeSent?: string
  kind: "text" | "image" | "file" | "audio"
  attachments?: MessageAttachment[]
}

export type ChatMessageJson = {
  id: string
  fromUserId: string
  dateTimeSent?: string
  kind: string
  text: string | null
  author?: string | null
  userName?: string | null
  fromUserName?: string | null
  attachments: { type: "image" | "file" | "audio"; src: string; size: number }[]
}

export type MessageAttachment = {
  type: "image" | "file" | "audio"
  src: string
  size: number
}

const MINIO_FALLBACK_BASE =
  process.env.NEXT_PUBLIC_MINIO_PUBLIC_BASE_URL?.trim() || "http://localhost:9000/attachments"
const FILE_ONLY_PLACEHOLDER = "\u200B"

function normalizeAttachmentSrc(src: string): string {
  const value = src.trim()
  if (!value) return value
  if (/^https?:\/\//i.test(value)) return value
  const key = value.replace(/^\/+/, "")
  return `${MINIO_FALLBACK_BASE.replace(/\/+$/, "")}/${key}`
}

function mapChatMessage(dto: ChatMessageJson): ServerMessageHistoryItem {
  const rawKind = dto.kind as string
  const text = (dto.text ?? "").replace(/\u200B/g, "")
  const attachments =
    dto.attachments?.map((a) => {
      const src = normalizeAttachmentSrc(a.src)
      const base = (a.type as "image" | "file" | "audio") || "file"
      const type =
        base === "file" && isAudioAttachmentUrl(src) ? ("audio" as const) : base
      return { type, src, size: a.size }
    }) ?? []

  let kind: ServerMessageHistoryItem["kind"] =
    rawKind === "text" || rawKind === "image" || rawKind === "file" || rawKind === "audio"
      ? rawKind
      : "text"
  if (kind === "file" && attachments.length > 0 && attachments.every((x) => x.type === "audio")) {
    kind = "audio"
  }

  return {
    kind,
    id: dto.id,
    fromUserId: dto.fromUserId,
    author: dto.author ?? dto.userName ?? dto.fromUserName ?? undefined,
    text,
    attachments,
    dateTimeSent: dto.dateTimeSent,
  }
}

export function mapChatMessageToServerItem(dto: ChatMessageJson): ServerMessageHistoryItem {
  return mapChatMessage(dto)
}

export type SendMessageOptions = {
  exactText?: boolean
}

export async function sendMessage(
  channelId: string,
  content: string,
  files: File[] = [],
  options?: SendMessageOptions,
): Promise<void> {
  const form = new FormData()
  form.append("chatId", channelId)
  const normalized = content.trim()
  let payload = normalized
  if (options?.exactText) {
    payload = content
  } else if (files.length > 0) {
    // Обход backend-валидации required text: отправляем невидимый символ.
    if (!normalized) payload = FILE_ONLY_PLACEHOLDER
  }

  form.append("text", payload)
  for (const file of files) {
    form.append("files", file)
  }

  const res = await apiRequest(endpoints.messages.send, {
    method: "POST",
    body: form,
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function fetchMessageHistory(
  chatId: string,
  limit = 50,
  skip = 0,
): Promise<ServerMessageHistoryItem[]> {
  const safeLimit = Math.min(Math.max(1, limit), 50)
  const q = new URLSearchParams({
    chatId,
    limit: String(safeLimit),
    skip: String(Math.max(0, skip)),
  })
  const res = await apiRequest(`${endpoints.messages.get}?${q.toString()}`, {
    method: "GET",
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  const payload = (await res.json()) as {
    messages: ChatMessageJson[]
    total: number
  }
  return (payload.messages ?? []).map(mapChatMessage)
}

export async function deleteMessage(messageId: string): Promise<void> {
  const res = await apiRequest(endpoints.messages.delete, {
    method: "POST",
    body: JSON.stringify({ messageId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}
