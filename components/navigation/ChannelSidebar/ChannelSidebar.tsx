"use client"

import { Hash, Mic } from "lucide-react"
import { useEffect, useMemo, useState } from "react"

import UserPanel from "@/components/layout/UserPanel/UserPanel"
import { ChannelGroup } from "@/components/navigation/channel-sidebar/ChannelGroup/ChannelGroup"
import { ChannelSidebarAddToolbar } from "@/components/navigation/channel-sidebar/AddChannelToolbar/AddChannelToolbar"
import { ChannelSidebarDialogs } from "@/components/navigation/channel-sidebar/SidebarDialogs/SidebarDialogs"
import { ChannelSidebarServerHeader } from "@/components/navigation/channel-sidebar/ServerHeader/ServerHeader"
import CreateChannelDialog from "@/components/server/CreateChannelDialog/CreateChannelDialog"
import { useChatInboxStore } from "@/hooks/chat/useChatInboxState"
import {
  createServerInviteLink,
  deleteServer,
  fetchServerInfo,
  leaveServer,
} from "@/lib/api/servers"
import { deleteTextChannel, deleteVoiceChannel } from "@/lib/api/channels"
import { useNavStore } from "@/hooks/nav/useNavState"
import {
  useWorkspaceStore,
  type ChannelRow,
} from "@/hooks/workspace/useWorkspaceStore"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { sendMessage } from "@/lib/api/messages"
import { findChatWithFriendUser } from "@/lib/chat/find-chat-with-friend"
import { canDeleteServer } from "@/lib/server-permissions"
import { useVoiceStore } from "@/hooks/voice/useVoiceState"
import { mergeActiveVoiceChannelIds } from "@/lib/voice/active-voice"
import { notifyError, notifySuccess } from "@/lib/notify"
import { clearStoredMessages } from "../../main/right-window/message-storage"
import styles from "./ChannelSidebar.module.css"

type ChannelSidebarProps = {
  serverId: string
  serverName: string
}

