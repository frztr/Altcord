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

import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"

import type { Friend } from "@/app/custom/nav-type"

type NewChatDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  friends: Friend[]
}

export default function NewChatDialog({ open, onOpenChange, friends }: NewChatDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>new chat</DialogTitle>
          <DialogDescription>pick a user</DialogDescription>
        </DialogHeader>
        <Select>
          <SelectTrigger className="h-9 w-9 justify-center rounded-xl p-0 [&_[data-slot=select-value]]:hidden">
            <SelectValue />
          </SelectTrigger>
          <SelectContent position="popper" side="bottom" align="start" className="min-w-44">
            {friends.map((friend) => (
              <SelectItem key={friend.id} value={friend.id}>
                {friend.name}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
            cancel
          </Button>
          <Button type="button">submit</Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
