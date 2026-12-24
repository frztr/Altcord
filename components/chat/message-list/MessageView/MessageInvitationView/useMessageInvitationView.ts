import { useState } from "react"
import { joinServerByLink } from "@/lib/api"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import { useNavStore } from "@/hooks/nav/useNavState"
import { notifyError, notifySuccess } from "@/lib/notify"

export type Invite = {
  inviteLinkId: string,
  serverName: string | null
}

export const useMessageInvitationView = ({ invite }: { invite: Invite }) => {
  const [isJoining, setIsJoining] = useState(false)

  const acceptInvite = async () => {
    if (!invite || isJoining) return
    setIsJoining(true)
    try {
      const beforeIds = new Set(
        useWorkspaceStore.getState().servers.map((s) => s.id)
      )
      await joinServerByLink(invite.inviteLinkId)
      await refreshUserWorkspace()
      const afterServers = useWorkspaceStore.getState().servers
      const joined = afterServers.find((s) => !beforeIds.has(s.id))
      if (joined) {
        useNavStore.getState().setSelectedServerId(joined.id)
      }
      notifySuccess(`Вы вступили на сервер «${invite.serverName}»`)
    } catch (e) {
      notifyError(
        e instanceof Error ? e.message : "Не удалось принять приглашение"
      )
    } finally {
      setIsJoining(false)
    }
  }

  return {
    serverName: invite?.serverName,
    isJoining,
    acceptInvite,
  }
}
