/** Ответ /auth/login и /auth/signup (camelCase как у ASP.NET). */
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
}

export type UserServerDto = {
  id: string
  name: string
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
