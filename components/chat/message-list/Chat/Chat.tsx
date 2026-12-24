import { MessageActionsToggleMenu } from "@/components/chat/message-list/MessageView/MessageActionsToggleMenu/MessageActionsToggleMenu"
import { MessageView } from "@/components/chat/message-list/MessageView/MessageView"
import styles from "./Chat.module.css"
import { ChatProps, useChat } from "@/components/chat/message-list/Chat/useChat"

export default function Chat(props: ChatProps) {
  const {
    highlightedId,
    containerRef,
    orderedMessages,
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

                  <MessageView
                    message={message}
                    showAuthorHeader={message.showAuthorHeader}
                    onReplyTagClick={() => message.replyToId && scrollToMessage(message.replyToId)}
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
    </div>
  )
}
