import AppShell from "@/components/layout/AppShell/AppShell"
import { RequireAuth } from "@/components/auth/RequireAuth"

export default function Page() {
  return (
    <RequireAuth>
      <main className="min-h-svh bg-background text-foreground">
        <AppShell />
      </main>
    </RequireAuth>
  )
}
