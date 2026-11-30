import { FullScreenLoadingOverlay } from "@/components/ui/FullScreenLoadingOverlay"

export default function UploadOverlay() {
  return (
    <FullScreenLoadingOverlay
      className="absolute inset-0 z-20"
      subtitle="Отпустите файлы, чтобы прикрепить"
    />
  )
}
