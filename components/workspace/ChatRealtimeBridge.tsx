"use client"

import { useCallback, useEffect, useMemo, useRef } from "react"

import { useAuthStore } from "@/hooks/auth/useAuthState"
import { useChatAlertStore } from "@/hooks/chat/useChatAlertState"
import { useChatInboxStore } from "@/hooks/chat/useChatInboxState"
import { useNavStore } from "@/hooks/nav/useNavState"
import { useChatMessageCreated } from "@/hooks/realtime/useChatMessageCreated"
import { useVoiceStore } from "@/hooks/voice/useVoiceState"
import { isVoiceChannelTextChatOpen } from "@/lib/chat/voice-channel-text-chat-open"
import { useWorkspaceStore } from "@/hooks/workspace/useWorkspaceStore"
import { getChatDisplayLabel } from "@/lib/chat/get-chat-display-label"
import { resolveSenderDisplayName } from "@/lib/chat/resolve-sender-display-name"
import {
  extractChatIdFromMessageCreatedPayload,
  mapChatMessageCreatedPayload,
} from "@/lib/realtime/map-chat-message-created"

const INCOMING_SOUND_PATHS = [
  "/sounds/message-incoming.mp3",
  "/sounds/message-incoming.ogg",
  "/sounds/message-incoming.wav",
]
const INCOMING_SOUND_VOLUME = 0.35

let incomingAudioElement: HTMLAudioElement | null = null

function getIncomingAudioElement(): HTMLAudioElement | null {
  if (typeof window === "undefined") return null
  if (!incomingAudioElement) {
    const a = new Audio(INCOMING_SOUND_PATHS[0])
    a.preload = "auto"
    a.volume = INCOMING_SOUND_VOLUME
    incomingAudioElement = a
  }
  return incomingAudioElement
}

function safeDateIso(raw?: string): string {
  if (!raw) return new Date().toISOString()
  const parsed = Date.parse(raw)
  return Number.isNaN(parsed) ? new Date().toISOString() : new Date(parsed).toISOString()
}

