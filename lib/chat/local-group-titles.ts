const GROUP_TITLES_STORAGE_KEY = "altcord.groupTitles.v1"

function canUseStorage(): boolean {
  return typeof window !== "undefined" && typeof localStorage !== "undefined"
}

function readMap(): Record<string, string> {
  if (!canUseStorage()) return {}
  try {
    const raw = localStorage.getItem(GROUP_TITLES_STORAGE_KEY)
    if (!raw) return {}
    const parsed = JSON.parse(raw) as unknown
    if (!parsed || typeof parsed !== "object") return {}
    return parsed as Record<string, string>
  } catch {
    return {}
  }
}

function writeMap(map: Record<string, string>): void {
  if (!canUseStorage()) return
  try {
    localStorage.setItem(GROUP_TITLES_STORAGE_KEY, JSON.stringify(map))
  } catch {
  }
}

export function setLocalGroupTitle(groupId: string, title: string): void {
  const trimmedTitle = title.trim()
  if (!trimmedTitle) return
  const map = readMap()
  map[groupId] = trimmedTitle
  writeMap(map)
}

export function getLocalGroupTitle(groupId: string): string | null {
  const map = readMap()
  const title = map[groupId]
  if (typeof title !== "string") return null
  const trimmed = title.trim()
  return trimmed.length > 0 ? trimmed : null
}
