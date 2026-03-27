import { Button } from "@/components/ui/button"
import UserPresenceBar from "@/components/layout/user-presence-bar"
type ChannelGroup = {
  title: string
  channels: string[]
}

type ChannelSidebarProps = {
  serverName: string
  groups: ChannelGroup[]
}

export default function ChannelSidebar({ serverName, groups }: ChannelSidebarProps) {
  return (
    <aside className="flex h-full w-64 min-h-0 flex-col border-r border-border bg-card">
      <div className="border-b border-border px-4 py-3">
        <h1 className="text-sm font-semibold">{serverName}</h1>
      </div>

      <div className="flex-1 space-y-4 overflow-y-auto px-3 py-3">
        {groups.map((group) => (
          <section key={group.title}>
            <p className="mb-2 text-xs uppercase tracking-wide text-muted-foreground">{group.title}</p>
            <div className="space-y-1">
              {group.channels.map((channel) => (
                <Button key={channel} variant="ghost" className="w-full justify-start">
                  {channel}
                </Button>
              ))}
            </div>
          </section>
        ))}
      </div>

      <UserPresenceBar username="vovchka" status="online" />
    </aside>
  )
}
