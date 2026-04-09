"use client"

import { useEffect } from "react"

import { useAuthStore } from "@/hooks/auth/auth-state"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

export default function UserDataBootstrap() {
  const token = useAuthStore((s) => s.token)

  useEffect(() => {
    if (!token) return
    void refreshUserWorkspace().catch(() => {})
  }, [token])

  return null
}
