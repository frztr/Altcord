import type { VoiceMember } from "@/hooks/voice/voice-state"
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
      <div className="min-h-0 flex-1 overflow-y-auto p-3">
        {phaseLabel ? (
          <div className="mb-3 rounded-lg bg-[#2b2d31] px-3 py-2 text-center text-xs text-[#949ba4]">
            {phaseLabel}
          </div>
        ) : null}
        <div className="grid auto-rows-[minmax(140px,1fr)] grid-cols-2 gap-2 sm:grid-cols-2 lg:grid-cols-3">
          {members.map((member, index) => (
            <VoiceParticipantTile
              key={member.id}
              member={member}
              index={index}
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
