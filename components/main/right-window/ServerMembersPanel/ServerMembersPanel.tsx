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
      <div key={m.id} className={styles.row}>
        <div className={styles.avatar}>{initials}</div>
        <div className={styles.content}>
          <span className={styles.name}>{m.name}</span>
        </div>
      </div>
    )
  }

  return (
    <div className={styles.root}>
      <h3 className={styles.title}>{title}</h3>
      {members.length === 0 ? (
        <p className={styles.empty}>Нет участников</p>
      ) : null}
      <ul className={styles.list}>{online.map(renderRow)}</ul>
      {offline.length > 0 && (
        <ul className={styles.list}>{offline.map(renderRow)}</ul>
      )}
    </div>
  )
}
