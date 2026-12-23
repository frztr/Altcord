"use client"

import { Eye, EyeOff } from "lucide-react"
import Link from "next/link"

import { Button } from "@/components/ui/Button"
import { Input } from "@/components/ui/Input"
import { useAuthForm } from "@/hooks/auth/useAuthForm"

import type { AuthField } from "@/app/custom/auth-type"
import styles from "./AuthForm.module.css"
import { ChangeEvent, FormEvent } from "react"

type AuthFormProps = {
  fields: AuthField[]
  submitText: string
  loadingText: string
  initialValues: Record<string, string>
  switchText: string
  switchLinkText: string
  switchHref: string
  validate: (values: Record<string, string>) => string
  onSubmit: (
    values: Record<string, string>
  ) => Promise<{ success: boolean; message?: string }>
}

export function AuthForm({
  fields,
  submitText,
  loadingText,
  initialValues,
  switchText,
  switchLinkText,
  switchHref,
  validate,
  onSubmit,
}: AuthFormProps) {
  const {
    values,
    isLoading,
    error,
    visiblePasswords,
    setValue,
    togglePasswordVisibility,
    submitForm,
  } = useAuthForm({ initialValues, validate, onSubmit })

  const handleInputChange = (name: string) =>
    (event: ChangeEvent<HTMLInputElement, HTMLInputElement>) => {
      setValue(name, event.target.value)
    }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    await submitForm()
  }

  const handleShowPasswordButtonClick = (field: AuthField) => () =>
    togglePasswordVisibility(field.name)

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
                onChange={handleInputChange(field.name)}
                className={styles["password-field"]}
              />
              {isPasswordField ? (
                <Button
                  type="button"
                  variant="default"
                  size="icon"
                  onClick={handleShowPasswordButtonClick(field)}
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
