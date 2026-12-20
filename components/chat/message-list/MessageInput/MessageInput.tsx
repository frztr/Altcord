"use client"

import { FormEvent, useEffect, useRef, useState } from "react"
import { Paperclip, SendHorizonal } from "lucide-react"
import { Button } from "@/components/ui/Button"
import { Input } from "@/components/ui/Input"
import styles from "./MessageInput.module.css"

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
    <form
      className={`${styles["message-input-wrapper"]} ${dragActive ? styles["message-input-wrapper--drag-active"] : ""}`}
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
      <div className={styles["message-input"]}>
        <label className={styles["message-input-attachment-button-wrapper"]}>
          <input
            ref={fileInputRef}
            type="file"
            multiple
            accept="image/*,audio/*,.pdf,.doc,.docx,.zip,.txt"
            className={styles["message-input-file-input"]}
            disabled={disabled}
            onChange={(e) => {
              addFiles(e.target.files)
              e.currentTarget.value = ""
            }}
          />
          <Button
            className={styles["message-input-attachment-button"]}
            type="button"
            variant="ghost"
            disabled={disabled}
            asChild
          >
            <Paperclip size={36} />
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
          className={styles["message-input-text-input"]}
        />
        <Button
          type="submit"
          size="sm"
          className={styles["message-input-send-button"]}
          disabled={disabled || (!value.trim() && files.length === 0)}
        >
          Отправить
          <SendHorizonal size="4" />
        </Button>
      </div>
      <div className={styles["message-input-footer"]}>
        {files.length > 0 ? (
          <div className={styles["files-wrapper"]}>
            {files.map((file, idx) => (
              <span key={`${file.name}-${idx}`} className={styles["file"]}>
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
    </form>
  )
}
