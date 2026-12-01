import Image from "next/image"
import { useCallback, useEffect, useMemo, useRef, useState } from "react"
import { MessageActionsMenu } from "../MessageActionsMenu/MessageActionsMenu"
import { MessageContent } from "../MessageContent/MessageContent"
import styles from "./MessageList.module.css"
import type { UiMessage } from "../types"
export type { UiMessage } from "../types"

type MessageListProps = {
  messages: UiMessage[]
  onForward?: (message: UiMessage) => void
  onReply?: (message: UiMessage) => void
  onDelete?: (message: UiMessage) => void
  onReachTop?: (meta: {
    prevScrollHeight: number
    prevScrollTop: number
  }) => void
  onContainerReady?: (el: HTMLDivElement | null) => void
  restoreScrollDelta?: number | null
  autoScrollToBottom?: boolean
}

const FLOW_BREAK_MS = 30 * 60 * 1000
const AT_BOTTOM_THRESHOLD_PX = 2

function isAtBottom(el: HTMLDivElement): boolean {
  return (
    el.scrollHeight - el.scrollTop - el.clientHeight <= AT_BOTTOM_THRESHOLD_PX
  )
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
    [messages]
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
    const target = el.querySelector<HTMLElement>(
      `[data-message-id="${targetId}"]`
    )
    if (!target) return
    target.scrollIntoView({ behavior: "smooth", block: "center" })
    setHighlightedId(targetId)
    window.setTimeout(
      () => setHighlightedId((prev) => (prev === targetId ? null : prev)),
      1600
    )
  }, [])

  return (
    <div
      ref={containerRef}
      onScroll={handleScroll}
      className={styles.container}
    >
      <div className={styles.inner}>
        {orderedMessages.length === 0 ? (
          <p className={styles.empty}>Нет сообщений</p>
        ) : null}
        {orderedMessages.map((message, index) => {
          const prev = index > 0 ? orderedMessages[index - 1] : null
          const prevMs = prev ? parseSentAtMs(prev) : null
          const currentMs = parseSentAtMs(message)
          const isSameAuthor = !!prev && prev.author === message.author
          const isWithinFlowWindow =
            prevMs !== null &&
            currentMs !== null &&
            currentMs - prevMs <= FLOW_BREAK_MS
          const isFlowContinuation = isSameAuthor && isWithinFlowWindow
          const showAuthorHeader = !isFlowContinuation

          return (
            <div key={`${message.id}-${index}`}>
              <article
                data-message-id={message.id}
                className={`${styles.article} ${showAuthorHeader ? styles.articleWithHeader : styles.articleContinuation} ${highlightedId === message.id ? styles.articleHighlighted : ""}`}
              >
                {showAuthorHeader ? (
                  <div className={styles.avatar}>
                    {message.author.slice(0, 2).toUpperCase()}
                  </div>
                ) : (
                  <div className={styles.avatarSpacer} />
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
          className={styles.previewOverlay}
          onClick={() => setPreviewImageSrc(null)}
        >
          {previewImageFailed ? (
            <div
              className={styles.previewFallback}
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
              className={styles.previewImage}
              onClick={(e) => e.stopPropagation()}
            />
          )}
        </div>
      ) : null}
    </div>
  )
}
