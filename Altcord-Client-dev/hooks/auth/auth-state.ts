import { create } from "zustand"
import { createJSONStorage, persist } from "zustand/middleware"

type User = {
    id: string
    username: string
}

type AuthState = {
    user: User | null
    isAuthenticated: boolean
    token: string | null
    hasHydrated: boolean
    login: (user: User, token: string) => void
    logout: () => void
    setUser: (partialUser: Partial<User>) => void
}

export const useAuthStore = create<AuthState>()(
    persist(
        (set, get) => ({
            user: null,
            token: null,
            isAuthenticated: false,
            hasHydrated: false,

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
            },
        }),
        {
            name: "altcord.auth.v1",
            storage: createJSONStorage(() => localStorage),
            partialize: (state) => ({
                user: state.user,
                token: state.token,
                isAuthenticated: state.isAuthenticated,
            }),
            onRehydrateStorage: () => () => {
                useAuthStore.setState({ hasHydrated: true })
            },
        },
    ),
)