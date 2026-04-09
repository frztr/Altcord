import type { UiMessage } from "@/components/chat/message-list"
import type { ServerMessageHistoryItem } from "@/lib/api/messages"

export function formatTime(d: Date): string {
  return d.toLocaleTimeString(undefined, { hour: "2-digit", minute: "2-digit" })
}

const REPLY_META_PREFIX = "[reply-meta]"

function encodePart(value: string): string {
  return encodeURIComponent(value)
}

function decodePart(value: string): string {
  try {
    return decodeURIComponent(value)
  } catch {
    return value
  }
}

export function buildReplyPayload(
  reply: { id: string; author: string; text: string } | null,
  text: string,
): string {
  const clean = text.trim()
  if (!reply) return clean
  const preview = reply.text.slice(0, 140)
  const header = [
    REPLY_META_PREFIX,
    reply.id,
    encodePart(reply.author),
    encodePart(preview),
  ].join("|")
  return `${header}\n${clean}`.trim()
}

export function parseReplyPayload(text: string): {
  cleanText: string
  replyToId?: string
  replyToAuthor?: string
  replyToText?: string
} {
  if (!text.startsWith(REPLY_META_PREFIX)) return { cleanText: text }
  const [metaLine, ...restLines] = text.split("\n")
  const [prefix, replyToId, authorRaw = "", textRaw = ""] = metaLine.split("|")
  if (prefix !== REPLY_META_PREFIX || !replyToId) return { cleanText: text }
  return {
    cleanText: restLines.join("\n").trimStart(),
    replyToId,
    replyToAuthor: decodePart(authorRaw),
    replyToText: decodePart(textRaw),
  }
}

export function mapHistoryMessage(
  item: ServerMessageHistoryItem,
  authorOverride?: string,
  deletable = false,
): UiMessage {
  const parsed = parseReplyPayload(item.text)
  return {
    kind: item.kind,
    attachments: item.attachments ?? [],
    id: item.id,
    author: authorOverride ?? item.author ?? "user",
    text: parsed.cleanText,
    time: item.dateTimeSent ? formatTime(new Date(item.dateTimeSent)) : "",
    deletable,
    replyToId: parsed.replyToId,
    replyToAuthor: parsed.replyToAuthor,
    replyToText: parsed.replyToText,
  }
}
