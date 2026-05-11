import type { ServerMemberDto } from "@/lib/api/dto"

type VoiceMemberLike = ServerMemberDto & {
  voiceChatId?: unknown
  VoiceChatId?: unknown
  voiceChannelId?: unknown
  VoiceChannelId?: unknown
  currentVoiceChatId?: unknown
  CurrentVoiceChatId?: unknown
}

function pickVoiceChannelId(member: VoiceMemberLike): string | null {
  const raw =
    member.voiceChatId ??
    member.VoiceChatId ??
    member.voiceChannelId ??
    member.VoiceChannelId ??
    member.currentVoiceChatId ??
    member.CurrentVoiceChatId
  return typeof raw === "string" && raw.trim() ? raw : null
}

export function getActiveVoiceChannelIds(members: ServerMemberDto[]): Set<string> {
  const ids = new Set<string>()
  for (const member of members) {
    const voiceId = pickVoiceChannelId(member as VoiceMemberLike)
    if (voiceId) ids.add(voiceId)
  }
  return ids
}

export function getActiveVoiceMembersForChannel(
  members: ServerMemberDto[],
  voiceChannelId: string,
): ServerMemberDto[] {
  return members.filter((member) => {
    const voiceId = pickVoiceChannelId(member as VoiceMemberLike)
    return voiceId === voiceChannelId
  })
}
