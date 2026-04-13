export async function voiceDisconnect(): Promise<void> {
  throw new Error("Голосовой API не подключён на сервере")
}

export async function voiceChannelConnect(channelId: string): Promise<void> {
  void channelId
  throw new Error("Голосовой API не подключён на сервере")
}

export async function callJoin(callId: string): Promise<void> {
  void callId
  throw new Error("Голосовой API не подключён на сервере")
}
