"use client"
import { useMemo, useState } from "react"
import AddFriendDialog from "./add-friend-dialog"
import NewChatDialog from "./new-chat-dialog"
import SidebarList, { type SidebarItem } from "./sidebar-list"

import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"

import type { Friend } from "@/app/custom/nav-type"

export default function NewChatsFriends() {
    const [actionValue, setActionValue] = useState("")
    const [isAddFriendOpen, setIsAddFriendOpen] = useState(false)
    const [isNewChatOpen, setIsNewChatOpen] = useState(false)
    const friends = useMemo<Friend[]>(
        () => [
            { id: "1", name: "vovchka" },
            { id: "2", name: "vladick" },
            { id: "3", name: "seva" },
        ],
        []
    )
    const friendItems = useMemo<SidebarItem[]>(
        () => friends.map((friend) => ({ id: friend.id, label: friend.name })),
        [friends]
    )
    const handleActionChange = (value: string) => {
        setActionValue(value)
        if (value === "add-friend") setIsAddFriendOpen(true)
        if (value === "new-chat") setIsNewChatOpen(true)
        setTimeout(() => setActionValue(""), 0)
    }
    return (
        <div className="border-b border-border px-3 py-2">
            <Select value={actionValue} onValueChange={handleActionChange}>
                <SelectTrigger className="h-9 w-9 justify-center rounded-xl p-0 [&_[data-slot=select-value]]:hidden">
                    <SelectValue />
                </SelectTrigger>
                <SelectContent position="popper" side="bottom" align="start" className="min-w-44">
                    <SelectItem value="add-friend">Добавить друга</SelectItem>
                    <SelectItem value="new-chat">Новый чат</SelectItem>
                </SelectContent>
            </Select>
            <div className="mt-3 space-y-3">
                <SidebarList
                    types="Друзья"
                    items={friendItems}
                    emptyText="Нет друзей"
                    onItemClick={(id) => {
                        console.log("Open friend:", id)
                    }}
                />
            </div>
            <AddFriendDialog open={isAddFriendOpen} onOpenChange={setIsAddFriendOpen} />
            <NewChatDialog open={isNewChatOpen} onOpenChange={setIsNewChatOpen} friends={friends} />
        </div>
    )
}