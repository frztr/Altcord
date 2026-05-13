import { Eye } from "lucide-react"
import { cn } from "@/lib/utils"
import { VOICE_TILE_BACKGROUNDS } from "./constants"

type VoiceStreamWatchTileProps = {
  sharerLabel: string
  index: number
  dense?: boolean
  onWatch: () => void
}

export function VoiceStreamWatchTile({
  sharerLabel,
  index,
  dense = false,
  onWatch,
}: VoiceStreamWatchTileProps) {
  return (
    <button
      type="button"
      title={`Смотреть стрим: ${sharerLabel}`}
      onClick={() => onWatch()}
      className={cn(
        "flex w-full min-w-0 max-w-full shrink-0 flex-col items-center justify-center rounded-xl border border-black/25 text-left outline-none transition",
        dense
          ? "gap-1.5 rounded-lg py-2.5 px-3 sm:gap-1.5 sm:px-3 sm:py-2.5"
          : "gap-2 py-3 px-4 sm:gap-2 sm:px-5 sm:py-3",
        VOICE_TILE_BACKGROUNDS[index % VOICE_TILE_BACKGROUNDS.length],
        "hover:border-white/15 hover:brightness-105 focus-visible:ring-2 focus-visible:ring-white/25",
      )}
    >
      <div
        className={cn(
          "flex shrink-0 items-center justify-center rounded-full bg-[#23262b] text-[#dbdee1] ring-1 ring-black/30",
          dense ? "size-14 sm:size-16" : "size-16 sm:size-[4.5rem]",
        )}
      >
        <Eye
          className={cn("shrink-0", dense ? "size-6 sm:size-7" : "size-7 sm:size-8")}
          aria-hidden
        />
      </div>
      <span
        className={cn(
          "w-full text-center font-semibold text-[#dbdee1]",
          dense ? "text-[10px] sm:text-xs" : "text-xs sm:text-sm",
        )}
      >
        Смотреть стрим
      </span>
      <span
        className={cn(
          "w-full truncate text-center text-[#b5bac1]",
          dense ? "text-[9px] sm:text-[10px]" : "text-[10px] sm:text-xs",
        )}
      >
        {sharerLabel}
      </span>
    </button>
  )
}
