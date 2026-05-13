import { HeadphoneOff, Headphones, Mic, MicOff, Monitor, MonitorOff, PhoneOff } from "lucide-react"
import { cn } from "@/lib/utils"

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
  /** Узкая полоса под стримом — меньше кнопки, больше места под видео */
  compact?: boolean
}

export function VoiceCallControls({
  busy,
  clientId,
  micMuted,
  deafened,
  micReady,
  screenSharing,
  onToggleMute,
  onToggleDeafen,
  onToggleScreenShare,
  onLeave,
  compact = false,
}: VoiceCallControlsProps) {
  return (
    <div
      className={cn(
        "flex shrink-0 flex-wrap items-center justify-center bg-transparent",
        compact
          ? "gap-2 px-3 py-2 sm:gap-2.5 sm:py-2.5"
          : "gap-3 px-4 py-3 sm:gap-4",
      )}
    >
      <button
        type="button"
        title={micMuted ? "Включить микрофон" : "Выключить микрофон"}
        disabled={busy || !micReady}
        onClick={() => void onToggleMute()}
        className={cn(
          "flex items-center justify-center rounded-full transition-colors",
          compact ? "size-10 sm:size-11" : "size-14",
          micMuted
            ? "bg-[#ed4245] text-white hover:bg-[#c03537]"
            : "bg-[#4e5058] text-white hover:bg-[#5d6169]",
        )}
      >
        {micMuted ? (
          <MicOff className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
        ) : (
          <Mic className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
        )}
      </button>
      <button
        type="button"
        title={
          deafened
            ? "Включить звук канала (микрофон останется как есть)"
            : "Выключить звук канала и микрофон"
        }
        disabled={busy || !micReady}
        onClick={() => void onToggleDeafen()}
        className={cn(
          "flex items-center justify-center rounded-full transition-colors",
          compact ? "size-10 sm:size-11" : "size-14",
          deafened
            ? "bg-[#ed4245] text-white hover:bg-[#c03537]"
            : "bg-[#4e5058] text-white hover:bg-[#5d6169]",
        )}
      >
        {deafened ? (
          <HeadphoneOff className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
        ) : (
          <Headphones className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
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
        onClick={() => void onToggleScreenShare()}
        className={cn(
          "flex items-center justify-center rounded-full transition-colors",
          compact ? "size-10 sm:size-11" : "size-14",
          screenSharing
            ? "bg-[#23a559] text-white hover:bg-[#1e8f4d]"
            : "bg-[#4e5058] text-white hover:bg-[#5d6169]",
        )}
      >
        {screenSharing ? (
          <MonitorOff className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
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
          compact ? "size-10 sm:size-11" : "size-14",
        )}
        onClick={() => void onLeave()}
      >
        <PhoneOff className={compact ? "size-4 sm:size-[18px]" : "size-6"} />
      </button>
    </div>
  )
}
