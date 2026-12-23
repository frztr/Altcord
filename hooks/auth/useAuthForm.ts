import { FormEvent, useState } from "react"

type UseAuthFormProps = {
  initialValues: Record<string, string>
  validate: (values: Record<string, string>) => string
  onSubmit: (
    values: Record<string, string>
  ) => Promise<{ success: boolean; message?: string }>
}

export function useAuthForm({
  initialValues,
  validate,
  onSubmit,
}: UseAuthFormProps) {
  const [values, setValues] = useState<Record<string, string>>(initialValues)
  const [isLoading, setIsLoading] = useState(false)
  const [error, setError] = useState("")
  const [visiblePasswords, setVisiblePasswords] = useState<
    Record<string, boolean>
  >({})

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

  return {
    values,
    isLoading,
    error,
    visiblePasswords,
    handleChange,
    togglePasswordVisibility,
    handleSubmit,
  }
}
