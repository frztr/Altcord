import type { VoiceMember } from "@/hooks/voice/voice-state"
import { cn } from "@/lib/utils"
import { VOICE_TILE_BACKGROUNDS } from "./constants"
import { ConnectingDots } from "./connecting-dots"

type VoiceParticipantTileProps = {
  member: VoiceMember
  index: number
  showConnectingDots: boolean
  micMuted: boolean
  toInitials: (name: string) => string
}

export function VoiceParticipantTile({
  member,
  index,
  showConnectingDots,
  micMuted,
  toInitials,
}: VoiceParticipantTileProps) {
  const subtitle =
    member.isLocal && micMuted
      ? "Микрофон выкл."
      : member.isSpeaking
        ? "Говорит"
        : null

  return (
    <div
      className={cn(
        "flex w-44 max-w-full min-w-0 flex-col items-center justify-center gap-1 rounded-lg border border-black/25 p-4",
        VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
        member.isSpeaking && "ring-2 ring-emerald-500/55",
      )}
    >
      <div className="relative shrink-0">
        <div
          className={cn(
            "flex size-16 items-center justify-center rounded-full text-base font-semibold text-white",
            member.isSpeaking ? "bg-emerald-600/90" : "bg-[#23262b]",
          )}
        >
          {toInitials(member.name)}
        </div>
        {member.isLocal && showConnectingDots ? (
          <div className="absolute -bottom-1 left-1/2 -translate-x-1/2">
            <ConnectingDots dotClassName="size-1 rounded-full bg-[#b5bac1]" />
          </div>
        ) : null}
      </div>
      <p className="w-full truncate text-center text-sm font-medium text-white">
        {member.isLocal ? `${member.name} (вы)` : member.name}
      </p>
      {subtitle ? (
        <p className="w-full truncate text-center text-xs text-[#b5bac1]">{subtitle}</p>
      ) : null}
    </div>
  )
}
