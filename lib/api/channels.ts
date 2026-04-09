import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"

async function parseCreatedEntityId(res: Response): Promise<string | undefined> {
  const text = await res.text()
  if (!text?.trim()) return undefined
  try {
    const j = JSON.parse(text) as { id?: string; channelId?: string }
    if (typeof j.id === "string") return j.id
    if (typeof j.channelId === "string") return j.channelId
  } catch {
    return undefined
  }
  return undefined
}

export async function createTextChannel(
  serverId: string,
  name: string,
): Promise<string | undefined> {
  const res = await apiRequest(endpoints.textChannels.create, {
    method: "POST",
    body: JSON.stringify({ serverId, name }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return parseCreatedEntityId(res)
}

export async function deleteTextChannel(channelId: string): Promise<void> {
  const res = await apiRequest(endpoints.textChannels.delete, {
    method: "POST",
    body: JSON.stringify({ id: channelId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function createVoiceChannel(
  serverId: string,
  name: string,
): Promise<string | undefined> {
  const res = await apiRequest(endpoints.voiceChannels.create, {
    method: "POST",
    body: JSON.stringify({ serverId, name }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return parseCreatedEntityId(res)
}

export async function deleteVoiceChannel(channelId: string): Promise<void> {
  const res = await apiRequest(endpoints.voiceChannels.delete, {
    method: "POST",
    body: JSON.stringify({ id: channelId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}