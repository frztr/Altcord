export type AuthFieldType = "text" | "email" | "password"

export type AuthField = {
    name: string
    label: string
    type: AuthFieldType
    placeholder?: string
    autoComplete?: string
}

export type AuthValues = Record<string, string>

export type AuthSubmitResult = {
    success: boolean
    message?: string
}

export type AuthUser = {
    id: string
    username: string
}

export type AuthPayload = {
    user?: AuthUser
    token?: string
    refreshToken?: string
    expiresAtUtc?: string
}

export type AuthResult =
    | { success: true; data: AuthPayload }
    | { success: false; message: string }