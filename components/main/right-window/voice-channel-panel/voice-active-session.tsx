import type { VoiceMember } from "@/hooks/voice/voice-state"
import { VoiceParticipantTile } from "./voice-participant-tile"
import { VoiceCallControls } from "./voice-call-controls"
import { voiceParticipantGridDims } from "./voice-participant-grid-layout"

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
  const { cols, rows } = voiceParticipantGridDims(members.length)

  return (
    <>
      <div className="flex min-h-0 flex-1 flex-col gap-2 p-2">
        {phaseLabel ? (
          <div className="shrink-0 rounded-lg bg-[#3f4248] px-3 py-2 text-center text-xs text-[#b5bac1]">
            {phaseLabel}
          </div>
        ) : null}
        <div className="flex min-h-0 min-w-0 flex-1 items-center justify-center overflow-auto p-3">
          <div
            className="mx-auto grid w-max max-w-full gap-3"
            style={{
              gridTemplateColumns: `repeat(${cols}, auto)`,
              gridTemplateRows: `repeat(${rows}, auto)`,
            }}
          >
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
