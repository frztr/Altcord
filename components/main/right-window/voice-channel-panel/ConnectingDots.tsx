import { cn } from "@/lib/utils"

type ConnectingDotsProps = {
  className?: string
  dotClassName?: string
}

export function ConnectingDots({ className, dotClassName }: ConnectingDotsProps) {
  return (
    <span className={cn("inline-flex items-center gap-1", className)}>
      <span
        className={cn("rounded-full animate-bounce", dotClassName ?? "size-1.5 bg-[#949ba4]/80")}
        style={{ animationDelay: "0ms" }}
      />
      <span
        className={cn("rounded-full animate-bounce", dotClassName ?? "size-1.5 bg-[#949ba4]/80")}
        style={{ animationDelay: "120ms" }}
      />
      <span
        className={cn("rounded-full animate-bounce", dotClassName ?? "size-1.5 bg-[#949ba4]/80")}
        style={{ animationDelay: "240ms" }}
      />
    </span>
  )
}
