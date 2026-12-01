"use client"

import type { ReactNode } from "react"
import Logo from "@/components/main/Logo/Logo"
import styles from "./AuthCard.module.css"

type AuthCardProps = {
  title: string
  description: string
  children: ReactNode
  footer?: ReactNode
}

export function AuthCard({ title, description, children, footer }: AuthCardProps) {
  return (
    <section className={styles.section}>
      <header className={styles.header}>
        <div className={styles.headerRow}>
          <h1 className={styles.title}>{title}</h1>
          <Logo size={32} className={styles.logo} />
        </div>
        <p className={styles.description}>{description}</p>
      </header>

      {children}

      {footer ? <footer className={styles.footer}>{footer}</footer> : null}
    </section>
  )
}