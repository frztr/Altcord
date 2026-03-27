"use client"

type DirectChat = {
  id: string
  title: string
  unread: number
}

type DirectChatsListProps = {
  chats: DirectChat[]
}

export default function DirectChatsList({ chats }: DirectChatsListProps) {
  return (
    <section>
      <p className="mb-2 text-xs uppercase tracking-wide text-muted-foreground">Чаты</p>
      <div className="space-y-1">
        {chats.map((chat) => (
          <button
            key={chat.id}
            type="button"
            className="flex w-full items-center justify-between rounded-md px-2 py-1.5 text-left text-sm hover:bg-accent"
          >
            <span>{chat.title}</span>
            {chat.unread > 0 ? (
              <span className="rounded-full bg-primary px-2 py-0.5 text-xs text-primary-foreground">
                {chat.unread}
              </span>
            ) : null}
          </button>
        ))}
      </div>
    </section>
  )
}
