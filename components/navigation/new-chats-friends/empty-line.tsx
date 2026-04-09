"use client"

export default function EmptyLine({ children }: { children: string }) {
  return (
    <p className="rounded-md bg-muted/40 py-2.5 px-2.5 text-sm leading-relaxed text-muted-foreground">
      {children}
    </p>
  )
}
