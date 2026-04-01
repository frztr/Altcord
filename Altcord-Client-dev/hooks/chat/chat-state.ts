import { create } from "zustand"

export type Friend = {
    id: string
    name: string
}

type ChatState = {
    friends: Friend[]
    isAddFriendOpen: boolean
    isNewChatOpen: boolean
    actionValue: string

    setActionValue: (value: string) => void
    setFriends: (friends: Friend[]) => void
    openAddFriend: () => void
    closeAddFriend: () => void
    openNewChat: () => void
    closeNewChat: () => void
    handleActionChange: (value: string) => void
}

export const useChatStore = create<ChatState>((set) => ({
    actionValue: "",
    isAddFriendOpen: false,
    isNewChatOpen: false,
    friends: [
        { id: "1", name: "vovchka" },
        { id: "2", name: "vladick" },
        { id: "3", name: "seva" },
    ],
    setActionValue: (value) => set({ actionValue: value }),
    setFriends: (friends) => set({ friends }),
    openAddFriend: () => set({ isAddFriendOpen: true }),
    closeAddFriend: () => set({ isAddFriendOpen: false }),
    openNewChat: () => set({ isNewChatOpen: true }),
    closeNewChat: () => set({ isNewChatOpen: false }),
    handleActionChange: (value) => {
        if (value === "add-friend") {
            set({ actionValue: value, isAddFriendOpen: true })
        } else if (value === "new-chat") {
            set({ actionValue: value, isNewChatOpen: true })
        } else {
            set({ actionValue: value })
        }
        setTimeout(() => set({ actionValue: "" }), 0)
    },
}))