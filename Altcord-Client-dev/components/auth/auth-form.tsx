"use client"

import { Eye, EyeOff } from "lucide-react"
import Link from "next/link"
import { FormEvent, useState } from "react"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"

import type { AuthField, AuthValues, AuthSubmitResult } from "@/app/custom/auth-type"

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
        setError(result.message ?? "Request failed")
      }
    } catch {
      setError("Network error. Please try again.")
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
            <div className={isPasswordField ? "flex items-center gap-2" : undefined}>
              <Input
                id={field.name}
                type={isPasswordField && isVisible ? "text" : field.type}
                placeholder={field.placeholder}
                autoComplete={field.autoComplete}
                value={values[field.name] ?? ""}
                onChange={(event) => handleChange(field.name, event.target.value)}
              />
              {isPasswordField ? (
                <Button
                  type="button"
                  variant="outline"
                  size="icon"
                  onClick={() => togglePasswordVisibility(field.name)}
                  aria-label={isVisible ? "Hide password" : "Show password"}
                >
                  {isVisible ? <EyeOff /> : <Eye />}
                </Button>
              ) : null}
            </div>
          </div>
        )
      })}

      {error ? <p className="text-sm text-destructive">{error}</p> : null}

      <Button type="submit" className="w-full" disabled={isLoading}>
        {isLoading ? loadingText : submitText}
      </Button>

      <p className="text-sm text-muted-foreground">
        {switchText}{" "}
        <Link href={switchHref} className="font-medium text-primary hover:underline">
          {switchLinkText}
        </Link>
      </p>
    </form>
  )
}
