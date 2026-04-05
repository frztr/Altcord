import type { AuthPayload, AuthResult } from "@/app/custom/auth-type"
import { API_BASE_URL } from "@/lib/config"

type AuthTokensResponse = {
  accessToken: string
  refreshToken: string
  expiresAtUtc: string
}

function authUrl(path: "login" | "signup"): string {
  const base = API_BASE_URL.replace(/\/$/, "")
  return `${base}/auth/${path}`
}

function errorMessageFromBody(data: unknown, fallback: string): string {
  if (data && typeof data === "object") {
    const o = data as { error?: unknown; message?: unknown }
    if (typeof o.error === "string") return o.error
    if (typeof o.message === "string") return o.message
  }
  return fallback
}

export async function login(name: string, password: string): Promise<AuthResult> {
  try {
    const response = await fetch(authUrl("login"), {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ name, password }),
    })
    const data = (await response.json().catch(() => ({}))) as
      | AuthTokensResponse
      | Record<string, unknown>

    if (!response.ok) {
      return {
        success: false,
        message: errorMessageFromBody(data, "Ошибка входа"),
      }
    }

    const tokens = data as AuthTokensResponse
    const payload: AuthPayload = {
      token: tokens.accessToken,
      refreshToken: tokens.refreshToken,
      expiresAtUtc: tokens.expiresAtUtc,
      user: { id: "", username: name },
    }
    return { success: true, data: payload }
  } catch {
    return { success: false, message: "Сеть недоступна. Проверьте API-сервер." }
  }
}

export async function register(name: string, password: string): Promise<AuthResult> {
  try {
    const response = await fetch(authUrl("signup"), {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ name, password }),
    })
    const data = (await response.json().catch(() => ({}))) as
      | AuthTokensResponse
      | Record<string, unknown>

    if (!response.ok) {
      return {
        success: false,
        message: errorMessageFromBody(data, "Ошибка регистрации"),
      }
    }

    const tokens = data as AuthTokensResponse
    const payload: AuthPayload = {
      token: tokens.accessToken,
      refreshToken: tokens.refreshToken,
      expiresAtUtc: tokens.expiresAtUtc,
      user: { id: "", username: name },
    }
    return { success: true, data: payload }
  } catch(e) {
    console.error(e);
    return { success: false, message: "Сеть недоступна. Проверьте API-сервер." }
  }
}
