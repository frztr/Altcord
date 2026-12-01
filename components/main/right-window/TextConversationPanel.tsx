"use client"

import { randomUUID } from "@/lib/random-id"

import { type DragEvent, type ReactNode, useCallback, useEffect, useMemo, useState } from "react"

import MessageInput from "@/components/chat/message-list/MessageInput/MessageInput"
import MessageList, { type UiMessage } from "@/components/chat/message-list/MessageList/MessageList"
import { readStoredMessages, writeStoredMessages } from "./message-storage"
import ForwardDialog from "./text-conversation-panel/ForwardDialog"
import GroupActions from "./text-conversation-panel/GroupActions"
import InviteToGroupDialog from "./text-conversation-panel/InviteToGroupDialog"
import LeaveGroupDialog from "./text-conversation-panel/LeaveGroupDialog"
import UploadOverlay from "./text-conversation-panel/UploadOverlay"
import { useConversationMessages } from "@/hooks/chat/use-conversation-messages"
import { useForwardOptions } from "@/hooks/chat/use-forward-options"
import { buildForwardPayloadWithAuthor, buildReplyPayload, formatTime } from "@/hooks/chat/message-utils"
import { sendMessage, deleteMessage } from "@/lib/api/messages"
import { fetchServerInfo } from "@/lib/api/servers"
import { addUserToGroup, leaveGroupChat } from "@/lib/api/chats"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { cn } from "@/lib/utils"
import { notifyError } from "@/lib/notify"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import ServerMembersPanel from "./ServerMembersPanel"

import type { ServerMemberDto, SimpleUserDto } from "@/lib/api/dto"
type TextConversationPanelProps = {
  title: string
  channelId: string
  selfName: string
  className: string
  groupMembers?: SimpleUserDto[]
  mobileBackAction?: ReactNode
  /** Рядом с голосом: без колонки участников, стили под тёмную панель. */
  embedMode?: boolean
}



