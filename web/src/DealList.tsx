import type { Deal } from './api'
import { LEVELS, STAGES, day, money, stageLabel } from './format'

type Props = {
  deals: Deal[]
  view: 'today' | 'flagged' | 'pipeline'
  showOwner: boolean
  onOpen: (id: number) => void
}

export default function DealList({ deals, view, showOwner, onOpen }: Props) {
  // The server already sorts by urgency, so filtering keeps that order.
  const groups: [title: string, deals: Deal[]][] =
    view === 'today'
      ? [['Needs you today', deals.filter((d) => d.attention.rank !== null)]]
      : view === 'flagged'
        ? [['Stuck or slipping', deals.filter((d) => d.attention.level === 'ActNow' || d.attention.level === 'Watch')]]
        : STAGES.map(([stage, label]) => [label, deals.filter((d) => d.stage === stage)])

  if (view === 'today' && groups[0][1].length === 0) return <p>Nothing needs you today.</p>
  if (view === 'flagged' && groups[0][1].length === 0) return <p>No deals are stuck or slipping.</p>

  return groups
    .filter(([, inGroup]) => inGroup.length > 0)
    .map(([title, inGroup]) => (
      <section key={title}>
        <h2>
          {title} ({inGroup.length})
        </h2>
        <ul className="cards">
          {inGroup.map((d) => (
            <li key={d.id}>
              <button type="button" className={`card ${d.attention.level}`} onClick={() => onOpen(d.id)}>
                <span className="row">
                  <strong>{d.address}</strong>
                  <Badge deal={d} />
                </span>
                <span className="meta">
                  {d.sellerName} · {d.city} {d.state} · {money(d.value)}
                  {view !== 'pipeline' && ` · ${stageLabel(d.stage)}`}
                  {showOwner && ` · ${d.owner}`}
                </span>
                {d.attention.reasons.length > 0 && <span className="reasons">{d.attention.reasons.join(' · ')}</span>}
                {d.nextStep && d.nextStepDue && (
                  <span>
                    Next: {d.nextStep} ({day(d.nextStepDue)})
                  </span>
                )}
              </button>
            </li>
          ))}
        </ul>
      </section>
    ))
}

export function Badge({ deal }: { deal: Deal }) {
  const { level } = deal.attention
  return level === 'None' ? null : <span className={`badge ${level}`}>{LEVELS[level]}</span>
}
