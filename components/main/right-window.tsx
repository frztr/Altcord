"use client"

import { useEffect } from "react"
import { ChevronLeft } from "lucide-react"

import { Button } from "@/components/ui/button"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { getChatDisplayLabel } from "@/lib/chat/get-chat-display-label"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { HomePlaceholder, PickChannelPlaceholder } from "./right-window/placeholders"
import FriendsView from "./right-window/friends-view"
import TextConversationPanel from "./right-window/text-conversation-panel"
import VoiceChannelPanel from "./right-window/voice-channel-panel"

const panelShell =
  "flex h-[100svh] min-w-0 flex-1 flex-col overflow-hidden border-0 bg-card text-card-foreground sm:h-[calc(100svh-2rem)] sm:rounded-xl sm:border sm:border-border"

export default function RightWindow({
  onMobileBack,
}: {
  onMobileBack?: () => void
}) {
  const mainView = useNavStore((s) => s.mainView)
  const selectedServerId = useNavStore((s) => s.selectedServerId)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const selectedChannelKind = useNavStore((s) => s.selectedChannelKind)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const setSelectedChannel = useNavStore((s) => s.setSelectedChannel)
  const setMainView = useNavStore((s) => s.setMainView)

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
  const backButton = (
    <Button
      type="button"
      size="icon-xs"
      variant="ghost"
      className="sm:hidden"
      aria-label="Назад"
      onClick={() => {
        if (selectedDmChatId) {
          setSelectedDmChat(null)
          setMainView("chat")
        } else if (selectedChannelId && selectedChannelKind) {
          setSelectedChannel(null, null)
        } else if (mainView === "friends") {
          setMainView("chat")
        }
        onMobileBack?.()
      }}
    >
      <ChevronLeft className="size-4" />
    </Button>
  )

  if (mainView === "friends" && !selectedServerId && !selectedDmChatId) {
    return <FriendsView className={panelShell} mobileBackAction={backButton} />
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
        mobileBackAction={backButton}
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
        mobileBackAction={backButton}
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
      mobileBackAction={backButton}
    />
  )
}
