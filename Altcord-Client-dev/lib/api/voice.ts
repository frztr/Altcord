import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
export async function voiceDisconnect(): Promise<void> {
  const res = await apiRequest(endpoints.voice.disconnect, {
    method: "POST",
    body: JSON.stringify({}),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}
export async function voiceChannelConnect(channelId: string): Promise<void> {
  const res = await apiRequest(endpoints.voiceChannels.connect, {
    method: "POST",
    body: JSON.stringify({ channelId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}
export async function callJoin(callId: string): Promise<void> {
  const res = await apiRequest(endpoints.call.join, {
    method: "POST",
    body: JSON.stringify({ callId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}