import Image from "next/image"
import { useCallback, useEffect, useMemo, useRef, useState } from "react"
import { MessageActionsMenu } from "./message-list/message-actions-menu"
import { MessageContent } from "./message-list/message-content"
import type { UiMessage } from "./message-list/types"
export type { UiMessage } from "./message-list/types"

type MessageListProps = {
  messages: UiMessage[]
  onDelete?: (messageId: string) => void
  onEdit?: (messageId: string, nextText: string) => void
  onForward?: (message: UiMessage) => void
  onReply?: (message: UiMessage) => void
  deleteBusyId?: string | null
  onReachTop?: (meta: { prevScrollHeight: number; prevScrollTop: number }) => void
  onContainerReady?: (el: HTMLDivElement | null) => void
  restoreScrollDelta?: number | null
  autoScrollToBottom?: boolean
}

const FLOW_BREAK_MS = 30 * 60 * 1000

function parseSentAtMs(message: UiMessage): number | null {
  if (!message.sentAt) return null
  const parsed = Date.parse(message.sentAt)
  return Number.isNaN(parsed) ? null : parsed
}

export default function MessageList({
  messages,
  onDelete,
  onEdit,
  onForward,
  onReply,
  deleteBusyId,
  onReachTop,
  onContainerReady,
  restoreScrollDelta,
  autoScrollToBottom = true,
}: MessageListProps) {
  const containerRef = useRef<HTMLDivElement | null>(null)
  const [editingId, setEditingId] = useState<string | null>(null)
  const [editingText, setEditingText] = useState("")
  const [highlightedId, setHighlightedId] = useState<string | null>(null)
  const [previewImageSrc, setPreviewImageSrc] = useState<string | null>(null)
  const orderedMessages = useMemo(
    () =>
      messages.filter((message) => {
        const hasAttachments = (message.attachments?.length ?? 0) > 0
        const hasText = message.text.trim().length > 0
        return hasAttachments || hasText || message.kind !== "text"
      }),
    [messages],
  )

  useEffect(() => {
    onContainerReady?.(containerRef.current)
    return () => onContainerReady?.(null)
  }, [onContainerReady])

  useEffect(() => {
    const el = containerRef.current
    if (!el) return
    if (autoScrollToBottom) {
      el.scrollTop = el.scrollHeight
    }
  }, [messages, autoScrollToBottom])

  useEffect(() => {
    const el = containerRef.current
    if (!el || !restoreScrollDelta) return
    el.scrollTop = el.scrollTop + restoreScrollDelta
  }, [restoreScrollDelta])

  useEffect(() => {
    if (!previewImageSrc) return
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === "Escape") setPreviewImageSrc(null)
    }
    window.addEventListener("keydown", onKeyDown)
    return () => window.removeEventListener("keydown", onKeyDown)
  }, [previewImageSrc])

  const handleScroll = useCallback(() => {
    const el = containerRef.current
    if (!el) return
    if (el.scrollTop <= 80) {
      onReachTop?.({
        prevScrollHeight: el.scrollHeight,
        prevScrollTop: el.scrollTop,
      })
    }
  }, [onReachTop])

  const beginEdit = useCallback((message: UiMessage) => {
    setEditingId(message.id)
    setEditingText(message.text)
  }, [])

  const cancelEdit = useCallback(() => {
    setEditingId(null)
    setEditingText("")
  }, [])

  const submitEdit = useCallback((messageId: string) => {
    const next = editingText.trim()
    if (!next) return
    onEdit?.(messageId, next)
    cancelEdit()
  }, [editingText, onEdit, cancelEdit])

  const scrollToMessage = useCallback((targetId: string) => {
    const el = containerRef.current
    if (!el) return
    const target = el.querySelector<HTMLElement>(`[data-message-id="${targetId}"]`)
    if (!target) return
    target.scrollIntoView({ behavior: "smooth", block: "center" })
    setHighlightedId(targetId)
    window.setTimeout(() => setHighlightedId((prev) => (prev === targetId ? null : prev)), 1600)
  }, [])

  return (
    <div ref={containerRef} onScroll={handleScroll} className="flex-1 overflow-y-auto p-2">
      <div className="min-h-full flex flex-col justify-end">
        {orderedMessages.length === 0 ? (
          <p className="pb-6 text-center text-sm text-muted-foreground">Нет сообщений</p>
        ) : null}
        {orderedMessages.map((message, index) => {
          const prev = index > 0 ? orderedMessages[index - 1] : null
          const prevMs = prev ? parseSentAtMs(prev) : null
          const currentMs = parseSentAtMs(message)
          const isSameAuthor = !!prev && prev.author === message.author
          const isWithinFlowWindow =
            prevMs !== null && currentMs !== null && currentMs - prevMs <= FLOW_BREAK_MS
          const isFlowContinuation = isSameAuthor && isWithinFlowWindow
          const showAuthorHeader = !isFlowContinuation

          return (
            <article
              key={message.id}
              data-message-id={message.id}
              className={`group relative flex gap-3 rounded-md px-3 ${showAuthorHeader ? "py-2" : "py-1"
                } hover:bg-accent/30 ${highlightedId === message.id ? "ring-1 ring-primary/50 bg-accent/40" : ""
                }`}
            >
              {showAuthorHeader ? (
                <div className="mt-0.5 flex size-9 shrink-0 items-center justify-center rounded-full bg-muted text-xs font-semibold text-muted-foreground">
                  {message.author.slice(0, 2).toUpperCase()}
                </div>
              ) : (
                <div className="size-9 shrink-0" />
              )}

              <MessageContent
                message={message}
                showAuthorHeader={showAuthorHeader}
                editingId={editingId}
                editingText={editingText}
                setEditingText={setEditingText}
                submitEdit={submitEdit}
                cancelEdit={cancelEdit}
                scrollToMessage={scrollToMessage}
                onPreviewImage={setPreviewImageSrc}
              />

              <MessageActionsMenu
                message={message}
                deleteBusyId={deleteBusyId}
                onEdit={onEdit}
                onForward={onForward}
                onReply={onReply}
                onDelete={onDelete}
                beginEdit={beginEdit}
              />
            </article>
          )
        })}
      </div>
      {previewImageSrc ? (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/80 p-4"
          onClick={() => setPreviewImageSrc(null)}
        >
          <Image
            src={previewImageSrc}
            alt="preview"
            width={1200}
            height={900}
            unoptimized
            className="max-h-[90vh] max-w-[90vw] rounded-md object-contain"
            onClick={(e) => e.stopPropagation()}
          />
        </div>
      ) : null}
    </div>
  )
}
