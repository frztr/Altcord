"use client"
import { Plyr } from "plyr-react"
import { memo, useMemo } from "react"

const AUDIO_PLAYER_CONTROLS = ["play", "progress", "current-time", "duration", "mute", "volume"]

type AudioAttachmentPlayerProps = {
  src: string
  trackName: string
}

export const AudioAttachmentPlayer = memo(function AudioAttachmentPlayer({
  src,
  trackName,
}: AudioAttachmentPlayerProps) {
  const source = useMemo(
    () => ({
      type: "audio" as const,
      sources: [{ src }],
    }),
    [src],
  )
  const options = useMemo(
    () => ({
      controls: AUDIO_PLAYER_CONTROLS,
    }),
    [],
  )

  return (
    <div className="max-w-lg">
      <p className="mb-1 truncate text-xs text-muted-foreground">{trackName}</p>
      <Plyr source={source} options={options} />
    </div>
  )
})
