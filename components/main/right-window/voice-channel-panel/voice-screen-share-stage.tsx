"use client"

import { useCallback, useEffect, useRef, useState } from "react"
import type { LocalVideoTrack, RemoteTrack } from "livekit-client"
import { Expand, LayoutGrid, Shrink } from "lucide-react"
import { cn } from "@/lib/utils"

type ScreenVideoTrack = LocalVideoTrack | RemoteTrack

function AttachedScreenVideo({
  track,
  label,
  previewMuted,
  videoClassName,
  hideCaption,
}: {
  track: ScreenVideoTrack
  label: string
  previewMuted: boolean
  videoClassName?: string
  hideCaption?: boolean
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
      <div className="relative flex min-h-0 min-w-0 flex-1 overflow-hidden rounded-lg border border-black/30 bg-black">
        <video
          ref={ref}
          className={cn("h-full w-full object-contain", videoClassName)}
          playsInline
          muted={previewMuted}
          aria-label={label}
        />
      </div>
      {hideCaption ? null : (
        <p className="truncate text-center text-xs font-medium text-[#b5bac1]">{label}</p>
      )}
    </div>
  )
}

type VoiceScreenShareFocusedViewProps = {
  track: ScreenVideoTrack
  label: string
  previewMuted: boolean
  onExit: () => void
}

/** Просмотр демонстрации после клика по плитке участника: выход к сетке и полноэкранный режим. */
export function VoiceScreenShareFocusedView({
  track,
  label,
  previewMuted,
  onExit,
}: VoiceScreenShareFocusedViewProps) {
  const shellRef = useRef<HTMLDivElement>(null)
  const [browserFullscreen, setBrowserFullscreen] = useState(false)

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
      /* ignore */
    }
  }, [])

  const videoClass = browserFullscreen
    ? "h-full max-h-none min-h-0 w-full flex-1"
    : "max-h-[min(62vh,680px)] min-h-[32vh] w-full flex-1"

  const handleExit = useCallback(async () => {
    const el = shellRef.current
    if (el && document.fullscreenElement === el) {
      try {
        await document.exitFullscreen()
      } catch {
        /* ignore */
      }
    }
    onExit()
  }, [onExit])

  return (
    <div
      ref={shellRef}
      className={cn(
        "flex min-h-0 min-w-0 flex-1 flex-col gap-2 rounded-lg border border-black/30 bg-[#111214] p-2 sm:p-3",
        browserFullscreen && "h-full rounded-none border-0",
      )}
    >
      <div className="flex shrink-0 flex-wrap items-center gap-2 border-b border-white/10 pb-2">
        <span className="rounded bg-[#ed4245] px-2 py-0.5 text-[10px] font-bold uppercase tracking-wide text-white">
          В эфире
        </span>
        <span className="min-w-0 flex-1 truncate text-sm font-semibold text-[#dbdee1]">
          {label}
        </span>
        <div className="flex flex-wrap items-center gap-1.5 sm:gap-2">
          <button
            type="button"
            title="Вернуться к сетке"
            onClick={() => void handleExit()}
            className="inline-flex items-center gap-1 rounded-md bg-[#4e5058] px-2.5 py-1.5 text-xs font-medium text-white hover:bg-[#5d6169] sm:px-3"
          >
            <LayoutGrid className="size-3.5 shrink-0" aria-hidden />
            Выйти
          </button>
          <button
            type="button"
            title={
              browserFullscreen ? "Выйти из полного экрана" : "На весь экран"
            }
            onClick={() => void toggleBrowserFullscreen()}
            className="inline-flex items-center gap-1 rounded-md bg-[#23a559] px-2.5 py-1.5 text-xs font-medium text-white hover:bg-[#1e8f4d] sm:px-3"
          >
            {browserFullscreen ? (
              <Shrink className="size-3.5 shrink-0" aria-hidden />
            ) : (
              <Expand className="size-3.5 shrink-0" aria-hidden />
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
        />
      </div>
    </div>
  )
}
