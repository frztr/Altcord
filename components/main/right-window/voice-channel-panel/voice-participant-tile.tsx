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
        "flex h-full min-h-0 w-full min-w-0 flex-col items-center justify-center gap-1 rounded-lg border border-black/25 p-3 sm:gap-2 sm:p-5",
        VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
        member.isSpeaking && "ring-2 ring-emerald-500/55",
      )}
    >
      <div className="relative shrink-0">
        <div
          className={cn(
            "flex size-[clamp(3.25rem,min(22vmin,7rem),7.5rem)] items-center justify-center rounded-full text-[clamp(0.95rem,4vmin,1.35rem)] font-semibold text-white sm:size-[clamp(4rem,min(20vmin,8rem),8.5rem)] sm:text-[clamp(1.1rem,3.5vmin,1.5rem)]",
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
      <p className="max-w-[95%] shrink-0 truncate text-center text-[clamp(0.8rem,2.8vmin,1rem)] font-medium text-white sm:text-[clamp(0.85rem,2.5vmin,1.05rem)]">
        {member.isLocal ? `${member.name} (вы)` : member.name}
      </p>
      {subtitle ? (
        <p className="max-w-[95%] shrink-0 truncate text-center text-[clamp(0.65rem,2vmin,0.75rem)] text-[#b5bac1]">
          {subtitle}
        </p>
      ) : null}
    </div>
  )
}
