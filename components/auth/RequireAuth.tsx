"use client"

import "webrtc-adapter"

import { type ReactNode } from "react"
import { useRequireAuth } from "@/hooks/auth/useRequireAuth"

type RequireAuthProps = {
  children: ReactNode
}

export function RequireAuth({ children }: RequireAuthProps) {
  const { hydrationReady, isAuthenticated } = useRequireAuth()

  if (!hydrationReady) return null
  if (!isAuthenticated) return null
  return <>{children}</>
}
