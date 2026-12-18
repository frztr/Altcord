"use client"

import { Trash2, Volume2, HeadphoneOff, MicOff } from "lucide-react"
import type { ReactNode } from "react"

import { Button } from "@/components/ui/Button"
import type { ActiveVoiceClientBrief } from "@/lib/api/dto"
import type { VoiceMember } from "@/hooks/voice/voice-state"
import type { ChannelRow } from "@/hooks/workspace/workspace-store"
import { cn } from "@/lib/utils"
import styles from "./ChannelGroup.module.css"

type VoiceParticipantRow = {
  id: string
  displayName: string
  subtitle?: string
  micMuted?: boolean
  deafened?: boolean
}

export type ChannelGroupProps = {
  title: string
  icon: ReactNode
  items: ChannelRow[]
  selectedId: string | null
  onSelect: (ch: ChannelRow) => void
  onDelete: (ch: ChannelRow) => void
  canDelete: boolean
  busy: boolean
  showEmptyPlaceholder?: boolean
  activeVoiceChannelIds?: Set<string>
  unreadByChatId?: Record<string, number>
  liveKitVoiceChannelId?: string | null
  liveKitVoiceMembers?: VoiceMember[]
  voiceClientsByChannelId?: Record<string, ActiveVoiceClientBrief[]>
}

export function ChannelGroup({
  title,
  icon,
  items,
  selectedId,
  onSelect,
  onDelete,
  canDelete,
  busy,
  showEmptyPlaceholder = true,
  activeVoiceChannelIds,
  unreadByChatId,
  liveKitVoiceChannelId,
  liveKitVoiceMembers,
  voiceClientsByChannelId,
}: ChannelGroupProps) {
  return (
    <section>
      <p className={styles.title}>
        {icon}
        {title}
      </p>
      <div className={styles.list}>
        {items.length === 0 && showEmptyPlaceholder ? (
          <p className={styles.empty}></p>
        ) : items.length > 0 ? (
          items.map((ch) => {
            const active = ch.id === selectedId
            const unreadCount =
              unreadByChatId?.[ch.id.trim().toLowerCase()] ?? 0
            const chKey = ch.id.trim().toLowerCase()
            const fromLiveKit =
              ch.kind === "voice" &&
              liveKitVoiceChannelId?.trim() &&
              chKey === liveKitVoiceChannelId.trim().toLowerCase() &&
              liveKitVoiceMembers?.length
                ? [...liveKitVoiceMembers].map((m) => ({
                    id: m.id,
                    displayName: (m.name ?? "").trim() || "Участник",
                    subtitle: m.isLocal ? "Вы" : undefined,
                    micMuted: m.micMuted,
                    deafened: m.deafened,
                  }))
                : []
            const fromServer =
              ch.kind === "voice" && voiceClientsByChannelId
                ? (voiceClientsByChannelId[chKey] ?? []).map((c) => ({
                    id: c.clientId,
                    displayName: (c.name ?? "").trim() || "Участник",
                  }))
                : []
            const voiceParticipants: VoiceParticipantRow[] =
              ch.kind === "voice"
                ? (fromLiveKit.length > 0 ? fromLiveKit : fromServer).sort(
                    (a, b) => a.displayName.localeCompare(b.displayName, "ru")
                  )
                : []
            return (
              <div key={ch.id} className={styles.item}>
                <div className={styles.row}>
                  <Button
                    type="button"
                    variant={active ? "secondary" : "ghost"}
                    className={styles.channelButton}
                    disabled={busy}
                    onClick={() => onSelect(ch)}
                  >
                    {ch.name}
                    {ch.kind === "voice" &&
                    activeVoiceChannelIds?.has(chKey) ? (
                      <span className={styles.voiceActiveIcon}>
                        <Volume2 className={styles.voiceActiveIconSvg} />
                      </span>
                    ) : null}
                    {ch.kind === "text" && unreadCount > 0 ? (
                      <span className={styles.unreadBadge}>
                        {unreadCount > 99 ? "99+" : unreadCount}
                      </span>
                    ) : null}
                  </Button>
                  {canDelete ? (
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon-xs"
                      className={styles.deleteButton}
                      disabled={busy}
                      aria-label={`Удалить ${ch.name}`}
                      onClick={() => onDelete(ch)}
                    >
                      <Trash2 className={styles.deleteIcon} />
                    </Button>
                  ) : null}
                </div>
                {voiceParticipants.length > 0 ? (
                  <ul
                    className={styles.participants}
                    aria-label={`Участники канала ${ch.name}`}
                  >
                    {voiceParticipants.map((m) => {
                      const initials =
                        m.displayName.trim().slice(0, 2).toUpperCase() || "??"
                      return (
                        <li key={m.id}>
                          <div className={cn(styles.participantRow)}>
                            <span className={cn(styles.participantAvatar)}>
                              {initials}
                            </span>
                            <span className={styles.participantBody}>
                              <span className={styles.participantNames}>
                                <span className={styles.participantName}>
                                  {m.displayName}
                                </span>
                                {m.subtitle ? (
                                  <span className={styles.participantSubtitle}>
                                    {m.subtitle}
                                  </span>
                                ) : null}
                              </span>
                              {m.micMuted || m.deafened ? (
                                <span
                                  className={styles.participantStatus}
                                  aria-label={
                                    [
                                      m.micMuted && !m.deafened
                                        ? "микрофон выкл."
                                        : null,
                                      m.deafened ? "звук канала выкл." : null,
                                    ]
                                      .filter(Boolean)
                                      .join(", ") || undefined
                                  }
                                >
                                  {m.micMuted && !m.deafened ? (
                                    <MicOff
                                      className={styles.participantStatusIcon}
                                      aria-hidden
                                    />
                                  ) : null}
                                  {m.deafened ? (
                                    <HeadphoneOff
                                      className={styles.participantStatusIcon}
                                      aria-hidden
                                    />
                                  ) : null}
                                </span>
                              ) : null}
                            </span>
                          </div>
                        </li>
                      )
                    })}
                  </ul>
                ) : null}
              </div>
            )
          })
        ) : null}
      </div>
    </section>
  )
}
