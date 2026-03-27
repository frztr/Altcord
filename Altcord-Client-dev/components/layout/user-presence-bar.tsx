type UserPresenceBarProps = {
  username: string
  status: string
  className?: string
}

export default function UserPresenceBar({ username, status, className = "" }: UserPresenceBarProps) {
  return (
    <div
      className={`sticky bottom-0 z-10 flex shrink-0 items-center justify-between border-t border-border bg-card px-3 py-2 text-xs text-muted-foreground ${className}`.trim()}
    >
      <div>{username}</div>
      <div>{status}</div>
    </div>
  )
}
