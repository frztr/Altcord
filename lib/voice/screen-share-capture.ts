import {
  LocalAudioTrack,
  LocalVideoTrack,
  Track,
  type LocalTrack,
  type ScreenShareCaptureOptions,
} from "livekit-client"

function isSafariClient(): boolean {
  if (typeof navigator === "undefined") return false
  return /^((?!chrome|android).)*safari/i.test(navigator.userAgent)
}

export function buildDisplayMediaStreamOptions(
  options: ScreenShareCaptureOptions,
): DisplayMediaStreamOptions {
  let videoConstraints: MediaTrackConstraints | boolean = options.video ?? true
  if (
    options.resolution &&
    options.resolution.width > 0 &&
    options.resolution.height > 0
  ) {
    videoConstraints = typeof videoConstraints === "boolean" ? {} : videoConstraints
    if (isSafariClient()) {
      videoConstraints = {
        ...videoConstraints,
        width: { max: options.resolution.width },
        height: { max: options.resolution.height },
        frameRate: options.resolution.frameRate,
      }
    } else {
      videoConstraints = {
        ...videoConstraints,
        width: { ideal: options.resolution.width },
        height: { ideal: options.resolution.height },
        frameRate: options.resolution.frameRate,
      }
    }
  }

  return {
    audio: options.audio ?? false,
    video: videoConstraints,
    selfBrowserSurface: options.selfBrowserSurface,
    surfaceSwitching: options.surfaceSwitching,
    systemAudio: options.systemAudio,
    preferCurrentTab: options.preferCurrentTab,
    suppressLocalAudioPlayback: options.suppressLocalAudioPlayback,
  } as DisplayMediaStreamOptions
}

export async function createScreenShareLocalTracks(
  options: ScreenShareCaptureOptions,
): Promise<LocalTrack[]> {
  if (navigator.mediaDevices.getDisplayMedia === undefined) {
    throw new Error("getDisplayMedia не поддерживается в этом браузере")
  }

  const stream = await navigator.mediaDevices.getDisplayMedia(
    buildDisplayMediaStreamOptions(options),
  )

  const videoTracks = stream.getVideoTracks()
  if (videoTracks.length === 0) {
    stream.getTracks().forEach((t) => t.stop())
    throw new Error("Нет видеодорожки демонстрации")
  }

  const screenVideo = new LocalVideoTrack(videoTracks[0], undefined, false)
  screenVideo.source = Track.Source.ScreenShare
  if (options.contentHint) {
    screenVideo.mediaStreamTrack.contentHint = options.contentHint
  }

  const localTracks: LocalTrack[] = [screenVideo]
  const audioTracks = stream.getAudioTracks()
  if (audioTracks.length > 0) {
    const screenAudio = new LocalAudioTrack(audioTracks[0], undefined, false)
    screenAudio.source = Track.Source.ScreenShareAudio
    localTracks.push(screenAudio)
  }

  return localTracks
}
