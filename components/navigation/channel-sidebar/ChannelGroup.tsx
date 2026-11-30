"use client"

import { Trash2, Volume2, HeadphoneOff, MicOff } from "lucide-react"
import type { ReactNode } from "react"

import { Button } from "@/components/ui/Button"
import type { ActiveVoiceClientBrief } from "@/lib/api/dto"
import type { VoiceMember } from "@/hooks/voice/voice-state"
import type { ChannelRow } from "@/hooks/workspace/workspace-store"
import { cn } from "@/lib/utils"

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
      <p className="mb-2 flex items-center gap-1.5 text-xs tracking-wide text-muted-foreground">
        {icon}
        {title}
      </p>
      <div className="space-y-1">
        {items.length === 0 && showEmptyPlaceholder ? (
          <p className="text-xs text-muted-foreground"></p>
        ) : items.length > 0 ? (
          items.map((ch) => {
            const active = ch.id === selectedId
            const unreadCount = unreadByChatId?.[ch.id.trim().toLowerCase()] ?? 0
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
                ? (fromLiveKit.length > 0 ? fromLiveKit : fromServer).sort((a, b) =>
                    a.displayName.localeCompare(b.displayName, "ru"),
                  )
                : []
            return (
              <div key={ch.id} className="space-y-0">
                <div className="flex items-center gap-0.5">
                  <Button
                    type="button"
                    variant={active ? "secondary" : "ghost"}
                    className="relative flex min-w-0 flex-1 flex-row items-center justify-between truncate"
                    disabled={busy}
                    onClick={() => onSelect(ch)}
                  >
                    {ch.name}
                    {ch.kind === "voice" &&
                    activeVoiceChannelIds?.has(chKey) ? (
                      <span className="flex size-5 items-center justify-center rounded-md bg-transparent">
                        <Volume2 className="size-3 text-emerald-400" />
                      </span>
                    ) : null}
                    {ch.kind === "text" && unreadCount > 0 ? (
                      <span className="min-w-4 rounded-full bg-[#ed4245] px-1 text-center text-[10px] font-semibold">
                        {unreadCount > 99 ? "99+" : unreadCount}
                      </span>
                    ) : null}
                  </Button>
                  {canDelete ? (
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon-xs"
                      className="shrink-0 text-muted-foreground hover:text-destructive"
                      disabled={busy}
                      aria-label={`Удалить ${ch.name}`}
                      onClick={() => onDelete(ch)}
                    >
                      <Trash2 className="size-3.5" />
                    </Button>
                  ) : null}
                </div>
                {voiceParticipants.length > 0 ? (
                  <ul
                    className="mt-0.5 mb-1 flex flex-col gap-px py-0.5"
                    aria-label={`Участники канала ${ch.name}`}
                  >
                    {voiceParticipants.map((m) => {
                      const initials =
                        m.displayName.trim().slice(0, 2).toUpperCase() || "??"
                      return (
                        <li key={m.id}>
                          <div
                            className={cn(
                              "flex w-full max-w-full items-center gap-1.5 rounded-md border border-transparent px-1.5 py-1 text-left text-xs leading-tight transition-colors",
                              "text-muted-foreground hover:bg-muted/60 hover:text-foreground"
                            )}
                          >
                            <span
                              className={cn(
                                "flex size-7 shrink-0 items-center justify-center rounded-full text-[10px] font-semibold",
                                "bg-muted text-muted-foreground"
                              )}
                            >
                              {initials}
                            </span>
                            <span className="flex min-w-0 flex-1 items-center gap-1">
                              <span className="min-w-0 flex-1">
                                <span className="block truncate font-medium text-foreground">
                                  {m.displayName}
                                </span>
                                {m.subtitle ? (
                                  <span className="block truncate text-[10px] text-muted-foreground">
                                    {m.subtitle}
                                  </span>
                                ) : null}
                              </span>
                              {m.micMuted || m.deafened ? (
                                <span
                                  className="flex shrink-0 items-center gap-0.5 text-muted-foreground"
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
                                      className="size-3.5 shrink-0"
                                      aria-hidden
                                    />
                                  ) : null}
                                  {m.deafened ? (
                                    <HeadphoneOff
                                      className="size-3.5 shrink-0"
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
