import Image from "next/image"
import { MessageActionsToggleMenu } from "@/components/chat/message-list/MessageActionsToggleMenu/MessageActionsToggleMenu"
import { MessageContent } from "../MessageContent/MessageContent"
import styles from "./Chat.module.css"
import { ChatProps, useChat } from "@/components/chat/message-list/Chat/useChat"

export default function Chat(props: ChatProps) {
  const {
    highlightedId,
    containerRef,
    orderedMessages,
    previewImageSrc,
    previewImageFailed,
    handlePreviewImage,
    setPreviewImageSrc,
    setPreviewImageFailed,
    handleScroll,
    scrollToMessage,
    onReply,
    onForward,
    onDelete
  } = useChat(props)

  return (
    <div ref={containerRef} onScroll={handleScroll} className={styles["chat"]}>
      <div className={styles["chat-content"]}>
        {orderedMessages.length === 0 ? (
          <p className={styles["chat-warning--empty"]}>Нет сообщений</p>
        ) : null}
        {orderedMessages.map(
          (message,index) => {
            return (
              <div key={`${message.id}-${index}`}>
                <article
                  data-message-id={message.id}
                  className={`${styles["message"]} ${message.showAuthorHeader ? styles["message--with-header"] : styles["message-continuation"]} ${highlightedId === message.id ? styles["message--highlighted"] : ""}`}
                >
                  {message.showAuthorHeader ? (
                    <div className={styles["message-author-avatar"]}>
                      {message.author.slice(0, 2).toUpperCase()}
                    </div>
                  ) : (
                    <div className={styles["message-author-avatar-space"]} />
                  )}

                  <MessageContent
                    message={message}
                    showAuthorHeader={message.showAuthorHeader}
                    scrollToMessage={scrollToMessage}
                    onPreviewImage={handlePreviewImage}
                  />

                  <MessageActionsToggleMenu
                    message={message}
                    onForward={onForward}
                    onReply={onReply}
                    onDelete={onDelete}
                  />
                </article>
              </div>
            )
          }
        )}
      </div>
      {previewImageSrc ? (
        <div
          className={styles["chat-preview-overlay"]}
          onClick={() => setPreviewImageSrc(null)}
        >
          {previewImageFailed ? (
            <div
              className={styles["chat-preview-fallback"]}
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
              className={styles["chat-preview-image"]}
              onClick={(e) => e.stopPropagation()}
            />
          )}
        </div>
      ) : null}
    </div>
  )
}
