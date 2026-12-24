import { useCallback, useEffect, useState } from "react"

export type ImageAttachmentViewProps = {
  src: string
}

export const useImageAttachmentView = ({
  src,
}: ImageAttachmentViewProps) => {
  const [failed, setFailed] = useState(false)
  const setImageError = () => setFailed(true)
  const [previewImageSrc, setPreviewImageSrc] = useState<string | null>(null)
  const [previewImageFailed, setPreviewImageFailed] = useState(false)

  const handlePreviewImage = useCallback((src: string) => {
    setPreviewImageFailed(false)
    setPreviewImageSrc(src)
  }, [])

  const previewImage = () => {
    if (!failed) handlePreviewImage(src)
  }

  useEffect(() => {
    if (!previewImageSrc) return
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === "Escape") setPreviewImageSrc(null)
    }
    window.addEventListener("keydown", onKeyDown)
    return () => window.removeEventListener("keydown", onKeyDown)
  }, [previewImageSrc])

  return {
    src,
    failed,
    previewImageSrc,
    previewImageFailed,
    setPreviewImageSrc,
    setPreviewImageFailed,
    setImageError,
    previewImage,
  }
}