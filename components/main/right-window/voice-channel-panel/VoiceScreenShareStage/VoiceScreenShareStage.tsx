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
    <div className={styles["screen-share-wrapper"]}>
      <div
        className={styles["screen-share-video-frame"]}
        onContextMenuCapture={(e) => e.preventDefault()}
      >
        <div className={styles["screen-share-stream-wrapper"]}>
          <video
            ref={ref}
            className={cn(styles["screen-share-stream"], videoClassName)}
            playsInline
            muted={previewMuted}
            aria-label={label}
            onContextMenu={(e) => e.preventDefault()}
          />
        </div>
        {videoOverlay}
      </div>
      {hideCaption ? null : (
        <p className={styles["screen-share__source"]}>{label}</p>
      )}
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
    <div
      ref={streamVolumeAnchorRef}
      className={styles["screen-share-volume-button-wrapper"]}
    >
      <div className={styles["screen-share-volume-button-container"]}>
        <div
          id="voice-stream-volume-panel"
          role="dialog"
          aria-label="Громкость стрима"
          aria-hidden={!streamVolumeOpen}
          inert={!streamVolumeOpen ? true : undefined}
          className={cn(
            styles["screen-share-volume-panel"],
            streamVolumeOpen
              ? styles["screen-share-volume-panel--open"]
              : styles["screen-share-volume-panel--closed"]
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
            styles["volume-button"],
            streamVolumeOpen && styles["volume-button--open"]
          )}
        >
          <Volume2 className={styles["volume-button__icon"]} aria-hidden />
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

  const videoClassName = browserFullscreen
    ? styles["screen-share-fullscreen"]
    : styles["screen-share--windowed"]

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
      className={cn(
        styles["screen-share-window"],
        browserFullscreen && styles["screen-share-window--fullscreen"]
      )}
    >
      <div className={styles["screen-share-window-header"]}>
        <span className={styles["screen-share-window__live-badge"]}>
          В эфире
        </span>
        <span className={styles["screen-share-window-header__title"]}>
          {label}
        </span>
        <div className={styles["screen-share-window-controls"]}>
          <button
            type="button"
            title="Вернуться к сетке"
            onClick={() => void handleExit()}
            className={styles["screen-share-close-button"]}
          >
            <LayoutGrid
              className={styles["screen-share-control-button__icon"]}
              aria-hidden
            />
            Выйти
          </button>
          <button
            type="button"
            title={
              browserFullscreen ? "Выйти из полного экрана" : "На весь экран"
            }
            onClick={() => void toggleBrowserFullscreen()}
            className={styles["screen-share-fullscreen-button"]}
          >
            {browserFullscreen ? (
              <Shrink
                className={styles["screen-share-control-button__icon"]}
                aria-hidden
              />
            ) : (
              <Expand
                className={styles["screen-share-control-button__icon"]}
                aria-hidden
              />
            )}
            {browserFullscreen ? "Окно" : "На весь экран"}
          </button>
        </div>
      </div>
      <div className={styles["screen-share-window__content"]}>
        <AttachedScreenVideo
          track={track}
          label={label}
          previewMuted={previewMuted}
          hideCaption
          videoClassName={videoClassName}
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
