"use client"

import { useCallback, useState, type MouseEvent } from "react"
import type { VoiceMember } from "@/hooks/voice/voice-state"
import { cn } from "@/lib/utils"
import { HeadphoneOff, MicOff, Monitor } from "lucide-react"
import { VOICE_TILE_BACKGROUNDS, VOICE_TILE_CARD_MIN_H } from "./constants"
import { ConnectingDots } from "./connecting-dots"
import { VoiceParticipantChannelVolumePopover } from "./voice-participant-channel-volume-popover"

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
  const [volumeMenu, setVolumeMenu] = useState<{ x: number; y: number } | null>(null)

  const closeVolumeMenu = useCallback(() => setVolumeMenu(null), [])

  const onContextMenuCapture = useCallback(
    (e: MouseEvent<HTMLDivElement>) => {
      if (member.isLocal) return
      e.preventDefault()
      e.stopPropagation()
      setVolumeMenu({ x: e.clientX, y: e.clientY })
    },
    [member.isLocal],
  )

  const channelVol = participantChannelVolumes[member.id] ?? 1

  return (
    <>
      <div
        onContextMenuCapture={onContextMenuCapture}
        className={cn(
          "flex h-full min-h-0 w-full max-w-full min-w-0 shrink-0 flex-col items-center justify-center rounded-xl transition-shadow",
          dense ? VOICE_TILE_CARD_MIN_H.dense : VOICE_TILE_CARD_MIN_H.normal,
          !member.isLocal && "cursor-context-menu",
          dense
            ? "gap-1 rounded-lg px-3 py-2 sm:gap-1 sm:px-3 sm:py-2"
            : "gap-2 px-4 py-3 sm:gap-2 sm:px-5 sm:py-3",
          VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
          member.isSpeaking && "ring-2 ring-emerald-500/70"
        )}
      >
        <div className="relative shrink-0">
          <div
            className={cn(
              "relative flex items-center justify-center rounded-full bg-card font-semibold text-foreground",
              dense
                ? "size-18 text-xs sm:size-20 sm:text-sm"
                : "size-24 text-sm sm:size-28 sm:text-base"
            )}
          >
            {toInitials(member.name)}
            {member.micMuted || member.deafened || member.screenSharing ? (
              <div className="pointer-events-none absolute -right-0.5 -bottom-0.5 flex items-center gap-0.5">
                {member.micMuted && !member.deafened ? (
                  <span
                    className={cn(
                      "flex items-center justify-center rounded-full border border-[#2f3136] bg-[#1a1c1f] text-white shadow-sm",
                      dense ? "size-4" : "size-5"
                    )}
                    title="Микрофон выключен"
                  >
                    <MicOff
                      className={cn("shrink-0", dense ? "size-2" : "size-2.5")}
                      aria-hidden
                    />
                  </span>
                ) : null}
                {member.deafened ? (
                  <span
                    className={cn(
                      "flex items-center justify-center rounded-full border border-[#2f3136] bg-[#1a1c1f] text-white shadow-sm",
                      dense ? "size-4" : "size-5"
                    )}
                    title="Звук канала выключен"
                  >
                    <HeadphoneOff
                      className={cn("shrink-0", dense ? "size-2" : "size-2.5")}
                      aria-hidden
                    />
                  </span>
                ) : null}
                {member.screenSharing ? (
                  <span
                    className={cn(
                      "flex items-center justify-center rounded-full border border-[#2f3136] bg-[#1a3d2e] text-emerald-200 shadow-sm",
                      dense ? "size-4" : "size-5"
                    )}
                    title="Демонстрация экрана"
                  >
                    <Monitor
                      className={cn("shrink-0", dense ? "size-2" : "size-2.5")}
                      aria-hidden
                    />
                  </span>
                ) : null}
              </div>
            ) : null}
          </div>
          {member.isLocal && showConnectingDots ? (
            <div className="absolute -bottom-1 left-1/2 -translate-x-1/2">
              <ConnectingDots
                className="gap-1"
                dotClassName="size-1 rounded-full bg-[#b5bac1] sm:size-1.5"
              />
            </div>
          ) : null}
        </div>
        <p
          className={cn(
            "w-full truncate text-center font-medium text-foreground font-bold",
            dense
              ? "text-[10px] leading-tight sm:text-xs"
              : "text-xs sm:text-sm"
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
