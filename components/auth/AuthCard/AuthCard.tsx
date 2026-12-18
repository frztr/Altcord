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
    <section className={styles["auth-card"]}>
      <header className={styles["auth-card-header"]}>
        <div className={styles["auth-card-info"]}>
          <h1 className={styles["auth-card-info__title"]}>{title}</h1>
          <Logo size={32} className={styles["auth-card-logo"]} />
        </div>
        <p className={styles["auth-card-description"]}>{description}</p>
      </header>

      {children}

      {footer ? <footer className={styles["auth-card-footer"]}>{footer}</footer> : null}
    </section>
  )
}