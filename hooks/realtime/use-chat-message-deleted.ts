import { useEffect } from "react"

import { subscribeChatMessageDeleted } from "@/lib/realtime/signalr-client"

export function useChatMessageDeleted(handler: (payload: unknown) => void): void {
  useEffect(() => {
    return subscribeChatMessageDeleted(handler)
  }, [handler])
}
