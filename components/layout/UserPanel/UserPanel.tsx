import { UserVoicePanel } from "@/components/main/UserVoicePanel/UserVoicePanel"
import styles from "./UserPanel.module.css"

type UserPanelProps = {
  username: string
}

export default function UserPanel({
  username,
}: UserPanelProps) {
  return (
    <div className={styles["user-panel"]}>
      <span className={styles["user-panel__username"]}>{username}</span>
      <UserVoicePanel />
    </div>
  )
}
