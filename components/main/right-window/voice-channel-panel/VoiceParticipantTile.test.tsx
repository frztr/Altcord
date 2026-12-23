import { afterEach, describe, expect, it, vi } from "vitest"
import { cleanup, fireEvent, render, screen } from "@testing-library/react"

import type { VoiceMember } from "@/hooks/voice/useVoiceState"
import { VoiceChatClientCard } from "@/components/main/right-window/voice-channel-panel/VoiceChatClient/VoiceChatClientCard"

function member(overrides: Partial<VoiceMember> = {}): VoiceMember {
  return {
    id: "user-1",
    name: "Алиса",
    isLocal: false,
    isSpeaking: false,
    micMuted: false,
    deafened: false,
    screenSharing: false,
    ...overrides,
  }
}

function renderTile(overrides: Partial<VoiceMember> = {}) {
  const props = {
    member: member(overrides),
    index: 0,
    showConnectingDots: false,
    toInitials: (name: string) => name.slice(0, 2).toUpperCase(),
    participantChannelVolumes: {},
    setParticipantChannelVolume: vi.fn(),
  }

  render(<VoiceChatClientCard {...props} />)

  return props
}

afterEach(() => {
  cleanup()
  vi.restoreAllMocks()
})

describe("VoiceChatClientCard", () => {
  it("renders remote participant name and initials", () => {
    renderTile({ name: "Борис" })

    expect(screen.getByText("Борис")).toBeInTheDocument()
    expect(screen.getByText("БО")).toBeInTheDocument()
  })

  it("adds local participant suffix", () => {
    renderTile({ isLocal: true, name: "Владислав" })

    expect(screen.getByText("Владислав (вы)")).toBeInTheDocument()
  })

  it("shows status icons for muted, deafened and screen sharing participant", () => {
    renderTile({
      micMuted: true,
      deafened: true,
      screenSharing: true,
    })

    expect(screen.getByTitle("Звук канала выключен")).toBeInTheDocument()
    expect(screen.getByTitle("Демонстрация экрана")).toBeInTheDocument()
    expect(screen.queryByTitle("Микрофон выключен")).not.toBeInTheDocument()
  })

  it("shows muted microphone icon when participant is muted but not deafened", () => {
    renderTile({ micMuted: true, deafened: false })

    expect(screen.getByTitle("Микрофон выключен")).toBeInTheDocument()
  })

  it("opens remote participant volume popover from context menu", () => {
    const { setParticipantChannelVolume } = renderTile({ name: "Диана" })

    fireEvent.contextMenu(screen.getByText("Диана"), {
      clientX: 100,
      clientY: 120,
    })

    expect(screen.getByRole("dialog", { name: "Громкость: Диана" })).toBeInTheDocument()

    fireEvent.change(screen.getByRole("slider"), {
      target: { value: "35" },
    })

    expect(setParticipantChannelVolume).toHaveBeenCalledWith("user-1", 0.35)
  })

  it("does not open volume popover for local participant", () => {
    renderTile({ isLocal: true, name: "Владислав" })

    fireEvent.contextMenu(screen.getByText("Владислав (вы)"))

    expect(screen.queryByRole("dialog")).not.toBeInTheDocument()
  })
})
