"use client"

import { createPortal } from "react-dom"
import { useEffect, useRef } from "react"
import { cn } from "@/lib/utils"
import { VoiceVolumeSliderField } from "../VoiceVolumeSliderField/VoiceVolumeSliderField"
import styles from "./VoiceParticipantChannelVolumePopover.module.css"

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
      className={cn(styles["voice-client-volume-panel"])}
      style={{
        left: Math.min(
          anchorX,
          typeof window !== "undefined" ? window.innerWidth - 240 : anchorX
        ),
        top: Math.min(
          anchorY,
          typeof window !== "undefined" ? window.innerHeight - 130 : anchorY
        ),
      }}
      onPointerDown={(e) => e.stopPropagation()}
    >
      <p className={styles["voice-client-volume-panel__username"]}>
        {participantName}
      </p>
      <VoiceVolumeSliderField volume={volume} onChange={onVolumeChange} />
    </div>,
    document.body
  )
}
