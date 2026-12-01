"use client"

import { useCallback, useState } from "react"

import { Button } from "@/components/ui/Button"
import { PhoneCall } from "lucide-react"
import { ConnectingDots } from "../ConnectingDots/ConnectingDots"
import styles from "./VoicePrejoinScreen.module.css"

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

export function VoicePrejoinScreen({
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
    <div className={styles.root}>
      <div className={styles.avatarWrap}>
        <div className={styles.avatar}>{initials}</div>
        {showConnectingDots ? (
          <div className={styles.connectingDots}>
            <ConnectingDots />
          </div>
        ) : null}
      </div>
      <div className={styles.header}>
        <h2 className={styles.title}>{channelTitle}</h2>
        {phaseLabel ? <p className={styles.phaseLabel}>{phaseLabel}</p> : null}
      </div>
      <div className={styles.actions}>
        <Button
          type="button"
          variant="secondary"
          size="lg"
          className={styles.joinButton}
          disabled={busy}
          onClick={() => void handleJoinClick()}
        >
          <PhoneCall className={styles.joinIcon} />
          {busy ? "Подключение…" : "Подключиться к голосу"}
        </Button>
        {joinHint ? <p className={styles.hint}>{joinHint}</p> : null}
      </div>
    </div>
  )
}
