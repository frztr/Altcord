"use client"

import { useEffect } from "react"

import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { getChatDisplayLabel } from "@/lib/chat/get-chat-display-label"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { HomePlaceholder, PickChannelPlaceholder } from "./right-window/placeholders"
import FriendsView from "./right-window/friends-view"
import TextConversationPanel from "./right-window/text-conversation-panel"
import VoiceChannelPanel from "./right-window/voice-channel-panel"

const panelShell =
  "flex h-[calc(100svh-2rem)] min-w-0 flex-1 flex-col overflow-hidden rounded-xl border border-border bg-card text-card-foreground"

export default function RightWindow() {
  const mainView = useNavStore((s) => s.mainView)
  const selectedServerId = useNavStore((s) => s.selectedServerId)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const selectedChannelKind = useNavStore((s) => s.selectedChannelKind)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)

  useEffect(() => {
    if (!selectedDmChatId) return
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key !== "Escape") return
      if (document.querySelector("[data-slot=dialog-content]")) return
      e.preventDefault()
      setSelectedDmChat(null)
    }
    window.addEventListener("keydown", onKeyDown)
    return () => window.removeEventListener("keydown", onKeyDown)
  }, [selectedDmChatId, setSelectedDmChat])

  const servers = useWorkspaceStore((s) => s.servers)
  const channelsByServerId = useWorkspaceStore((s) => s.channelsByServerId)
  const chats = useWorkspaceStore((s) => s.chats)
  const loadError = useWorkspaceStore((s) => s.loadError)
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const selfName = useAuthStore((s) => s.user?.username ?? "Вы")

  if (mainView === "friends" && !selectedServerId && !selectedDmChatId) {
    return <FriendsView className={panelShell} />
  }

  if (selectedDmChatId) {
    const chat = chats.find((c) => c.chatId === selectedDmChatId)
    const title = chat
      ? getChatDisplayLabel(chat, selfUserId)
      : ""
    const groupMembers =
      chat && (chat.chatType ?? "").trim().toLowerCase() === "group"
        ? chat.users
        : []
    return (
      <TextConversationPanel
        key={`dm-${selectedDmChatId}`}
        title={title}
        channelId={selectedDmChatId}
        selfName={selfName}
        className={panelShell}
        groupMembers={groupMembers}
      />
    )
  }

  if (
    selectedServerId &&
    (!selectedChannelId || !selectedChannelKind)
  ) {
    return <PickChannelPlaceholder className={panelShell} />
  }

  if (!selectedServerId || !selectedChannelId || !selectedChannelKind) {
    return (
      <HomePlaceholder className={panelShell} loadError={loadError} />
    )
  }

  const server = servers.find((s) => s.id === selectedServerId)
  const channel = (channelsByServerId[selectedServerId] ?? []).find(
    (c) => c.id === selectedChannelId,
  )

  const header = `${server?.name ?? "Сервер"} › ${channel?.name ?? "канал"}`

  if (selectedChannelKind === "voice") {
    return (
      <VoiceChannelPanel
        key={`vc-${selectedChannelId}`}
        className={panelShell}
        header={header}
        channelId={selectedChannelId}
      />
    )
  }

  return (
    <TextConversationPanel
      key={`tc-${selectedChannelId}`}
      title={header}
      channelId={selectedChannelId}
      selfName={selfName}
      className={panelShell}
    />
  )
}
