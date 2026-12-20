"use client"

import { Users } from "lucide-react"
import { cn } from "@/lib/utils"
import styles from "./ChatsPanel.module.css"
import { SidebarItem } from "@/app/custom/nav-type"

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
    <ul className={styles["chat-list"]}>
      {items.map((item) => {
        const active = selectedChatId === item.id
        const initials = item.label.trim().slice(0, 2).toUpperCase() || "??"
        return (
          <li key={item.id}>
            <button
              type="button"
              className={cn(
                styles["chat-button"],
                active
                  ? styles["chat-button--active"]
                  : styles["chat-button--idle"]
              )}
              onClick={() => onSelectChat(item.id)}
            >
              <span className={cn(styles["chat-button__avatar"])}>
                {initials}
              </span>
              <span className={styles["chat-info"]}>
                <span className={styles["chat-info__name"]}>{item.label}</span>
                {item.subtitle ? (
                  <span className={styles["chat-info__subtitle"]}>
                    {item.subtitle}
                    {item.subtitle}
                  </span>
                ) : null}
              </span>
              {item.badge ? (
                <span className={styles["chat-info__badge"]}>{item.badge}</span>
              ) : null}
              {item.isGroup ? (
                <Users className={styles["chat-info__group-icon"]} />
              ) : null}
            </button>
          </li>
        )
      })}
    </ul>
  )
}
