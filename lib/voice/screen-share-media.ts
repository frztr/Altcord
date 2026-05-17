import type { AudioPreset, ScreenShareCaptureOptions, TrackPublishOptions } from "livekit-client"
import { ScreenSharePresets, type VideoEncoding } from "livekit-client"

import { isFirefoxClient } from "@/lib/voice/is-firefox-client"

export const SCREEN_SHARE_PUBLISH_HQ: VideoEncoding = {
  ...ScreenSharePresets.h1080fps30.encoding,
  maxFramerate: 60,
  maxBitrate: 20_000_000,
}

export const SCREEN_SHARE_CAPTURE_HQ = {
  width: 1920,
  height: 1080,
  frameRate: 60,
} as const

/** Opus bitrate for screen/system audio (default music stereo preset is 128 kbps). */
export const SCREEN_SHARE_AUDIO_PRESET: AudioPreset = {
  maxBitrate: 256_000,
  priority: "high",
}

export const SCREEN_SHARE_AUDIO_CAPTURE = {
  echoCancellation: true,
  noiseSuppression: false,
  autoGainControl: false,
  channelCount: 2,
  sampleRate: 48_000,
  sampleSize: 16,
} as const

export const SCREEN_SHARE_PUBLISH_OPTIONS: TrackPublishOptions = {
  audioPreset: SCREEN_SHARE_AUDIO_PRESET,
  simulcast: false,
  degradationPreference: "maintain-resolution",
  dtx: false,
  red: false,
  forceStereo: true,
}

function supportsDisplayMediaSystemAudio(): boolean {
  if (typeof navigator === "undefined") return false
  if (isFirefoxClient()) return false
  return /chrome|chromium|edg\//i.test(navigator.userAgent)
}

export function buildScreenShareCaptureOptions(): ScreenShareCaptureOptions {
  return {
    selfBrowserSurface: "exclude",
    surfaceSwitching: "include",
    suppressLocalAudioPlayback: true,
    systemAudio: supportsDisplayMediaSystemAudio() ? "include" : "exclude",
    resolution: SCREEN_SHARE_CAPTURE_HQ,
    contentHint: "detail",
    audio: SCREEN_SHARE_AUDIO_CAPTURE,
  }
}
