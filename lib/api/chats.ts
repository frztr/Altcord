import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { CreateGroupChatRequestDto, CreatedGroupChatDto } from "@/lib/api/dto"

export async function createGroupChat(
  payload: CreateGroupChatRequestDto,
): Promise<CreatedGroupChatDto> {
  const trimmedTitle = payload.title.trim()
  if (!trimmedTitle) {
    throw new Error("Введите название группы")
  }
  if (payload.userIds.length < 2) {
    throw new Error("Для группы выберите минимум 2 пользователей")
  }

  const res = await apiRequest(endpoints.chats.createGroup, {
    method: "POST",
    body: JSON.stringify({
      title: trimmedTitle,
      userIds: payload.userIds
    }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<CreatedGroupChatDto>
}
