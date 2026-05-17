import { FullScreenLoadingOverlay } from "@/components/ui/full-screen-loading-overlay"

export default function UploadOverlay() {
  return (
    <FullScreenLoadingOverlay
      className="absolute inset-0 z-20"
      subtitle="Отпустите файлы, чтобы прикрепить"
    />
  )
}
