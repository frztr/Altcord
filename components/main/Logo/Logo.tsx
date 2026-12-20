import { Rocket } from "lucide-react"
import styles from "./Logo.module.css"

export default function Logo({
  size = 20,
  className,
}: {
  size?: number
  className?: string
}) {
  return (
    <span className={`${styles["logo-icon"]} ${className ?? ""}`.trim()}>
      <Rocket size={size} />
    </span>
  )
}
