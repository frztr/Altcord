import { describe, expect, it } from "vitest"

import { unwrapGuid } from "@/lib/realtime/ids"

describe("unwrapGuid", () => {
    it("returns trimmed string value", () => {
      expect(unwrapGuid("  user-1  ")).toBe("user-1")
    })
    it("reads guid from value property", () => {
      expect(unwrapGuid({ value: "chat-1" })).toBe("chat-1")
    })
    it("reads guid from Value property", () => {
      expect(unwrapGuid({ Value: "message-1" })).toBe("message-1")
    })
    it("unwraps nested value objects", () => {
      expect(unwrapGuid({ value: { Value: "nested-id" } })).toBe("nested-id")
    })
    it("returns null for empty string", () => {
      expect(unwrapGuid("")).toBeNull()
    })
    it("returns null for unsupported values", () => {
      expect(unwrapGuid(null)).toBeNull()
      expect(unwrapGuid(undefined)).toBeNull()
      expect(unwrapGuid(123)).toBeNull()
      expect(unwrapGuid({})).toBeNull()
    })
  })