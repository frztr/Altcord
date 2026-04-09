export async function voiceDisconnect(): Promise<void> {
  throw new Error("Голосовой API не подключён на сервере")
}

export async function voiceChannelConnect(_channelId: string): Promise<void> {
  throw new Error("Голосовой API не подключён на сервере")
}

export async function callJoin(_callId: string): Promise<void> {
  throw new Error("Голосовой API не подключён на сервере")
}
