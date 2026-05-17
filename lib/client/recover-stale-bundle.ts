import { useRecoverOverlayStore } from "@/lib/client/recover-overlay-store"

const RELOAD_GUARD_KEY = "altcord:chunk-reload-at"

export function tryRecoverStaleBundle(_reason: string): boolean {
  if (typeof window === "undefined") return false
  const now = Date.now()
  const last = Number(sessionStorage.getItem(RELOAD_GUARD_KEY) || "0")
  if (now - last < 15_000) return false
  sessionStorage.setItem(RELOAD_GUARD_KEY, String(now))
  useRecoverOverlayStore.getState().show()
  requestAnimationFrame(() => {
    window.location.reload()
  })
  return true
}

export function isStaleBundleError(message: string): boolean {
  const m = message.toLowerCase()
  return (
    m.includes("chunkloaderror") ||
    m.includes("loading chunk") ||
    m.includes("failed to fetch dynamically imported module") ||
    m.includes("importing a module script failed") ||
    m.includes("error loading dynamically imported module")
  )
}

export function installStaleBundleRecovery(): () => void {
  if (typeof window === "undefined") return () => {}

  const onError = (event: ErrorEvent) => {
    const msg = event.message || (event.error instanceof Error ? event.error.message : "")
    if (!isStaleBundleError(msg)) return
    event.preventDefault()
    tryRecoverStaleBundle(msg)
  }

  const onRejection = (event: PromiseRejectionEvent) => {
    const reason = event.reason
    const msg =
      reason instanceof Error
        ? reason.message
        : typeof reason === "string"
          ? reason
          : ""
    if (!msg || !isStaleBundleError(msg)) return
    event.preventDefault()
    tryRecoverStaleBundle(msg)
  }

  window.addEventListener("error", onError)
  window.addEventListener("unhandledrejection", onRejection)
  return () => {
    window.removeEventListener("error", onError)
    window.removeEventListener("unhandledrejection", onRejection)
  }
}
