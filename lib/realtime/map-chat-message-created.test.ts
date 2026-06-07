import { describe, expect, it } from "vitest"

import {
  extractChatIdFromMessageCreatedPayload,
  mapChatMessageCreatedPayload,
  mapChatMessageDeletedPayload,
} from "@/lib/realtime/map-chat-message-created"

describe("mapChatMessageCreatedPayload", () => {
  it("maps camelCase message payload", () => {
    expect(
      mapChatMessageCreatedPayload({
        chatId: "chat-1",
        userId: "user-1",
        messageId: "message-1",
        kind: "text",
        text: "Привет",
        userName: "Алиса",
        dateTimeSent: "2026-05-20T12:00:00.000Z",
      }),
    ).toEqual({
      id: "message-1",
      fromUserId: "user-1",
      author: "Алиса",
      text: "Привет",
      kind: "text",
      attachments: [],
      dateTimeSent: "2026-05-20T12:00:00.000Z",
    })
  })

  it("maps PascalCase payload and unwraps guid values", () => {
    expect(
      mapChatMessageCreatedPayload({
        ChatId: { Value: "chat-2" },
        UserId: { value: "user-2" },
        MessageId: "message-2",
        Kind: "file",
        Text: "\u200B",
        Author: "Борис",
        Attachments: [{ Type: "file", Src: "golos.mp3", Size: "42" }],
      }),
    ).toMatchObject({
      id: "message-2",
      fromUserId: "user-2",
      author: "Борис",
      text: "",
      kind: "audio",
      attachments: [{ type: "audio", src: "http://localhost:9000/attachments/golos.mp3", size: 42 }],
    })
  })

  it("converts Date payload to ISO string", () => {
    const date = new Date("2026-05-20T12:34:56.000Z")

    expect(
      mapChatMessageCreatedPayload({
        chatId: "chat-1",
        userId: "user-1",
        messageId: "message-1",
        dateTime: date,
      }),
    )?.toMatchObject({
      dateTimeSent: date.toISOString(),
    })
  })

  it("returns null when required ids are missing", () => {
    expect(mapChatMessageCreatedPayload(null)).toBeNull()
    expect(mapChatMessageCreatedPayload({ userId: "user-1", messageId: "message-1" })).toBeNull()
    expect(mapChatMessageCreatedPayload({ chatId: "chat-1", messageId: "message-1" })).toBeNull()
    expect(mapChatMessageCreatedPayload({ chatId: "chat-1", userId: "user-1" })).toBeNull()
  })
})

describe("mapChatMessageDeletedPayload", () => {
  it("maps deleted message payload", () => {
    expect(
      mapChatMessageDeletedPayload({
        ChatId: { Value: "chat-1" },
        MessageId: { value: "message-1" },
      }),
    ).toEqual({
      chatId: "chat-1",
      messageId: "message-1",
    })
  })

  it("returns null for invalid deleted message payload", () => {
    expect(mapChatMessageDeletedPayload({ chatId: "chat-1" })).toBeNull()
  })
})

describe("extractChatIdFromMessageCreatedPayload", () => {
  it("extracts chat id without mapping full message", () => {
    expect(extractChatIdFromMessageCreatedPayload({ ChatId: { Value: "chat-1" } })).toBe("chat-1")
  })
})
