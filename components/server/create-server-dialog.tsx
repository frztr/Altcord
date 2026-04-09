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
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "../../hooks/workspace/workspace-store"
import { createServer, joinServerByLink } from "@/lib/api/servers"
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
  const [inviteLinkId, setInviteLinkId] = useState("")
  const [createError, setCreateError] = useState("")
  const [joinError, setJoinError] = useState("")
  const [creating, setCreating] = useState(false)
  const [joining, setJoining] = useState(false)

  const handleSubmit = async () => {
    setCreateError("")
    const trimmed = name.trim()
    if (!trimmed) {
      setCreateError("Введите название")
      return
    }
    setCreating(true)
    try {
      await createServer(trimmed)
      await refreshUserWorkspace()
      setName("")
      setInviteLinkId("")
      onOpenChange(false)
    } catch (e) {
      setCreateError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setCreating(false)
    }
  }

  const handleJoin = async () => {
    setJoinError("")
    const trimmed = inviteLinkId.trim()
    if (!trimmed) {
      setJoinError("Введите inviteLinkId")
      return
    }
    setJoining(true)
    try {
      const beforeIds = new Set(useWorkspaceStore.getState().servers.map((s) => s.id))
      await joinServerByLink(trimmed)
      await refreshUserWorkspace()
      const afterServers = useWorkspaceStore.getState().servers
      const joined = afterServers.find((s) => !beforeIds.has(s.id))
      if (joined) {
        useNavStore.getState().setSelectedServerId(joined.id)
      }
      setInviteLinkId("")
      setName("")
      onOpenChange(false)
    } catch (e) {
      setJoinError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setJoining(false)
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Сервер</DialogTitle>
          <DialogDescription>
            Создай новый сервер или присоединись по inviteLinkId
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-2">
          <p className="text-sm font-medium">Создать сервер</p>
          <Input
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="Мой сервер"
            disabled={creating || joining}
          />
          {createError ? <p className="text-sm text-destructive">{createError}</p> : null}
        </div>

        <div className="h-px w-full bg-border" />

        <div className="space-y-2">
          <p className="text-sm font-medium">Присоединиться по инвайту</p>
          <Input
            value={inviteLinkId}
            onChange={(e) => setInviteLinkId(e.target.value)}
            placeholder="inviteLinkId"
            disabled={creating || joining}
          />
          {joinError ? <p className="text-sm text-destructive">{joinError}</p> : null}
        </div>

        <DialogFooter>
          <Button
            type="button"
            variant="outline"
            onClick={() => onOpenChange(false)}
            disabled={creating || joining}
          >
            Отмена
          </Button>
          <Button type="button" onClick={() => void handleJoin()} disabled={creating || joining}>
            {joining ? "Подключение…" : "Присоединиться"}
          </Button>
          <Button type="button" onClick={() => void handleSubmit()} disabled={creating || joining}>
            {creating ? "Создание…" : "Создать"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
