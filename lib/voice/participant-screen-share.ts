import type { Participant } from "livekit-client"

export function participantIsScreenSharing(p: Participant): boolean {
  return p.isScreenShareEnabled
}
