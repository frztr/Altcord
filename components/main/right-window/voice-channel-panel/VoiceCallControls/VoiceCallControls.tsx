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
import { useVoiceSession } from "@/components/voice/VoiceSessionContext"
import { useRealtimeClientStore } from "@/hooks/realtime/useClientState"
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
  className?: string
}

export function VoiceCallControls({ className }: VoiceCallControlsProps) {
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

  return (
    <div
      className={cn(styles["voice-call-controls-container-wrapper"], className)}
    >
      <div className={cn(styles["voice-call-controls-container"])}>
        <button
          type="button"
          title={micAvailable ? "Включить микрофон" : "Выключить микрофон"}
          disabled={busy || !micReady}
          onClick={() => void toggleMic()}
          className={cn(
            styles["voice-call-control-button"],
            !micAvailable && styles["voice-call-control-button--danger"]
          )}
        >
          {micAvailable ? (
            <Mic className={styles["voice-call-control-button__icon"]} />
          ) : (
            <MicOff className={styles["voice-call-control-button__icon"]} />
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
            styles["voice-call-control-button"],
            !headphonesOn && styles["voice-call-control-button--danger"]
          )}
        >
          {headphonesOn ? (
            <Headphones className={styles["voice-call-control-button__icon"]} />
          ) : (
            <HeadphoneOff
              className={styles["voice-call-control-button__icon"]}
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
            styles["voice-call-control-button"],
            screenSharing ? styles["screen-share-active"] : styles.buttonIdle
          )}
        >
          {screenSharing ? (
            <MonitorOff className={styles["voice-call-control-button__icon"]} />
          ) : (
            <Monitor className={styles["voice-call-control-button__icon"]} />
          )}
        </button>
        <button
          type="button"
          title="Отключиться от голоса"
          disabled={busy || !clientId}
          className={cn(
            styles["voice-call-control-button"],
            styles["voice-call-leave-button"]
          )}
          onClick={async () => {
            if (!clientId) throw new Error("Нет соединения с событиями.")
            await leaveVoice(clientId)
          }}
        >
          <PhoneOff className={styles["voice-call-control-button__icon"]} />
        </button>
      </div>
    </div>
  )
}
