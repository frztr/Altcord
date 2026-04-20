"use client"

import {
    Select,
    SelectContent,
    SelectGroup,
    SelectItem,
    SelectLabel,
    SelectSeparator,
    SelectTrigger,
} from "@/components/ui/select"
import { LogOut, Settings } from "lucide-react"

type MainMenuProps = {
    menuValue: string
    onMenuValueChange: (value: string) => void
}

export default function MainMenu({ menuValue, onMenuValueChange }: MainMenuProps) {
    return (
        <div>
            <Select value={menuValue} onValueChange={onMenuValueChange}>
                <SelectTrigger
                    showIcon={false}
                    className="group h-11 w-11 cursor-pointer justify-center rounded-xl border-0 bg-transparent p-0 shadow-none hover:bg-transparent dark:bg-transparent dark:hover:bg-transparent focus-visible:border-transparent focus-visible:ring-0 [&_[data-slot=select-value]]:hidden"
                    aria-label="Open profile menu"
                >
                    <span className="relative block size-6">
                        <Settings className="absolute -bottom-0.5 -left-0.5 z-0 size-5 transition-transform duration-500 ease-out group-hover:rotate-180" />
                        <Settings className="absolute -top-0.5 -right-0.5 z-10 size-4 opacity-90 transition-transform duration-500 ease-out group-hover:-rotate-180" />
                    </span>
                </SelectTrigger>
                <SelectContent position="popper" side="right" align="end" className="min-w-44" sideOffset={8} alignOffset={-10}>
                    <SelectGroup>
                        <SelectLabel>Профиль</SelectLabel>
                        <SelectItem value="logout">
                            <LogOut className="size-4" />
                            Выйти
                        </SelectItem>
                        <SelectSeparator />
                        <SelectItem value="theme">Сменить тему</SelectItem>
                    </SelectGroup>
                </SelectContent>
            </Select>
        </div>
    )
}