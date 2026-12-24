import { useAuthStore } from "@/hooks/auth/useAuthState"
import {
  MessageActionsMenuProps
} from "@/components/chat/message-list/MessageView/MessageActionsToggleMenu/MessageActionsToggleMenu"

export const useMessageActionToggleMenu = ({
  message,
  onDelete,
}: MessageActionsMenuProps) => {
  const selfId = useAuthStore((s) => s.user?.id ?? "")
  const canDelete =
    Boolean(onDelete && message.fromUserId) &&
    message.fromUserId!.trim().toLowerCase() === selfId.trim().toLowerCase()

  return {
    canDelete,
  }
}