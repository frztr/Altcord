export type UiAttachment = {
  type: "image" | "file" | "audio"
  src: string
  size: number
}

export type UiMessage = {
  kind?: "text" | "image" | "file" | "audio"
  attachments?: UiAttachment[]
  id: string
  author: string
  text: string
  time: string
  sentAt?: string
  deletable?: boolean
  edited?: boolean
  forwarded?: boolean
  forwardedFromAuthor?: string
  replyToId?: string
  replyToAuthor?: string
  replyToText?: string
}
