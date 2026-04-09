import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"

export async function createTextChannel(
  serverId: string,
  name: string,
): Promise<void> {
  const res = await apiRequest(endpoints.textChannels.create, {
    method: "POST",
    body: JSON.stringify({ serverId, name }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function deleteTextChannel(channelId: string): Promise<void> {
  const res = await apiRequest(endpoints.textChannels.delete, {
    method: "POST",
    body: JSON.stringify({ channelId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function createVoiceChannel(
  serverId: string,
  name: string,
): Promise<void> {
  const res = await apiRequest(endpoints.voiceChannels.create, {
    method: "POST",
    body: JSON.stringify({ serverId, name }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function deleteVoiceChannel(channelId: string): Promise<void> {
  const res = await apiRequest(endpoints.voiceChannels.delete, {
    method: "POST",
    body: JSON.stringify({ channelId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}