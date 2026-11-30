"use client"

import { AlertCircle, CheckCircle2, Info } from "lucide-react"

import { useNotifyStore, type NotificationItem } from "@/lib/notify"
import { cn } from "@/lib/utils"

function iconFor(item: NotificationItem) {
  if (item.kind === "success") return <CheckCircle2 className="size-4 text-zinc-300" />
  if (item.kind === "error") return <AlertCircle className="size-4 text-zinc-300" />
  return <Info className="size-4 text-zinc-300" />
}

export default function NotificationCenter() {
  const items = useNotifyStore((s) => s.items)
  const remove = useNotifyStore((s) => s.remove)

  return (
    <div className="pointer-events-none fixed top-4 right-4 z-[100] flex w-[min(92vw,360px)] flex-col gap-2">
      {items.map((item) => (
        <button
          key={item.id}
          type="button"
          className={cn(
            "pointer-events-auto w-full rounded-xl border p-3 text-left shadow-lg backdrop-blur-md transition",
            "animate-in fade-in-0 slide-in-from-top-2 zoom-in-95",
            "border-zinc-500/30 bg-zinc-900/55",
          )}
          onClick={() => remove(item.id)}
          aria-label={`${item.title}`}
        >
          <div className="flex items-start gap-2.5">
            <span className="mt-0.5">{iconFor(item)}</span>
            <div className="min-w-0">
              {item.title ? <p className="text-sm font-semibold">{item.title}</p> : null}
              <p className={cn("text-xs text-muted-foreground", item.title ? "mt-0.5" : "text-sm")}>
                {item.message}
              </p>
            </div>
          </div>
        </button>
      ))}
    </div>
  )
}
