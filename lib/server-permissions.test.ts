import { afterEach, describe, expect, it } from "vitest"

import { canDeleteServer, rememberOwnedServer } from "@/lib/server-permissions"
import type { UserServerDto } from "@/lib/api/dto"

function server(overrides: Partial<UserServerDto> & Record<string, unknown> = {}): UserServerDto {
  return {
    id: "server-1",
    name: "Сервер",
    ...overrides,
  } as UserServerDto
}

afterEach(() => {
  localStorage.clear()
})

describe("server permissions", () => {
  it("returns false for missing server", () => {
    expect(canDeleteServer(undefined, "user-1")).toBe(false)
  })

  it("allows delete when owner flag is true", () => {
    expect(canDeleteServer(server({ isOwner: true }), "user-1")).toBe(true)
  })

  it("denies delete when canDelete flag is false", () => {
    expect(canDeleteServer(server({ canDelete: false }), "user-1")).toBe(false)
  })

  it("supports numeric owner flags from backend payload", () => {
    expect(canDeleteServer(server({ IsCreator: 1 }), "user-1")).toBe(true)
    expect(canDeleteServer(server({ IsCreator: 0 }), "user-1")).toBe(false)
  })

  it("supports string owner flags from backend payload", () => {
    expect(canDeleteServer(server({ CanDelete: "true" }), "user-1")).toBe(true)
    expect(canDeleteServer(server({ CanDelete: "false" }), "user-1")).toBe(false)
  })

  it("allows delete when self user id matches owner id", () => {
    expect(
      canDeleteServer(
        server({
          OwnerId: " USER-1 ",
        }),
        "user-1",
      ),
    ).toBe(true)
  })

  it("allows delete for locally remembered owned server", () => {
    rememberOwnedServer(" SERVER-1 ")

    expect(canDeleteServer(server({ id: "server-1" }), "other-user")).toBe(true)
  })

  it("ignores empty remembered server id", () => {
    rememberOwnedServer("   ")

    expect(canDeleteServer(server({ id: "server-1" }), "other-user")).toBe(false)
  })
})
