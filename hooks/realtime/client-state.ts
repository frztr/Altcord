import { create } from "zustand";

type RealtimeClientState = {
    clientId: string | null
    setClientId: (id: string | null) => void
}

export const useRealtimeClientStore = create<RealtimeClientState>((set) => ({
    clientId: null,
    setClientId: (id) => set({ clientId: id }),
  }))