import { useCallback, useEffect, useRef, useState } from "react"

import type { UiMessage } from "@/components/chat/message-list"
import { readStoredMessages, writeStoredMessages } from "../../components/main/right-window/message-storage"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { deleteMessage, fetchMessageHistory, sendMessage } from "@/lib/api/messages"
import { useWorkspaceStore } from "../workspace/workspace-store"

import { formatTime, mapHistoryMessage, parseMessagePayload } from "@/hooks/chat/message-utils"
import { fileIsAudio, fileIsImage } from "@/lib/chat/attachment-utils"
import {
  extractChatIdFromMessageCreatedPayload,
  mapChatMessageCreatedPayload,
} from "@/lib/realtime/map-chat-message-created"
import { subscribeChatMessageCreated } from "@/lib/realtime/signalr-client"

import { randomUUID } from "@/lib/random-id"

type ReachTopMeta = { prevScrollHeight: number; prevScrollTop: number }

type UseConversationMessagesParams = {
  channelId: string
  selfName: string
}

export function useConversationMessages({ channelId, selfName }: UseConversationMessagesParams) {
  const HISTORY_PAGE_SIZE = 50

  const [messages, setMessages] = useState<UiMessage[]>(() =>
    readStoredMessages(channelId).slice(-HISTORY_PAGE_SIZE),
  )
  const [restoreScrollDelta, setRestoreScrollDelta] = useState<number | null>(null)
  const [autoScrollToBottom, setAutoScrollToBottom] = useState(true)
  const [sending, setSending] = useState(false)
  const [deleteBusyId, setDeleteBusyId] = useState<string | null>(null)

  const listContainerRef = useRef<HTMLDivElement | null>(null)
  const pendingTopMetaRef = useRef<ReachTopMeta | null>(null)
  const loadingOlderRef = useRef(false)
  const loadedFromServerRef = useRef(0)
  const hasMoreServerHistoryRef = useRef(true)
  const topLoadFailedRef = useRef(false)

  const normalizeHistory = useCallback((history: Awaited<ReturnType<typeof fetchMessageHistory>>) => {
    const selfId = (useAuthStore.getState().user?.id ?? "").trim().toLowerCase()
    const chats = useWorkspaceStore.getState().chats
    const currentChat = chats.find((c) => c.chatId === channelId)
    const usersById = new Map(
      (currentChat?.users ?? []).map((u) => [u.id.trim().toLowerCase(), u.name]),
    )

    const mapped = history.map((item) => {
      const fromId = item.fromUserId.trim().toLowerCase()
      let author = usersById.get(fromId)
      if (!author && fromId === selfId) author = selfName
      const deletable = fromId === selfId
      return mapHistoryMessage(item, author, deletable)
    })

    // Backend can return newest-first; UI expects oldest-first.
    return mapped.slice().reverse()
  }, [channelId, selfName])

  useEffect(() => {
    setMessages(readStoredMessages(channelId).slice(-HISTORY_PAGE_SIZE))
    setAutoScrollToBottom(true)
    loadingOlderRef.current = false
    pendingTopMetaRef.current = null
    loadedFromServerRef.current = 0
    hasMoreServerHistoryRef.current = true
    topLoadFailedRef.current = false
  }, [channelId, normalizeHistory])

  useEffect(() => {
    let mounted = true
    const load = async () => {
      try {
        const history = await fetchMessageHistory(channelId, HISTORY_PAGE_SIZE, 0)
        if (!mounted) return
        const mapped = normalizeHistory(history)
        if (mapped.length > 0) {
          setMessages(mapped)
          setAutoScrollToBottom(true)
        }
        loadedFromServerRef.current = mapped.length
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

  useEffect(() => {
    return subscribeChatMessageCreated((payload) => {
      const eventChatId = extractChatIdFromMessageCreatedPayload(payload)
      if (!eventChatId || eventChatId.toLowerCase() !== channelId.trim().toLowerCase()) return

      const item = mapChatMessageCreatedPayload(payload)
      if (!item) return

      const selfId = (useAuthStore.getState().user?.id ?? "").trim().toLowerCase()
      const chats = useWorkspaceStore.getState().chats
      const currentChat = chats.find((c) => c.chatId === channelId)
      const usersById = new Map(
        (currentChat?.users ?? []).map((u) => [u.id.trim().toLowerCase(), u.name]),
      )

      const fromId = item.fromUserId.trim().toLowerCase()
      let author = usersById.get(fromId)
      if (!author && fromId === selfId) author = selfName
      const deletable = fromId === selfId
      const mapped = mapHistoryMessage(item, author, deletable)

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
              next.splice(i, 1)
              break
            }
          }
        }
        next.push(mapped)
        return next
      })
      setAutoScrollToBottom(true)
    })
  }, [channelId, selfName])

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
        setMessages((current) => [...mapped, ...current])
      } catch {
        // Stop infinite retry spam when backend rejects history request.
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
          kind: optimisticKind,
          attachments: fileAttachments,
          author: selfName,
          text: prepared.cleanText,
          time: formatTime(now),
          sentAt: now.toISOString(),
          deletable: true,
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
      // Не делаем GET после отправки: сообщение уже в списке (optimistic).
      // Серверный id подтянется при следующем открытии чата / скролле истории / SignalR.
    } catch (e) {
      setMessages((m) => m.filter((x) => x.id !== localId))
      alert(e instanceof Error ? e.message : "Не удалось отправить")
    } finally {
      setSending(false)
    }
  }, [channelId, selfName])

  const handleDelete = useCallback(async (messageId: string) => {
    if (messageId.startsWith("local-")) {
      setMessages((m) => m.filter((x) => x.id !== messageId))
      return
    }
    if (deleteBusyId) return

    setDeleteBusyId(messageId)
    try {
      await deleteMessage(messageId)
      setMessages((m) => m.filter((x) => x.id !== messageId))

      try {
        const history = await fetchMessageHistory(channelId, HISTORY_PAGE_SIZE, 0)
        const latest = normalizeHistory(history)
        setMessages(latest)
        loadedFromServerRef.current = latest.length
        hasMoreServerHistoryRef.current = history.length === HISTORY_PAGE_SIZE
      } catch {
      }
    } catch (e) {
      alert(e instanceof Error ? e.message : "Не удалось удалить")
    } finally {
      setDeleteBusyId(null)
    }
  }, [channelId, deleteBusyId, normalizeHistory])

  const handleEdit = useCallback((messageId: string, nextText: string) => {
    setMessages((m) =>
      m.map((x) =>
        x.id === messageId
          ? { ...x, text: nextText, edited: true }
          : x,
      ),
    )
  }, [])

  const setListContainer = useCallback((el: HTMLDivElement | null) => {
    listContainerRef.current = el
  }, [])

  return {
    visibleMessages: messages,
    restoreScrollDelta,
    autoScrollToBottom,
    sending,
    deleteBusyId,
    handleReachTop,
    handleSend,
    handleDelete,
    handleEdit,
    setListContainer,
  }
}
