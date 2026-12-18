import { FullScreenLoadingOverlay } from "@/components/ui/FullScreenLoadingOverlay"
import styles from "./UploadOverlay.module.css"

export default function UploadOverlay() {
  return (
    <FullScreenLoadingOverlay
      className={styles.overlay}
      subtitle="Отпустите файлы, чтобы прикрепить"
    />
  )
}
