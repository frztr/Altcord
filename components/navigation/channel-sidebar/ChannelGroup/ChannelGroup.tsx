"use client"

import { Trash2, Volume2, HeadphoneOff, MicOff } from "lucide-react"
import type { ReactNode } from "react"

import { Button } from "@/components/ui/Button"
import type { ActiveVoiceClientBrief } from "@/lib/api/dto"
import type { VoiceMember } from "@/hooks/voice/useVoiceState"
import type { ChannelRow } from "@/hooks/workspace/useWorkspaceStore"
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
      <p className={styles["channel-group__title"]}>
        {icon}
        {title}
      </p>
      <div className={styles["group-channel-list"]}>
        {items.length > 0 ? (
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
              <div key={ch.id} className={styles["channel"]}>
                <div className={styles["channel-info"]}>
                  <Button
                    type="button"
                    variant={active ? "secondary" : "ghost"}
                    className={styles["channel-button"]}
                    disabled={busy}
                    onClick={() => onSelect(ch)}
                  >
                    {ch.name}
                    {ch.kind === "voice" &&
                    activeVoiceChannelIds?.has(chKey) ? (
                      <span
                        className={
                          styles["voicechannel-not-empty-icon-wrapper"]
                        }
                      >
                        <Volume2
                          className={
                            styles["voicechannel-not-empty-icon-wrapper__icon"]
                          }
                        />
                      </span>
                    ) : null}
                    {ch.kind === "text" && unreadCount > 0 ? (
                      <span className={styles["channel-unread-message-badge"]}>
                        {unreadCount > 99 ? "99+" : unreadCount}
                      </span>
                    ) : null}
                  </Button>
                  {canDelete ? (
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon-xs"
                      className={styles["delete-channel-button"]}
                      disabled={busy}
                      aria-label={`Удалить ${ch.name}`}
                      onClick={() => onDelete(ch)}
                    >
                      <Trash2
                        className={styles["delete-channel-button__icon"]}
                      />
                    </Button>
                  ) : null}
                </div>
                {voiceParticipants.length > 0 ? (
                  <ul
                    className={styles["voicechannel-participant-list"]}
                    aria-label={`Участники канала ${ch.name}`}
                  >
                    {voiceParticipants.map((m) => {
                      const initials =
                        m.displayName.trim().slice(0, 2).toUpperCase() || "??"
                      return (
                        <li key={m.id}>
                          <div
                            className={cn(styles["voicechannel-participant"])}
                          >
                            <span
                              className={cn(
                                styles["voicechannel-participant__avatar"]
                              )}
                            >
                              {initials}
                            </span>
                            <span
                              className={
                                styles["voicechannel-participant-info-wrapper"]
                              }
                            >
                              <span
                                className={
                                  styles["voicechannel-participant-info"]
                                }
                              >
                                <span
                                  className={
                                    styles["voicechannel-participant__name"]
                                  }
                                >
                                  {m.displayName}
                                </span>
                                {m.subtitle ? (
                                  <span
                                    className={
                                      styles[
                                        "voicechannel-participant__subtitle"
                                      ]
                                    }
                                  >
                                    {m.subtitle}
                                  </span>
                                ) : null}
                              </span>
                              {m.micMuted || m.deafened ? (
                                <span
                                  className={
                                    styles["voicechannel-participant-status"]
                                  }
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
                                      className={
                                        styles[
                                          "voicechannel-participant-status__icon"
                                        ]
                                      }
                                      aria-hidden
                                    />
                                  ) : null}
                                  {m.deafened ? (
                                    <HeadphoneOff
                                      className={
                                        styles[
                                          "voicechannel-participant-status__icon"
                                        ]
                                      }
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
