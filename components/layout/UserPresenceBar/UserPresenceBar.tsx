import { UserVoicePanel } from "@/components/main/UserVoicePanel/UserVoicePanel"
import styles from "./UserPresenceBar.module.css"

type UserPresenceBarProps = {
  username: string
  className?: string
}

export default function UserPresenceBar({
  username,
  className = "",
}: UserPresenceBarProps) {
  return (
    <div className={`${styles.root} ${className}`.trim()}>
      <span className={styles.username}>{username}</span>
      <UserVoicePanel />
    </div>
  )
}
