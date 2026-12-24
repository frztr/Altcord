import { Button } from "@/components/ui/Button"
import styles from "./MessageInvitationView.module.css"
import {
  Invite,
  useMessageInvitationView,
} from "@/components/chat/message-list/MessageView/MessageInvitationView/useMessageInvitationView"

export const MessageInvitationView = ({ invite }: { invite: Invite }) => {
  const { serverName, isJoining, acceptInvite } = useMessageInvitationView({
    invite,
  })

  return <div className={styles["invite-wrapper"]}>
    <p className={styles["invite-text"]}>
      Вас пригласили на сервер «{serverName}»
    </p>
    <Button
      type="button"
      size="sm"
      className={styles["accept-invite-button"]}
      disabled={isJoining}
      onClick={acceptInvite}
    >
      {isJoining ? "Подключение..." : "Принять приглашение"}
    </Button>
  </div>
}
