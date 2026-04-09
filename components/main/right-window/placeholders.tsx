"use client"

import { useState } from "react"

import { Button } from "@/components/ui/button"
import { getApiBaseUrl } from "@/lib/config"
import { refreshUserWorkspace } from "@/lib/workspace-sync"

type PlaceholderProps = { className: string }

export function HomePlaceholder({
  className,
  loadError,
}: PlaceholderProps & { loadError: string | null }) {
  const [retrying, setRetrying] = useState(false)

  const retry = async () => {
    setRetrying(true)
    try {
      await refreshUserWorkspace()
    } finally {
      setRetrying(false)
    }
  }

  return (
    <section
      className={`${className} items-center justify-center p-8 text-center`}
    >
      <div className="max-w-md space-y-4">
        {loadError ? (
          <div
            role="alert"
            className="rounded-lg border border-destructive/40 bg-destructive/10 px-3 py-2 text-left text-sm text-destructive"
          >
            <p className="font-medium">Не удалось загрузить данные</p>
            <p className="mt-1 break-words text-destructive/90">{loadError}</p>
            <p className="mt-2 text-xs text-muted-foreground">
              <code className="rounded bg-muted px-1">
                NEXT_PUBLIC_API_BASE_URL
              </code>{" "}
              (<code className="rounded bg-muted px-1">{getApiBaseUrl()}</code>).
            </p>
            <Button
              type="button"
              className="mt-3"
              size="sm"
              disabled={retrying}
              onClick={() => void retry()}
            >
              {retrying ? "Загрузка..." : "Повторить"}
            </Button>
          </div>
        ) : null}
      </div>
    </section>
  )
}

export function PickChannelPlaceholder({
  className,
  serverName,
}: PlaceholderProps & { serverName: string }) {
  return (
    <section
      className={`${className} items-center justify-center p-8 text-center`}
    >
      <div className="max-w-md space-y-2" />
    </section>
  )
}
