"use client"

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
                "flex w-full items-center gap-2 rounded-lg px-2 py-1.5 text-left text-sm font-medium leading-tight transition-colors",
                active
                  ? "bg-[#2b2d31] text-foreground"
                  : "text-muted-foreground hover:bg-muted/60 hover:text-foreground",
              )}
              onClick={() => onSelectChat(item.id)}
            >
              <span
                className={cn(
                  "flex size-8 shrink-0 items-center justify-center rounded-full text-[11px] font-semibold",
                  active ? "bg-primary/25 text-foreground" : "bg-muted text-muted-foreground",
                )}
              >
                {initials}
              </span>
              <span className="min-w-0 flex-1 truncate">{item.label}</span>
            </button>
          </li>
        )
      })}
    </ul>
  )
}
