import { describe, expect, it } from "vitest"

import { resolveSenderDisplayName } from "@/lib/chat/resolve-sender-display-name"

type Args = Parameters<typeof resolveSenderDisplayName>[0]
type Chat = NonNullable<Args["chat"]>
type Friend = Args["friends"][number]
type ServerMember = NonNullable<Args["serverMembers"]>[number]

const baseArgs: Args = {
  fromUserId: "user-1",
  friends: [],
}

function chat(users: Chat["users"]): Chat {
  return {
    chatId: "chat-1",
    chatType: "dialogue",
    title: null,
    users,
  }
}

function serverMember(id: string, name: string): ServerMember {
  return {
    id,
    name,
    isOnline: true,
  }
}

function friend(id: string, name: string): Friend {
  return { id, name }
}

describe("resolveSenderDisplayName", () => {
  it("returns author from event when it is present", () => {
    expect(
      resolveSenderDisplayName({
        ...baseArgs,
        author: " Автор события ",
      }),
    ).toBe("Автор события")
  })

  it("uses server member name before other sources", () => {
    expect(
      resolveSenderDisplayName({
        ...baseArgs,
        serverMembers: [serverMember("USER-1", "Алиса на сервере")],
        voiceMembers: [{ id: "user-1", name: "Алиса в голосе" }],
        chat: chat([{ id: "user-1", name: "Алиса в чате" }]),
        friends: [friend("user-1", "Алиса в друзьях")],
      }),
    ).toBe("Алиса на сервере")
  })

  it("uses voice member name when server member is missing", () => {
    expect(
      resolveSenderDisplayName({
        ...baseArgs,
        voiceMembers: [{ id: " user-1 ", name: " Алиса в голосе " }],
        chat: chat([{ id: "user-1", name: "Алиса в чате" }]),
        friends: [friend("user-1", "Алиса в друзьях")],
      }),
    ).toBe("Алиса в голосе")
  })

  it("uses chat participant name when server and voice names are missing", () => {
    expect(
      resolveSenderDisplayName({
        ...baseArgs,
        chat: chat([{ id: "user-1", name: " Алиса в чате " }]),
        friends: [friend("user-1", "Алиса в друзьях")],
      }),
    ).toBe("Алиса в чате")
  })

  it("uses friend name when only friends list contains sender", () => {
    expect(
      resolveSenderDisplayName({
        ...baseArgs,
        friends: [friend(" USER-1 ", " Алиса в друзьях ")],
      }),
    ).toBe("Алиса в друзьях")
  })

  it("falls back to generic user label", () => {
    expect(resolveSenderDisplayName(baseArgs)).toBe("Пользователь")
    expect(resolveSenderDisplayName({ ...baseArgs, fromUserId: "   " })).toBe("Пользователь")
  })
})
