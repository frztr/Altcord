"use client"

import { useMemo, useState } from "react"

import { Button } from "@/components/ui/Button"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useChatInboxStore } from "@/hooks/chat/chat-inbox-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { getChatDisplayLabel } from "@/lib/chat/get-chat-display-label"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { readStoredMessages } from "@/components/main/right-window/message-storage"
import { Users, MessageSquare } from "lucide-react"
import NewChatDialog from "../NewChatDialog/NewChatDialog"
import type { SidebarItem } from "../SidebarList/SidebarList"
import ChatsPanel from "../new-chats-friends/ChatsPanel/ChatsPanel"
import styles from "./NewChatsFriends.module.css"

export default function NewChatsFriends() {
  const [isNewChatOpen, setIsNewChatOpen] = useState(false)

  const chats = useWorkspaceStore((s) => s.chats)
  const friends = useWorkspaceStore((s) => s.friends)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)
  const mainView = useNavStore((s) => s.mainView)
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const unreadByChatId = useChatInboxStore((s) => s.unreadByChatId)
  const previewByChatId = useChatInboxStore((s) => s.previewByChatId)
  const markRead = useChatInboxStore((s) => s.markRead)

  const chatItems = useMemo<SidebarItem[]>(() => {
    const buildFallbackPreview = (chatId: string, ownId: string) => {
      const last = readStoredMessages(chatId).slice(-1)[0]
      if (!last) return null
      const fromSelf = (last.fromUserId ?? "").trim().toLowerCase() === ownId
      return {
        fromSelf,
        text: last.text?.trim() || "Сообщение",
        sentAt: last.sentAt ?? new Date().toISOString(),
      }
    }

    return chats
      .map((c) => {
        const id = c.chatId
        const key = id.trim().toLowerCase()
        const livePreview = previewByChatId[key]
        const preview = livePreview ?? buildFallbackPreview(id, selfUserId)
        const unread = unreadByChatId[key] ?? 0
        const isGroup = (c.chatType ?? "").trim().toLowerCase() === "group"
        const previewText = preview
          ? preview.fromSelf
            ? `Вы: ${preview.text}`
            : isGroup && preview.author
              ? `${preview.author}: ${preview.text}`
              : preview.text
          : undefined
        return {
          id,
          label: getChatDisplayLabel(c, selfUserId),
          isGroup,
          subtitle: previewText,
          sortAt: preview?.sentAt ?? "",
          badge: unread > 0 ? unread : undefined,
        }
      })
      .sort((a, b) => {
        const at = a.sortAt ? Date.parse(a.sortAt) : 0
        const bt = b.sortAt ? Date.parse(b.sortAt) : 0
        return bt - at
      })
  }, [chats, previewByChatId, selfUserId, unreadByChatId])

  return (
    <div className={styles["chat-tab"]}>
      <div className={styles["chat-tab-header"]}>
        <Button
          type="button"
          size="lg"
          className={styles["open-friends-tab-button"]}
          variant={mainView === "friends" ? "secondary" : "ghost"}
          onClick={() => setSelectedDmChat(null)}
        >
          <Users />
          Друзья
        </Button>
        <Button
          type="button"
          variant="ghost"
          className={styles["open-chat-button"]}
          onClick={() => setIsNewChatOpen(true)}
        >
          <MessageSquare strokeWidth={2} size={36} />
        </Button>
      </div>

      <div className={styles["chat-list"]}>
        <p className={styles["chat-list__title"]}>Личные сообщения</p>
        {chatItems.length > 0 ? (
          <ChatsPanel
            items={chatItems}
            selectedChatId={selectedDmChatId}
            onSelectChat={(id) => {
              markRead(id)
              setSelectedDmChat(id)
            }}
          />
        ) : (
          <p className={styles["chat-list__empty-message"]}>Нет диалогов</p>
        )}
      </div>

      <NewChatDialog
        open={isNewChatOpen}
        onOpenChange={setIsNewChatOpen}
        chats={chats}
        friends={friends}
      />
    </div>
  )
}
