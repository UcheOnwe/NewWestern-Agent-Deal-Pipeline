import { useEffect, useState } from 'react'
import { get, type Deal, type User } from './api'
import DealDetail from './DealDetail'
import DealList, { isFlagged } from './DealList'
import Overview from './Overview'

export default function App() {
  const [users, setUsers] = useState<User[]>([])
  const [userId, setUserId] = useState<number>()
  const [deals, setDeals] = useState<Deal[]>()
  const [dealId, setDealId] = useState<number>()
  const [view, setView] = useState<'home' | 'pipeline'>('home')
  const [error, setError] = useState<string>()
  // Bumped after a change or when a deal is closed, so what is behind the panel is read again.
  const [version, setVersion] = useState(0)
  const reload = () => setVersion((v) => v + 1)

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

  useEffect(() => {
    if (!userId) return
    const request = new AbortController()
    setError(undefined)
    get<Deal[]>('/api/deals', userId, request.signal)
      .then(setDeals)
      .catch((e: Error) => {
        if (!request.signal.aborted) setError(e.message)
      })
    return () => request.abort()
  }, [userId, version])

  function viewAs(id: number) {
    setDeals(undefined)
    setDealId(undefined)
    setUserId(id)
  }

  // Home is the morning list for an agent and the overview for the manager.
  const homeTitle = isManager ? 'Overview' : 'Today'
  const pipelineTitle = isManager ? 'All deals' : 'Pipeline'
  const homeCount = deals?.filter((d) => (isManager ? isFlagged(d) : d.attention.rank !== null)).length

  return (
    <div className="shell">
      <header className="rail">
        <div className="brand">
          <span className="logo" aria-hidden="true">
            DP
          </span>
          Deal Pipeline
        </div>
        <div className="demo">
          <label>
            Demo view as
            <select value={userId ?? ''} onChange={(e) => viewAs(Number(e.target.value))}>
              {users.map((u) => (
                <option key={u.id} value={u.id}>
                  {u.name} ({u.role.toLowerCase()})
                </option>
              ))}
            </select>
          </label>
          <p>Demo only: this switcher is not a sign-in. All people and deals are synthetic.</p>
        </div>
        <nav className="views" aria-label="Views">
          <button type="button" aria-current={view === 'home' ? 'page' : undefined} onClick={() => setView('home')}>
            {homeTitle}
            <span className="count">{homeCount}</span>
          </button>
          <button type="button" aria-current={view === 'pipeline' ? 'page' : undefined} onClick={() => setView('pipeline')}>
            {pipelineTitle}
            <span className="count">{deals?.length}</span>
          </button>
        </nav>
      </header>

      <main>
        <div className="topbar">
          <h1 tabIndex={-1}>{view === 'home' ? homeTitle : pipelineTitle}</h1>
          {user && <span className="chip accent">{isManager ? 'Manager view · read only' : 'Agent view'}</span>}
        </div>
        <div className="content">
          {error && <p role="alert">Could not load data. {error}</p>}
          {!error && !deals && <p>Loading…</p>}
          {!error && deals && (
            <>
              {isManager && view === 'home' && userId && <Overview key={userId} userId={userId} version={version} />}
              <DealList
                deals={deals}
                view={view === 'pipeline' ? 'pipeline' : isManager ? 'flagged' : 'today'}
                showOwner={isManager}
                onOpen={setDealId}
              />
            </>
          )}
        </div>
      </main>

      {dealId && userId && (
        <DealDetail
          key={`${userId}-${dealId}`}
          dealId={dealId}
          userId={userId}
          onChanged={reload}
          onClose={() => {
            setDealId(undefined)
            reload()
            // A saved change can move the row, so the browser cannot always return focus by itself.
            requestAnimationFrame(() => {
              if (document.activeElement !== document.body) return
              const row = document.querySelector<HTMLElement>(`[data-deal="${dealId}"]`)
              ;(row ?? document.querySelector<HTMLElement>('h1'))?.focus()
            })
          }}
        />
      )}
    </div>
  )
}
