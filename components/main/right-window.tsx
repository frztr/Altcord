import MessageInput from "@/components/chat/message-input"
import MessageList from "@/components/chat/message-list"

const demoMessages = [
  { id: "1", author: "vovochka", text: "добро пожаловать на сервер безумные зомбе", time: "09:41" },
]

type RightWindowProps = {
  serverName: string
}

export default function RightWindow({ serverName }: RightWindowProps) {
  return (
    <section className="ml-4 flex h-[calc(100svh-2rem)] min-w-0 flex-1 flex-col overflow-hidden rounded-xl border border-border bg-card text-card-foreground">
      <div className="border-b border-border px-4 py-3 text-sm font-medium">{serverName}</div>
      <MessageList messages={demoMessages} />
      <MessageInput />
    </section>
  )
}
