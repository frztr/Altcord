export type User = {
  id: string
  username: string
}

export type AuthState = {
  user: User | null
  isAuthenticated: boolean
  token: string | null
  hasHydrated: boolean
  login: (user: User, token: string) => void
  logout: () => void
  setUser: (partialUser: Partial<User>) => void
}
