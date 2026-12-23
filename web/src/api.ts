export type User = { id: number; name: string; role: 'Agent' | 'Manager' }

export type Attention = {
  level: 'ActNow' | 'Watch' | 'DueToday' | 'OnTrack' | 'None'
  /** Position on the morning list, or null when the deal is not on it. */
  rank: number | null
  reasons: string[]
}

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
  attention: Attention
}

export type Move = {
  to: string
  needsReason: boolean
  needsOffer: boolean
  takesOffer: boolean
  needsNextStep: boolean
}

export type DealDetail = {
  deal: Deal
  today: string
  canEdit: boolean
  moves: Move[]
  offerAmount: number | null
  property: {
    propertyType: string
    beds: number
    baths: number
    sqft: number
    yearBuilt: number
    listPrice: number
    arvEstimate: number
    repairEstimate: number
  }
  history: { id: number; type: string; text: string; actor: string; at: string }[]
}

export type Pipeline = {
  stages: { stage: string; count: number; value: number; flagged: number }[]
  openCount: number
  openValue: number
  openFlagged: number
}

export class ApiError extends Error {
  constructor(message: string, readonly status: number) {
    super(message)
  }
}

/** The demo user header selects a viewpoint. It is not authentication. */
async function request<T>(path: string, demoUserId?: number, init: RequestInit = {}): Promise<T> {
  const headers: Record<string, string> = {}
  if (demoUserId) headers['X-Demo-User'] = String(demoUserId)
  if (init.body) headers['Content-Type'] = 'application/json'

  const response = await fetch(path, { ...init, headers }).catch((e: Error) => {
    if (e.name === 'AbortError') throw e
    throw new Error('Cannot reach the server. Check your connection and try again.')
  })
  if (!response.ok) {
    // The API answers with problem details; fall back to the status code if it did not.
    const problem = (await response.json().catch(() => null)) as { detail?: string } | null
    throw new ApiError(problem?.detail ?? `Request failed (${response.status})`, response.status)
  }
  return (await response.json()) as T
}

export const get = <T,>(path: string, demoUserId?: number, signal?: AbortSignal) =>
  request<T>(path, demoUserId, { signal })

export const send = <T,>(method: 'POST' | 'PUT', path: string, demoUserId: number, body: unknown) =>
  request<T>(path, demoUserId, { method, body: JSON.stringify(body) })
