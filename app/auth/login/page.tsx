"use client"

import { useRouter } from "next/navigation"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { AuthCard } from "@/components/auth/AuthCard/AuthCard"
import { AuthForm } from "@/components/auth/AuthForm/AuthForm"
import type { AuthField } from "@/app/custom/auth-type"
import { login as loginRequest } from "@/lib/auth-service"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

const loginFields: AuthField[] = [
  { name: "username", label: "Логин", type: "text", placeholder: "Введите логин", autoComplete: "username" },
  { name: "password", label: "Пароль", type: "password", autoComplete: "current-password" },
]

export default function LoginPage() {
  const router = useRouter()
  const login = useAuthStore((state) => state.login)
  return (
    <main className="flex min-h-screen items-center justify-center p-4">
      <AuthCard title="Вход" description="введите ваш логин и пароль для входа в аккаунт.">
        <AuthForm
          fields={loginFields}
          initialValues={{ username: "", password: "" }}
          submitText="Войти"
          loadingText="Вход..."
          switchText="Нет аккаунта?"
          switchLinkText="Зарегистрироваться"
          switchHref="/auth/register"
          validate={(values) => {
            if (!values.username) { return "логин не может быть пустым" }
            if (!values.password || values.password.length < 6) { return "пароль не может быть пустым и должен быть не менее 6 символов" }
            return ""
          }}
          onSubmit={async (values) => {
            const result = await loginRequest(values.username, values.password)
            if (!result.success) {
              return { success: false, message: result.message }
            }

            const token = result.data.token?.trim()
            if (!token) {
              return { success: false, message: "Сервер не вернул токен доступа" }
            }
            const user = result.data.user ?? { id: values.username, username: values.username }
            login(user, token)
            await refreshUserWorkspace()
            router.push("/main")
            return { success: true }
          }}
        />
      </AuthCard>
    </main>
  )
}