import type { SimpleChatDto } from "@/lib/api/dto"

function norm(v: string | null | undefined) {
  return (v ?? "").trim().toLowerCase()
}

/**
 * Находит личный диалог с другом или любой чат, где есть оба участника.
 * Совпадает с логикой приглашения друга на сервер (создание ЛС через /chat/send).
 */
export function findChatWithFriendUser(
  chats: SimpleChatDto[],
  selfUserId: string,
  friendId: string,
  friendName?: string,
): SimpleChatDto | undefined {
  const me = norm(selfUserId)
  const target = norm(friendId)

  const dialogue = chats.find((c) => {
    if ((c.chatType ?? "").toLowerCase() !== "dialogue") return false
    const ids = c.users.map((u) => norm(u.id))
    return ids.length === 2 && ids.includes(me) && ids.includes(target)
  })
  if (dialogue) return dialogue

  const any = chats.find((c) => {
    const ids = c.users.map((u) => norm(u.id))
    return ids.includes(me) && ids.includes(target)
  })
  if (any) return any

  if (friendName) {
    const byName = chats.find((c) =>
      c.users.some((u) => norm(u.name) === norm(friendName)),
    )
    if (byName) return byName
  }

  return undefined
}
