import { describe, expect, it } from "vitest"

import {
  fileIsAudio,
  fileIsImage,
  isAudioAttachmentUrl,
} from "@/lib/chat/attachment-utils"

function file(name: string, type: string): File {
  return { name, type } as File
}

describe("attachment utils", () => {
  describe("isAudioAttachmentUrl", () => {
    it("detects audio extensions in URLs", () => {
      expect(isAudioAttachmentUrl("https://cdn.test/voice.mp3")).toBe(true)
      expect(isAudioAttachmentUrl("https://cdn.test/record.wav")).toBe(true)
      expect(isAudioAttachmentUrl("https://cdn.test/audio.opus")).toBe(true)
    })
    it("detects audio extension before query string", () => {
      expect(isAudioAttachmentUrl("https://cdn.test/voice.mp3?token=abc")).toBe(true)
    })
    it("does not treat blob URLs as audio by URL", () => {
      expect(isAudioAttachmentUrl("blob:http://localhost/test")).toBe(false)
    })
    it("returns false for non-audio URLs", () => {
      expect(isAudioAttachmentUrl("https://cdn.test/image.png")).toBe(false)
      expect(isAudioAttachmentUrl("")).toBe(false)
    })
  })
  describe("fileIsAudio", () => {
    it("detects audio by MIME type", () => {
      expect(fileIsAudio(file("upload.bin", "audio/mpeg"))).toBe(true)
    })
    it("detects audio by extension when MIME type is missing", () => {
      expect(fileIsAudio(file("voice.opus", ""))).toBe(true)
    })
    it("returns false for non-audio files", () => {
      expect(fileIsAudio(file("document.pdf", "application/pdf"))).toBe(false)
    })
  })
  describe("fileIsImage", () => {
    it("detects image by MIME type", () => {
      expect(fileIsImage(file("photo.png", "image/png"))).toBe(true)
    })
    it("returns false for non-image files", () => {
      expect(fileIsImage(file("document.pdf", "application/pdf"))).toBe(false)
    })
  })})
