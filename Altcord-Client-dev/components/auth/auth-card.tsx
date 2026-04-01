"use client"

import type { ReactNode } from "react"

type AuthCardProps = {
  title: string
  description: string
  children: ReactNode
  footer?: ReactNode
}

export function AuthCard({ title, description, children, footer }: AuthCardProps) {
  return (
    <section className="w-full max-w-md rounded-xl border border-border bg-card p-6 shadow-sm">
      <header className="mb-5 space-y-1">
        <h1 className="text-2xl font-semibold text-foreground">{title}</h1>
        <p className="text-sm text-muted-foreground">{description}</p>
      </header>

      {children}

      {footer ? <footer className="mt-5">{footer}</footer> : null}
    </section>
  )
}
