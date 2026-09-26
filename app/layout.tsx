import { TooltipProvider } from "@/components/ui/tooltip"

export const dynamic = 'force-dynamic';
import type { Metadata } from "next"
import { Inter } from "next/font/google"
import { ThemeProvider } from "@/components/theme-provider"
import NotificationCenter from "@/components/ui/notification-center"
import "./globals.css"
import "plyr-react/plyr.css"
import Script from "next/script"

const inter = Inter({ subsets: ["latin"] })

export const metadata: Metadata = {
  title: "Altcord",
  description: "Altcord",
  icons: { icon: "/logo.jpg" },
}

const runtimeApiBase =
  process.env.API_BASE_URL ??
  process.env.NEXT_PUBLIC_API_BASE_URL ??
  "http://localhost:8080"

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode
}>) {
  return (
    <html lang="ru" suppressHydrationWarning>
      <head>
        <Script id="altord-api-base" strategy="beforeInteractive">
          {`window.__ALTORD_API_BASE__=${JSON.stringify(runtimeApiBase)};`}
        </Script>
      </head>
      <body className={inter.className}>
        <ThemeProvider
          attribute="class"
          defaultTheme="dark"
          enableSystem
          disableTransitionOnChange
        >
          <TooltipProvider>{children}</TooltipProvider>
          <NotificationCenter />
        </ThemeProvider>
      </body>
    </html>
  )
}