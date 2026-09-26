"use client"

import { useCallback, useState, type MouseEvent } from "react"
import { Monitor } from "lucide-react"
import { cn } from "@/lib/utils"
import { VOICE_TILE_BACKGROUNDS, VOICE_TILE_CARD_MIN_H } from "./constants"
import { VoiceParticipantChannelVolumePopover } from "./voice-participant-channel-volume-popover"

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
  const [volumeMenu, setVolumeMenu] = useState<{ x: number; y: number } | null>(null)
  const closeVolumeMenu = useCallback(() => setVolumeMenu(null), [])

  const onContextMenuCapture = useCallback((e: MouseEvent<HTMLDivElement>) => {
    e.preventDefault()
    e.stopPropagation()
    setVolumeMenu({ x: e.clientX, y: e.clientY })
  }, [])

  const channelVol = screenShareChannelVolumes[sharerParticipantId] ?? 1

  return (
    <>
      <div
        onContextMenuCapture={onContextMenuCapture}
        className="h-full min-h-0 w-full min-w-0 max-w-full shrink-0 cursor-context-menu"
      >
        <button
          type="button"
          title={`Смотреть стрим: ${sharerLabel}`}
          aria-label={`Смотреть стрим: ${sharerLabel}`}
          onClick={() => onWatch()}
          className={cn(
            "flex h-full min-h-0 w-full min-w-0 max-w-full flex-col items-center justify-center rounded-xl border border-black/25 text-left outline-none transition",
            dense ? VOICE_TILE_CARD_MIN_H.dense : VOICE_TILE_CARD_MIN_H.normal,
            dense
              ? "gap-1 rounded-lg py-2 px-3 sm:gap-1 sm:px-3 sm:py-2"
              : "gap-2 py-3 px-4 sm:gap-2 sm:px-5 sm:py-3",
            VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
            "hover:border-white/15 hover:brightness-105 focus-visible:ring-2 focus-visible:ring-white/25",
          )}
        >
          <Monitor
            className={cn(
              "shrink-0 text-[#dbdee1]",
              dense ? "size-9 sm:size-10" : "size-11 sm:size-12",
            )}
            strokeWidth={1.75}
            aria-hidden
          />
          <p
            className={cn(
              "w-full truncate text-center font-medium text-foreground",
              dense ? "text-[10px] sm:text-xs leading-tight" : "text-xs sm:text-sm",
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
        onVolumeChange={(v) => setScreenShareChannelVolume(sharerParticipantId, v)}
        onClose={closeVolumeMenu}
      />
    </>
  )
}
