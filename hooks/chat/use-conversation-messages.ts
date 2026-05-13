import { useCallback, useEffect, useRef, useState } from "react"

import type { ReachTopMeta, UseConversationMessagesParams } from "@/app/custom/conversation-type"
import type { UiMessage } from "@/components/chat/message-list"
import { readStoredMessages, writeStoredMessages } from "@/components/main/right-window/message-storage"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useChatMessageCreated } from "@/hooks/realtime/use-chat-message-created"
import { useChatMessageDeleted } from "@/hooks/realtime/use-chat-message-deleted"
import { useChatInboxStore } from "@/hooks/chat/chat-inbox-state"
import { fetchMessageHistory, sendMessage } from "@/lib/api/messages"
import { useWorkspaceStore } from "../workspace/workspace-store"

import {
  formatTime,
  mapHistoryMessage,
  parseMessagePayload,
} from "@/hooks/chat/message-utils"
import { fileIsAudio, fileIsImage } from "@/lib/chat/attachment-utils"
import { notifyError } from "@/lib/notify"
import {
  extractChatIdFromMessageCreatedPayload,
  mapChatMessageCreatedPayload,
  mapChatMessageDeletedPayload,
} from "@/lib/realtime/map-chat-message-created"



import { randomUUID } from "@/lib/random-id"

export type { ReachTopMeta, UseConversationMessagesParams } from "@/app/custom/conversation-type"

const GUID_PATTERN =
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i

function normalizeDisplayName(name: string | null | undefined): string | null {
  if (typeof name !== "string") return null
  const trimmed = name.trim()
  if (!trimmed) return null
  if (GUID_PATTERN.test(trimmed)) return null
  return trimmed
}

