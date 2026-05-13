export function assertMicrophoneApiAvailable(): void {
  if (typeof navigator === "undefined") return
  if (typeof navigator.mediaDevices?.getUserMedia === "function") return
  throw new Error("Проверьте разрешения сайта для микрофона.")
}
