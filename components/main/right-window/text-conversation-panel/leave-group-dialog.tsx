"use client"

import { Button } from "@/components/ui/button"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"

type LeaveGroupDialogProps = {
  open: boolean
  leaveBusy: boolean
  onOpenChange: (open: boolean) => void
  onConfirm: () => void
}

export default function LeaveGroupDialog({
  open,
  leaveBusy,
  onOpenChange,
  onConfirm,
}: LeaveGroupDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Выйти из группы?</DialogTitle>
          <DialogDescription>
            После выхода вы перестанете видеть сообщения этой группы, пока вас
            снова не пригласят.
          </DialogDescription>
        </DialogHeader>
        <DialogFooter>
          <Button
            type="button"
            variant="default"
            onClick={() => onOpenChange(false)}
            disabled={leaveBusy}
          >
            Отмена
          </Button>
          <Button
            type="button"
            variant="destructive"
            onClick={onConfirm}
            disabled={leaveBusy}
          >
            {leaveBusy ? "Выход..." : "Выйти"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
