"use client"

import { Users } from "lucide-react"
import type { SidebarItem } from "@/components/navigation/sidebar-list"
import { cn } from "@/lib/utils"

type ChatsPanelProps = {
  items: SidebarItem[]
  selectedChatId: string | null
  onSelectChat: (chatId: string) => void
}

export default function ChatsPanel({
  items,
  selectedChatId,
  onSelectChat,
}: ChatsPanelProps) {
  if (items.length === 0) return null

  return (
    <ul className="flex flex-col gap-0.5">
      {items.map((item) => {
        const active = selectedChatId === item.id
        const initials = item.label.trim().slice(0, 2).toUpperCase() || "??"
        return (
          <li key={item.id}>
            <button
              type="button"
              className={cn(
                "flex w-full items-center gap-2 rounded-lg border border-transparent px-2 py-1.5 text-left text-sm leading-tight transition-all",
                active
                  ? "bg-accent text-accent-foreground"
                  : "text-muted-foreground hover:bg-muted/60 hover:text-foreground",
              )}
              onClick={() => onSelectChat(item.id)}
            >
              <span
                className={cn(
                  "flex size-8 shrink-0 items-center justify-center rounded-full text-[11px] font-semibold",
                  "bg-muted text-muted-foreground",
                )}
              >
                {initials}
              </span>
              <span className="min-w-0 flex-1">
                <span className="block truncate font-medium">{item.label}</span>
                {item.subtitle ? (
                  <span className="block truncate text-xs text-muted-foreground">{item.subtitle}</span>
                ) : null}
              </span>
              {item.badge ? (
                <span className="shrink-0 rounded-full bg-[#ed4245] px-2 py-0.5 text-[10px] font-semibold text-white">
                  {item.badge}
                </span>
              ) : null}
              {item.isGroup ? <Users className="size-3.5 shrink-0 text-muted-foreground" /> : null}
            </button>
          </li>
        )
      })}
    </ul>
  )
}
