import { useCallback, useEffect, useMemo, useRef, useState } from "react"
import { UiMessage } from "@/app/custom/ui-message-type"

export type ChatProps = {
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

type OrderedMessage = UiMessage & {
  prev: OrderedMessage | null
  prevMs: number | null
  currentMs: number | null
  isSameAuthor: boolean
  isWithinFlowWindow: boolean
  isFlowContinuation: boolean
  showAuthorHeader: boolean
}

export const useChat = ({
  messages,
  autoScrollToBottom = true,
  restoreScrollDelta,
  onContainerReady,
  onReachTop,
  onForward,
  onReply,
  onDelete,
}: ChatProps) => {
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

  const containerRef = useRef<HTMLDivElement | null>(null)
  const atBottomRef = useRef(true)
  const prevAutoScrollRef = useRef(autoScrollToBottom)
  const [highlightedId, setHighlightedId] = useState<string | null>(null)
  const [previewImageSrc, setPreviewImageSrc] = useState<string | null>(null)
  const [previewImageFailed, setPreviewImageFailed] = useState(false)
  const orderedMessages: OrderedMessage[] = useMemo(() => {
    return messages
      .filter((message) => {
        const hasAttachments = (message.attachments?.length ?? 0) > 0
        const hasText = message.text.trim().length > 0
        return hasAttachments || hasText || message.kind !== "text"
      })
      .reduce<OrderedMessage[]>((acc, message) => {
        const prev = acc.length > 0 ? acc[acc.length - 1] : null
        const prevMs = prev ? parseSentAtMs(prev) : null
        const currentMs = parseSentAtMs(message)
        const isSameAuthor = !!prev && prev.author === message.author
        const isWithinFlowWindow =
          prevMs !== null &&
          currentMs !== null &&
          currentMs - prevMs <= FLOW_BREAK_MS
        const isFlowContinuation = isSameAuthor && isWithinFlowWindow
        const showAuthorHeader = !isFlowContinuation

        acc.push({
          ...message,
          prev,
          prevMs,
          currentMs,
          isSameAuthor,
          isWithinFlowWindow,
          isFlowContinuation,
          showAuthorHeader,
        })

        return acc
      }, []);
  }, [messages]);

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

  return {
    highlightedId,
    containerRef,
    orderedMessages,
    previewImageSrc,
    previewImageFailed,
    setPreviewImageSrc,
    setPreviewImageFailed,
    scrollToMessage,
    handleScroll,
    handlePreviewImage,
    onForward,
    onReply,
    onDelete,
  }
}
