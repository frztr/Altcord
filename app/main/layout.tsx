"use client"

import { RequireAuth } from "@/components/auth/RequireAuth"

export default function MainLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return <RequireAuth>{children}</RequireAuth>
}
