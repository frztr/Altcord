"use client"

import { Button } from "@/components/ui/Button"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/Dialog"
import type { SimpleUserDto } from "@/lib/api/dto"
import type { ChannelRow } from "@/hooks/workspace/useWorkspaceStore"
import styles from "./SidebarDialogs.module.css"

type SidebarDialogsProps = {
  serverName: string
  busy: boolean
  deleteServerOpen: boolean
  onDeleteServerOpenChange: (open: boolean) => void
  onConfirmDeleteServer: () => void | Promise<void>
  deleteChannelTarget: ChannelRow | null
  onDeleteChannelOpenChange: (open: boolean) => void
  onConfirmDeleteChannel: () => void | Promise<void>
  leaveServerOpen: boolean
  onLeaveServerOpenChange: (open: boolean) => void
  onConfirmLeaveServer: () => void | Promise<void>
  inviteOpen: boolean
  onInviteOpenChange: (open: boolean) => void
  inviteCandidates: SimpleUserDto[]
  inviteBusyId: string | null
  onInviteFriend: (friendId: string, friendName: string) => void | Promise<void>
}

export function ChannelSidebarDialogs({
  serverName,
  busy,
  deleteServerOpen,
  onDeleteServerOpenChange,
  onConfirmDeleteServer,
  deleteChannelTarget,
  onDeleteChannelOpenChange,
  onConfirmDeleteChannel,
  leaveServerOpen,
  onLeaveServerOpenChange,
  onConfirmLeaveServer,
  inviteOpen,
  onInviteOpenChange,
  inviteCandidates,
  inviteBusyId,
  onInviteFriend,
}: SidebarDialogsProps) {
  return (
    <>
      <Dialog open={deleteServerOpen} onOpenChange={onDeleteServerOpenChange}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Удалить сервер?</DialogTitle>
            <DialogDescription>
              Сервер «{serverName}» будет удалён без возможности восстановления.
              Все каналы и данные на нём пропадут.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button
              type="button"
              variant="default"
              disabled={busy}
              onClick={() => onDeleteServerOpenChange(false)}
            >
              Отмена
            </Button>
            <Button
              type="button"
              variant="destructive"
              disabled={busy}
              onClick={() => void onConfirmDeleteServer()}
            >
              {busy ? "Удаление…" : "Удалить сервер"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog
        open={deleteChannelTarget !== null}
        onOpenChange={onDeleteChannelOpenChange}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Удалить канал?</DialogTitle>
            <DialogDescription>
              Канал «{deleteChannelTarget?.name ?? "…"}» будет удалён без
              возможности восстановления.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button
              type="button"
              variant="default"
              disabled={busy}
              onClick={() => onDeleteChannelOpenChange(false)}
            >
              Отмена
            </Button>
            <Button
              type="button"
              variant="destructive"
              disabled={busy || !deleteChannelTarget}
              onClick={() => void onConfirmDeleteChannel()}
            >
              {busy ? "Удаление…" : "Удалить канал"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={leaveServerOpen} onOpenChange={onLeaveServerOpenChange}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Выйти с сервера?</DialogTitle>
            <DialogDescription>
              Вы уверены, что хотите выйти с сервера «{serverName}»? Вы будете
              удалены из всех каналов и не сможете вернуться без приглашения.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button
              type="button"
              variant="default"
              disabled={busy}
              onClick={() => onLeaveServerOpenChange(false)}
            >
              Отмена
            </Button>
            <Button
              type="button"
              variant="destructive"
              disabled={busy}
              onClick={() => void onConfirmLeaveServer()}
              aria-label="Выйти с сервера"
            >
              {busy ? "Выход из сервера…" : "Выйти с сервера"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={inviteOpen} onOpenChange={onInviteOpenChange}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Добавить пользователей на сервер</DialogTitle>
            <DialogDescription>
              выбери друга из списка и отправь приглашение в личный чат
            </DialogDescription>
          </DialogHeader>
          <div className={styles["invite-list"]}>
            {inviteCandidates.length === 0 ? (
              <p className={styles["invite-list-empty-message"]}>
                нет друзей для приглашения
              </p>
            ) : (
              inviteCandidates.map((f) => (
                <div key={f.id} className={styles["invite-list-item"]}>
                  <span className={styles["invite-list-item__username"]}>
                    {f.name}
                  </span>
                  <Button
                    type="button"
                    size="xs"
                    disabled={inviteBusyId === f.id}
                    onClick={() => void onInviteFriend(f.id, f.name)}
                  >
                    Пригласить
                  </Button>
                </div>
              ))
            )}
          </div>
        </DialogContent>
      </Dialog>
    </>
  )
}
