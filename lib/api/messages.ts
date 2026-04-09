import { apiRequest, readApiErrorMessage } from "@/lib/api/client"
import { endpoints } from "@/lib/api/endpoints"

export async function sendMessage(
  channelId: string,
  content: string,
): Promise<void> {
  const res = await apiRequest(endpoints.messages.send, {
    method: "POST",
    body: JSON.stringify({ channelId, content }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}

export async function deleteMessage(messageId: string): Promise<void> {
  const res = await apiRequest(endpoints.messages.delete, {
    method: "POST",
    body: JSON.stringify({ messageId }),
  })
  if (!res.ok) throw new Error(await readApiErrorMessage(res))
}