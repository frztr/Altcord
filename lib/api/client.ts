import { getApiBaseUrl } from "../config"
import { useAuthStore } from "@/hooks/auth/auth-state"

function baseUrl(): string {
  return getApiBaseUrl().replace(/\/$/, "")
}

function normalizePath(path: string): string {
  return path.startsWith("/") ? path : `/${path}`
}

function buildApiFallbackUrl(url: URL): URL | null {
  const pathname = url.pathname
  if (pathname === "/api" || pathname.startsWith("/api/")) {
    const withoutApi = pathname.replace(/^\/api(?=\/|$)/, "") || "/"
    return new URL(`${withoutApi}${url.search}`, url.origin)
  }
  return new URL(`/api${pathname}${url.search}`, url.origin)
}

export async function readApiErrorMessage(response: Response): Promise<string> {
  const text = await response.text()
  if (!text) return response.statusText || "Request failed"
  try {
    const j = JSON.parse(text) as { error?: string; message?: string }
    if (typeof j.error === "string") return j.error
    if (typeof j.message === "string") return j.message
  } catch {
  }
  return text
}

export type ApiRequestOptions = RequestInit & {
  auth?: boolean
  token?: string | null
}

export type FormPayloadValue =
  | string
  | number
  | boolean
  | Blob
  | File
  | null
  | undefined

export type FormPayload = Record<string, FormPayloadValue>

export function toFormData(payload: FormPayload): FormData {
  const form = new FormData()

  for (const [key, value] of Object.entries(payload)) {
    if (value === null || value === undefined) continue

    if (typeof value === "object" && value instanceof Blob) {
      form.append(key, value)
    } else {
      form.append(key, String(value))
    }
  }

  return form
}

export async function apiRequest(
  path: string,
  init: ApiRequestOptions = {},
): Promise<Response> {
  const url = `${baseUrl()}${normalizePath(path)}`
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

  let response = await fetch(url, { ...fetchInit, headers })
  if (response.status === 404) {
    try {
      const fallbackUrl = buildApiFallbackUrl(new URL(url))
      if (fallbackUrl && fallbackUrl.toString() !== url) {
        response = await fetch(fallbackUrl.toString(), { ...fetchInit, headers })
      }
    } catch {
    }
  }

  if (useAuth && response.status === 401) {
    // централизованный logout чтобы не держать протухшую сессию в сторе
    const { logout } = useAuthStore.getState()
    logout()
  }

  return response
}

export async function apiRequestForm(
  path: string,
  payload: FormPayload,
  init: ApiRequestOptions = {},
): Promise<Response> {
  return apiRequest(path, {
    ...init,
    body: toFormData(payload),
  })
}