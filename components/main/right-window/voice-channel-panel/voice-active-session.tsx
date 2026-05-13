"use client"

import { useCallback, useEffect, useMemo, useState } from "react"
import type { LocalVideoTrack } from "livekit-client"

import type { VoiceMember } from "@/hooks/voice/voice-state"
import type { RemoteScreenShareVideo } from "@/hooks/voice/use-voice-room-session"
import { cn } from "@/lib/utils"
import { VoiceParticipantTile } from "./voice-participant-tile"
import { VoiceCallControls } from "./voice-call-controls"
import { VOICE_STRIP_TILE_CELL } from "./constants"
import { voiceParticipantGridDims } from "./voice-participant-grid-layout"
import { VoiceScreenShareFocusedView } from "./voice-screen-share-stage"
import { VoiceStreamWatchTile } from "./voice-stream-watch-tile"

type ScreenFocusTarget = null | "local" | string

type VoiceActiveSessionProps = {
  phaseLabel: string | null
  members: VoiceMember[]
  showConnectingDots: boolean
  micMuted: boolean
  deafened: boolean
  busy: boolean
  clientId: string | null
  micReady: boolean
  localScreenSharing: boolean
  localScreenVideoTrack: LocalVideoTrack | null
  remoteScreenVideos: RemoteScreenShareVideo[]
  localScreenShareLabel: string
  toInitials: (name: string) => string
  onToggleMute: () => void
  onToggleDeafen: () => void
  onToggleScreenShare: () => void
  setScreenShareWatchTarget: (id: string | null) => void
  onLeave: () => void
  participantChannelVolumes: Record<string, number>
  setParticipantChannelVolume: (participantId: string, volume: number) => void
  screenShareChannelVolumes: Record<string, number>
  setScreenShareChannelVolume: (participantId: string, volume: number) => void
}

function screenShareFocusTarget(member: VoiceMember): "local" | string {
  return member.isLocal ? "local" : member.id
}

