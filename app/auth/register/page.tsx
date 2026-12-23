"use client"

import { useRouter } from "next/navigation"
import { useAuthStore } from "@/hooks/auth/useAuthState"

import { AuthCard } from "@/components/auth/AuthCard/AuthCard"
import { AuthForm } from "@/components/auth/AuthForm/AuthForm"
import type { AuthField } from "@/app/custom/auth-type"
import { register as registerRequest } from "@/lib/auth-service"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

const registerFields: AuthField[] = [
  { name: "username", label: "Логин", type: "text", placeholder: "Введите логин", autoComplete: "username" },
  { name: "password", label: "Пароль", type: "password", autoComplete: "new-password" },
  { name: "confirmPassword", label: "Подтверждение пароля", type: "password", autoComplete: "new-password" },
]

export default function RegisterPage() {
  const router = useRouter()
  const login = useAuthStore((state) => state.login)
  return (
    <main className="flex min-h-screen items-center justify-center p-4">
      <AuthCard title="Регистрация" description="создайте учетную запись для входа в аккаунт.">
        <AuthForm
          fields={registerFields}
          initialValues={{ username: "", password: "", confirmPassword: "" }}
          submitText="Зарегистрироваться"
          loadingText="Регистрация..."
          switchText="Уже есть аккаунт?"
          switchLinkText="Войти"
          switchHref="/auth/login"
          validate={(values) => {
            if (!values.username) { return "логин не может быть пустым" }
            if (!values.password || values.password.length < 6) { return "пароль не может быть пустым и должен быть не менее 6 символов, не используйте пробелы и спецсимволы" }
            if (values.password !== values.confirmPassword) { return "пароли не совпадают" }
            return ""
          }}
          onSubmit={async (values) => {
            const result = await registerRequest(values.username, values.password)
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