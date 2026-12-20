export type Friend = {
    id: string
    name: string
}
export type SidebarItem = {
  id: string
  label: string
  isGroup?: boolean
  subtitle?: string
  meta?: string
  badge?: number
}
export type ServerItem = {
    id: string
    label: string
    icon?: string
}

export type ChannelGroup = {
    title: string
    channels: string[]
  }