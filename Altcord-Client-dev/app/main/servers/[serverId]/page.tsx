type ServerPageProps = {
  params: Promise<{ serverId: string }>
}

export default async function ServerPage({ params }: ServerPageProps) {
  const { serverId } = await params
  return <main data-server-id={serverId} />
}
