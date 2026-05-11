import { Mic, MicOff, PhoneOff } from "lucide-react"
import { cn } from "@/lib/utils"

type VoiceCallControlsProps = {
  busy: boolean
  clientId: string | null
  micMuted: boolean
  micReady: boolean
  onToggleMute: () => void
  onLeave: () => void
}

export function VoiceCallControls({
  busy,
  clientId,
  micMuted,
  micReady,
  onToggleMute,
  onLeave,
}: VoiceCallControlsProps) {
  return (
    <div className="flex shrink-0 items-center justify-center gap-4 border-t border-black/40 bg-[#111214] px-4 py-4">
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
