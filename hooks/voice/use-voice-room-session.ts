import { useCallback, useEffect, useRef, useState } from "react"
import {
  Room,
  RoomEvent,
  Track,
  createLocalAudioTrack,
  type LocalAudioTrack,
  type RemoteParticipant,
  type RemoteTrack,
  type RemoteTrackPublication,
} from "livekit-client"

import { assertMicrophoneApiAvailable } from "@/lib/voice/assert-microphone-available"
import type { VoiceMember } from "@/hooks/voice/voice-state"
import { useVoiceStore } from "@/hooks/voice/voice-state"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { voiceChannelConnect, voiceDisconnect } from "@/lib/api/voice"
import { notifyError } from "@/lib/notify"

export function useVoiceRoomSession(channelId: string) {
  const [busy, setBusy] = useState(false)
  const [micApiOk, setMicApiOk] = useState(true)
  const [micMuted, setMicMuted] = useState(false)
  const [micPublished, setMicPublished] = useState(false)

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

  const username = useAuthStore((s) => s.user?.username ?? "User")

  const rebuildMembers = useCallback(
    (room: Room) => {
      const localDisplayName =
        room.localParticipant.name?.trim() || username
      const next: VoiceMember[] = [
        {
          id: room.localParticipant.identity,
          name: localDisplayName,
          isLocal: true,
          isSpeaking: speakingIdsRef.current.has(room.localParticipant.identity),
        },
      ]
      for (const participant of room.remoteParticipants.values()) {
        const displayName =
          participant.name?.trim() || participant.identity
        next.push({
          id: participant.identity,
          name: displayName,
          isLocal: false,
          isSpeaking: speakingIdsRef.current.has(participant.identity),
        })
      }
      setMembers(next)
    },
    [setMembers, username],
  )

  const cleanupAudio = useCallback(() => {
    for (const el of audioElsRef.current.values()) {
      el.remove()
    }
    audioElsRef.current.clear()
  }, [])

  const disconnectRoom = useCallback(async () => {
    opIdRef.current += 1
    const room = roomRef.current
    roomRef.current = null
    speakingIdsRef.current.clear()
    resetVoiceState()
    setMicMuted(false)
    setMicPublished(false)
    if (micRef.current) {
      room?.localParticipant.unpublishTrack(micRef.current)
      micRef.current.stop()
      micRef.current = null
    }
    if (room) {
      await room.disconnect()
    }
    cleanupAudio()
  }, [cleanupAudio, resetVoiceState])

  const run = useCallback(
    async (fn: () => Promise<void>) => {
      setBusy(true)
      try {
        await fn()
      } catch (e) {
        const message = e instanceof Error ? e.message : "Ошибка"
        if (message.includes("Received leave request while trying to (re)connect")) {
          setStatusLine("")
        } else {
          notifyError(message)
        }
        setPhase("idle")
      } finally {
        setBusy(false)
      }
    },
    [setPhase, setStatusLine],
  )

  const connectToVoice = useCallback(
    async (clientId: string) => {
      await disconnectRoom()
      const opId = ++opIdRef.current
      setPhase("connecting")
      setStatusLine("")
      const connectSession = await voiceChannelConnect(clientId, channelId)

      const room = new Room({ adaptiveStream: true, dynacast: true })
      roomRef.current = room
      const isCurrentOp = () => opIdRef.current === opId && roomRef.current === room

      room.on(RoomEvent.Disconnected, () => {
        if (!isCurrentOp()) return
        resetVoiceState()
        setMicMuted(false)
        setMicPublished(false)
        cleanupAudio()
      })
      room.on(RoomEvent.Reconnecting, () => {
        if (!isCurrentOp()) return
        setPhase("reconnecting")
      })
      room.on(RoomEvent.Reconnected, () => {
        if (!isCurrentOp()) return
        rebuildMembers(room)
        setPhase("connected")
      })
      room.on(RoomEvent.ParticipantConnected, () => {
        if (!isCurrentOp()) return
        rebuildMembers(room)
      })
      room.on(RoomEvent.ParticipantDisconnected, () => {
        if (!isCurrentOp()) return
        rebuildMembers(room)
      })
      room.on(RoomEvent.ActiveSpeakersChanged, (speakers) => {
        if (!isCurrentOp()) return
        speakingIdsRef.current = new Set(speakers.map((p) => p.identity))
        rebuildMembers(room)
      })
      room.on(
        RoomEvent.TrackSubscribed,
        (
          track: RemoteTrack,
          publication: RemoteTrackPublication,
          participant: RemoteParticipant,
        ) => {
          if (!isCurrentOp()) return
          if (track.kind !== Track.Kind.Audio) return
          const audio = document.createElement("audio")
          audio.autoplay = true
          track.attach(audio)
          const key = publication.trackSid ?? participant.identity
          audioElsRef.current.set(key, audio)
          document.body.appendChild(audio)
        },
      )
      room.on(
        RoomEvent.TrackUnsubscribed,
        (
          track: RemoteTrack,
          publication: RemoteTrackPublication,
          participant: RemoteParticipant,
        ) => {
          if (!isCurrentOp()) return
          if (track.kind !== Track.Kind.Audio) return
          const key = publication.trackSid ?? participant.identity
          const audio = audioElsRef.current.get(key)
          if (audio) {
            track.detach(audio)
            audio.remove()
            audioElsRef.current.delete(key)
          }
        },
      )

      await room.connect(connectSession.liveKitUrl, connectSession.token.trim())
      if (!isCurrentOp()) {
        await room.disconnect()
        return
      }
      assertMicrophoneApiAvailable()
      const mic = await createLocalAudioTrack({
        echoCancellation: true,
        noiseSuppression: true,
      })
      micRef.current = mic
      await room.localParticipant.publishTrack(mic)
      if (!isCurrentOp()) {
        mic.stop()
        await room.localParticipant.unpublishTrack(mic)
        await room.disconnect()
        return
      }

      setMicPublished(true)
      setSession(connectSession)
      setConnected(true)
      rebuildMembers(room)
      setPhase("connected")
      setMicMuted(false)
      setStatusLine("")
    },
    [
      channelId,
      cleanupAudio,
      disconnectRoom,
      rebuildMembers,
      resetVoiceState,
      setConnected,
      setPhase,
      setSession,
      setStatusLine,
    ],
  )

  const leaveVoice = useCallback(
    async (clientId: string) => {
      setPhase("disconnecting")
      await disconnectRoom()
      await voiceDisconnect(clientId)
      setConnected(false)
      setSession(null)
      setPhase("idle")
      setStatusLine("")
    },
    [disconnectRoom, setConnected, setPhase, setSession, setStatusLine],
  )

  const toggleMicMute = useCallback(async () => {
    const room = roomRef.current
    if (!room || !connected) return
    const nextMuted = !micMuted
    try {
      await room.localParticipant.setMicrophoneEnabled(!nextMuted)
      setMicMuted(nextMuted)
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Не удалось переключить микрофон")
    }
  }, [connected, micMuted])

  useEffect(() => {
    setMicApiOk(typeof navigator.mediaDevices?.getUserMedia === "function")
  }, [])

  useEffect(() => {
    return () => {
      void disconnectRoom()
    }
  }, [disconnectRoom])

  return {
    busy,
    micApiOk,
    micMuted,
    connected,
    members,
    phase,
    run,
    connectToVoice,
    leaveVoice,
    toggleMicMute,
    disconnectRoom,
    micReady: micPublished,
  }
}
