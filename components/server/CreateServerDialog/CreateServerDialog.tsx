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
import { createServer } from "@/lib/api/servers"
import { notifySuccess } from "@/lib/notify"
import { rememberOwnedServer } from "@/lib/server-permissions"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import styles from "./CreateServerDialog.module.css"

type CreateServerDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
}

export default function CreateServerDialog({
  open,
  onOpenChange,
}: CreateServerDialogProps) {
  const [name, setName] = useState("")
  const [createError, setCreateError] = useState("")
  const [creating, setCreating] = useState(false)

  const handleSubmit = async () => {
    setCreateError("")
    const trimmed = name.trim()
    if (!trimmed) {
      setCreateError("Введите название")
      return
    }
    setCreating(true)
    try {
      const created = await createServer(trimmed)
      rememberOwnedServer(created.id)
      await refreshUserWorkspace()
      notifySuccess("Сервер создан")
      setName("")
      onOpenChange(false)
    } catch (e) {
      setCreateError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setCreating(false)
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Сервер</DialogTitle>
          <DialogDescription>Создай новый сервер</DialogDescription>
        </DialogHeader>

        <div className={styles.body}>
          <p className={styles.label}>Создать сервер</p>
          <Input
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="Мой сервер"
            disabled={creating}
          />
          {createError ? <p className={styles.error}>{createError}</p> : null}
        </div>

        <DialogFooter>
          <Button
            type="button"
            variant="default"
            onClick={() => onOpenChange(false)}
            disabled={creating}
          >
            Отмена
          </Button>
          <Button
            type="button"
            onClick={() => void handleSubmit()}
            disabled={creating}
          >
            {creating ? "Создание…" : "Создать"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
