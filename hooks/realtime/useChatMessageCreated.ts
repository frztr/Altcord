import { useEffect } from "react"

import { subscribeChatMessageCreated } from "@/lib/realtime/signalr-client"

export function useChatMessageCreated(handler: (payload: unknown) => void): void {
  useEffect(() => {
    return subscribeChatMessageCreated(handler)
  }, [handler])
}
