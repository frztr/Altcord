import { useCallback, useEffect, useRef, useState } from "react"
import {
  DisconnectReason,
  Room,
  RoomEvent,
  ScreenSharePresets,
  Track,
  VideoQuality,
  createLocalAudioTrack,
  type LocalAudioTrack,
  type LocalVideoTrack,
  type RemoteParticipant,
  type RemoteTrack,
  type RemoteTrackPublication,
  type TrackPublication,
  type VideoEncoding,
} from "livekit-client"

import { assertMicrophoneApiAvailable } from "@/lib/voice/assert-microphone-available"
import { isFirefoxClient } from "@/lib/voice/is-firefox-client"
import { createScreenShareLocalTracks } from "@/lib/voice/screen-share-capture"
import {
  readVoicePresence,
  VOICE_DEAFEN_DATA_MARK,
} from "@/lib/voice/voice-presence"
import type { VoiceMember, VoicePhase } from "@/hooks/voice/useVoiceState"
import { useVoiceStore } from "@/hooks/voice/useVoiceState"
import { useRealtimeClientStore } from "@/hooks/realtime/useClientState"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { fetchServerInfo } from "@/lib/api/servers"
import { voiceChannelConnect, voiceDisconnect } from "@/lib/api/voice"
import { useNavStore } from "@/hooks/nav/useNavState"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import { notifyError, notifyInfo } from "@/lib/notify"
import { AudioPresets } from "livekit-client"
import {
  attachMicNoiseFilter,
  shouldDisableBrowserNoiseSuppression,
} from "@/lib/voice/attach-mic-noise-filter"

const SCREEN_SHARE_PUBLISH_HQ: VideoEncoding = {
  ...ScreenSharePresets.original.encoding,
  maxFramerate: 60,
  maxBitrate: 14_000_000,
}

const SCREEN_SHARE_CAPTURE_HQ = {
  width: 1920,
  height: 1080,
  frameRate: 60,
} as const

const SCREEN_SHARE_DISPLAY_MEDIA_HINTS = {
  selfBrowserSurface: "exclude" as const,
  surfaceSwitching: "include" as const,
  suppressLocalAudioPlayback: true,
}

function buildScreenShareCaptureOptions() {
  return {
    ...SCREEN_SHARE_DISPLAY_MEDIA_HINTS,
    systemAudio: isFirefoxClient()
      ? ("exclude" as const)
      : ("include" as const),
    resolution: SCREEN_SHARE_CAPTURE_HQ,
    contentHint: "motion" as const,
    audio: SCREEN_SHARE_AUDIO_CAPTURE,
  }
}

const SCREEN_SHARE_AUDIO_CAPTURE = {
  echoCancellation: true,
  noiseSuppression: false,
  autoGainControl: true,
  channelCount: 2,
  sampleRate: 328_000,
}

const SCREEN_SHARE_PUBLISH_OPTIONS = {
  screenShareEncoding: SCREEN_SHARE_PUBLISH_HQ,
  videoCodec: "vp9" as const,
  simulcast: false,
  degradationPreference: "maintain-resolution" as const,
  audioPreset: AudioPresets.musicHighQuality,
  dtx: false,
  red: false,
  forceStereo: true,
}

function applyMaxScreenShareSubscribeQuality(
  publication: RemoteTrackPublication
): void {
  void publication.setSubscribed(true)
  publication.setVideoQuality(VideoQuality.HIGH)
}

function tunePublishedScreenShareTracks(room: Room): void {
  const screenPub = room.localParticipant.getTrackPublication(
    Track.Source.ScreenShare
  )
  const video = screenPub?.videoTrack
  if (video) {
    void video.setDegradationPreference("maintain-resolution")
  }
}

const VOICE_RECONNECT_MAX_ATTEMPTS = 8

function isVoiceDisconnectRecoverable(reason?: DisconnectReason): boolean {
  if (reason === undefined) return true
  return (
    reason !== DisconnectReason.CLIENT_INITIATED &&
    reason !== DisconnectReason.PARTICIPANT_REMOVED &&
    reason !== DisconnectReason.ROOM_DELETED &&
    reason !== DisconnectReason.DUPLICATE_IDENTITY
  )
}

function findRemoteParticipantByIdentity(
  room: Room,
  identity: string
): RemoteParticipant | undefined {
  for (const p of room.remoteParticipants.values()) {
    if (p.identity === identity) return p
  }
  return undefined
}

const deafenDataEncoder = new TextEncoder()
const deafenDataDecoder = new TextDecoder()

