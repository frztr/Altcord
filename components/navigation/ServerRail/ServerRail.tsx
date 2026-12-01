"use client"

import type { ReactNode } from "react"
import { Plus, Volume2, CirclePlus } from "lucide-react"
import { TooltipTrigger } from "@radix-ui/react-tooltip"
import { Tooltip, TooltipContent } from "@/components/ui/Tooltip"
import { Button } from "@/components/ui/Button"
import Logo from "@/components/main/Logo/Logo"
import { cn } from "@/lib/utils"
import styles from "./ServerRail.module.css"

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
    <aside className={styles.root}>
      <div className={styles.scrollArea}>
        <button
          type="button"
          onClick={onBack}
          className={styles.homeButton}
          aria-label={
            homeBadgeTotal > 0
              ? `Домой, непрочитано: ${homeBadgeTotal}`
              : "Домой"
          }
        >
          {homeBadgeTotal > 0 ? (
            <span className={styles.badge}>
              {homeBadgeTotal > 99 ? "99+" : homeBadgeTotal}
            </span>
          ) : null}
          <Logo />
        </button>

        <div className={styles.divider} />

        {onAddServer ? (
          <Tooltip>
            <TooltipTrigger asChild>
              <Button
                type="button"
                className={styles.addButton}
                onClick={onAddServer}
                aria-label="Создать сервер"
              >
                <CirclePlus className={styles.addIcon} />
              </Button>
            </TooltipTrigger>
            <TooltipContent side={"bottom"}>
              <p>Создать сервер</p>
            </TooltipContent>
          </Tooltip>
        ) : null}

        <div className={styles.serverList}>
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
                  styles.serverButton,
                  isActive ? styles.serverButtonActive : styles.serverButtonIdle
                )}
              >
                {unreadServerCount > 0 ? (
                  <span className={styles.serverBadge}>
                    {unreadServerCount > 99 ? "99+" : unreadServerCount}
                  </span>
                ) : null}
                {server.icon ?? server.label}
                {hasVoice ? (
                  <span
                    className={styles.voiceIndicator}
                    aria-label="На сервере кто-то в голосовом канале"
                  >
                    <Volume2
                      className={styles.voiceIcon}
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

      <div className={styles.footer}>
        {footer ? <div className={styles.footerContent}>{footer}</div> : null}
      </div>
    </aside>
  )
}
