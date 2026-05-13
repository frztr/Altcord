import type { Participant } from "livekit-client"

export const VOICE_DEAFENED_ATTR = "voice_deaf"

export const VOICE_DEAFEN_DATA_MARK = "acVD" as const

export type VoiceDeafenDataPayload = {
  [VOICE_DEAFEN_DATA_MARK]: 1
  d: boolean
}

export function readVoicePresence(
  participant: Participant,
  deafenFromData?: ReadonlySet<string>,
) {
  const attrDeaf = participant.attributes[VOICE_DEAFENED_ATTR] === "1"
  const dataDeaf = deafenFromData?.has(participant.identity) ?? false
  return {
    micMuted: !participant.isMicrophoneEnabled,
    deafened: attrDeaf || dataDeaf,
  }
}
