import type { ServerMemberDto } from "@/lib/api/dto"
import styles from "./ServerMembersPanel.module.css"

type ServerMembersPanelProps = {
  title?: string
  members: ServerMemberDto[]
}

export default function ServerMembersPanel({
  title,
  members,
}: ServerMembersPanelProps) {
  const online = members.filter((m) => m.isOnline)
  const offline = members.filter((m) => !m.isOnline)

  const renderRow = (m: ServerMemberDto) => {
    const initials = (m.name || "??").slice(0, 2).toUpperCase()

    return (
      <div key={m.id} className={styles["server-member-card"]}>
        <div className={styles["server-member-card__avatar"]}>{initials}</div>
        <div className={styles["server-member-card-content"]}>
          <span className={styles["server-member__username"]}>{m.name}</span>
        </div>
      </div>
    )
  }

  return (
    <div className={styles["server-members-panel"]}>
      <h3 className={styles["server-title"]}>{title}</h3>
      {members.length === 0 ? (
        <p className={styles["server-members-list-empty-message"]}>
          Нет участников
        </p>
      ) : null}
      <ul className={styles["server-members-list"]}>{online.map(renderRow)}</ul>
      {offline.length > 0 && (
        <ul className={styles["server-members-list"]}>
          {offline.map(renderRow)}
        </ul>
      )}
    </div>
  )
}
