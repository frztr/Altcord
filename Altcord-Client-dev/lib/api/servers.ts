import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"
import type { CreatedServerDto } from "@/lib/api/dto"

export async function createServer(name: string): Promise<CreatedServerDto> {
  const res = await apiRequest(endpoints.servers.create, {
    method: "POST",
    body: JSON.stringify({ name }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
  return res.json() as Promise<CreatedServerDto>
}

/** После появления POST /servers/delete на бэке. */
export async function deleteServer(serverId: string): Promise<void> {
  const res = await apiRequest(endpoints.servers.delete, {
    method: "POST",
    body: JSON.stringify({ serverId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}