export function useConversationMessages({ channelId, selfName }: UseConversationMessagesParams) {
  const HISTORY_PAGE_SIZE = 50

  const [messages, setMessages] = useState<UiMessage[]>(() =>
    readStoredMessages(channelId).slice(-HISTORY_PAGE_SIZE),
  )
  const [restoreScrollDelta, setRestoreScrollDelta] = useState<number | null>(null)
  const [autoScrollToBottom, setAutoScrollToBottom] = useState(true)
  const [sending, setSending] = useState(false)
  const [firstUnreadMessageId, setFirstUnreadMessageId] = useState<string | null>(null)

  const listContainerRef = useRef<HTMLDivElement | null>(null)
  const pendingTopMetaRef = useRef<ReachTopMeta | null>(null)
  const loadingOlderRef = useRef(false)
  const loadedFromServerRef = useRef(0)
  const hasMoreServerHistoryRef = useRef(true)
  const topLoadFailedRef = useRef(false)
  const baselineReadAtRef = useRef<string | null>(null)

  const buildUsersById = useCallback(() => {
    const ws = useWorkspaceStore.getState()
    const usersById = new Map<string, string>()
    const self = useAuthStore.getState().user

    const currentChat = ws.chats.find((c) => c.chatId === channelId)
    for (const user of currentChat?.users ?? []) {
      const safeName = normalizeDisplayName(user.name)
      if (safeName) usersById.set(user.id.trim().toLowerCase(), safeName)
    }

    const serverId = Object.entries(ws.channelsByServerId).find(([, channels]) =>
      channels.some((channel) => channel.id === channelId),
    )?.[0]
    if (self) {
      const safeSelfName = normalizeDisplayName(self.username ?? selfName)
      if (safeSelfName) {
        usersById.set(self.id.trim().toLowerCase(), safeSelfName)
      }
    }
    for (const friend of ws.friends ?? []) {
      const safeFriendName = normalizeDisplayName(friend.name)
      if (safeFriendName) usersById.set(friend.id.trim().toLowerCase(), safeFriendName)
    }
    if (!serverId) return usersById

    for (const member of ws.serverInfoById[serverId]?.members ?? []) {
      const safeMemberName = normalizeDisplayName(member.name)
      if (safeMemberName) usersById.set(member.id.trim().toLowerCase(), safeMemberName)
    }

    return usersById
  }, [channelId, selfName])

  const normalizeHistory = useCallback((history: Awaited<ReturnType<typeof fetchMessageHistory>>) => {
    const selfId = (useAuthStore.getState().user?.id ?? "").trim().toLowerCase()
    const usersById = buildUsersById()

    const mapped = history.map((item) => {
      const fromId = item.fromUserId.trim().toLowerCase()
      let author = usersById.get(fromId) ?? normalizeDisplayName(item.author) ?? undefined
      if (!author && fromId === selfId) author = selfName
      return mapHistoryMessage(item, author)
    })

    return mapped.slice().reverse()
  }, [buildUsersById, selfName])

  const handleRealtimeMessageDeleted = useCallback((payload: unknown) => {
    const parsed = mapChatMessageDeletedPayload(payload)
    if (!parsed) return
    if (parsed.chatId.toLowerCase() !== channelId.trim().toLowerCase()) return
    setAutoScrollToBottom(false)
    setMessages((prev) => prev.filter((m) => m.id !== parsed.messageId))
  }, [channelId])

  useChatMessageDeleted(handleRealtimeMessageDeleted)

  useEffect(() => {
    const raw = readStoredMessages(channelId).slice(-HISTORY_PAGE_SIZE)
    const seen = new Set<string>()
    const cleaned = raw.filter((m) => {
      if (seen.has(m.id)) return false
      seen.add(m.id)
      return true
    })
    setMessages(cleaned)
    setAutoScrollToBottom(true)
    loadingOlderRef.current = false
    pendingTopMetaRef.current = null
    loadedFromServerRef.current = 0
    hasMoreServerHistoryRef.current = true
    topLoadFailedRef.current = false
    baselineReadAtRef.current =
      useChatInboxStore.getState().lastReadAtByChatId[channelId.trim().toLowerCase()] ?? null
    setFirstUnreadMessageId(null)
    useChatInboxStore.getState().markRead(channelId)
  }, [channelId, normalizeHistory])

  useEffect(() => {
    const baselineReadAt = baselineReadAtRef.current
    if (!baselineReadAt) {
      setFirstUnreadMessageId(null)
      return
    }
    const selfId = (useAuthStore.getState().user?.id ?? "").trim().toLowerCase()
    const boundary = Date.parse(baselineReadAt)
    if (Number.isNaN(boundary)) {
      setFirstUnreadMessageId(null)
      return
    }
    const target = messages.find((m) => {
      const sent = Date.parse(m.sentAt ?? "")
      if (Number.isNaN(sent) || sent <= boundary) return false
      return (m.fromUserId ?? "").trim().toLowerCase() !== selfId
    })
    setFirstUnreadMessageId(target?.id ?? null)
  }, [messages])

  useEffect(() => {
    let mounted = true
    const load = async () => {
      try {
        const history = await fetchMessageHistory(channelId, HISTORY_PAGE_SIZE, 0)
        if (!mounted) return
        const mapped = normalizeHistory(history)
        const seenLoad = new Set<string>()
        const mappedDeduped = mapped.filter((m) => {
          if (seenLoad.has(m.id)) return false
          seenLoad.add(m.id)
          return true
        })
        if (mappedDeduped.length > 0) {
          setMessages(mappedDeduped)
          setAutoScrollToBottom(true)
        }
        loadedFromServerRef.current = history.length
        hasMoreServerHistoryRef.current = history.length === HISTORY_PAGE_SIZE
      } catch {
      }
    }
    void load()
    return () => {
      mounted = false
    }
  }, [channelId, normalizeHistory])

  useEffect(() => {
    writeStoredMessages(channelId, messages)
  }, [channelId, messages])

  const handleRealtimeMessageCreated = useCallback((payload: unknown) => {
    const eventChatId = extractChatIdFromMessageCreatedPayload(payload)
    if (!eventChatId || eventChatId.toLowerCase() !== channelId.trim().toLowerCase()) return

    const item = mapChatMessageCreatedPayload(payload)
    if (!item) return

    const selfId = (useAuthStore.getState().user?.id ?? "").trim().toLowerCase()
    const usersById = buildUsersById()

    const fromId = item.fromUserId.trim().toLowerCase()
    let author = usersById.get(fromId) ?? normalizeDisplayName(item.author) ?? undefined
    if (!author && fromId === selfId) author = selfName
    const mapped = mapHistoryMessage(item, author)

    setMessages((prev) => {
      if (prev.some((m) => m.id === item.id)) return prev
      const next = [...prev]
      if (fromId === selfId) {
        const parsedIncoming = parseMessagePayload(item.text)
        for (let i = next.length - 1; i >= 0; i--) {
          const m = next[i]
          if (!m.id.startsWith("local-")) continue
          const p = parseMessagePayload(m.text)
          if (p.cleanText === parsedIncoming.cleanText) {
            next[i] = mapped
            return next
          }
        }
      }
      next.push(mapped)
      return next
    })
    setAutoScrollToBottom(fromId === selfId)
  }, [buildUsersById, channelId, selfName])

  useChatMessageCreated(handleRealtimeMessageCreated)

  useEffect(() => {
    const meta = pendingTopMetaRef.current
    const el = listContainerRef.current
    if (!meta || !el) return
    const delta = el.scrollHeight - meta.prevScrollHeight
    if (delta > 0) {
      setRestoreScrollDelta(delta)
      requestAnimationFrame(() => setRestoreScrollDelta(null))
    }
    pendingTopMetaRef.current = null
    loadingOlderRef.current = false
  }, [messages.length])

  const handleReachTop = useCallback((meta: ReachTopMeta) => {
    if (loadingOlderRef.current) return
    if (!hasMoreServerHistoryRef.current) return
    if (topLoadFailedRef.current) return

    loadingOlderRef.current = true
    pendingTopMetaRef.current = meta
    setAutoScrollToBottom(false)

    void (async () => {
      try {
        const older = await fetchMessageHistory(
          channelId,
          HISTORY_PAGE_SIZE,
          loadedFromServerRef.current,
        )
        const mapped = normalizeHistory(older)
        if (mapped.length === 0) {
          hasMoreServerHistoryRef.current = false
          loadingOlderRef.current = false
          pendingTopMetaRef.current = null
          return
        }

        loadedFromServerRef.current += mapped.length
        hasMoreServerHistoryRef.current = older.length === HISTORY_PAGE_SIZE
        topLoadFailedRef.current = false
        setMessages((current) => {
          const existingIds = new Set(current.map((m) => m.id))
          const uniqueOlder = mapped.filter((m) => !existingIds.has(m.id))
          return [...uniqueOlder, ...current]
        })
      } catch {
        topLoadFailedRef.current = true
        loadingOlderRef.current = false
        pendingTopMetaRef.current = null
      }
    })()
  }, [channelId, normalizeHistory])

  const handleSend = useCallback(async (text: string, files: File[] = []) => {
    setSending(true)
    setAutoScrollToBottom(true)
    const localId = `local-${randomUUID()}`
    const now = new Date()
    const selfId = (useAuthStore.getState().user?.id ?? "").trim()
    const fileAttachments =
      files.length > 0
        ? files.map((file) => ({
          type: fileIsImage(file)
            ? ("image" as const)
            : fileIsAudio(file)
              ? ("audio" as const)
              : ("file" as const),
          src: URL.createObjectURL(file),
          size: file.size,
        }))
        : []
    const optimisticKind: UiMessage["kind"] =
      fileAttachments.length > 0
        ? fileAttachments.every((a) => a.type === "image")
          ? "image"
          : fileAttachments.every((a) => a.type === "audio")
            ? "audio"
            : "file"
        : "text"

    setMessages((m) => [
      ...m,
      (() => {
        const prepared = parseMessagePayload(text.trim())
        return {
          id: localId,
          fromUserId: selfId,
          kind: optimisticKind,
          attachments: fileAttachments,
          author: selfName,
          text: prepared.cleanText,
          time: formatTime(now),
          sentAt: now.toISOString(),
          forwarded: prepared.forwarded,
          forwardedFromAuthor: prepared.forwardedFromAuthor,
          replyToId: prepared.replyToId,
          replyToAuthor: prepared.replyToAuthor,
          replyToText: prepared.replyToText,
        }
      })(),
    ])

    try {
      await sendMessage(channelId, text, files)
    } catch (e) {
      setMessages((m) => m.filter((x) => x.id !== localId))
      notifyError(e instanceof Error ? e.message : "Не удалось отправить")
    } finally {
      setSending(false)
    }
  }, [channelId, selfName])

  const setListContainer = useCallback((el: HTMLDivElement | null) => {
    listContainerRef.current = el
  }, [])

  const removeMessageLocally = useCallback((messageId: string) => {
    setAutoScrollToBottom(false)
    setMessages((prev) => prev.filter((m) => m.id !== messageId))
  }, [])

  return {
    visibleMessages: messages,
    firstUnreadMessageId,
    restoreScrollDelta,
    autoScrollToBottom,
    sending,
    handleReachTop,
    handleSend,
    setListContainer,
    removeMessageLocally,
  }
}
