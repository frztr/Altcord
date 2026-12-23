import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/Select"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import type { UiMessage } from "../types"
import styles from "./MessageActionsToggleMenu.module.css"

type MessageActionsMenuProps = {
  message: UiMessage
  onForward?: (message: UiMessage) => void
  onReply?: (message: UiMessage) => void
  onDelete?: (message: UiMessage) => void
}

export function MessageActionsToggleMenu({ message, onForward, onReply, onDelete }: MessageActionsMenuProps) {
  const selfId = useAuthStore((s) => s.user?.id ?? "")
  const canDelete =
    Boolean(onDelete && message.fromUserId) &&
    message.fromUserId!.trim().toLowerCase() === selfId.trim().toLowerCase()
  return (
    <div className={styles["message-actions-toggle-menu-wrapper"]}>
      <Select
        value=""
        onValueChange={(value) => {
          if (value === "reply") onReply?.(message)
          if (value === "forward") onForward?.(message)
          if (value === "delete") onDelete?.(message)
        }}
      >
        <SelectTrigger
          size="sm"
          className={styles["message-actions-toggle-menu__show-button"]}
        >
          <SelectValue placeholder="..." />
        </SelectTrigger>
        <SelectContent align="end" position="popper">
          {onReply ? <SelectItem value="reply">Ответить</SelectItem> : null}
          {onForward ? (
            <SelectItem value="forward">Переслать</SelectItem>
          ) : null}
          {canDelete ? <SelectItem value="delete">Удалить</SelectItem> : null}
        </SelectContent>
      </Select>
    </div>
  )
}