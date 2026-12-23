import { useEffect, useState } from 'react'
import { get, type Deal, type User } from './api'
import DealDetail from './DealDetail'
import DealList from './DealList'

export default function App() {
  const [users, setUsers] = useState<User[]>([])
  const [userId, setUserId] = useState<number>()
  const [deals, setDeals] = useState<Deal[]>()
  const [dealId, setDealId] = useState<number>()
  const [view, setView] = useState<'today' | 'pipeline'>('today')
  const [error, setError] = useState<string>()

  const user = users.find((u) => u.id === userId)
  const isManager = user?.role === 'Manager'

  useEffect(() => {
    get<User[]>('/api/users')
      .then((all) => {
        setUsers(all)
        setUserId(all[0]?.id)
      })
      .catch((e: Error) => setError(e.message))
  }, [])

  // Reload whenever the list comes back on screen, so it reflects changes made on a deal.
  useEffect(() => {
    if (!userId || dealId) return
    const request = new AbortController()
    setError(undefined)
    get<Deal[]>('/api/deals', userId, request.signal)
      .then(setDeals)
      .catch((e: Error) => {
        if (!request.signal.aborted) setError(e.message)
      })
    return () => request.abort()
  }, [userId, dealId])

  function viewAs(id: number) {
    setDeals(undefined)
    setDealId(undefined)
    setUserId(id)
  }

  return (
    <main>
      <header>
        <h1>Deal Pipeline</h1>
        <label className="inline">
          Demo view as
          <select value={userId ?? ''} onChange={(e) => viewAs(Number(e.target.value))}>
            {users.map((u) => (
              <option key={u.id} value={u.id}>
                {u.name} ({u.role.toLowerCase()})
              </option>
            ))}
          </select>
        </label>
      </header>
      <p className="notice">Demo only: this switcher is not a sign-in. All people and deals are synthetic.</p>

      {dealId && userId ? (
        <DealDetail key={`${userId}-${dealId}`} dealId={dealId} userId={userId} onBack={() => setDealId(undefined)} />
      ) : (
        <>
          {/* The morning list belongs to an agent. The manager's overview is a later checkpoint. */}
          {!isManager && (
            <nav className="choices" aria-label="Views">
              <button type="button" className="secondary" aria-pressed={view === 'today'} onClick={() => setView('today')}>
                Today
              </button>
              <button type="button" className="secondary" aria-pressed={view === 'pipeline'} onClick={() => setView('pipeline')}>
                Pipeline
              </button>
            </nav>
          )}
          {error && <p role="alert">Could not load data. {error}</p>}
          {!error && !deals && <p>Loading…</p>}
          {!error && deals && (
            <DealList deals={deals} view={isManager ? 'pipeline' : view} showOwner={isManager} onOpen={setDealId} />
          )}
        </>
      )}
    </main>
  )
}
