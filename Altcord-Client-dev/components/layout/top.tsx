"use client"

import { Button } from "@/components/ui/button"
import { useTheme } from "next-themes"

export default function ThemeToggle() {
    const { theme, setTheme } = useTheme()

    return (
        <Button
        className="absolute top-4 right-4"
        variant="outline"
        onClick={() => setTheme(theme === "dark" ? "light" : "dark")}
        >
            dark/white
        </Button>
    )
}