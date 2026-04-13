"use client"

import { useMemo, useState } from "react"

import NewChatDialog from "./new-chat-dialog"
import type { SidebarItem } from "./sidebar-list"
import ChatsPanel from "./new-chats-friends/chats-panel"
import { Button } from "@/components/ui/button"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "../../hooks/workspace/workspace-store"

export default function NewChatsFriends() {
  const [isNewChatOpen, setIsNewChatOpen] = useState(false)

  const chats = useWorkspaceStore((s) => s.chats)
  const friends = useWorkspaceStore((s) => s.friends)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const setSelectedServerId = useNavStore((s) => s.setSelectedServerId)
  const setMainView = useNavStore((s) => s.setMainView)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)
  const mainView = useNavStore((s) => s.mainView)
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const normalizedSelfUserId = selfUserId.trim().toLowerCase()

  const chatItems = useMemo<SidebarItem[]>(
    () =>
      chats.map((c) => ({
        id: c.chatId,
        label:
          c.users
            .filter((u) => u.id.trim().toLowerCase() !== normalizedSelfUserId)
            .map((u) => u.name)
            .join(", ") || c.chatId.slice(0, 8),
      })),
    [chats, normalizedSelfUserId],
  )

  return (
    <div className="flex flex-col gap-3 px-3 py-4">
      <div className="flex items-center gap-2 border-b border-border pb-3">
        <Button
          type="button"
          size="sm"
          variant={mainView === "friends" ? "secondary" : "ghost"}
          onClick={() => {
            setSelectedServerId(null)
            setSelectedDmChat(null)
            setMainView("friends")
          }}
        >
          Друзья
        </Button>
        <Button
          type="button"
          size="sm"
          variant="outline"
          className="ml-auto"
          onClick={() => setIsNewChatOpen(true)}
        >
          +
        </Button>
      </div>

      <div className="flex flex-col gap-1.5">
        <p className="px-1 text-[11px] font-semibold uppercase tracking-wide text-muted-foreground">
          Личные сообщения
        </p>
        {chatItems.length > 0 ? (
          <ChatsPanel
            items={chatItems}
            selectedChatId={selectedDmChatId}
            onSelectChat={(id) => setSelectedDmChat(id)}
          />
        ) : (
          <p className="rounded-md border border-border bg-card/70 px-2 py-2 text-sm text-muted-foreground">
            Нет диалогов
          </p>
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
