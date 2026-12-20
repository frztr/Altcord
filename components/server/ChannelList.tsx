type ChannelListProps = {
  channels?: { id: string; name: string }[]
}

export default function ChannelList({ channels = [] }: ChannelListProps) {
  return <div data-count={channels.length} />
}
