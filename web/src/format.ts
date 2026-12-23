export const STAGES: [key: string, label: string][] = [
  ['Lead', 'Lead'],
  ['Evaluating', 'Evaluating'],
  ['OfferMade', 'Offer made'],
  ['Negotiating', 'Negotiating'],
  ['UnderContract', 'Under contract'],
  ['Closed', 'Closed'],
  ['FellThrough', 'Fell through'],
]

export const stageLabel = (stage: string) => STAGES.find(([key]) => key === stage)?.[1] ?? stage

const currency = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 })
export const money = (value: number) => currency.format(value)

/** Calendar dates arrive as yyyy-MM-dd. Format them as UTC so no time zone can shift the day. */
export const day = (date: string) =>
  new Date(`${date}T00:00:00Z`).toLocaleDateString('en-US', { month: 'short', day: 'numeric', timeZone: 'UTC' })

/** History times are shown in the office time zone, matching how the rules count days. */
export const moment = (at: string) =>
  new Date(at).toLocaleString('en-US', { month: 'short', day: 'numeric', hour: 'numeric', minute: '2-digit', timeZone: 'America/Chicago' })

export const LEVELS = { ActNow: 'Act now', Watch: 'Watch', DueToday: 'Due today', OnTrack: 'On track', None: '' } as const
