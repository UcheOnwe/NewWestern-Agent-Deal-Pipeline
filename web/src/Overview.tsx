import { useEffect, useState } from 'react'
import { get, type Pipeline } from './api'
import { money, stageLabel } from './format'

const FINISHED = ['Closed', 'FellThrough']

/** The manager's totals. The server does the arithmetic. */
export default function Overview({ userId }: { userId: number }) {
  const [pipeline, setPipeline] = useState<Pipeline>()
  const [error, setError] = useState<string>()

  useEffect(() => {
    const request = new AbortController()
    get<Pipeline>('/api/pipeline', userId, request.signal)
      .then(setPipeline)
      .catch((e: Error) => {
        if (!request.signal.aborted) setError(e.message)
      })
    return () => request.abort()
  }, [userId])

  if (error) return <p role="alert">Could not load the totals. {error}</p>
  if (!pipeline) return <p>Loading totals…</p>

  const open = pipeline.stages.filter((s) => !FINISHED.includes(s.stage))
  const finished = pipeline.stages.filter((s) => FINISHED.includes(s.stage))

  return (
    <section className="panel">
      <table>
        <caption>Open pipeline</caption>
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
              <td>{s.flagged}</td>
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
      <p className="meta">
        Value is the offer once made, otherwise list price. Not counted above:{' '}
        {finished.map((s) => `${stageLabel(s.stage)} ${s.count} (${money(s.value)})`).join(', ')}.
      </p>
    </section>
  )
}
