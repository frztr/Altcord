"use client"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useRouter } from "next/navigation"
import { useEffect, useState } from "react"

export default function AuthLayout({children}: Readonly<{children: React.ReactNode}>) {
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
    if (hydrationReady && isAuthenticated) {
      router.replace("/main")
    }
  }, [hydrationReady, isAuthenticated, router])

  if (!hydrationReady) {
    return (
      <main className="flex min-h-screen items-center justify-center p-4 text-sm text-muted-foreground">
        Загрузка...
      </main>
    )
  }
  if (isAuthenticated) return null
  return children
}