import { useNavStore } from "@/hooks/nav/useNavState"
import { useVoiceSession } from "@/components/voice/VoiceSessionContext"
import { useTheme } from "next-themes"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useRouter } from "next/navigation"
import { useRealtimeClientStore } from "@/hooks/realtime/useClientState"
import { useVoiceStore } from "@/hooks/voice/useVoiceState"

export const useUserVoicePanel = () => {
  const {
    busy,
    members,
    toggleScreenShare,
    leaveVoice,
    micAvailable,
    toggleMic,
    headphonesOn,
    toggleHeadphones,
  } = useVoiceSession()

  const setMenuValue = useNavStore((s) => s.setMenuValue)

  const menuValue = useNavStore((s) => s.menuValue)

  const { resolvedTheme, setTheme } = useTheme()

  const resetWorkspace = useWorkspaceStore((s) => s.reset)

  const resetNavigation = useNavStore((s) => s.resetNavigation)

  const logout = useAuthStore((state) => state.logout)

  const router = useRouter()

  const handleMenuAction = (value: string) => {
    setMenuValue(value)

    if (value === "theme") {
      setTheme(resolvedTheme === "dark" ? "light" : "dark")
    } else if (value === "logout") {
      resetWorkspace()
      resetNavigation()
      logout()
      router.replace("/auth/login")
    }
    setTimeout(() => setMenuValue(""), 0)
  }

  const screenSharing = Boolean(members.find((m) => m.isLocal)?.screenSharing)

  const clientId = useRealtimeClientStore.getState().clientId

  const connected = useVoiceStore((s) => s.connected)

  const disconnect = async () => {
    if (!clientId) throw new Error("Нет соединения с событиями.")
    await leaveVoice(clientId)
  }

  return {
    isMicOn: micAvailable,
    isHeadphonesOn: headphonesOn,
    isScreenSharing: screenSharing,
    isVoiceConnected: connected,
    isVoiceDisabled: busy,
    toggleMic,
    toggleHeadphones,
    toggleScreenShare,
    menuValue,
    setMenuValue,
    handleMenuAction,
    disconnect,
  }
}