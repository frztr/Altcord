"use client"

import ChannelSidebar from "@/components/navigation/channel-sidebar"
import ServerRail from "@/components/navigation/server-rail"
import UserPresenceBar from "@/components/layout/user-presence-bar"
import { useTheme } from "next-themes"
import NewChatsFriends from "@/components/navigation/new-chats-friends"
import MainMenu from "@/components/navigation/main-menu"
import {useRouter} from "next/navigation"
import { useNavStore } from "@/hooks/nav/nav-state"
import { useAuthStore } from "@/hooks/auth/auth-state"


export default function LeftWindow() {

    const { selectedServerId, setSelectedServerId, menuValue, setMenuValue } = useNavStore()
    const logout = useAuthStore((state) => state.logout)
    const { resolvedTheme, setTheme } = useTheme()
    const router = useRouter()
    const servers = [{ id: "1", label: "S1" }]

    const serverConfig: Record<
        string,
        { name: string; groups: { title: string; channels: string[] }[] }
    > = {
        "1": {
            name: "Server 1",
            groups: [{ title: "Text channels", channels: ["шизопитек"] }],
        },
    }

    const selected = selectedServerId ? serverConfig[selectedServerId] : null
    const handleMenuAction = (value: string) => {
        setMenuValue(value)

        if (value === "theme") {
            setTheme(resolvedTheme === "dark" ? "light" : "dark")
        } else {
            console.log(`Selected action: ${value}`)
        }
        if (value === "logout") {
            logout()
            router.replace("/auth/login")
        }
        setTimeout(() => setMenuValue(""), 0)
    }

    return (
        <section className="flex h-[calc(100svh-2rem)] w-[320px] overflow-hidden rounded-xl border border-border bg-card text-card-foreground">
            <div className="relative">
                <ServerRail
                    servers={servers}
                    selectedServerId={selectedServerId}
                    onSelectServer={setSelectedServerId}
                    onBack={() => setSelectedServerId(null)}
                />
                <div className="absolute bottom-3 left-1/2 z-20 -translate-x-1/2">
                    <MainMenu
                        menuValue={menuValue}
                        onMenuValueChange={handleMenuAction}
                    />
                </div>
            </div>
            {selected ? (
                <ChannelSidebar serverName={selected.name} groups={selected.groups} />
            ) : (
                <AllChatsPanel />
            )}
        </section>
    )
}

function AllChatsPanel() {
    return (

        <div className="flex w-64 min-h-0 flex-col border-r border-border bg-muted">
            <NewChatsFriends />
            <div className="flex-1 items-center justify-center text-sm text-muted-foreground grid place-items-center">
                All chats
            </div>
            <UserPresenceBar username="vovochka" />
        </div>

    )
}
