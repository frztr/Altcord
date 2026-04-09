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
import { Input } from "@/components/ui/input"

type AddFriendDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
}

export default function AddFriendDialog({ open, onOpenChange }: AddFriendDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Добавить в друзья</DialogTitle>
          <DialogDescription>
            id пользователя
          </DialogDescription>
        </DialogHeader>
        <Input placeholder="id" />
        <DialogFooter>
          <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
            Отмена
          </Button>
          <Button type="button">Ок</Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
