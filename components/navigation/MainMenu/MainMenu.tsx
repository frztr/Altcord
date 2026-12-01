"use client"

import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectLabel,
  SelectSeparator,
  SelectTrigger,
} from "@/components/ui/Select"
import { LogOut, Settings } from "lucide-react"
import styles from "./MainMenu.module.css"

type MainMenuProps = {
  menuValue: string
  onMenuValueChange: (value: string) => void
}

export default function MainMenu({
  menuValue,
  onMenuValueChange,
}: MainMenuProps) {
  return (
    <div>
      <Select value={menuValue} onValueChange={onMenuValueChange}>
        <SelectTrigger
          showIcon={false}
          className={styles.trigger}
          aria-label="Open profile menu"
        >
          <Settings className={styles.icon} />
        </SelectTrigger>
        <SelectContent
          position="popper"
          side="right"
          align="end"
          className={styles.content}
          sideOffset={8}
          alignOffset={-10}
        >
          <SelectGroup>
            <SelectLabel>Профиль</SelectLabel>
            <SelectItem value="logout">
              <LogOut className={styles.itemIcon} />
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
