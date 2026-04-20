export type ApiRequestOptions = RequestInit & {
  auth?: boolean
  token?: string | null
}

export type FormPayloadValue =
  | string
  | number
  | boolean
  | Blob
  | File
  | null
  | undefined

export type FormPayload = Record<string, FormPayloadValue>
