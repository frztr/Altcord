"use client"

import { useMemo, useState } from "react"
import { UserMinus } from "lucide-react"

import { Button } from "@/components/ui/button"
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
import { searchUsers } from "@/lib/api/users"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

type FriendsViewProps = {
  className: string
}

type Tab = "all" | "pending" | "add"

export default function FriendsView({ className }: FriendsViewProps) {
  const [tab, setTab] = useState<Tab>("all")
  const [searchValue, setSearchValue] = useState("")
  const [busyId, setBusyId] = useState<string | null>(null)
  const [lookupValue, setLookupValue] = useState("")
  const [lookupResults, setLookupResults] = useState<
    { id: string; name: string }[]
  >([])
  const [lookupBusy, setLookupBusy] = useState(false)
  const [lookupError, setLookupError] = useState("")

  const friends = useWorkspaceStore((s) => s.friends)
  const incoming = useWorkspaceStore((s) => s.incomingFriendRequests)
  const outgoing = useWorkspaceStore((s) => s.outgoingFriendRequests)
  const chats = useWorkspaceStore((s) => s.chats)
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const setMainView = useNavStore((s) => s.setMainView)

  const normSelf = selfUserId.trim().toLowerCase()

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

  const run = async (id: string, fn: () => Promise<void>) => {
    setBusyId(id)
    try {
      await fn()
      await refreshUserWorkspace()
    } catch (e) {
      alert(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setBusyId(null)
    }
  }

  const openChatWithFriend = (friendId: string) => {
    const chat = chats.find((c) => {
      const users = c.users.map((u) => u.id.trim().toLowerCase())
      return users.includes(friendId.trim().toLowerCase()) && users.includes(normSelf)
    })
    if (!chat) {
      alert("Диалог пока не найден. Сначала откройте чат через кнопку '+' в ЛС.")
      return
    }
    setMainView("chat")
    setSelectedDmChat(chat.chatId)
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
        (u) => u.id.trim().toLowerCase() !== normSelf,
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

  const handleSendInviteFromLookup = async (userId: string) => {
    setBusyId(userId)
    try {
      await sendFriendRequest(userId)
      setLookupResults((prev) => prev.filter((u) => u.id !== userId))
      await refreshUserWorkspace()
    } catch (e) {
      alert(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setBusyId(null)
    }
  }

  return (
    <section className={className}>
      <header className="flex items-center justify-between border-b border-border px-4 py-3">
        <div className="flex items-center gap-2 text-sm">
          <span className="font-semibold">Друзья</span>
          <Button
            type="button"
            size="xs"
            variant={tab === "all" ? "secondary" : "ghost"}
            onClick={() => setTab("all")}
          >
            Все {stats.all}
          </Button>
          <Button
            type="button"
            size="xs"
            variant={tab === "pending" ? "secondary" : "ghost"}
            onClick={() => setTab("pending")}
          >
            Ожидают {stats.pending}
          </Button>
          <Button
            type="button"
            size="xs"
            variant={tab === "add" ? "secondary" : "ghost"}
            onClick={() => setTab("add")}
          >
            Добавить в друзья
          </Button>
        </div>
      </header>

      <div className="grid min-h-0 flex-1 grid-cols-1 gap-0 lg:grid-cols-[1fr_280px]">
        <div className="min-h-0 border-r border-border p-4">
          {tab === "all" ? (
            <div className="flex h-full min-h-0 flex-col">
              <Input
                value={searchValue}
                onChange={(e) => setSearchValue(e.target.value)}
                placeholder="Поиск"
              />
              <div className="mt-3 min-h-0 flex-1 space-y-2 overflow-y-auto pr-1">
                {filteredFriends.length === 0 ? (
                  <p className="text-sm text-muted-foreground">
                    Список друзей пуст.
                  </p>
                ) : (
                  filteredFriends.map((f) => (
                    <div
                      key={f.id}
                      className="flex items-center gap-2 rounded-md border border-border/70 px-2 py-2"
                    >
                      <button
                        type="button"
                        className="min-w-0 flex-1 text-left"
                        aria-label={`Открыть чат с ${f.name}`}
                        onClick={() => openChatWithFriend(f.id)}
                      >
                        <p className="truncate text-sm font-medium">{f.name}</p>
                      </button>
                      <Button
                        type="button"
                        size="icon-xs"
                        variant="ghost"
                        className="text-muted-foreground hover:text-destructive"
                        disabled={busyId === f.id}
                        aria-label={`Удалить из друзей ${f.name}`}
                        onClick={() => {
                          if (!confirm(`Удалить «${f.name}» из друзей?`)) return
                          void run(f.id, () => removeFriend(f.id))
                        }}
                      >
                        <UserMinus className="size-3.5" />
                      </Button>
                    </div>
                  ))
                )}
              </div>
            </div>
          ) : null}

          {tab === "pending" ? (
            <div className="min-h-0 space-y-4">
              <section>
                <p className="mb-2 text-xs font-semibold uppercase text-muted-foreground">
                  Входящие
                </p>
                <div className="space-y-2">
                  {incoming.length === 0 ? (
                    <p className="text-sm text-muted-foreground">Нет входящих заявок</p>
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
                            onClick={() => void run(u.id, () => acceptInvite(u.id))}
                          >
                            Принять
                          </Button>
                          <Button
                            type="button"
                            size="xs"
                            variant="outline"
                            disabled={busyId === u.id}
                            onClick={() => void run(u.id, () => declineInvite(u.id))}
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
                <p className="mb-2 text-xs font-semibold uppercase text-muted-foreground">
                  Исходящие
                </p>
                <div className="space-y-2">
                  {outgoing.length === 0 ? (
                    <p className="text-sm text-muted-foreground">Нет исходящих заявок</p>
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
                          variant="outline"
                          disabled={busyId === u.id}
                          onClick={() => void run(u.id, () => cancelInvite(u.id))}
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

        <aside className="hidden min-h-0 flex-col p-4 lg:flex">
          <p className="mb-2 text-sm font-semibold">Активные контакты</p>
          <div className="space-y-2">
            {onlineFriends.slice(0, 4).map((f) => (
              <button
                key={f.id}
                type="button"
                className="w-full rounded-md border border-border/70 px-3 py-2 text-left text-sm transition-colors hover:bg-accent/40"
                onClick={() => openChatWithFriend(f.id)}
                aria-label={`Открыть чат с ${f.name}`}
              >
                {f.name}
              </button>
            ))}
            {onlineFriends.length === 0 ? (
              <p className="text-sm text-muted-foreground">Сейчас пусто</p>
            ) : null}
          </div>
        </aside>
      </div>
    </section>
  )
}
