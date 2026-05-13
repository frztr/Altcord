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
}: VoiceCallControlsProps) {
  return (
    <div className="flex shrink-0 flex-wrap items-center justify-center gap-3 bg-transparent px-4 py-3 sm:gap-4">
      <button
        type="button"
        title={micMuted ? "Включить микрофон" : "Выключить микрофон"}
        disabled={busy || !micReady}
        onClick={() => void onToggleMute()}
        className={cn(
          "flex size-14 items-center justify-center rounded-full transition-colors",
          micMuted
            ? "bg-[#ed4245] text-white hover:bg-[#c03537]"
            : "bg-[#4e5058] text-white hover:bg-[#5d6169]",
        )}
      >
        {micMuted ? <MicOff className="size-6" /> : <Mic className="size-6" />}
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
          "flex size-14 items-center justify-center rounded-full transition-colors",
          deafened
            ? "bg-[#ed4245] text-white hover:bg-[#c03537]"
            : "bg-[#4e5058] text-white hover:bg-[#5d6169]",
        )}
      >
        {deafened ? (
          <HeadphoneOff className="size-6" />
        ) : (
          <Headphones className="size-6" />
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
          "flex size-14 items-center justify-center rounded-full transition-colors",
          screenSharing
            ? "bg-[#23a559] text-white hover:bg-[#1e8f4d]"
            : "bg-[#4e5058] text-white hover:bg-[#5d6169]",
        )}
      >
        {screenSharing ? (
          <MonitorOff className="size-6" />
        ) : (
          <Monitor className="size-6" />
        )}
      </button>
      <button
        type="button"
        title="Отключиться от голоса"
        disabled={busy || !clientId}
        className="flex size-14 items-center justify-center rounded-full bg-[#ed4245] text-white transition-colors hover:bg-[#c03537] disabled:opacity-50"
        onClick={() => void onLeave()}
      >
        <PhoneOff className="size-6" />
      </button>
    </div>
  )
}
