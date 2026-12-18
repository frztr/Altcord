"use client"

import { useCallback, useState, type MouseEvent } from "react"
import type { VoiceMember } from "@/hooks/voice/voice-state"
import { cn } from "@/lib/utils"
import { HeadphoneOff, MicOff, Monitor } from "lucide-react"
import { VOICE_TILE_BACKGROUNDS, VOICE_TILE_CARD_MIN_H } from "../constants"
import { ConnectingDots } from "../ConnectingDots/ConnectingDots"
import { VoiceParticipantChannelVolumePopover } from "../VoiceParticipantChannelVolumePopover/VoiceParticipantChannelVolumePopover"
import styles from "./VoiceParticipantTile.module.css"

type VoiceParticipantTileProps = {
  member: VoiceMember
  index: number
  dense?: boolean
  showConnectingDots: boolean
  toInitials: (name: string) => string
  participantChannelVolumes: Record<string, number>
  setParticipantChannelVolume: (participantId: string, volume: number) => void
}

export function VoiceParticipantTile({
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
          styles.tile,
          dense ? VOICE_TILE_CARD_MIN_H.dense : VOICE_TILE_CARD_MIN_H.normal,
          !member.isLocal && styles.interactive,
          dense ? styles.tileDense : styles.tileNormal,
          VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
          member.isSpeaking && styles.speaking
        )}
      >
        <div className={styles.avatarWrap}>
          <div
            className={cn(
              styles.avatar,
              dense ? styles.avatarDense : styles.avatarNormal
            )}
          >
            {toInitials(member.name)}
            {member.micMuted || member.deafened || member.screenSharing ? (
              <div className={styles.badges}>
                {member.micMuted && !member.deafened ? (
                  <span
                    className={cn(
                      styles.badge,
                      dense ? styles.badgeDense : styles.badgeNormal
                    )}
                    title="Микрофон выключен"
                  >
                    <MicOff
                      className={cn(
                        styles.badgeIcon,
                        dense ? styles.badgeIconDense : styles.badgeIconNormal
                      )}
                      aria-hidden
                    />
                  </span>
                ) : null}
                {member.deafened ? (
                  <span
                    className={cn(
                      styles.badge,
                      dense ? styles.badgeDense : styles.badgeNormal
                    )}
                    title="Звук канала выключен"
                  >
                    <HeadphoneOff
                      className={cn(
                        styles.badgeIcon,
                        dense ? styles.badgeIconDense : styles.badgeIconNormal
                      )}
                      aria-hidden
                    />
                  </span>
                ) : null}
                {member.screenSharing ? (
                  <span
                    className={cn(
                      styles.badgeScreen,
                      dense ? styles.badgeDense : styles.badgeNormal
                    )}
                    title="Демонстрация экрана"
                  >
                    <Monitor
                      className={cn(
                        styles.badgeIcon,
                        dense ? styles.badgeIconDense : styles.badgeIconNormal
                      )}
                      aria-hidden
                    />
                  </span>
                ) : null}
              </div>
            ) : null}
          </div>
          {member.isLocal && showConnectingDots ? (
            <div className={styles.connectingDots}>
              <ConnectingDots
                className={styles.dots}
                dotClassName={styles.dot}
              />
            </div>
          ) : null}
        </div>
        <p
          className={cn(
            styles.name,
            dense ? styles.nameDense : styles.nameNormal
          )}
        >
          {member.isLocal ? `${member.name} (вы)` : member.name}
        </p>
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
