import { create } from "zustand"

type RecoverOverlayState = {
  visible: boolean
  show: () => void
}

export const useRecoverOverlayStore = create<RecoverOverlayState>((set) => ({
  visible: false,
  show: () => set({ visible: true }),
}))
