import Image from "next/image"
import {
  ImageAttachmentViewProps,
  useImageAttachmentView,
} from "./useImageAttachmentView"
import styles from "./ImageAttachmentView.module.css"

export function ImageAttachment(props: ImageAttachmentViewProps) {
  const { src, previewImageSrc, failed, previewImage, previewImageFailed, setPreviewImageSrc, setPreviewImageFailed, setImageError } =
    useImageAttachmentView(props)

  return (
    <>
      <button
        type="button"
        className={
          failed
            ? styles["image-attachment--unavailable"]
            : styles["image-attachment"]
        }
        onClick={previewImage}
        aria-label={failed ? "Изображение недоступно" : "Открыть изображение"}
      >
        {failed ? (
          <div
            className={styles["image-attachment-fallback"]}
            style={{
              background:
                "radial-gradient(circle,rgba(0, 0, 0, 0.35) 0%, rgba(77, 77, 77, 0.28) 100%)",
            }}
          />
        ) : (
          <Image
            src={src}
            alt="image"
            width={720}
            height={720}
            unoptimized
            onError={setImageError}
            className={styles["image-attachment__image"]}
          />
        )}
      </button>
      {previewImageSrc ? (
        <div
          className={styles["image-preview-overlay"]}
          onClick={() => setPreviewImageSrc(null)}
        >
          {previewImageFailed ? (
            <div
              className={styles["image-preview-fallback"]}
              style={{
                background:
                  "radial-gradient(circle,rgba(0, 0, 0, 1) 0%, rgba(77, 77, 77, 1) 100%)",
              }}
              onClick={(e) => e.stopPropagation()}
            />
          ) : (
            <Image
              src={previewImageSrc}
              alt="preview"
              width={1200}
              height={900}
              unoptimized
              onError={() => setPreviewImageFailed(true)}
              className={styles["image-preview"]}
              onClick={(e) => e.stopPropagation()}
            />
          )}
        </div>
      ) : null}
    </>
  )
}