export default function TextConversationPanel({
  title,
  channelId,
  selfName,
  className,
  groupMembers = [],
  mobileBackAction,
  embedMode = false,
}: TextConversationPanelProps) {
  const {
    visibleMessages,
    restoreScrollDelta,
    autoScrollToBottom,
    sending,
    handleReachTop,
    handleSend,
    setListContainer,
    removeMessageLocally,
  } = useConversationMessages({ channelId, selfName })

  const [showUploadOverlay, setShowUploadOverlay] = useState(false)
  const [forwardOpen, setForwardOpen] = useState(false)
  const [forwardMessage, setForwardMessage] = useState<UiMessage | null>(null)
  const [forwardTarget, setForwardTarget] = useState<string>("")
  const [forwarding, setForwarding] = useState(false)
  const [replyMessage, setReplyMessage] = useState<UiMessage | null>(null)
  const [droppedFiles, setDroppedFiles] = useState<File[]>([])
  const [dropEventId, setDropEventId] = useState(0)
  const [inviteOpen, setInviteOpen] = useState(false)
  const [inviteUserId, setInviteUserId] = useState("")
  const [inviteBusy, setInviteBusy] = useState(false)
  const [leaveConfirmOpen, setLeaveConfirmOpen] = useState(false)
  const [leaveBusy, setLeaveBusy] = useState(false)
  const forwardOptions = useForwardOptions()
  const selectedServerId = useNavStore((s) => s.selectedServerId)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const serverInfoById = useWorkspaceStore((s) => s.serverInfoById)
  const friends = useWorkspaceStore((s) => s.friends)
  const setServerMembers = useWorkspaceStore((s) => s.setServerMembers)

  const members = selectedServerId ? (serverInfoById[selectedServerId]?.members ?? []) : []
  const groupChatMembers: ServerMemberDto[] = groupMembers.map((member) => ({
    id: member.id,
    name: member.name,
    avatar: null,
    isOnline: false,
  }))
  const sideMembers = selectedServerId ? members : groupChatMembers
  const sideTitle = selectedServerId ? "Участники сервера" : "Участники группы"
  const isGroupChat = !selectedServerId && groupMembers.length > 0
  const shouldShowMembersPanel =
    !embedMode && (Boolean(selectedServerId) || isGroupChat)
  const inviteCandidates = useMemo(() => {
    const memberIds = new Set(groupMembers.map((m) => m.id.toLowerCase()))
    return friends.filter((f) => !memberIds.has(f.id.toLowerCase()))
  }, [friends, groupMembers])

  useEffect(() => {
    if (!selectedServerId) return
    void fetchServerInfo(selectedServerId)
      .then((info) => {
        setServerMembers(selectedServerId, info.members ?? [], info.voiceClientsByChannelId ?? {})
      })
      .catch(() => {
        console.error("Не удалось загрузить данные сервера")
      })
  }, [selectedServerId, setServerMembers])

  const isFilesDrag = (e: DragEvent) =>
    Array.from(e.dataTransfer?.types ?? []).includes("Files")

  const handleDragEnter = (e: DragEvent) => {
    if (!isFilesDrag(e)) return
    e.preventDefault()
    setShowUploadOverlay(true)
  }

  const handleDragOver = (e: DragEvent) => {
    if (!isFilesDrag(e)) return
    e.preventDefault()
    if (!showUploadOverlay) setShowUploadOverlay(true)
  }

  const handleDragLeave = (e: DragEvent) => {
    if (!isFilesDrag(e)) return
    e.preventDefault()
    setShowUploadOverlay(false)
  }

  const handleDrop = (e: DragEvent) => {
    if (!isFilesDrag(e)) return
    e.preventDefault()
    e.stopPropagation()
    setShowUploadOverlay(false)
    const incoming = Array.from(e.dataTransfer.files ?? [])
    if (incoming.length === 0) return
    setDroppedFiles(incoming)
    setDropEventId((id) => id + 1)
  }

  const handleForward = useCallback((message: UiMessage) => {
    setForwardMessage(message)
    setForwardTarget("")
    setForwardOpen(true)
  }, [])

  const handleReply = useCallback((message: UiMessage) => {
    setReplyMessage(message)
  }, [])

  const selfId = useAuthStore((s) => s.user?.id ?? "")

  const handleDelete = useCallback(async (message: UiMessage) => {
    if (!message.id) return
    if (!message.fromUserId) return
    if (message.fromUserId.trim().toLowerCase() !== selfId.trim().toLowerCase()) return
    try {
      await deleteMessage(message.id)
      removeMessageLocally(message.id)
    } catch (e) {
      const base = e instanceof Error ? e.message : "Не удалось удалить сообщение"
      notifyError(base)
    }
  }, [removeMessageLocally, selfId])

  const submitForward = useCallback(async () => {
    if (!forwardMessage || !forwardTarget) return
    const selected = [...forwardOptions.serverOptions, ...forwardOptions.userOptions]
      .find((x) => x.key === forwardTarget)
    const fallbackChatId = forwardTarget.startsWith("server:")
      ? forwardTarget.split(":").at(2)
      : forwardTarget.startsWith("user:")
        ? forwardTarget.split(":").at(1)
        : undefined
    const targetChatId = selected?.chatId ?? fallbackChatId
    if (!targetChatId) {
      notifyError("Не удалось определить канал или чат для пересылки")
      return
    }
    setForwarding(true)
    try {
      const payload = buildForwardPayloadWithAuthor(forwardMessage.author, forwardMessage.text)
      await sendMessage(targetChatId, payload, [], { exactText: true })
      const targetCached = readStoredMessages(targetChatId)
      writeStoredMessages(targetChatId, [
        ...targetCached,
        {
          id: `local-forward-${randomUUID()}`,
          author: selfName,
          text: forwardMessage.text,
          time: formatTime(new Date()),
          sentAt: new Date().toISOString(),
          forwarded: true,
          forwardedFromAuthor: forwardMessage.author,
        },
      ])
      setForwardOpen(false)
      setForwardMessage(null)
      setForwardTarget("")
    } catch (e) {
      const base = e instanceof Error ? e.message : "Не удалось переслать"
      notifyError(`${base}. Цель: ${targetChatId}`)
    } finally {
      setForwarding(false)
    }
  }, [forwardMessage, forwardOptions.serverOptions, forwardOptions.userOptions, forwardTarget, selfName])

  const handleForwardOpenChange = useCallback((open: boolean) => {
    setForwardOpen(open)
    if (!open) {
      setForwardTarget("")
      setForwardMessage(null)
    }
  }, [])

  const handleInviteToGroup = useCallback(async () => {
    if (!inviteUserId) return
    setInviteBusy(true)
    try {
      await addUserToGroup({ groupId: channelId, userId: inviteUserId })
      await refreshUserWorkspace()
      setInviteOpen(false)
      setInviteUserId("")
    } catch (e) {
      const msg = e instanceof Error ? e.message : "Не удалось пригласить пользователя в группу"
      notifyError(msg)
    } finally {
      setInviteBusy(false)
    }
  }, [channelId, inviteUserId])

  const handleLeaveGroup = useCallback(async () => {
    setLeaveBusy(true)
    try {
      await leaveGroupChat({ groupId: channelId })
      await refreshUserWorkspace()
      setLeaveConfirmOpen(false)
      setSelectedDmChat(null)
    } catch (e) {
      const msg = e instanceof Error ? e.message : "Не удалось покинуть группу"
      notifyError(msg)
    } finally {
      setLeaveBusy(false)
    }
  }, [channelId, setSelectedDmChat])

  return (
    <section
      className={`relative flex min-h-0 flex-col ${className}`}
      onDragEnter={handleDragEnter}
      onDragOver={handleDragOver}
      onDragLeave={handleDragLeave}
      onDrop={handleDrop}
    >
      <div
        className="relative min-h-0"
        onDragEnter={handleDragEnter}
        onDragOver={handleDragOver}
        onDragLeave={handleDragLeave}
        onDrop={handleDrop}
      ></div>
      <div
        className={cn(
          "flex items-center gap-2 border-b px-4 py-3 text-sm font-medium",
          embedMode ? "border-black/40 backdrop-blur-2xl" : "border-border",
        )}
      >
        {!embedMode ? mobileBackAction : null}
        <span className="min-w-0 flex-1 truncate">{title}</span>
        {isGroupChat ? (
          <GroupActions
            inviteBusy={inviteBusy}
            leaveBusy={leaveBusy}
            onInviteClick={() => setInviteOpen(true)}
            onLeaveClick={() => setLeaveConfirmOpen(true)}
          />
        ) : null}
      </div>
      <div
        className={cn(
          "grid min-h-0 flex-1 grid-cols-1",
          shouldShowMembersPanel && "lg:grid-cols-[minmax(0,1fr)_280px]",
        )}
      >
        <div className="flex min-h-0 flex-col">
          <MessageList
            key={channelId}
            messages={visibleMessages}
            onReply={(m) => void handleReply(m)}
            onForward={(m) => void handleForward(m)}
            onDelete={(m) => void handleDelete(m)}
            onReachTop={handleReachTop}
            onContainerReady={setListContainer}
            restoreScrollDelta={restoreScrollDelta}
            autoScrollToBottom={autoScrollToBottom}
          />
          {replyMessage ? (
            <div className="mx-3 mb-2 rounded-md border border-border bg-muted/40 px-3 py-2 text-xs">
              <div className="mb-1 flex items-center justify-between gap-2">
                <span className="text-muted-foreground">Ответ на {replyMessage.author}</span>
                <button
                  type="button"
                  className="text-muted-foreground hover:text-foreground"
                  onClick={() => setReplyMessage(null)}
                  aria-label="Отменить ответ"
                >
                  ✕
                </button>
              </div>
              <p className="line-clamp-2 whitespace-pre-wrap break-words text-foreground/80">
                {replyMessage.text}
              </p>
            </div>
          ) : null}
          <MessageInput
            onSend={(t, files) => {
              const trimmed = t.trim()
              const hasFiles = (files?.length ?? 0) > 0
              const payload = buildReplyPayload(
                hasFiles && !trimmed
                  ? null
                  : replyMessage
                    ? {
                        id: replyMessage.id,
                        author: replyMessage.author,
                        text: replyMessage.text,
                      }
                    : null,
                t,
              )
              setReplyMessage(null)
              return handleSend(payload, files ?? [])
            }}
            disabled={sending}
            droppedFiles={droppedFiles}
            dropEventId={dropEventId}
          />
        </div>
        {shouldShowMembersPanel ? (
          <aside className="hidden border-l border-border bg-muted/20 p-3 lg:block">
            <ServerMembersPanel title={sideTitle} members={sideMembers} />
          </aside>
        ) : null}
      </div>
      {showUploadOverlay ? <UploadOverlay /> : null}
      <ForwardDialog
        open={forwardOpen}
        forwarding={forwarding}
        target={forwardTarget}
        options={forwardOptions}
        onTargetChange={setForwardTarget}
        onOpenChange={handleForwardOpenChange}
        onSubmit={() => void submitForward()}
      />
      <InviteToGroupDialog
        open={inviteOpen}
        inviteUserId={inviteUserId}
        inviteBusy={inviteBusy}
        inviteCandidates={inviteCandidates}
        onOpenChange={(open) => {
          setInviteOpen(open)
          if (!open) setInviteUserId("")
        }}
        onInviteUserIdChange={setInviteUserId}
        onSubmit={() => void handleInviteToGroup()}
      />
      <LeaveGroupDialog
        open={leaveConfirmOpen}
        leaveBusy={leaveBusy}
        onOpenChange={(open) => {
          if (leaveBusy) return
          setLeaveConfirmOpen(open)
        }}
        onConfirm={() => void handleLeaveGroup()}
      />


    </section>
  )
}
