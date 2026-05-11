"use client"

import { type ReactNode, useCallback, useMemo } from "react"

import { useRealtimeClientStore } from "@/hooks/realtime/client-state"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useVoiceSession } from "@/hooks/voice/voice-session-context"
import { useVoiceStore } from "@/hooks/voice/voice-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { getActiveVoiceMembersForChannel } from "@/lib/voice/active-voice"
import { cn } from "@/lib/utils"
import { VoiceActiveSession } from "./voice-channel-panel/voice-active-session"
import { VoicePrejoinScreen } from "./voice-channel-panel/voice-prejoin-screen"

type VoiceChannelPanelProps = {
  className: string
  header: string
  channelId: string
  mobileBackAction?: ReactNode
}

export default function VoiceChannelPanel({
  className,
  header,
  channelId,
  mobileBackAction,
}: VoiceChannelPanelProps) {
  const clientId = useRealtimeClientStore((s) => s.clientId)
  const selectedServerId = useNavStore((s) => s.selectedServerId)
  const username = useAuthStore((s) => s.user?.username ?? "User")
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const serverInfoById = useWorkspaceStore((s) => s.serverInfoById)
  const serverMembersFromStore = useWorkspaceStore((s) =>
    selectedServerId ? s.serverInfoById[selectedServerId]?.members : undefined,
  )
  const serverMembers = serverMembersFromStore ?? []

  const session = useVoiceStore((s) => s.session)
  const {
    busy,
    micMuted,
    connected,
    members,
    phase,
    run,
    connectToVoice,
    leaveVoice,
    toggleMicMute,
    micReady,
  } = useVoiceSession()

  const inThisVoiceChannel = Boolean(
    connected && session?.voiceChatId && session.voiceChatId === channelId,
  )

  const showConnectingDots = phase === "connecting" || phase === "reconnecting"
  const channelTitle = header.split("›").at(-1)?.trim() || "Голосовой канал"
  const initials = username.slice(0, 2).toUpperCase()
  const toInitials = (name: string) => name.slice(0, 2).toUpperCase()
  const activeChannelUsers = getActiveVoiceMembersForChannel(serverMembers, channelId).filter(
    (member) => member.id !== selfUserId,
  )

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
        "flex min-h-0 flex-col bg-[#2f3136] text-[#dbdee1]",
        className,
      )}
    >
      <div className="flex shrink-0 items-center gap-2 border-b border-black/20 px-4 py-3 text-sm font-semibold shadow-sm">
        {mobileBackAction}
        <span className="min-w-0 flex-1 truncate">{header}</span>
      </div>

      {!inThisVoiceChannel ? (
        <VoicePrejoinScreen
          initials={initials}
          activeUsers={activeChannelUsers}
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
          micMuted={micMuted}
          busy={busy}
          clientId={clientId}
          micReady={micReady}
          toInitials={toInitials}
          onToggleMute={toggleMicMute}
          onLeave={() =>
            void run(async () => {
              if (!clientId) throw new Error("Нет соединения с событиями.")
              await leaveVoice(clientId)
            })
          }
        />
      )}
    </section>
  )
}
