"use client"

import { type DragEvent, useCallback, useState } from "react"

import MessageInput from "@/components/chat/message-input"
import MessageList, { type UiMessage } from "@/components/chat/message-list"
import { readStoredMessages, writeStoredMessages } from "@/components/main/right-window/message-storage"
import ForwardDialog from "@/components/main/right-window/text-conversation-panel/forward-dialog"
import UploadOverlay from "@/components/main/right-window/text-conversation-panel/upload-overlay"
import { useConversationMessages } from "@/hooks/chat/use-conversation-messages"
import { useForwardOptions } from "@/hooks/chat/use-forward-options"
import { buildReplyPayload, formatTime } from "@/hooks/chat/message-utils"
import { sendMessage } from "@/lib/api/messages"

type TextConversationPanelProps = {
  title: string
  channelId: string
  selfName: string
  className: string
}

export default function TextConversationPanel({
  title,
  channelId,
  selfName,
  className,
}: TextConversationPanelProps) {
  const {
    visibleMessages,
    restoreScrollDelta,
    autoScrollToBottom,
    sending,
    deleteBusyId,
    handleReachTop,
    handleSend,
    handleDelete,
    handleEdit,
    setListContainer,
  } = useConversationMessages({ channelId, selfName })

  const [showUploadOverlay, setShowUploadOverlay] = useState(false)
  const [forwardOpen, setForwardOpen] = useState(false)
  const [forwardMessage, setForwardMessage] = useState<UiMessage | null>(null)
  const [forwardTarget, setForwardTarget] = useState<string>("")
  const [forwarding, setForwarding] = useState(false)
  const [replyMessage, setReplyMessage] = useState<UiMessage | null>(null)
  const [droppedFiles, setDroppedFiles] = useState<File[]>([])
  const [dropEventId, setDropEventId] = useState(0)
  const forwardOptions = useForwardOptions()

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
      alert("Не удалось определить канал/чат для пересылки")
      return
    }
    setForwarding(true)
    try {
      await sendMessage(targetChatId, forwardMessage.text)
      const targetCached = readStoredMessages(targetChatId)
      writeStoredMessages(targetChatId, [
        ...targetCached,
        {
          id: `local-forward-${crypto.randomUUID()}`,
          author: selfName,
          text: forwardMessage.text,
          time: formatTime(new Date()),
          deletable: true,
          forwarded: true,
        },
      ])
      setForwardOpen(false)
      setForwardMessage(null)
      setForwardTarget("")
    } catch (e) {
      const base = e instanceof Error ? e.message : "Не удалось переслать"
      alert(`${base}\nЦель: ${targetChatId}`)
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

  return (
    <section
      className={`relative ${className}`}
      onDragEnter={handleDragEnter}
      onDragOver={handleDragOver}
      onDragLeave={handleDragLeave}
      onDrop={handleDrop}
    >
      <div className="border-b border-border px-4 py-3 text-sm font-medium">
        {title}
      </div>
      <MessageList
        messages={visibleMessages}
        onDelete={(id) => void handleDelete(id)}
        onEdit={handleEdit}
        onReply={(m) => void handleReply(m)}
        onForward={(m) => void handleForward(m)}
        deleteBusyId={deleteBusyId}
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
          // Только файлы без подписи: на сервер уходит пустой text (без [reply-meta]),
          // бэкенд не трогаем. Ответ с подписью к файлу — reply остаётся в payload.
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
    </section>
  )
}
