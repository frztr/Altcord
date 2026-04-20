export type AuthTokensResponse = {
  accessToken: string
  refreshToken: string
  expiresAtUtc: string
}

export type SimpleUserDto = {
  id: string
  name: string
}

export type SimpleChatDto = {
  chatId: string
  chatType: string
  users: SimpleUserDto[]
  title?: string | null
}

export type UserServerDto = {
  id: string
  name: string
  ownerId?: string | null
  creatorId?: string | null
  createdByUserId?: string | null
  isOwner?: boolean
  isCreator?: boolean
  canDelete?: boolean
}

export type UserInfoDto = {
  id: string
  name: string
  friends: SimpleUserDto[]
  chats: SimpleChatDto[]
  servers: UserServerDto[]
}

export type FriendRequestsDto = {
  incoming: SimpleUserDto[]
  outgoing: SimpleUserDto[]
}

export type ResultSet<T> = {
  items: T[]
  total: number
}

export type CreatedServerDto = {
  id: string
  name: string
}

export type CreatedInviteLinkDto = {
  inviteLinkId: string
  serverId: string
  expired: string | null
}

export type CreateGroupChatRequestDto = {
  title: string
  userIds: string[]
}

export type CreatedGroupChatDto = {
  groupId: string
  members: SimpleUserDto[]
}

export type ServerMemberDto = {
  id: string
  name: string
  avatar?: string | null
  isOnline: boolean
}

export type ServerInfoDto = {
  id: string
  name: string
  members: ServerMemberDto[]
}
