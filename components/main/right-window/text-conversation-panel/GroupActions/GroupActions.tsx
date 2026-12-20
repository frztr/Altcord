"use client"

import { Button } from "@/components/ui/Button"
import styles from "./GroupActions.module.css"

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
    <div className={styles["group-actions-list"]}>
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