function encodeDeafenPayload(deafened: boolean): Uint8Array {
  return deafenDataEncoder.encode(
    JSON.stringify({ [VOICE_DEAFEN_DATA_MARK]: 1, d: deafened })
  )
}

export type RemoteScreenShareVideo = {
  trackSid: string
  participantId: string
  participantName: string
  track: RemoteTrack
}

export type VoiceRoomSessionControllerValue = {
  busy: boolean
  micMuted: boolean
  deafened: boolean
  connected: boolean
  members: VoiceMember[]
  phase: VoicePhase
  run: (fn: () => Promise<void>) => Promise<void>
  connectToVoice: (clientId: string, voiceChatId: string) => Promise<void>
  leaveVoice: (clientId: string) => Promise<void>
  toggleMicMute: () => Promise<void>
  toggleDeafen: () => Promise<void>
  toggleScreenShare: () => Promise<void>
  disconnectRoom: () => Promise<void>
  micReady: boolean
  remoteScreenVideos: RemoteScreenShareVideo[]
  localScreenVideoTrack: LocalVideoTrack | null
  setScreenShareWatchTarget: (id: string | null) => void
  participantChannelVolumes: Record<string, number>
  setParticipantChannelVolume: (participantId: string, volume: number) => void
  screenShareChannelVolumes: Record<string, number>
  setScreenShareChannelVolume: (participantId: string, volume: number) => void
  micAvailable: boolean
  toggleMic: () => void
  headphonesOn: boolean
  toggleHeadphones: () => void
}

