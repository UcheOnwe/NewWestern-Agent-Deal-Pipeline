import type { Deal } from './api'
import { LEVELS, STAGES, day, money, stageLabel } from './format'

type Props = {
  deals: Deal[]
  view: 'today' | 'flagged' | 'pipeline'
  showOwner: boolean
  onOpen: (id: number) => void
}

export const isFlagged = (d: Deal) => d.attention.level === 'ActNow' || d.attention.level === 'Watch'

const TODAY_GROUPS = [
  ['ActNow', 'Overdue or no next step'],
  ['Watch', 'No recent touch, or stuck in stage'],
  ['DueToday', 'Next step due today'],
] as const

export default function DealList({ deals, view, showOwner, onOpen }: Props) {
  const rows = (inGroup: Deal[]) => (
    <ul className="deals">
      {inGroup.map((d) => (
        <li key={d.id}>
          <DealRow deal={d} showOwner={showOwner} onOpen={onOpen} />
        </li>
      ))}
    </ul>
  )

  const columns = (
    <div className="columns" aria-hidden="true">
      <span>Property</span>
      <span>{showOwner ? 'Seller and agent' : 'Seller'}</span>
      <span>Stage</span>
      <span>Value</span>
      <span>Next step</span>
      <span>Attention</span>
    </div>
  )

  // The server already sorts by urgency, so filtering keeps that order.
  if (view === 'today') {
    const groups = TODAY_GROUPS.map(([level, hint]) => ({
      level,
      hint,
      deals: deals.filter((d) => d.attention.level === level && d.attention.rank !== null),
    }))
    return (
      <div className="queue">
        <ul className="stats">
          {groups.map((g) => (
            <li key={g.level} className={g.level}>
              <span>{LEVELS[g.level]}</span>
              <b>{g.deals.length}</b>
              <small>{g.hint}</small>
            </li>
          ))}
        </ul>
        {groups.every((g) => g.deals.length === 0) && <p className="empty">Nothing needs you today.</p>}
        {groups
          .filter((g) => g.deals.length > 0)
          .map((g) => (
            <section key={g.level} className="group">
              <h2>
                {LEVELS[g.level]} <span className="chip">{g.deals.length}</span>
              </h2>
              {rows(g.deals)}
            </section>
          ))}
      </div>
    )
  }

  if (view === 'flagged') {
    const flagged = deals.filter(isFlagged)
    return (
      <section className="group table">
        <h2>
          Stuck or slipping <span className="chip">{flagged.length}</span>
        </h2>
        {flagged.length === 0 ? (
          <p className="empty">No deals are stuck or slipping.</p>
        ) : (
          <>
            {columns}
            {rows(flagged)}
          </>
        )}
      </section>
    )
  }

  return (
    <div className="table">
      {columns}
      {STAGES.map(([stage, label]) => ({ stage, label, deals: deals.filter((d) => d.stage === stage) }))
        .filter((g) => g.deals.length > 0)
        .map((g) => (
          <section key={g.stage} className="group">
            <h2>
              {g.label} <span className="chip">{g.deals.length}</span>
            </h2>
            {rows(g.deals)}
          </section>
        ))}
    </div>
  )
}

function DealRow({ deal: d, showOwner, onOpen }: { deal: Deal; showOwner: boolean; onOpen: (id: number) => void }) {
  return (
    <button type="button" data-deal={d.id} className={`deal ${d.attention.level}`} onClick={() => onOpen(d.id)}>
      <span className="c-property">
        <strong>{d.address}</strong>
        <span className="sub">
          {d.city} {d.state}
        </span>
      </span>
      <span className="c-seller">
        <span className="lbl">Seller: </span>
        {d.sellerName}
        {showOwner && ` · ${d.owner}`}
      </span>
      <span className="c-stage">
        <span className="chip">{stageLabel(d.stage)}</span>
      </span>
      <span className="c-value">{money(d.value)}</span>
      <span className="c-next">
        {d.nextStep && d.nextStepDue && (
          <>
            <span className="lbl">Next step: </span>
            {d.nextStep}
            {/* Rank 0 is the server's mark for an overdue next step. */}
            <span className={`due ${d.attention.rank === 0 ? 'late' : ''}`}>Due {day(d.nextStepDue)}</span>
          </>
        )}
      </span>
      <span className="c-attention">
        <Badge deal={d} />
        {d.attention.reasons.length > 0 && <span className="reasons">{d.attention.reasons.join(' · ')}</span>}
      </span>
    </button>
  )
}

export function Badge({ deal }: { deal: Deal }) {
  const { level } = deal.attention
  return level === 'None' ? null : <span className={`badge ${level}`}>{LEVELS[level]}</span>
}
