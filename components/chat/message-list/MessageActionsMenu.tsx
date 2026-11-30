import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/Select"
import { useAuthStore } from "@/hooks/auth/auth-state"
import type { UiMessage } from "./types"

type MessageActionsMenuProps = {
  message: UiMessage
  onForward?: (message: UiMessage) => void
  onReply?: (message: UiMessage) => void
  onDelete?: (message: UiMessage) => void
}

export function MessageActionsMenu({ message, onForward, onReply, onDelete }: MessageActionsMenuProps) {
  const selfId = useAuthStore((s) => s.user?.id ?? "")
  const canDelete =
    Boolean(onDelete && message.fromUserId) &&
    message.fromUserId!.trim().toLowerCase() === selfId.trim().toLowerCase()
  return (
    <div className="absolute top-2 right-2 opacity-0 transition-opacity group-hover:opacity-100">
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
          className="h-7 min-w-8 border-transparent bg-transparent px-2 text-muted-foreground shadow-none hover:bg-accent/40 hover:text-foreground [&_svg]:hidden"
        >
          <SelectValue placeholder="..." />
        </SelectTrigger>
        <SelectContent align="end" position="popper">
          {onReply ? <SelectItem value="reply">Ответить</SelectItem> : null}
          {onForward ? <SelectItem value="forward">Переслать</SelectItem> : null}
          {canDelete ? <SelectItem value="delete">Удалить</SelectItem> : null}
        </SelectContent>
      </Select>
    </div>
  )
}
