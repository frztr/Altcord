import { UiMessage } from "@/app/custom/ui-message-type"

export const useMessageMetadataView = ({message}:{message:UiMessage}) => {

  const timestamp = (() => {
    if (!message.sentAt) return undefined
    const parsed = new Date(message.sentAt)
    if (Number.isNaN(parsed.getTime())) return undefined
    return parsed.toLocaleString(undefined, {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    })
  })()
  
  return {
    timestamp,
  }
}