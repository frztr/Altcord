"use client"

import type { ReactNode } from "react"
import Logo from "@/components/main/logo"

type AuthCardProps = {
  title: string
  description: string
  children: ReactNode
  footer?: ReactNode
}

export function AuthCard({ title, description, children, footer }: AuthCardProps) {
  return (
    <section className="w-full max-w-md rounded-xl border border-border bg-card p-6 shadow-sm">
      <header className="mb-5 flex-col items-start space-y-1">
        <div className="flex w-full flex-row justify-between gap-2">
          <h1 className="text-2xl font-semibold text-foreground">{title}</h1>
          <Logo size={32} className="w-min self-end" />
        </div>
        <p className="text-sm text-muted-foreground">{description}</p>
      </header>

      {children}

      {footer ? <footer className="mt-5">{footer}</footer> : null}
    </section>
  )
}
