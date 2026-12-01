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
import MainMenu from "@/components/navigation/MainMenu/MainMenu"
import styles from './UserVoicePanel.module.css';
import { useUserVoicePanel } from "@/components/main/UserVoicePanel/useUserVoicePanel"

export function UserVoicePanel() {

  const {
    isMicOn,
    isHeadphonesOn,
    isScreenSharing,
    isVoiceDisabled,
    toggleMic,
    toggleHeadphones,
    toggleScreenShare,
    menuValue,
    handleMenuAction,
    isVoiceConnected,
    disconnect,
  } = useUserVoicePanel()

  return (
    <div className={styles["user-voice-panel"]}>
      <button
        aria-expanded={false}
        type="button"
        title={isMicOn ? "Выключить микрофон" : "Включить микрофон"}
        disabled={isVoiceDisabled}
        onClick={() => void toggleMic()}
        className={cn(
          styles["user-voice-panel-button"],
          !isMicOn && styles["user-voice-panel-button--off"]
        )}
      >
        {isMicOn ? (
          <Mic className={styles["user-voice-panel-button-icon"]} />
        ) : (
          <MicOff className={styles["user-voice-panel-button-icon"]} />
        )}
      </button>
      <button
        type="button"
        title={
          isHeadphonesOn
            ? "Выключить звук канала и микрофон"
            : "Включить звук канала (микрофон останется как есть)"
        }
        disabled={isVoiceDisabled}
        onClick={() => void toggleHeadphones()}
        className={cn(
          styles["user-voice-panel-button"],
          !isHeadphonesOn && styles["user-voice-panel-button--off"]
        )}
      >
        {isHeadphonesOn ? (
          <Headphones className={styles["user-voice-panel-button-icon"]} />
        ) : (
          <HeadphoneOff className={styles["user-voice-panel-button-icon"]} />
        )}
      </button>
      {isScreenSharing ? (
        <button
          type="button"
          title="Остановить демонстрацию экрана"
          disabled={isVoiceDisabled}
          onClick={() => void toggleScreenShare()}
          className={cn(
            styles["user-voice-panel-screen-share-button"],
            !isScreenSharing &&
              styles["user-voice-panel-screen-share-button--off"]
          )}
        >
          {isScreenSharing ? (
            <MonitorOff className={styles["user-voice-panel-button-icon"]} />
          ) : (
            <Monitor className={styles["user-voice-panel-button-icon"]} />
          )}
        </button>
      ) : null}
      {isVoiceConnected ? (
        <button
          type="button"
          title="Отключиться от голоса"
          disabled={isVoiceDisabled}
          className={styles["user-voice-panel-disconnect-button"]}
          onClick={disconnect}
        >
          <PhoneOff className={styles["user-voice-panel-button-icon"]} />
        </button>
      ) : null}
      <MainMenu menuValue={menuValue} onMenuValueChange={handleMenuAction} />
    </div>
  )
}
