"use client"

import { UserMinus } from "lucide-react"

import { Button } from "@/components/ui/button"
import type { SimpleUserDto } from "@/lib/api/dto"
import EmptyLine from "@/components/navigation/new-chats-friends/empty-line"

type FriendsPanelProps = {
  friends: SimpleUserDto[]
  busyId: string | null
  onStartChat: (friendId: string, friendName: string) => void
  onRemoveFriend: (friendId: string, friendName: string) => void
  onInviteToServer?: (friendId: string, friendName: string) => void
  canInviteToServer?: boolean
}

export default function FriendsPanel({
  friends,
  busyId,
  onStartChat,
  onRemoveFriend,
  onInviteToServer,
  canInviteToServer = false,
}: FriendsPanelProps) {
  if (friends.length === 0) return <EmptyLine>Список друзей пуст</EmptyLine>

  return (
    <ul className="space-y-1.5">
      {friends.map((f) => (
        <li
          key={f.id}
          className="flex items-center gap-2 rounded-md border border-transparent px-1 py-0.5 transition-colors hover:border-border hover:bg-muted/30"
        >
          <button
            type="button"
            className="min-w-0 flex-1 truncate rounded-md px-2 py-1.5 text-left text-sm leading-snug hover:bg-accent/60"
            onClick={() => onStartChat(f.id, f.name)}
          >
            {f.name}
          </button>
          <Button
            type="button"
            size="xs"
            variant="outline"
            className="shrink-0"
            disabled={busyId === f.id}
            onClick={() => onStartChat(f.id, f.name)}
          >
            Чат
          </Button>
          {canInviteToServer && onInviteToServer ? (
            <Button
              type="button"
              size="xs"
              variant="secondary"
              className="shrink-0"
              disabled={busyId === f.id}
              onClick={() => onInviteToServer(f.id, f.name)}
            >
              Инвайт
            </Button>
          ) : null}
          <Button
            type="button"
            size="icon-xs"
            variant="ghost"
            className="shrink-0 text-muted-foreground hover:text-destructive"
            disabled={busyId === f.id}
            aria-label={`Удалить из друзей ${f.name}`}
            onClick={() => onRemoveFriend(f.id, f.name)}
          >
            <UserMinus className="size-3.5" />
          </Button>
        </li>
      ))}
    </ul>
  )
}
