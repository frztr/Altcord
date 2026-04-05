import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { FriendRequestsDto, ResultSet, SimpleUserDto } from "@/lib/api/dto"

export async function fetchFriends(
  skip = 0,
  take = 100,
): Promise<ResultSet<SimpleUserDto>> {
  const q = new URLSearchParams({ skip: String(skip), take: String(take) })
  const res = await apiRequest(`${endpoints.friends.get}?${q}`, {
    method: "GET",
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<ResultSet<SimpleUserDto>>
}

export async function fetchFriendRequests(): Promise<FriendRequestsDto> {
  const res = await apiRequest(endpoints.friends.requests, { method: "GET" })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<FriendRequestsDto>
}

export async function sendFriendRequest(toUserId: string): Promise<void> {
  const res = await apiRequest(endpoints.friends.sendRequest, {
    method: "POST",
    body: JSON.stringify({ toUserId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function removeFriend(otherUserId: string): Promise<void> {
  const res = await apiRequest(endpoints.friends.delete, {
    method: "POST",
    body: JSON.stringify({ otherUserId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function acceptInvite(fromUserId: string): Promise<void> {
  const res = await apiRequest(endpoints.friends.acceptInvite, {
    method: "POST",
    body: JSON.stringify({ fromUserId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function declineInvite(fromUserId: string): Promise<void> {
  const res = await apiRequest(endpoints.friends.declineInvite, {
    method: "POST",
    body: JSON.stringify({ fromUserId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function cancelInvite(toUserId: string): Promise<void> {
  const res = await apiRequest(endpoints.friends.cancelInvite, {
    method: "POST",
    body: JSON.stringify({ toUserId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}