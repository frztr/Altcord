import type { AuthPayload, AuthResult } from "@/app/custom/auth-type"
import type { AuthTokensResponse } from "@/app/custom/api-dto-type"
import { getApiBaseUrl } from "./config"

function authUrl(path: "login" | "signup"): string {
  const base = getApiBaseUrl().replace(/\/$/, "")
  return `${base}/auth/${path}`
}

function errorMessageFromBody(data: unknown, fallback: string): string {
  const normalize = (message: string): string => {
    const lower = message.trim().toLowerCase()
    if (!lower) return fallback
    if (
      lower.includes("invalid login or password") ||
      lower.includes("invalid username or password")
    ) {
      return "Неверный логин или пароль."
    }
    if (lower.includes("user already exists")) {
      return "Пользователь с таким логином уже существует."
    }
    return message
  }

  if (data && typeof data === "object") {
    const o = data as { error?: unknown; message?: unknown }
    if (typeof o.error === "string") return normalize(o.error)
    if (typeof o.message === "string") return normalize(o.message)
  }
  return fallback
}

function toTokens(data: unknown): AuthTokensResponse | null {
  if (!data || typeof data !== "object") return null
  const value = data as Partial<AuthTokensResponse>
  if (typeof value.accessToken !== "string" || value.accessToken.trim().length === 0) {
    return null
  }
  return {
    accessToken: value.accessToken,
    refreshToken: typeof value.refreshToken === "string" ? value.refreshToken : "",
    expiresAtUtc: typeof value.expiresAtUtc === "string" ? value.expiresAtUtc : "",
  }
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

    const tokens = toTokens(data)
    if (!tokens) {
      return { success: false, message: "Сервер вернул некорректный токен" }
    }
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

    const tokens = toTokens(data)
    if (!tokens) {
      return { success: false, message: "Сервер вернул некорректный токен" }
    }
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
