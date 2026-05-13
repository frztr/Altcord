"use client"

import { createContext, useContext, useEffect, type ReactNode } from "react"

import { useAuthStore } from "@/hooks/auth/auth-state"
import {
  useVoiceRoomSessionController,
  type VoiceRoomSessionControllerValue,
} from "@/hooks/voice/use-voice-room-session"

type VoiceSessionContextValue = VoiceRoomSessionControllerValue

const VoiceSessionContext = createContext<VoiceSessionContextValue | null>(null)

export function VoiceSessionProvider({ children }: { children: ReactNode }) {
  const voice = useVoiceRoomSessionController()
  const { disconnectRoom } = voice
  const token = useAuthStore((s) => s.token)
  const hasHydrated = useAuthStore((s) => s.hasHydrated)

  useEffect(() => {
    if (!hasHydrated) return
    if (token) return
    void disconnectRoom()
  }, [hasHydrated, token, disconnectRoom])

  return (
    <VoiceSessionContext.Provider value={voice}>{children}</VoiceSessionContext.Provider>
  )
}

export function useVoiceSession(): VoiceSessionContextValue {
  const ctx = useContext(VoiceSessionContext)
  if (!ctx) {
    throw new Error("useVoiceSession должен вызываться внутри VoiceSessionProvider")
  }
  return ctx
}
