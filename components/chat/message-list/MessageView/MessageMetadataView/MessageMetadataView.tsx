import { UiMessage } from "@/app/custom/ui-message-type"
import { useMessageMetadataView } from "@/components/chat/message-list/MessageView/MessageMetadataView/useMessageMetadataView"
import styles from "./MessageMetadataView.module.css"

export const MessageMetadataView = ({ message }: { message: UiMessage }) => {
  const metadata = useMessageMetadataView({ message })

  return (
    <div className={styles["message-header"]}>
      <span className={styles["message__author"]}>{message.author}</span>
      <span className={styles["message__timestamp"]} title={metadata.timestamp}>
        {message.time}
      </span>
      {message.edited ? (
        <span className={styles["message--edited"]}>(изменено)</span>
      ) : null}
    </div>
  )
}
