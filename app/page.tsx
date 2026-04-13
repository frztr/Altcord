import AppShell from "@/components/layout/app-shell"
import { RequireAuth } from "@/components/auth/require-auth"

export default function Page() {
  return (
    <RequireAuth>
      <main className="min-h-svh bg-background text-foreground">
        <AppShell />
      </main>
    </RequireAuth>
  )
}
