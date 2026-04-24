"use client"

import { useEffect, useState } from "react"

import LeftWindow from "@/components/main/left-window"
import RightWindow from "@/components/main/right-window"
import { useNavStore } from "@/hooks/nav/nav-state"
import UserDataBootstrap from "../workspace/user-data-bootstrap"

export default function AppShell() {
  const [mobilePane, setMobilePane] = useState<"left" | "right">("left")
  const mainView = useNavStore((s) => s.mainView)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const selectedChannelKind = useNavStore((s) => s.selectedChannelKind)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)

  useEffect(() => {
    if (mainView === "friends" || selectedDmChatId || (selectedChannelId && selectedChannelKind)) {
      setMobilePane("right")
    }
  }, [mainView, selectedChannelId, selectedChannelKind, selectedDmChatId])

  return (
    <div className="relative flex min-h-svh items-start gap-0 p-0 sm:gap-4 sm:p-4">
      <UserDataBootstrap />

      <div className={`${mobilePane === "left" ? "flex" : "hidden"} w-full sm:flex sm:w-auto`}>
        <LeftWindow />
      </div>

      <div className={`${mobilePane === "right" ? "flex" : "hidden"} min-h-0 min-w-0 w-full flex-1 sm:flex`}>
        <RightWindow onMobileBack={() => setMobilePane("left")} />
      </div>
    </div>
  )
}
