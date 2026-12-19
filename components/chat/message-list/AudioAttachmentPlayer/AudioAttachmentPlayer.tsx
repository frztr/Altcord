"use client"

import { Plyr } from "plyr-react"
import { memo, useMemo } from "react"
import styles from "./AudioAttachmentPlayer.module.css"

type AudioAttachmentPlayerProps = {
  src: string
}

export const AudioAttachmentPlayer = memo(function AudioAttachmentPlayer({
  src,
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
      controls: ["play", "progress", "current-time", "duration", "mute", "volume"],
    }),
    [],
  )

  return (
    <div className={styles["audio-attachment-wrapper"]}>
      <Plyr source={source} options={options} />
    </div>
  )
})
