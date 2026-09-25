"use client"

import { MoreHorizontal } from "lucide-react"
import { useEffect, useRef, useState } from "react"

import { Button } from "@/components/ui/button"
import { UserRoundPlus } from "lucide-react"

type ServerHeaderProps = {
  serverName: string
  busy: boolean
  canManageServer: boolean
  onOpenInvite: () => void
  onOpenLeave: () => void
  onRequestDeleteServer: () => void
}

export function ChannelSidebarServerHeader({
  serverName,
  busy,
  canManageServer,
  onOpenInvite,
  onOpenLeave,
  onRequestDeleteServer,
}: ServerHeaderProps) {
  const [serverActionsOpen, setServerActionsOpen] = useState(false)
  const actionsMenuRef = useRef<HTMLDivElement | null>(null)

  useEffect(() => {
    if (!serverActionsOpen) return
    const handlePointerDown = (event: MouseEvent) => {
      const node = actionsMenuRef.current
      if (!node) return
      if (event.target instanceof Node && !node.contains(event.target)) {
        setServerActionsOpen(false)
      }
    }
    const handleEscape = (event: KeyboardEvent) => {
      if (event.key === "Escape") setServerActionsOpen(false)
    }
    window.addEventListener("mousedown", handlePointerDown)
    window.addEventListener("keydown", handleEscape)
    return () => {
      window.removeEventListener("mousedown", handlePointerDown)
      window.removeEventListener("keydown", handleEscape)
    }
  }, [serverActionsOpen])

  return (
    <div className="flex items-center justify-between gap-2 border-b border-border px-3 py-3">
      <h1 className="min-w-0 flex-1 truncate text-sm font-semibold">
        {serverName}
      </h1>
      <div className="flex items-center gap-1" ref={actionsMenuRef}>
        <Button
          type="button"
          size="lg"
          variant="ghost"
          disabled={busy}
          onClick={onOpenInvite}
        >
          <UserRoundPlus size={36} />
        </Button>
        {!canManageServer ? (
          <Button
            type="button"
            variant="ghost"
            size="xs"
            disabled={busy}
            onClick={onOpenLeave}
          >
            Выйти
          </Button>
        ) : null}
        {canManageServer ? (
          <div className="relative">
            <button
              type="button"
              className="inline-flex h-7 w-7 items-center justify-center rounded-md border-0 bg-transparent p-0 text-muted-foreground shadow-none transition outline-none hover:bg-accent/40 hover:text-foreground"
              disabled={busy}
              onClick={() => setServerActionsOpen((v) => !v)}
              aria-haspopup="menu"
              aria-expanded={serverActionsOpen}
              aria-label="Действия сервера"
            >
              <MoreHorizontal className="size-4" />
            </button>
            {serverActionsOpen ? (
              <div className="absolute top-8 right-0 z-20 min-w-40 rounded-md border border-border bg-popover p-1 shadow-md">
                <button
                  type="button"
                  className="flex w-full items-center rounded-sm px-2 py-1.5 text-left text-sm text-destructive hover:bg-accent"
                  onClick={() => {
                    onRequestDeleteServer()
                    setServerActionsOpen(false)
                  }}
                >
                  Удалить сервер
                </button>
              </div>
            ) : null}
          </div>
        ) : null}
      </div>
    </div>
  )
}
