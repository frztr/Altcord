"use client"

import { useMemo, useState } from "react"

import AddFriendDialog from "./add-friend-dialog"
import NewChatDialog from "./new-chat-dialog"
import type { SidebarItem } from "./sidebar-list"
import { Button } from "@/components/ui/button"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import {
  acceptInvite,
  cancelInvite,
  declineInvite,
  removeFriend,
} from "@/lib/api/friends"
import { createServerInviteLink } from "@/lib/api/servers"
import { sendMessage } from "@/lib/api/messages"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import RequestsPanel from "@/components/navigation/new-chats-friends/requests-panel"
import FriendsPanel from "@/components/navigation/new-chats-friends/friends-panel"
import ChatsPanel from "@/components/navigation/new-chats-friends/chats-panel"

type Panel = "incoming" | "outgoing" | "friends"

const PANEL_ORDER: Panel[] = ["incoming", "outgoing", "friends"]

export default function NewChatsFriends() {
  const [actionValue, setActionValue] = useState("")
  const [panel, setPanel] = useState<Panel>("friends")
  const [isAddFriendOpen, setIsAddFriendOpen] = useState(false)
  const [isNewChatOpen, setIsNewChatOpen] = useState(false)
  const [busyId, setBusyId] = useState<string | null>(null)

  const friends = useWorkspaceStore((s) => s.friends)
  const chats = useWorkspaceStore((s) => s.chats)
  const incoming = useWorkspaceStore((s) => s.incomingFriendRequests)
  const outgoing = useWorkspaceStore((s) => s.outgoingFriendRequests)
  const servers = useWorkspaceStore((s) => s.servers)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)
  const selectedServerId = useNavStore((s) => s.selectedServerId)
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

  const sectionLabels = useMemo(() => {
    return {
      incoming: "Входящие заявки",
      outgoing: "Исходящие заявки",
      friends: "Друзья",
    } as const
  }, [])

  const normalize = (value: string | null | undefined) => (value ?? "").trim().toLowerCase()

  const findChatForFriend = (
    friendId: string,
    friendName: string,
    sourceChats = chats,
  ) => {
    const targetId = normalize(friendId)
    const targetName = normalize(friendName)
    const me = normalize(selfUserId)

    const byId = sourceChats.find((c) => c.users.some((u) => normalize(u.id) === targetId))
    if (byId) return byId

    const byPair = sourceChats.find((c) => {
      if ((c.chatType ?? "").toLowerCase() !== "dialogue") return false
      const ids = c.users.map((u) => normalize(u.id))
      return ids.length === 2 && ids.includes(me) && ids.includes(targetId)
    })
    if (byPair) return byPair

    return sourceChats.find((c) =>
      c.users.some((u) => normalize(u.name) === targetName),
    )
  }

  const handleActionChange = (value: string) => {
    setActionValue(value)
    if (value === "add-friend") setIsAddFriendOpen(true)
    if (value === "new-chat") setIsNewChatOpen(true)
    setTimeout(() => setActionValue(""), 0)
  }

  const run = async (id: string, fn: () => Promise<void>) => {
    setBusyId(id)
    try {
      await fn()
      await refreshUserWorkspace()
    } catch (e) {
      alert(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setBusyId(null)
    }
  }

  const ensureDialogueWithFriend = async (friendId: string, friendName: string) => {
    const current = findChatForFriend(friendId, friendName, useWorkspaceStore.getState().chats)
    if (current) return current

    await sendMessage(friendId, "\u200b", [], { exactText: true })
    await refreshUserWorkspace()
    return findChatForFriend(friendId, friendName, useWorkspaceStore.getState().chats)
  }

  const startChatWithFriend = async (friendId: string, friendName: string) => {
    // сначала ищем диалог локально чтобы не дергать сеть лишний раз
    const current = findChatForFriend(friendId, friendName, chats)
    if (current) {
      setSelectedDmChat(current.chatId)
      return
    }

    try {
      await refreshUserWorkspace()
    } catch {
    }

    const freshChats = useWorkspaceStore.getState().chats
    const refreshed = findChatForFriend(friendId, friendName, freshChats)
    if (refreshed) {
      setSelectedDmChat(refreshed.chatId)
      return
    }

    setBusyId(friendId)
    try {
      const created = await ensureDialogueWithFriend(friendId, friendName)
      if (!created) {
        alert("не удалось создать или получить диалог")
        return
      }
      setSelectedDmChat(created.chatId)
    } catch (e) {
      alert(e instanceof Error ? e.message : "не удалось создать диалог")
    } finally {
      setBusyId(null)
    }
  }

  const inviteFriendToServer = async (friendId: string, friendName: string) => {
    if (!selectedServerId) {
      alert("сначала выбери сервер для приглашения")
      return
    }
    setBusyId(friendId)
    try {
      const invite = await createServerInviteLink(selectedServerId)
      const serverName = servers.find((s) => s.id === selectedServerId)?.name ?? "сервер"
      const text =
        `привет ${friendName}\n` +
        `приглашаю тебя на сервер "${serverName}"\n` +
        `inviteLinkId: ${invite.inviteLinkId}`
      const chat = await ensureDialogueWithFriend(friendId, friendName)
      if (!chat) {
        alert("не удалось создать диалог для отправки приглашения")
        return
      }
      await sendMessage(chat.chatId, text, [], { exactText: true })
      setSelectedDmChat(chat.chatId)
      alert("приглашение отправлено в личный чат")
    } catch (e) {
      alert(e instanceof Error ? e.message : "не удалось отправить приглашение")
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div className="flex flex-col gap-3 px-3 py-4">
      <div className="flex items-center gap-2">
        <span className="text-xs font-medium text-muted-foreground">Меню</span>
        <Select value={actionValue} onValueChange={handleActionChange}>
          <SelectTrigger
            className="h-9 w-9 shrink-0 justify-center rounded-xl p-0 [&_[data-slot=select-value]]:hidden"
            aria-label="Действия"
          >
            <SelectValue />
          </SelectTrigger>
          <SelectContent
            position="popper"
            side="bottom"
            align="start"
            className="min-w-44"
          >
            <SelectItem value="add-friend">Добавить друга</SelectItem>
            <SelectItem value="new-chat">Открыть чат</SelectItem>
          </SelectContent>
        </Select>
      </div>

      <Select value={panel} onValueChange={(v) => setPanel(v as Panel)}>
        <SelectTrigger className="h-10 w-full text-left text-sm">
          <SelectValue />
        </SelectTrigger>
        <SelectContent position="popper" className="min-w-[var(--radix-select-trigger-width)]">
          {PANEL_ORDER.map((key) => (
            <SelectItem key={key} value={key}>
              {sectionLabels[key]}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>

      <div className="min-h-[4.5rem] rounded-lg border border-border bg-card/80 px-3 py-3 shadow-sm">
        {panel === "incoming" ? (
          <RequestsPanel
            mode="incoming"
            users={incoming}
            busyId={busyId}
            onAccept={(id) => void run(id, () => acceptInvite(id))}
            onDecline={(id) => void run(id, () => declineInvite(id))}
          />
        ) : null}

        {panel === "outgoing" ? (
          <RequestsPanel
            mode="outgoing"
            users={outgoing}
            busyId={busyId}
            onCancel={(id) => void run(id, () => cancelInvite(id))}
          />
        ) : null}

        {panel === "friends" ? (
          <FriendsPanel
            friends={friends}
            busyId={busyId}
            onStartChat={(id, name) => void startChatWithFriend(id, name)}
            onInviteToServer={(id, name) => void inviteFriendToServer(id, name)}
            canInviteToServer={Boolean(selectedServerId)}
            onRemoveFriend={(id, name) => {
              if (!confirm(`Удалить «${name}» из друзей?`)) return
              void run(id, () => removeFriend(id))
            }}
          />
        ) : null}
      </div>

      {chatItems.length > 0 ? (
        <div className="flex flex-col gap-1.5 border-t border-border pt-3">
          <p className="px-1 text-[11px] font-semibold uppercase tracking-wide text-muted-foreground">
            Личные сообщения
          </p>
          <div className="pr-0.5">
            <ChatsPanel
              items={chatItems}
              selectedChatId={selectedDmChatId}
              onSelectChat={(id) => setSelectedDmChat(id)}
            />
          </div>
        </div>
      ) : null}

      <AddFriendDialog open={isAddFriendOpen} onOpenChange={setIsAddFriendOpen} />
      <NewChatDialog
        open={isNewChatOpen}
        onOpenChange={setIsNewChatOpen}
        chats={chats}
        friends={friends}
      />
    </div>
  )
}
