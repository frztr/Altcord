"use client"
import { useEffect } from "react"
import { useRouter } from "next/navigation"
import { useAuthStore } from "@/hooks/auth/auth-state"

export default function MainLayout({children}: Readonly<{children: React.ReactNode}>) {

  const router = useRouter()
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)

  useEffect(() => {
    if (!isAuthenticated) {
      router.replace("/auth/login")
    }
    
  }, [isAuthenticated, router])
  if (!isAuthenticated) return null
  return children
}