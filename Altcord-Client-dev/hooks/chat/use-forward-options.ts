import { useMemo } from "react"

import { useAuthStore } from "@/hooks/auth/auth-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"

export type ForwardOption = {
  key: string
  chatId: string
  label: string
  group: "server" | "user"
}

export type ForwardOptions = {
  serverOptions: ForwardOption[]
  userOptions: ForwardOption[]
}

export function useForwardOptions(): ForwardOptions {
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const servers = useWorkspaceStore((s) => s.servers)
  const channelsByServerId = useWorkspaceStore((s) => s.channelsByServerId)
  const chats = useWorkspaceStore((s) => s.chats)

  return useMemo(() => {
    const serverOptions = servers.flatMap((server) =>
      (channelsByServerId[server.id] ?? [])
        .filter((c) => c.kind === "text")
        .map((c) => ({
          key: `server:${server.id}:${c.id}`,
          chatId: c.id,
          label: `${server.name} / #${c.name}`,
          group: "server" as const,
        })),
    )

    const userOptions = chats
      .filter((c) => (c.chatType ?? "").toLowerCase() === "dialogue")
      .map((c) => {
        const other =
          c.users.find((u) => u.id !== selfUserId) ??
          c.users[0]
        return {
          key: `user:${c.chatId}`,
          chatId: c.chatId,
          label: other?.name ? `@${other.name}` : `@${c.chatId.slice(0, 8)}`,
          group: "user" as const,
        }
      })

    return { serverOptions, userOptions }
  }, [servers, channelsByServerId, chats, selfUserId])
}
