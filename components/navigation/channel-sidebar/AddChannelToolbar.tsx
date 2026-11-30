"use client"

import { Plus } from "lucide-react"

import { Button } from "@/components/ui/Button"

type AddChannelToolbarProps = {
  busy: boolean
  onAddText: () => void
  onAddVoice: () => void
}

export function ChannelSidebarAddToolbar({ busy, onAddText, onAddVoice }: AddChannelToolbarProps) {
  return (
    <div className="flex flex-wrap gap-1 border-b border-border px-2 py-2">
      <Button
        type="button"
        size="xs"
        variant="default"
        disabled={busy}
        onClick={onAddText}
      >
        <Plus className="size-3" />
        Текст
      </Button>
      <Button
        type="button"
        size="xs"
        variant="default"
        disabled={busy}
        onClick={onAddVoice}
      >
        <Plus className="size-3" />
        Голос
      </Button>
    </div>
  )
}
