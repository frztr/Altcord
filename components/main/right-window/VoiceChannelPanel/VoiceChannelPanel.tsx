"use client"

import { type ReactNode, useCallback, useEffect, useRef, useState } from "react"
import { MessageSquare } from "lucide-react"
import { cn } from "@/lib/utils"
import { Button } from "@/components/ui/Button"
import { useRealtimeClientStore } from "@/hooks/realtime/useClientState"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useChatInboxStore } from "@/hooks/chat/useChatInboxState"
import { useNavStore } from "@/hooks/nav/useNavState"
import { useChatMessageCreated } from "@/hooks/realtime/useChatMessageCreated"
import { setVoiceChannelTextChatOpen } from "@/lib/chat/voice-channel-text-chat-open"
import { useVoiceSession } from "@/components/voice/VoiceSessionContext"
import { useVoiceStore } from "@/hooks/voice/useVoiceState"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import { playInboundMessagePing } from "@/lib/ui/inbound-message-ping"
import {
  extractChatIdFromMessageCreatedPayload,
  mapChatMessageCreatedPayload,
} from "@/lib/realtime/map-chat-message-created"
import { notifyInfo } from "@/lib/notify"
import { resolveSenderDisplayName } from "@/lib/chat/resolve-sender-display-name"
import { VoiceJoinScreen } from "@/components/main/right-window/voice-channel-panel/VoiceJoinScreen/VoiceJoinScreen"
import TextConversationPanel from "../TextConversationPanel/TextConversationPanel"
import { VoiceActiveSession } from "../voice-channel-panel/VoiceActiveSession/VoiceActiveSession"
import styles from "./VoiceChannelPanel.module.css"

import type { ServerMessageHistoryItem } from "@/app/custom/api-message-type"

type VoiceChannelPanelProps = {
  className: string
  header: string
  channelId: string
  mobileBackAction?: ReactNode
}

function previewFromMessage(m: ServerMessageHistoryItem): string {
  const t = m.text?.trim()
  if (t) return t.length > 120 ? `${t.slice(0, 120)}…` : t
  if (m.attachments?.length) return "Вложение"
  return "Новое сообщение"
}

