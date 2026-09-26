"use client"

import { Button } from "@/components/ui/button"

type GroupActionsProps = {
  inviteBusy: boolean
  leaveBusy: boolean
  onInviteClick: () => void
  onLeaveClick: () => void
}

export default function GroupActions({
  inviteBusy,
  leaveBusy,
  onInviteClick,
  onLeaveClick,
}: GroupActionsProps) {
  return (
    <div className="ml-auto flex items-center gap-2">
      <Button
        type="button"
        size="sm"
        variant="default"
        onClick={onInviteClick}
        disabled={inviteBusy || leaveBusy}
      >
        Пригласить
      </Button>
      <Button
        type="button"
        size="sm"
        variant="destructive"
        onClick={onLeaveClick}
        disabled={inviteBusy || leaveBusy}
      >
        {leaveBusy ? "Выход..." : "Покинуть"}
      </Button>
    </div>
  )
}
