"use client"

import { Button } from "@/components/ui/button"
import type { SimpleUserDto } from "@/lib/api/dto"
import EmptyLine from "@/components/navigation/new-chats-friends/empty-line"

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
    <ul className="space-y-2">
      {users.map((u) => (
        <li
          key={u.id}
          className="flex flex-col gap-2 rounded-md border border-border/60 bg-muted/20 p-2 sm:flex-row sm:items-center sm:justify-between"
        >
          <span className="min-w-0 truncate text-sm font-medium">{u.name}</span>
          {mode === "incoming" ? (
            <div className="flex shrink-0 flex-wrap gap-1.5">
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
                variant="outline"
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
              variant="outline"
              className="shrink-0"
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
