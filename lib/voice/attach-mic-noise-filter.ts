import type { LocalAudioTrack, Room } from "livekit-client"
import {
  isDeepFilterNoiseFilterSupported,
  tryEnableDeepFilterOnMicrophone,
} from "./attach-deepfilter-to-local-mic"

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
  if (isDeepFilterNoiseFilterSupported()) {
    const dfActive = await tryEnableDeepFilterOnMicrophone(mic)
    if (dfActive) return { kind: "deepfilter", active: true }
  }

  return { kind: "browser", active: false }
}

export function shouldDisableBrowserNoiseSuppression(): boolean {
  return isDeepFilterNoiseFilterSupported()
}
