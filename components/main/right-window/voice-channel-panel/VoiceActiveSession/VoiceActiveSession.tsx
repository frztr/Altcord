"use client"

import { useCallback, useEffect, useMemo, useState } from "react"
import type { LocalVideoTrack } from "livekit-client"

import type { VoiceMember } from "@/hooks/voice/voice-state"
import type { RemoteScreenShareVideo } from "@/hooks/voice/use-voice-room-session"
import { cn } from "@/lib/utils"
import { VoiceParticipantTile } from "../VoiceParticipantTile/VoiceParticipantTile"
import { VoiceCallControls } from "../VoiceCallControls/VoiceCallControls"
import { VOICE_STRIP_TILE_CELL } from "../constants"
import { voiceParticipantGridDims } from "../voice-participant-grid-layout"
import { VoiceScreenShareFocusedView } from "../VoiceScreenShareStage/VoiceScreenShareStage"
import { VoiceStreamWatchTile } from "../VoiceStreamWatchTile/VoiceStreamWatchTile"
import styles from "./VoiceActiveSession.module.css"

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
    [members]
  )
  const totalCells = members.length + sharers.length
  const { cols } = voiceParticipantGridDims(totalCells)
  const dense = totalCells > 4

  const gridMax =
    totalCells <= 2
      ? styles.gridMaxSm
      : totalCells <= 4
        ? styles.gridMaxMd
        : styles.gridMaxLg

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
      const remoteSharer = members.find(
        (m) => m.id === screenFocus && !m.isLocal
      )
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
    [setScreenShareWatchTarget]
  )

  return (
    <>
      <div className={styles.root}>
        {phaseLabel ? (
          <div className={styles.phaseLabel}>{phaseLabel}</div>
        ) : null}
        {showFocusShell ? (
          <div className={styles.focusShell}>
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
                <div className={styles.stripWrap}>
                  <div className={styles.strip}>
                    {members.map((member, index) => (
                      <div key={member.id} className={VOICE_STRIP_TILE_CELL}>
                        <VoiceParticipantTile
                          member={member}
                          index={index}
                          dense
                          showConnectingDots={showConnectingDots}
                          toInitials={toInitials}
                          participantChannelVolumes={participantChannelVolumes}
                          setParticipantChannelVolume={
                            setParticipantChannelVolume
                          }
                        />
                      </div>
                    ))}
                    {sharers.map((member, i) => {
                      const index = members.length + i
                      const label = member.isLocal
                        ? `${member.name} (вы)`
                        : member.name
                      return (
                        <div
                          key={`strip-stream-${member.id}`}
                          className={VOICE_STRIP_TILE_CELL}
                        >
                          <VoiceStreamWatchTile
                            sharerParticipantId={member.id}
                            sharerLabel={label}
                            index={index}
                            dense
                            onWatch={() => openShareForMember(member)}
                            screenShareChannelVolumes={
                              screenShareChannelVolumes
                            }
                            setScreenShareChannelVolume={
                              setScreenShareChannelVolume
                            }
                          />
                        </div>
                      )
                    })}
                  </div>
                </div>
              </>
            ) : (
              <div className={styles.connecting}>
                <p className={styles.connectingText}>Подключение к стриму…</p>
                <button
                  type="button"
                  onClick={() => exitScreenFocus()}
                  className={styles.exitButton}
                >
                  Выйти
                </button>
              </div>
            )}
          </div>
        ) : (
          <div className={styles.gridWrap}>
            <div
              className={cn(styles.grid, gridMax)}
              style={{
                gridTemplateColumns: `repeat(${cols}, minmax(0, 1fr))`,
              }}
            >
              {members.map((member, index) => (
                <div key={member.id} className={styles.cell}>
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
                  <div key={`stream-${member.id}`} className={styles.cell}>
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
