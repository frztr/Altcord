import { create } from "zustand"
import type { VoiceConnectResponseDto } from "@/lib/api/dto"

export type VoicePhase =
  | "idle"
  | "connecting"
  | "connected"
  | "disconnecting"
  | "reconnecting"

export type VoiceMember = {
  id: string
  name: string
  isLocal: boolean
  isSpeaking: boolean
  micMuted: boolean
  deafened: boolean
  screenSharing: boolean
}

type VoiceUiState = {
  connected: boolean
  phase: VoicePhase
  session: VoiceConnectResponseDto | null
  statusLine: string
  members: VoiceMember[]
  setConnected: (connected: boolean) => void
  setPhase: (phase: VoicePhase) => void
  setSession: (session: VoiceConnectResponseDto | null) => void
  setStatusLine: (status: string) => void
  setMembers: (members: VoiceMember[]) => void
  reset: () => void
}

const initialState = {
  connected: false,
  phase: "idle" as VoicePhase,
  session: null as VoiceConnectResponseDto | null,
  statusLine: "",
  members: [] as VoiceMember[],
}

export const useVoiceStore = create<VoiceUiState>((set) => ({
  ...initialState,
  setConnected: (connected) => set({ connected }),
  setPhase: (phase) => set({ phase }),
  setSession: (session) => set({ session }),
  setStatusLine: (statusLine) => set({ statusLine }),
  setMembers: (members) => set({ members }),
  reset: () => set(initialState),
}))
