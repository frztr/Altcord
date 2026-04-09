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
import { Label } from "@/components/ui/label"
import { sendFriendRequest } from "@/lib/api/friends"
import { searchUsers } from "@/lib/api/users"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import type { SimpleUserDto } from "@/lib/api/dto"

type AddFriendDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
}

export default function AddFriendDialog({ open, onOpenChange }: AddFriendDialogProps) {
  const [userId, setUserId] = useState("")
  const [searchQuery, setSearchQuery] = useState("")
  const [searchHits, setSearchHits] = useState<SimpleUserDto[]>([])
  const [error, setError] = useState("")
  const [loading, setLoading] = useState(false)
  const [searching, setSearching] = useState(false)

  const resetForms = () => {
    setUserId("")
    setSearchQuery("")
    setSearchHits([])
    setError("")
  }

  const handleSubmitById = async () => {
    setError("")
    const id = userId.trim()
    if (!id) {
      setError("Укажите id пользователя")
      return
    }
    setLoading(true)
    try {
      await sendFriendRequest(id)
      await refreshUserWorkspace()
      resetForms()
      onOpenChange(false)
    } catch (e) {
      setError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setLoading(false)
    }
  }

  const handleSearch = async () => {
    setError("")
    const q = searchQuery.trim()
    if (!q) {
      setError("Введите имя для поиска")
      return
    }
    setSearching(true)
    try {
      const res = await searchUsers(q)
      setSearchHits(res.items)
      if (res.items.length === 0) setError("Никого не найдено")
    } catch (e) {
      setError(e instanceof Error ? e.message : "Ошибка поиска")
      setSearchHits([])
    } finally {
      setSearching(false)
    }
  }

  const inviteFromSearch = async (id: string) => {
    setLoading(true)
    setError("")
    try {
      await sendFriendRequest(id)
      await refreshUserWorkspace()
      resetForms()
      onOpenChange(false)
    } catch (e) {
      setError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setLoading(false)
    }
  }

  return (
    <Dialog
      open={open}
      onOpenChange={(o) => {
        if (!o) resetForms()
        onOpenChange(o)
      }}
    >
      <DialogContent className="max-h-[min(90vh,560px)] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>Добавить в друзья</DialogTitle>
          <DialogDescription>
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-4">
          <div className="space-y-2">
            <Label htmlFor="friend-id">Id пользователя</Label>
            <Input
              id="friend-id"
              placeholder="uuid"
              value={userId}
              onChange={(e) => setUserId(e.target.value)}
              disabled={loading}
            />
            <Button
              type="button"
              className="w-full"
              onClick={() => void handleSubmitById()}
              disabled={loading}
            >
              Отправить заявку по id
            </Button>
          </div>

          <div className="space-y-2 border-t border-border pt-4">
            <Label htmlFor="friend-search">Поиск по имени</Label>
            <div className="flex gap-2">
              <Input
                id="friend-search"
                placeholder="username"
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                disabled={searching || loading}
              />
              <Button
                type="button"
                variant="secondary"
                onClick={() => void handleSearch()}
                disabled={searching || loading}
              >
                {searching ? "…" : "Найти"}
              </Button>
            </div>
            {searchHits.length > 0 ? (
              <ul className="max-h-40 space-y-1 overflow-y-auto rounded-md border border-border p-2">
                {searchHits.map((u) => (
                  <li
                    key={u.id}
                    className="flex items-center justify-between gap-2 text-sm"
                  >
                    <span className="truncate">{u.name}</span>
                    <Button
                      type="button"
                      size="xs"
                      disabled={loading}
                      onClick={() => void inviteFromSearch(u.id)}
                    >
                      Заявка
                    </Button>
                  </li>
                ))}
              </ul>
            ) : null}
          </div>
        </div>

        {error ? <p className="text-sm text-destructive">{error}</p> : null}

        <DialogFooter>
          <Button
            type="button"
            variant="outline"
            onClick={() => onOpenChange(false)}
            disabled={loading}
          >
            Закрыть
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
