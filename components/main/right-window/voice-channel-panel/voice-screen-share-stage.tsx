"use client"

import type { ReactNode } from "react"
import { useCallback, useEffect, useRef, useState } from "react"
import type { LocalVideoTrack, RemoteTrack } from "livekit-client"
import { Expand, LayoutGrid, Shrink, Volume2 } from "lucide-react"
import { cn } from "@/lib/utils"
import { VoiceVolumeSliderField } from "./voice-volume-slider-field"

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
    <div className="flex min-h-0 min-w-0 flex-1 flex-col gap-1.5">
      <div
        className="relative flex min-h-0 min-w-0 flex-1 rounded-lg border border-black/30 bg-black"
        onContextMenuCapture={(e) => e.preventDefault()}
      >
        <div className="absolute inset-0 overflow-hidden rounded-lg">
          <video
            ref={ref}
            className={cn("h-full w-full object-contain", videoClassName)}
            playsInline
            muted={previewMuted}
            aria-label={label}
            onContextMenu={(e) => e.preventDefault()}
          />
        </div>
        {videoOverlay}
      </div>
      {hideCaption ? null : (
        <p className="truncate text-center text-xs font-medium text-[#b5bac1]">{label}</p>
      )}
    </div>
  )
}

type VoiceStreamShareVolumeOverlayProps = {
  streamSharerParticipantId: string
  participantChannelVolumes: Record<string, number>
  setParticipantChannelVolume: (participantId: string, volume: number) => void
}

function VoiceStreamShareVolumeOverlay({
  streamSharerParticipantId,
  participantChannelVolumes,
  setParticipantChannelVolume,
}: VoiceStreamShareVolumeOverlayProps) {
  const streamVolumeAnchorRef = useRef<HTMLDivElement>(null)
  const [streamVolumeOpen, setStreamVolumeOpen] = useState(false)

  const streamVol = participantChannelVolumes[streamSharerParticipantId] ?? 1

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
      className="pointer-events-none absolute bottom-2 right-2 z-20 flex items-end justify-end sm:bottom-2.5 sm:right-2.5"
    >
      <div className="pointer-events-auto relative flex flex-col items-end">
        <div
          id="voice-stream-volume-panel"
          role="dialog"
          aria-label="Громкость стрима"
          aria-hidden={!streamVolumeOpen}
          inert={!streamVolumeOpen ? true : undefined}
          className={cn(
            "absolute bottom-full right-0 z-20 mb-2 w-[min(calc(100vw-2rem),240px)] max-w-[70vw]",
            "origin-bottom rounded-xl border border-white/15 bg-[#1e1f22]/85 p-3 shadow-lg backdrop-blur-md",
            "transition-[transform,opacity,visibility] duration-200 ease-out",
            streamVolumeOpen
              ? "visible pointer-events-auto translate-y-0 opacity-100"
              : "invisible pointer-events-none translate-y-2 opacity-0",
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
            onChange={(v) => setParticipantChannelVolume(streamSharerParticipantId, v)}
          />
        </div>
        <button
          type="button"
          title="Громкость стрима"
          aria-expanded={streamVolumeOpen}
          aria-controls="voice-stream-volume-panel"
          onClick={() => setStreamVolumeOpen((o) => !o)}
          className={cn(
            "rounded-full bg-black/40 p-1.5 text-white/55 outline-none backdrop-blur-sm transition sm:p-2",
            "hover:bg-black/55 hover:text-white/80",
            "focus-visible:ring-2 focus-visible:ring-white/25",
            streamVolumeOpen && "bg-black/55 text-[#23a559]/95",
          )}
        >
          <Volume2 className="size-4 sm:size-[18px]" aria-hidden />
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
  participantChannelVolumes: Record<string, number>
  setParticipantChannelVolume: (participantId: string, volume: number) => void
}

export function VoiceScreenShareFocusedView({
  track,
  label,
  previewMuted,
  onExit,
  streamSharerParticipantId,
  participantChannelVolumes,
  setParticipantChannelVolume,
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
    } catch {

    }
  }, [])

  const videoClass = browserFullscreen
    ? "h-full max-h-none min-h-0 w-full flex-1"
    : "max-h-[min(66vh,720px)] min-h-[34vh] w-full flex-1"

  const handleExit = useCallback(async () => {
    const el = shellRef.current
    if (el && document.fullscreenElement === el) {
      try {
        await document.exitFullscreen()
      } catch {

      }
    }
    onExit()
  }, [onExit])

  const showStreamVolume = Boolean(streamSharerParticipantId.trim())

  return (
    <div
      ref={shellRef}
      className={cn(
        "flex min-h-0 min-w-0 flex-1 flex-col gap-1.5 rounded-lg border border-black/30 bg-[#111214] p-1.5 sm:gap-2 sm:p-2",
        browserFullscreen && "h-full rounded-none border-0",
      )}
    >
      <div className="flex shrink-0 flex-wrap items-center gap-1.5 border-b border-white/10 pb-1.5 sm:gap-2 sm:pb-2">
        <span className="rounded bg-[#ed4245] px-1.5 py-0.5 text-[9px] font-bold uppercase tracking-wide text-white sm:text-[10px]">
          В эфире
        </span>
        <span className="min-w-0 flex-1 truncate text-xs font-semibold text-[#dbdee1] sm:text-sm">
          {label}
        </span>
        <div className="flex flex-wrap items-center gap-1 sm:gap-1.5">
          <button
            type="button"
            title="Вернуться к сетке"
            onClick={() => void handleExit()}
            className="inline-flex items-center gap-0.5 rounded-md bg-[#4e5058] px-2 py-1 text-[11px] font-medium text-white hover:bg-[#5d6169] sm:gap-1 sm:px-2.5 sm:py-1.5 sm:text-xs"
          >
            <LayoutGrid className="size-3 shrink-0 sm:size-3.5" aria-hidden />
            Выйти
          </button>
          <button
            type="button"
            title={
              browserFullscreen ? "Выйти из полного экрана" : "На весь экран"
            }
            onClick={() => void toggleBrowserFullscreen()}
            className="inline-flex items-center gap-0.5 rounded-md bg-[#23a559] px-2 py-1 text-[11px] font-medium text-white hover:bg-[#1e8f4d] sm:gap-1 sm:px-2.5 sm:py-1.5 sm:text-xs"
          >
            {browserFullscreen ? (
              <Shrink className="size-3 shrink-0 sm:size-3.5" aria-hidden />
            ) : (
              <Expand className="size-3 shrink-0 sm:size-3.5" aria-hidden />
            )}
            {browserFullscreen ? "Окно" : "На весь экран"}
          </button>
        </div>
      </div>
      <div className="flex min-h-0 flex-1 flex-col">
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
                participantChannelVolumes={participantChannelVolumes}
                setParticipantChannelVolume={setParticipantChannelVolume}
              />
            ) : null
          }
        />
      </div>
    </div>
  )
}
