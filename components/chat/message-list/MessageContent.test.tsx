import { afterEach, describe, expect, it, vi } from "vitest"
import { cleanup, fireEvent, render, screen } from "@testing-library/react"
import type { ImgHTMLAttributes } from "react"

import type { UiMessage } from "./types"
import { MessageContent } from "./MessageContent/MessageContent"

vi.mock("next/image", () => ({
  default: (props: ImgHTMLAttributes<HTMLImageElement>) => {
    return <img {...props} />
  },
}))

vi.mock("./audio-attachment-player", () => ({
  AudioAttachmentPlayer: ({ src }: { src: string }) => (
    <div data-testid="audio-player">Аудиоплеер: {src}</div>
  ),
}))

function message(overrides: Partial<UiMessage> = {}): UiMessage {
  return {
    id: "message-1",
    author: "Алиса",
    text: "Привет",
    time: "15:30",
    kind: "text",
    attachments: [],
    ...overrides,
  }
}

function renderMessageContent(overrides: Partial<UiMessage> = {}) {
  const props = {
    message: message(overrides),
    showAuthorHeader: true,
    scrollToMessage: vi.fn(),
    onPreviewImage: vi.fn(),
  }

  render(<MessageContent {...props} />)

  return props
}

afterEach(() => {
  cleanup()
  vi.restoreAllMocks()
})

describe("MessageContent", () => {
  it("renders author header, time and text", () => {
    renderMessageContent()

    expect(screen.getByText("Алиса")).toBeInTheDocument()
    expect(screen.getByText("15:30")).toBeInTheDocument()
    expect(screen.getByText("Привет")).toBeInTheDocument()
  })

  it("renders forwarded label", () => {
    renderMessageContent({
      forwarded: true,
      forwardedFromAuthor: "Борис",
    })

    expect(screen.getByText("переслано от Борис")).toBeInTheDocument()
  })

  it("calls scroll handler when reply preview is clicked", () => {
    const { scrollToMessage } = renderMessageContent({
      replyToId: "message-parent",
      replyToAuthor: "Виктор",
      replyToText: "Исходное сообщение",
    })

    fireEvent.click(screen.getByRole("button", { name: /ответ на виктор/i }))

    expect(scrollToMessage).toHaveBeenCalledWith("message-parent")
  })

  it("renders file attachment link with rounded size", () => {
    renderMessageContent({
      kind: "file",
      text: "Документ",
      attachments: [
        {
          type: "file",
          src: "https://cdn.test/document.pdf",
          size: 2048,
        },
      ],
    })

    const link = screen.getByRole("link", { name: "Файл (2 KB)" })
    expect(link).toHaveAttribute("href", "https://cdn.test/document.pdf")
    expect(screen.getByText("Документ")).toBeInTheDocument()
  })

  it("renders audio player for audio attachment", () => {
    renderMessageContent({
      kind: "audio",
      attachments: [
        {
          type: "audio",
          src: "https://cdn.test/golos.mp3",
          size: 1024,
        },
      ],
    })

    expect(screen.getByTestId("audio-player")).toHaveTextContent("https://cdn.test/golos.mp3")
  })

  it("opens image preview when image attachment is clicked", () => {
    const { onPreviewImage } = renderMessageContent({
      kind: "image",
      attachments: [
        {
          type: "image",
          src: "https://cdn.test/photo.png",
          size: 1024,
        },
      ],
    })

    fireEvent.click(screen.getByRole("button", { name: "Открыть изображение" }))

    expect(onPreviewImage).toHaveBeenCalledWith("https://cdn.test/photo.png")
  })
})
