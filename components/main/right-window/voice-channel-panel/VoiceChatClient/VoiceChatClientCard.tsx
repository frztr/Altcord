"use client"

import { useCallback, useState, type MouseEvent } from "react"
import type { VoiceMember } from "@/hooks/voice/useVoiceState"
import { cn } from "@/lib/utils"
import { HeadphoneOff, MicOff, Monitor } from "lucide-react"
import { VoiceConnectLoading } from "@/components/main/right-window/voice-channel-panel/VoiceConnectLoading/VoiceConnectLoading"
import { VoiceParticipantChannelVolumePopover } from "../VoiceParticipantChannelVolumePopover/VoiceParticipantChannelVolumePopover"
import styles from "./VoiceChatClientCard.module.css"

type VoiceParticipantTileProps = {
  member: VoiceMember
  index: number
  dense?: boolean
  showConnectingDots: boolean
  toInitials: (name: string) => string
  participantChannelVolumes: Record<string, number>
  setParticipantChannelVolume: (participantId: string, volume: number) => void
}

export function VoiceChatClientCard({
  member,
  index,
  dense = false,
  showConnectingDots,
  toInitials,
  participantChannelVolumes,
  setParticipantChannelVolume,
}: VoiceParticipantTileProps) {
  const [volumeMenu, setVolumeMenu] = useState<{ x: number; y: number } | null>(
    null
  )

  const closeVolumeMenu = useCallback(() => setVolumeMenu(null), [])

  const onContextMenuCapture = useCallback(
    (e: MouseEvent<HTMLDivElement>) => {
      if (member.isLocal) return
      e.preventDefault()
      e.stopPropagation()
      setVolumeMenu({ x: e.clientX, y: e.clientY })
    },
    [member.isLocal]
  )

  const channelVol = participantChannelVolumes[member.id] ?? 1

  return (
    <>
      <div
        onContextMenuCapture={onContextMenuCapture}
        className={cn(
          styles["voice-chat-client-card"],
          !member.isLocal && styles["voice-chat-client-interactive-card"],
          member.isSpeaking && styles["voice-chat-client--speaking"]
        )}
      >
        <div className={styles["voice-chat-client-wrapper"]}>
          <div className={cn(styles["voice-chat-client-avatar"])}>
            {toInitials(member.name)}
          </div>
          {member.isLocal && showConnectingDots ? (
            <div className={styles["voice-chat-connecting-loading-wrapper"]}>
              <VoiceConnectLoading
                className={styles["voice-chat-connecting-loading"]}
                dotClassName={styles["voice-chat-connecting-loading__dot"]}
              />
            </div>
          ) : null}
        </div>
        <div className={styles["voice-chat-client-user-info"]}>
          {member.micMuted || member.deafened || member.screenSharing ? (
            <div className={styles["voice-chat-client-badge-wrapper"]}>
              {member.micMuted && !member.deafened ? (
                <span
                  className={styles["voice-chat-client-badge"]}
                  title="Микрофон выключен"
                >
                  <MicOff
                    className={styles["voice-chat-client-badge__icon"]}
                    aria-hidden
                  />
                </span>
              ) : null}
              {member.deafened ? (
                <span
                  className={styles["voice-chat-client-badge"]}
                  title="Звук канала выключен"
                >
                  <HeadphoneOff
                    className={styles["voice-chat-client-badge__icon"]}
                    aria-hidden
                  />
                </span>
              ) : null}
              {member.screenSharing ? (
                <span
                  className={styles["voice-chat-client-badge"]}
                  title="Демонстрация экрана"
                >
                  <Monitor
                    className={styles["voice-chat-client-badge__icon"]}
                    aria-hidden
                  />
                </span>
              ) : null}
            </div>
          ) : null}
          <p className={styles["voice-chat-client__username"]}>
            {member.isLocal ? `${member.name} (вы)` : member.name}
          </p>
        </div>
      </div>
      {!member.isLocal ? (
        <VoiceParticipantChannelVolumePopover
          open={volumeMenu !== null}
          anchorX={volumeMenu?.x ?? 0}
          anchorY={volumeMenu?.y ?? 0}
          participantName={member.name}
          volume={channelVol}
          onVolumeChange={(v) => setParticipantChannelVolume(member.id, v)}
          onClose={closeVolumeMenu}
        />
      ) : null}
    </>
  )
}
