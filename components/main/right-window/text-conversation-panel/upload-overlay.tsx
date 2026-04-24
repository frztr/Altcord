export default function UploadOverlay() {
  return (
    <div className="pointer-events-none absolute inset-0 z-20 flex items-center justify-center bg-black/35 backdrop-blur-xl">
      <div className="rounded-xl border border-white/30 bg-black/45 px-8 py-4 text-center text-white shadow-2xl">
        <p className="text-2xl font-semibold tracking-wide">Загрузка</p>
        <p className="mt-1 text-sm text-white/80">Отпустите файлы, чтобы прикрепить</p>
      </div>
    </div>
  )
}
