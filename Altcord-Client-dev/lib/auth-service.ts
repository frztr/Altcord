import type { AuthPayload, AuthResult } from "@/app/custom/auth-type"

const API_URL = "http://localhost:3000/api/auth"

/** Временная заглушка входа без бэка. Убрать, когда API будет готов. */
const MOCK_LOGIN_USERNAME = "vovanchick"
const MOCK_LOGIN_PASSWORD = "vova4444"
const postAuth = async (path: "login" | "register", body: Record<string, string>, fallbackMessage: string): Promise<AuthResult> => {
  try {
    const response = await fetch(`${API_URL}/${path}`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(body),
    })

    const data = await response.json().catch(() => ({}))
    if (!response.ok) {
      return {
        success: false,
        message: typeof data?.message === "string" ? data.message : fallbackMessage,
      }
    }

    return { success: true, data: data as AuthPayload }
  } catch {
    return { success: false, message: "Network error. Please try again." }
  }
}

export const login = async (username: string, password: string): Promise<AuthResult> => {
  if (username === MOCK_LOGIN_USERNAME && password === MOCK_LOGIN_PASSWORD) {
    return {
      success: true,
      data: {
        user: { id: "mock-user-1", username: MOCK_LOGIN_USERNAME },
        token: "mock-jwt-token",
      },
    }
  }
  return postAuth("login", { username, password }, "Login failed")
}

export const register = async (username: string, password: string): Promise<AuthResult> =>
  postAuth("register", { username, password }, "Registration failed")
