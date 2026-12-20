"use client"

import type { CSSProperties } from "react"
import { cn } from "@/lib/utils"
import styles from "./VoiceVolumeSliderField.module.css"

type VoiceVolumeSliderFieldProps = {
  volume: number
  onChange: (volume: number) => void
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
    <div className={cn(styles["voice-volume-popup-content"], className)}>
      {showHeader ? (
        <div className={styles["voice-volume-popup-header"]}>
          <span className={styles["voice-volume-popup-header__title"]}>
            Громкость
          </span>
          <span className={styles["voice-volume-popup-header__volume-level"]}>
            {pct}%
          </span>
        </div>
      ) : null}
      <div className={styles["volume-track-wrapper"]}>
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
          className={cn(styles["volume-track"])}
          style={{ "--vol": volVar } as CSSProperties}
        />
      </div>
    </div>
  )
}
