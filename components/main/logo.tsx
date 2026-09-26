import { Rocket } from "lucide-react"

export default function Logo({
  size = 20,
  className,
}: {
  size?: number
  className?: string
}) {

  return (
    <span
      className={`fonts relative block leading-none font-bold text-inherit ${className}`}
    >
      <Rocket size={size} />
    </span>
  )
}
