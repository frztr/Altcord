"use client"

import { Plus } from "lucide-react"

import { Button } from "@/components/ui/Button"
import styles from "./AddChannelToolbar.module.css"

type AddChannelToolbarProps = {
  busy: boolean
  onAddText: () => void
  onAddVoice: () => void
}

export function ChannelSidebarAddToolbar({
  busy,
  onAddText,
  onAddVoice,
}: AddChannelToolbarProps) {
  return (
    <div className={styles.root}>
      <Button
        type="button"
        size="xs"
        variant="default"
        disabled={busy}
        onClick={onAddText}
      >
        <Plus className={styles.icon} />
        Текст
      </Button>
      <Button
        type="button"
        size="xs"
        variant="default"
        disabled={busy}
        onClick={onAddVoice}
      >
        <Plus className={styles.icon} />
        Голос
      </Button>
    </div>
  )
}