export function useVoiceRoomSessionController(): VoiceRoomSessionControllerValue {
  const [busy, setBusy] = useState(false)
  const [micMuted, setMicMuted] = useState(false)
  const [deafened, setDeafened] = useState(false)

  const [micOn, setMicOn] = useState(true);
  const [headphonesOn, setHeadphonesOn] = useState(true)

  const [micPublished, setMicPublished] = useState(false)
  const [remoteScreenVideos, setRemoteScreenVideos] = useState<
    RemoteScreenShareVideo[]
  >([])
  const [localScreenVideoTrack, setLocalScreenVideoTrack] =
    useState<LocalVideoTrack | null>(null)

  const connected = useVoiceStore((s) => s.connected)
  const setConnected = useVoiceStore((s) => s.setConnected)
  const setSession = useVoiceStore((s) => s.setSession)
  const phase = useVoiceStore((s) => s.phase)
  const setPhase = useVoiceStore((s) => s.setPhase)
  const members = useVoiceStore((s) => s.members)
  const setMembers = useVoiceStore((s) => s.setMembers)
  const setStatusLine = useVoiceStore((s) => s.setStatusLine)
  const resetVoiceState = useVoiceStore((s) => s.reset)

  const roomRef = useRef<Room | null>(null)
  const micRef = useRef<LocalAudioTrack | null>(null)
  const audioElsRef = useRef<Map<string, HTMLAudioElement>>(new Map())
  const speakingIdsRef = useRef<Set<string>>(new Set())
  const opIdRef = useRef(0)
  const userLeftVoiceRef = useRef(false)
  const voiceReconnectTargetRef = useRef<{
    clientId: string
    voiceChatId: string
  } | null>(null)
  const voiceReconnectAttemptRef = useRef(0)
  const voiceReconnectTimerRef = useRef<ReturnType<typeof setTimeout> | null>(
    null
  )
  const connectToVoiceRef = useRef<
    | ((
        clientId: string,
        voiceChatId: string,
        options?: { reconnect?: boolean }
      ) => Promise<void>)
    | null
  >(null)
  const deafenedRef = useRef(false)
  const deafenIdsFromDataRef = useRef(new Set<string>())
  const screenShareWatchParticipantIdRef = useRef<string | null>(null)
  const ssaTrackSidToParticipantIdRef = useRef<Map<string, string>>(new Map())
  const micAudioKeyToParticipantIdRef = useRef<Map<string, string>>(new Map())
  const participantChannelVolumesRef = useRef<Map<string, number>>(new Map())
  const [participantChannelVolumes, setParticipantChannelVolumes] = useState<
    Record<string, number>
  >({})
  const screenShareChannelVolumesRef = useRef<Map<string, number>>(new Map())
  const [screenShareChannelVolumes, setScreenShareChannelVolumesState] =
    useState<Record<string, number>>({})

  const username = useAuthStore((s) => s.user?.username ?? "User")

  const setDeafenedState = useCallback((next: boolean) => {
    deafenedRef.current = next
    setDeafened(next)
  }, [])

  const toggleMic = () => {
    if (!headphonesOn)
      setHeadphonesOn(true);
    setMicOn(!micOn);
  }

  const toggleHeadphones = () => {
    const nextState = !headphonesOn;
    setHeadphonesOn(nextState);
    setMicOn(nextState)
  }

  const syncRemoteAudioElements = useCallback(() => {
    const deaf = deafenedRef.current
    const watch = screenShareWatchParticipantIdRef.current
    for (const [key, el] of audioElsRef.current.entries()) {
      let participantId: string | undefined
      if (key.startsWith("ssa:")) {
        const trackSid = key.slice(4)
        participantId = ssaTrackSidToParticipantIdRef.current.get(trackSid)
        const ssaUnlocked =
          participantId !== undefined &&
          watch !== null &&
          watch !== "local" &&
          watch === participantId
        el.muted = deaf || !ssaUnlocked
        const vol =
          participantId !== undefined
            ? (screenShareChannelVolumesRef.current.get(participantId) ?? 1)
            : 1
        el.volume = vol
      } else {
        el.muted = deaf
        participantId = micAudioKeyToParticipantIdRef.current.get(key)
        const vol =
          participantId !== undefined
            ? (participantChannelVolumesRef.current.get(participantId) ?? 1)
            : 1
        el.volume = vol
      }
    }
  }, [])

  const setScreenShareWatchTarget = useCallback(
    (id: string | null) => {
      const room = roomRef.current
      if (room) {
        for (const p of room.remoteParticipants.values()) {
          const pub = p.getTrackPublication(Track.Source.ScreenShare)
          if (!pub?.isSubscribed) continue
          const keep = id !== null && id !== "local" && p.identity === id
          if (!keep) {
            void pub.setSubscribed(false)
          }
        }
      }
      screenShareWatchParticipantIdRef.current = id
      syncRemoteAudioElements()
      if (room && id && id !== "local") {
        const p = findRemoteParticipantByIdentity(room, id)
        const pub = p?.getTrackPublication(Track.Source.ScreenShare)
        if (pub) {
          applyMaxScreenShareSubscribeQuality(pub)
        }
      }
    },
    [syncRemoteAudioElements]
  )

  const rebuildMembers = useCallback(
    (room: Room) => {
      const localDisplayName = room.localParticipant.name?.trim() || username
      const local = room.localParticipant
      const showRemoteSpeaking = !deafenedRef.current
      const next: VoiceMember[] = [
        {
          id: local.identity,
          name: localDisplayName,
          isLocal: true,
          isSpeaking: speakingIdsRef.current.has(local.identity),
          screenSharing: local.isScreenShareEnabled,
          ...readVoicePresence(local, deafenIdsFromDataRef.current),
        },
      ]
      for (const participant of room.remoteParticipants.values()) {
        const displayName = participant.name?.trim() || participant.identity
        next.push({
          id: participant.identity,
          name: displayName,
          isLocal: false,
          isSpeaking:
            showRemoteSpeaking &&
            speakingIdsRef.current.has(participant.identity),
          screenSharing: participant.isScreenShareEnabled,
          ...readVoicePresence(participant, deafenIdsFromDataRef.current),
        })
      }
      setMembers(next)
    },
    [setMembers, username]
  )

  const setParticipantChannelVolume = useCallback(
    (participantId: string, volume: number) => {
      const v = Math.max(0, Math.min(1, volume))
      participantChannelVolumesRef.current.set(participantId, v)
      setParticipantChannelVolumes((prev) => ({ ...prev, [participantId]: v }))
      syncRemoteAudioElements()
    },
    [syncRemoteAudioElements]
  )

  const setScreenShareChannelVolume = useCallback(
    (participantId: string, volume: number) => {
      const v = Math.max(0, Math.min(1, volume))
      screenShareChannelVolumesRef.current.set(participantId, v)
      setScreenShareChannelVolumesState((prev) => ({
        ...prev,
        [participantId]: v,
      }))
      syncRemoteAudioElements()
    },
    [syncRemoteAudioElements]
  )

  const cleanupAudio = useCallback(() => {
    for (const el of audioElsRef.current.values()) {
      el.remove()
    }
    audioElsRef.current.clear()
  }, [])

  const clearVoiceReconnectTimer = useCallback(() => {
    if (voiceReconnectTimerRef.current) {
      clearTimeout(voiceReconnectTimerRef.current)
      voiceReconnectTimerRef.current = null
    }
  }, [])

  const disconnectRoom = useCallback(
    async (options?: { preserveSession?: boolean }) => {
      clearVoiceReconnectTimer()
      opIdRef.current += 1
      const room = roomRef.current
      screenShareWatchParticipantIdRef.current = null
      ssaTrackSidToParticipantIdRef.current.clear()
      micAudioKeyToParticipantIdRef.current.clear()
      participantChannelVolumesRef.current.clear()
      setParticipantChannelVolumes({})
      screenShareChannelVolumesRef.current.clear()
      setScreenShareChannelVolumesState({})
      if (room) {
        for (const p of room.remoteParticipants.values()) {
          const pub = p.getTrackPublication(Track.Source.ScreenShare)
          if (pub?.isSubscribed) {
            void pub.setSubscribed(false)
          }
        }
      }
      roomRef.current = null
      speakingIdsRef.current.clear()
      deafenIdsFromDataRef.current.clear()
      if (!options?.preserveSession) {
        resetVoiceState()
        voiceReconnectTargetRef.current = null
      } else {
        setConnected(false)
      }
      setMicMuted(false)
      setDeafenedState(false)
      setMicPublished(false)
      setRemoteScreenVideos([])
      setLocalScreenVideoTrack(null)
      if (micRef.current) {
        room?.localParticipant.unpublishTrack(micRef.current)
        micRef.current.stop()
        micRef.current = null
      }
      if (room) {
        try {
          await room.localParticipant.setScreenShareEnabled(false)
        } catch {
          /* ignore */
        }
      }
      if (room) {
        await room.disconnect()
      }
      cleanupAudio()
    },
    [
      cleanupAudio,
      clearVoiceReconnectTimer,
      resetVoiceState,
      setConnected,
      setDeafenedState,
    ]
  )

  const scheduleVoiceReconnect = useCallback(() => {
    clearVoiceReconnectTimer()
    if (userLeftVoiceRef.current) return
    const target = voiceReconnectTargetRef.current
    if (!target) return

    const attempt = voiceReconnectAttemptRef.current + 1
    if (attempt > VOICE_RECONNECT_MAX_ATTEMPTS) {
      voiceReconnectTargetRef.current = null
      resetVoiceState()
      setMicMuted(false)
      setDeafenedState(false)
      setStatusLine("")
      return
    }
    voiceReconnectAttemptRef.current = attempt
    setPhase("reconnecting")
    setStatusLine("")

    const delayMs = Math.min(15_000, 750 * 2 ** (attempt - 1))
    voiceReconnectTimerRef.current = setTimeout(() => {
      voiceReconnectTimerRef.current = null
      const clientId = useRealtimeClientStore.getState().clientId
      if (
        userLeftVoiceRef.current ||
        !voiceReconnectTargetRef.current ||
        !clientId
      ) {
        resetVoiceState()
        return
      }
      const { voiceChatId } = voiceReconnectTargetRef.current
      void connectToVoiceRef
        .current?.(clientId, voiceChatId, { reconnect: true })
        .catch(() => {
          scheduleVoiceReconnect()
        })
    }, delayMs)
  }, [
    clearVoiceReconnectTimer,
    resetVoiceState,
    setDeafenedState,
    setMicMuted,
    setPhase,
    setStatusLine,
  ])

  const run = useCallback(
    async (fn: () => Promise<void>) => {
      setBusy(true)
      try {
        await fn()
      } catch (e) {
        const message = e instanceof Error ? e.message : "Ошибка"
        const silentReconnect =
          useVoiceStore.getState().phase === "reconnecting" ||
          message.includes(
            "Received leave request while trying to (re)connect"
          ) ||
          message.includes("LiveKit remove participant failed")
        if (!silentReconnect) {
          notifyError(message)
        } else {
          setStatusLine("")
        }
        setPhase("idle")
      } finally {
        setBusy(false)
      }
    },
    [setPhase, setStatusLine]
  )

  const connectToVoice = useCallback(
    async (
      clientId: string,
      voiceChatId: string,
      options?: { reconnect?: boolean }
    ) => {
      if (!options?.reconnect) {
        userLeftVoiceRef.current = false
        voiceReconnectAttemptRef.current = 0
        voiceReconnectTargetRef.current = { clientId, voiceChatId }
      }
      await disconnectRoom({ preserveSession: options?.reconnect })
      const opId = ++opIdRef.current
      setPhase("connecting")
      setStatusLine("")
      const connectSession = await voiceChannelConnect(clientId, voiceChatId)

      const room = new Room({
        adaptiveStream: false,
        dynacast: false,
        publishDefaults: {
          screenShareEncoding: SCREEN_SHARE_PUBLISH_HQ,
          simulcast: false,
          degradationPreference: "maintain-resolution",
        },
      })
      roomRef.current = room
      const isCurrentOp = () =>
        opIdRef.current === opId && roomRef.current === room

      room.on(RoomEvent.Disconnected, (reason?: DisconnectReason) => {
        if (roomRef.current !== room && roomRef.current !== null) return
        const shouldReconnect =
          !userLeftVoiceRef.current &&
          voiceReconnectTargetRef.current !== null &&
          isVoiceDisconnectRecoverable(reason)

        setMicMuted(false)
        setDeafenedState(false)
        setMicPublished(false)
        setRemoteScreenVideos([])
        setLocalScreenVideoTrack(null)
        screenShareWatchParticipantIdRef.current = null
        ssaTrackSidToParticipantIdRef.current.clear()
        micAudioKeyToParticipantIdRef.current.clear()
        cleanupAudio()
        if (micRef.current) {
          micRef.current.stop()
          micRef.current = null
        }
        roomRef.current = null

        if (!shouldReconnect) {
          voiceReconnectTargetRef.current = null
          resetVoiceState()
          return
        }

        setConnected(false)
        setPhase("reconnecting")
        setStatusLine("")
        scheduleVoiceReconnect()
      })
      room.on(RoomEvent.Reconnecting, () => {
        if (!isCurrentOp()) return
        setPhase("reconnecting")
      })
      room.on(RoomEvent.Reconnected, () => {
        if (!isCurrentOp()) return
        rebuildMembers(room)
        setPhase("connected")
        syncRemoteAudioElements()
      })
      room.on(RoomEvent.ParticipantConnected, () => {
        if (!isCurrentOp()) return
        if (deafenedRef.current) {
          void room.localParticipant.publishData(encodeDeafenPayload(true), {
            reliable: true,
          })
        }
        rebuildMembers(room)
        syncRemoteAudioElements()
      })
      room.on(RoomEvent.ParticipantDisconnected, (participant) => {
        if (!isCurrentOp()) return
        if (participant)
          deafenIdsFromDataRef.current.delete(participant.identity)
        rebuildMembers(room)
      })
      room.on(
        RoomEvent.TrackMuted,
        (publication: TrackPublication, participant) => {
          if (!isCurrentOp()) return
          if (publication.source !== Track.Source.Microphone) return
          if (participant.identity === room.localParticipant.identity) {
            setMicMuted(!room.localParticipant.isMicrophoneEnabled)
          }
          rebuildMembers(room)
        }
      )
      room.on(
        RoomEvent.TrackUnmuted,
        (publication: TrackPublication, participant) => {
          if (!isCurrentOp()) return
          if (publication.source !== Track.Source.Microphone) return
          if (participant.identity === room.localParticipant.identity) {
            setMicMuted(!room.localParticipant.isMicrophoneEnabled)
          }
          syncRemoteAudioElements()
          rebuildMembers(room)
        }
      )
      room.on(
        RoomEvent.DataReceived,
        (payload: Uint8Array, participant?: RemoteParticipant) => {
          if (!isCurrentOp() || !participant) return
          let parsed: unknown
          try {
            parsed = JSON.parse(deafenDataDecoder.decode(payload))
          } catch {
            return
          }
          if (!parsed || typeof parsed !== "object") return
          const rec = parsed as Record<string, unknown>
          if (rec[VOICE_DEAFEN_DATA_MARK] !== 1 || typeof rec.d !== "boolean")
            return
          if (rec.d) deafenIdsFromDataRef.current.add(participant.identity)
          else deafenIdsFromDataRef.current.delete(participant.identity)
          rebuildMembers(room)
        }
      )
      room.on(RoomEvent.ActiveSpeakersChanged, (speakers) => {
        if (!isCurrentOp()) return
        speakingIdsRef.current = new Set(speakers.map((p) => p.identity))
        rebuildMembers(room)
      })
      room.on(RoomEvent.LocalTrackPublished, (publication) => {
        if (!isCurrentOp()) return
        if (
          publication.source === Track.Source.ScreenShare &&
          publication.track?.kind === Track.Kind.Video
        ) {
          setLocalScreenVideoTrack(publication.track as LocalVideoTrack)
          rebuildMembers(room)
        }
      })
      room.on(RoomEvent.LocalTrackUnpublished, (publication) => {
        if (!isCurrentOp()) return
        if (
          publication.source === Track.Source.ScreenShare &&
          publication.track?.kind === Track.Kind.Video
        ) {
          setLocalScreenVideoTrack(null)
          rebuildMembers(room)
        }
      })
      room.on(RoomEvent.TrackPublished, (publication) => {
        if (!isCurrentOp()) return
        if (
          publication.source === Track.Source.ScreenShare ||
          publication.source === Track.Source.ScreenShareAudio
        ) {
          rebuildMembers(room)
        }
      })
      room.on(RoomEvent.TrackUnpublished, (publication) => {
        if (!isCurrentOp()) return
        if (
          publication.source === Track.Source.ScreenShare ||
          publication.source === Track.Source.ScreenShareAudio
        ) {
          rebuildMembers(room)
        }
      })
      room.on(
        RoomEvent.TrackSubscribed,
        (
          track: RemoteTrack,
          publication: RemoteTrackPublication,
          participant: RemoteParticipant
        ) => {
          if (!isCurrentOp()) return
          if (
            track.kind === Track.Kind.Video &&
            publication.source === Track.Source.ScreenShare
          ) {
            const watch = screenShareWatchParticipantIdRef.current
            if (watch !== participant.identity) {
              void publication.setSubscribed(false)
              rebuildMembers(room)
              return
            }
            publication.setVideoQuality(VideoQuality.HIGH)
            const displayName = participant.name?.trim() || participant.identity
            setRemoteScreenVideos((prev) => [
              ...prev.filter((x) => x.participantId !== participant.identity),
              {
                trackSid: publication.trackSid,
                participantId: participant.identity,
                participantName: displayName,
                track,
              },
            ])
            rebuildMembers(room)
            return
          }
          if (track.kind !== Track.Kind.Audio) return
          if (publication.source === Track.Source.ScreenShareAudio) {
            ssaTrackSidToParticipantIdRef.current.set(
              publication.trackSid,
              participant.identity
            )
            const audio = document.createElement("audio")
            audio.autoplay = true
            track.attach(audio)
            const key = `ssa:${publication.trackSid}`
            audioElsRef.current.set(key, audio)
            const vol =
              screenShareChannelVolumesRef.current.get(participant.identity) ??
              1
            audio.volume = vol
            document.body.appendChild(audio)
            syncRemoteAudioElements()
            return
          }
          if (publication.source !== Track.Source.Microphone) return
          const audio = document.createElement("audio")
          audio.autoplay = true
          track.attach(audio)
          audio.muted = deafenedRef.current
          const key = publication.trackSid ?? participant.identity
          micAudioKeyToParticipantIdRef.current.set(key, participant.identity)
          const vol =
            participantChannelVolumesRef.current.get(participant.identity) ?? 1
          audio.volume = vol
          audioElsRef.current.set(key, audio)
          document.body.appendChild(audio)
          syncRemoteAudioElements()
        }
      )
      room.on(
        RoomEvent.TrackUnsubscribed,
        (
          track: RemoteTrack,
          publication: RemoteTrackPublication,
          participant: RemoteParticipant
        ) => {
          if (!isCurrentOp()) return
          if (
            track.kind === Track.Kind.Video &&
            publication.source === Track.Source.ScreenShare
          ) {
            setRemoteScreenVideos((prev) =>
              prev.filter((x) => x.trackSid !== publication.trackSid)
            )
            rebuildMembers(room)
            return
          }
          if (track.kind !== Track.Kind.Audio) return
          const key =
            publication.source === Track.Source.ScreenShareAudio
              ? `ssa:${publication.trackSid}`
              : (publication.trackSid ?? participant.identity)
          const audio = audioElsRef.current.get(key)
          if (audio) {
            track.detach(audio)
            audio.remove()
            audioElsRef.current.delete(key)
          }
          if (publication.source === Track.Source.ScreenShareAudio) {
            ssaTrackSidToParticipantIdRef.current.delete(publication.trackSid)
            syncRemoteAudioElements()
            return
          }
          if (publication.source === Track.Source.Microphone) {
            micAudioKeyToParticipantIdRef.current.delete(key)
          }
        }
      )

      await room.connect(connectSession.liveKitUrl, connectSession.token.trim())
      if (!isCurrentOp()) {
        await room.disconnect()
        return
      }
      assertMicrophoneApiAvailable()
      const disableBrowserNs = shouldDisableBrowserNoiseSuppression()
      const mic = await createLocalAudioTrack({
        echoCancellation: true,
        noiseSuppression: !disableBrowserNs,
        autoGainControl: true,
        sampleRate: 48_000,
      })
      micRef.current = mic
      await room.localParticipant.publishTrack(mic, {
        audioPreset: AudioPresets.musicHighQuality,
      })

      try {
        const filter = await attachMicNoiseFilter(
          mic,
          room,
          connectSession.liveKitUrl
        )

        if (!filter.active) {
          await mic.restartTrack({
            echoCancellation: true,
            noiseSuppression: true,
            autoGainControl: true,
          })

          notifyInfo(
            "Шумоподавление не активировалось. Используется обычный микрофон.",
            "Микрофон"
          )
        }
      } catch (e) {
        console.error(e)
      }
      if (!isCurrentOp()) {
        mic.stop()
        await room.localParticipant.unpublishTrack(mic)
        await room.disconnect()
        return
      }

      setMicPublished(true)
      setSession({ ...connectSession, connectClientId: clientId })
      setConnected(true)
      rebuildMembers(room)
      setPhase("connected")
      setMicMuted(false)
      setDeafenedState(false)
      setStatusLine("")
      voiceReconnectAttemptRef.current = 0
    },
    [
      syncRemoteAudioElements,
      cleanupAudio,
      disconnectRoom,
      rebuildMembers,
      resetVoiceState,
      scheduleVoiceReconnect,
      setConnected,
      setDeafenedState,
      setMicMuted,
      setPhase,
      setSession,
      setStatusLine,
    ]
  )

  connectToVoiceRef.current = connectToVoice

  const refreshServerVoicePresence = useCallback(() => {
    const serverId = useNavStore.getState().selectedServerId
    if (!serverId) return
    void fetchServerInfo(serverId)
      .then((info) => {
        useWorkspaceStore
          .getState()
          .setServerMembers(
            serverId,
            info.members ?? [],
            info.voiceClientsByChannelId ?? {}
          )
      })
      .catch(() => {})
  }, [])

  const leaveVoice = useCallback(
    async (clientId: string) => {
      userLeftVoiceRef.current = true
      voiceReconnectTargetRef.current = null
      clearVoiceReconnectTimer()
      setPhase("disconnecting")
      const disconnectClientId =
        useVoiceStore.getState().session?.connectClientId?.trim() ||
        clientId.trim()
      if (disconnectClientId) {
        try {
          await voiceDisconnect(disconnectClientId)
        } catch {}
      }
      await disconnectRoom()
      refreshServerVoicePresence()
      setConnected(false)
      setSession(null)
      setPhase("idle")
      setStatusLine("")
    },
    [
      clearVoiceReconnectTimer,
      disconnectRoom,
      refreshServerVoicePresence,
      setConnected,
      setPhase,
      setSession,
      setStatusLine,
    ]
  )

  useEffect(() => {
    const room = roomRef.current
    if (!room || !connected) return
    const localId = room.localParticipant.identity;
    async function tryChangeUserMicStateInRoom(room: Room) {
      try {
        await room.localParticipant.setMicrophoneEnabled(micOn)
        setMicMuted(!micOn)
        if (micOn && deafenedRef.current) {
          await room.localParticipant.publishData(encodeDeafenPayload(false), {
            reliable: true,
          })
          deafenIdsFromDataRef.current.delete(localId)
          setDeafenedState(false)
          syncRemoteAudioElements()
        }
        rebuildMembers(room)
      } catch (e) {
        notifyError(
          e instanceof Error ? e.message : "Не удалось переключить микрофон"
        )
      }
    }

    tryChangeUserMicStateInRoom(room)

  }, [micOn, connected]);


  const toggleMicMute = useCallback(async () => {
    const room = roomRef.current
    if (!room || !connected) return
    const nextMuted = !micMuted
    const localId = room.localParticipant.identity
    try {
      await room.localParticipant.setMicrophoneEnabled(!nextMuted)
      setMicMuted(nextMuted)
      if (!nextMuted && deafenedRef.current) {
        await room.localParticipant.publishData(encodeDeafenPayload(false), {
          reliable: true,
        })
        deafenIdsFromDataRef.current.delete(localId)
        setDeafenedState(false)
        syncRemoteAudioElements()
      }
      rebuildMembers(room)
    } catch (e) {
      notifyError(
        e instanceof Error ? e.message : "Не удалось переключить микрофон"
      )
    }
  }, [
    syncRemoteAudioElements,
    connected,
    micMuted,
    rebuildMembers,
    setDeafenedState,
  ])

  const toggleDeafen = useCallback(async () => {
    const room = roomRef.current
    if (!room || !connected) return
    const nextDeafened = !deafenedRef.current
    const localId = room.localParticipant.identity
    try {
      if (nextDeafened) {
        await room.localParticipant.setMicrophoneEnabled(false)
        setMicMuted(true)
      }
      await room.localParticipant.publishData(
        encodeDeafenPayload(nextDeafened),
        {
          reliable: true,
        }
      )
      if (nextDeafened) deafenIdsFromDataRef.current.add(localId)
      else deafenIdsFromDataRef.current.delete(localId)
      setDeafenedState(nextDeafened)
      syncRemoteAudioElements()
      rebuildMembers(room)
    } catch (e) {
      notifyError(
        e instanceof Error ? e.message : "Не удалось переключить звук канала"
      )
    }
  }, [syncRemoteAudioElements, connected, rebuildMembers, setDeafenedState])

  useEffect(() => {
    const room = roomRef.current
    if (!room || !connected) return

    async function tryChangeUserHeadphonesState(room: Room) {
      const localId = room.localParticipant.identity
      const nextDeafened = !headphonesOn
      try {
        if (nextDeafened) {
          await room.localParticipant.setMicrophoneEnabled(false)
          setMicMuted(true)
        }
        await room.localParticipant.publishData(
          encodeDeafenPayload(nextDeafened),
          {
            reliable: true,
          }
        )
        if (nextDeafened) deafenIdsFromDataRef.current.add(localId)
        else deafenIdsFromDataRef.current.delete(localId)
        setDeafenedState(nextDeafened)
        syncRemoteAudioElements()
        rebuildMembers(room)
      } catch (e) {
        notifyError(
          e instanceof Error ? e.message : "Не удалось переключить звук канала"
        )
      }
    }

    tryChangeUserHeadphonesState(room)
  }, [headphonesOn, connected])

  const toggleScreenShare = useCallback(async () => {
    const room = roomRef.current
    if (!room || !connected) return
    const enable = !room.localParticipant.isScreenShareEnabled
    try {
      if (enable) {
        const tracks = await createScreenShareLocalTracks(
          buildScreenShareCaptureOptions()
        )
        try {
          for (const track of tracks) {
            await room.localParticipant.publishTrack(
              track,
              SCREEN_SHARE_PUBLISH_OPTIONS
            )
          }
        } catch (publishError) {
          tracks.forEach((t) => t.stop())
          throw publishError
        }
        tunePublishedScreenShareTracks(room)
        const screenVideo = tracks.find((t) => t.kind === Track.Kind.Video)
        screenVideo?.mediaStreamTrack.addEventListener(
          "ended",
          () => {
            const r = roomRef.current
            if (!r?.localParticipant.isScreenShareEnabled) return
            void r.localParticipant.setScreenShareEnabled(false).finally(() => {
              setLocalScreenVideoTrack(null)
              if (r) rebuildMembers(r)
            })
          },
          { once: true }
        )
      } else {
        await room.localParticipant.setScreenShareEnabled(false)
      }
      if (enable && isFirefoxClient()) {
        window.setTimeout(() => {
          const r = roomRef.current
          if (!r?.localParticipant.isScreenShareEnabled) return
          const audioPub = r.localParticipant.getTrackPublication(
            Track.Source.ScreenShareAudio
          )
          if (!audioPub?.track) {
            notifyInfo(
              "В Firefox звук демонстрации обычно только у вкладки браузера: в окне выбора включите «Поделиться звуком» (Share audio).",
              "Нет звука экрана"
            )
          }
        }, 500)
      }
      if (!enable) {
        setLocalScreenVideoTrack(null)
      }
      rebuildMembers(room)
    } catch (e) {
      const msg = e instanceof Error ? e.message : ""
      const cancelled =
        e instanceof Error &&
        (e.name === "NotAllowedError" ||
          /permission|denied|cancel|abort/i.test(msg))
      notifyError(
        enable
          ? cancelled
            ? "Демонстрация экрана отменена или доступ не выдан"
            : msg || "Не удалось включить демонстрацию экрана"
          : msg || "Не удалось выключить демонстрацию экрана"
      )
    }
  }, [connected, rebuildMembers])

  return {
    busy,
    micMuted,
    deafened,
    connected,
    members,
    phase,
    run,
    connectToVoice,
    leaveVoice,
    toggleMicMute,
    toggleDeafen,
    toggleScreenShare,
    disconnectRoom,
    micReady: micPublished,
    remoteScreenVideos,
    localScreenVideoTrack,
    setScreenShareWatchTarget,
    participantChannelVolumes,
    setParticipantChannelVolume,
    screenShareChannelVolumes,
    setScreenShareChannelVolume,
    micAvailable: micOn && headphonesOn,
    headphonesOn: headphonesOn,
    toggleHeadphones,
    toggleMic,
  }
}
