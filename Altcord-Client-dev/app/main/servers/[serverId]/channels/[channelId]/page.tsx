type ChannelPageProps = {
  params: Promise<{ serverId: string; channelId: string }>
}

export default async function ChannelPage({ params }: ChannelPageProps) {
  const { serverId, channelId } = await params
  return <main data-server-id={serverId} data-channel-id={channelId} />
}
