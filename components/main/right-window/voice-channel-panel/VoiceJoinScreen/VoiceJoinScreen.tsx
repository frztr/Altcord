"use client"

import { useCallback, useState } from "react"

import { Button } from "@/components/ui/Button"
import { PhoneCall } from "lucide-react"
import { VoiceConnectLoading } from "@/components/main/right-window/voice-channel-panel/VoiceConnectLoading/VoiceConnectLoading"
import styles from "./VoiceJoinScreen.module.css"

const MIC_HINT = "Проверьте разрешения сайта для микрофона."

type VoicePrejoinScreenProps = {
  initials: string
  channelTitle: string
  phaseLabel: string | null
  showConnectingDots: boolean
  busy: boolean
  clientId: string | null
  onJoin: () => void | Promise<void>
}

export function VoiceJoinScreen({
  initials,
  channelTitle,
  phaseLabel,
  showConnectingDots,
  busy,
  clientId,
  onJoin,
}: VoicePrejoinScreenProps) {
  const [joinHint, setJoinHint] = useState<string | null>(null)

  const handleJoinClick = useCallback(async () => {
    setJoinHint(null)
    if (!clientId) {
      setJoinHint("Нет соединения с событиями.")
      return
    }
    if (typeof navigator.mediaDevices?.getUserMedia !== "function") {
      setJoinHint(MIC_HINT)
      return
    }
    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        audio: true,
      })
      for (const t of stream.getTracks()) {
        t.stop()
      }
    } catch {
      setJoinHint(MIC_HINT)
      return
    }
    await onJoin()
  }, [clientId, onJoin])

  return (
    <div className={styles["voice-join-screen"]}>
      <div className={styles["user-avatar-wrap"]}>
        <div className={styles["user-avatar"]}>{initials}</div>
        {showConnectingDots ? (
          <div className={styles["voice-chat-connecting-loading-wrapper"]}>
            <VoiceConnectLoading />
          </div>
        ) : null}
      </div>
      <div className={styles["voice-join-info"]}>
        <h2 className={styles["voice-join-info__title"]}>{channelTitle}</h2>
        {phaseLabel ? (
          <p className={styles["connecting-status"]}>{phaseLabel}</p>
        ) : null}
      </div>
      <div className={styles["voice-join-screen-controls"]}>
        <Button
          type="button"
          variant="secondary"
          size="lg"
          className={styles["voice-join-screen-join-button"]}
          disabled={busy}
          onClick={() => void handleJoinClick()}
        >
          <PhoneCall
            className={styles["voice-join-screen-join-button__icon"]}
          />
          {busy ? "Подключение…" : "Подключиться к голосу"}
        </Button>
        {joinHint ? (
          <p className={styles["voice-join-screen-join-hint"]}>{joinHint}</p>
        ) : null}
      </div>
    </div>
  )
}
