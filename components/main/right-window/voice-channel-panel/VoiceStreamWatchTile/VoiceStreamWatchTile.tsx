"use client"

import { useCallback, useState, type MouseEvent } from "react"
import { Monitor } from "lucide-react"
import { cn } from "@/lib/utils"
import { VOICE_TILE_BACKGROUNDS, VOICE_TILE_CARD_MIN_H } from "../constants"
import { VoiceParticipantChannelVolumePopover } from "../VoiceParticipantChannelVolumePopover/VoiceParticipantChannelVolumePopover"
import styles from "./VoiceStreamWatchTile.module.css"

type VoiceStreamWatchTileProps = {
  sharerParticipantId: string
  sharerLabel: string
  index: number
  dense?: boolean
  onWatch: () => void
  screenShareChannelVolumes: Record<string, number>
  setScreenShareChannelVolume: (participantId: string, volume: number) => void
}

export function VoiceStreamWatchTile({
  sharerParticipantId,
  sharerLabel,
  index,
  dense = false,
  onWatch,
  screenShareChannelVolumes,
  setScreenShareChannelVolume,
}: VoiceStreamWatchTileProps) {
  const [volumeMenu, setVolumeMenu] = useState<{ x: number; y: number } | null>(
    null
  )
  const closeVolumeMenu = useCallback(() => setVolumeMenu(null), [])

  const onContextMenuCapture = useCallback((e: MouseEvent<HTMLDivElement>) => {
    e.preventDefault()
    e.stopPropagation()
    setVolumeMenu({ x: e.clientX, y: e.clientY })
  }, [])

  const channelVol = screenShareChannelVolumes[sharerParticipantId] ?? 1

  return (
    <>
      <div onContextMenuCapture={onContextMenuCapture} className={styles.wrap}>
        <button
          type="button"
          title={`Смотреть стрим: ${sharerLabel}`}
          aria-label={`Смотреть стрим: ${sharerLabel}`}
          onClick={() => onWatch()}
          className={cn(
            styles.tile,
            dense ? VOICE_TILE_CARD_MIN_H.dense : VOICE_TILE_CARD_MIN_H.normal,
            dense ? styles.tileDense : styles.tileNormal,
            VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length]
          )}
        >
          <Monitor
            className={cn(
              styles.icon,
              dense ? styles.iconDense : styles.iconNormal
            )}
            strokeWidth={1.75}
            aria-hidden
          />
          <p
            className={cn(
              styles.label,
              dense ? styles.labelDense : styles.labelNormal
            )}
          >
            {sharerLabel}
          </p>
        </button>
      </div>
      <VoiceParticipantChannelVolumePopover
        open={volumeMenu !== null}
        anchorX={volumeMenu?.x ?? 0}
        anchorY={volumeMenu?.y ?? 0}
        participantName={sharerLabel}
        volume={channelVol}
        onVolumeChange={(v) =>
          setScreenShareChannelVolume(sharerParticipantId, v)
        }
        onClose={closeVolumeMenu}
      />
    </>
  )
}
