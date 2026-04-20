import { fetchFriendRequests } from "@/lib/api/friends"
import { fetchUserInfo } from "@/lib/api/users"
import { fetchServerChannels } from "@/lib/api/servers"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "../hooks/workspace/workspace-store"

function errText(reason: unknown): string {
  if (reason instanceof Error) return reason.message
  if (typeof reason === "string") return reason
  return "Неизвестная ошибка"
}

export async function refreshUserWorkspace(): Promise<void> {
  const ws = useWorkspaceStore.getState()
  ws.clearLoadError()

  // оба запроса идут параллельно и даже если один упал второй все равно применяем
  const [infoRes, frRes] = await Promise.allSettled([
    fetchUserInfo(),
    fetchFriendRequests(),
  ])

  const errors: string[] = []

  if (infoRes.status === "fulfilled") {
    const info = infoRes.value
    ws.hydrateFromUserInfo(info)
    ws.mergeStoredChannels()

    // Загружаем каналы с backend для всех серверов:
    // это нужно новым участникам, у которых нет локального кеша каналов.
    const channelsRes = await Promise.allSettled(
      (info.servers ?? []).map((server) =>
        fetchServerChannels(server.id).then((result) => ({ serverId: server.id, result })),
      ),
    )
    for (const item of channelsRes) {
      if (item.status !== "fulfilled") continue
      const { serverId, result } = item.value
      if (!result.found) continue
      ws.syncServerChannels(serverId, result.channels)
    }

    useAuthStore.getState().setUser({ id: info.id, username: info.name })

    const nav = useNavStore.getState()
    const wsNow = useWorkspaceStore.getState()

    if (nav.selectedDmChatId) {
      // если чат исчез на сервере мягко сбрасываем выбор чтобы не висел битый экран
      const hasDm = info.chats.some((c) => c.chatId === nav.selectedDmChatId)
      if (!hasDm) {
        useNavStore.setState({ selectedDmChatId: null })
      }
    }

    if (nav.selectedServerId) {
      const hasServer = info.servers.some((s) => s.id === nav.selectedServerId)
      if (!hasServer) {
        useNavStore.setState({
          selectedServerId: null,
          selectedChannelId: null,
          selectedChannelKind: null,
        })
      } else if (nav.selectedChannelId && nav.selectedChannelKind) {
        const channels = wsNow.channelsByServerId[nav.selectedServerId] ?? []
        const hasChannel = channels.some(
          (c) => c.id === nav.selectedChannelId && c.kind === nav.selectedChannelKind,
        )
        if (!hasChannel) {
          useNavStore.setState({
            selectedChannelId: null,
            selectedChannelKind: null,
          })
        }
      }
    }
  } else {
    errors.push(errText(infoRes.reason))
  }

  if (frRes.status === "fulfilled") {
    ws.setFriendRequests(frRes.value)
  } else {
    errors.push(`Заявки в друзья: ${errText(frRes.reason)}`)
    // если не пришла и базовая инфа обнуляем заявки чтобы ui не жил старыми данными
    if (infoRes.status !== "fulfilled") {
      ws.setFriendRequests({ incoming: [], outgoing: [] })
    }
  }

  if (errors.length > 0) {
    ws.setLoadError(errors.join(" · "))
  } else {
    ws.clearLoadError()
  }
}
