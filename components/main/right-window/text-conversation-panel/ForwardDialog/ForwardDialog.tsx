"use client"

import { Button } from "@/components/ui/Button"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/Dialog"
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectLabel,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/Select"
import styles from "./ForwardDialog.module.css"

import type { ForwardOptions } from "@/hooks/chat/use-forward-options"

type ForwardDialogProps = {
  open: boolean
  forwarding: boolean
  target: string
  options: ForwardOptions
  onTargetChange: (value: string) => void
  onOpenChange: (open: boolean) => void
  onSubmit: () => void
}

export default function ForwardDialog({
  open,
  forwarding,
  target,
  options,
  onTargetChange,
  onOpenChange,
  onSubmit,
}: ForwardDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Переслать сообщение</DialogTitle>
          <DialogDescription>
            Выберите сервер или пользователя. Сначала идут серверы.
          </DialogDescription>
        </DialogHeader>
        <Select value={target || undefined} onValueChange={onTargetChange}>
          <SelectTrigger className={styles["forward-dialog-select"]}>
            <SelectValue placeholder="Куда переслать..." />
          </SelectTrigger>
          <SelectContent position="popper" className={styles["forward-dialog-content"]}>
            {options.serverOptions.length > 0 ? (
              <SelectGroup>
                <SelectLabel>Серверы</SelectLabel>
                {options.serverOptions.map((opt) => (
                  <SelectItem key={opt.key} value={opt.key}>
                    {opt.label}
                  </SelectItem>
                ))}
              </SelectGroup>
            ) : null}
            {options.userOptions.length > 0 ? (
              <SelectGroup>
                <SelectLabel>Пользователи</SelectLabel>
                {options.userOptions.map((opt) => (
                  <SelectItem key={opt.key} value={opt.key}>
                    {opt.label}
                  </SelectItem>
                ))}
              </SelectGroup>
            ) : null}
          </SelectContent>
        </Select>
        <DialogFooter>
          <Button
            type="button"
            variant="default"
            onClick={() => onOpenChange(false)}
            disabled={forwarding}
          >
            Отмена
          </Button>
          <Button
            type="button"
            onClick={onSubmit}
            disabled={!target || forwarding}
          >
            {forwarding ? "Пересылаем..." : "Переслать"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
