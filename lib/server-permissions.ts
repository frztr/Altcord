import type { UserServerDto } from "@/lib/api/dto"

const OWNED_SERVER_IDS_LS_KEY = "altcord.owned-servers.v1"

function normalizeId(value: string | null | undefined): string {
  return (value ?? "").trim().toLowerCase()
}

function readOwnedServerIds(): Set<string> {
  if (typeof window === "undefined") return new Set()
  try {
    const raw = localStorage.getItem(OWNED_SERVER_IDS_LS_KEY)
    if (!raw) return new Set()
    const parsed = JSON.parse(raw) as unknown
    if (!Array.isArray(parsed)) return new Set()
    return new Set(
      parsed
        .filter((x): x is string => typeof x === "string")
        .map((x) => normalizeId(x))
        .filter(Boolean),
    )
  } catch {
    return new Set()
  }
}

export function rememberOwnedServer(serverId: string): void {
  if (typeof window === "undefined") return
  const id = normalizeId(serverId)
  if (!id) return
  const ids = readOwnedServerIds()
  ids.add(id)
  localStorage.setItem(OWNED_SERVER_IDS_LS_KEY, JSON.stringify([...ids]))
}

function readServerStringField(server: UserServerDto, keys: string[]): string {
  const raw = server as unknown as Record<string, unknown>
  for (const key of keys) {
    const value = raw[key]
    if (typeof value === "string" && value.trim().length > 0) return value
  }
  return ""
}

function readServerBoolField(server: UserServerDto, keys: string[]): boolean | null {
  const raw = server as unknown as Record<string, unknown>
  for (const key of keys) {
    const value = raw[key]
    if (typeof value === "boolean") return value
    if (typeof value === "number") {
      if (value === 1) return true
      if (value === 0) return false
    }
    if (typeof value === "string") {
      const normalized = value.trim().toLowerCase()
      if (normalized === "true" || normalized === "1") return true
      if (normalized === "false" || normalized === "0") return false
    }
  }
  return null
}

export function canDeleteServer(server: UserServerDto | undefined, selfUserId: string): boolean {
  if (!server) return false

  const ownFlag = readServerBoolField(server, [
    "isOwner",
    "IsOwner",
    "isCreator",
    "IsCreator",
    "canDelete",
    "CanDelete",
  ])
  if (ownFlag === true) return true
  if (ownFlag === false) return false

  const ownerId = readServerStringField(server, [
    "ownerId",
    "OwnerId",
    "serverOwnerId",
    "ServerOwnerId",
    "creatorId",
    "CreatorId",
    "createdByUserId",
    "CreatedByUserId",
    "ownerUserId",
    "OwnerUserId",
    "createdBy",
    "CreatedBy",
    "userId",
    "UserId",
  ])

  const normalizedSelf = normalizeId(selfUserId)
  if (ownerId && normalizeId(ownerId) === normalizedSelf) return true

  return readOwnedServerIds().has(normalizeId(server.id))
}
