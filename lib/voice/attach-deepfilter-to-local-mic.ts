import type { LocalAudioTrack } from "livekit-client"

const DEEPFILTER_READY_POLL_MS = 50
const DEEPFILTER_READY_MAX_ATTEMPTS = 40

export type DeepFilterMicOptions = {
  noiseReductionLevel?: number
}

export function isDeepFilterNoiseFilterSupported(): boolean {
  if (typeof window === "undefined") return false
  return (
    typeof AudioContext !== "undefined" && typeof WebAssembly !== "undefined"
  )
}

export async function tryEnableDeepFilterOnMicrophone(
  mic: LocalAudioTrack,
  options?: DeepFilterMicOptions
): Promise<boolean> {
  if (!isDeepFilterNoiseFilterSupported()) return false

  const { DeepFilterNoiseFilter } = await import("deepfilternet3-noise-filter")
  const processor = DeepFilterNoiseFilter({
    sampleRate: 48_000,
    noiseReductionLevel: options?.noiseReductionLevel ?? 35,
    enabled: true,
    assetConfig: {
      cdnUrl: `${window.location.origin}/deepfilternet3`,
    },
  })

  try {
    await mic.setProcessor(processor)
    await processor.setEnabled(true)

    for (let i = 0; i < DEEPFILTER_READY_MAX_ATTEMPTS; i++) {
      if (processor.isEnabled() && processor.isNoiseSuppressionEnabled()) {
        return true
      }
      await new Promise((r) => setTimeout(r, DEEPFILTER_READY_POLL_MS))
    }
    return processor.isEnabled() && processor.isNoiseSuppressionEnabled()
  } catch {
    try {
      if (mic.getProcessor()) await mic.stopProcessor()
    } catch (e) {
      console.error(e)
    }
    return false
  }
}
