export type Friend = {
  id: string
  name: string
}

export type ChatState = {
  friends: Friend[]
  isAddFriendOpen: boolean
  isNewChatOpen: boolean
  actionValue: string

  setActionValue: (value: string) => void
  setFriends: (friends: Friend[]) => void
  openAddFriend: () => void
  closeAddFriend: () => void
  openNewChat: () => void
  closeNewChat: () => void
  handleActionChange: (value: string) => void
}
