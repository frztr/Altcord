"use client"

import { type ReactNode, useState } from "react"

import { Button } from "@/components/ui/button"
import {
  voiceChannelConnect,
  voiceDisconnect,
} from "@/lib/api/voice"
import { notifyError } from "@/lib/notify"
import { PhoneCall, PhoneOff, Volume2 } from "lucide-react"
import type { VoiceConnectResponseDto } from "@/lib/api/dto"

type VoiceChannelPanelProps = {
  className: string
  header: string
  channelId: string
  mobileBackAction?: ReactNode
}

export default function VoiceChannelPanel({
  className,
  header,
  channelId,
  mobileBackAction,
}: VoiceChannelPanelProps) {
  const [busy, setBusy] = useState(false)
  const [connected, setConnected] = useState(false)
  const [session, setSession] = useState<VoiceConnectResponseDto | null>(null)

  const run = async (fn: () => Promise<void>) => {
    setBusy(true)
    try {
      await fn()
    } catch (e) {
      notifyError(e instanceof Error ? e.message : "Ошибка")
    } finally {
      setBusy(false)
    }
  }

  return (
    <section className={className}>
      <div className="flex items-center gap-2 border-b border-border px-4 py-3 text-sm font-medium">
        {mobileBackAction}
        {header}
      </div>
      <div className="flex flex-1 items-center justify-center p-6">
        <div className="mx-auto flex w-full max-w-md flex-col items-center text-center">
            <div className="mb-4 flex size-14 items-center justify-center rounded-full bg-muted text-muted-foreground">
              <Volume2 className="size-7" />
            </div>
            <h2 className="text-xl font-semibold tracking-tight">
              {header.split("›").at(-1)?.trim() || "Голосовой канал"}
            </h2>
            <p className="mt-2 text-sm text-muted-foreground">
              {connected
                ? "Вы в голосовом канале. Можно говорить."
                : "Сейчас в голосовом чате никого нет"}
            </p>
            <div className="mt-5">
              {connected ? (
                <Button
                  type="button"
                  variant="outline"
                  disabled={busy}
                  onClick={() =>
                    void run(async () => {
                      await voiceDisconnect()
                      setConnected(false)
                    setSession(null)
                    })
                  }
                >
                  <PhoneOff className="mr-2 size-4" />
                  {busy ? "Отключение..." : "Покинуть голосовой канал"}
                </Button>
              ) : (
                <Button
                  type="button"
                  disabled={busy}
                  onClick={() =>
                    void run(async () => {
                      const connectSession = await voiceChannelConnect(channelId)
                      setSession(connectSession)
                      setConnected(true)
                    })
                  }
                >
                  <PhoneCall className="mr-2 size-4" />
                  {busy ? "Подключение..." : "Присоединиться к голосовому каналу"}
                </Button>
              )}
            </div>
          {session ? (
            <div className="mt-4 w-full rounded-md border border-border bg-muted/20 p-3 text-left text-xs text-muted-foreground">
              <p className="truncate">LiveKit: {session.liveKitUrl}</p>
            </div>
          ) : null}
        </div>
      </div>
    </section>
  )
}
