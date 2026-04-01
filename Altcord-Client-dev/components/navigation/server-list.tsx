import type { ServerItem } from "@/app/custom/nav-type"

type ServerListProps = {
  items?: ServerItem[]
}

export default function ServerList({ items = [] }: ServerListProps) {
  return <div data-count={items.length} />
}