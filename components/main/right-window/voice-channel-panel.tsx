"use client"

import { type ReactNode, useEffect, useRef, useState } from "react"
import {
  Room,
  RoomEvent,
  Track,
  createLocalAudioTrack,
  type LocalAudioTrack,
  type RemoteTrack,
  type RemoteTrackPublication,
  type RemoteParticipant,
} from "livekit-client"

import { Button } from "@/components/ui/button"
import {
  voiceChannelConnect,
  voiceDisconnect,
} from "@/lib/api/voice"
import { notifyError } from "@/lib/notify"
import { PhoneCall, PhoneOff, Volume2 } from "lucide-react"
import { useRealtimeClientStore } from "@/hooks/realtime/client-state"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useVoiceStore, type VoiceMember } from "@/hooks/voice/voice-state"

type VoiceChannelPanelProps = {
  className: string
  header: string
  channelId: string
  mobileBackAction?: ReactNode
}

function assertMicrophoneApiAvailable(): void {
  if (typeof navigator === "undefined") return
  if (typeof navigator.mediaDevices?.getUserMedia === "function") return
  if (typeof window !== "undefined" && !window.isSecureContext) {
    throw new Error(
      "Микрофон недоступен",
    )
  }
  throw new Error(
    "Микрофон недоступен",
  )
}

