import type { VoiceMember } from "@/hooks/voice/voice-state"
import { cn } from "@/lib/utils"
import { VOICE_TILE_BACKGROUNDS } from "./constants"
import { ConnectingDots } from "./connecting-dots"

type VoiceParticipantTileProps = {
  member: VoiceMember
  index: number
  /** Один участник — крупная плитка по центру (как в Discord). */
  solo?: boolean
  showConnectingDots: boolean
  micMuted: boolean
  toInitials: (name: string) => string
}

export function VoiceParticipantTile({
  member,
  index,
  solo = false,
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
        "flex flex-col items-center justify-center rounded-xl border border-black/20",
        solo
          ? "w-full max-w-sm min-h-[220px] px-8 py-10 sm:max-w-md"
          : "w-[168px] shrink-0 min-h-[150px] p-4",
        VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
        member.isSpeaking && "ring-2 ring-emerald-500/50",
      )}
    >
      <div className="relative">
        <div
          className={cn(
            "flex items-center justify-center rounded-full font-semibold text-white",
            solo ? "size-24 text-2xl" : "size-16 text-base",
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
      <p
        className={cn(
          "mt-3 max-w-full truncate text-center font-medium text-white",
          solo ? "text-lg" : "text-sm",
        )}
      >
        {member.isLocal ? `${member.name} (вы)` : member.name}
      </p>
      {subtitle ? (
        <p className="mt-1 text-xs text-[#b5bac1]">{subtitle}</p>
      ) : null}
    </div>
  )
}
