"use client"

import { useState } from "react"

import { Button } from "@/components/ui/Button"
import { getApiBaseUrl } from "@/lib/config"
import { refreshUserWorkspace } from "@/lib/workspace-sync"
import styles from "./PlaceHolders.module.css"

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
    <section className={`${className} ${styles.section}`}>
      <div className={styles.inner}>
        {loadError ? (
          <div role="alert" className={styles.alert}>
            <p className={styles.alertTitle}>Не удалось загрузить данные</p>
            <p className={styles.alertMessage}>{loadError}</p>
            <p className={styles.alertHint}>
              <code className={styles.code}>NEXT_PUBLIC_API_BASE_URL</code> (
              <code className={styles.code}>{getApiBaseUrl()}</code>).
            </p>
            <Button
              type="button"
              className={styles.retryButton}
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

export function PickChannelPlaceholder({ className }: PlaceholderProps) {
  return (
    <section className={`${className} ${styles.section}`}>
      <div className={styles.pickInner} />
    </section>
  )
}
