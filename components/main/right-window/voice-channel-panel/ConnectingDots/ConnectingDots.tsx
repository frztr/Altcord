import { cn } from "@/lib/utils"
import styles from "./ConnectingDots.module.css"

type ConnectingDotsProps = {
  className?: string
  dotClassName?: string
}

export function ConnectingDots({
  className,
  dotClassName,
}: ConnectingDotsProps) {
  return (
    <span className={cn(styles.root, className)}>
      <span
        className={cn(styles.dot, dotClassName ?? styles.dotDefault)}
        style={{ animationDelay: "0ms" }}
      />
      <span
        className={cn(styles.dot, dotClassName ?? styles.dotDefault)}
        style={{ animationDelay: "120ms" }}
      />
      <span
        className={cn(styles.dot, dotClassName ?? styles.dotDefault)}
        style={{ animationDelay: "240ms" }}
      />
    </span>
  )
}
