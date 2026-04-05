/** Пути бэкенда Altcord (без префикса /api). База: `NEXT_PUBLIC_API_BASE_URL`. */
export const endpoints = {
  auth: {
    login: "/auth/login",
    signup: "/auth/signup",
  },
  users: {
    getInfo: "/users/getInfo",
    search: "/users/search",
  },
  friends: {
    get: "/friends/get",
    requests: "/friends/requests",
    sendRequest: "/friends/sendRequest",
    delete: "/friends/delete",
    acceptInvite: "/friends/acceptInvite",
    declineInvite: "/friends/declineInvite",
    cancelInvite: "/friends/cancelInvite",
  },
  servers: {
    create: "/servers/create",
    delete: "/servers/delete",
  },
  voiceChannels: {
    create: "/voiceChannels/create",
    delete: "/voiceChannels/delete",
    connect: "/voiceChannels/connect",
  },
  textChannels: {
    create: "/textChannels/create",
    delete: "/textChannels/delete",
  },
  messages: {
    send: "/messages/send",
    delete: "/messages/delete",
  },
  voice: {
    disconnect: "/voice/disconnect",
  },
  call: {
    join: "/call/join",
  },
} as const
