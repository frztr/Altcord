import { LocalAudioTrack, Track, type Room } from "livekit-client"

/** Never play captured screen/system audio on the sharer's speakers (avoids hearing own VoIP/game loop). */
export function silenceLocalScreenShareAudioPlayback(room: Room): void {
  const pub = room.localParticipant.getTrackPublication(Track.Source.ScreenShareAudio)
  const track = pub?.track
  if (!(track instanceof LocalAudioTrack)) return

  for (const el of track.attachedElements) {
    if (el instanceof HTMLMediaElement) {
      el.muted = true
      el.volume = 0
    }
  }
}
