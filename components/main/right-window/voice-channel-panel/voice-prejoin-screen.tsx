"use client"

import { useCallback, useState } from "react"

import { Button } from "@/components/ui/button"
import { PhoneCall } from "lucide-react"
import { ConnectingDots } from "./connecting-dots"

const MIC_HINT = "Проверьте разрешения сайта для микрофона."

type VoicePrejoinScreenProps = {
  initials: string
  channelTitle: string
  phaseLabel: string | null
  showConnectingDots: boolean
  busy: boolean
  clientId: string | null
  onJoin: () => void | Promise<void>
}

export function VoicePrejoinScreen({
  initials,
  channelTitle,
  phaseLabel,
  showConnectingDots,
  busy,
  clientId,
  onJoin,
}: VoicePrejoinScreenProps) {
  const [joinHint, setJoinHint] = useState<string | null>(null)

  const handleJoinClick = useCallback(async () => {
    setJoinHint(null)
    if (!clientId) {
      setJoinHint("Нет соединения с событиями.")
      return
    }
    if (
      (typeof window !== "undefined" && !window.isSecureContext) ||
      typeof navigator.mediaDevices?.getUserMedia !== "function"
    ) {
      setJoinHint(MIC_HINT)
      return
    }
    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        audio: true,
      })
      for (const t of stream.getTracks()) {
        t.stop()
      }
    } catch {
      setJoinHint(MIC_HINT)
      return
    }
    await onJoin()
  }, [clientId, onJoin])

  return (
    <div className="flex min-h-0 flex-1 flex-col items-center justify-center gap-6 p-8">
      <div className="relative">
        <div className="flex size-20 items-center justify-center rounded-full bg-[#3f4248] text-lg font-semibold text-[#b5bac1]">
          {initials}
        </div>
        {showConnectingDots ? (
          <div className="absolute -bottom-2 left-1/2 -translate-x-1/2">
            <ConnectingDots />
          </div>
        ) : null}
      </div>
      <div className="text-center">
        <h2 className="text-xl font-bold tracking-tight text-white">{channelTitle}</h2>
        {phaseLabel ? (
          <p className="mt-2 max-w-sm text-sm text-[#b5bac1]">{phaseLabel}</p>
        ) : null}
      </div>
      <div className="flex w-full max-w-sm flex-col items-center gap-2">
        <Button
          type="button"
          variant="secondary"
          size="lg"
          className="rounded-full bg-[#4e5058] px-8 text-white hover:bg-[#5d6169]"
          disabled={busy}
          onClick={() => void handleJoinClick()}
        >
          <PhoneCall className="mr-2 size-5" />
          {busy ? "Подключение…" : "Подключиться к голосу"}
        </Button>
        {joinHint ? (
          <p className="text-center text-xs text-amber-400/90">{joinHint}</p>
        ) : null}
      </div>
    </div>
  )
}
