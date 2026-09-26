import { HeadphoneOff, Headphones, Mic, MicOff, Monitor, MonitorOff, PhoneOff } from "lucide-react"
import { cn } from "@/lib/utils"
import { useVoiceSession } from "@/hooks/voice/voice-session-context"
import { useRealtimeClientStore } from "@/hooks/realtime/client-state"
import { useVoiceStore } from "@/hooks/voice/voice-state"

type VoiceCallControlsProps = {
  busy: boolean
  clientId: string | null
  micMuted: boolean
  deafened: boolean
  micReady: boolean
  screenSharing: boolean
  onToggleMute: () => void
  onToggleDeafen: () => void
  onToggleScreenShare: () => void
  onLeave: () => void
  compact?: boolean
}

export function VoiceCallControls({
  compact
}: VoiceCallControlsProps) {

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

  const screenSharing = Boolean(members.find((m) => m.isLocal)?.screenSharing)

  const clientId = useRealtimeClientStore.getState().clientId

  const connected = useVoiceStore((s) => s.connected)

  return (
    <div
      className={cn(
        "flex shrink-0 flex-wrap items-center justify-center bg-transparent",
        compact
          ? "gap-2 px-3 py-2 sm:gap-2.5 sm:py-2.5"
          : "gap-3 px-4 py-3 sm:gap-4"
      )}
    >
      <button
        type="button"
        title={micAvailable ? "Включить микрофон" : "Выключить микрофон"}
        disabled={busy || !micReady}
        onClick={() => void toggleMic()}
        className={cn(
          "flex items-center justify-center rounded-full transition-colors",
          compact ? "size-10 sm:size-11" : "size-14",
          micAvailable
            ? "bg-[#4e5058] text-white hover:bg-[#5d6169]"
            : "bg-[#ed4245] text-white hover:bg-[#c03537]"
        )}
      >
        {micAvailable ? (
          <Mic className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
        ) : (
          <MicOff className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
        )}
      </button>
      <button
        type="button"
        title={
          headphonesOn
            ? "Выключить звук канала и микрофон"
            : "Включить звук канала (микрофон останется как есть)"
        }
        disabled={busy || !micReady}
        onClick={() => void toggleHeadphones()}
        className={cn(
          "flex items-center justify-center rounded-full transition-colors",
          compact ? "size-10 sm:size-11" : "size-14",
          headphonesOn
            ? "bg-[#4e5058] text-white hover:bg-[#5d6169]"
            : "bg-[#ed4245] text-white hover:bg-[#c03537]"
        )}
      >
        {headphonesOn ? (
          <Headphones
            className={compact ? "size-4 sm:size-[18px]" : "size-6"}
          />
        ) : (
          <HeadphoneOff
            className={compact ? "size-4 sm:size-[18px]" : "size-6"}
          />
        )}
      </button>
      <button
        type="button"
        title={
          screenSharing
            ? "Остановить демонстрацию экрана"
            : "Демонстрация экрана"
        }
        disabled={busy || !micReady}
        onClick={() => void toggleScreenShare()}
        className={cn(
          "flex items-center justify-center rounded-full transition-colors",
          compact ? "size-10 sm:size-11" : "size-14",
          screenSharing
            ? "bg-[#23a559] text-white hover:bg-[#1e8f4d]"
            : "bg-[#4e5058] text-white hover:bg-[#5d6169]"
        )}
      >
        {screenSharing ? (
          <MonitorOff
            className={compact ? "size-4 sm:size-[18px]" : "size-6"}
          />
        ) : (
          <Monitor className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
        )}
      </button>
      <button
        type="button"
        title="Отключиться от голоса"
        disabled={busy || !clientId}
        className={cn(
          "flex items-center justify-center rounded-full bg-[#ed4245] text-white transition-colors hover:bg-[#c03537] disabled:opacity-50",
          compact ? "size-10 sm:size-11" : "size-14"
        )}
        onClick={async () => {
          if (!clientId) throw new Error("Нет соединения с событиями.")
          await leaveVoice(clientId)
        }}
      >
        <PhoneOff className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
      </button>
    </div>
  )
}
