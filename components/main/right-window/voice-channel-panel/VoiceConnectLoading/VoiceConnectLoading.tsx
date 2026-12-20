import { cn } from "@/lib/utils"
import styles from "./VoiceConnectLoading.module.css"

type ConnectingDotsProps = {
  className?: string
  dotClassName?: string
}

export function VoiceConnectLoading({
  className,
  dotClassName,
}: ConnectingDotsProps) {
  return (
    <span className={cn(styles["voice-connect-loading"], className)}>
      <span
        className={cn(styles["dot"], dotClassName ?? styles["default-dot"])}
        style={{ animationDelay: "0ms" }}
      />
      <span
        className={cn(styles["dot"], dotClassName ?? styles["default-dot"])}
        style={{ animationDelay: "120ms" }}
      />
      <span
        className={cn(styles["dot"], dotClassName ?? styles["default-dot"])}
        style={{ animationDelay: "240ms" }}
      />
    </span>
  )
}
