"use client"

import "webrtc-adapter"

import { useEffect, useState, type ReactNode } from "react"
import { useRouter } from "next/navigation"

import { useAuthStore } from "@/hooks/auth/auth-state"

type RequireAuthProps = {
  children: ReactNode
}


export function RequireAuth({ children }: RequireAuthProps) {
  const router = useRouter()
  const isAuthenticated = useAuthStore((s) => s.isAuthenticated)
  const hasHydrated = useAuthStore((s) => s.hasHydrated)
  const [hydrationDelayPassed, setHydrationDelayPassed] = useState(false)
  const hydrationReady = hasHydrated || hydrationDelayPassed

  useEffect(() => {
    if (hasHydrated) return
    const timer = setTimeout(() => setHydrationDelayPassed(true), 300)
    return () => clearTimeout(timer)
  }, [hasHydrated])

  useEffect(() => {
    if (hydrationReady && !isAuthenticated) {
      router.replace("/auth/login")
    }
  }, [hydrationReady, isAuthenticated, router])

  if (!hydrationReady) return null
  if (!isAuthenticated) return null
  return <>{children}</>
}
