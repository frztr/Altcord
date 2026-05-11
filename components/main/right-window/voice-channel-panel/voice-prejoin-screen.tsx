import { Button } from "@/components/ui/button"
import { PhoneCall } from "lucide-react"
import { ConnectingDots } from "./connecting-dots"

type VoicePrejoinScreenProps = {
  initials: string
  channelTitle: string
  phaseLabel: string | null
  showConnectingDots: boolean
  micApiOk: boolean
  busy: boolean
  clientId: string | null
  onJoin: () => void
}

export function VoicePrejoinScreen({
  initials,
  channelTitle,
  phaseLabel,
  showConnectingDots,
  micApiOk,
  busy,
  clientId,
  onJoin,
}: VoicePrejoinScreenProps) {
  return (
    <div className="flex min-h-0 flex-1 flex-col items-center justify-center gap-6 p-8">
      <div className="relative">
        <div className="flex size-20 items-center justify-center rounded-full bg-[#2b2d31] text-lg font-semibold text-[#949ba4]">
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
        <p className="mt-2 max-w-sm text-sm text-[#949ba4]">
          {phaseLabel ?? "Подключитесь, чтобы говорить с участниками канала."}
        </p>
      </div>
      {!micApiOk ? (
        <p className="max-w-md text-center text-xs text-amber-400/90">
          Микрофон доступен только по HTTPS или с localhost. Откройте сайт с защищённого адреса.
        </p>
      ) : null}
      <Button
        type="button"
        size="lg"
        className="rounded-full bg-[#23a559] px-8 text-white hover:bg-[#1e8f4d]"
        disabled={busy || !clientId || !micApiOk}
        onClick={() => void onJoin()}
      >
        <PhoneCall className="mr-2 size-5" />
        {busy ? "Подключение…" : "Подключиться к голосу"}
      </Button>
    </div>
  )
}
