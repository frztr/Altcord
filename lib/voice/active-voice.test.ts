import { describe, expect, it } from "vitest"
import {
  getActiveVoiceChannelIds,
  mergeActiveVoiceChannelIds,
} from "@/lib/voice/active-voice"

import type { ActiveVoiceClientBrief, ServerMemberDto } from "@/lib/api/dto"

type TestMember = ServerMemberDto & {
  voiceChatId?: string
  VoiceChatId?: string
  voiceChannelId?: string
  VoiceChannelId?: string
  currentVoiceChatId?: string
  CurrentVoiceChatId?: string
}
function member(data: Partial<TestMember>): TestMember {
  return {
    id: "user-1",
    name: "Пользователь",
    isOnline: true,
    ...data,
  }
}

function voiceClient(clientId: string): ActiveVoiceClientBrief {
  return {
    clientId,
    userId: `user-${clientId}`,
    name: "Пользователь",
  }
}

describe("active voice helpers", () => {
  describe("getActiveVoiceChannelIds", () => {
    it("reads voiceChatId from members", () => {
      const ids = getActiveVoiceChannelIds([
        member({ voiceChatId: "voice-1" }),
      ])
      expect([...ids]).toEqual(["voice-1"])
    })
    it("supports PascalCase VoiceChatId from backend payloads", () => {
      const ids = getActiveVoiceChannelIds([
        member({ VoiceChatId: "voice-2" }),
      ])
      expect([...ids]).toEqual(["voice-2"])
    })
    it("supports alternative voice channel field names", () => {
      const ids = getActiveVoiceChannelIds([
        member({ voiceChannelId: "voice-3" }),
        member({ CurrentVoiceChatId: "voice-4" }),
      ])
      expect([...ids]).toEqual(["voice-3", "voice-4"])
    })
    it("ignores empty or missing voice ids", () => {
      const ids = getActiveVoiceChannelIds([
        member({ voiceChatId: "" }),
        member({ voiceChatId: "   " }),
        member({}),
      ])
      expect([...ids]).toEqual([])
    })
  })
  describe("mergeActiveVoiceChannelIds", () => {
    it("merges member voice ids with SignalR voice client map", () => {
      const ids = mergeActiveVoiceChannelIds(
        [member({ voiceChatId: "voice-1" })],
        {
          "voice-2": [voiceClient("client-1")],
        },
      )
      expect([...ids].sort()).toEqual(["voice-1", "voice-2"])
    })
    it("normalizes ids to lowercase in merged result", () => {
      const ids = mergeActiveVoiceChannelIds(
        [member({ voiceChatId: "VOICE-1" })],
        {
          "VOICE-2": [voiceClient("client-2")],
        },
      )
      expect([...ids].sort()).toEqual(["voice-1", "voice-2"])
    })
    it("ignores empty arrays in SignalR voice client map", () => {
      const ids = mergeActiveVoiceChannelIds(
        [],
        {
          "voice-1": [],
          "voice-2": [voiceClient("client-2")],
        },
      )
      expect([...ids]).toEqual(["voice-2"])
    })
  })
})