"use client"

import { type ReactNode, useCallback, useEffect, useRef, useState } from "react"
import { MessageSquare } from "lucide-react"

import { Button } from "@/components/ui/button"
import { useRealtimeClientStore } from "@/hooks/realtime/client-state"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useChatInboxStore } from "@/hooks/chat/chat-inbox-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useChatMessageCreated } from "@/hooks/realtime/use-chat-message-created"
import { setVoiceChannelTextChatOpen } from "@/lib/chat/voice-channel-text-chat-open"
import { useVoiceSession } from "@/hooks/voice/voice-session-context"
import { useVoiceStore } from "@/hooks/voice/voice-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { playInboundMessagePing } from "@/lib/ui/inbound-message-ping"
import {
  extractChatIdFromMessageCreatedPayload,
  mapChatMessageCreatedPayload,
} from "@/lib/realtime/map-chat-message-created"
import { notifyInfo } from "@/lib/notify"
import { resolveSenderDisplayName } from "@/lib/chat/resolve-sender-display-name"
import { cn } from "@/lib/utils"
import TextConversationPanel from "./text-conversation-panel"
import { VoiceActiveSession } from "./voice-channel-panel/voice-active-session"
import { VoicePrejoinScreen } from "./voice-channel-panel/voice-prejoin-screen"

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
    (s) => s.unreadByChatId[channelId.trim().toLowerCase()] ?? 0,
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
    connected && session?.voiceChatId && session.voiceChatId === channelId,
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
      if (!incomingChatId || incomingChatId.trim().toLowerCase() !== channelIdKey) return

      const mapped = mapChatMessageCreatedPayload(raw)
      if (!mapped) return
      if (mapped.fromUserId.trim().toLowerCase() === selfIdKey) return

      const voice = useVoiceStore.getState()
      const activeVoiceId = voice.session?.voiceChatId?.trim().toLowerCase() ?? ""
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

      if (typeof Notification !== "undefined" && Notification.permission === "granted") {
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
    [channelIdKey, channelTitle, selfIdKey, selectedServerId, serverInfoById, friends, members],
  )

  useChatMessageCreated(onRemoteChatMessage)

  useEffect(() => {
    if (typeof Notification === "undefined" || typeof Notification.requestPermission !== "function")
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
        "flex min-h-0 flex-1 flex-col bg-[#2f3136] text-[#dbdee1]",
        textChatOpen && "lg:flex-row lg:items-stretch",
        className
      )}
    >
      <div className="flex min-h-0 flex-1 flex-col">
        <div className="flex shrink-0 items-center gap-2 border-b border-black/20 px-4 py-3 text-sm font-semibold shadow-sm">
          {mobileBackAction}
          <span className="min-w-0 flex-1 truncate">{header}</span>
          <Button
            id="voice-text-chat-toggle"
            type="button"
            variant="ghost"
            size="sm"
            className="relative shrink-0 gap-1.5 text-[#b5bac1] hover:bg-white/10 hover:text-[#dbdee1]"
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
            <span className="relative inline-flex text-foreground">
              <MessageSquare className="size-4 shrink-0" aria-hidden />
              {chatUnread > 0 ? (
                <span className="absolute -top-2 -right-2 flex h-[18px] min-w-[18px] items-center justify-center rounded-full bg-[#ed4245] px-1 text-[10px] leading-none font-bold text-foreground shadow-sm">
                  {chatUnread > 99 ? "99+" : chatUnread}
                </span>
              ) : null}
            </span>
            <span className="hidden sm:inline text-foreground">
              {textChatOpen ? "Скрыть чат" : "Чат"}
            </span>
          </Button>
        </div>

        {!inThisVoiceChannel ? (
          <VoicePrejoinScreen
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
          className={cn(
            "flex min-h-0 flex-col border-black/30 max-lg:h-[min(42vh,360px)] max-lg:max-h-[50vh] max-lg:flex-shrink-0 max-lg:border-t",
            "lg:h-auto lg:min-h-0 lg:w-[min(480px,42%)] lg:min-w-[280px] lg:flex-none lg:border-l"
          )}
        >
          <TextConversationPanel
            key={`voice-embed-${channelId}`}
            embedMode
            title={chatPanelTitle}
            channelId={channelId}
            selfName={selfName}
            className="h-full min-h-0 w-full flex-1 flex-col overflow-hidden border-0 shadow-none sm:rounded-none"
          />
        </div>
      ) : null}
    </section>
  )
}
