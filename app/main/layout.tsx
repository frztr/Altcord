"use client"

import { RequireAuth } from "@/components/auth/require-auth"

export default function MainLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return <RequireAuth>{children}</RequireAuth>
}
