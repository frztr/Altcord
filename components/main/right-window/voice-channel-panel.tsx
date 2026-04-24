"use client"

import { type ReactNode, useState } from "react"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import {
  callJoin,
  voiceChannelConnect,
  voiceDisconnect,
} from "@/lib/api/voice"
import { notifyError } from "@/lib/notify"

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
  const [callId, setCallId] = useState("")
  const [busy, setBusy] = useState(false)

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
      <div className="flex flex-1 flex-col gap-4 p-4">
        <p className="text-sm text-muted-foreground">
          Голос: подключение к каналу и звонок через API.
        </p>
        <div className="flex flex-wrap gap-2">
          <Button
            type="button"
            disabled={busy}
            onClick={() => void run(() => voiceChannelConnect(channelId))}
          >
            Подключиться к голосу
          </Button>
          <Button
            type="button"
            variant="outline"
            disabled={busy}
            onClick={() => void run(() => voiceDisconnect())}
          >
            Отключить голос
          </Button>
        </div>
        <div className="space-y-2 rounded-lg border border-border p-3">
          <Label htmlFor="call-id">Идентификатор звонка (для входа)</Label>
          <div className="flex flex-wrap gap-2">
            <Input
              id="call-id"
              value={callId}
              onChange={(e) => setCallId(e.target.value)}
              placeholder="Введите идентификатор звонка"
              className="max-w-xs flex-1"
            />
            <Button
              type="button"
              variant="secondary"
              disabled={busy || !callId.trim()}
              onClick={() =>
                void run(() => callJoin(callId.trim()))
              }
            >
              Войти в звонок
            </Button>
          </div>
        </div>
      </div>
    </section>
  )
}
