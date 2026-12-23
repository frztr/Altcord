"use client"

import { useEffect } from "react"

import { FullScreenLoadingOverlay } from "@/components/ui/FullScreenLoadingOverlay"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useRecoverOverlayStore } from "@/lib/client/recover-overlay-store"
import { installStaleBundleRecovery } from "@/lib/client/recover-stale-bundle"
import { ensureRealtimeConnected } from "@/lib/realtime/signalr-client"
import styles from "./ClientRecoveryBootstrap.module.css"

export default function ClientRecoveryBootstrap() {
  const token = useAuthStore((s) => s.token)
  const recoverOverlayVisible = useRecoverOverlayStore((s) => s.visible)

  useEffect(() => installStaleBundleRecovery(), [])

  useEffect(() => {
    if (!token) return
    const onOnline = () => ensureRealtimeConnected(token)
    const onVisible = () => {
      if (document.visibilityState === "visible") ensureRealtimeConnected(token)
    }
    window.addEventListener("online", onOnline)
    document.addEventListener("visibilitychange", onVisible)
    return () => {
      window.removeEventListener("online", onOnline)
      document.removeEventListener("visibilitychange", onVisible)
    }
  }, [token])

  if (!recoverOverlayVisible) return null

  return (
    <FullScreenLoadingOverlay title="Загрузка…" className={styles.overlay} />
  )
}
