"use client"
import { useAuthStore } from "@/hooks/auth/auth-state"
import { useRouter } from "next/navigation"
import { useEffect } from "react"

export default function AuthLayout({children}: Readonly<{children: React.ReactNode}>) {
  const router = useRouter()
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  useEffect(() => {
    if (isAuthenticated) {
      router.replace("/main")
    }
  }, [isAuthenticated, router])
  return children
}