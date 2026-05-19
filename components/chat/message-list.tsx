import Image from "next/image"
import { useCallback, useEffect, useMemo, useRef, useState } from "react"
import { MessageActionsMenu } from "./message-list/message-actions-menu"
import { MessageContent } from "./message-list/message-content"
import type { UiMessage } from "./message-list/types"
export type { UiMessage } from "./message-list/types"

type MessageListProps = {
  messages: UiMessage[]
  onForward?: (message: UiMessage) => void
  onReply?: (message: UiMessage) => void
  onDelete?: (message: UiMessage) => void
  onReachTop?: (meta: { prevScrollHeight: number; prevScrollTop: number }) => void
  onContainerReady?: (el: HTMLDivElement | null) => void
  restoreScrollDelta?: number | null
  autoScrollToBottom?: boolean
}

const FLOW_BREAK_MS = 30 * 60 * 1000
const AT_BOTTOM_THRESHOLD_PX = 2

function isAtBottom(el: HTMLDivElement): boolean {
  return el.scrollHeight - el.scrollTop - el.clientHeight <= AT_BOTTOM_THRESHOLD_PX
}

function scrollToBottom(el: HTMLDivElement): void {
  el.scrollTop = el.scrollHeight
}

function parseSentAtMs(message: UiMessage): number | null {
  if (!message.sentAt) return null
  const parsed = Date.parse(message.sentAt)
  return Number.isNaN(parsed) ? null : parsed
}

export default function MessageList({
  messages,
  onForward,
  onReply,
  onDelete,
  onReachTop,
  onContainerReady,
  restoreScrollDelta,
  autoScrollToBottom = true,
}: MessageListProps) {
  const containerRef = useRef<HTMLDivElement | null>(null)
  const atBottomRef = useRef(true)
  const prevAutoScrollRef = useRef(autoScrollToBottom)
  const [highlightedId, setHighlightedId] = useState<string | null>(null)
  const [previewImageSrc, setPreviewImageSrc] = useState<string | null>(null)
  const [previewImageFailed, setPreviewImageFailed] = useState(false)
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
    const forced = autoScrollToBottom && !prevAutoScrollRef.current
    prevAutoScrollRef.current = autoScrollToBottom
    if (!forced) return
    atBottomRef.current = true
    const el = containerRef.current
    if (!el) return
    requestAnimationFrame(() => {
      if (!containerRef.current) return
      scrollToBottom(containerRef.current)
    })
  }, [autoScrollToBottom])

  useEffect(() => {
    const el = containerRef.current
    if (!el || !atBottomRef.current) return
    requestAnimationFrame(() => {
      if (!containerRef.current) return
      scrollToBottom(containerRef.current)
    })
  }, [messages])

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

  const handlePreviewImage = useCallback((src: string) => {
    setPreviewImageFailed(false)
    setPreviewImageSrc(src)
  }, [])

  const handleScroll = useCallback(() => {
    const el = containerRef.current
    if (!el) return
    atBottomRef.current = isAtBottom(el)
    if (el.scrollTop <= 80) {
      onReachTop?.({
        prevScrollHeight: el.scrollHeight,
        prevScrollTop: el.scrollTop,
      })
    }
  }, [onReachTop])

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
            <div key={`${message.id}-${index}`}>
              <article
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
                  scrollToMessage={scrollToMessage}
                  onPreviewImage={handlePreviewImage}
                />

                <MessageActionsMenu
                  message={message}
                  onForward={onForward}
                  onReply={onReply}
                  onDelete={onDelete}
                />
              </article>
            </div>
          )
        })}
      </div>
      {previewImageSrc ? (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-zinc-900/55 p-4 backdrop-blur-md"
          onClick={() => setPreviewImageSrc(null)}
        >
          {previewImageFailed ? (
            <div
              className="h-[70vh] w-[min(90vw,900px)] rounded-xl"
              style={{
                background:
                  "radial-gradient(circle,rgba(0, 0, 0, 1) 0%, rgba(77, 77, 77, 1) 100%)",
              }}
              onClick={(e) => e.stopPropagation()}
            />
          ) : (
            <Image
              src={previewImageSrc}
              alt="preview"
              width={1200}
              height={900}
              unoptimized
              onError={() => setPreviewImageFailed(true)}
              className="max-h-[90vh] max-w-[90vw] rounded-md object-contain"
              onClick={(e) => e.stopPropagation()}
            />
          )}
        </div>
      ) : null}
    </div>
  )
}
