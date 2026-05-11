"use client"

import type { ReactNode } from "react"
import { Plus, Volume2 } from "lucide-react"

type Server = {
  id: string
  label: string
  icon?: string
}

type ServerRailProps = {
  servers: Server[]
  selectedServerId: string | null
  activeServerIds?: Set<string>
  onSelectServer: (id: string) => void
  onBack: () => void
  onAddServer?: () => void
  footer?: ReactNode
}

export default function ServerRail({
  servers,
  selectedServerId,
  activeServerIds,
  onSelectServer,
  onBack,
  onAddServer,
  footer,
}: ServerRailProps) {
  return (
    <aside className="flex h-full w-16 shrink-0 flex-col border-r border-border bg-muted">
      <div className="flex min-h-0 flex-1 flex-col items-center overflow-y-auto overflow-x-hidden px-2 py-3">
        <button
          type="button"
          onClick={onBack}
          className="flex h-11 w-11 shrink-0 cursor-pointer items-center justify-center rounded-2xl bg-background text-foreground transition hover:bg-accent"
          aria-label="Домой"
        >
          <span className="relative block h-5 w-5 text-50px fonts font-black leading-none">
            <span className="absolute left-0 top-0 z-0">A</span>
            <span className="absolute left-[8px] top-[3.5px] z-10">C</span>
          </span>
        </button>

        <div className="mt-1 h-px w-full bg-border" />

        {onAddServer ? (
          <button
            type="button"
            className="mt-2 flex h-11 w-11 shrink-0 cursor-pointer items-center justify-center rounded-2xl bg-background text-foreground transition hover:bg-accent"
            onClick={onAddServer}
            aria-label="Создать сервер"
          >
            <Plus className="size-4" />
          </button>
        ) : null}

        <div className="mt-2 flex w-full flex-col items-center gap-2">
          {servers.map((server) => {
            const isActive = server.id === selectedServerId
            return (
              <button
                key={server.id}
                type="button"
                onClick={() => onSelectServer(server.id)}
                className={`relative flex h-11 w-11 shrink-0 cursor-pointer items-center justify-center rounded-2xl text-sm font-semibold transition ${
                  isActive
                    ? "bg-primary text-primary-foreground"
                    : "bg-background text-foreground hover:bg-accent"
                }`}
              >
                {activeServerIds?.has(server.id) ? (
                  <Volume2 className="absolute top-0.5 right-0.5 size-3 text-emerald-400" />
                ) : null}
                {server.icon ?? server.label}
              </button>
            )
          })}
        </div>
      </div>

      <div className="flex shrink-0 flex-col items-center gap-2 border-t border-border px-2 py-2">
        {footer ? <div className="flex justify-center">{footer}</div> : null}
      </div>
    </aside>
  )
}
