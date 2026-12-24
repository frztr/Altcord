import { useMemo } from "react"
import { Plyr } from "plyr-react"
import styles from "@/components/chat/message-list/AudioAttachmentPlayer/AudioAttachmentPlayer.module.css"

export const useAudioAttachmentPlayer = (src: string) => {
  const source = useMemo(
    () => ({
      type: "audio" as const,
      sources: [{ src }],
    }),
    [src]
  )
  const options = useMemo(
    () => ({
      controls: [
        "play",
        "progress",
        "current-time",
        "duration",
        "mute",
        "volume",
      ],
    }),
    []
  )

  return  { source, options}
}