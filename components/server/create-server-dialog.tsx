"use client"

import { useState } from "react"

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
import { createServer } from "@/lib/api/servers"
import { notifySuccess } from "@/lib/notify"
import { rememberOwnedServer } from "@/lib/server-permissions"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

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

        <div className="space-y-2">
          <p className="text-sm font-medium">Создать сервер</p>
          <Input
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="Мой сервер"
            disabled={creating}
          />
          {createError ? (
            <p className="text-sm text-destructive">{createError}</p>
          ) : null}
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
