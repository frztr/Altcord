import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { ResultSet, SimpleUserDto, UserInfoDto } from "@/lib/api/dto"

function buildSearchCaseVariants(username: string): string[] {
  const trimmed = username.trim()
  if (!trimmed) return [trimmed]
  const firstUpper = trimmed.charAt(0).toUpperCase() + trimmed.slice(1).toLowerCase()
  return [...new Set([trimmed, trimmed.toLowerCase(), trimmed.toUpperCase(), firstUpper])]
}

async function requestUserSearch(
  username: string,
  skip: number,
  take: number,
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
  const normalized = username.trim()
  const first = await requestUserSearch(normalized, skip, take)

  // Temporary frontend fallback for case-sensitive backend search.
  if (first.items.length > 0) return first

  const variants = buildSearchCaseVariants(normalized).filter((x) => x !== normalized)
  if (variants.length === 0) return first

  const attempts = await Promise.allSettled(
    variants.map((variant) => requestUserSearch(variant, skip, take)),
  )

  const mergedById = new Map(first.items.map((user) => [user.id, user]))
  for (const attempt of attempts) {
    if (attempt.status !== "fulfilled") continue
    for (const user of attempt.value.items) {
      mergedById.set(user.id, user)
    }
  }

  const mergedItems = [...mergedById.values()]
  return {
    items: mergedItems,
    total: mergedItems.length,
  }
}