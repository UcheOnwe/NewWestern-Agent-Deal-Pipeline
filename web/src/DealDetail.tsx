import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { ApiError, get, send, type DealDetail as Detail, type Move } from './api'
import { day, moment, money, stageLabel } from './format'
import { Badge } from './DealList'

type Props = { dealId: number; userId: number; onBack: () => void }

/** Sends one change; resolves to true once it is saved and the screen shows the server's answer. */
type Save = (method: 'POST' | 'PUT', action: string, body: unknown, done: string) => Promise<boolean>

export default function DealDetail({ dealId, userId, onBack }: Props) {
  const [detail, setDetail] = useState<Detail>()
  const [error, setError] = useState<string>()
  const [saved, setSaved] = useState<string>()
  const [busy, setBusy] = useState(false)
  const path = `/api/deals/${dealId}`

  const load = useCallback(
    (signal?: AbortSignal) =>
      get<Detail>(path, userId, signal)
        .then(setDetail)
        .catch((e: Error) => {
          if (!signal?.aborted) setError(e.message)
        }),
    [path, userId],
  )

  useEffect(() => {
    const request = new AbortController()
    void load(request.signal)
    return () => request.abort()
  }, [load])

  const save: Save = async (method, action, body, done) => {
    setBusy(true)
    setError(undefined)
    setSaved(undefined)
    try {
      setDetail(await send<Detail>(method, `${path}/${action}`, userId, body))
      setSaved(done)
      return true
    } catch (e) {
      setError((e as Error).message)
      // Someone else changed the deal: show what it looks like now.
      if (e instanceof ApiError && e.status === 409) await load()
      return false
    } finally {
      setBusy(false)
    }
  }

  const back = (
    <button type="button" className="secondary" onClick={onBack}>
      ← Back to list
    </button>
  )

  if (!detail)
    return (
      <>
        {back}
        {error ? <p role="alert">Could not load this deal. {error}</p> : <p>Loading…</p>}
      </>
    )

  const { deal, property } = detail

  return (
    <>
      {back}
      <section className={`panel ${deal.attention.level}`}>
        <div className="row">
          <h2>{deal.address}</h2>
          <Badge deal={deal} />
        </div>
        <p>
          {deal.city} {deal.state} · {deal.sellerName} · {deal.owner}
        </p>
        <p>
          <strong>{stageLabel(deal.stage)}</strong> · {money(deal.value)}
          {deal.nextStep && deal.nextStepDue && ` · Next: ${deal.nextStep} (${day(deal.nextStepDue)})`}
        </p>
        {deal.attention.reasons.length > 0 && <p className="reasons">{deal.attention.reasons.join(' · ')}</p>}
      </section>

      {/* One message area, so feedback is announced and stays near the top of the deal. */}
      <div className="feedback" aria-live="polite">
        {error && <p className="error">{error}</p>}
        {saved && <p className="saved">{saved}</p>}
      </div>

      {!detail.canEdit && <p className="notice">View only. Only {deal.owner} can change this deal.</p>}

      {detail.canEdit && (
        <>
          {detail.moves.length > 0 && (
            <StageMoves key={deal.stage} detail={detail} busy={busy} save={save} />
          )}
          {deal.stage !== 'Closed' && deal.stage !== 'FellThrough' && (
            <NextStepForm
              key={`${deal.nextStep}|${deal.nextStepDue}`}
              detail={detail}
              busy={busy}
              save={save}
            />
          )}
          <NoteForm busy={busy} save={save} />
        </>
      )}

      <section className="panel">
        <h3>History</h3>
        <ol className="history">
          {detail.history.map((entry) => (
            <li key={entry.id}>
              <span className="meta">
                {moment(entry.at)} · {entry.actor}
              </span>
              <span className="entry">{entry.text}</span>
            </li>
          ))}
        </ol>
      </section>

      <details className="panel">
        <summary>Property details</summary>
        <p>
          {property.propertyType} · {property.beds} bed · {property.baths} bath · {property.sqft.toLocaleString('en-US')} sq ft · built{' '}
          {property.yearBuilt}
        </p>
        <p>
          List price {money(property.listPrice)}
          {detail.offerAmount !== null && ` · Offer ${money(detail.offerAmount)}`}
        </p>
        <p>
          Estimates, not verified: after-repair value {money(property.arvEstimate)}, repairs {money(property.repairEstimate)}.
        </p>
      </details>
    </>
  )
}

