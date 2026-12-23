"use client"

import { createContext, useContext, useEffect, useRef, type ReactNode } from "react"

import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useRealtimeClientStore } from "@/hooks/realtime/useClientState"
import { useVoiceStore } from "@/hooks/voice/useVoiceState"
import {
  useVoiceRoomSessionController,
  type VoiceRoomSessionControllerValue,
} from "@/hooks/voice/useVoiceRoomSession"
import { voiceChannelConnect, voiceDisconnect } from "@/lib/api/voice"

type VoiceSessionContextValue = VoiceRoomSessionControllerValue

const VoiceSessionContext = createContext<VoiceSessionContextValue | null>(null)

export function VoiceSessionProvider({ children }: { children: ReactNode }) {
  const voice = useVoiceRoomSessionController()
  const { disconnectRoom } = voice
  const token = useAuthStore((s) => s.token)
  const hasHydrated = useAuthStore((s) => s.hasHydrated)
  const clientId = useRealtimeClientStore((s) => s.clientId)
  const voiceConnected = useVoiceStore((s) => s.connected)
  const voiceSession = useVoiceStore((s) => s.session)
  const setVoiceSession = useVoiceStore((s) => s.setSession)
  const voiceMigrateGenRef = useRef(0)

  useEffect(() => {
    if (!hasHydrated) return
    if (token) return
    const registeredClientId = useVoiceStore.getState().session?.connectClientId
    const fallbackClientId = useRealtimeClientStore.getState().clientId
    const disconnectClientId = registeredClientId?.trim() || fallbackClientId?.trim()
    if (disconnectClientId) {
      void voiceDisconnect(disconnectClientId).catch(() => {})
    }
    void disconnectRoom()
  }, [hasHydrated, token, disconnectRoom])

  useEffect(() => {
    if (!voiceConnected || !clientId?.trim() || !voiceSession?.voiceChatId?.trim()) return
    const registered = voiceSession.connectClientId?.trim()
    if (!registered || registered === clientId.trim()) return

    const gen = ++voiceMigrateGenRef.current
    const voiceChatId = voiceSession.voiceChatId
    void voiceChannelConnect(clientId, voiceChatId)
      .then((next) => {
        if (gen !== voiceMigrateGenRef.current) return
        if (!useVoiceStore.getState().connected) return
        setVoiceSession({ ...next, connectClientId: clientId })
      })
      .catch(() => {})
  }, [clientId, voiceConnected, voiceSession, setVoiceSession])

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
