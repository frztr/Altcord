import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { ResultSet, SimpleUserDto, UserInfoDto } from "@/lib/api/dto"
export async function fetchUserInfo(): Promise<UserInfoDto> {
  const res = await apiRequest(endpoints.users.getInfo, { method: "GET" })
  if (!res.ok) {
    throw new Error(await readApiErrorMessage(res))
  }
  return res.json() as Promise<UserInfoDto>
}
export async function searchUsers(
  username: string,
  skip = 0,
  take = 50,
): Promise<ResultSet<SimpleUserDto>> {
  const q = new URLSearchParams({
    username,
    skip: String(skip),
    take: String(take),
  })
  const res = await apiRequest(`${endpoints.users.search}?${q.toString()}`, {
    method: "GET",
  })
  if (!res.ok) {
    throw new Error(await readApiErrorMessage(res))
  }
  return res.json() as Promise<ResultSet<SimpleUserDto>>
}