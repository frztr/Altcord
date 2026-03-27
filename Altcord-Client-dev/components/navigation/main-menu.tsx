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
import { LogOut, Settings} from "lucide-react"

type MainMenuProps = {
    menuValue: string
    onMenuValueChange: (value: string) => void
}

export default function MainMenu({ menuValue, onMenuValueChange }: MainMenuProps) {
    return (
        <div>
            <Select value={menuValue} onValueChange={onMenuValueChange}>
                <SelectTrigger
                    className="h-9 w-9 justify-center rounded-xl p-0 [&_[data-slot=select-value]]:hidden rotate-270"
                    aria-label="Open profile menu"
                >
                </SelectTrigger>
                <SelectContent position="popper" side="right" align="end" className="min-w-44" sideOffset={8} alignOffset={-10}>
                    <SelectGroup>
                        <SelectLabel>Профиль</SelectLabel>
                        <SelectItem value="settings">
                            <Settings className="size-4" />
                            Настройки
                        </SelectItem>
                        <SelectSeparator />
                        <SelectItem value="logout">
                            <LogOut className="size-4" />
                            Выйти
                        </SelectItem>
                        <SelectItem value="theme">Сменить тему</SelectItem>
                    </SelectGroup>
                </SelectContent>
            </Select>
        </div>
    )
}