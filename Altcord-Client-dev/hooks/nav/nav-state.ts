import { create } from "zustand"

type NavState = {
    selectedServerId: string | null
    menuValue: string
    setSelectedServerId: (id: string | null) => void
    setMenuValue: (value: string) => void
    resetMenuValue: () => void
}

export const useNavStore = create<NavState>((set) => ({
    selectedServerId: null,
    menuValue: "",
    
    setSelectedServerId: (id: string | null) => set({ selectedServerId: id }),
    setMenuValue: (value: string) => set({ menuValue: value }),
    resetMenuValue: () => set({ menuValue: "" }),
}))
