import {
    HubConnection,
    HubConnectionBuilder,
    HubConnectionState,
    LogLevel,
} from "@microsoft/signalr"

import { getApiBaseUrl } from "@/lib/config"

import { useNavStore } from "@/hooks/nav/nav-state"
import { useWorkspaceStore } from "@/hooks/workspace/workspace-store"

import { refreshUserWorkspace } from "@/hooks/workspace/workspace-hooks"

type IdLike = string | { value: string } | null | undefined

type SignalrEnvelope<TArgs = unknown> = {
    type?: number
    target?: string
    arguments?: TArgs[]
}

export type ChatMessageCreatedPayload = {
    chatId: IdLike
    userId: IdLike
    messageId: string
    dateTimeSent: string
    kind: "text" | "image" | "file" | "audio"
    text: string | null
    attachments: {
        type: "image" | "file" | "audio"
        src: string
        size: number
    }[]
}

type ChannelEventPayload = {
    serverId: IdLike
    channelId: IdLike
    id?: IdLike
    name?: string
    kind?: "text" | "voice" | string
    channelType?: "text" | "voice" | string
}

type ServerDeletedPayload = {
    serverId: IdLike
    id?: IdLike
}

type ServerMemberJoinedPayload = {
    serverId: IdLike
    userId?: IdLike
    name?: string | null
    avatar?: string | null
    isOnline?: boolean
}

let currentConnection: HubConnection | null = null
let conn