export type MessageAttachment = {
  type: "image" | "file" | "audio"
  src: string
  size: number
}

export type ServerMessageHistoryItem = {
  id: string
  fromUserId: string
  author?: string
  text: string
  dateTimeSent?: string
  kind: "text" | "image" | "file" | "audio"
  attachments?: MessageAttachment[]
}

export type ChatMessageJson = {
  id: string
  fromUserId: string
  dateTimeSent?: string
  kind: string
  text: string | null
  author?: string | null
  userName?: string | null
  fromUserName?: string | null
  attachments: MessageAttachment[]
}

export type SendMessageOptions = {
  exactText?: boolean
}
