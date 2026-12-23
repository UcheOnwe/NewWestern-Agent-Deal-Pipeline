import { useEffect, useState } from 'react'
import { get, type Pipeline } from './api'
import { money, stageLabel } from './format'

const FINISHED = ['Closed', 'FellThrough']

/** The manager's totals. The server does the arithmetic. */
export default function Overview({ userId, version }: { userId: number; version: number }) {
  const [pipeline, setPipeline] = useState<Pipeline>()
  const [error, setError] = useState<string>()

  useEffect(() => {
    const request = new AbortController()
    setError(undefined)
    get<Pipeline>('/api/pipeline', userId, request.signal)
      .then(setPipeline)
      .catch((e: Error) => {
        if (!request.signal.aborted) setError(e.message)
      })
    return () => request.abort()
  }, [userId, version])

  if (error) return <p role="alert">Could not load the totals. {error}</p>
  if (!pipeline) return <p>Loading totals…</p>

  const open = pipeline.stages.filter((s) => !FINISHED.includes(s.stage))
  const finished = pipeline.stages.filter((s) => FINISHED.includes(s.stage))

  return (
    <>
      <ul className="stats">
        <li>
          <span>Open deals</span>
          <b>{pipeline.openCount}</b>
        </li>
        <li className="wide">
          <span>Open pipeline value</span>
          <b>{money(pipeline.openValue)}</b>
        </li>
        <li className="ActNow">
          <span>Flagged deals</span>
          <b>{pipeline.openFlagged}</b>
          <small>Act now or Watch</small>
        </li>
      </ul>
      <div className="totals">
        <table aria-label="Open pipeline by stage">
          <thead>
            <tr>
              <th scope="col">Stage</th>
              <th scope="col">Deals</th>
              <th scope="col">Value</th>
              <th scope="col">Flagged</th>
            </tr>
          </thead>
          <tbody>
            {open.map((s) => (
              <tr key={s.stage}>
                <th scope="row">{stageLabel(s.stage)}</th>
                <td>{s.count}</td>
                <td>{money(s.value)}</td>
                <td className={s.flagged > 0 ? 'flagged' : undefined}>{s.flagged}</td>
              </tr>
            ))}
          </tbody>
          <tfoot>
            <tr>
              <th scope="row">Total</th>
              <td>{pipeline.openCount}</td>
              <td>{money(pipeline.openValue)}</td>
              <td>{pipeline.openFlagged}</td>
            </tr>
          </tfoot>
        </table>
      </div>
      <p className="note">
        Value is the offer once made, otherwise list price. Not counted above:{' '}
        {finished.map((s) => `${stageLabel(s.stage)} ${s.count} (${money(s.value)})`).join(', ')}.
      </p>
    </>
  )
}
