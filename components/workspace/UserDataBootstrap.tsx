"use client"

import { useEffect } from "react"

import { useAuthStore } from "@/hooks/auth/useAuthState"
import { connectRealtime, disconnectRealtime } from "@/lib/realtime/signalr-client"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

export default function UserDataBootstrap() {
  const token = useAuthStore((s) => s.token)

  useEffect(() => {
    if (!token) {
      disconnectRealtime()
      return
    }
    void refreshUserWorkspace().catch(() => {})
    connectRealtime(token)
    return () => {
      disconnectRealtime()
    }
  }, [token])

  return null
}
