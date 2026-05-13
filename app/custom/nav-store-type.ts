export type LastHomeNavSnapshot = {
  mainView: "chat" | "friends"
  dmChatId: string | null
}

export type LastServerChannelSnapshot = {
  channelId: string
  kind: "text" | "voice"
}

export type NavState = {
  mainView: "chat" | "friends"
  selectedServerId: string | null
  selectedChannelId: string | null
  selectedChannelKind: "text" | "voice" | null
  selectedDmChatId: string | null
  lastChannelByServerId: Record<string, LastServerChannelSnapshot>
  lastHomeState: LastHomeNavSnapshot
  menuValue: string
  setMainView: (view: "chat" | "friends") => void
  setSelectedServerId: (id: string | null) => void
  setSelectedChannel: (id: string | null, kind: "text" | "voice" | null) => void
  setSelectedDmChat: (chatId: string | null) => void
  setMenuValue: (value: string) => void
  resetMenuValue: () => void
  resetNavigation: () => void
}
