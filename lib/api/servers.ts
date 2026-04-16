import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { CreatedInviteLinkDto, CreatedServerDto, ServerInfoDto } from "@/lib/api/dto"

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

export async function leaveServer(serverId: string): Promise<void> {
  const res = await apiRequest(endpoints.servers.leave, {
    method: "POST",
    body: JSON.stringify({ serverId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}
