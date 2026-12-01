import { afterEach, describe, expect, it, vi } from "vitest"
import { cleanup, fireEvent, render, screen, waitFor } from "@testing-library/react"
import type { ComponentProps } from "react"

import { VoicePrejoinScreen } from "./VoicePrejoinScreen/VoicePrejoinScreen"

type MediaDevicesMock = {
  getUserMedia?: ReturnType<typeof vi.fn>
}

function setMediaDevices(mediaDevices: MediaDevicesMock | undefined) {
  Object.defineProperty(navigator, "mediaDevices", {
    configurable: true,
    value: mediaDevices,
  })
}

function renderPrejoin(
  overrides: Partial<ComponentProps<typeof VoicePrejoinScreen>> = {},
) {
  const props: ComponentProps<typeof VoicePrejoinScreen> = {
    initials: "ВД",
    channelTitle: "Общий голосовой канал",
    phaseLabel: null,
    showConnectingDots: false,
    busy: false,
    clientId: "client-1",
    onJoin: vi.fn(),
    ...overrides,
  }

  render(<VoicePrejoinScreen {...props} />)

  return props
}

afterEach(() => {
  cleanup()
  vi.restoreAllMocks()
  setMediaDevices(undefined)
})

describe("VoicePrejoinScreen", () => {
  it("shows channel title and join button", () => {
    renderPrejoin()

    expect(screen.getByText("Общий голосовой канал")).toBeInTheDocument()
    expect(screen.getByRole("button", { name: /подключиться к голосу/i })).toBeEnabled()
  })

  it("shows connection hint when realtime client id is missing", async () => {
    const onJoin = vi.fn()
    renderPrejoin({ clientId: null, onJoin })

    fireEvent.click(screen.getByRole("button", { name: /подключиться к голосу/i }))

    expect(await screen.findByText("Нет соединения с событиями.")).toBeInTheDocument()
    expect(onJoin).not.toHaveBeenCalled()
  })

  it("shows microphone permission hint when getUserMedia is unavailable", async () => {
    const onJoin = vi.fn()
    setMediaDevices({})
    renderPrejoin({ onJoin })

    fireEvent.click(screen.getByRole("button", { name: /подключиться к голосу/i }))

    expect(await screen.findByText("Проверьте разрешения сайта для микрофона.")).toBeInTheDocument()
    expect(onJoin).not.toHaveBeenCalled()
  })

  it("shows microphone permission hint when browser rejects microphone access", async () => {
    const onJoin = vi.fn()
    setMediaDevices({
      getUserMedia: vi.fn().mockRejectedValue(new Error("Запрещено")),
    })
    renderPrejoin({ onJoin })

    fireEvent.click(screen.getByRole("button", { name: /подключиться к голосу/i }))

    expect(await screen.findByText("Проверьте разрешения сайта для микрофона.")).toBeInTheDocument()
    expect(onJoin).not.toHaveBeenCalled()
  })

  it("checks microphone, stops test tracks and calls onJoin", async () => {
    const stop = vi.fn()
    const onJoin = vi.fn()
    const getUserMedia = vi.fn().mockResolvedValue({
      getTracks: () => [{ stop }],
    })
    setMediaDevices({ getUserMedia })
    renderPrejoin({ onJoin })

    fireEvent.click(screen.getByRole("button", { name: /подключиться к голосу/i }))

    await waitFor(() => expect(onJoin).toHaveBeenCalledTimes(1))
    expect(getUserMedia).toHaveBeenCalledWith({ audio: true })
    expect(stop).toHaveBeenCalledTimes(1)
  })
})
