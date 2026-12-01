"use client"

import { Users } from "lucide-react"
import type { SidebarItem } from "@/components/navigation/SidebarList/SidebarList"
import { cn } from "@/lib/utils"
import styles from "./ChatsPanel.module.css"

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
    <ul className={styles.list}>
      {items.map((item) => {
        const active = selectedChatId === item.id
        const initials = item.label.trim().slice(0, 2).toUpperCase() || "??"
        return (
          <li key={item.id}>
            <button
              type="button"
              className={cn(
                styles.button,
                active ? styles.buttonActive : styles.buttonIdle
              )}
              onClick={() => onSelectChat(item.id)}
            >
              <span className={cn(styles.avatar)}>{initials}</span>
              <span className={styles.body}>
                <span className={styles.label}>{item.label}</span>
                {item.subtitle ? (
                  <span className={styles.subtitle}>{item.subtitle}</span>
                ) : null}
              </span>
              {item.badge ? (
                <span className={styles.badge}>{item.badge}</span>
              ) : null}
              {item.isGroup ? <Users className={styles.groupIcon} /> : null}
            </button>
          </li>
        )
      })}
    </ul>
  )
}
