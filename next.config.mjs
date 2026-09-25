const isDev = process.env.NODE_ENV !== "production"
const connectSrc = [
  "'self'",
  "https:",
  "wss:",
  ...(isDev
    ? ["http://localhost:*", "http://127.0.0.1:*", "ws://localhost:*", "ws://127.0.0.1:*"]
    : []),
].join(" ")

const nextConfig = {
  output: "standalone",
  async headers() {
    return [
      {
        source: "/:path*",
        headers: [
          {
            key: "Content-Security-Policy",
            value:
              `script-src 'self' 'unsafe-inline' 'unsafe-eval' 'wasm-unsafe-eval' blob:; worker-src 'self' blob:; connect-src ${connectSrc};`,
          },
        ],
      },
    ]
  },
}

export default nextConfig