function StageMoves({ detail, busy, save }: { detail: Detail; busy: boolean; save: Save }) {
  const [move, setMove] = useState<Move>()
  const { deal, moves, today } = detail

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!move) return
    const form = new FormData(event.currentTarget)
    const offer = form.get('offer')
    void save(
      'POST',
      'moves',
      {
        fromStage: deal.stage,
        toStage: move.to,
        reason: form.get('reason'),
        offerAmount: offer ? Number(offer) : null,
        nextStep: form.get('nextStep'),
        nextStepDue: form.get('due') || null,
      },
      `Moved to ${stageLabel(move.to)}.`,
    )
  }

  return (
    <section className="panel">
      <h3>Move stage</h3>
      <div className="choices">
        {moves.map((m) => (
          <button key={m.to} type="button" className="secondary" aria-pressed={move?.to === m.to} onClick={() => setMove(m)}>
            {m.to === 'FellThrough' ? 'Mark fell through' : stageLabel(m.to)}
          </button>
        ))}
      </div>

      {move && (
        <form key={move.to} onSubmit={submit}>
          {move.needsReason && (
            <label>
              Reason
              <textarea name="reason" required maxLength={500} rows={2} />
            </label>
          )}
          {move.takesOffer && (
            <label>
              Offer amount (USD){!move.needsOffer && ', leave blank to keep the current one'}
              <input name="offer" type="number" inputMode="numeric" min="1" step="any" required={move.needsOffer} />
            </label>
          )}
          {move.needsNextStep && (
            <>
              <label>
                Next step
                <input name="nextStep" required maxLength={200} />
              </label>
              <label>
                Due
                <input name="due" type="date" required min={today} />
              </label>
            </>
          )}
          <div className="choices">
            <button type="submit" disabled={busy}>
              {busy ? 'Saving…' : `Confirm: ${stageLabel(move.to)}`}
            </button>
            <button type="button" className="secondary" onClick={() => setMove(undefined)}>
              Cancel
            </button>
          </div>
        </form>
      )}
    </section>
  )
}

function NextStepForm({ detail, busy, save }: { detail: Detail; busy: boolean; save: Save }) {
  const [nextStep, setNextStep] = useState(detail.deal.nextStep ?? '')
  const [due, setDue] = useState(detail.deal.nextStepDue ?? '')

  function submit(event: FormEvent) {
    event.preventDefault()
    void save('PUT', 'next-step', { nextStep, nextStepDue: due || null }, 'Next step saved.')
  }

  return (
    <section className="panel">
      <h3>Next step</h3>
      <form onSubmit={submit}>
        <label>
          What happens next
          <input value={nextStep} onChange={(e) => setNextStep(e.target.value)} required maxLength={200} />
        </label>
        <label>
          Due
          <input type="date" value={due} onChange={(e) => setDue(e.target.value)} required min={detail.today} />
        </label>
        <button type="submit" disabled={busy}>
          Save next step
        </button>
      </form>
    </section>
  )
}

function NoteForm({ busy, save }: { busy: boolean; save: Save }) {
  const [text, setText] = useState('')

  async function submit(event: FormEvent) {
    event.preventDefault()
    // Keep what was typed if saving fails.
    if (await save('POST', 'notes', { text }, 'Note added.')) setText('')
  }

  return (
    <section className="panel">
      <h3>Add a note</h3>
      <form onSubmit={submit}>
        <label>
          What happened
          <textarea value={text} onChange={(e) => setText(e.target.value)} required maxLength={2000} rows={3} />
        </label>
        <button type="submit" disabled={busy}>
          Add note
        </button>
      </form>
    </section>
  )
}
