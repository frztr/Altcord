import type { UiMessage } from "@/components/chat/message-list/MessageList/MessageList"
import type { ServerMessageHistoryItem } from "@/lib/api/messages"

export function formatTime(d: Date): string {
  const clock = d.toLocaleTimeString(undefined, { hour: "2-digit", minute: "2-digit" })
  const now = new Date()
  const messageDayStart = new Date(d.getFullYear(), d.getMonth(), d.getDate())
  const todayStart = new Date(now.getFullYear(), now.getMonth(), now.getDate())
  const diffDays = Math.round((todayStart.getTime() - messageDayStart.getTime()) / 86_400_000)

  if (diffDays <= 0) {
    return clock
  }
  if (diffDays === 1) {
    return `Вчера в ${clock}`
  }
  const day = String(d.getDate()).padStart(2, "0")
  const month = String(d.getMonth() + 1).padStart(2, "0")
  const year = d.getFullYear()
  const date = `${day}.${month}.${year}`
  return `${date} ${clock}`
}

function normalizeIsoDateForParsing(value: string): string {
  const trimmed = value.trim()
  if (!trimmed) return trimmed

  return trimmed.replace(/\.(\d{3})\d+(?=Z|[+-]\d{2}:?\d{2}$|$)/, ".$1")
}

export function formatServerTime(raw: string | null | undefined): string {
  if (typeof raw !== "string" || raw.trim().length === 0) return ""
  const parsed = Date.parse(normalizeIsoDateForParsing(raw))
  if (Number.isNaN(parsed)) return ""
  return formatTime(new Date(parsed))
}

const REPLY_META_PREFIX = "[reply-meta]"
const FORWARDED_META_PREFIX = "[forwarded-meta]"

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

export function buildForwardPayload(text: string): string {
  const clean = text.trim()
  return `${FORWARDED_META_PREFIX}\n${clean}`.trim()
}

export function buildForwardPayloadWithAuthor(fromAuthor: string, text: string): string {
  const clean = text.trim()
  const header = [FORWARDED_META_PREFIX, encodePart(fromAuthor)].join("|")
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

export function parseMessagePayload(text: string): {
  cleanText: string
  forwarded: boolean
  forwardedFromAuthor?: string
  replyToId?: string
  replyToAuthor?: string
  replyToText?: string
} {
  const trimmed = text.trimStart()
  const lines = trimmed.split("\n")
  const firstLine = lines[0] ?? ""
  let forwarded = false
  let forwardedFromAuthor: string | undefined
  let withoutForwardMeta = text

  if (firstLine.startsWith(FORWARDED_META_PREFIX)) {
    const [prefix, authorRaw = ""] = firstLine.split("|")
    if (prefix === FORWARDED_META_PREFIX) {
      forwarded = true
      forwardedFromAuthor = authorRaw ? decodePart(authorRaw) : undefined
      withoutForwardMeta = lines.slice(1).join("\n").trimStart()
    }
  }

  const replyParsed = parseReplyPayload(withoutForwardMeta)
  return {
    cleanText: replyParsed.cleanText,
    forwarded,
    forwardedFromAuthor,
    replyToId: replyParsed.replyToId,
    replyToAuthor: replyParsed.replyToAuthor,
    replyToText: replyParsed.replyToText,
  }
}

export function mapHistoryMessage(
  item: ServerMessageHistoryItem,
  authorOverride?: string,
): UiMessage {
  const parsed = parseMessagePayload(item.text)
  const fromName = (authorOverride ?? item.author)?.trim()
  const idTail = item.fromUserId.replace(/-/g, "").slice(0, 8)
  return {
    fromUserId: item.fromUserId,
    kind: item.kind,
    attachments: item.attachments ?? [],
    id: item.id,
    author: fromName || idTail || "…",
    text: parsed.cleanText,
    time: formatServerTime(item.dateTimeSent),
    sentAt: item.dateTimeSent ?? undefined,
    forwarded: parsed.forwarded,
    forwardedFromAuthor: parsed.forwardedFromAuthor,
    replyToId: parsed.replyToId,
    replyToAuthor: parsed.replyToAuthor,
    replyToText: parsed.replyToText,
  }
}
