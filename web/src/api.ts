export type User = { id: number; name: string; role: 'Agent' | 'Manager' }

export type Deal = {
  id: number
  address: string
  city: string
  state: string
  owner: string
  sellerName: string
  stage: string
  nextStep: string | null
  nextStepDue: string | null
  value: number
}

/** The demo user header selects a viewpoint. It is not authentication. */
export async function get<T>(path: string, demoUserId?: number, signal?: AbortSignal): Promise<T> {
  const headers: HeadersInit = demoUserId ? { 'X-Demo-User': String(demoUserId) } : {}
  const response = await fetch(path, { headers, signal })
  if (!response.ok) throw new Error(`Request failed (${response.status})`)
  return (await response.json()) as T
}
