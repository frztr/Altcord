import type {
  ActiveVoiceClientBrief,
  FriendRequestsDto,
  ServerMemberDto,
  ServerInfoDto,
  SimpleChatDto,
  SimpleUserDto,
  UserInfoDto,
  UserServerDto,
} from "@/app/custom/api-dto-type"

export type ChannelRow = { id: string; name: string; kind: "text" | "voice" }

export type WorkspaceState = {
  servers: UserServerDto[]
  friends: SimpleUserDto[]
  chats: SimpleChatDto[]
  incomingFriendRequests: SimpleUserDto[]
  outgoingFriendRequests: SimpleUserDto[]
  channelsByServerId: Record<string, ChannelRow[]>
  loadError: string | null
  serverInfoById: Record<string, ServerInfoDto>

  setServerMembers: (
    serverId: string,
    members: ServerMemberDto[],
    voiceClientsByChannelId?: Record<string, ActiveVoiceClientBrief[]>,
  ) => void
  clearServerMembers: (serverId: string) => void
  hydrateFromUserInfo: (info: UserInfoDto) => void
  setFriendRequests: (dto: FriendRequestsDto) => void
  mergeStoredChannels: () => void
  syncServerChannels: (serverId: string, channels: ChannelRow[]) => void
  addServer: (server: UserServerDto) => void
  removeServer: (serverId: string) => void
  addChannel: (serverId: string, channel: ChannelRow) => void
  removeChannel: (serverId: string, channelId: string) => void
  setLoadError: (message: string | null) => void
  clearLoadError: () => void
  reset: () => void
}
