import { useEffect, useState } from 'react'
import { get, type Deal, type User } from './api'

const STAGES: [key: string, label: string][] = [
  ['Lead', 'Lead'],
  ['Evaluating', 'Evaluating'],
  ['OfferMade', 'Offer made'],
  ['Negotiating', 'Negotiating'],
  ['UnderContract', 'Under contract'],
  ['Closed', 'Closed'],
  ['FellThrough', 'Fell through'],
]

const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 })

export default function App() {
  const [users, setUsers] = useState<User[]>([])
  const [userId, setUserId] = useState<number>()
  const [deals, setDeals] = useState<Deal[]>()
  const [error, setError] = useState<string>()

  useEffect(() => {
    get<User[]>('/api/users')
      .then((all) => {
        setUsers(all)
        setUserId(all[0]?.id)
      })
      .catch((e: Error) => setError(e.message))
  }, [])

  useEffect(() => {
    if (!userId) return
    const request = new AbortController()
    setDeals(undefined)
    setError(undefined)
    get<Deal[]>('/api/deals', userId, request.signal)
      .then(setDeals)
      .catch((e: Error) => {
        if (!request.signal.aborted) setError(e.message)
      })
    return () => request.abort()
  }, [userId])

  return (
    <main>
      <header>
        <h1>Deal Pipeline</h1>
        <label>
          Demo view as{' '}
          <select value={userId ?? ''} onChange={(e) => setUserId(Number(e.target.value))}>
            {users.map((u) => (
              <option key={u.id} value={u.id}>
                {u.name} ({u.role.toLowerCase()})
              </option>
            ))}
          </select>
        </label>
      </header>
      <p className="notice">Demo only: this switcher is not a sign-in. All people and deals are synthetic.</p>

      {error && <p role="alert">Could not load data. {error}</p>}
      {!error && !deals && <p>Loading…</p>}
      {deals &&
        STAGES.map(([stage, label]) => {
          const inStage = deals.filter((d) => d.stage === stage)
          if (inStage.length === 0) return null
          return (
            <section key={stage}>
              <h2>
                {label} ({inStage.length})
              </h2>
              <ul>
                {inStage.map((d) => (
                  <li key={d.id}>
                    <strong>{d.address}</strong>, {d.city} {d.state}
                    <div>
                      {d.sellerName} · {money.format(d.value)} · {d.owner}
                    </div>
                    {d.nextStep && (
                      <div>
                        Next: {d.nextStep} ({d.nextStepDue})
                      </div>
                    )}
                  </li>
                ))}
              </ul>
            </section>
          )
        })}
    </main>
  )
}
