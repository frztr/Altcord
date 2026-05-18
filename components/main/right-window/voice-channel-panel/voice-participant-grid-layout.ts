export function voiceParticipantGridDims(count: number): {
  cols: number
  rows: number
} {
  if (count <= 0) return { cols: 1, rows: 1 }
  const cols = Math.ceil(Math.sqrt(count))
  const rows = Math.ceil(count / cols)
  return { cols, rows }
}
