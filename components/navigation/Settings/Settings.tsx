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
import { LogOut, Settings as SettingsIcon } from "lucide-react"
import styles from "./Settings.module.css"

type MainMenuProps = {
  menuValue: string
  onMenuValueChange: (value: string) => void
}

export default function Settings({
  menuValue,
  onMenuValueChange,
}: MainMenuProps) {
  return (
    <div>
      <Select value={menuValue} onValueChange={onMenuValueChange}>
        <SelectTrigger
          showIcon={false}
          className={styles["open-settings-button"]}
          aria-label="Open profile menu"
        >
          <SettingsIcon className={styles["open-settings-button__icon"]} />
        </SelectTrigger>
        <SelectContent
          position="popper"
          side="right"
          align="end"
          className={styles["settings-menu"]}
          sideOffset={8}
          alignOffset={-10}
        >
          <SelectGroup>
            <SelectLabel>Профиль</SelectLabel>
            <SelectItem value="logout">
              <LogOut className={styles["settings-menu-item__icon"]} />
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
