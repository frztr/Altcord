import { afterEach, describe, expect, it, vi } from "vitest"
import { cleanup, fireEvent, render, screen, waitFor } from "@testing-library/react"
import type { ComponentProps } from "react"

import type { AuthField } from "@/app/custom/auth-type"
import { AuthForm } from "./AuthForm/AuthForm"

const fields: AuthField[] = [
  {
    name: "login",
    label: "Логин",
    type: "text",
    placeholder: "Введите логин",
    autoComplete: "username",
  },
  {
    name: "password",
    label: "Пароль",
    type: "password",
    placeholder: "Введите пароль",
    autoComplete: "current-password",
  },
]

function renderAuthForm(
  overrides: Partial<ComponentProps<typeof AuthForm>> = {},
) {
  const props: ComponentProps<typeof AuthForm> = {
    fields,
    submitText: "Войти",
    loadingText: "Выполняется вход...",
    initialValues: {
      login: "",
      password: "",
    },
    switchText: "или",
    switchLinkText: "Создать аккаунт",
    switchHref: "/auth/register",
    validate: vi.fn(() => ""),
    onSubmit: vi.fn().mockResolvedValue({ success: true }),
    ...overrides,
  }

  render(<AuthForm {...props} />)

  return props
}

afterEach(() => {
  cleanup()
  vi.restoreAllMocks()
})

describe("AuthForm", () => {
  it("renders fields, submit button and switch link", () => {
    renderAuthForm()

    expect(screen.getByLabelText("Логин")).toBeInTheDocument()
    expect(screen.getByLabelText("Пароль")).toHaveAttribute("type", "password")
    expect(screen.getByRole("button", { name: "Войти" })).toBeInTheDocument()
    expect(screen.getByRole("link", { name: "Создать аккаунт" })).toHaveAttribute(
      "href",
      "/auth/register",
    )
  })

  it("toggles password visibility", () => {
    renderAuthForm()

    fireEvent.click(screen.getByRole("button", { name: "Показать пароль" }))

    expect(screen.getByLabelText("Пароль")).toHaveAttribute("type", "text")
    expect(screen.getByRole("button", { name: "Скрыть пароль" })).toBeInTheDocument()
  })

  it("shows validation error and does not submit invalid values", async () => {
    const onSubmit = vi.fn()
    const validate = vi.fn(() => "Заполните логин")
    renderAuthForm({ validate, onSubmit })

    fireEvent.click(screen.getByRole("button", { name: "Войти" }))

    expect(await screen.findByText("Заполните логин")).toBeInTheDocument()
    expect(onSubmit).not.toHaveBeenCalled()
  })

  it("submits entered values", async () => {
    const onSubmit = vi.fn().mockResolvedValue({ success: true })
    renderAuthForm({ onSubmit })

    fireEvent.change(screen.getByLabelText("Логин"), {
      target: { value: "vlad" },
    })
    fireEvent.change(screen.getByLabelText("Пароль"), {
      target: { value: "secret" },
    })
    fireEvent.click(screen.getByRole("button", { name: "Войти" }))

    await waitFor(() =>
      expect(onSubmit).toHaveBeenCalledWith({
        login: "vlad",
        password: "secret",
      }),
    )
  })

  it("shows server error message when submit fails", async () => {
    renderAuthForm({
      onSubmit: vi.fn().mockResolvedValue({
        success: false,
        message: "Неверный логин или пароль",
      }),
    })

    fireEvent.click(screen.getByRole("button", { name: "Войти" }))

    expect(await screen.findByText("Неверный логин или пароль")).toBeInTheDocument()
  })
})
