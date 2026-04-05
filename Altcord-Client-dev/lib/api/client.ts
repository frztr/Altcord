import { API_BASE_URL } from "@/lib/config"
import { useAuthStore } from "@/hooks/auth/auth-state"

function baseUrl(): string {
  return API_BASE_URL.replace(/\/$/, "")
}

export async function readApiErrorMessage(response: Response): Promise<string> {
  const text = await response.text()
  if (!text) return response.statusText || "Request failed"
  try {
    const j = JSON.parse(text) as { error?: string; message?: string }
    if (typeof j.error === "string") return j.error
    if (typeof j.message === "string") return j.message
  } catch {
    /* не JSON */
  }
  return text
}

export type ApiRequestOptions = RequestInit & {
  auth?: boolean
  token?: string | null
}

export async function apiRequest(
  path: string,
  init: ApiRequestOptions = {},
): Promise<Response> {
  const url = `${baseUrl()}${path.startsWith("/") ? path : `/${path}`}`
  const headers = new Headers(init.headers)
  const useAuth = init.auth !== false
  const token = init.token ?? useAuthStore.getState().token
  if (useAuth && token) {
    headers.set("Authorization", `Bearer ${token}`)
  }
  if (
    init.body &&
    typeof init.body === "string" &&
    !headers.has("Content-Type")
  ) {
    headers.set("Content-Type", "application/json")
  }
  const { auth: _auth, token: _token, ...fetchInit } = init
  void _auth
  void _token
  return fetch(url, { ...fetchInit, headers })
}
