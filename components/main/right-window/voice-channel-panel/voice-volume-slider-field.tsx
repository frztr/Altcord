"use client"

import type { CSSProperties } from "react"
import { cn } from "@/lib/utils"

type VoiceVolumeSliderFieldProps = {
  /** 0…1 */
  volume: number
  onChange: (volume: number) => void
  /** Строка «Громкость» и бейдж с % */
  showHeader?: boolean
  className?: string
}

export function VoiceVolumeSliderField({
  volume,
  onChange,
  showHeader = true,
  className,
}: VoiceVolumeSliderFieldProps) {
  const pct = Math.round(volume * 100)
  const volVar = `${pct}%` as const

  return (
    <div className={cn("w-full", className)}>
      {showHeader ? (
        <div className="mb-2 flex items-center justify-between gap-2">
          <span className="text-xs font-medium text-[#b5bac1]">Громкость</span>
          <span className="rounded-md bg-[#1e1f22] px-2 py-0.5 text-xs font-semibold tabular-nums text-[#23a559]">
            {pct}%
          </span>
        </div>
      ) : null}
      <div className="px-0.5 pt-1 pb-0.5">
        <input
          type="range"
          min={0}
          max={100}
          step={1}
          value={pct}
          onChange={(e) => onChange(Number(e.target.value) / 100)}
          aria-valuemin={0}
          aria-valuemax={100}
          aria-valuenow={pct}
          className={cn(
            "voice-participant-volume-range w-full cursor-pointer appearance-none outline-none",
            "focus-visible:ring-2 focus-visible:ring-[#23a559]/50 focus-visible:ring-offset-2 focus-visible:ring-offset-[#2b2d31]",
          )}
          style={{ "--vol": volVar } as CSSProperties}
        />
      </div>
    </div>
  )
}
