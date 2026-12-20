import { cn } from "@/lib/utils"

type FullScreenLoadingOverlayProps = {
  title?: string
  subtitle?: string
  className?: string
}

export function FullScreenLoadingOverlay({
  title = "Загрузка",
  subtitle,
  className,
}: FullScreenLoadingOverlayProps) {
  return (
    <div
      className={cn(
        "pointer-events-none flex items-center justify-center bg-black/35 backdrop-blur-xl",
        className,
      )}
    >
      <div className="rounded-xl border border-white/30 bg-black/45 px-8 py-4 text-center text-white shadow-2xl">
        <p className="text-2xl font-semibold tracking-wide">{title}</p>
        {subtitle ? <p className="mt-1 text-sm text-white/80">{subtitle}</p> : null}
      </div>
    </div>
  )
}
