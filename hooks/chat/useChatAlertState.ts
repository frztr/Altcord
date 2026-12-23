import { create } from "zustand"

type AlertTarget =
  | { kind: "dm"; chatId: string }
  | { kind: "server-text"; serverId: string; channelId: string }

export type ChatAlertItem = {
  id: string
  title: string
  message: string
  target: AlertTarget
}

type UseChatAlertState = {
  items: ChatAlertItem[]
  push: (item: Omit<ChatAlertItem, "id">, durationMs?: number) => void
  remove: (id: string) => void
}

function nextId(): string {
  if (typeof crypto !== "undefined" && typeof crypto.randomUUID === "function") {
    return crypto.randomUUID()
  }
  return `ca-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`
}

export const useChatAlertStore = create<UseChatAlertState>((set, get) => ({
  items: [],
  push: (item, durationMs = 4500) => {
    const id = nextId()
    set((s) => ({ items: [...s.items, { ...item, id }] }))
    if (durationMs > 0 && typeof window !== "undefined") {
      window.setTimeout(() => get().remove(id), durationMs)
    }
  },
  remove: (id) => set((s) => ({ items: s.items.filter((x) => x.id !== id) })),
}))

