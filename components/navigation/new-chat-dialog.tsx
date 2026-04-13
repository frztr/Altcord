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
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Input } from "@/components/ui/input"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import type { SimpleChatDto, SimpleUserDto } from "@/lib/api/dto"
import { createGroupChat } from "@/lib/api/chats"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

type NewChatDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  chats: SimpleChatDto[]
  friends: SimpleUserDto[]
}

type ChatMode = "dialogue" | "group"

function chatLabel(chat: SimpleChatDto, normalizedSelfUserId: string): string {
  const names = chat.users
    .filter((u) => u.id.trim().toLowerCase() !== normalizedSelfUserId)
    .map((u) => u.name)
    .join(", ")
  return names || chat.chatId.slice(0, 8)
}

export default function NewChatDialog({
  open,
  onOpenChange,
  chats,
  friends,
}: NewChatDialogProps) {
  const [mode, setMode] = useState<ChatMode>("dialogue")
  const [chatId, setChatId] = useState<string>("")
  const [groupTitle, setGroupTitle] = useState("")
  const [groupParticipantIds, setGroupParticipantIds] = useState<string[]>([])
  const [groupBusy, setGroupBusy] = useState(false)
  const [groupError, setGroupError] = useState("")
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const normalizedSelfUserId = selfUserId.trim().toLowerCase()
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)

  const handleOpen = (o: boolean) => {
    if (!o) {
      setMode("dialogue")
      setChatId("")
      setGroupTitle("")
      setGroupParticipantIds([])
      setGroupError("")
    }
    onOpenChange(o)
  }

  const handleSubmit = () => {
    if (!chatId) return
    setSelectedDmChat(chatId)
    setChatId("")
    onOpenChange(false)
  }

  const toggleGroupUser = (userId: string) => {
    setGroupParticipantIds((prev) =>
      prev.includes(userId) ? prev.filter((id) => id !== userId) : [...prev, userId],
    )
  }

  const handleCreateGroup = async () => {
    setGroupError("")
    setGroupBusy(true)
    try {
      const created = await createGroupChat({
        title: groupTitle,
        userIds: groupParticipantIds,
      })
      await refreshUserWorkspace()
      setSelectedDmChat(created.chatId)
      onOpenChange(false)
    } catch (e) {
      setGroupError(e instanceof Error ? e.message : "Не удалось создать группу")
    } finally {
      setGroupBusy(false)
    }
  }

  return (
    <Dialog open={open} onOpenChange={handleOpen}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Открыть чат</DialogTitle>
          <DialogDescription>
            Выберите существующий чат или подготовьте создание группы
          </DialogDescription>
        </DialogHeader>

        <Select value={mode} onValueChange={(v) => setMode(v as ChatMode)}>
          <SelectTrigger className="w-full">
            <SelectValue />
          </SelectTrigger>
          <SelectContent position="popper" className="min-w-44">
            <SelectItem value="dialogue">Открыть существующий чат</SelectItem>
            <SelectItem value="group">Создать группу (каркас)</SelectItem>
          </SelectContent>
        </Select>

        {mode === "dialogue" ? (
          <>
            <Select value={chatId || undefined} onValueChange={setChatId}>
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Чат…" />
              </SelectTrigger>
              <SelectContent position="popper" className="min-w-44">
                {chats.map((chat) => (
                  <SelectItem key={chat.chatId} value={chat.chatId}>
                    {chatLabel(chat, normalizedSelfUserId)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
            {chats.length === 0 ? (
              <p className="text-xs text-muted-foreground">
                Нет чатов. Они появятся из ответа /users/getInfo.
              </p>
            ) : null}
          </>
        ) : (
          <div className="space-y-2">
            <Input
              value={groupTitle}
              onChange={(e) => setGroupTitle(e.target.value)}
              placeholder="Название группы"
              disabled={groupBusy}
            />
            <p className="text-xs text-muted-foreground">
              Выбери участников группы
            </p>
            <div className="max-h-44 space-y-1 overflow-y-auto rounded-md border border-border p-2">
              {friends.length === 0 ? (
                <p className="text-xs text-muted-foreground">Нет друзей для выбора</p>
              ) : (
                friends.map((f) => {
                  const selected = groupParticipantIds.includes(f.id)
                  return (
                    <button
                      key={f.id}
                      type="button"
                      className={`w-full rounded px-2 py-1 text-left text-sm ${
                        selected ? "bg-primary/15 text-foreground" : "hover:bg-accent/40"
                      }`}
                      onClick={() => toggleGroupUser(f.id)}
                    >
                      {selected ? "✓ " : ""}{f.name}
                    </button>
                  )
                })
              )}
            </div>
            {groupError ? <p className="text-xs text-destructive">{groupError}</p> : null}
          </div>
        )}

        <DialogFooter>
          <Button type="button" variant="outline" onClick={() => handleOpen(false)}>
            Отмена
          </Button>
          {mode === "dialogue" ? (
            <Button type="button" onClick={handleSubmit} disabled={!chatId}>
              Открыть
            </Button>
          ) : (
            <Button
              type="button"
              onClick={() => void handleCreateGroup()}
              disabled={groupBusy}
            >
              {groupBusy ? "Создание…" : "Создать группу"}
            </Button>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
