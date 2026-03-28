"use client"

type Server = {
  id: string
  label: string
  icon?: string
}

type ServerRailProps = {
  servers: Server[]
  selectedServerId: string | null
  onSelectServer: (id: string) => void
  onBack: () => void
}

export default function ServerRial({
  servers,
  selectedServerId,
  onSelectServer,
  onBack,
}: ServerRailProps) {
  return (
    <aside className="flex h-full w-16 flex-col items-center gap-2 border-r border-border bg-muted px-2 py-3">
      <button type="button" onClick={onBack} className="mb-1 text-muted-foreground">
        &ldquo;лого&rdquo;
      </button>

      {servers.map((server) => {
        const isActive = server.id === selectedServerId
        return (
          <button
            key={server.id}
            type="button"
            onClick={() => onSelectServer(server.id)}
            className={`flex h-11 w-11 items-center justify-center rounded-2xl text-sm font-semibold transition ${isActive
              ? "bg-primary text-primary-foreground"
              : "bg-background text-foreground hover:bg-accent"
              }`}
          >
            {server.icon ?? server.label}
          </button>
        )
      })}

     
    </aside>

  )
}