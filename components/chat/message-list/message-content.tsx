import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import Image from "next/image"
import { isAudioAttachmentUrl } from "@/lib/chat/attachment-utils"
import { AudioAttachmentPlayer } from "./audio-attachment-player"
import type { UiMessage } from "./types"

function getTrackNameFromSrc(src: string): string {
  try {
    const clean = src.split("?")[0]
    const raw = clean.split("/").pop() || "audio"
    return decodeURIComponent(raw)
  } catch {
    return "audio"
  }
}

type MessageContentProps = {
  message: UiMessage
  showAuthorHeader: boolean
  editingId: string | null
  editingText: string
  setEditingText: (text: string) => void
  submitEdit: (messageId: string) => void
  cancelEdit: () => void
  scrollToMessage: (targetId: string) => void
  onPreviewImage: (src: string) => void
}

export function MessageContent({
  message,
  showAuthorHeader,
  editingId,
  editingText,
  setEditingText,
  submitEdit,
  cancelEdit,
  scrollToMessage,
  onPreviewImage,
}: MessageContentProps) {
  return (
    <div className="min-w-0 flex-1">
      {showAuthorHeader ? (
        <div className="mb-0.5 flex min-w-0 items-center gap-2">
          <span className="truncate text-sm font-medium leading-5">{message.author}</span>
          <span className="shrink-0 text-xs text-muted-foreground">{message.time}</span>
          {message.edited ? (
            <span className="shrink-0 text-[10px] text-muted-foreground/80">(изменено)</span>
          ) : null}
        </div>
      ) : null}
      {message.forwarded ? (
        <div className="mb-1 text-xs italic text-muted-foreground">
          переслано от {message.forwardedFromAuthor ?? "неизвестный пользователь"}
        </div>
      ) : null}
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
                <p className="text-[15px] leading-relaxed whitespace-pre-wrap break-words text-foreground/90">
                  {message.text}
                </p>
              ) : null}
              {message.attachments?.map((attachment, idx) => (
                <button
                  key={`${message.id}-img-${idx}`}
                  type="button"
                  className="block cursor-pointer"
                  onClick={() => onPreviewImage(attachment.src)}
                >
                  <Image
                    src={attachment.src}
                    alt="image"
                    width={720}
                    height={720}
                    unoptimized
                    className="max-h-80 max-w-md rounded-md border border-border object-cover cursor-pointer"
                  />
                </button>
              ))}
            </div>
          ) : message.kind === "audio" && (message.attachments?.length ?? 0) > 0 ? (
            <div className="space-y-2">
              {message.text ? (
                <p className="text-[15px] leading-relaxed whitespace-pre-wrap break-words text-foreground/90">
                  {message.text}
                </p>
              ) : null}
              {message.attachments?.map((attachment, idx) => (
                <AudioAttachmentPlayer
                  key={`${message.id}-audio-${idx}`}
                  src={attachment.src}
                  trackName={getTrackNameFromSrc(attachment.src)}
                />
              ))}
            </div>
          ) : message.kind === "file" && (message.attachments?.length ?? 0) > 0 ? (
            <div className="space-y-1.5">
              {message.text ? (
                <p className="text-[15px] leading-relaxed whitespace-pre-wrap break-words text-foreground/90">
                  {message.text}
                </p>
              ) : null}
              {message.attachments?.map((attachment, idx) =>
                attachment.type === "audio" || isAudioAttachmentUrl(attachment.src) ? (
                  <AudioAttachmentPlayer
                    key={`${message.id}-file-audio-${idx}`}
                    src={attachment.src}
                    trackName={getTrackNameFromSrc(attachment.src)}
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
            <p className="text-[15px] leading-relaxed whitespace-pre-wrap break-words text-foreground/90">
              {message.text}
            </p>
          )}
        </div>
      )}
    </div>
  )
}
