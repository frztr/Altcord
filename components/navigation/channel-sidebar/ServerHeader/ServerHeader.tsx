"use client"

import { MoreHorizontal } from "lucide-react"
import { useEffect, useRef, useState } from "react"

import { Button } from "@/components/ui/Button"
import { UserRoundPlus } from "lucide-react"
import styles from "./ServerHeader.module.css"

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
    <div className={styles["server-header"]}>
      <h1 className={styles["server-header__server-name"]}>{serverName}</h1>
      <div className={styles["server-controls"]} ref={actionsMenuRef}>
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
          <div className={styles["server-controls-menu-wrapper"]}>
            <button
              type="button"
              className={styles["server-controls-menu-button"]}
              disabled={busy}
              onClick={() => setServerActionsOpen((v) => !v)}
              aria-haspopup="menu"
              aria-expanded={serverActionsOpen}
              aria-label="Действия сервера"
            >
              <MoreHorizontal
                className={styles["server-controls-menu-button__icon"]}
              />
            </button>
            {serverActionsOpen ? (
              <div className={styles["server-controls-menu"]}>
                <button
                  type="button"
                  className={styles["server-controls-menu__item"]}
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
