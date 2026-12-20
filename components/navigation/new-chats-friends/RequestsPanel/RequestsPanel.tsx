"use client"

import { Button } from "@/components/ui/Button"
import type { SimpleUserDto } from "@/lib/api/dto"
import EmptyLine from "../EmptyLine/EmptyLine"
import styles from "./RequestsPanel.module.css"

type RequestsPanelProps = {
  mode: "incoming" | "outgoing"
  users: SimpleUserDto[]
  busyId: string | null
  onAccept?: (id: string) => void
  onDecline?: (id: string) => void
  onCancel?: (id: string) => void
}

export default function RequestsPanel({
  mode,
  users,
  busyId,
  onAccept,
  onDecline,
  onCancel,
}: RequestsPanelProps) {
  if (users.length === 0) {
    return (
      <EmptyLine>
        {mode === "incoming" ? "Нет входящих заявок" : "Нет исходящих заявок"}
      </EmptyLine>
    )
  }

  return (
    <ul className={styles["friend-request-list"]}>
      {users.map((u) => (
        <li key={u.id} className={styles["friend-request"]}>
          <span className={styles["friend-request__username"]}>{u.name}</span>
          {mode === "incoming" ? (
            <div className={styles["friend-request-actions"]}>
              <Button
                type="button"
                size="xs"
                disabled={busyId === u.id}
                onClick={() => onAccept?.(u.id)}
              >
                Принять
              </Button>
              <Button
                type="button"
                size="xs"
                variant="default"
                disabled={busyId === u.id}
                onClick={() => onDecline?.(u.id)}
              >
                Отклонить
              </Button>
            </div>
          ) : (
            <Button
              type="button"
              size="xs"
              variant="default"
              className={styles["cancel-button"]}
              disabled={busyId === u.id}
              onClick={() => onCancel?.(u.id)}
            >
              Отменить
            </Button>
          )}
        </li>
      ))}
    </ul>
  )
}
