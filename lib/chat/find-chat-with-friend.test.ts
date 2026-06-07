import { describe, expect, it } from "vitest"

import { findChatWithFriendUser } from "@/lib/chat/find-chat-with-friend"

type ChatsArg = Parameters<typeof findChatWithFriendUser>[0]
type Chat = ChatsArg[number]

function chat(overrides: Partial<Chat> = {}): Chat {
  return {
    chatId: "chat-1",
    chatType: "dialogue",
    title: null,
    users: [],
    ...overrides,
  }
}

describe("findChatWithFriendUser", () => {
  it("finds dialogue chat with exactly self and friend", () => {
    const dialogue = chat({
      chatId: "dialogue-1",
      users: [
        { id: "self-1", name: "Я" },
        { id: "friend-1", name: "Алиса" },
      ],
    })

    expect(findChatWithFriendUser([dialogue], "self-1", "friend-1")).toBe(dialogue)
  })

  it("compares ids case-insensitively and trims spaces", () => {
    const dialogue = chat({
      chatId: "dialogue-2",
      users: [
        { id: " SELF-1 ", name: "Я" },
        { id: " FRIEND-1 ", name: "Алиса" },
      ],
    })

    expect(findChatWithFriendUser([dialogue], "self-1", "friend-1")).toBe(dialogue)
  })

  it("prefers direct dialogue before a group chat with the same users", () => {
    const group = chat({
      chatId: "group-1",
      chatType: "group",
      users: [
        { id: "self-1", name: "Я" },
        { id: "friend-1", name: "Алиса" },
      ],
    })
    const dialogue = chat({
      chatId: "dialogue-3",
      users: [
        { id: "self-1", name: "Я" },
        { id: "friend-1", name: "Алиса" },
      ],
    })

    expect(findChatWithFriendUser([group, dialogue], "self-1", "friend-1")).toBe(dialogue)
  })

  it("falls back to any chat containing both participants", () => {
    const group = chat({
      chatId: "group-2",
      chatType: "group",
      users: [
        { id: "self-1", name: "Я" },
        { id: "friend-1", name: "Алиса" },
        { id: "friend-2", name: "Борис" },
      ],
    })

    expect(findChatWithFriendUser([group], "self-1", "friend-1")).toBe(group)
  })

  it("falls back to friend name when ids do not match", () => {
    const byName = chat({
      chatId: "by-name",
      chatType: "group",
      users: [{ id: "other-id", name: "Алиса" }],
    })

    expect(findChatWithFriendUser([byName], "self-1", "missing-id", "алиса")).toBe(byName)
  })

  it("returns undefined when no chat matches", () => {
    expect(findChatWithFriendUser([], "self-1", "friend-1")).toBeUndefined()
  })
})
