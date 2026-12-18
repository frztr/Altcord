"use client"

import type { ReactNode } from "react"
import { useCallback, useEffect, useRef, useState } from "react"
import type { LocalVideoTrack, RemoteTrack } from "livekit-client"
import { Expand, LayoutGrid, Shrink, Volume2 } from "lucide-react"
import { cn } from "@/lib/utils"
import { VoiceVolumeSliderField } from "../VoiceVolumeSliderField/VoiceVolumeSliderField"
import styles from "./VoiceScreenShareStage.module.css"

type ScreenVideoTrack = LocalVideoTrack | RemoteTrack

function AttachedScreenVideo({
  track,
  label,
  previewMuted,
  videoClassName,
  hideCaption,
  videoOverlay,
}: {
  track: ScreenVideoTrack
  label: string
  previewMuted: boolean
  videoClassName?: string
  hideCaption?: boolean
  videoOverlay?: ReactNode
}) {
  const ref = useRef<HTMLVideoElement>(null)

  useEffect(() => {
    const el = ref.current
    if (!el) return
    track.attach(el)
    return () => {
      track.detach(el)
    }
  }, [track])

  return (
    <div className={styles.videoRoot}>
      <div
        className={styles.videoFrame}
        onContextMenuCapture={(e) => e.preventDefault()}
      >
        <div className={styles.videoInner}>
          <video
            ref={ref}
            className={cn(styles.video, videoClassName)}
            playsInline
            muted={previewMuted}
            aria-label={label}
            onContextMenu={(e) => e.preventDefault()}
          />
        </div>
        {videoOverlay}
      </div>
      {hideCaption ? null : <p className={styles.caption}>{label}</p>}
    </div>
  )
}

type VoiceStreamShareVolumeOverlayProps = {
  streamSharerParticipantId: string
  screenShareChannelVolumes: Record<string, number>
  setScreenShareChannelVolume: (participantId: string, volume: number) => void
}

function VoiceStreamShareVolumeOverlay({
  streamSharerParticipantId,
  screenShareChannelVolumes,
  setScreenShareChannelVolume,
}: VoiceStreamShareVolumeOverlayProps) {
  const streamVolumeAnchorRef = useRef<HTMLDivElement>(null)
  const [streamVolumeOpen, setStreamVolumeOpen] = useState(false)

  const streamVol = screenShareChannelVolumes[streamSharerParticipantId] ?? 1

  useEffect(() => {
    if (!streamVolumeOpen) return
    const onPointerDown = (e: PointerEvent) => {
      const root = streamVolumeAnchorRef.current
      if (root?.contains(e.target as Node)) return
      setStreamVolumeOpen(false)
    }
    const onKey = (e: KeyboardEvent) => {
      if (e.key === "Escape") setStreamVolumeOpen(false)
    }
    document.addEventListener("pointerdown", onPointerDown, true)
    document.addEventListener("keydown", onKey)
    return () => {
      document.removeEventListener("pointerdown", onPointerDown, true)
      document.removeEventListener("keydown", onKey)
    }
  }, [streamVolumeOpen])

  return (
    <div ref={streamVolumeAnchorRef} className={styles.volumeAnchor}>
      <div className={styles.volumeInner}>
        <div
          id="voice-stream-volume-panel"
          role="dialog"
          aria-label="Громкость стрима"
          aria-hidden={!streamVolumeOpen}
          inert={!streamVolumeOpen ? true : undefined}
          className={cn(
            styles.volumePanel,
            streamVolumeOpen ? styles.volumePanelOpen : styles.volumePanelClosed
          )}
          onKeyDownCapture={(e) => {
            if (e.key !== "Escape") return
            e.stopPropagation()
            setStreamVolumeOpen(false)
          }}
          onPointerDown={(e) => e.stopPropagation()}
        >
          <VoiceVolumeSliderField
            volume={streamVol}
            onChange={(v) =>
              setScreenShareChannelVolume(streamSharerParticipantId, v)
            }
          />
        </div>
        <button
          type="button"
          title="Громкость стрима"
          aria-expanded={streamVolumeOpen}
          aria-controls="voice-stream-volume-panel"
          onClick={() => setStreamVolumeOpen((o) => !o)}
          className={cn(
            styles.volumeButton,
            streamVolumeOpen && styles.volumeButtonOpen
          )}
        >
          <Volume2 className={styles.volumeButtonIcon} aria-hidden />
        </button>
      </div>
    </div>
  )
}