export default function ChatRealtimeBridge() {
  const selfUserId = useAuthStore((s) => s.user?.id ?? "")
  const selfId = selfUserId.trim().toLowerCase()
  const chats = useWorkspaceStore((s) => s.chats)
  const friends = useWorkspaceStore((s) => s.friends)
  const servers = useWorkspaceStore((s) => s.servers)
  const channelsByServerId = useWorkspaceStore((s) => s.channelsByServerId)
  const serverInfoById = useWorkspaceStore((s) => s.serverInfoById)
  const selectedDmChatId = useNavStore((s) => s.selectedDmChatId)
  const selectedChannelId = useNavStore((s) => s.selectedChannelId)
  const selectedChannelKind = useNavStore((s) => s.selectedChannelKind)
  const pushAlert = useChatAlertStore((s) => s.push)
  const setPreview = useChatInboxStore((s) => s.setPreview)
  const bumpUnread = useChatInboxStore((s) => s.bumpUnread)
  const markRead = useChatInboxStore((s) => s.markRead)

  const audioRef = useRef<HTMLAudioElement | null>(null)
  const audioContextRef = useRef<AudioContext | null>(null)
  const audioUnlockedRef = useRef(false)
  const activeChatId = useMemo(
    () => selectedDmChatId ?? (selectedChannelKind === "text" ? selectedChannelId : null),
    [selectedDmChatId, selectedChannelId, selectedChannelKind],
  )

  useEffect(() => {
    if (typeof window === "undefined") return

    const unlock = () => {
      if (audioUnlockedRef.current) return
      const audio = getIncomingAudioElement()
      if (!audio) return
      audioRef.current = audio
      const Ctx = window.AudioContext || (window as typeof window & { webkitAudioContext?: typeof AudioContext }).webkitAudioContext
      if (Ctx) {
        const ctx = audioContextRef.current ?? new Ctx()
        audioContextRef.current = ctx
        void ctx.resume().catch(() => {})
      }
      audioUnlockedRef.current = true
    }

    window.addEventListener("pointerdown", unlock, { once: true })
    window.addEventListener("keydown", unlock, { once: true })
    return () => {
      window.removeEventListener("pointerdown", unlock)
      window.removeEventListener("keydown", unlock)
    }
  }, [])

  const playIncomingSound = useCallback(() => {
    const audio = getIncomingAudioElement()
    if (!audio) return

    const playFallbackBeep = async () => {
      const ctx = audioContextRef.current
      if (!ctx) return
      if (ctx.state === "suspended") {
        try {
          await ctx.resume()
        } catch {
          return
        }
      }
      const osc = ctx.createOscillator()
      const gain = ctx.createGain()
      osc.type = "sine"
      osc.frequency.value = 880
      gain.gain.value = 0.0001
      osc.connect(gain)
      gain.connect(ctx.destination)
      const now = ctx.currentTime
      gain.gain.exponentialRampToValueAtTime(0.02, now + 0.01)
      gain.gain.exponentialRampToValueAtTime(0.0001, now + 0.12)
      osc.start(now)
      osc.stop(now + 0.13)
    }

    const playAttempt = async (index: number): Promise<boolean> => {
      audio.src = INCOMING_SOUND_PATHS[index]
      audio.currentTime = 0
      try {
        await audio.play()
        return true
      } catch {
        if (index + 1 < INCOMING_SOUND_PATHS.length) {
          return playAttempt(index + 1)
        }
        return false
      }
    }

    void (async () => {
      const played = await playAttempt(0)
      if (!played) {
        await playFallbackBeep()
      }
    })()
  }, [])

  const onMessageCreated = useCallback(
    (payload: unknown) => {
      const chatId = extractChatIdFromMessageCreatedPayload(payload)
      const mapped = mapChatMessageCreatedPayload(payload)
      if (!chatId || !mapped) return

      const chatIdKey = chatId.trim().toLowerCase()
      const isVoiceChannelChat = Object.values(channelsByServerId).some((channels) =>
        channels.some(
          (c) => c.kind === "voice" && c.id.trim().toLowerCase() === chatIdKey,
        ),
      )
      const voice = useVoiceStore.getState()
      const activeVoiceId = voice.session?.voiceChatId?.trim().toLowerCase() ?? ""
      const inThisVoiceChannel =
        voice.connected && activeVoiceId === chatIdKey

      const fromSelf = mapped.fromUserId.trim().toLowerCase() === selfId
      const sentAt = safeDateIso(mapped.dateTimeSent)
      const previewText = (mapped.text ?? "").trim()
      const hasAttachments = (mapped.attachments?.length ?? 0) > 0
      const fallback =
        mapped.kind === "image"
          ? "Изображение"
          : mapped.kind === "audio"
            ? "Аудио"
            : mapped.kind === "file"
              ? "Файл"
              : ""

      setPreview(chatId, {
        fromSelf,
        sentAt,
        author: mapped.author ?? undefined,
        text: previewText || fallback || "Сообщение",
      })

      const isActiveChat =
        activeChatId?.trim().toLowerCase() === chatId.trim().toLowerCase()

      if (isActiveChat) {
        markRead(chatId, sentAt)
      }

      if (!fromSelf) {
        if (!isVoiceChannelChat) {
          const chat = chats.find((c) => c.chatId.trim().toLowerCase() === chatId.trim().toLowerCase())
          if (chat) {
            const senderName = resolveSenderDisplayName({
              fromUserId: mapped.fromUserId,
              author: mapped.author,
              chat,
              friends,
              serverMembers: undefined,
            })
            const isGroup = (chat.chatType ?? "").trim().toLowerCase() === "group"
            const title = isGroup
              ? `${getChatDisplayLabel(chat, selfUserId)} · ${senderName}`
              : senderName
            pushAlert({
              title,
              message: previewText || fallback || "Новое сообщение",
              target: { kind: "dm", chatId: chat.chatId },
            })
          } else {
            for (const [serverId, channels] of Object.entries(channelsByServerId)) {
              const channel = channels.find(
                (x) =>
                  x.kind === "text" &&
                  x.id.trim().toLowerCase() === chatId.trim().toLowerCase(),
              )
              if (!channel) continue
              const serverName = servers.find((s) => s.id === serverId)?.name ?? "Сервер"
              const members = serverInfoById[serverId]?.members
              const senderName = resolveSenderDisplayName({
                fromUserId: mapped.fromUserId,
                author: mapped.author,
                chat: undefined,
                friends,
                serverMembers: members,
              })
              pushAlert({
                title: `${serverName} · ${senderName}`,
                message: previewText || `#${channel.name}`,
                target: { kind: "server-text", serverId, channelId: channel.id },
              })
              break
            }
          }
        }

        if (!isActiveChat) {
          const skipUnreadBump =
            isVoiceChannelChat && isVoiceChannelTextChatOpen(chatIdKey)
          if (!skipUnreadBump) bumpUnread(chatId)
          const playSound = !isVoiceChannelChat || inThisVoiceChannel
          if (playSound && (previewText || hasAttachments)) playIncomingSound()
        }
      }
    },
    [
      selfId,
      selfUserId,
      chats,
      friends,
      servers,
      channelsByServerId,
      serverInfoById,
      pushAlert,
      setPreview,
      activeChatId,
      markRead,
      bumpUnread,
      playIncomingSound,
    ],
  )

  useChatMessageCreated(onMessageCreated)
  return null
}

