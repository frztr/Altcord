import { describe, expect, it } from "vitest"

import { mapChatMessageToServerItem, type ChatMessageJson } from "@/lib/api/messages"

function dto(overrides: Partial<ChatMessageJson> = {}): ChatMessageJson {
  return {
    id: "message-1",
    fromUserId: "user-1",
    dateTimeSent: "2026-05-20T13:00:00.000Z",
    kind: "text",
    text: "Привет",
    author: "Алиса",
    attachments: [],
    ...overrides,
  }
}

describe("mapChatMessageToServerItem", () => {
  it("maps basic text message", () => {
    expect(mapChatMessageToServerItem(dto())).toEqual({
      id: "message-1",
      fromUserId: "user-1",
      author: "Алиса",
      text: "Привет",
      dateTimeSent: "2026-05-20T13:00:00.000Z",
      kind: "text",
      attachments: [],
    })
  })

  it("removes file-only placeholder from text", () => {
    expect(
      mapChatMessageToServerItem(
        dto({
          text: "\u200BДокумент\u200B",
        }),
      ).text,
    ).toBe("Документ")
  })

  it("normalizes relative attachment src through MinIO fallback base", () => {
    expect(
      mapChatMessageToServerItem(
        dto({
          kind: "file",
          attachments: [{ type: "file", src: "/docs/report.pdf", size: 2048 }],
        }),
      ).attachments,
    ).toEqual([
      {
        type: "file",
        src: "http://localhost:9000/attachments/docs/report.pdf",
        size: 2048,
      },
    ])
  })

  it("keeps absolute attachment src unchanged", () => {
    expect(
      mapChatMessageToServerItem(
        dto({
          kind: "image",
          attachments: [{ type: "image", src: "https://cdn.test/photo.png", size: 1024 }],
        }),
      ).attachments?.[0]?.src,
    ).toBe("https://cdn.test/photo.png")
  })

  it("converts file message to audio when all attachments are audio files", () => {
    const mapped = mapChatMessageToServerItem(
      dto({
        kind: "file",
        attachments: [
          { type: "file", src: "voice.mp3", size: 1024 },
          { type: "file", src: "record.opus", size: 2048 },
        ],
      }),
    )

    expect(mapped.kind).toBe("audio")
    expect(mapped.attachments?.map((a) => a.type)).toEqual(["audio", "audio"])
  })

  it("falls back unknown message kind to text", () => {
    expect(
      mapChatMessageToServerItem(
        dto({
          kind: "unknown-kind",
        }),
      ).kind,
    ).toBe("text")
  })

  it("uses userName and fromUserName as author fallbacks", () => {
    expect(
      mapChatMessageToServerItem(
        dto({
          author: null,
          userName: "Борис",
        }),
      ).author,
    ).toBe("Борис")

    expect(
      mapChatMessageToServerItem(
        dto({
          author: null,
          userName: null,
          fromUserName: "Виктор",
        }),
      ).author,
    ).toBe("Виктор")
  })
})
