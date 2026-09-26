"use client"

import { FormEvent, useEffect, useRef, useState } from "react"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Paperclip, SendHorizonal } from "lucide-react"

type MessageInputProps = {
  onSend: (text: string, files?: File[]) => void | Promise<void>
  disabled?: boolean
  placeholder?: string
  droppedFiles?: File[]
  dropEventId?: number
}

export default function MessageInput({
  onSend,
  disabled,
  placeholder = "Написать сообщение…",
  droppedFiles = [],
  dropEventId = 0,
}: MessageInputProps) {
  const [value, setValue] = useState("")
  const [files, setFiles] = useState<File[]>([])
  const [dragActive, setDragActive] = useState(false)
  const fileInputRef = useRef<HTMLInputElement | null>(null)
  const textInputRef = useRef<HTMLInputElement | null>(null)

  useEffect(() => {
    if (!disabled) {
      textInputRef.current?.focus()
    }
  }, [disabled])

  useEffect(() => {
    if (dropEventId <= 0 || droppedFiles.length === 0) return
    const timer = window.setTimeout(() => {
      setFiles((prev) => [...prev, ...droppedFiles])
      textInputRef.current?.focus()
    }, 0)
    return () => window.clearTimeout(timer)
  }, [dropEventId, droppedFiles])

  const addFiles = (incoming: FileList | null) => {
    if (!incoming || incoming.length === 0) return
    const next = Array.from(incoming)
    setFiles((prev) => [...prev, ...next])
  }

  const submit = async () => {
    const t = value.trim()
    if ((!t && files.length === 0) || disabled) return
    const sendFiles = [...files]
    setValue("")
    setFiles([])
    if (fileInputRef.current) fileInputRef.current.value = ""
    await onSend(t, sendFiles)
  }

  const onSubmit = (e: FormEvent) => {
    e.preventDefault()
    void submit()
  }

  return (
    <div className="border-t border-border p-3">
      <form
        className={`flex flex-nowrap items-center gap-2 rounded-md ${dragActive ? "bg-accent/40" : ""}`}
        onSubmit={onSubmit}
        onDragEnter={(e) => {
          e.preventDefault()
          setDragActive(true)
        }}
        onDragOver={(e) => {
          e.preventDefault()
          setDragActive(true)
        }}
        onDragLeave={(e) => {
          e.preventDefault()
          setDragActive(false)
        }}
        onDrop={(e) => {
          e.preventDefault()
          setDragActive(false)
          addFiles(e.dataTransfer.files)
        }}
      >
        <label className="inline-flex shrink-0">
          <input
            ref={fileInputRef}
            type="file"
            multiple
            accept="image/*,audio/*,.pdf,.doc,.docx,.zip,.txt"
            className="hidden"
            disabled={disabled}
            onChange={(e) => {
              addFiles(e.target.files)
              e.currentTarget.value = ""
            }}
          />
          <Button className="p-1.5" type="button" variant="ghost" disabled={disabled} asChild>
            <Paperclip size={44} />
          </Button>
        </label>
        <Input
          ref={textInputRef}
          value={value}
          onChange={(e) => setValue(e.target.value)}
          onPaste={(e) => {
            const clipboard = e.clipboardData
            if (!clipboard) return

            const fileItems = Array.from(clipboard.items ?? [])
              .filter((item) => item.kind === "file")
              .map((item) => item.getAsFile())
              .filter((file): file is File => file instanceof File)

            if (fileItems.length === 0) {
              addFiles(clipboard.files)
              return
            }

            // Если вставляем файл(ы), не вставляем в input лишний текст-мета.
            e.preventDefault()
            const dt = new DataTransfer()
            for (const file of fileItems) {
              dt.items.add(file)
            }
            addFiles(dt.files)
          }}
          placeholder={
            files.length > 0 ? "Подпись к файлу (необязательно)…" : placeholder
          }
          disabled={disabled}
          className="h-10 min-w-0 flex-1"
        />
        <Button
          type="submit"
          size="sm"
          className="shrink-0 px-3"
          disabled={disabled || (!value.trim() && files.length === 0)}
        >
          Отправить
          <SendHorizonal size="4" />
        </Button>
      </form>
      {files.length > 0 ? (
        <div className="mt-2 flex flex-wrap items-center gap-2 text-xs text-muted-foreground">
          {files.map((file, idx) => (
            <span
              key={`${file.name}-${idx}`}
              className="rounded bg-muted px-2 py-1"
            >
              {file.name}
            </span>
          ))}
          <Button
            type="button"
            size="xs"
            variant="ghost"
            disabled={disabled}
            onClick={() => {
              setFiles([])
              if (fileInputRef.current) fileInputRef.current.value = ""
            }}
          >
            Очистить
          </Button>
        </div>
      ) : null}
    </div>
  )
}
