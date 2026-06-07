import { KrispNoiseFilter, isKrispNoiseFilterSupported } from "@livekit/krisp-noise-filter"
import type { LocalAudioTrack, Room } from "livekit-client"

const KRISP_READY_POLL_MS = 40
const KRISP_READY_MAX_ATTEMPTS = 30

export function shouldUseKrispNoiseFilter(_liveKitUrl: string): boolean {
  return isKrispNoiseFilterSupported()
}

export async function tryEnableKrispOnMicrophone(
  mic: LocalAudioTrack,
  room: Room,
): Promise<boolean> {
  if (!isKrispNoiseFilterSupported()) return false

  const processor = KrispNoiseFilter({ quality: "high" })
  try {
    await mic.setProcessor(processor)
    await processor.setEnabled(true)

    for (let i = 0; i < KRISP_READY_MAX_ATTEMPTS; i++) {
      if (mic.enhancedNoiseCancellation && processor.isEnabled()) return true
      await new Promise((resolve) => setTimeout(resolve, KRISP_READY_POLL_MS))
    }
    return mic.enhancedNoiseCancellation
  } catch {
    try {
      if (mic.getProcessor()) await mic.stopProcessor()
    } catch {
      /* keep published mic without processor */
    }
    return false
  }
}

export function isKrispNoiseFilterAvailable(): boolean {
  return isKrispNoiseFilterSupported()
}