export default function VoiceChannelPanel({
  className,
  header,
  channelId,
  mobileBackAction,
}: VoiceChannelPanelProps) {
  const {
    busy,
    micReady,
    members,
    toggleScreenShare,
    leaveVoice,
    micAvailable,
    toggleMic,
    headphonesOn,
    toggleHeadphones,
  } = useVoiceSession()

  const [textChatOpen, setTextChatOpen] = useState(false)
  const textChatOpenRef = useRef(textChatOpen)
  const chatUnread = useChatInboxStore(
    (s) => s.unreadByChatId[channelId.trim().toLowerCase()] ?? 0
  )
  const markRead = useChatInboxStore((s) => s.markRead)
  const clientId = useRealtimeClientStore((s) => s.clientId)
  const username = useAuthStore((s) => s.user?.username ?? "User")
  const selfId = useAuthStore((s) => s.user?.id ?? "")
  const selfName = username

  const selectedServerId = useNavStore((s) => s.selectedServerId)
  const friends = useWorkspaceStore((s) => s.friends)
  const serverInfoById = useWorkspaceStore((s) => s.serverInfoById)

  const session = useVoiceStore((s) => s.session)
  const {
    connected,
    phase,
    run,
    connectToVoice,
    remoteScreenVideos,
    localScreenVideoTrack,
    setScreenShareWatchTarget,
    participantChannelVolumes,
    setParticipantChannelVolume,
    screenShareChannelVolumes,
    setScreenShareChannelVolume,
  } = useVoiceSession()

  const inThisVoiceChannel = Boolean(
    connected && session?.voiceChatId && session.voiceChatId === channelId
  )

  const showConnectingDots = phase === "connecting" || phase === "reconnecting"
  const channelTitle = header.split("›").at(-1)?.trim() || "Голосовой канал"
  const chatPanelTitle = `${channelTitle} · чат`
  const initials = username.slice(0, 2).toUpperCase()
  const toInitials = (name: string) => name.slice(0, 2).toUpperCase()

  const channelIdKey = channelId.trim().toLowerCase()
  const selfIdKey = selfId.trim().toLowerCase()

  useEffect(() => {
    textChatOpenRef.current = textChatOpen
  }, [textChatOpen])

  useEffect(() => {
    setVoiceChannelTextChatOpen(textChatOpen ? channelId : null)
    return () => setVoiceChannelTextChatOpen(null)
  }, [textChatOpen, channelId])

  const handleToggleTextChat = useCallback(() => {
    setTextChatOpen((prev) => {
      const next = !prev
      if (next) {
        markRead(channelId)
      }
      return next
    })
  }, [channelId, markRead])

  const onRemoteChatMessage = useCallback(
    (raw: unknown) => {
      const incomingChatId = extractChatIdFromMessageCreatedPayload(raw)
      if (
        !incomingChatId ||
        incomingChatId.trim().toLowerCase() !== channelIdKey
      )
        return

      const mapped = mapChatMessageCreatedPayload(raw)
      if (!mapped) return
      if (mapped.fromUserId.trim().toLowerCase() === selfIdKey) return

      const voice = useVoiceStore.getState()
      const activeVoiceId =
        voice.session?.voiceChatId?.trim().toLowerCase() ?? ""
      const inThisVoiceSession =
        voice.connected && activeVoiceId === channelIdKey
      if (!inThisVoiceSession || textChatOpenRef.current) return

      const serverMembers = selectedServerId
        ? serverInfoById[selectedServerId]?.members
        : undefined
      const author = resolveSenderDisplayName({
        fromUserId: mapped.fromUserId,
        author: mapped.author,
        chat: undefined,
        friends,
        serverMembers,
        voiceMembers: members,
      })
      const preview = previewFromMessage(mapped)
      notifyInfo(preview, `${author} · ${channelTitle}`)
      playInboundMessagePing()

      if (
        typeof Notification !== "undefined" &&
        Notification.permission === "granted"
      ) {
        try {
          new Notification(`${author} — ${channelTitle}`, {
            body: preview,
            tag: `voice-text-${channelIdKey}`,
            silent: true,
          })
        } catch {
          /* ignore */
        }
      }
    },
    [
      channelIdKey,
      channelTitle,
      selfIdKey,
      selectedServerId,
      serverInfoById,
      friends,
      members,
    ]
  )

  useChatMessageCreated(onRemoteChatMessage)

  useEffect(() => {
    if (
      typeof Notification === "undefined" ||
      typeof Notification.requestPermission !== "function"
    )
      return
    if (Notification.permission !== "default") return
    void Notification.requestPermission().catch(() => {})
  }, [])

  const phaseLabel =
    phase === "connecting"
      ? "Подключение…"
      : phase === "reconnecting"
        ? "Переподключение…"
        : phase === "disconnecting"
          ? "Отключение…"
          : null

  const handleVoiceJoin = useCallback(async () => {
    await run(async () => {
      if (!clientId) throw new Error("Нет соединения с событиями.")
      await connectToVoice(clientId, channelId)
    })
  }, [channelId, clientId, run, connectToVoice])

  return (
    <section
      className={cn(
        styles["voice-channel"],
        textChatOpen && styles["voice-channel--with-chat"],
        className
      )}
    >
      <div className={styles["voice-channel-main-content"]}>
        <div className={styles["voice-channel-header"]}>
          {mobileBackAction}
          <span className={styles["voice-channel-header__title"]}>
            {header}
          </span>
          <Button
            id="voice-text-chat-toggle"
            type="button"
            variant="ghost"
            size="sm"
            className={styles["voice-channel-toggle-chat-button"]}
            aria-expanded={textChatOpen}
            aria-controls="voice-channel-text-chat"
            aria-label={
              chatUnread > 0
                ? `Чат, непрочитанных: ${chatUnread > 99 ? "99+" : chatUnread}`
                : textChatOpen
                  ? "Скрыть чат"
                  : "Открыть чат"
            }
            onClick={handleToggleTextChat}
          >
            <span
              className={
                styles["voice-channel-toggle-chat-button__icon-wrapper"]
              }
            >
              <MessageSquare
                className={styles["voice-channel-chat-button__icon"]}
                aria-hidden
              />
              {chatUnread > 0 ? (
                <span
                  className={styles["voice-channel-chat-button__unread-badge"]}
                >
                  {chatUnread > 99 ? "99+" : chatUnread}
                </span>
              ) : null}
            </span>
            <span className={styles["voice-channel-chat-button__text"]}>
              {textChatOpen ? "Скрыть чат" : "Чат"}
            </span>
          </Button>
        </div>

        {!inThisVoiceChannel ? (
          <VoiceJoinScreen
            initials={initials}
            channelTitle={channelTitle}
            phaseLabel={phaseLabel}
            showConnectingDots={showConnectingDots}
            busy={busy}
            clientId={clientId}
            onJoin={handleVoiceJoin}
          />
        ) : (
          <VoiceActiveSession
            phaseLabel={phaseLabel}
            members={members}
            showConnectingDots={showConnectingDots}
            micMuted={!micAvailable}
            deafened={!headphonesOn}
            busy={busy}
            clientId={clientId}
            micReady={micReady}
            localScreenSharing={Boolean(
              members.find((m) => m.isLocal)?.screenSharing
            )}
            localScreenVideoTrack={localScreenVideoTrack}
            remoteScreenVideos={remoteScreenVideos}
            localScreenShareLabel={`${username} (вы)`}
            toInitials={toInitials}
            onToggleMute={() => void toggleMic()}
            onToggleDeafen={() => void toggleHeadphones()}
            onToggleScreenShare={toggleScreenShare}
            setScreenShareWatchTarget={setScreenShareWatchTarget}
            participantChannelVolumes={participantChannelVolumes}
            setParticipantChannelVolume={setParticipantChannelVolume}
            screenShareChannelVolumes={screenShareChannelVolumes}
            setScreenShareChannelVolume={setScreenShareChannelVolume}
            onLeave={() =>
              void run(async () => {
                if (!clientId) throw new Error("Нет соединения с событиями.")
                await leaveVoice(clientId)
              })
            }
          />
        )}
      </div>

      {textChatOpen ? (
        <div
          id="voice-channel-text-chat"
          className={styles["voice-channel-chat-panel-wrapper"]}
        >
          <TextConversationPanel
            key={`voice-embed-${channelId}`}
            embedMode
            title={chatPanelTitle}
            channelId={channelId}
            selfName={selfName}
            className={styles["voice-channel-chat-panel"]}
          />
        </div>
      ) : null}
    </section>
  )
}
