import { afterEach, describe, expect, it, vi } from "vitest"
import { cleanup, fireEvent, render, screen } from "@testing-library/react"
import type { ComponentProps } from "react"

import { VoiceCallControls } from "./VoiceCallControls/VoiceCallControls"

function renderControls(overrides: Partial<ComponentProps<typeof VoiceCallControls>> = {}) {
  const props: ComponentProps<typeof VoiceCallControls> = {
    busy: false,
    clientId: "client-1",
    micMuted: false,
    deafened: false,
    micReady: true,
    screenSharing: false,
    onToggleMute: vi.fn(),
    onToggleDeafen: vi.fn(),
    onToggleScreenShare: vi.fn(),
    onLeave: vi.fn(),
    ...overrides,
  }

  render(<VoiceCallControls {...props} />)

  return props
}

afterEach(() => {
  cleanup()
  vi.restoreAllMocks()
})

describe("VoiceCallControls", () => {
  it("calls handlers when control buttons are clicked", () => {
    const props = renderControls()

    fireEvent.click(screen.getByTitle("Выключить микрофон"))
    fireEvent.click(screen.getByTitle("Выключить звук канала и микрофон"))
    fireEvent.click(screen.getByTitle("Демонстрация экрана"))
    fireEvent.click(screen.getByTitle("Отключиться от голоса"))

    expect(props.onToggleMute).toHaveBeenCalledTimes(1)
    expect(props.onToggleDeafen).toHaveBeenCalledTimes(1)
    expect(props.onToggleScreenShare).toHaveBeenCalledTimes(1)
    expect(props.onLeave).toHaveBeenCalledTimes(1)
  })

  it("shows enabled-state titles for active mute, deafen and screen share modes", () => {
    renderControls({
      micMuted: true,
      deafened: true,
      screenSharing: true,
    })

    expect(screen.getByTitle("Включить микрофон")).toBeInTheDocument()
    expect(screen.getByTitle("Включить звук канала (микрофон останется как есть)")).toBeInTheDocument()
    expect(screen.getByTitle("Остановить демонстрацию экрана")).toBeInTheDocument()
  })

  it("disables audio and screen controls while microphone is not ready", () => {
    renderControls({ micReady: false })

    expect(screen.getByTitle("Выключить микрофон")).toBeDisabled()
    expect(screen.getByTitle("Выключить звук канала и микрофон")).toBeDisabled()
    expect(screen.getByTitle("Демонстрация экрана")).toBeDisabled()
    expect(screen.getByTitle("Отключиться от голоса")).toBeEnabled()
  })

  it("disables leave button when realtime client id is missing", () => {
    renderControls({ clientId: null })

    expect(screen.getByTitle("Отключиться от голоса")).toBeDisabled()
  })

  it("disables all controls while an operation is busy", () => {
    renderControls({ busy: true })

    expect(screen.getByTitle("Выключить микрофон")).toBeDisabled()
    expect(screen.getByTitle("Выключить звук канала и микрофон")).toBeDisabled()
    expect(screen.getByTitle("Демонстрация экрана")).toBeDisabled()
    expect(screen.getByTitle("Отключиться от голоса")).toBeDisabled()
  })
})
