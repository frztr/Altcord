import { isAudioAttachmentUrl } from "@/lib/chat/attachment-utils"
import { AudioAttachmentPlayer } from "@/components/chat/message-list/AudioAttachmentPlayer/AudioAttachmentPlayer"
import { UiAttachment } from "@/app/custom/ui-message-type"
import styles from "./FileAttachmentView.module.css"

export const FileAttachmentView = ({
  attachment,
}: {
  attachment: UiAttachment
}) => {
  return attachment.type === "audio" || isAudioAttachmentUrl(attachment.src) ? (
    <AudioAttachmentPlayer src={attachment.src} />
  ) : (
    <a
      href={attachment.src}
      target="_blank"
      rel="noreferrer"
      className={styles["message-file-link"]}
    >
      Файл ({Math.max(1, Math.round(attachment.size / 1024))} KB)
    </a>
  )
}
