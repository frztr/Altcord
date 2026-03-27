type Message = {
  id: string
  author: string
  text: string
  time: string
}

type MessageListProps = {
  messages: Message[]
}

export default function MessageList({ messages }: MessageListProps) {
  return (
    <div className="flex-1 space-y-3 overflow-y-auto p-4">
      {messages.map((message) => (
        <article key={message.id} className="rounded-lg border border-zinc-800 bg-zinc-900/50 p-3">
          <div className="mb-1 flex items-center gap-2">
            <span className="text-sm font-medium text-zinc-100">{message.author}</span>
            <span className="text-xs text-zinc-500">{message.time}</span>
          </div>
          <p className="text-sm text-zinc-300">{message.text}</p>
        </article>
      ))}
    </div>
  )
}
