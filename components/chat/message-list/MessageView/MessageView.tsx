import { ImageAttachment } from "@/components/chat/message-list/MessageView/AttachmentViews/ImageAttachmentView/ImageAttachmentView"
import { MessageInvitationView } from "@/components/chat/message-list/MessageView/MessageInvitationView/MessageInvitationView"
import { FileAttachmentView } from "@/components/chat/message-list/MessageView/AttachmentViews/FileAttachmentView/FileAttachmentView"
import { MessageMetadataView } from "@/components/chat/message-list/MessageView/MessageMetadataView/MessageMetadataView"
import { useMessageView } from "@/components/chat/message-list/MessageView/useMessageView"
import { AudioAttachmentPlayer } from "../AudioAttachmentPlayer/AudioAttachmentPlayer"
import type { UiMessage } from "../types"
import styles from "./MessageView.module.css"

type MessageViewProps = {
  message: UiMessage
  showAuthorHeader: boolean
  onReplyTagClick: () => void
}

export function MessageView({
  message,
  showAuthorHeader,
  onReplyTagClick,
}: MessageViewProps) {
  const { invite } = useMessageView({ message })

  return (
    <div className={styles["message-wrapper"]}>
      {showAuthorHeader && <MessageMetadataView message={message} />}
      {message.forwarded && (
        <div className={styles["message--forwarded"]}>
          переслано от{" "}
          {message.forwardedFromAuthor ?? "неизвестный пользователь"}
        </div>
      )}
      <div className={styles["message-body"]}>
        {message.replyToId ? (
          <button
            type="button"
            className={styles["message-reply-button"]}
            onClick={() => onReplyTagClick()}
          >
            <span className={styles["message-reply-button__title"]}>
              Ответ на {message.replyToAuthor ?? "сообщение"}
            </span>
            <span className={styles["message-reply-button__text"]}>
              {message.replyToText ?? "Перейти к сообщению"}
            </span>
          </button>
        ) : null}
        <div className={styles["message-attachments-wrapper"]}>
          {message.text && !invite ? (
            <p className={styles["message-text"]}>{message.text}</p>
          ) : null}
          {message.attachments?.map((attachment, idx) => {
            let attachmentView = <></>
            switch (message.kind) {
              case "image":
                attachmentView = (
                  <ImageAttachment
                    key={`${message.id}-img-${idx}`}
                    src={attachment.src}
                  />
                )
                break
              case "file":
                attachmentView = (
                  <FileAttachmentView
                    attachment={attachment}
                    key={`message-${message.id}-file-attachment-${idx}`}
                  />
                )
                break
              case "audio":
                attachmentView = (
                  <AudioAttachmentPlayer
                    key={`${message.id}-audio-${idx}`}
                    src={attachment.src}
                  />
                )
                break
            }
            return attachmentView
          })}
          {invite && <MessageInvitationView invite={invite} />}
        </div>
      </div>
    </div>
  )
}
