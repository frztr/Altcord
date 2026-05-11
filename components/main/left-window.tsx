"use client"

import { useMemo, useState } from "react"
import { useRouter } from "next/navigation"
import { useTheme } from "next-themes"

import UserPresenceBar from "@/components/layout/user-presence-bar"
import MainMenu from "@/components/navigation/main-menu"
import ChannelSidebar from "@/components/navigation/channel-sidebar"
import NewChatsFriends from "@/components/navigation/new-chats-friends"
import ServerRail from "@/components/navigation/server-rail"
import CreateServerDialog from "@/components/server/create-server-dialog"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"
import { getActiveVoiceChannelIds } from "@/lib/voice/active-voice"

export default function LeftWindow() {
  const { selectedServerId, setSelectedServerId, setSelectedDmChat, setMainView, menuValue, setMenuValue } =
    useNavStore()
  const resetNavigation = useNavStore((s) => s.resetNavigation)
  const servers = useWorkspaceStore((s) => s.servers)
  const serverInfoById = useWorkspaceStore((s) => s.serverInfoById)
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
  const activeServerIds = useMemo(() => {
    const ids = new Set<string>()
    for (const server of servers) {
      const members = serverInfoById[server.id]?.members ?? []
      if (getActiveVoiceChannelIds(members).size > 0) {
        ids.add(server.id)
      }
    }
    return ids
  }, [serverInfoById, servers])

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
        onSelectServer={(id) => setSelectedServerId(id)}
        onBack={() => {
          setSelectedServerId(null)
          setSelectedDmChat(null)
          setMainView("chat")
        }}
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
