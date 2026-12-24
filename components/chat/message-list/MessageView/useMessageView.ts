import { UiMessage } from "@/app/custom/ui-message-type"

function parseServerInviteText(
  text: string
): { serverName: string; inviteLinkId: string } | null {
  const trimmed = text.trim()
  const match = trimmed.match(
    /^приглашение на сервер\s+"([^"]+)"\s+([a-f0-9-]{36})$/i
  )
  if (!match) return null
  return { serverName: match[1], inviteLinkId: match[2] }
}

export const useMessageView = ({ message }: { message: UiMessage }) => {
  const invite =
    message.kind === "text" ? parseServerInviteText(message.text) : null

  return {
    invite,
  }
}
