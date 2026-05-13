"use client"

import { useEffect, useMemo, useState } from "react"
import { useRouter } from "next/navigation"
import { useTheme } from "next-themes"

import UserPresenceBar from "@/components/layout/user-presence-bar"
import MainMenu from "@/components/navigation/main-menu"
import ChannelSidebar from "@/components/navigation/channel-sidebar"
import NewChatsFriends from "@/components/navigation/new-chats-friends"
import ServerRail from "@/components/navigation/server-rail"
import CreateServerDialog from "@/components/server/create-server-dialog"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useChatInboxStore } from "@/hooks/chat/chat-inbox-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { mergeActiveVoiceChannelIds } from "@/lib/voice/active-voice"

export default function LeftWindow() {
  const selectedServerId = useNavStore((s) => s.selectedServerId)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const selectedChannelKind = useNavStore((s) => s.selectedChannelKind)
  const setSelectedServerId = useNavStore((s) => s.setSelectedServerId)
  const setSelectedChannel = useNavStore((s) => s.setSelectedChannel)
  const menuValue = useNavStore((s) => s.menuValue)
  const setMenuValue = useNavStore((s) => s.setMenuValue)
  const resetNavigation = useNavStore((s) => s.resetNavigation)
  const servers = useWorkspaceStore((s) => s.servers)
  const chats = useWorkspaceStore((s) => s.chats)
  const channelsByServerId = useWorkspaceStore((s) => s.channelsByServerId)
  const serverInfoById = useWorkspaceStore((s) => s.serverInfoById)
  const unreadByChatId = useChatInboxStore((s) => s.unreadByChatId)
  const incomingFriendRequests = useWorkspaceStore((s) => s.incomingFriendRequests)
  const resetWorkspace = useWorkspaceStore((s) => s.reset)
  const logout = useAuthStore((state) => state.logout)
  const username = useAuthStore((s) => s.user?.username ?? "…")
  const { resolvedTheme, setTheme } = useTheme()
  const router = useRouter()
  const [createServerOpen, setCreateServerOpen] = useState(false)

  const serverItems = useMemo(
    () =>
      servers.map((s) => ({
        id: s.id,
        label: s.name.slice(0, 2).toUpperCase(),
      })),
    [servers],
  )

  const selectedServer = servers.find((s) => s.id === selectedServerId)
  const unreadDialogsCount = useMemo(
    () =>
      chats.filter((chat) => {
        const key = chat.chatId.trim().toLowerCase()
        return (unreadByChatId[key] ?? 0) > 0
      }).length,
    [chats, unreadByChatId],
  )
  const incomingFriendRequestCount = incomingFriendRequests.length
  const unreadServerCountById = useMemo(() => {
    const out: Record<string, number> = {}
    for (const server of servers) {
      const channels = channelsByServerId[server.id] ?? []
      const unreadCount = channels
        .filter((channel) => channel.kind === "text")
        .reduce((sum, channel) => {
          const key = channel.id.trim().toLowerCase()
          return sum + (unreadByChatId[key] ?? 0)
        }, 0)
      out[server.id] = unreadCount
    }
    return out
  }, [channelsByServerId, servers, unreadByChatId])
  const activeServerIds = useMemo(() => {
    const ids = new Set<string>()
    for (const server of servers) {
      const info = serverInfoById[server.id]
      const members = info?.members ?? []
      if (mergeActiveVoiceChannelIds(members, info?.voiceClientsByChannelId).size > 0) {
        ids.add(server.id)
      }
    }
    return ids
  }, [serverInfoById, servers])

  useEffect(() => {
    if (!selectedServerId) return
    const channels = channelsByServerId[selectedServerId] ?? []

    if (selectedChannelId && selectedChannelKind) {
      const ok = channels.some((c) => c.id === selectedChannelId && c.kind === selectedChannelKind)
      if (ok) return
    }

    const saved = useNavStore.getState().lastChannelByServerId[selectedServerId]
    if (saved) {
      const savedOk = channels.some((c) => c.id === saved.channelId && c.kind === saved.kind)
      if (savedOk) {
        if (selectedChannelId !== saved.channelId || selectedChannelKind !== saved.kind) {
          setSelectedChannel(saved.channelId, saved.kind)
        }
        return
      }
    }

    const firstText = channels.find((c) => c.kind === "text")
    if (firstText) {
      setSelectedChannel(firstText.id, "text")
      return
    }
    const firstVoice = channels.find((c) => c.kind === "voice")
    if (firstVoice) {
      setSelectedChannel(firstVoice.id, "voice")
      return
    }
    if (selectedChannelId !== null || selectedChannelKind !== null) {
      setSelectedChannel(null, null)
    }
  }, [
    selectedServerId,
    channelsByServerId,
    selectedChannelId,
    selectedChannelKind,
    setSelectedChannel,
  ])

  const handleMenuAction = (value: string) => {
    setMenuValue(value)

    if (value === "theme") {
      setTheme(resolvedTheme === "dark" ? "light" : "dark")
    } else if (value === "logout") {
      resetWorkspace()
      resetNavigation()
      logout()
      router.replace("/auth/login")
    }
    setTimeout(() => setMenuValue(""), 0)
  }

  return (
    <section className="flex h-[100svh] w-full overflow-hidden border-0 bg-card text-card-foreground sm:h-[calc(100svh-2rem)] sm:w-[320px] sm:rounded-xl sm:border sm:border-border">
      <ServerRail
        servers={serverItems}
        selectedServerId={selectedServerId}
        activeServerIds={activeServerIds}
        unreadDialogsCount={unreadDialogsCount}
        incomingFriendRequestCount={incomingFriendRequestCount}
        unreadServerCountById={unreadServerCountById}
        onSelectServer={(id) => setSelectedServerId(id)}
        onBack={() => setSelectedServerId(null)}
        onAddServer={() => setCreateServerOpen(true)}
        footer={
          <MainMenu
            menuValue={menuValue}
            onMenuValueChange={handleMenuAction}
          />
        }
      />
      {selectedServer ? (
        <ChannelSidebar
          serverId={selectedServer.id}
          serverName={selectedServer.name}
        />
      ) : (
        <AllChatsPanel username={username} />
      )}
      <CreateServerDialog
        open={createServerOpen}
        onOpenChange={setCreateServerOpen}
      />
    </section>
  )
}

function AllChatsPanel({ username }: { username: string }) {
  return (
    <div className="flex min-h-0 w-64 min-w-0 flex-1 flex-col border-r border-border bg-muted/40">
      <div className="min-h-0 flex-1 overflow-y-auto overflow-x-hidden">
        <NewChatsFriends />
      </div>
      <UserPresenceBar username={username} />
    </div>
  )
}
