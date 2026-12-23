import { useCallback, useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { ApiError, get, send, type DealDetail as Detail, type Move } from './api'
import { STAGES, day, moment, money, stageLabel } from './format'
import { Badge } from './DealList'

type Props = { dealId: number; userId: number; onChanged: () => void; onClose: () => void }

/** Sends one change; resolves to true once it is saved and the screen shows the server's answer. */
type Save = (method: 'POST' | 'PUT', action: string, body: unknown, done: string) => Promise<boolean>

export default function DealDetail({ dealId, userId, onChanged, onClose }: Props) {
  const dialog = useRef<HTMLDialogElement>(null)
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

  // A modal dialog gives the focus trap, Escape to close and focus return without any library.
  useEffect(() => {
    if (!dialog.current?.open) dialog.current?.showModal()
  }, [])

  // Saving disables or replaces the button that had focus. Put focus on the result, not the page behind.
  useEffect(() => {
    if (!busy && (error || saved) && !dialog.current?.contains(document.activeElement))
      dialog.current?.querySelector<HTMLElement>('.feedback')?.focus()
  }, [busy, error, saved])

  const save: Save = async (method, action, body, done) => {
    setBusy(true)
    setError(undefined)
    setSaved(undefined)
    try {
      setDetail(await send<Detail>(method, `${path}/${action}`, userId, body))
      setSaved(done)
      onChanged()
      return true
    } catch (e) {
      setError((e as Error).message)
      // Someone else changed the deal: show what it looks like now.
      if (e instanceof ApiError && e.status === 409) {
        await load()
        onChanged()
      }
      return false
    } finally {
      setBusy(false)
    }
  }

  return (
    <dialog ref={dialog} className="drawer" aria-labelledby="deal-title" onClose={onClose}>
      {/* Outside the loading switch, so keyboard focus stays on it when the deal arrives. */}
      <button type="button" className="secondary close" onClick={() => dialog.current?.close()}>
        Close
      </button>
      {!detail ? (
        <>
          <div className="drawer-head">
            <h2 id="deal-title">Deal</h2>
          </div>
          <div className="drawer-body">{error ? <p role="alert">Could not load this deal. {error}</p> : <p>Loading…</p>}</div>
        </>
      ) : (
        <DealPanel detail={detail} error={error} saved={saved} busy={busy} save={save} />
      )}
    </dialog>
  )
}

type PanelProps = { detail: Detail; error?: string; saved?: string; busy: boolean; save: Save }

function DealPanel({ detail, error, saved, busy, save }: PanelProps) {
  const { deal, property } = detail
  const open = deal.stage !== 'Closed' && deal.stage !== 'FellThrough'

  return (
    <>
      <div className="drawer-head">
        <div>
          <Badge deal={deal} />
          <h2 id="deal-title">{deal.address}</h2>
          <p>
            {deal.city} {deal.state} · {deal.sellerName} · {deal.owner}
          </p>
          {deal.attention.reasons.length > 0 && <p className="reasons">{deal.attention.reasons.join(' · ')}</p>}
        </div>
      </div>

      {/* One message area outside the scrolling part, so feedback is announced and stays visible. */}
      <div className="feedback" aria-live="polite" tabIndex={-1}>
        {error && <p className="error">{error}</p>}
        {saved && <p className="saved">{saved}</p>}
      </div>

      {!detail.canEdit && <p className="view-only">View only. Only {deal.owner} can change this deal.</p>}

      <div className="drawer-body">
        <section>
          <h3>Stage</h3>
          <ol className="stepper">
            {STAGES.filter(([key]) => key !== 'FellThrough' || deal.stage === 'FellThrough').map(([key, label]) => (
              <li key={key} aria-current={key === deal.stage ? 'step' : undefined}>
                {label}
              </li>
            ))}
          </ol>
          {detail.canEdit && detail.moves.length > 0 && <StageMoves key={deal.stage} detail={detail} busy={busy} save={save} />}
        </section>

        {detail.canEdit && (
          <>
            {open && <NextStepForm key={`${deal.nextStep}|${deal.nextStepDue}`} detail={detail} busy={busy} save={save} />}
            <NoteForm busy={busy} save={save} />
          </>
        )}

        <section>
          <h3>Property and deal</h3>
          <dl className="facts">
            <Fact label="Deal value">{money(deal.value)}</Fact>
            <Fact label="Offer">{detail.offerAmount === null ? 'None yet' : money(detail.offerAmount)}</Fact>
            <Fact label="List price">{money(property.listPrice)}</Fact>
            <Fact label="Property">
              {property.propertyType} · {property.beds} bed · {property.baths} bath
            </Fact>
            <Fact label="Size">
              {property.sqft.toLocaleString('en-US')} sq ft · built {property.yearBuilt}
            </Fact>
            <Fact label="Next step">{deal.nextStep && deal.nextStepDue ? `${deal.nextStep} (${day(deal.nextStepDue)})` : 'None'}</Fact>
            <Fact label="After-repair value (estimate)">{money(property.arvEstimate)}</Fact>
            <Fact label="Repairs (estimate)">{money(property.repairEstimate)}</Fact>
          </dl>
        </section>

        <section>
          <h3>History</h3>
          <ol className="history">
            {detail.history.map((entry) => (
              <li key={entry.id}>
                <span className="sub">
                  {moment(entry.at)} · {entry.actor}
                </span>
                <span className="entry">{entry.text}</span>
              </li>
            ))}
          </ol>
        </section>
      </div>
    </>
  )
}

function Fact({ label, children }: { label: string; children: ReactNode }) {
  return (
    <div>
      <dt>{label}</dt>
      <dd>{children}</dd>
    </div>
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
    <>
      <div className="choices" role="group" aria-label="Move stage">
        {moves.map((m) => (
          <button key={m.to} type="button" className={m.to === 'FellThrough' ? 'secondary danger' : 'secondary'} aria-pressed={move?.to === m.to} onClick={() => setMove(m)}>
            {m.to === 'FellThrough' ? 'Mark fell through' : `Move to ${stageLabel(m.to)}`}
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
    </>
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
    <section>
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
        <button type="submit" className="submit" disabled={busy}>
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
    <section>
      <h3>Add a note</h3>
      <form onSubmit={submit}>
        <label>
          What happened
          <textarea value={text} onChange={(e) => setText(e.target.value)} required maxLength={2000} rows={3} />
        </label>
        <button type="submit" className="submit" disabled={busy}>
          Add note
        </button>
      </form>
    </section>
  )
}
