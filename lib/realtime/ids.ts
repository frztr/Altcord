
export function unwrapGuid(raw: unknown): string | null {
  if (typeof raw === "string" && raw.length > 0) return raw.trim()
  if (!raw || typeof raw !== "object") return null
  const o = raw as Record<string, unknown>
  const v = o.value ?? o.Value
  if (typeof v === "string" && v.length > 0) return v.trim()
  if (v && typeof v === "object") return unwrapGuid(v)
  return null

}