export function VoiceActiveSession({
  phaseLabel,
  members,
  showConnectingDots,
  micMuted,
  deafened,
  busy,
  clientId,
  micReady,
  localScreenSharing,
  localScreenVideoTrack,
  remoteScreenVideos,
  localScreenShareLabel,
  toInitials,
  onToggleMute,
  onToggleDeafen,
  onToggleScreenShare,
  setScreenShareWatchTarget,
  onLeave,
  participantChannelVolumes,
  setParticipantChannelVolume,
  screenShareChannelVolumes,
  setScreenShareChannelVolume,
}: VoiceActiveSessionProps) {
  const [screenFocus, setScreenFocus] = useState<ScreenFocusTarget>(null)

  useEffect(() => {
    return () => {
      setScreenShareWatchTarget(null)
    }
  }, [setScreenShareWatchTarget])

  const sharers = useMemo(
    () => members.filter((m) => m.screenSharing),
    [members],
  )
  const totalCells = members.length + sharers.length
  const { cols } = voiceParticipantGridDims(totalCells)
  const dense = totalCells > 4

  const gridMax =
    totalCells <= 2
      ? "max-w-md sm:max-w-lg"
      : totalCells <= 4
        ? "max-w-xl sm:max-w-2xl"
        : "max-w-3xl sm:max-w-4xl"

  const focusedSpec = useMemo(() => {
    if (!screenFocus) return null
    if (screenFocus === "local" && localScreenVideoTrack) {
      return {
        track: localScreenVideoTrack,
        label: localScreenShareLabel,
        previewMuted: true as const,
      }
    }
    const r = remoteScreenVideos.find((x) => x.participantId === screenFocus)
    if (!r) return null
    return {
      track: r.track,
      label: r.participantName,
      previewMuted: false as const,
    }
  }, [
    screenFocus,
    localScreenVideoTrack,
    localScreenShareLabel,
    remoteScreenVideos,
  ])

  const exitScreenFocus = useCallback(() => {
    setScreenShareWatchTarget(null)
    setScreenFocus(null)
  }, [setScreenShareWatchTarget])

  const showFocusShell = screenFocus !== null

  const streamSharerParticipantId = useMemo(() => {
    if (!screenFocus) return ""
    if (screenFocus === "local") return members.find((m) => m.isLocal)?.id ?? ""
    return screenFocus
  }, [screenFocus, members])

  useEffect(() => {
    if (!screenFocus) return
    let shouldExit = false
    if (screenFocus === "local") {
      if (!localScreenVideoTrack) shouldExit = true
    } else {
      const remoteSharer = members.find((m) => m.id === screenFocus && !m.isLocal)
      if (!remoteSharer?.screenSharing) shouldExit = true
    }
    if (!shouldExit) return
    queueMicrotask(() => {
      exitScreenFocus()
    })
  }, [screenFocus, members, localScreenVideoTrack, exitScreenFocus])

  useEffect(() => {
    if (!showFocusShell) return
    const onKey = (e: KeyboardEvent) => {
      if (e.key !== "Escape") return
      if (document.fullscreenElement) return
      e.preventDefault()
      exitScreenFocus()
    }
    window.addEventListener("keydown", onKey)
    return () => window.removeEventListener("keydown", onKey)
  }, [showFocusShell, exitScreenFocus])

  const openShareForMember = useCallback(
    (member: VoiceMember) => {
      if (!member.screenSharing) return
      const target = screenShareFocusTarget(member)
      setScreenShareWatchTarget(target)
      setScreenFocus(target)
    },
    [setScreenShareWatchTarget],
  )

  return (
    <>
      <div className="flex min-h-0 flex-1 flex-col gap-2 p-2">
        {phaseLabel ? (
          <div className="shrink-0 rounded-lg bg-[#3f4248] px-3 py-2 text-center text-xs text-[#b5bac1]">
            {phaseLabel}
          </div>
        ) : null}
        {showFocusShell ? (
          <div className="flex min-h-0 min-w-0 flex-1 flex-col gap-2 overflow-hidden">
            {focusedSpec ? (
              <>
                <VoiceScreenShareFocusedView
                  track={focusedSpec.track}
                  label={focusedSpec.label}
                  previewMuted={focusedSpec.previewMuted}
                  onExit={exitScreenFocus}
                  streamSharerParticipantId={streamSharerParticipantId}
                  screenShareChannelVolumes={screenShareChannelVolumes}
                  setScreenShareChannelVolume={setScreenShareChannelVolume}
                />
                <div className="shrink-0 border-t border-black/15 px-2 pt-2 pb-1">
                  <div className="flex max-w-full justify-center gap-2 overflow-x-auto overflow-y-hidden pb-1">
                    {members.map((member, index) => (
                      <div key={member.id} className={VOICE_STRIP_TILE_CELL}>
                        <VoiceParticipantTile
                          member={member}
                          index={index}
                          dense
                          showConnectingDots={showConnectingDots}
                          toInitials={toInitials}
                          participantChannelVolumes={participantChannelVolumes}
                          setParticipantChannelVolume={setParticipantChannelVolume}
                        />
                      </div>
                    ))}
                    {sharers.map((member, i) => {
                      const index = members.length + i
                      const label = member.isLocal
                        ? `${member.name} (вы)`
                        : member.name
                      return (
                        <div key={`strip-stream-${member.id}`} className={VOICE_STRIP_TILE_CELL}>
                          <VoiceStreamWatchTile
                            sharerParticipantId={member.id}
                            sharerLabel={label}
                            index={index}
                            dense
                            onWatch={() => openShareForMember(member)}
                            screenShareChannelVolumes={screenShareChannelVolumes}
                            setScreenShareChannelVolume={setScreenShareChannelVolume}
                          />
                        </div>
                      )
                    })}
                  </div>
                </div>
              </>
            ) : (
              <div className="flex min-h-0 flex-1 flex-col items-center justify-center gap-4 rounded-lg border border-black/25 bg-[#202225] px-6 py-10">
                <p className="text-center text-sm text-[#b5bac1]">
                  Подключение к стриму…
                </p>
                <button
                  type="button"
                  onClick={() => exitScreenFocus()}
                  className="rounded-md bg-[#4e5058] px-4 py-2 text-sm font-medium text-white hover:bg-[#5d6169]"
                >
                  Выйти
                </button>
              </div>
            )}
          </div>
        ) : (
          <div className="flex min-h-0 min-w-0 flex-1 items-center justify-center overflow-auto p-3">
            <div
              className={cn(
                "mx-auto grid w-full min-w-0 justify-items-stretch gap-2 sm:gap-3",
                gridMax,
              )}
              style={{
                gridTemplateColumns: `repeat(${cols}, minmax(0, 1fr))`,
              }}
            >
              {members.map((member, index) => (
                <div key={member.id} className="min-h-0 flex h-full min-w-0">
                  <VoiceParticipantTile
                    member={member}
                    index={index}
                    dense={dense}
                    showConnectingDots={showConnectingDots}
                    toInitials={toInitials}
                    participantChannelVolumes={participantChannelVolumes}
                    setParticipantChannelVolume={setParticipantChannelVolume}
                  />
                </div>
              ))}
              {sharers.map((member, i) => {
                const index = members.length + i
                const label = member.isLocal
                  ? `${member.name} (вы)`
                  : member.name
                return (
                  <div key={`stream-${member.id}`} className="min-h-0 flex h-full min-w-0">
                    <VoiceStreamWatchTile
                      sharerParticipantId={member.id}
                      sharerLabel={label}
                      index={index}
                      dense={dense}
                      onWatch={() => openShareForMember(member)}
                      screenShareChannelVolumes={screenShareChannelVolumes}
                      setScreenShareChannelVolume={setScreenShareChannelVolume}
                    />
                  </div>
                )
              })}
            </div>
          </div>
        )}
      </div>
      <VoiceCallControls
        busy={busy}
        clientId={clientId}
        micMuted={micMuted}
        deafened={deafened}
        micReady={micReady}
        screenSharing={localScreenSharing}
        compact={showFocusShell}
        onToggleMute={onToggleMute}
        onToggleDeafen={onToggleDeafen}
        onToggleScreenShare={onToggleScreenShare}
        onLeave={onLeave}
      />
    </>
  )
}
