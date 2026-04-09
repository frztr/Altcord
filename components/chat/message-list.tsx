import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { isAudioAttachmentUrl } from "@/lib/chat/attachment-utils"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { useEffect, useRef, useState } from "react"

export type UiMessage = {
  kind?: "text" | "image" | "file" | "audio"
  attachments?: { type: "image" | "file" | "audio"; src: string; size: number }[]
  id: string
  author: string
  text: string
  time: string
  deletable?: boolean
  edited?: boolean
  forwarded?: boolean
  replyToId?: string
  replyToAuthor?: string
  replyToText?: string
}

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
  const orderedMessages = messages.filter((message) => {
    const hasAttachments = (message.attachments?.length ?? 0) > 0
    const hasText = message.text.trim().length > 0
    return hasAttachments || hasText || message.kind !== "text"
  })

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

  const handleScroll = () => {
    const el = containerRef.current
    if (!el) return
    if (el.scrollTop <= 80) {
      onReachTop?.({
        prevScrollHeight: el.scrollHeight,
        prevScrollTop: el.scrollTop,
      })
    }
  }

  const beginEdit = (message: UiMessage) => {
    setEditingId(message.id)
    setEditingText(message.text)
  }

  const cancelEdit = () => {
    setEditingId(null)
    setEditingText("")
  }

  const submitEdit = (messageId: string) => {
    const next = editingText.trim()
    if (!next) return
    onEdit?.(messageId, next)
    cancelEdit()
  }

  const scrollToMessage = (targetId: string) => {
    const el = containerRef.current
    if (!el) return
    const target = el.querySelector<HTMLElement>(`[data-message-id="${targetId}"]`)
    if (!target) return
    target.scrollIntoView({ behavior: "smooth", block: "center" })
    setHighlightedId(targetId)
    window.setTimeout(() => setHighlightedId((prev) => (prev === targetId ? null : prev)), 1600)
  }

  return (
    <div ref={containerRef} onScroll={handleScroll} className="flex-1 overflow-y-auto p-2">
      <div className="min-h-full flex flex-col justify-end">
        {orderedMessages.length === 0 ? (
          <p className="pb-6 text-center text-sm text-muted-foreground">Нет сообщений</p>
        ) : null}
        {orderedMessages.map((message) => (
          <article
            key={message.id}
            data-message-id={message.id}
            className={`group relative flex gap-3 rounded-md px-3 py-2 hover:bg-accent/30 ${highlightedId === message.id ? "ring-1 ring-primary/50 bg-accent/40" : ""
              }`}
          >
            <div className="mt-0.5 size-9 shrink-0 rounded-full bg-muted text-xs font-semibold text-muted-foreground flex items-center justify-center">
              {message.author.slice(0, 2).toUpperCase()}
            </div>

            <div className="min-w-0 flex-1">
              <div className="mb-0.5 flex min-w-0 items-center gap-2">
                <span className="truncate text-sm font-medium leading-5">{message.author}</span>
                <span className="shrink-0 text-xs text-muted-foreground">{message.time}</span>
                {message.forwarded ? (
                  <span className="shrink-0 text-[10px] text-muted-foreground/80">(переслано)</span>
                ) : null}
                {message.edited ? (
                  <span className="shrink-0 text-[10px] text-muted-foreground/80">(изменено)</span>
                ) : null}
              </div>
              {editingId === message.id ? (
                <div className="space-y-2">
                  <Input
                    value={editingText}
                    onChange={(e) => setEditingText(e.target.value)}
                    placeholder="Новое сообщение"
                    className="h-8"
                  />
                  <div className="flex gap-2">
                    <Button type="button" size="xs" onClick={() => submitEdit(message.id)}>
                      Сохранить
                    </Button>
                    <Button type="button" size="xs" variant="outline" onClick={cancelEdit}>
                      Отмена
                    </Button>
                  </div>
                </div>
              ) : (
                <div className="space-y-1.5">
                  {message.replyToId ? (
                    <button
                      type="button"
                      className="w-full rounded border-l-2 border-primary/60 bg-muted/40 px-2 py-1 text-left text-xs text-muted-foreground hover:bg-muted/60"
                      onClick={() => scrollToMessage(message.replyToId!)}
                    >
                      <span className="block font-medium text-foreground/80">
                        Ответ на {message.replyToAuthor ?? "сообщение"}
                      </span>
                      <span className="line-clamp-2 block whitespace-pre-wrap break-words">
                        {message.replyToText ?? "Перейти к сообщению"}
                      </span>
                    </button>
                  ) : null}
                  {message.kind === "image" && (message.attachments?.length ?? 0) > 0 ? (
                    <div className="space-y-2">
                      {message.text ? (
                        <p className="text-[15px] leading-relaxed text-foreground/90 whitespace-pre-wrap break-words">
                          {message.text}
                        </p>
                      ) : null}
                      {message.attachments?.map((attachment, idx) => (
                        <button
                          key={`${message.id}-img-${idx}`}
                          type="button"
                          className="block cursor-pointer"
                          onClick={() => setPreviewImageSrc(attachment.src)}
                        >
                          <img
                            src={attachment.src}
                            alt="image"
                            className="max-h-80 max-w-md rounded-md border border-border object-cover cursor-pointer"
                          />
                        </button>
                      ))}
                    </div>
                  ) : message.kind === "audio" && (message.attachments?.length ?? 0) > 0 ? (
                    <div className="space-y-2">
                      {message.text ? (
                        <p className="text-[15px] leading-relaxed text-foreground/90 whitespace-pre-wrap break-words">
                          {message.text}
                        </p>
                      ) : null}
                      {message.attachments?.map((attachment, idx) => (
                        <audio
                          key={`${message.id}-audio-${idx}`}
                          controls
                          preload="metadata"
                          className="max-w-full"
                          src={attachment.src}
                        />
                      ))}
                    </div>
                  ) : message.kind === "file" && (message.attachments?.length ?? 0) > 0 ? (
                    <div className="space-y-1.5">
                      {message.text ? (
                        <p className="text-[15px] leading-relaxed text-foreground/90 whitespace-pre-wrap break-words">
                          {message.text}
                        </p>
                      ) : null}
                      {message.attachments?.map((attachment, idx) =>
                        attachment.type === "audio" || isAudioAttachmentUrl(attachment.src) ? (
                          <audio
                            key={`${message.id}-file-audio-${idx}`}
                            controls
                            preload="metadata"
                            className="max-w-full"
                            src={attachment.src}
                          />
                        ) : (
                          <a
                            key={`${message.id}-file-${idx}`}
                            href={attachment.src}
                            target="_blank"
                            rel="noreferrer"
                            className="block rounded-md border border-border bg-muted/30 px-2 py-1.5 text-sm text-foreground hover:bg-muted/50"
                          >
                            Файл ({Math.max(1, Math.round(attachment.size / 1024))} KB)
                          </a>
                        ),
                      )}
                    </div>
                  ) : (
                    <p className="text-[15px] leading-relaxed text-foreground/90 whitespace-pre-wrap break-words">
                      {message.text}
                    </p>
                  )}
                </div>
              )}
            </div>

            <div className="absolute top-2 right-2 opacity-0 transition-opacity group-hover:opacity-100">
              <div className="rounded-md border border-border bg-background/95 p-0.5 shadow-sm">
                <Select
                  value=""
                  onValueChange={(value) => {
                    if (value === "edit") beginEdit(message)
                    if (value === "reply") onReply?.(message)
                    if (value === "forward") onForward?.(message)
                    if (value === "delete") onDelete?.(message.id)
                  }}
                >
                  <SelectTrigger size="sm" className="h-7 min-w-8 px-2 [&_svg]:hidden">
                    <SelectValue placeholder="..." />
                  </SelectTrigger>
                  <SelectContent align="end" position="popper">
                    {onReply ? <SelectItem value="reply">Ответить</SelectItem> : null}
                    {message.deletable && onEdit ? (
                      <SelectItem value="edit">Редактировать</SelectItem>
                    ) : null}
                    {onForward ? <SelectItem value="forward">Переслать</SelectItem> : null}
                    {message.deletable && onDelete ? (
                      <SelectItem value="delete" disabled={deleteBusyId === message.id}>
                        Удалить
                      </SelectItem>
                    ) : null}
                  </SelectContent>
                </Select>
              </div>
            </div>
          </article>
        ))}
      </div>
      {previewImageSrc ? (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/80 p-4"
          onClick={() => setPreviewImageSrc(null)}
        >
          <img
            src={previewImageSrc}
            alt="preview"
            className="max-h-[90vh] max-w-[90vw] rounded-md object-contain"
            onClick={(e) => e.stopPropagation()}
          />
        </div>
      ) : null}
    </div>
  )
}
