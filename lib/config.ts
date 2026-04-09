const DEFAULT_API_BASE_URL = "http://localhost:8080"
declare global {
  interface Window {
    __ALTORD_API_BASE__?: string
  }
}
export function getApiBaseUrl(): string {
  if (typeof window !== "undefined") {
    const v = window.__ALTORD_API_BASE__
    if (typeof v === "string" && v.length > 0) return v
    return DEFAULT_API_BASE_URL
  }
  return (
    process.env.API_BASE_URL ??
    process.env.NEXT_PUBLIC_API_BASE_URL ??
    DEFAULT_API_BASE_URL
  )
}