"use client"

import { type ReactNode } from "react"

import { useRealtimeClientStore } from "@/hooks/realtime/client-state"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useVoiceRoomSession } from "@/hooks/voice/use-voice-room-session"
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
  const username = useAuthStore((s) => s.user?.username ?? "User")

  const {
    busy,
    micApiOk,
    micMuted,
    connected,
    members,
    phase,
    run,
    connectToVoice,
    leaveVoice,
    toggleMicMute,
    micReady,
  } = useVoiceRoomSession(channelId)

  const showConnectingDots = phase === "connecting" || phase === "reconnecting"
  const channelTitle = header.split("›").at(-1)?.trim() || "Голосовой канал"
  const initials = username.slice(0, 2).toUpperCase()
  const toInitials = (name: string) => name.slice(0, 2).toUpperCase()

  const phaseLabel =
    phase === "connecting"
      ? "Подключение…"
      : phase === "reconnecting"
        ? "Переподключение…"
        : phase === "disconnecting"
          ? "Отключение…"
          : null

  return (
    <section
      className={cn(
        "flex min-h-0 flex-col bg-[#1e1f22] text-[#dbdee1]",
        className,
      )}
    >
      <div className="flex shrink-0 items-center gap-2 border-b border-black/40 px-4 py-3 text-sm font-semibold shadow-sm">
        {mobileBackAction}
        <span className="min-w-0 flex-1 truncate">{header}</span>
      </div>

      {!connected ? (
        <VoicePrejoinScreen
          initials={initials}
          channelTitle={channelTitle}
          phaseLabel={phaseLabel}
          showConnectingDots={showConnectingDots}
          micApiOk={micApiOk}
          busy={busy}
          clientId={clientId}
          onJoin={() =>
            void run(async () => {
              if (!clientId) throw new Error("Нет соединения с событиями.")
              await connectToVoice(clientId)
            })
          }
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
