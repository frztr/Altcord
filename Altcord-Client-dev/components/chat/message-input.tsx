export default function MessageInput() {
  return (
    <div className="border-t border-zinc-800 p-3">
      <form className="flex items-center gap-2">
        <input
          placeholder="Write a message..."
          className="h-10 flex-1 rounded-md border border-mist-700 bg-zinc-900 px-3 text-sm text-zinc-100 outline-none placeholder:text-zinc-500 focus:border-zinc-500"
        />
        <button
          type="button"
          className="h-10 rounded-md  px-4 text-sm font-medium text-white "
        >
          Send
        </button>
      </form>
    </div>
  )
}
