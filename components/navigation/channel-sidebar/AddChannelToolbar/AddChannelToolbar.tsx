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
    <div className={styles["channel-controls"]}>
      <button
        className={styles["channel-add-button"]}
        type="button"
        disabled={busy}
        onClick={onAddText}
      >
        <Plus className={styles["channel-add-button__icon"]} />
        Текст
      </button>
      <button
        className={styles["channel-add-button"]}
        type="button"
        disabled={busy}
        onClick={onAddVoice}
      >
        <Plus className={styles["channel-add-button__icon"]} />
        Голос
      </button>
    </div>
  )
}
