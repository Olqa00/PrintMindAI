import { useEffect, useState } from 'react'
import { Button } from '../../components/ui'
import type { Spool } from '../filaments/filamentsApi'
import { request } from './jobsApi'

type Movement = {
  balanceGrams: number
  createdAtUtc: string
  deltaGrams: number
  id: string
  jobId: string | null
  reason: string
}

export function StockHistory({ spool, saved }: { spool: Spool, saved: () => void }) {
  const [error, setError] = useState('')
  const [history, setHistory] = useState<Movement[]>()
  const [operationId] = useState(() => crypto.randomUUID())
  const path = 'filaments/' + spool.id + '/movements'
  useEffect(() => {
    let current = true
    request<Movement[]>(path).then(value => { if (current) setHistory(value) })
      .catch(() => { if (current) setError('Could not load movement history. Reopen details to retry.') })
    return () => { current = false }
  }, [path])
  return <section className="job-fields mt-5">
    <h3>Stock movements</h3>
    {error && <p role="alert">{error}</p>}
    {!history && !error && <p role="status">Loading movements…</p>}
    {history?.length === 0 && <p>No movements yet.</p>}
    {history?.map(m => <div key={m.id}>
      <strong>{m.deltaGrams > 0 ? '+' : ''}{m.deltaGrams} g → {m.balanceGrams} g</strong> · {m.reason}
      <p>{new Date(m.createdAtUtc).toLocaleString()} {m.jobId && ' · Job #' + m.jobId.slice(0, 8)}</p>
    </div>)}
    {!spool.archivedAtUtc && history && <details>
      <summary>Adjust stock</summary>
      <form className="job-fields mt-3" onSubmit={event => {
        event.preventDefault()
        const fields = new FormData(event.currentTarget)
        setError('')
        savedRequest()
        async function savedRequest() {
          try {
            await request(path, 'POST', { operationId, confirmed: fields.has('confirm'),
              deltaGrams: Number(fields.get('delta')), reason: fields.get('reason') })
            saved()
          } catch {
            setError('Check the reason and stock limits. Verify movement history if the connection failed.')
          }
        }
      }}>
        <label>Change in grams (+ or −)<input required type="number" step="any" name="delta"
          min={-spool.remainingWeightGrams} max={spool.initialWeightGrams - spool.remainingWeightGrams} /></label>
        <label>Reason<input name="reason" required maxLength={500} pattern=".*\S.*" /></label>
        <label><input type="checkbox" required name="confirm" />Confirm stock adjustment</label>
        <Button type="submit" className="save">Apply adjustment</Button>
      </form>
    </details>}
  </section>
}