export default function ChannelSidebar({
  serverId,
  serverName,
}: ChannelSidebarProps) {
  const channelsByServerId = useWorkspaceStore((s) => s.channelsByServerId)
  const removeChannel = useWorkspaceStore((s) => s.removeChannel)
  const removeServer = useWorkspaceStore((s) => s.removeServer)
  const setSelectedServerId = useNavStore((s) => s.setSelectedServerId)
  const setSelectedChannel = useNavStore((s) => s.setSelectedChannel)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const username = useAuthStore((s) => s.user?.username ?? "…")
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const friends = useWorkspaceStore((s) => s.friends)
  const chats = useWorkspaceStore((s) => s.chats)
  const serverInfo = useWorkspaceStore((s) => s.serverInfoById[serverId])
  const setServerMembers = useWorkspaceStore((s) => s.setServerMembers)
  const server = useWorkspaceStore((s) =>
    s.servers.find((item) => item.id === serverId)
  )
  const unreadByChatId = useChatInboxStore((s) => s.unreadByChatId)

  const voiceConnected = useVoiceStore((s) => s.connected)
  const voiceSession = useVoiceStore((s) => s.session)
  const liveKitVoiceMembers = useVoiceStore((s) => s.members)
  const liveKitVoiceChannelId =
    voiceConnected && voiceSession?.voiceChatId?.trim()
      ? voiceSession.voiceChatId
      : null

  const [textOpen, setTextOpen] = useState(false)
  const [voiceOpen, setVoiceOpen] = useState(false)
  const [inviteOpen, setInviteOpen] = useState(false)
  const [deleteServerOpen, setDeleteServerOpen] = useState(false)
  const [deleteChannelTarget, setDeleteChannelTarget] =
    useState<ChannelRow | null>(null)
  const [inviteBusyId, setInviteBusyId] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)
  const [leaveServerOpen, setLeaveServerOpen] = useState(false)

  const channels = channelsByServerId[serverId] ?? []
  const serverMembers = serverInfo?.members ?? []

  const canManageServer = canDeleteServer(server, selfUserId)

  const textChannels = channels.filter((c) => c.kind === "text")
  const voiceChannels = channels.filter((c) => c.kind === "voice")
  const activeVoiceChannelIds = useMemo(
    () =>
      mergeActiveVoiceChannelIds(
        serverMembers,
        serverInfo?.voiceClientsByChannelId
      ),
    [serverMembers, serverInfo?.voiceClientsByChannelId]
  )
  const memberIds = new Set(serverMembers.map((m) => m.id.trim().toLowerCase()))
  const inviteCandidates = friends.filter(
    (f) => !memberIds.has(f.id.trim().toLowerCase())
  )

  useEffect(() => {
    let active = true
    const load = () => {
      void fetchServerInfo(serverId)
        .then((info) => {
          if (!active) return
          setServerMembers(
            serverId,
            info.members ?? [],
            info.voiceClientsByChannelId ?? {}
          )
        })
        .catch(() => {})
    }
    load()
    const t = window.setInterval(load, 12_000)
    return () => {
      active = false
      window.clearInterval(t)
    }
  }, [serverId, setServerMembers])

  const handleDeleteServer = async () => {
    setBusy(true)
    try {
      await deleteServer(serverId)
      removeServer(serverId)
      setSelectedServerId(null)
      setSelectedChannel(null, null)
      await refreshUserWorkspace()
      setDeleteServerOpen(false)
      notifySuccess("Сервер удален")
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Ошибка удаления сервера")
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
      setDeleteChannelTarget(null)
      notifySuccess("Канал удален")
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Ошибка удаления канала")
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
          friendName
        )
      }
      if (!chat) {
        notifyError("Не удалось создать личный диалог с пользователем")
        return
      }

      await sendMessage(chat.chatId, text, [], { exactText: true })
      notifySuccess("Приглашение отправлено")
    } catch (e) {
      notifyError(
        e instanceof Error ? e.message : "Не удалось пригласить пользователя"
      )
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
      notifyError(e instanceof Error ? e.message : "Ошибка выхода с сервера")
    } finally {
      setBusy(false)
    }
  }

  return (
    <aside className={styles["channel-sidebar"]}>
      <ChannelSidebarServerHeader
        serverName={serverName}
        busy={busy}
        canManageServer={canManageServer}
        onOpenInvite={() => setInviteOpen(true)}
        onOpenLeave={() => setLeaveServerOpen(true)}
        onRequestDeleteServer={() => setDeleteServerOpen(true)}
      />

      <ChannelSidebarAddToolbar
        busy={busy}
        onAddText={() => setTextOpen(true)}
        onAddVoice={() => setVoiceOpen(true)}
      />

      <div className={styles["channel-group-list"]}>
        <ChannelGroup
          title="Текстовые каналы"
          icon={<Hash className={styles["channel-group__icon"]} />}
          items={textChannels}
          selectedId={selectedChannelId}
          onSelect={(ch) => setSelectedChannel(ch.id, "text")}
          onDelete={(ch) => setDeleteChannelTarget(ch)}
          canDelete={canManageServer}
          busy={busy}
          activeVoiceChannelIds={activeVoiceChannelIds}
          unreadByChatId={unreadByChatId}
        />
        <ChannelGroup
          title="Голосовые каналы"
          icon={<Mic className={styles["channel-group__icon"]} />}
          items={voiceChannels}
          selectedId={selectedChannelId}
          onSelect={(ch) => setSelectedChannel(ch.id, "voice")}
          onDelete={(ch) => setDeleteChannelTarget(ch)}
          canDelete={canManageServer}
          busy={busy}
          showEmptyPlaceholder={false}
          activeVoiceChannelIds={activeVoiceChannelIds}
          unreadByChatId={unreadByChatId}
          liveKitVoiceChannelId={liveKitVoiceChannelId}
          liveKitVoiceMembers={liveKitVoiceMembers}
          voiceClientsByChannelId={serverInfo?.voiceClientsByChannelId}
        />
      </div>

      <UserPanel username={username} />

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

      <ChannelSidebarDialogs
        serverName={serverName}
        busy={busy}
        deleteServerOpen={deleteServerOpen}
        onDeleteServerOpenChange={setDeleteServerOpen}
        onConfirmDeleteServer={handleDeleteServer}
        deleteChannelTarget={deleteChannelTarget}
        onDeleteChannelOpenChange={(open) => {
          if (!open) setDeleteChannelTarget(null)
        }}
        onConfirmDeleteChannel={() => {
          if (!deleteChannelTarget) return
          void handleDeleteChannel(deleteChannelTarget)
        }}
        leaveServerOpen={leaveServerOpen}
        onLeaveServerOpenChange={setLeaveServerOpen}
        onConfirmLeaveServer={handleLeaveServer}
        inviteOpen={inviteOpen}
        onInviteOpenChange={setInviteOpen}
        inviteCandidates={inviteCandidates}
        inviteBusyId={inviteBusyId}
        onInviteFriend={inviteFriendToServer}
      />
    </aside>
  )
}
