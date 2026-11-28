import { UserVoicePanel } from "@/components/main/UserVoicePanel/UserVoicePanel"

type UserPresenceBarProps = {
  username: string
  className?: string
}

export default function UserPresenceBar({ username, className = "" }: UserPresenceBarProps) {
  return (
    <div
      className={`sticky bottom-0 z-10 flex shrink-0 items-center justify-between border-t border-border bg-card px-3 py-2 text-xs text-muted-foreground ${className}`.trim()}
    >
      <span className="text-lg text-foreground font-extrabold">{username}</span>
      <UserVoicePanel/>
    </div>
  )
}
