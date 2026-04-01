"use client"

export type SidebarItem = {
    id: string
    label: string
    meta?: string
    badge?: number
}

type SidebarListProps = {
    types: string
    items: SidebarItem[]
    emptyText?: string
    onItemClick?: (item: SidebarItem) => void
}

export default function SidebarList({ types, items, emptyText, onItemClick }: SidebarListProps) {
    return (
        <section>
            <p className="mb-2 text-xs uppercase tracking-wide text-muted-foreground">{types}</p>

            {items.length === 0 && <p className="text-sm text-muted-foreground">{emptyText}</p>}
            {items.map((item) => (
                <button
                    key={item.id}
                    type="button"
                    className="flex w-full items-center justify-between rounded-md px-2 py-1.5 text-left text-sm hover:bg-accent"
                    onClick={() => onItemClick?.(item)}
                >
                    <span>{item.label}</span>
                    {item.meta && <span className="text-xs text-muted-foreground">{item.meta}</span>}
                    {item.badge && <span className="text-xs text-muted-foreground">{item.badge}</span>}
                </button>
            ))}
        </section>
    )
}