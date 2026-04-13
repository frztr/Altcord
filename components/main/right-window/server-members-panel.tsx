import type { ServerMemberDto } from "@/lib/api/dto"

type ServerMembersPanelProps = {
    title?: string
    members: ServerMemberDto[]
    selfUserId?: string
}

export default function ServerMembersPanel({
    title,
    members,
    selfUserId,
}: ServerMembersPanelProps) {
    const online = members.filter((m) => m.isOnline)
    const offline = members.filter((m) => !m.isOnline)

    const renderRow = (m: ServerMemberDto) => {
        const initials = (m.name || "??").slice(0, 2).toUpperCase()
        const isSelf = selfUserId && m.id === selfUserId

        return (
            <div key={m.id} className="flex items-center gap-2">
                <div className="flex size-8 shrink-0 items-center justify-center rounded-full bg-muted text-xs font-semibold">
                    {initials}
                </div>
                <div className="min-w-0 flex-1 truncate">
                    <span className="font-medium">{m.name}</span>
                    {isSelf ? <span className="text-xs text-muted-foreground">You</span> : null}
                </div>
            </div>
        )
    }

    return (
        <div className="flex flex-col gap-2">
            <h3 className="text-sm font-medium text-muted-foreground">{title}</h3>
            <ul className="space-y-1.5">
                {online.map(renderRow)}
            </ul>
            {offline.length > 0 && (
                <ul className="space-y-1.5">
                    {offline.map(renderRow)}
                </ul>
            )}
        </div>
    )
}