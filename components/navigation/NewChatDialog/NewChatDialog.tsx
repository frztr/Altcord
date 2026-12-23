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
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/Select"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useNavStore } from "@/hooks/nav/useNavState"
import type { SimpleChatDto, SimpleUserDto } from "@/lib/api/dto"
import { createGroupChat } from "@/lib/api/chats"
import { getChatDisplayLabel } from "@/lib/chat/get-chat-display-label"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { cn } from "@/lib/utils"
import styles from "./NewChatDialog.module.css"

type NewChatDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  chats: SimpleChatDto[]
  friends: SimpleUserDto[]
}

type ChatMode = "dialogue" | "group"

export default function NewChatDialog({
  open,
  onOpenChange,
  chats,
  friends,
}: NewChatDialogProps) {
  const [mode, setMode] = useState<ChatMode>("dialogue")
  const [chatId, setChatId] = useState<string>("")
  const [groupParticipantIds, setGroupParticipantIds] = useState<string[]>([])
  const [groupBusy, setGroupBusy] = useState(false)
  const [groupError, setGroupError] = useState("")
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)

  const handleOpen = (o: boolean) => {
    if (!o) {
      setMode("dialogue")
      setChatId("")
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
      prev.includes(userId)
        ? prev.filter((id) => id !== userId)
        : [...prev, userId]
    )
  }

  const handleCreateGroup = async () => {
    setGroupError("")
    setGroupBusy(true)
    try {
      const created = await createGroupChat({
        userIds: groupParticipantIds,
      })
      await refreshUserWorkspace()
      setSelectedDmChat(created.groupId)
      onOpenChange(false)
    } catch (e) {
      setGroupError(
        e instanceof Error ? e.message : "Не удалось создать группу"
      )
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
          <SelectTrigger className={styles["new-chat-dialog-select"]}>
            <SelectValue />
          </SelectTrigger>
          <SelectContent
            position="popper"
            className={styles["new-chat-dialog-select__item-list"]}
          >
            <SelectItem value="dialogue">Открыть существующий чат</SelectItem>
            <SelectItem value="group">Создать группу</SelectItem>
          </SelectContent>
        </Select>

        {mode === "dialogue" ? (
          <>
            <Select value={chatId || undefined} onValueChange={setChatId}>
              <SelectTrigger className={styles["new-chat-dialog-select"]}>
                <SelectValue placeholder="Чат…" />
              </SelectTrigger>
              <SelectContent
                position="popper"
                className={styles["new-chat-dialog-select__item-list"]}
              >
                {chats.map((chat) => (
                  <SelectItem key={chat.chatId} value={chat.chatId}>
                    {getChatDisplayLabel(chat, selfUserId)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
            {chats.length === 0 ? (
              <p className={styles["new-chat-dialog-hint"]}>
                Нет чатов. Они появятся из ответа /users/getInfo.
              </p>
            ) : null}
          </>
        ) : (
          <div className={styles["new-chat-dialog-group"]}>
            <p className={styles["new-chat-dialog-hint"]}>
              Выбери участников группы
            </p>
            <div className={styles["new-chat-dialog-friend-list"]}>
              {friends.length === 0 ? (
                <p className={styles["new-chat-dialog-hint"]}>
                  Нет друзей для выбора
                </p>
              ) : (
                friends.map((f) => {
                  const selected = groupParticipantIds.includes(f.id)
                  return (
                    <button
                      key={f.id}
                      type="button"
                      className={cn(
                        styles["friend-button"],
                        selected
                          ? styles["friend-button--selected"]
                          : styles["friend-button--idle"]
                      )}
                      onClick={() => toggleGroupUser(f.id)}
                    >
                      {selected ? "✓ " : ""}
                      {f.name}
                    </button>
                  )
                })
              )}
            </div>
            {groupError ? (
              <p className={styles["group-error"]}>{groupError}</p>
            ) : null}
          </div>
        )}

        <DialogFooter>
          <Button
            type="button"
            variant="default"
            onClick={() => handleOpen(false)}
          >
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
