import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import type { UiMessage } from "./types"

type MessageActionsMenuProps = {
  message: UiMessage
  deleteBusyId?: string | null
  onEdit?: (messageId: string, nextText: string) => void
  onForward?: (message: UiMessage) => void
  onReply?: (message: UiMessage) => void
  onDelete?: (messageId: string) => void
  beginEdit: (message: UiMessage) => void
}

export function MessageActionsMenu({
  message,
  deleteBusyId,
  onEdit,
  onForward,
  onReply,
  onDelete,
  beginEdit,
}: MessageActionsMenuProps) {
  return (
    <div className="absolute top-2 right-2 opacity-0 transition-opacity group-hover:opacity-100">
      <div className="rounded-md border border-border bg-background/95 p-0.5 shadow-sm">
        <Select
          value=""
          onValueChange={(value) => {
            if (value === "edit") beginEdit(message)
            if (value === "reply") onReply?.(message)
            if (value === "forward") onForward?.(message)
            if (value === "delete") {
              const confirmed = window.confirm("Удалить это сообщение?")
              if (confirmed) onDelete?.(message.id)
            }
          }}
        >
          <SelectTrigger size="sm" className="h-7 min-w-8 px-2 [&_svg]:hidden">
            <SelectValue placeholder="..." />
          </SelectTrigger>
          <SelectContent align="end" position="popper">
            {onReply ? <SelectItem value="reply">Ответить</SelectItem> : null}
            {message.deletable && onEdit ? (
              <SelectItem value="edit">Редактировать</SelectItem>
            ) : null}
            {onForward ? <SelectItem value="forward">Переслать</SelectItem> : null}
            {message.deletable && onDelete ? (
              <SelectItem value="delete" disabled={deleteBusyId === message.id}>
                Удалить
              </SelectItem>
            ) : null}
          </SelectContent>
        </Select>
      </div>
    </div>
  )
}
