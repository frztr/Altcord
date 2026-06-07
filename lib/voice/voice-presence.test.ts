import { describe, expect, it } from "vitest"

import { readVoicePresence, VOICE_DEAFENED_ATTR } from "@/lib/voice/voice-presence"

type TestParticipant = Parameters<typeof readVoicePresence>[0]

function participant(
  overrides: Partial<{
    identity: string
    isMicrophoneEnabled: boolean
    attributes: Record<string, string>
  }> = {},
): TestParticipant {
  return {
    identity: overrides.identity ?? "user-1",
    isMicrophoneEnabled: overrides.isMicrophoneEnabled ?? true,
    attributes: overrides.attributes ?? {},
  } as TestParticipant
}

describe("readVoicePresence", () => {
  it("marks participant as muted when microphone is disabled", () => {
    expect(
      readVoicePresence(
        participant({
          isMicrophoneEnabled: false,
        }),
      ),
    ).toEqual({
      micMuted: true,
      deafened: false,
    })
  })

  it("marks participant as deafened from LiveKit attributes", () => {
    expect(
      readVoicePresence(
        participant({
          attributes: {
            [VOICE_DEAFENED_ATTR]: "1",
          },
        }),
      ),
    ).toEqual({
      micMuted: false,
      deafened: true,
    })
  })

  it("marks participant as deafened from data-channel state", () => {
    expect(readVoicePresence(participant(), new Set(["user-1"]))).toEqual({
      micMuted: false,
      deafened: true,
    })
  })
})