type VoiceScreenShareFocusedViewProps = {
  track: ScreenVideoTrack
  label: string
  previewMuted: boolean
  onExit: () => void
  streamSharerParticipantId: string
  screenShareChannelVolumes: Record<string, number>
  setScreenShareChannelVolume: (participantId: string, volume: number) => void
}

export function VoiceScreenShareFocusedView({
  track,
  label,
  previewMuted,
  onExit,
  streamSharerParticipantId,
  screenShareChannelVolumes,
  setScreenShareChannelVolume,
}: VoiceScreenShareFocusedViewProps) {
  const shellRef = useRef<HTMLDivElement>(null)
  const [browserFullscreen, setBrowserFullscreen] = useState(false)

  const streamVolumeRemountKey = `${streamSharerParticipantId}:${track.sid}`

  const syncFs = useCallback(() => {
    const el = shellRef.current
    setBrowserFullscreen(Boolean(el && document.fullscreenElement === el))
  }, [])

  useEffect(() => {
    document.addEventListener("fullscreenchange", syncFs)
    return () => document.removeEventListener("fullscreenchange", syncFs)
  }, [syncFs])

  const toggleBrowserFullscreen = useCallback(async () => {
    const el = shellRef.current
    if (!el) return
    try {
      if (document.fullscreenElement === el) {
        await document.exitFullscreen()
      } else {
        await el.requestFullscreen()
      }
    } catch {}
  }, [])

  const videoClass = browserFullscreen
    ? styles.videoFullscreen
    : styles.videoWindowed

  const handleExit = useCallback(async () => {
    const el = shellRef.current
    if (el && document.fullscreenElement === el) {
      try {
        await document.exitFullscreen()
      } catch {}
    }
    onExit()
  }, [onExit])

  const showStreamVolume = Boolean(streamSharerParticipantId.trim())

  return (
    <div
      ref={shellRef}
      className={cn(styles.shell, browserFullscreen && styles.shellFullscreen)}
    >
      <div className={styles.header}>
        <span className={styles.liveBadge}>В эфире</span>
        <span className={styles.headerLabel}>{label}</span>
        <div className={styles.headerActions}>
          <button
            type="button"
            title="Вернуться к сетке"
            onClick={() => void handleExit()}
            className={styles.exitButton}
          >
            <LayoutGrid className={styles.headerIcon} aria-hidden />
            Выйти
          </button>
          <button
            type="button"
            title={
              browserFullscreen ? "Выйти из полного экрана" : "На весь экран"
            }
            onClick={() => void toggleBrowserFullscreen()}
            className={styles.fullscreenButton}
          >
            {browserFullscreen ? (
              <Shrink className={styles.headerIcon} aria-hidden />
            ) : (
              <Expand className={styles.headerIcon} aria-hidden />
            )}
            {browserFullscreen ? "Окно" : "На весь экран"}
          </button>
        </div>
      </div>
      <div className={styles.body}>
        <AttachedScreenVideo
          track={track}
          label={label}
          previewMuted={previewMuted}
          hideCaption
          videoClassName={videoClass}
          videoOverlay={
            showStreamVolume ? (
              <VoiceStreamShareVolumeOverlay
                key={streamVolumeRemountKey}
                streamSharerParticipantId={streamSharerParticipantId}
                screenShareChannelVolumes={screenShareChannelVolumes}
                setScreenShareChannelVolume={setScreenShareChannelVolume}
              />
            ) : null
          }
        />
      </div>
    </div>
  )
}
