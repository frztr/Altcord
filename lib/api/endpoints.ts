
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
    get: (id: string) => `/servers/get/${id}`,
    createInviteLink: "/servers/createInviteLink",
    joinByLink: "/servers/joinByLink",
    leave: "/servers/leave",
  },
  voiceChannels: {
    create: "/voiceChannels/create",
    delete: "/voiceChannels/delete",
  },
  voice: {
    connect: "/voice/connect",
    disconnect: "/voice/disconnect",
  },
  textChannels: {
    create: "/textChannels/create",
    delete: "/textChannels/delete",
  },
  messages: {
    send: "/chat/send",
    get: "/chat/get",
    delete: "/chat/deleteMessage",
  },
  chats: {
    createGroup: "/group/create",
    leaveGroup: "/group/leave",
    addUserToGroup: "/group/addUser",
  },
} as const
