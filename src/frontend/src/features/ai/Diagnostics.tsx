import { useEffect, useState } from 'react'
import { Button } from '../../components/ui'

type Operation = {
  id: string
  capability: string
  createdAtUtc: string
  durationMs: number
  mode: string
  status: string
}

const path = '/api/v1/ai/diagnostics'
const scenarios = ['Success', 'InvalidJson', 'InvalidSchema', 'Refusal', 'Timeout']

export function Diagnostics() {
  const [capability, setCapability] = useState('Listing')
  const [scenario, setScenario] = useState('Success')
  const [rows, setRows] = useState<Operation[]>()
  const [busy, setBusy] = useState(false)
  const [failed, setFailed] = useState(false)
  const [revision, setRevision] = useState(0)

  useEffect(() => {
    let current = true
    fetch(path, { signal: AbortSignal.timeout(10000) }).then(async response => {
      if (!response.ok) throw new Error()
      const data = await response.json()
      if (!Array.isArray(data)) throw new Error()
      if (current) setRows(data)
    }).catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [revision])

  async function run() {
    setBusy(true)
    try {
      const response = await fetch(path, {
        method: 'POST', signal: AbortSignal.timeout(10000),
        headers: { 'Content-Type': 'application/json', 'X-PrintMind': 'simulation' },
        body: JSON.stringify({ capability, scenario }),
      })
      if (!response.ok) throw new Error()
      const result: Operation = await response.json()
      setRows(previous => [result, ...(previous ?? [])].slice(0, 20))
    } catch {
      setFailed(true)
    } finally {
      setBusy(false)
    }
  }

  return <section className="card grid gap-4 p-5">
    <h1>AI diagnostics</h1>
    <p>Development · Simulated only · $0 budget</p>
    <p>Runs synthetic samples locally. No photos or project data are sent.</p>
    <div className="flex flex-wrap gap-4 items-end">
      <label className="grid gap-1">Capability
        <select value={capability} disabled={busy} onChange={event => setCapability(event.target.value)}>
          <option value="Listing">Listing draft</option><option value="Diagnosis">Print diagnosis</option>
        </select>
      </label>
      <label className="grid gap-1">Scenario
        <select value={scenario} disabled={busy} onChange={event => setScenario(event.target.value)}>
          {scenarios.map(item => <option key={item}>{item}</option>)}
        </select>
      </label>
      <Button disabled={!rows || busy || failed} onClick={run}>{busy ? 'Running…' : 'Run simulation'}</Button>
    </div>
    <h2>Recent operations · Last 20</h2>
    {failed ? <div role="alert">Check that the Development API is running. Refresh history before retrying.
      <Button onClick={() => { setFailed(false); setRows(undefined); setRevision(value => value + 1) }}>Refresh history</Button>
    </div> : !rows ? <p role="status">Loading history…</p> : !rows.length ? <p>No simulations yet.</p> :
      <ol aria-live="polite">{rows.map(row => <li key={row.id} className="flex flex-wrap gap-3 border-b py-3">
        <time>{new Date(row.createdAtUtc).toLocaleString()}</time>
        <span>{row.mode} · {row.capability}</span><strong>{row.status}</strong><span>{row.durationMs} ms</span>
      </li>)}</ol>}
  </section>
}
