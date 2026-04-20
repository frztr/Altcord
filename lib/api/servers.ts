import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { CreatedInviteLinkDto, CreatedServerDto, ServerInfoDto } from "@/lib/api/dto"
import type { ChannelRow } from "@/app/custom/workspace-type"

export async function createServer(name: string): Promise<CreatedServerDto> {
  const res = await apiRequest(endpoints.servers.create, {
    method: "POST",
    body: JSON.stringify({ name }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<CreatedServerDto>
}

export async function deleteServer(serverId: string): Promise<void> {
  const res = await apiRequest(endpoints.servers.delete, {
    method: "POST",
    body: JSON.stringify({ serverId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function createServerInviteLink(
  serverId: string,
  expired: string | null = null,
): Promise<CreatedInviteLinkDto> {
  const res = await apiRequest(endpoints.servers.createInviteLink, {
    method: "POST",
    body: JSON.stringify({ serverId, expired }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<CreatedInviteLinkDto>
}

export async function joinServerByLink(inviteLinkId: string): Promise<void> {
  const res = await apiRequest(endpoints.servers.joinByLink, {
    method: "POST",
    body: JSON.stringify({ inviteLinkId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function fetchServerInfo(serverId: string): Promise<ServerInfoDto> {
  const res = await apiRequest(endpoints.servers.get(serverId), {
    method: "GET",
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<ServerInfoDto>
}

type FetchedServerChannels = {
  found: boolean
  channels: ChannelRow[]
}

function normalizeChannelKind(value: unknown): "text" | "voice" {
  if (typeof value === "string" && value.toLowerCase().includes("voice")) return "voice"
  return "text"
}

function mapUnknownChannel(value: unknown, fallbackKind: "text" | "voice"): ChannelRow | null {
  if (!value || typeof value !== "object") return null
  const raw = value as Record<string, unknown>
  const id = raw.id ?? raw.Id ?? raw.channelId ?? raw.ChannelId
  const name = raw.name ?? raw.Name
  if (typeof id !== "string" || !id.trim()) return null
  if (typeof name !== "string" || !name.trim()) return null
  return {
    id,
    name,
    kind: normalizeChannelKind(raw.kind ?? raw.Kind ?? raw.channelType ?? raw.ChannelType ?? fallbackKind),
  }
}

function parseServerChannelsPayload(payload: unknown): FetchedServerChannels {
  if (!payload || typeof payload !== "object") return { found: false, channels: [] }
  const raw = payload as Record<string, unknown>

  const candidates: Array<{ list: unknown; kind: "text" | "voice" | null }> = [
    { list: raw.channels ?? raw.Channels, kind: null },
    { list: raw.textChannels ?? raw.TextChannels, kind: "text" },
    { list: raw.voiceChannels ?? raw.VoiceChannels, kind: "voice" },
  ]

  let found = false
  const byId = new Map<string, ChannelRow>()
  for (const candidate of candidates) {
    if (!Array.isArray(candidate.list)) continue
    found = true
    for (const item of candidate.list) {
      const mapped = mapUnknownChannel(item, candidate.kind ?? "text")
      if (!mapped) continue
      byId.set(mapped.id, mapped)
    }
  }

  return { found, channels: [...byId.values()] }
}

export async function fetchServerChannels(serverId: string): Promise<FetchedServerChannels> {
  const res = await apiRequest(endpoints.servers.get(serverId), {
    method: "GET",
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  const payload = (await res.json()) as unknown
  return parseServerChannelsPayload(payload)
}

export async function leaveServer(serverId: string): Promise<void> {
  const res = await apiRequest(endpoints.servers.leave, {
    method: "POST",
    body: JSON.stringify({ serverId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}
