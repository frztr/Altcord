"use client"

import { Hash, Mic, Plus, Trash2 } from "lucide-react"
import { useState, type ReactNode } from "react"

import UserPresenceBar from "@/components/layout/user-presence-bar"
import CreateChannelDialog from "@/components/server/create-channel-dialog"
import { Button } from "@/components/ui/button"
import { deleteServer, createServerInviteLink, leaveServer } from "@/lib/api/servers"
import { deleteTextChannel, deleteVoiceChannel } from "@/lib/api/channels"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore, type ChannelRow } from "@/hooks/workspace/workspace-store"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { clearStoredMessages } from "../main/right-window/message-storage"
import { sendMessage } from "@/lib/api/messages"
import { findChatWithFriendUser } from "@/lib/chat/find-chat-with-friend"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"


type ChannelSidebarProps = {
  serverId: string
  serverName: string
}

export default function ChannelSidebar({ serverId, serverName }: ChannelSidebarProps) {
  const channels = useWorkspaceStore(
    (s) => s.channelsByServerId[serverId] ?? [],
  )
  const removeChannel = useWorkspaceStore((s) => s.removeChannel)
  const removeServer = useWorkspaceStore((s) => s.removeServer)
  const setSelectedServerId = useNavStore((s) => s.setSelectedServerId)
  const setSelectedChannel = useNavStore((s) => s.setSelectedChannel)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const username = useAuthStore((s) => s.user?.username ?? "…")
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const friends = useWorkspaceStore((s) => s.friends)
  const chats = useWorkspaceStore((s) => s.chats)

  const [textOpen, setTextOpen] = useState(false)
  const [voiceOpen, setVoiceOpen] = useState(false)
  const [inviteOpen, setInviteOpen] = useState(false)
  const [deleteServerOpen, setDeleteServerOpen] = useState(false)
  const [inviteBusyId, setInviteBusyId] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)
  const [leaveServerOpen, setLeaveServerOpen] = useState(false)

  const textChannels = channels.filter((c) => c.kind === "text")
  const voiceChannels = channels.filter((c) => c.kind === "voice")

  const handleDeleteServer = async () => {
    setBusy(true)
    try {
      await deleteServer(serverId)
      removeServer(serverId)
      setSelectedServerId(null)
      await refreshUserWorkspace()
      setDeleteServerOpen(false)
    } catch (e) {
      alert(e instanceof Error ? e.message : "Ошибка удаления сервера")
    } finally {
      setBusy(false)
    }
  }

  const handleDeleteChannel = async (ch: ChannelRow) => {
    setBusy(true)
    try {
      if (ch.kind === "text") await deleteTextChannel(ch.id)
      else await deleteVoiceChannel(ch.id)
      removeChannel(serverId, ch.id)
      if (selectedChannelId === ch.id) {
        clearStoredMessages(ch.id)
        setSelectedChannel(null, null)
      }
    } catch (e) {
      alert(e instanceof Error ? e.message : "Ошибка удаления канала")
    } finally {
      setBusy(false)
    }
  }

  const inviteFriendToServer = async (friendId: string, friendName: string) => {
    setInviteBusyId(friendId)
    try {
      const invite = await createServerInviteLink(serverId)
      const text = `приглашение на сервер "${serverName}" ${invite.inviteLinkId}`

      let chat = findChatWithFriendUser(chats, selfUserId, friendId, friendName)
      if (!chat) {
        await sendMessage(friendId, "\u200b", [], { exactText: true })
        await refreshUserWorkspace()
        chat = findChatWithFriendUser(
          useWorkspaceStore.getState().chats,
          selfUserId,
          friendId,
          friendName,
        )
      }
      if (!chat) {
        alert("не удалось создать личный диалог с пользователем")
        return
      }

      await sendMessage(chat.chatId, text, [], { exactText: true })
      alert("приглашение отправлено")
    } catch (e) {
      alert(e instanceof Error ? e.message : "не удалось пригласить пользователя")
    } finally {
      setInviteBusyId(null)
    }
  }

  const handleLeaveServer = async () => {
    setBusy(true)
    try {
      await leaveServer(serverId)
      removeServer(serverId)
      setSelectedServerId(null)
      setSelectedChannel(null, null)
      await refreshUserWorkspace()
      setLeaveServerOpen(false)
    } catch (e) {
      alert(e instanceof Error ? e.message : "Ошибка выхода с сервера")
    } finally {
      setBusy(false)
    }
  }

  return (
    <aside className="flex h-full w-64 min-h-0 flex-col border-r border-border bg-card">
      <div className="flex items-center justify-between gap-2 border-b border-border px-3 py-3">
        <h1 className="min-w-0 flex-1 truncate text-sm font-semibold">{serverName}</h1>
        <div className="flex items-center gap-1">
          <Button
            type="button"
            size="xs"
            variant="secondary"
            disabled={busy}
            onClick={() => setInviteOpen(true)}
          >
            +
          </Button>
          <Button
            type="button"
            variant="ghost"
            size="xs"
            disabled={busy}
            onClick={() => setLeaveServerOpen(true)}
          >
            Выйти
          </Button>
          <Button
            type="button"
            variant="ghost"
            size="icon-xs"
            className="text-destructive"
            disabled={busy}
            onClick={() => setDeleteServerOpen(true)}
            aria-label="Удалить сервер"
          >
            <Trash2 className="size-3.5" />
          </Button>
        </div>
      </div>

      <div className="flex flex-wrap gap-1 border-b border-border px-2 py-2">
        <Button
          type="button"
          size="xs"
          variant="outline"
          disabled={busy}
          onClick={() => setTextOpen(true)}
        >
          <Plus className="size-3" />
          Текст
        </Button>
        <Button
          type="button"
          size="xs"
          variant="outline"
          disabled={busy}
          onClick={() => setVoiceOpen(true)}
        >
          <Plus className="size-3" />
          Голос
        </Button>
      </div>

      <div className="flex-1 space-y-4 overflow-y-auto px-3 py-3">
        <ChannelGroup
          title="Текстовые"
          icon={<Hash className="size-3.5 text-muted-foreground" />}
          items={textChannels}
          selectedId={selectedChannelId}
          onSelect={(ch) => setSelectedChannel(ch.id, "text")}
          onDelete={(ch) => void handleDeleteChannel(ch)}
          busy={busy}
        />
        <ChannelGroup
          title="Голосовые"
          icon={<Mic className="size-3.5 text-muted-foreground" />}
          items={voiceChannels}
          selectedId={selectedChannelId}
          onSelect={(ch) => setSelectedChannel(ch.id, "voice")}
          onDelete={(ch) => void handleDeleteChannel(ch)}
          busy={busy}
        />
      </div>

      <UserPresenceBar username={username} />

      <CreateChannelDialog
        open={textOpen}
        onOpenChange={setTextOpen}
        serverId={serverId}
        kind="text"
      />
      <CreateChannelDialog
        open={voiceOpen}
        onOpenChange={setVoiceOpen}
        serverId={serverId}
        kind="voice"
      />
      <Dialog open={deleteServerOpen} onOpenChange={setDeleteServerOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Удалить сервер?</DialogTitle>
            <DialogDescription>
              Сервер «{serverName}» будет удалён без возможности восстановления. Все каналы и
              данные на нём пропадут.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              disabled={busy}
              onClick={() => setDeleteServerOpen(false)}
            >
              Отмена
            </Button>
            <Button
              type="button"
              variant="destructive"
              disabled={busy}
              onClick={() => void handleDeleteServer()}
            >
              {busy ? "Удаление…" : "Удалить сервер"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={leaveServerOpen} onOpenChange={setLeaveServerOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Выйти с сервера?</DialogTitle>
            <DialogDescription>
              Вы уверены, что хотите выйти с сервера «{serverName}»? Вы будете удалены из всех каналов и не сможете вернуться без приглашения.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              disabled={busy}
              onClick={() => setLeaveServerOpen(false)}
            >
              Отмена
            </Button>
            <Button
              type="button"
              variant="destructive"
              disabled={busy}
              onClick={() => void handleLeaveServer()}
              aria-label="Выйти с сервера"
            >
              {busy ? "Выход из сервера…" : "Выйти с сервера"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={inviteOpen} onOpenChange={setInviteOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Добавить пользователей на сервер</DialogTitle>
            <DialogDescription>
              выбери друга из списка и отправь приглашение в личный чат
            </DialogDescription>
          </DialogHeader>
          <div className="max-h-72 space-y-2 overflow-y-auto">
            {friends.length === 0 ? (
              <p className="text-sm text-muted-foreground">список друзей пуст</p>
            ) : (
              friends.map((f) => (
                <div key={f.id} className="flex items-center justify-between gap-2 rounded-md border px-2 py-1.5">
                  <span className="truncate text-sm">{f.name}</span>
                  <Button
                    type="button"
                    size="xs"
                    disabled={inviteBusyId === f.id}
                    onClick={() => void inviteFriendToServer(f.id, f.name)}
                  >
                    Пригласить
                  </Button>
                </div>
              ))
            )}
          </div>
        </DialogContent>
      </Dialog>
    </aside>
  )
}

type ChannelGroupProps = {
  title: string
  icon: ReactNode
  items: ChannelRow[]
  selectedId: string | null
  onSelect: (ch: ChannelRow) => void
  onDelete: (ch: ChannelRow) => void
  busy: boolean
}

function ChannelGroup({
  title,
  icon,
  items,
  selectedId,
  onSelect,
  onDelete,
  busy,
}: ChannelGroupProps) {
  return (
    <section>
      <p className="mb-2 flex items-center gap-1.5 text-xs uppercase tracking-wide text-muted-foreground">
        {icon}
        {title}
      </p>
      <div className="space-y-1">
        {items.length === 0 ? (
          <p className="text-xs text-muted-foreground">Пусто</p>
        ) : (
          items.map((ch) => {
            const active = ch.id === selectedId
            return (
              <div key={ch.id} className="flex items-center gap-0.5">
                <Button
                  type="button"
                  variant={active ? "secondary" : "ghost"}
                  className="min-w-0 flex-1 justify-start truncate"
                  disabled={busy}
                  onClick={() => onSelect(ch)}
                >
                  {ch.name}
                </Button>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-xs"
                  className="shrink-0 text-muted-foreground hover:text-destructive"
                  disabled={busy}
                  aria-label={`Удалить ${ch.name}`}
                  onClick={() => onDelete(ch)}
                >
                  <Trash2 className="size-3.5" />
                </Button>
              </div>
            )
          })
        )}
      </div>
    </section>
  )
}
