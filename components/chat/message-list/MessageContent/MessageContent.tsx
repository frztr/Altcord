import { useState } from "react"
import Image from "next/image"
import { useNavStore } from "@/hooks/nav/useNavState"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import { isAudioAttachmentUrl } from "@/lib/chat/attachment-utils"
import { Button } from "@/components/ui/Button"
import { joinServerByLink } from "@/lib/api/servers"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { notifyError, notifySuccess } from "@/lib/notify"
import { AudioAttachmentPlayer } from "../AudioAttachmentPlayer/AudioAttachmentPlayer"
import type { UiMessage } from "../types"
import styles from "./MessageContent.module.css"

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
    <div className={styles["message-wrapper"]}>
      {showAuthorHeader ? (
        <div className={styles["message-header"]}>
          <span className={styles["message__author"]}>{message.author}</span>
          <span className={styles["message__timestamp"]} title={timestampTitle}>
            {message.time}
          </span>
          {message.edited ? (
            <span className={styles["message--edited"]}>(изменено)</span>
          ) : null}
        </div>
      ) : null}
      {message.forwarded ? (
        <div className={styles["message--forwarded"]}>
          переслано от{" "}
          {message.forwardedFromAuthor ?? "неизвестный пользователь"}
        </div>
      ) : null}
      <div className={styles["message-body"]}>
        {message.replyToId ? (
          <button
            type="button"
            className={styles["message-reply-button"]}
            onClick={() => scrollToMessage(message.replyToId!)}
          >
            <span className={styles["message-reply-button__title"]}>
              Ответ на {message.replyToAuthor ?? "сообщение"}
            </span>
            <span className={styles["message-reply-button__text"]}>
              {message.replyToText ?? "Перейти к сообщению"}
            </span>
          </button>
        ) : null}
        {message.kind === "image" && (message.attachments?.length ?? 0) > 0 ? (
          <div className={styles["message-attachmens-wrapper"]}>
            {message.text ? (
              <p className={styles["message-text"]}>{message.text}</p>
            ) : null}
            {message.attachments?.map((attachment, idx) => (
              <ImageAttachment
                key={`${message.id}-img-${idx}`}
                src={attachment.src}
                onPreviewImage={onPreviewImage}
              />
            ))}
          </div>
        ) : message.kind === "audio" &&
          (message.attachments?.length ?? 0) > 0 ? (
          <div className={styles["message-attachmens-wrapper"]}>
            {message.text ? (
              <p className={styles["message-text"]}>{message.text}</p>
            ) : null}
            {message.attachments?.map((attachment, idx) => (
              <AudioAttachmentPlayer
                key={`${message.id}-audio-${idx}`}
                src={attachment.src}
              />
            ))}
          </div>
        ) : message.kind === "file" &&
          (message.attachments?.length ?? 0) > 0 ? (
          <div className={styles["message-file-attachments-wrapper"]}>
            {message.text ? (
              <p className={styles["message-text"]}>{message.text}</p>
            ) : null}
            {message.attachments?.map((attachment, idx) =>
              attachment.type === "audio" ||
              isAudioAttachmentUrl(attachment.src) ? (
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
                  className={styles["message-file-link"]}
                >
                  Файл ({Math.max(1, Math.round(attachment.size / 1024))} KB)
                </a>
              )
            )}
          </div>
        ) : hasInviteCard ? (
          <div className={styles["invite-wrapper"]}>
            <p className={styles["invite-text"]}>
              Вас пригласили на сервер «{invite?.serverName}»
            </p>
            <Button
              type="button"
              size="sm"
              className={styles["accept-invite-button"]}
              disabled={joiningInvite}
              onClick={() => void acceptInvite()}
            >
              {joiningInvite ? "Подключение..." : "Принять приглашение"}
            </Button>
          </div>
        ) : (
          <p className={styles["message-text"]}>{message.text}</p>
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
      className={
        failed
          ? styles["image-attachment--unavailable"]
          : styles["image-attachment"]
      }
      onClick={() => {
        if (!failed) onPreviewImage(src)
      }}
      aria-label={failed ? "Изображение недоступно" : "Открыть изображение"}
    >
      {failed ? (
        <div
          className={styles["image-attachment-fallback"]}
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
          className={styles["image-attachment__image"]}
        />
      )}
    </button>
  )
}