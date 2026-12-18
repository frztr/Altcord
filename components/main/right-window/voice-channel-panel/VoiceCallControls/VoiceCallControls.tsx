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
import { useVoiceSession } from "@/hooks/voice/VoiceSessionContext"
import { useRealtimeClientStore } from "@/hooks/realtime/client-state"
import { useVoiceStore } from "@/hooks/voice/voice-state"
import styles from "./VoiceCallControls.module.css"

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

export function VoiceCallControls({ compact }: VoiceCallControlsProps) {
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
        styles.root,
        compact ? styles.rootCompact : styles.rootRegular
      )}
    >
      <button
        type="button"
        title={micAvailable ? "Включить микрофон" : "Выключить микрофон"}
        disabled={busy || !micReady}
        onClick={() => void toggleMic()}
        className={cn(
          styles.button,
          compact ? styles.buttonCompact : styles.buttonRegular,
          micAvailable ? styles.buttonIdle : styles.buttonDanger
        )}
      >
        {micAvailable ? (
          <Mic className={compact ? styles.iconCompact : styles.iconRegular} />
        ) : (
          <MicOff
            className={compact ? styles.iconCompact : styles.iconRegular}
          />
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
          styles.button,
          compact ? styles.buttonCompact : styles.buttonRegular,
          headphonesOn ? styles.buttonIdle : styles.buttonDanger
        )}
      >
        {headphonesOn ? (
          <Headphones
            className={compact ? styles.iconCompact : styles.iconRegular}
          />
        ) : (
          <HeadphoneOff
            className={compact ? styles.iconCompact : styles.iconRegular}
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
          styles.button,
          compact ? styles.buttonCompact : styles.buttonRegular,
          screenSharing ? styles.buttonActive : styles.buttonIdle
        )}
      >
        {screenSharing ? (
          <MonitorOff
            className={compact ? styles.iconCompact : styles.iconRegular}
          />
        ) : (
          <Monitor
            className={compact ? styles.iconCompact : styles.iconRegular}
          />
        )}
      </button>
      <button
        type="button"
        title="Отключиться от голоса"
        disabled={busy || !clientId}
        className={cn(
          styles.button,
          compact ? styles.buttonCompact : styles.buttonRegular,
          styles.buttonLeave
        )}
        onClick={async () => {
          if (!clientId) throw new Error("Нет соединения с событиями.")
          await leaveVoice(clientId)
        }}
      >
        <PhoneOff
          className={compact ? styles.iconCompact : styles.iconRegular}
        />
      </button>
    </div>
  )
}
