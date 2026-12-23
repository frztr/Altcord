"use client"

import { useEffect } from "react"
import { ChevronLeft } from "lucide-react"

import { Button } from "@/components/ui/Button"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useNavStore } from "@/hooks/nav/useNavState"
import { getChatDisplayLabel } from "@/lib/chat/get-chat-display-label"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import {
  HomePlaceholder,
  PickChannelPlaceholder,
} from "../right-window/PlaceHolders/PlaceHolders"
import FriendsView from "../right-window/FriendsView/FriendsView"
import TextConversationPanel from "../right-window/TextConversationPanel/TextConversationPanel"
import VoiceChannelPanel from "../right-window/VoiceChannelPanel/VoiceChannelPanel"
import styles from "./RightWindow.module.css"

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
      className={styles["back-button"]}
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
      <ChevronLeft className={styles["back-button__icon"]} />
    </Button>
  )

  if (mainView === "friends" && !selectedServerId && !selectedDmChatId) {
    return (
      <FriendsView
        className={styles["view-wrapper"]}
        mobileBackAction={backButton}
      />
    )
  }

  if (selectedDmChatId) {
    const chat = chats.find((c) => c.chatId === selectedDmChatId)
    const title = chat ? getChatDisplayLabel(chat, selfUserId) : ""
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
        className={styles["view-wrapper"]}
        groupMembers={groupMembers}
        mobileBackAction={backButton}
      />
    )
  }

  if (selectedServerId && (!selectedChannelId || !selectedChannelKind)) {
    return <PickChannelPlaceholder className={styles["view-wrapper"]} />
  }

  if (!selectedServerId || !selectedChannelId || !selectedChannelKind) {
    return (
      <HomePlaceholder
        className={styles["view-wrapper"]}
        loadError={loadError}
      />
    )
  }

  const server = servers.find((s) => s.id === selectedServerId)
  const channel = (channelsByServerId[selectedServerId] ?? []).find(
    (c) => c.id === selectedChannelId
  )

  const header = `${server?.name ?? "Сервер"} › ${channel?.name ?? "канал"}`

  if (selectedChannelKind === "voice") {
    return (
      <VoiceChannelPanel
        className={styles["view-wrapper"]}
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
      className={styles["view-wrapper"]}
      mobileBackAction={backButton}
    />
  )
}
