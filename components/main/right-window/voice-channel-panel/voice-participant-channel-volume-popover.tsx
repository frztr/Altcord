"use client"

import { createPortal } from "react-dom"
import { useEffect, useRef } from "react"
import { cn } from "@/lib/utils"
import { VoiceVolumeSliderField } from "./voice-volume-slider-field"

type VoiceParticipantChannelVolumePopoverProps = {
  open: boolean
  anchorX: number
  anchorY: number
  participantName: string
  volume: number
  onVolumeChange: (volume: number) => void
  onClose: () => void
}

export function VoiceParticipantChannelVolumePopover({
  open,
  anchorX,
  anchorY,
  participantName,
  volume,
  onVolumeChange,
  onClose,
}: VoiceParticipantChannelVolumePopoverProps) {
  const panelRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    if (!open) return
    const onPointerDown = (e: PointerEvent) => {
      if (panelRef.current?.contains(e.target as Node)) return
      onClose()
    }
    const onKey = (e: KeyboardEvent) => {
      if (e.key === "Escape") onClose()
    }
    document.addEventListener("pointerdown", onPointerDown, true)
    document.addEventListener("keydown", onKey)
    return () => {
      document.removeEventListener("pointerdown", onPointerDown, true)
      document.removeEventListener("keydown", onKey)
    }
  }, [open, onClose])

  if (!open) return null

  return createPortal(
    <div
      ref={panelRef}
      role="dialog"
      aria-label={`Громкость: ${participantName}`}
      className={cn(
        "fixed z-[300] min-w-[220px] max-w-[min(92vw,280px)] rounded-xl border border-white/10",
        "bg-[#2b2d31] p-3.5 text-[#dbdee1] shadow-[0_16px_48px_rgba(0,0,0,0.55)]",
      )}
      style={{
        left: Math.min(anchorX, typeof window !== "undefined" ? window.innerWidth - 240 : anchorX),
        top: Math.min(anchorY, typeof window !== "undefined" ? window.innerHeight - 130 : anchorY),
      }}
      onPointerDown={(e) => e.stopPropagation()}
    >
      <p className="mb-3 truncate text-sm font-semibold text-white">{participantName}</p>
      <VoiceVolumeSliderField volume={volume} onChange={onVolumeChange} />
    </div>,
    document.body,
  )
}
