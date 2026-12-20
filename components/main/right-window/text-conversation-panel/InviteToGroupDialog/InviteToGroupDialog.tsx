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
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/Select"
import type { SimpleUserDto } from "@/lib/api/dto"
import styles from "./InviteToGroupDialog.module.css"

type InviteToGroupDialogProps = {
  open: boolean
  inviteUserId: string
  inviteBusy: boolean
  inviteCandidates: SimpleUserDto[]
  onOpenChange: (open: boolean) => void
  onInviteUserIdChange: (userId: string) => void
  onSubmit: () => void
}

export default function InviteToGroupDialog({
  open,
  inviteUserId,
  inviteBusy,
  inviteCandidates,
  onOpenChange,
  onInviteUserIdChange,
  onSubmit,
}: InviteToGroupDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Пригласить в группу</DialogTitle>
          <DialogDescription>
            Выберите друга, которого хотите добавить
          </DialogDescription>
        </DialogHeader>
        <Select
          value={inviteUserId || undefined}
          onValueChange={onInviteUserIdChange}
        >
          <SelectTrigger className={styles["user-select-trigger"]}>
            <SelectValue placeholder="Пользователь..." />
          </SelectTrigger>
          <SelectContent
            position="popper"
            className={styles["user-select-content"]}
          >
            {inviteCandidates.map((friend) => (
              <SelectItem key={friend.id} value={friend.id}>
                {friend.name}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
        {inviteCandidates.length === 0 ? (
          <p className={styles["user-select-list-empty-message"]}>
            Все друзья уже добавлены в эту группу
          </p>
        ) : null}
        <DialogFooter>
          <Button
            type="button"
            variant="default"
            onClick={() => onOpenChange(false)}
            disabled={inviteBusy}
          >
            Отмена
          </Button>
          <Button
            type="button"
            onClick={onSubmit}
            disabled={!inviteUserId || inviteBusy}
          >
            {inviteBusy ? "Добавление..." : "Добавить"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
