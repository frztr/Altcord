export type ForwardOption = {
  key: string
  chatId: string
  label: string
  group: "server" | "user"
}

export type ForwardOptions = {
  serverOptions: ForwardOption[]
  userOptions: ForwardOption[]
}
