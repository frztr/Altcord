type ServerListProps = {
  items?: { id: string; name: string }[]
}

export default function ServerList({ items = [] }: ServerListProps) {
  return <div data-count={items.length} />
}
