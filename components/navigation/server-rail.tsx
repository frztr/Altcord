"use client"

import type { ReactNode } from "react"
import { Plus, Volume2, CirclePlus } from "lucide-react"
import { TooltipTrigger } from "@radix-ui/react-tooltip"
import { Tooltip, TooltipContent } from "@/components/ui/tooltip"
import { Button } from "@/components/ui/button"

type Server = {
  id: string
  label: string
  icon?: string
}

type ServerRailProps = {
  servers: Server[]
  selectedServerId: string | null
  activeServerIds?: Set<string>
  unreadDialogsCount?: number
  incomingFriendRequestCount?: number
  unreadServerCountById?: Record<string, number>
  onSelectServer: (id: string) => void
  onBack: () => void
  onAddServer?: () => void
  footer?: ReactNode
}

export default function ServerRail({
  servers,
  selectedServerId,
  activeServerIds,
  unreadDialogsCount = 0,
  incomingFriendRequestCount = 0,
  unreadServerCountById,
  onSelectServer,
  onBack,
  onAddServer,
  footer,
}: ServerRailProps) {
  const homeBadgeTotal = unreadDialogsCount + incomingFriendRequestCount

  return (
    <aside className="flex h-full w-16 shrink-0 flex-col border-r border-border bg-muted">
      <div className="flex min-h-0 flex-1 flex-col items-center overflow-x-hidden overflow-y-auto px-2 py-3">
        <button
          type="button"
          onClick={onBack}
          className="relative flex h-11 w-11 shrink-0 cursor-pointer items-center justify-center rounded-xl bg-background text-foreground transition hover:bg-foreground hover:text-background"
          aria-label={
            homeBadgeTotal > 0
              ? `Домой, непрочитано: ${homeBadgeTotal}`
              : "Домой"
          }
        >
          {homeBadgeTotal > 0 ? (
            <span className="absolute -top-1.5 -right-1.5 min-w-5 rounded-full bg-[#ed4245] px-1 py-0.5 text-center text-[10px] font-semibold text-white">
              {homeBadgeTotal > 99 ? "99+" : homeBadgeTotal}
            </span>
          ) : null}
          <span className="text-50px fonts relative block h-5 w-5 leading-none font-black">
            <span className="absolute top-0 left-0 z-0">A</span>
            <span className="absolute top-[3.5px] left-[8px] z-10">C</span>
          </span>
        </button>

        <div className="mt-1 h-px w-full bg-border" />

        {onAddServer ? (
          <Tooltip>
            <TooltipTrigger>
              <button
                type="button"
                className="mt-2 flex h-11 w-11 shrink-0 cursor-pointer items-center justify-center rounded-xl bg-background text-foreground transition hover:bg-foreground hover:text-accent"
                onClick={onAddServer}
                aria-label="Создать сервер"
              >
                <CirclePlus className="text-inherit" />
              </button>
            </TooltipTrigger>
            <TooltipContent side={"bottom"}>
              <p>Создать сервер</p>
            </TooltipContent>
          </Tooltip>
        ) : null}

        <div className="mt-2 flex w-full flex-col items-center gap-2">
          {servers.map((server) => {
            const isActive = server.id === selectedServerId
            const unreadServerCount = unreadServerCountById?.[server.id] ?? 0
            const hasVoice = activeServerIds?.has(server.id)
            return (
              <button
                key={server.id}
                type="button"
                onClick={() => onSelectServer(server.id)}
                className={`relative flex h-11 w-11 shrink-0 cursor-pointer items-center justify-center rounded-xl text-sm font-semibold transition ${
                  isActive
                    ? "bg-foreground text-accent"
                    : "bg-background text-foreground hover:bg-foreground hover:text-background"
                }`}
              >
                {unreadServerCount > 0 ? (
                  <span className="absolute -top-1.5 -right-1.5 z-10 min-w-5 rounded-full bg-[#ed4245] px-1 py-0.5 text-center text-[10px] font-semibold text-white">
                    {unreadServerCount > 99 ? "99+" : unreadServerCount}
                  </span>
                ) : null}
                {server.icon ?? server.label}
                {hasVoice ? (
                  <span
                    className="absolute -right-0.5 -bottom-0.5 z-10 flex size-5 items-center justify-center rounded-full bg-[#23a559] text-white shadow-md ring-2 ring-muted"
                    aria-label="На сервере кто-то в голосовом канале"
                  >
                    <Volume2
                      className="size-2.5 shrink-0"
                      strokeWidth={2.75}
                      aria-hidden
                    />
                  </span>
                ) : null}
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
