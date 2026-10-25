"use client"

import { type ReactNode, useMemo, useState } from "react"
import { Search, Trash, UserPlus } from "lucide-react"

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
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import {
  acceptInvite,
  cancelInvite,
  declineInvite,
  removeFriend,
  sendFriendRequest,
} from "@/lib/api/friends"
import { sendMessage } from "@/lib/api/messages"
import { searchUsers } from "@/lib/api/users"
import { findChatWithFriendUser } from "@/lib/chat/find-chat-with-friend"
import { notifyError, notifySuccess } from "@/lib/notify"
import { cn } from "@/lib/utils"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from "@/components/ui/tooltip"
import {
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
} from "@/components/ui/input-group"

type FriendsViewProps = {
  className: string
  mobileBackAction?: ReactNode
}

type Tab = "all" | "pending" | "add"

export default function FriendsView({ className, mobileBackAction }: FriendsViewProps) {
  const [tab, setTab] = useState<Tab>("all")
  const [searchValue, setSearchValue] = useState("")
  const [busyId, setBusyId] = useState<string | null>(null)
  const [lookupValue, setLookupValue] = useState("")
  const [lookupResults, setLookupResults] = useState<
    { id: string; name: string }[]
  >([])
  const [lookupBusy, setLookupBusy] = useState(false)
  const [lookupError, setLookupError] = useState("")
  const [openingChatId, setOpeningChatId] = useState<string | null>(null)
  const [removeFriendTarget, setRemoveFriendTarget] = useState<{
    id: string
    name: string
  } | null>(null)

  const friends = useWorkspaceStore((s) => s.friends)
  const incoming = useWorkspaceStore((s) => s.incomingFriendRequests)
  const outgoing = useWorkspaceStore((s) => s.outgoingFriendRequests)
  const chats = useWorkspaceStore((s) => s.chats)
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)

  const normSelf = selfUserId.trim().toLowerCase()
  const existingFriendIds = useMemo(
    () => new Set(friends.map((f) => f.id.trim().toLowerCase())),
    [friends],
  )
  const incomingIds = useMemo(
    () => new Set(incoming.map((u) => u.id.trim().toLowerCase())),
    [incoming],
  )
  const outgoingIds = useMemo(
    () => new Set(outgoing.map((u) => u.id.trim().toLowerCase())),
    [outgoing],
  )

  const filteredFriends = useMemo(() => {
    const q = searchValue.trim().toLowerCase()
    if (!q) return friends
    return friends.filter((f) => f.name.toLowerCase().includes(q))
  }, [friends, searchValue])

  const onlineFriends = filteredFriends

  const stats = {
    all: friends.length,
    pending: incoming.length + outgoing.length,
    add: 0,
  }
  const incomingCount = incoming.length

  const run = async (
    id: string,
    fn: () => Promise<void>,
    successMessage?: string,
  ) => {
    setBusyId(id)
    try {
      await fn()
      await refreshUserWorkspace()
      if (successMessage) notifySuccess(successMessage)
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setBusyId(null)
    }
  }

  const openChatWithFriend = async (friendId: string, friendName: string) => {
    const resolve = () =>
      findChatWithFriendUser(chats, selfUserId, friendId, friendName)

    const existing = resolve()
    if (existing) {
      setSelectedDmChat(existing.chatId)
      return
    }

    setOpeningChatId(friendId)
    try {
      // Backend: chatId = id собеседника создаёт dialogue при первом сообщении (createDialogueIfMissing).
      await sendMessage(friendId, "\u200b", [], { exactText: true })
      await refreshUserWorkspace()
      const created = findChatWithFriendUser(
        useWorkspaceStore.getState().chats,
        selfUserId,
        friendId,
        friendName,
      )
      if (!created) {
        notifyError("Не удалось найти диалог с пользователем")
        return
      }
      setSelectedDmChat(created.chatId)
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Не удалось открыть чат")
    } finally {
      setOpeningChatId(null)
    }
  }

  const performLookup = async () => {
    setLookupError("")
    const q = lookupValue.trim()
    if (!q) {
      setLookupError("Введите имя пользователя")
      return
    }
    setLookupBusy(true)
    try {
      const res = await searchUsers(q)
      const filtered = (res.items ?? []).filter(
        (u) => {
          const id = u.id.trim().toLowerCase()
          if (!id || id === normSelf) return false
          if (existingFriendIds.has(id)) return false
          if (incomingIds.has(id) || outgoingIds.has(id)) return false
          return true
        },
      )
      setLookupResults(filtered)
      if (filtered.length === 0) setLookupError("Ничего не найдено")
    } catch (e) {
      setLookupResults([])
      setLookupError(e instanceof Error ? e.message : "Ошибка поиска")
    } finally {
      setLookupBusy(false)
    }
  }

  const confirmRemoveFriend = async () => {
    if (!removeFriendTarget) return
    const { id } = removeFriendTarget
    setBusyId(id)
    try {
      await removeFriend(id)
      await refreshUserWorkspace()
      setRemoveFriendTarget(null)
      notifySuccess("Пользователь удален из друзей")
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setBusyId(null)
    }
  }

  const handleSendInviteFromLookup = async (userId: string) => {
    setBusyId(userId)
    try {
      await sendFriendRequest(userId)
      setLookupResults((prev) => prev.filter((u) => u.id !== userId))
      await refreshUserWorkspace()
      notifySuccess("Заявка в друзья отправлена")
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setBusyId(null)
    }
  }

  return (
    <section className={className}>
      <header className="flex items-center justify-between border-b border-border px-4 py-3">
        <div className="flex items-center gap-2 text-sm">
          {mobileBackAction}
          <span className="text-lg font-semibold">Друзья</span>
          <Button
            type="button"
            size="lg"
            variant={tab === "all" ? "secondary" : "ghost"}
            onClick={() => setTab("all")}
          >
            Все {stats.all}
          </Button>
          <Button
            type="button"
            size="lg"
            variant={tab === "pending" ? "secondary" : "ghost"}
            onClick={() => setTab("pending")}
          >
            <span>Ожидают</span>{" "}
            <span
              className={cn(
                "inline-flex min-w-5 items-center justify-center rounded-md px-1.5 py-0.5 text-[11px] font-semibold tabular-nums",
                incomingCount > 0
                  ? "bg-[#ed4245] text-white"
                  : "bg-background text-foreground"
              )}
            >
              {stats.pending}
            </span>
          </Button>
          <Tooltip>
            <TooltipTrigger>
              <Button
                type="button"
                size="lg"
                variant={"secondary"}
                onClick={() => setTab("add")}
              >
                <UserPlus />
                <span className="hidden sm:inline">Добавить в друзья</span>
              </Button>
            </TooltipTrigger>
            <TooltipContent>Добавить в друзья</TooltipContent>
          </Tooltip>
        </div>
      </header>

      <div className="grid min-h-0 flex-1 grid-cols-1 gap-0">
        <div className="min-h-0 border-r border-border p-4">
          {tab === "all" ? (
            <div className="flex h-full min-h-0 flex-col">
              <InputGroup className="bg-background">
                <InputGroupInput
                  value={searchValue}
                  onChange={(e) => setSearchValue(e.target.value)}
                  placeholder="Поиск"
                  className="font-semibold text-lg"
                />
                <InputGroupAddon>
                  <Search />
                </InputGroupAddon>
              </InputGroup>
              <div className="mt-3 min-h-0 flex-1 space-y-2 overflow-y-auto pr-1">
                {filteredFriends.length === 0 ? (
                  <p className="text-sm text-muted-foreground">
                    Список друзей пуст.
                  </p>
                ) : (
                  <div className="grid grid-cols-4 gap-2">
                    {filteredFriends.map((f) => (
                      <div
                        key={f.id}
                        className="flex items-center gap-2 rounded-md border border-border/70 bg-background px-3 py-3"
                      >
                        <button
                          type="button"
                          className="min-w-0 flex-1 text-left"
                          aria-label={`Открыть чат с ${f.name}`}
                          disabled={openingChatId === f.id}
                          onClick={() => void openChatWithFriend(f.id, f.name)}
                        >
                          <p className="truncate text-lg font-medium">
                            {f.name}
                          </p>
                        </button>
                        <Tooltip>
                          <TooltipTrigger>
                            <Button
                              type="button"
                              size="icon-sm"
                              variant="ghost"
                              className="text-muted-foreground hover:text-destructive"
                              disabled={busyId === f.id}
                              aria-label={`Удалить из друзей ${f.name}`}
                              onClick={() =>
                                setRemoveFriendTarget({
                                  id: f.id,
                                  name: f.name,
                                })
                              }
                            >
                              <Trash className="size-5" />
                            </Button>
                          </TooltipTrigger>
                          <TooltipContent>Удалить</TooltipContent>
                        </Tooltip>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </div>
          ) : null}

          {tab === "pending" ? (
            <div className="min-h-0 space-y-4">
              <section>
                <p className="mb-2 text-xs font-semibold text-muted-foreground uppercase">
                  Входящие
                </p>
                <div className="space-y-2">
                  {incoming.length === 0 ? (
                    <p className="text-sm text-muted-foreground">
                      Нет входящих заявок
                    </p>
                  ) : (
                    incoming.map((u) => (
                      <div
                        key={u.id}
                        className="flex items-center justify-between gap-2 rounded-md border border-border/70 px-2 py-2"
                      >
                        <span className="truncate text-sm">{u.name}</span>
                        <div className="flex gap-1.5">
                          <Button
                            type="button"
                            size="xs"
                            disabled={busyId === u.id}
                            onClick={() =>
                              void run(
                                u.id,
                                () => acceptInvite(u.id),
                                "Заявка принята"
                              )
                            }
                          >
                            Принять
                          </Button>
                          <Button
                            type="button"
                            size="xs"
                            variant="default"
                            disabled={busyId === u.id}
                            onClick={() =>
                              void run(u.id, () => declineInvite(u.id))
                            }
                          >
                            Отклонить
                          </Button>
                        </div>
                      </div>
                    ))
                  )}
                </div>
              </section>

              <section>
                <p className="mb-2 text-xs font-semibold text-muted-foreground uppercase">
                  Исходящие
                </p>
                <div className="space-y-2">
                  {outgoing.length === 0 ? (
                    <p className="text-sm text-muted-foreground">
                      Нет исходящих заявок
                    </p>
                  ) : (
                    outgoing.map((u) => (
                      <div
                        key={u.id}
                        className="flex items-center justify-between gap-2 rounded-md border border-border/70 px-2 py-2"
                      >
                        <span className="truncate text-sm">{u.name}</span>
                        <Button
                          type="button"
                          size="xs"
                          variant="default"
                          disabled={busyId === u.id}
                          onClick={() =>
                            void run(u.id, () => cancelInvite(u.id))
                          }
                        >
                          Отменить
                        </Button>
                      </div>
                    ))
                  )}
                </div>
              </section>
            </div>
          ) : null}

          {tab === "add" ? (
            <div className="space-y-3">
              <div className="flex gap-2">
                <Input
                  value={lookupValue}
                  onChange={(e) => setLookupValue(e.target.value)}
                  placeholder="Имя пользователя"
                />
                <Button
                  type="button"
                  variant="secondary"
                  disabled={lookupBusy}
                  onClick={() => void performLookup()}
                >
                  {lookupBusy ? "Поиск..." : "Найти"}
                </Button>
              </div>
              {lookupError ? (
                <p className="text-xs text-muted-foreground">{lookupError}</p>
              ) : null}
              <div className="space-y-2">
                {lookupResults.map((u) => (
                  <div
                    key={u.id}
                    className="flex items-center justify-between gap-2 rounded-md border border-border/70 px-2 py-2"
                  >
                    <span className="truncate text-sm">{u.name}</span>
                    <Button
                      type="button"
                      size="xs"
                      disabled={busyId === u.id}
                      onClick={() => void handleSendInviteFromLookup(u.id)}
                    >
                      Добавить
                    </Button>
                  </div>
                ))}
              </div>
            </div>
          ) : null}
        </div>
      </div>

      <Dialog
        open={removeFriendTarget !== null}
        onOpenChange={(open) => {
          if (!open) setRemoveFriendTarget(null)
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Удалить из друзей?</DialogTitle>
            <DialogDescription>
              Пользователь «{removeFriendTarget?.name ?? "…"}» будет удалён из
              списка друзей. Вы сможете снова отправить заявку позже.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter>
            <Button
              type="button"
              variant="default"
              disabled={busyId === removeFriendTarget?.id}
              onClick={() => setRemoveFriendTarget(null)}
            >
              Отмена
            </Button>
            <Button
              type="button"
              variant="destructive"
              disabled={busyId === removeFriendTarget?.id}
              onClick={() => void confirmRemoveFriend()}
            >
              {busyId === removeFriendTarget?.id
                ? "Удаление…"
                : "Удалить из друзей"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </section>
  )
}
