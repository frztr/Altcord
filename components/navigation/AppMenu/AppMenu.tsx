"use client"

import type { ReactNode } from "react"
import { Volume2, CirclePlus } from "lucide-react"
import { TooltipTrigger } from "@radix-ui/react-tooltip"
import { Tooltip, TooltipContent } from "@/components/ui/Tooltip"
import { Button } from "@/components/ui/Button"
import Logo from "@/components/main/Logo/Logo"
import { cn } from "@/lib/utils"
import styles from "./AppMenu.module.css"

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

export default function AppMenu({
  servers,
  selectedServerId,
  activeServerIds,
  unreadDialogsCount = 0,
  incomingFriendRequestCount = 0,
  unreadServerCountById,
  onSelectServer,
  onBack,
  onAddServer,
}: ServerRailProps) {
  const homeBadgeTotal = unreadDialogsCount + incomingFriendRequestCount

  return (
    <aside className={styles["app-menu"]}>
      <div className={styles["server-menu-controls"]}>
        <button
          type="button"
          onClick={onBack}
          className={styles["home-button"]}
          aria-label={
            homeBadgeTotal > 0
              ? `Домой, непрочитано: ${homeBadgeTotal}`
              : "Домой"
          }
        >
          {homeBadgeTotal > 0 ? (
            <span className={styles["badge"]}>
              {homeBadgeTotal > 99 ? "99+" : homeBadgeTotal}
            </span>
          ) : null}
          <Logo />
        </button>

        {onAddServer ? (
          <Tooltip>
            <TooltipTrigger asChild>
              <Button
                type="button"
                className={styles["add-server-button"]}
                onClick={onAddServer}
                aria-label="Создать сервер"
              >
                <CirclePlus className={styles["add-server-button__icon"]} />
              </Button>
            </TooltipTrigger>
            <TooltipContent side={"bottom"}>
              <p>Создать сервер</p>
            </TooltipContent>
          </Tooltip>
        ) : null}
      </div>
      <div className={styles["server-list-wrapper"]}>
        <div className={styles["server-list"]}>
          {servers.map((server) => {
            const isActive = server.id === selectedServerId
            const unreadServerCount = unreadServerCountById?.[server.id] ?? 0
            const hasVoice = activeServerIds?.has(server.id)
            return (
              <button
                key={server.id}
                type="button"
                onClick={() => onSelectServer(server.id)}
                className={cn(
                  styles["server-button"],
                  isActive
                    ? styles["server-button--active"]
                    : styles["server-button--idle"]
                )}
              >
                {unreadServerCount > 0 ? (
                  <span className={styles["badge"]}>
                    {unreadServerCount > 99 ? "99+" : unreadServerCount}
                  </span>
                ) : null}
                {server.icon ?? server.label}
                {hasVoice ? (
                  <span
                    className={styles["server-voice-badge"]}
                    aria-label="На сервере кто-то в голосовом канале"
                  >
                    <Volume2
                      className={styles["server-voice-badge__icon"]}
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
    </aside>
  )
}