export default function VoiceChannelPanel({
  className,
  header,
  channelId,
  mobileBackAction,
}: VoiceChannelPanelProps) {
  const [busy, setBusy] = useState(false)
  const [micApiOk, setMicApiOk] = useState(true)
  const connected = useVoiceStore((s) => s.connected)
  const setConnected = useVoiceStore((s) => s.setConnected)
  const session = useVoiceStore((s) => s.session)
  const setSession = useVoiceStore((s) => s.setSession)
  const phase = useVoiceStore((s) => s.phase)
  const setPhase = useVoiceStore((s) => s.setPhase)
  const members = useVoiceStore((s) => s.members)
  const setMembers = useVoiceStore((s) => s.setMembers)
  const statusLine = useVoiceStore((s) => s.statusLine)
  const setStatusLine = useVoiceStore((s) => s.setStatusLine)
  const roomRef = useRef<Room | null>(null)
  const micRef = useRef<LocalAudioTrack | null>(null)
  const audioElsRef = useRef<Map<string, HTMLAudioElement>>(new Map())
  const speakingIdsRef = useRef<Set<string>>(new Set())
  const opIdRef = useRef(0)
  const resetVoiceState = useVoiceStore((s) => s.reset)
  const username = useAuthStore((s) => s.user?.username ?? "User")

  const run = async (fn: () => Promise<void>) => {
    setBusy(true)
    try {
      await fn()
    } catch (e) {
      const message = e instanceof Error ? e.message : "Ошибка"
      // LiveKit may throw this racey reconnect error when old room is being torn down.
      if (message.includes("Received leave request while trying to (re)connect")) {
        setStatusLine("Подключение прервано, попробуйте еще раз")
      } else {
        notifyError(message)
      }
      setPhase("idle")
    } finally {
      setBusy(false)
    }
  }
  const clientId = useRealtimeClientStore((s) => s.clientId)
  const initials = username.slice(0, 2).toUpperCase()
  const showConnectingDots = phase === "connecting" || phase === "reconnecting"
  const channelTitle = header.split("›").at(-1)?.trim() || "Голосовой канал"

  const toInitials = (name: string) => name.slice(0, 2).toUpperCase()

  const rebuildMembers = (room: Room) => {
    const next: VoiceMember[] = [
      {
        id: room.localParticipant.identity,
        name: username,
        isLocal: true,
        isSpeaking: speakingIdsRef.current.has(room.localParticipant.identity),
      },
    ]
    for (const participant of room.remoteParticipants.values()) {
      next.push({
        id: participant.identity,
        name: participant.identity,
        isLocal: false,
        isSpeaking: speakingIdsRef.current.has(participant.identity),
      })
    }
    setMembers(next)
  }

  const cleanupAudio = () => {
    for (const el of audioElsRef.current.values()) {
      el.remove()
    }
    audioElsRef.current.clear()
  }

  const disconnectRoom = async () => {
    opIdRef.current += 1
    const room = roomRef.current
    roomRef.current = null
    speakingIdsRef.current.clear()
    resetVoiceState()
    if (micRef.current) {
      room?.localParticipant.unpublishTrack(micRef.current)
      micRef.current.stop()
      micRef.current = null
    }
    if (room) {
      await room.disconnect()
    }
    cleanupAudio()
  }

  useEffect(() => {
    setMicApiOk(typeof navigator.mediaDevices?.getUserMedia === "function")
  }, [])

  useEffect(() => {
    return () => {
      void disconnectRoom()
    }
  }, [])

  return (
    <section className={className}>
      <div className="flex items-center gap-2 border-b border-border px-4 py-3 text-sm font-medium">
        {mobileBackAction}
        {header}
      </div>
      <div className="flex flex-1 items-center justify-center p-6">
        <div className="mx-auto flex w-full max-w-md flex-col items-center text-center">
          <div className="mb-4 relative">
            <div className="flex size-16 items-center justify-center rounded-full bg-muted text-muted-foreground font-semibold">
              {connected ? <Volume2 className="size-7" /> : initials}
            </div>
            {showConnectingDots ? (
              <div className="absolute -bottom-2 left-1/2 -translate-x-1/2">
                <span className="inline-flex items-center gap-1">
                  <span
                    className="size-1.5 rounded-full bg-muted-foreground/70 animate-bounce"
                    style={{ animationDelay: "0ms" }}
                  />
                  <span
                    className="size-1.5 rounded-full bg-muted-foreground/70 animate-bounce"
                    style={{ animationDelay: "120ms" }}
                  />
                  <span
                    className="size-1.5 rounded-full bg-muted-foreground/70 animate-bounce"
                    style={{ animationDelay: "240ms" }}
                  />
                </span>
              </div>
            ) : null}
          </div>
          <h2 className="text-xl font-semibold tracking-tight">
            {channelTitle}
          </h2>
          <p className="mt-2 text-sm text-muted-foreground">
            {phase === "connecting"
              ? "Подключаемся к голосовому каналу..."
              : phase === "reconnecting"
                ? "Восстанавливаем соединение..."
                : phase === "disconnecting"
                  ? "Отключаемся..."
                  : connected
                    ? "Вы в голосовом канале. Можно говорить."
                    : "Сейчас в голосовом чате никого нет"}
          </p>
          <div className="mt-5">
            {connected ? (
              <Button
                type="button"
                variant="outline"
                disabled={busy || !clientId}
                onClick={() =>
                  void run(async () => {
                    if (!clientId) throw new Error("Нет соединения с событиями.")
                    setPhase("disconnecting")
                    await disconnectRoom()
                    await voiceDisconnect(clientId)
                    setConnected(false)
                    setSession(null)
                    setPhase("idle")
                    setStatusLine("Отключено")
                  })
                }
              >
                <PhoneOff className="mr-2 size-4" />
                {busy ? "Отключение..." : "Покинуть голосовой канал"}
              </Button>
            ) : (
              <Button
                type="button"
                disabled={busy || !clientId || !micApiOk}
                onClick={() =>
                  void run(async () => {
                    if (!clientId) throw new Error("Нет соединения с событиями.")
                    await disconnectRoom()
                    const opId = ++opIdRef.current
                    setPhase("connecting")
                    setStatusLine("Подключение...")
                    const connectSession = await voiceChannelConnect(clientId, channelId)

                    const room = new Room({ adaptiveStream: true, dynacast: true })
                    roomRef.current = room
                    const isCurrentOp = () =>
                      opIdRef.current === opId && roomRef.current === room

                    room.on(RoomEvent.Disconnected, () => {
                      if (!isCurrentOp()) return
                      resetVoiceState()
                      setStatusLine("Отключено")
                      cleanupAudio()
                    })
                    room.on(RoomEvent.Reconnecting, () => {
                      if (!isCurrentOp()) return
                      setPhase("reconnecting")
                      setStatusLine("Переподключение...")
                    })
                    room.on(RoomEvent.Reconnected, () => {
                      if (!isCurrentOp()) return
                      rebuildMembers(room)
                      setPhase("connected")
                      setStatusLine("Переподключено")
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

                    setSession(connectSession)
                    setConnected(true)
                    rebuildMembers(room)
                    setPhase("connected")
                    setStatusLine(`Подключено: ${room.localParticipant.identity}`)
                  })
                }
              >
                <PhoneCall className="mr-2 size-4" />
                {busy ? "Подключение..." : "Присоединиться к голосовому каналу"}
              </Button>
            )}
          </div>
          {!micApiOk ? (
            <p className="mt-3 max-w-sm text-xs text-amber-600 dark:text-amber-500">
              Ошибка доступа к микрофону
            </p>
          ) : null}
          {session ? (
            <div className="mt-4 w-full rounded-md border border-border bg-muted/20 p-3 text-left text-xs text-muted-foreground">
              <p className="truncate">LiveKit: {session.liveKitUrl}</p>
            </div>
          ) : null}
          {connected ? (
            <div className="mt-4 grid w-full grid-cols-2 gap-2">
              {members.map((member) => (
                <div
                  key={member.id}
                  className="rounded-md border border-border bg-muted/20 p-3 text-left"
                >
                  <div className="flex items-center gap-2">
                    <div className="relative">
                      <div
                        className={`flex size-9 items-center justify-center rounded-full text-xs font-semibold ${
                          member.isSpeaking
                            ? "bg-emerald-500/20 text-emerald-600 dark:text-emerald-400"
                            : "bg-muted text-muted-foreground"
                        }`}
                      >
                        {toInitials(member.name)}
                      </div>
                      {member.isLocal && showConnectingDots ? (
                        <div className="absolute -bottom-1 left-1/2 -translate-x-1/2">
                          <span className="inline-flex items-center gap-1">
                            <span
                              className="size-1 rounded-full bg-muted-foreground/70 animate-bounce"
                              style={{ animationDelay: "0ms" }}
                            />
                            <span
                              className="size-1 rounded-full bg-muted-foreground/70 animate-bounce"
                              style={{ animationDelay: "120ms" }}
                            />
                            <span
                              className="size-1 rounded-full bg-muted-foreground/70 animate-bounce"
                              style={{ animationDelay: "240ms" }}
                            />
                          </span>
                        </div>
                      ) : null}
                    </div>
                    <div className="min-w-0">
                      <p className="truncate text-xs font-medium">
                        {member.isLocal ? `${member.name} (вы)` : member.name}
                      </p>
                      <p className="text-[10px] text-muted-foreground">
                        {member.isSpeaking ? "Говорит" : "Слушает"}
                      </p>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          ) : null}
          {statusLine ? (
            <p className="mt-3 text-xs text-muted-foreground">{statusLine}</p>
          ) : null}
        </div>
      </div>
    </section>
  )
}
