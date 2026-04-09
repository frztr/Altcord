/** Detect audio by URL path (incl. presigned query) or blob name hints. */
export function isAudioAttachmentUrl(src: string): boolean {
  if (!src) return false
  if (src.startsWith("blob:")) {
    // Optimistic blob URLs have no extension; caller should use File.type instead.
    return false
  }
  const path = src.split("?")[0].toLowerCase()
  return /\.(mp3|ogg|oga|wav|m4a|aac|flac|opus|webm)(\?|$)/.test(path)
}

export function fileIsAudio(file: File): boolean {
  return file.type.startsWith("audio/") || /\.(mp3|ogg|oga|wav|m4a|aac|flac|opus|webm)$/i.test(file.name)
}

export function fileIsImage(file: File): boolean {
  return file.type.startsWith("image/")
}
