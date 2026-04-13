"use client"
import { useEffect, useState } from "react"
import { useRouter } from "next/navigation"
import { useAuthStore } from "@/hooks/auth/auth-state"

export default function MainLayout({children}: Readonly<{children: React.ReactNode}>) {

  const router = useRouter()
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  const hasHydrated = useAuthStore((state) => state.hasHydrated)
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
  return children
}