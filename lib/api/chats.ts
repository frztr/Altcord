import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type {
  AddUserToGroupRequestDto,
  CreateGroupChatRequestDto,
  CreatedGroupChatDto,
  LeaveGroupRequestDto,
} from "@/lib/api/dto"

export async function createGroupChat(
  payload: CreateGroupChatRequestDto,
): Promise<CreatedGroupChatDto> {
  if (payload.userIds.length < 1) {
    throw new Error("Для группы выберите минимум 1 пользователя")
  }

  const res = await apiRequest(endpoints.chats.createGroup, {
    method: "POST",
    body: JSON.stringify({
      userIds: payload.userIds,
    }),
  })

  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<CreatedGroupChatDto>
}

export async function leaveGroupChat(payload: LeaveGroupRequestDto): Promise<void> {
  const res = await apiRequest(endpoints.chats.leaveGroup, {
    method: "POST",
    body: JSON.stringify({
      groupId: payload.groupId,
    }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function addUserToGroup(payload: AddUserToGroupRequestDto): Promise<void> {
  const res = await apiRequest(endpoints.chats.addUserToGroup, {
    method: "POST",
    body: JSON.stringify({
      groupId: payload.groupId,
      userId: payload.userId,
    }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}
