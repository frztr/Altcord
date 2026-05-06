import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { VoiceConnectResponseDto } from "@/lib/api/dto"

function asString(value: unknown): string {
  return typeof value === "string" ? value : ""
}

function parseVoiceConnectPayload(payload: unknown): VoiceConnectResponseDto {
  if (!payload || typeof payload !== "object") {
    throw new Error("Некорректный ответ voice/connect")
  }
  const raw = payload as Record<string, unknown>

  const liveKitUrl = asString(raw.liveKitUrl ?? raw.LiveKitUrl)
  const token = asString(raw.token ?? raw.Token)
  const voiceChatId = asString(raw.voiceChatId ?? raw.VoiceChatId)

  if (!liveKitUrl || !token || !voiceChatId) {
    throw new Error("Ответ voice/connect не содержит обязательные поля")
  }

  return { liveKitUrl, token, voiceChatId }
}

export async function voiceDisconnect(): Promise<void> {
  const res = await apiRequest(endpoints.voice.disconnect, {
    method: "POST",
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function voiceChannelConnect(channelId: string): Promise<VoiceConnectResponseDto> {
  const res = await apiRequest(endpoints.voice.connect, {
    method: "POST",
    body: JSON.stringify({ channelId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  const payload = (await res.json()) as unknown
  return parseVoiceConnectPayload(payload)
}

export async function callJoin(callId: string): Promise<void> {
  void callId
  throw new Error("Используйте voiceChannelConnect: callJoin устарел")
}
