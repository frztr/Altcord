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
  return (
    <div
      className={cn(
        "flex min-h-[140px] flex-col items-center justify-center rounded-xl border border-black/30 p-4",
        VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
        member.isSpeaking && "ring-2 ring-emerald-500/60",
      )}
    >
      <div className="relative">
        <div
          className={cn(
            "flex size-16 items-center justify-center rounded-full text-base font-semibold text-white",
            member.isSpeaking ? "bg-emerald-600/90" : "bg-[#1e1f22]",
          )}
        >
          {toInitials(member.name)}
        </div>
        {member.isLocal && showConnectingDots ? (
          <div className="absolute -bottom-1 left-1/2 -translate-x-1/2">
            <ConnectingDots dotClassName="size-1 rounded-full bg-[#949ba4]" />
          </div>
        ) : null}
      </div>
      <p className="mt-3 max-w-full truncate text-center text-sm font-medium text-white">
        {member.isLocal ? `${member.name} (вы)` : member.name}
      </p>
      <p className="text-xs text-[#949ba4]">
        {member.isLocal && micMuted
          ? "Микрофон выкл."
          : member.isSpeaking
            ? "Говорит"
            : "В эфире"}
      </p>
    </div>
  )
}
