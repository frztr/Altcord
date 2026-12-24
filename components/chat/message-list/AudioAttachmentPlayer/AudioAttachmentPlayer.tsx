"use client"

import { Plyr } from "plyr-react"
import { memo } from "react"
import styles from "./AudioAttachmentPlayer.module.css"
import { useAudioAttachmentPlayer } from "@/components/chat/message-list/AudioAttachmentPlayer/useAudioAttachmentPlayer"

type AudioAttachmentPlayerProps = {
  src: string
}

export const AudioAttachmentPlayer = memo(function AudioAttachmentPlayer({
  src,
}: AudioAttachmentPlayerProps) {

  const { source, options } = useAudioAttachmentPlayer(src);

  return (
    <div className={styles["audio-attachment-wrapper"]}>
      <Plyr source={source} options={options} />
    </div>
  )
})
