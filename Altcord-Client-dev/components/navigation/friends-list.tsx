"use client"

type FriendStatus = "online" | "offline"

export type Friend = {
  id: string
  name: string
  status: FriendStatus
}

type FriendsListProps = {
  friends: Friend[]
}

export default function FriendsList({ friends }: FriendsListProps) {
  return (
    <section>
      <p className="mb-2 text-xs uppercase tracking-wide text-muted-foreground">Друзья</p>
      <div className="space-y-1">
        {friends.map((friend) => (
          <button
            key={friend.id}
            type="button"
            className="flex w-full items-center justify-between rounded-md px-2 py-1.5 text-left text-sm hover:bg-accent"
          >
            <span>{friend.name}</span>
            <span className="text-xs text-muted-foreground">{friend.status}</span>
          </button>
        ))}
      </div>
    </section>
  )
}
