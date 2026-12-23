"use client"

import { useEffect, useState } from "react"

import LeftWindow from "@/components/main/LeftWindow/LeftWindow"
import RightWindow from "@/components/main/RightWindow/RightWindow"
import ChatAlertsOverlay from "@/components/workspace/ChatAlertsOverlay"
import ChatRealtimeBridge from "@/components/workspace/ChatRealtimeBridge"
import { useNavStore } from "@/hooks/nav/useNavState"
import { VoiceSessionProvider } from "@/components/voice/VoiceSessionContext"
import ClientRecoveryBootstrap from "@/components/client/ClientRecoveryBootstrap/ClientRecoveryBootstrap"
import UserDataBootstrap from "../../workspace/UserDataBootstrap"
import styles from "./AppShell.module.css"

export default function AppShell() {
  const [mobilePane, setMobilePane] = useState<"left" | "right">("left")
  const mainView = useNavStore((s) => s.mainView)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const selectedChannelKind = useNavStore((s) => s.selectedChannelKind)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)
  const setMainView = useNavStore((s) => s.setMainView)
  const setSelectedChannel = useNavStore((s) => s.setSelectedChannel)
  const setSelectedDmChat = useNavStore((s) => s.setSelectedDmChat)
  const shouldShowRightPane =
    mainView === "friends" || Boolean(selectedDmChatId) || Boolean(selectedChannelId && selectedChannelKind)
  const currentMobilePane = shouldShowRightPane ? "right" : mobilePane

  useEffect(() => {
    if (typeof window === "undefined") return

    const isMobile = () => window.matchMedia("(max-width: 639px)").matches
    if (isMobile()) {
      window.history.pushState({ altcord: true }, "")
    }

    const onPopState = () => {
      if (!isMobile()) return

      let handled = false
      if (selectedDmChatId) {
        setSelectedDmChat(null)
        handled = true
      } else if (selectedChannelId && selectedChannelKind) {
        setSelectedChannel(null, null)
        handled = true
      } else if (mainView === "friends") {
        setMainView("chat")
        handled = true
      }

      if (handled) {
        setMobilePane("left")
        window.history.pushState({ altcord: true }, "")
      }
    }

    window.addEventListener("popstate", onPopState)
    return () => window.removeEventListener("popstate", onPopState)
  }, [
    mainView,
    selectedChannelId,
    selectedChannelKind,
    selectedDmChatId,
    setMainView,
    setSelectedChannel,
    setSelectedDmChat,
  ])

  return (
    <div className={styles["application-root"]}>
      <UserDataBootstrap />
      <ClientRecoveryBootstrap />
      <ChatRealtimeBridge />
      <ChatAlertsOverlay />
      <VoiceSessionProvider>
        <div
          className={`${currentMobilePane === "left" ? styles["panel--visible"] : styles["panel--hidden"]} ${styles["left-panel"]}`}
        >
          <LeftWindow />
        </div>

        <div
          className={`${currentMobilePane === "right" ? styles["panel--visible"] : styles["panel--hidden"]} ${styles["right-panel"]}`}
        >
          <RightWindow onMobileBack={() => setMobilePane("left")} />
        </div>
      </VoiceSessionProvider>
    </div>
  )
}