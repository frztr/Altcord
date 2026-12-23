"use client"

import { createContext, useContext, type ReactNode } from "react"

import { useVoiceSessionManager } from "@/hooks/voice/useVoiceSessionManager"
import type { VoiceRoomSessionControllerValue } from "@/hooks/voice/useVoiceRoomSession"

type VoiceSessionContextValue = VoiceRoomSessionControllerValue

const VoiceSessionContext = createContext<VoiceSessionContextValue | null>(null)

export function VoiceSessionProvider({ children }: { children: ReactNode }) {
  const voiceSessionManager = useVoiceSessionManager()

  return (
    <VoiceSessionContext.Provider value={voiceSessionManager}>
      {children}
    </VoiceSessionContext.Provider>
  )
}

export function useVoiceSession(): VoiceSessionContextValue {
  const ctx = useContext(VoiceSessionContext)
  if (!ctx) {
    throw new Error(
      "useVoiceSession должен вызываться внутри VoiceSessionProvider"
    )
  }
  return ctx
}
