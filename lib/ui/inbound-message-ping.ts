/** Короткий сигнал при входящем сообщении (без внешних файлов). */
export function playInboundMessagePing(): void {
  if (typeof window === "undefined") return
  try {
    const AC =
      window.AudioContext ??
      (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext
    if (!AC) return
    const ctx = new AC()
    void ctx.resume().catch(() => {})
    const osc = ctx.createOscillator()
    const gain = ctx.createGain()
    osc.type = "sine"
    osc.frequency.value = 920
    gain.gain.value = 0.055
    osc.connect(gain)
    gain.connect(ctx.destination)
    const t0 = ctx.currentTime
    osc.start(t0)
    osc.stop(t0 + 0.065)
    window.setTimeout(() => void ctx.close(), 200)
  } catch {
    /* нет Web Audio — тихо */
  }
}
