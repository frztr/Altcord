import type { LocalAudioTrack, Room } from "livekit-client"

export type MicNoiseFilterKind = "deepfilter" | "browser" | "none"

export type AttachMicNoiseFilterResult = {
  kind: MicNoiseFilterKind
  active: boolean
}

export async function attachMicNoiseFilter(
  mic: LocalAudioTrack,
  room: Room,
  liveKitUrl: string
): Promise<AttachMicNoiseFilterResult> {
  return { kind: "browser", active: false }
}

export function shouldDisableBrowserNoiseSuppression(): boolean {
  return false
}
