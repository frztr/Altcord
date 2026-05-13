import type { ServerMemberDto, SimpleChatDto, SimpleUserDto } from "@/lib/api/dto"

function normalizeUserId(id: string): string {
  return id.trim().toLowerCase()
}

export type VoiceMemberBrief = { id: string; name: string }

export type ResolveSenderDisplayNameArgs = {
  fromUserId: string
  author?: string | null
  chat?: SimpleChatDto
  friends: SimpleUserDto[]
  serverMembers?: ServerMemberDto[] | undefined
  /** Голосовая сессия: id часто совпадает с user id сервера */
  voiceMembers?: VoiceMemberBrief[] | undefined
}

/**
 * Имя отправителя для уведомлений и превью, если в событии нет поля author.
 */
export function resolveSenderDisplayName({
  fromUserId,
  author,
  chat,
  friends,
  serverMembers,
  voiceMembers,
}: ResolveSenderDisplayNameArgs): string {
  const fromAuthor = (author ?? "").trim()
  if (fromAuthor) return fromAuthor
  const id = normalizeUserId(fromUserId)
  if (!id) return "Пользователь"
  const fromServer = serverMembers?.find((m) => normalizeUserId(m.id) === id)?.name?.trim()
  if (fromServer) return fromServer
  const fromVoice = voiceMembers?.find((m) => normalizeUserId(m.id) === id)?.name?.trim()
  if (fromVoice) return fromVoice
  const fromChat = chat?.users?.find((u) => normalizeUserId(u.id) === id)?.name?.trim()
  if (fromChat) return fromChat
  const fromFriend = friends.find((f) => normalizeUserId(f.id) === id)?.name?.trim()
  if (fromFriend) return fromFriend
  return "Пользователь"
}
