import {
  HeadphoneOff,
  Headphones,
  Mic,
  MicOff,
  Monitor,
  MonitorOff,
  PhoneOff,
} from "lucide-react"
import { cn } from "@/lib/utils"
import { Button } from "@/components/ui/button"
import { useVoiceSession } from "@/hooks/voice/voice-session-context"
import { useRealtimeClientStore } from "@/hooks/realtime/client-state"
import { useVoiceStore } from "@/hooks/voice/voice-state"

export function UserVoicePanel() {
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
    <div className="flex shrink-0 flex-wrap items-center justify-center gap-2 bg-transparent px-3 py-2 sm:gap-2.5 sm:py-2.5">
      <Button
        variant={"ghost"}
        type="button"
        title={micAvailable ? "Выключить микрофон" : "Включить микрофон"}
        disabled={busy}
        onClick={() => void toggleMic()}
        className={cn(
          "flex items-center justify-center rounded-lg transition-colors",
          micAvailable ? "text-primary" : "text-[#ed4245] hover:text-[#c03537]"
        )}
      >
        {micAvailable ? (
          <Mic className={"size-5"} />
        ) : (
          <MicOff className={"size-5"} />
        )}
      </Button>
      <Button
        variant={"ghost"}
        type="button"
        title={
          headphonesOn
            ? "Выключить звук канала и микрофон"
            : "Включить звук канала (микрофон останется как есть)"
        }
        disabled={busy}
        onClick={() => void toggleHeadphones()}
        className={cn(
          "flex items-center justify-center rounded-lg transition-colors",
          headphonesOn ? "text-primary" : "text-[#ed4245] hover:text-[#c03537]"
        )}
      >
        {headphonesOn ? (
          <Headphones className={"size-5"} />
        ) : (
          <HeadphoneOff className={"size-5"} />
        )}
      </Button>
      {screenSharing ? (
        <Button
          variant={"ghost"}
          type="button"
          title="Остановить демонстрацию экрана"
          disabled={busy || !micReady}
          onClick={() => void toggleScreenShare()}
          className={cn(
            "flex items-center justify-center rounded-lg transition-colors",
            screenSharing
              ? "text-[#23a559] hover:text-[#1e8f4d]"
              : "text-primary"
          )}
        >
          {screenSharing ? (
            <MonitorOff className={"size-5"} />
          ) : (
            <Monitor className={"size-5"} />
          )}
        </Button>
      ) : null}
      {connected ? (
        <Button
          type="button"
          title="Отключиться от голоса"
          disabled={busy || !clientId}
          className={cn(
            "flex size-10 items-center justify-center rounded-lg bg-[#ed4245] text-white transition-colors hover:bg-[#c03537] disabled:opacity-50"
          )}
          onClick={async () => {
            if (!clientId) throw new Error("Нет соединения с событиями.")
            await leaveVoice(clientId)
          }}
        >
          <PhoneOff className={"size-5"} />
        </Button>
      ) : null}
    </div>
  )
}
