import { create } from "zustand"
import { createJSONStorage, persist } from "zustand/middleware"
import type { AuthState, User } from "@/app/custom/auth-store-type"

export type { AuthState, User } from "@/app/custom/auth-store-type"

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