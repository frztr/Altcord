import type { VoiceMember } from "@/hooks/voice/voice-state"
import { cn } from "@/lib/utils"
import { VoiceParticipantTile } from "./voice-participant-tile"
import { VoiceCallControls } from "./voice-call-controls"

type VoiceActiveSessionProps = {
  phaseLabel: string | null
  members: VoiceMember[]
  showConnectingDots: boolean
  micMuted: boolean
  busy: boolean
  clientId: string | null
  micReady: boolean
  toInitials: (name: string) => string
  onToggleMute: () => void
  onLeave: () => void
}

export function VoiceActiveSession({
  phaseLabel,
  members,
  showConnectingDots,
  micMuted,
  busy,
  clientId,
  micReady,
  toInitials,
  onToggleMute,
  onLeave,
}: VoiceActiveSessionProps) {
  return (
    <>
      <div className="flex min-h-0 flex-1 flex-col overflow-y-auto p-3">
        {phaseLabel ? (
          <div className="mb-3 shrink-0 rounded-lg bg-[#3f4248] px-3 py-2 text-center text-xs text-[#b5bac1]">
            {phaseLabel}
          </div>
        ) : null}
        <div
          className={cn(
            "flex min-h-0 flex-1",
            members.length === 1
              ? "items-center justify-center py-6"
              : "flex-wrap content-start justify-center gap-3",
          )}
        >
          {members.map((member, index) => (
            <VoiceParticipantTile
              key={member.id}
              member={member}
              index={index}
              solo={members.length === 1}
              showConnectingDots={showConnectingDots}
              micMuted={micMuted}
              toInitials={toInitials}
            />
          ))}
        </div>
      </div>
      <VoiceCallControls
        busy={busy}
        clientId={clientId}
        micMuted={micMuted}
        micReady={micReady}
        onToggleMute={onToggleMute}
        onLeave={onLeave}
      />
    </>
  )
}
