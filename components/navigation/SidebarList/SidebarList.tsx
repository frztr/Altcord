"use client"

import type { ReactNode } from "react"
import styles from "./SidebarList.module.css"

export type SidebarItem = {
  id: string
  label: string
  isGroup?: boolean
  subtitle?: string
  meta?: string
  badge?: number
  sortAt?: string
}

type SidebarListProps = {
  types: string
  items: SidebarItem[]
  emptyText?: string
  onItemClick?: (item: SidebarItem) => void
}

export function SidebarSection({
  title,
  children,
}: {
  title: string
  children: ReactNode
}) {
  return (
    <section className={styles.section}>
      <h3 className={styles.title}>{title}</h3>
      <div className={styles.children}>{children}</div>
    </section>
  )
}

export default function SidebarList({
  types,
  items,
  emptyText,
  onItemClick,
}: SidebarListProps) {
  return (
    <SidebarSection title={types}>
      {items.length === 0 && emptyText ? (
        <p className={styles.empty}>{emptyText}</p>
      ) : null}
      {items.map((item) => (
        <button
          key={item.id}
          type="button"
          className={styles.item}
          onClick={() => onItemClick?.(item)}
        >
          <span className={styles.label}>{item.label}</span>
          {item.meta ? <span className={styles.meta}>{item.meta}</span> : null}
          {item.badge ? (
            <span className={styles.badge}>{item.badge}</span>
          ) : null}
        </button>
      ))}
    </SidebarSection>
  )
}
