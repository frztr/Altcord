export function assertMicrophoneApiAvailable(): void {
  if (typeof navigator === "undefined") return
  if (typeof navigator.mediaDevices?.getUserMedia === "function") return
  if (typeof window !== "undefined" && !window.isSecureContext) {
    throw new Error("Микрофон недоступен")
  }
  throw new Error("Микрофон недоступен")
}
