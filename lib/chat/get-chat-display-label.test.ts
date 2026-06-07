import { describe, expect, it } from "vitest"

import { getChatDisplayLabel } from "@/lib/chat/get-chat-display-label"

type ChatArg = Parameters<typeof getChatDisplayLabel>[0]

function chat(overrides: Partial<ChatArg> = {}): ChatArg {
  return {
    chatId: "1234567890abcdef",
    chatType: "dialogue",
    title: null,
    users: [],
    ...overrides,
  }
}

describe("getChatDisplayLabel", () => {
  it("returns other participant name for dialogue chat", () => {
    const label = getChatDisplayLabel(
      chat({
        users: [
          { id: "self-1", name: "Я" },
          { id: "friend-1", name: "Алиса" },
        ],
      }),
      "self-1",
    )

    expect(label).toBe("Алиса")
  })

  it("compares self user id case-insensitively and trims spaces", () => {
    const label = getChatDisplayLabel(
      chat({
        users: [
          { id: " SELF-1 ", name: "Я" },
          { id: "friend-1", name: "Борис" },
        ],
      }),
      "self-1",
    )

    expect(label).toBe("Борис")
  })

  it("returns first participant names for group chat", () => {
    const label = getChatDisplayLabel(
      chat({
        chatType: "group",
        users: [
          { id: "u1", name: "Алиса" },
          { id: "u2", name: "Борис" },
          { id: "u3", name: "Виктор" },
        ],
      }),
      "self-1",
    )

    expect(label).toBe("Алиса, Борис, Виктор")
  })

  it("limits group chat participant names to first four", () => {
    const label = getChatDisplayLabel(
      chat({
        chatType: "group",
        users: [
          { id: "u1", name: "Алиса" },
          { id: "u2", name: "Борис" },
          { id: "u3", name: "Виктор" },
          { id: "u4", name: "Диана" },
          { id: "u5", name: "Ева" },
        ],
      }),
      "self-1",
    )

    expect(label).toBe("Алиса, Борис, Виктор, Диана")
  })

  it("uses group title when group participants have no names", () => {
    const label = getChatDisplayLabel(
      chat({
        chatType: "group",
        title: "Проектная группа",
        users: [
          { id: "u1", name: "   " },
          { id: "u2", name: "" },
        ],
      }),
      "self-1",
    )

    expect(label).toBe("Проектная группа")
  })

  it("falls back to first 8 chat id characters for dialogue without other names", () => {
    const label = getChatDisplayLabel(
      chat({
        chatId: "abcdef1234567890",
        users: [{ id: "self-1", name: "Я" }],
      }),
      "self-1",
    )

    expect(label).toBe("abcdef12")
  })
})
