import Image from "next/image"
import { useState } from "react"
import { isAudioAttachmentUrl } from "@/lib/chat/attachment-utils"
import { AudioAttachmentPlayer } from "./audio-attachment-player"
import { Button } from "@/components/ui/button"
import { joinServerByLink } from "@/lib/api/servers"
import { notifyError, notifySuccess } from "@/lib/notify"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import type { UiMessage } from "./types"

type MessageContentProps = {
  message: UiMessage
  showAuthorHeader: boolean
  scrollToMessage: (targetId: string) => void
  onPreviewImage: (src: string) => void
}

function parseServerInviteText(text: string): { serverName: string; inviteLinkId: string } | null {
  const trimmed = text.trim()
  const match = trimmed.match(/^приглашение на сервер\s+"([^"]+)"\s+([a-f0-9-]{36})$/i)
  if (!match) return null
  return { serverName: match[1], inviteLinkId: match[2] }
}

export function MessageContent({
  message,
  showAuthorHeader,
  scrollToMessage,
  onPreviewImage,
}: MessageContentProps) {
  const [joiningInvite, setJoiningInvite] = useState(false)
  const invite = parseServerInviteText(message.text)
  const hasInviteCard = message.kind === "text" && !!invite

  const acceptInvite = async () => {
    if (!invite || joiningInvite) return
    setJoiningInvite(true)
    try {
      const beforeIds = new Set(useWorkspaceStore.getState().servers.map((s) => s.id))
      await joinServerByLink(invite.inviteLinkId)
      await refreshUserWorkspace()
      const afterServers = useWorkspaceStore.getState().servers
      const joined = afterServers.find((s) => !beforeIds.has(s.id))
      if (joined) {
        useNavStore.getState().setSelectedServerId(joined.id)
      }
      notifySuccess(`Вы вступили на сервер «${invite.serverName}»`)
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Не удалось принять приглашение")
    } finally {
      setJoiningInvite(false)
    }
  }

  const timestampTitle = (() => {
    if (!message.sentAt) return undefined
    const parsed = new Date(message.sentAt)
    if (Number.isNaN(parsed.getTime())) return undefined
    return parsed.toLocaleString(undefined, {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    })
  })()

  return (
    <div className="min-w-0 flex-1">
      {showAuthorHeader ? (
        <div className="mb-0.5 flex min-w-0 items-center gap-2">
          <span className="truncate text-sm font-medium leading-5">{message.author}</span>
          <span className="shrink-0 text-xs text-muted-foreground" title={timestampTitle}>
            {message.time}
          </span>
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
                <ImageAttachment
                  key={`${message.id}-img-${idx}`}
                  src={attachment.src}
                  onPreviewImage={onPreviewImage}
                />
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
            hasInviteCard ? (
              <div className="inline-block w-full max-w-[22rem] rounded-md border border-border/70 bg-muted/25 p-3">
                <p className="mt-1 text-sm font-medium">Вас пригласили на сервер «{invite?.serverName}»</p>
                <Button
                  type="button"
                  size="sm"
                  className="mt-2"
                  disabled={joiningInvite}
                  onClick={() => void acceptInvite()}
                >
                  {joiningInvite ? "Подключение..." : "Принять приглашение"}
                </Button>
              </div>
            ) : (
              <p className="text-[15px] leading-relaxed whitespace-pre-wrap break-words text-foreground/90">
                {message.text}
              </p>
            )
          )}
      </div>
    </div>
  )
}

function ImageAttachment({
  src,
  onPreviewImage,
}: {
  src: string
  onPreviewImage: (src: string) => void
}) {
  const [failed, setFailed] = useState(false)

  return (
    <button
      type="button"
      className={failed ? "block cursor-default" : "block cursor-pointer"}
      onClick={() => {
        if (!failed) onPreviewImage(src)
      }}
      aria-label={failed ? "Изображение недоступно" : "Открыть изображение"}
    >
      {failed ? (
        <div
          className="h-64 w-70 max-w-md rounded-md border "
          style={{
            background:
              "radial-gradient(circle,rgba(0, 0, 0, 0.35) 0%, rgba(77, 77, 77, 0.28) 100%)",
          }}
        />
      ) : (
        <Image
          src={src}
          alt="image"
          width={720}
          height={720}
          unoptimized
          onError={() => setFailed(true)}
          className="h-64 w-full max-w-md rounded-md object-contain"
        />
      )}
    </button>
  )
}
