"use client"

import { type ReactNode, useMemo, useState } from "react"
import { Search, Trash, UserPlus } from "lucide-react"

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
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useNavStore } from "@/hooks/nav/useNavState"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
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
} from "@/components/ui/Tooltip"
import {
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
} from "@/components/ui/InputGroup"
import styles from "./FriendsView.module.css"

type FriendsViewProps = {
  className: string
  mobileBackAction?: ReactNode
}

type Tab = "all" | "pending" | "add"

export default function FriendsView({
  className,
  mobileBackAction,
}: FriendsViewProps) {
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
    [friends]
  )
  const incomingIds = useMemo(
    () => new Set(incoming.map((u) => u.id.trim().toLowerCase())),
    [incoming]
  )
  const outgoingIds = useMemo(
    () => new Set(outgoing.map((u) => u.id.trim().toLowerCase())),
    [outgoing]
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
    successMessage?: string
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
        friendName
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
      const filtered = (res.items ?? []).filter((u) => {
        const id = u.id.trim().toLowerCase()
        if (!id || id === normSelf) return false
        if (existingFriendIds.has(id)) return false
        if (incomingIds.has(id) || outgoingIds.has(id)) return false
        return true
      })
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
    <section className={styles["friends-panel"]}>
      <header className={styles["friends-panel-header"]}>
        {mobileBackAction}
        <span className={styles["friends-panel-header__title"]}>Друзья</span>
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
              styles["pending-badge"],
              incomingCount > 0
                ? styles["pending-badge--alert"]
                : styles["pending-badge--idle"]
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
              <span>Добавить в друзья</span>
            </Button>
          </TooltipTrigger>
          <TooltipContent>Добавить в друзья</TooltipContent>
        </Tooltip>
      </header>

      <div className={styles["friends-panel-content"]}>
        {tab === "all" ? (
          <div className={styles["friends-panel-tab"]}>
            <InputGroup className={styles["friends-panel-search-wrapper"]}>
              <InputGroupInput
                value={searchValue}
                onChange={(e) => setSearchValue(e.target.value)}
                placeholder="Поиск"
                className={styles["friends-panel-search-input"]}
              />
              <InputGroupAddon>
                <Search />
              </InputGroupAddon>
            </InputGroup>
            <div className={styles["friendlist-panel"]}>
              {filteredFriends.length === 0 ? (
                <p className={styles["friendlist-panel-empty-message"]}>
                  Список друзей пуст.
                </p>
              ) : (
                <div className={styles["friendlist-layout"]}>
                  {filteredFriends.map((f) => (
                    <div key={f.id} className={styles["friend-card-wrapper"]}>
                      <button
                        type="button"
                        className={styles["friend-card"]}
                        aria-label={`Открыть чат с ${f.name}`}
                        disabled={openingChatId === f.id}
                        onClick={() => void openChatWithFriend(f.id, f.name)}
                      >
                        <p className={styles["friend-card__username"]}>
                          {f.name}
                        </p>
                      </button>
                      <Tooltip>
                        <TooltipTrigger>
                          <Button
                            type="button"
                            size="icon-sm"
                            variant="ghost"
                            className={
                              styles["friend-card-remove-friend-button"]
                            }
                            disabled={busyId === f.id}
                            aria-label={`Удалить из друзей ${f.name}`}
                            onClick={() =>
                              setRemoveFriendTarget({
                                id: f.id,
                                name: f.name,
                              })
                            }
                          >
                            <Trash
                              className={
                                styles["friend-card-remove-friend-button__icon"]
                              }
                            />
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
          <div className={styles["friends-panel-pending-tab"]}>
            <section>
              <p className={styles["friends-panel-pending-tab-section__title"]}>
                Входящие
              </p>
              <div className={styles["friends-request-list"]}>
                {incoming.length === 0 ? (
                  <p className={styles["friendlist-panel-empty-message"]}>
                    Нет входящих заявок
                  </p>
                ) : (
                  incoming.map((u) => (
                    <div key={u.id} className={styles["friend-request-card"]}>
                      <span className={styles["friend-request-card__username"]}>
                        {u.name}
                      </span>
                      <div
                        className={styles["friend-request-card-actions-list"]}
                      >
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
              <p className={styles["friends-panel-pending-tab-section__title"]}>
                Исходящие
              </p>
              <div className={styles["friends-panel-pending-tab-request-list"]}>
                {outgoing.length === 0 ? (
                  <p className={styles["friendlist-panel-empty-message"]}>
                    Нет исходящих заявок
                  </p>
                ) : (
                  outgoing.map((u) => (
                    <div key={u.id} className={styles["friend-request-card"]}>
                      <span className={styles["friend-request-card__username"]}>
                        {u.name}
                      </span>
                      <Button
                        type="button"
                        size="xs"
                        variant="default"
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
          <div className={styles["friends-panel-add-tab"]}>
            <div className={styles["add-friend-card"]}>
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
              <p className={styles["add-friend-tab-error-message"]}>
                {lookupError}
              </p>
            ) : null}
            <div className={styles["friends-request-list"]}>
              {lookupResults.map((u) => (
                <div key={u.id} className={styles["friend-request-card"]}>
                  <span className={styles["friend-request-card__username"]}>
                    {u.name}
                  </span>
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
