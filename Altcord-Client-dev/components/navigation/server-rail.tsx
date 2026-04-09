"use client"

import type { ReactNode } from "react"
import { Plus } from "lucide-react"

import { Button } from "@/components/ui/button"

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
  onAddServer?: () => void
  footer?: ReactNode
}

export default function ServerRail({
  servers,
  selectedServerId,
  onSelectServer,
  onBack,
  onAddServer,
  footer,
}: ServerRailProps) {
  return (
    <aside className="flex h-full w-16 shrink-0 flex-col border-r border-border bg-muted">
      <div className="flex min-h-0 flex-1 flex-col items-center gap-2 overflow-y-auto overflow-x-hidden px-2 py-3">
        <button
          type="button"
          onClick={onBack}
          className="shrink-0 text-xs text-muted-foreground hover:text-foreground"
        >
          Домой
        </button>

        {servers.map((server) => {
          const isActive = server.id === selectedServerId
          return (
            <button
              key={server.id}
              type="button"
              onClick={() => onSelectServer(server.id)}
              className={`flex h-11 w-11 shrink-0 items-center justify-center rounded-2xl text-sm font-semibold transition ${
                isActive
                  ? "bg-primary text-primary-foreground"
                  : "bg-background text-foreground hover:bg-accent"
              }`}
            >
              {server.icon ?? server.label}
            </button>
          )
        })}
      </div>

      <div className="flex shrink-0 flex-col items-center gap-2 border-t border-border px-2 py-2">
        {onAddServer ? (
          <Button
            type="button"
            variant="outline"
            size="icon"
            className="rounded-2xl"
            onClick={onAddServer}
            aria-label="Создать сервер"
          >
            <Plus className="size-4" />
          </Button>
        ) : null}
        {footer ? <div className="flex justify-center">{footer}</div> : null}
      </div>
    </aside>
  )
}
