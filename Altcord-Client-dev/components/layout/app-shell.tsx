"use client"

import LeftWindow from "@/components/main/left-window"
import RightWindow from "@/components/main/right-window"
import UserDataBootstrap from "@/components/workspace/user-data-bootstrap"

export default function AppShell() {
  return (
    <div className="relative flex min-h-svh items-start gap-4 p-4">
      <UserDataBootstrap />
      <LeftWindow />
      <div className="min-h-0 min-w-0 flex-1">
        <RightWindow />
      </div>
    </div>
  )
}
