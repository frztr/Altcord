let openChannelKey: string | null = null

export function setVoiceChannelTextChatOpen(channelId: string | null): void {
  const key = channelId?.trim().toLowerCase() ?? ""
  openChannelKey = key || null
}

export function isVoiceChannelTextChatOpen(channelId: string): boolean {
  const key = channelId.trim().toLowerCase()
  return Boolean(key && openChannelKey === key)
}
