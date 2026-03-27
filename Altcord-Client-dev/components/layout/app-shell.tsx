"use client";
import { useMemo, useState } from "react";
import LeftWindow from "@/components/main/left-window";
import RightWindow from "@/components/main/right-window";

export default function AppShell({
    children,
}: Readonly<{
    children?: React.ReactNode;
}>) {
    const [selectedServerId, setSelectedServerId] = useState<string | null>(null);

    const serverNames = useMemo(
        () =>
            ({
                "1": "Server 1",
            }) as Record<string, string>,
        [],
    );

    const selectedServerName = selectedServerId ? serverNames[selectedServerId] : null;

    return (
        <div className="relative flex min-h-svh items-start p-4">
            <LeftWindow selectedServerId={selectedServerId} onSelectServer={setSelectedServerId} />
            <div
                className={`ml-4 min-w-0 flex-1 transition-[opacity,transform] duration-300 ease-out ${selectedServerName
                        ? "opacity-100 translate-y-0"
                        : "pointer-events-none opacity-0 translate-x-2"
                    }`}
            >
                {selectedServerName ? <RightWindow serverName={selectedServerName} /> : null}
            </div>
        </div>
    );
}