"use client"

import { Eye, EyeOff } from "lucide-react"
import Link from "next/link"
import { FormEvent, useState } from "react"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"

import type { AuthField } from "@/app/custom/auth-type"

type AuthFormProps = {
  fields: AuthField[]
  submitText: string
  loadingText: string
  initialValues: Record<string, string>
  switchText: string
  switchLinkText: string
  switchHref: string
  validate: (values: Record<string, string>) => string
  onSubmit: (values: Record<string, string>) => Promise<{ success: boolean; message?: string }>
}

export function AuthForm({fields, submitText, loadingText, initialValues, switchText,
  switchLinkText,
  switchHref,
  validate,
  onSubmit,
}: AuthFormProps) {
  const [values, setValues] = useState<Record<string, string>>(initialValues)
  const [isLoading, setIsLoading] = useState(false)
  const [error, setError] = useState("")
  const [visiblePasswords, setVisiblePasswords] = useState<Record<string, boolean>>({})

  const handleChange = (name: string, value: string) => {
    setValues((prev) => ({ ...prev, [name]: value }))
  }

  const togglePasswordVisibility = (name: string) => {
    setVisiblePasswords((prev) => ({ ...prev, [name]: !prev[name] }))
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError("")

    const validationError = validate(values)
    if (validationError) {
      setError(validationError)
      return
    }

    setIsLoading(true)
    try {
      const result = await onSubmit(values)
      if (!result.success) {
        setError(result.message ?? "Ошибка запроса")
      }
    } catch {
      setError("Ошибка сети. Попробуйте еще раз.")
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <form className="space-y-4" onSubmit={handleSubmit}>
      {fields.map((field) => {
        const isPasswordField = field.type === "password"
        const isVisible = visiblePasswords[field.name] ?? false

        return (
          <div key={field.name} className="space-y-1.5">
            <Label htmlFor={field.name}>{field.label}</Label>
            <div
              className={
                isPasswordField ? "flex items-center gap-2" : undefined
              }
            >
              <Input
                id={field.name}
                type={isPasswordField && isVisible ? "text" : field.type}
                placeholder={field.placeholder}
                autoComplete={field.autoComplete}
                value={values[field.name] ?? ""}
                onChange={(event) =>
                  handleChange(field.name, event.target.value)
                }
                className="text-lg h-11"
              />
              {isPasswordField ? (
                <Button
                  type="button"
                  variant="default"
                  size="icon"
                  onClick={() => togglePasswordVisibility(field.name)}
                  aria-label={isVisible ? "Скрыть пароль" : "Показать пароль"}
                >
                  {isVisible ? <EyeOff /> : <Eye />}
                </Button>
              ) : null}
            </div>
          </div>
        )
      })}

      {error ? <p className="text-sm text-destructive">{error}</p> : null}

      <div className="flex flex-col gap-3 pt-1">
        <Button
          type="submit"
          size="lg"
          className="h-11 w-full text-base font-semibold shadow-sm"
          disabled={isLoading}
        >
          {isLoading ? loadingText : submitText}
        </Button>

        <div className="relative py-1">
          <div className="absolute inset-0 flex items-center" aria-hidden>
            <span className="w-full border-t border-border" />
          </div>
          <div className="relative flex justify-center text-xs font-medium tracking-wide text-muted-foreground uppercase">
            <span className="bg-card px-3">{switchText}</span>
          </div>
        </div>

        <Button
          type="button"
          variant="default"
          size="lg"
          className="h-11 w-full text-base font-medium"
          asChild
        >
          <Link href={switchHref}>{switchLinkText}</Link>
        </Button>
      </div>
    </form>
  )
}
