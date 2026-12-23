"use client"

import { useState } from "react"

import { Button } from "@/components/ui/Button"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/Dialog"
import { Input } from "@/components/ui/Input"
import { createTextChannel, createVoiceChannel } from "@/lib/api/channels"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import styles from "./CreateChannelDialog.module.css"

type CreateChannelDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  serverId: string
  kind: "text" | "voice"
}

export default function CreateChannelDialog({
  open,
  onOpenChange,
  serverId,
  kind,
}: CreateChannelDialogProps) {
  const [name, setName] = useState("")
  const [error, setError] = useState("")
  const [loading, setLoading] = useState(false)
  const addChannel = useWorkspaceStore((s) => s.addChannel)

  const handleSubmit = async () => {
    setError("")
    const trimmed = name.trim()
    if (!trimmed) {
      setError("Введите название")
      return
    }
    setLoading(true)
    try {
      const id =
        kind === "text"
          ? await createTextChannel(serverId, trimmed)
          : await createVoiceChannel(serverId, trimmed)
      if (id) {
        addChannel(serverId, { id, name: trimmed, kind })
      } else {
        setError(
          "Канал создан, но API не вернул id. Добавьте канал вручную по id или обновите клиент."
        )
        return
      }
      setName("")
      onOpenChange(false)
    } catch (e) {
      setError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setLoading(false)
    }
  }

  const title = kind === "text" ? "Текстовый канал" : "Голосовой канал"

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>Имя канала</DialogDescription>
        </DialogHeader>
        <Input
          value={name}
          onChange={(e) => setName(e.target.value)}
          placeholder="general"
          disabled={loading}
        />
        {error ? (
          <p className={styles["create-channel-dialog__error"]}>{error}</p>
        ) : null}
        <DialogFooter>
          <Button
            type="button"
            variant="default"
            onClick={() => onOpenChange(false)}
            disabled={loading}
          >
            Отмена
          </Button>
          <Button
            type="button"
            onClick={() => void handleSubmit()}
            disabled={loading}
          >
            {loading ? "Создание…" : "Создать"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
