"use client"

import { Eye, EyeOff } from "lucide-react"
import Link from "next/link"
import { FormEvent, useState } from "react"

import { Button } from "@/components/ui/Button"
import { Input } from "@/components/ui/Input"

import type { AuthField } from "@/app/custom/auth-type"
import styles from "./AuthForm.module.css"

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
    <form className={styles["auth-form"]} onSubmit={handleSubmit}>
      {fields.map((field) => {
        const isPasswordField = field.type === "password"
        const isVisible = visiblePasswords[field.name] ?? false

        return (
          <div key={field.name} className={styles["auth-form-field-wrapper"]}>
            <label
              className={styles["auth-form-field__name"]}
              htmlFor={field.name}
            >
              {field.label}
            </label>
            <div
              className={
                isPasswordField ? styles["password-field-wrapper"] : undefined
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
                className={styles["password-field"]}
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

      {error ? (
        <p className={styles["auth-form__error-message"]}>{error}</p>
      ) : null}

      <div className={styles["auth-form-actions-wrapper"]}>
        <button
          type="submit"
          className={styles["auth-form-submit-button"]}
          disabled={isLoading}
        >
          {isLoading ? loadingText : submitText}
        </button>

        <div className={styles["actions-message-wrapper"]}>
          <span className={styles["actions-message__line"]} />
          <span className={styles["actions-message__text"]}>{switchText}</span>
        </div>

        <Link href={switchHref} className={styles["auth-form-switch-button"]}>
          {switchLinkText}
        </Link>
      </div>
    </form>
  )
}