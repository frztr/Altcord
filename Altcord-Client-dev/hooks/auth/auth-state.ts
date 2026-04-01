import { create } from "zustand"

type User = {
    id: string
    username: string
}

type AuthState = {
    user: User | null
    isAuthenticated: boolean
    token: string | null
    login: (user: User, token: string) => void
    logout: () => void
    setUser: (partialUser: Partial<User>) => void
}

export const useAuthStore = create<AuthState>((set, get) => ({
    user: null,
    token: null,
    isAuthenticated: false,

    login: (user: User, token: string) => {
        set({ user, token, isAuthenticated: true })
    },
    logout: () => {
        set({ user: null, token: null, isAuthenticated: false })
    },

    setUser: (partialUser: Partial<User>) => {
        const currentUser = get().user
        if (!currentUser) return
        set({ user: { ...currentUser, ...partialUser } })
    }
}))