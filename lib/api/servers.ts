import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type {
  ActiveVoiceClientBrief,
  CreatedInviteLinkDto,
  CreatedServerDto,
  ServerInfoDto,
  ServerMemberDto,
} from "@/lib/api/dto"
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

function guidKey(value: unknown): string {
  if (typeof value !== "string") return ""
  const t = value.trim()
  return t ? t.toLowerCase() : ""
}

function parseMembersList(raw: unknown): ServerMemberDto[] {
  if (!Array.isArray(raw)) return []
  const out: ServerMemberDto[] = []
  for (const item of raw) {
    if (!item || typeof item !== "object") continue
    const o = item as Record<string, unknown>
    const id = o.id ?? o.Id
    const name = o.name ?? o.Name
    if (typeof id !== "string" || !id.trim()) continue
    out.push({
      id: id.trim(),
      name: typeof name === "string" && name.trim() ? name.trim() : id.trim(),
      avatar: typeof o.avatar === "string" ? o.avatar : typeof o.Avatar === "string" ? o.Avatar : null,
      isOnline: Boolean(o.isOnline ?? o.IsOnline),
    })
  }
  return out
}

function parseVoiceClientsByChannel(voiceChannels: unknown): Record<string, ActiveVoiceClientBrief[]> {
  if (!Array.isArray(voiceChannels)) return {}
  const out: Record<string, ActiveVoiceClientBrief[]> = {}
  for (const ch of voiceChannels) {
    if (!ch || typeof ch !== "object") continue
    const raw = ch as Record<string, unknown>
    const channelId = guidKey(raw.id ?? raw.Id)
    if (!channelId) continue
    const clientsRaw = raw.activeClients ?? raw.ActiveClients
    if (!Array.isArray(clientsRaw)) {
      out[channelId] = []
      continue
    }
    const list: ActiveVoiceClientBrief[] = []
    for (const c of clientsRaw) {
      if (!c || typeof c !== "object") continue
      const cr = c as Record<string, unknown>
      const clientId = guidKey(cr.id ?? cr.Id ?? cr.clientId ?? cr.ClientId)
      const userId = guidKey(cr.userId ?? cr.UserId)
      const nameRaw = cr.name ?? cr.Name
      const name = typeof nameRaw === "string" && nameRaw.trim() ? nameRaw.trim() : "Участник"
      if (!userId) continue
      list.push({
        clientId: clientId || userId,
        userId,
        name,
      })
    }
    out[channelId] = list
  }
  return out
}

function parseServerGetJson(payload: unknown): ServerInfoDto {
  if (!payload || typeof payload !== "object") {
    return { id: "", name: "", members: [], voiceClientsByChannelId: {} }
  }
  const r = payload as Record<string, unknown>
  const id = guidKey(r.id ?? r.Id) || ""
  const nameRaw = r.name ?? r.Name
  const name = typeof nameRaw === "string" ? nameRaw.trim() : ""
  const members = parseMembersList(r.members ?? r.Members)
  const voiceClientsByChannelId = parseVoiceClientsByChannel(r.voiceChannels ?? r.VoiceChannels)
  return {
    id,
    name,
    members,
    voiceClientsByChannelId,
  }
}

export async function fetchServerInfo(serverId: string): Promise<ServerInfoDto> {
  const res = await apiRequest(endpoints.servers.get(serverId), {
    method: "GET",
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  const payload = (await res.json()) as unknown
  const parsed = parseServerGetJson(payload)
  return {
    ...parsed,
    id: parsed.id || serverId,
    name: parsed.name || "Server",
  }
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
