"use client"

import { useChatAlertStore } from "@/hooks/chat/useChatAlertState"
import { useChatInboxStore } from "@/hooks/chat/useChatInboxState"
import { useNavStore } from "@/hooks/nav/useNavState"

export default function ChatAlertsOverlay() {
  const items = useChatAlertStore((s) => s.items)
  const remove = useChatAlertStore((s) => s.remove)
  const markRead = useChatInboxStore((s) => s.markRead)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const setSelectedServerId = useNavStore((s) => s.setSelectedServerId)
  const setSelectedChannel = useNavStore((s) => s.setSelectedChannel)
  const setMainView = useNavStore((s) => s.setMainView)

  if (items.length === 0) return null

  return (
    <div className="pointer-events-none fixed top-3 right-3 z-[120] flex w-[min(92vw,360px)] flex-col gap-2">
      {items.slice(-5).map((item) => (
        <button
          key={item.id}
          type="button"
          className="pointer-events-auto w-full rounded-lg border border-border bg-card/95 px-3 py-2 text-left shadow-lg backdrop-blur hover:bg-accent/50"
          onClick={() => {
            markRead(item.target.kind === "dm" ? item.target.chatId : item.target.channelId)
            if (item.target.kind === "dm") {
              setSelectedDmChat(item.target.chatId)
            } else {
              setMainView("chat")
              setSelectedServerId(item.target.serverId)
              setSelectedChannel(item.target.channelId, "text")
            }
            remove(item.id)
          }}
          onContextMenu={(e) => {
            e.preventDefault()
            remove(item.id)
          }}
          aria-label={`Уведомление: ${item.title}`}
        >
          <p className="truncate text-xs font-semibold text-foreground">{item.title}</p>
          <p className="mt-0.5 truncate text-sm text-muted-foreground">{item.message}</p>
        </button>
      ))}
    </div>
  )
}

