"use client"

import type { ReactNode } from "react"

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
    <section className="rounded-lg border border-border bg-card/80 px-3 py-3 shadow-sm">
      <h3 className="mb-3 border-b border-border pb-2 text-[0.65rem] font-semibold uppercase tracking-widest text-muted-foreground">
        {title}
      </h3>
      <div className="space-y-1">{children}</div>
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
        <p className="rounded-md bg-muted/40 py-2.5 px-2.5 text-sm leading-relaxed text-muted-foreground">
          {emptyText}
        </p>
      ) : null}
      {items.map((item) => (
        <button
          key={item.id}
          type="button"
          className="flex w-full items-center justify-between rounded-md px-2 py-2 text-left text-sm leading-snug transition-colors hover:bg-accent/80"
          onClick={() => onItemClick?.(item)}
        >
          <span className="truncate">{item.label}</span>
          {item.meta ? (
            <span className="shrink-0 text-xs text-muted-foreground">{item.meta}</span>
          ) : null}
          {item.badge ? (
            <span className="shrink-0 text-xs text-muted-foreground">{item.badge}</span>
          ) : null}
        </button>
      ))}
    </SidebarSection>
  )
}
