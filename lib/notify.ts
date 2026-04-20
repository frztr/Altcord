import { create } from "zustand"

export type NotifyKind = "success" | "error" | "info"

export type NotificationItem = {
  id: string
  kind: NotifyKind
  title: string
  message: string
}

type NotifyStore = {
  items: NotificationItem[]
  push: (item: Omit<NotificationItem, "id">, durationMs?: number) => void
  remove: (id: string) => void
  clear: () => void
}

function nextId(): string {
  if (typeof crypto !== "undefined" && typeof crypto.randomUUID === "function") {
    return crypto.randomUUID()
  }
  return `n-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`
}

export const useNotifyStore = create<NotifyStore>((set, get) => ({
  items: [],
  push: (item, durationMs = 3200) => {
    const id = nextId()
    set((s) => ({ items: [...s.items, { ...item, id }] }))
    if (durationMs > 0 && typeof window !== "undefined") {
      window.setTimeout(() => {
        get().remove(id)
      }, durationMs)
    }
  },
  remove: (id) => set((s) => ({ items: s.items.filter((x) => x.id !== id) })),
  clear: () => set({ items: [] }),
}))

export function notifySuccess(message: string, title = "") {
  useNotifyStore.getState().push({ kind: "success", title, message })
}

export function notifyError(message: string, title = "Ошибка") {
  useNotifyStore.getState().push({ kind: "error", title, message }, 4200)
}

export function notifyInfo(message: string, title = "Инфо") {
  useNotifyStore.getState().push({ kind: "info", title, message })
}
