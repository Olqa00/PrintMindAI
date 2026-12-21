import { useEffect, useState } from 'react'
import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { Button, Card } from '../../components/ui'
import { PageHeader } from '../../components/shared/States'

type Check = { id: string, metric: string, passed: boolean, durationMs: number, failure: string | null }
type Run = { id: string, createdAtUtc: string, suite: string, dataset: string, engines: string, checks: Check[] }
const endpoint = '/api/v1/evaluations'
const passed = (run: Run) => run.checks.filter(c => c.passed).length
const title = (run: Run) => new Date(run.createdAtUtc).toLocaleString() + ' · ' + run.id.slice(0, 8)
const groups = { L: 'Listings', D: 'Print Doctor', I: 'Images' }

export function comparison(current: Run, baseline?: Run) {
  return current.checks.map(check => {
    const prior = baseline?.checks.find(item => item.id === check.id && item.metric === check.metric)
    const change = !prior ? '—' : prior.passed === check.passed ? 'Same' : check.passed ? 'Fixed' : 'Regression'
    return { ...check, change }
  })
}

export function Evaluations() {
  const [runs, setRuns] = useState<Run[]>()
  const [selected, setSelected] = useState('')
  const [baseline, setBaseline] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [revision, setRevision] = useState(0)

  useEffect(() => {
    let current = true
    fetch(endpoint, { signal: AbortSignal.timeout(10000) }).then(async response => {
      if (!response.ok) throw new Error()
      const rows = await response.json()
      if (!Array.isArray(rows)) throw new Error()
      if (current) setRuns(rows)
    }).catch(() => { if (current) setError('Cannot read history. Check the Development API.') })
    return () => { current = false }
  }, [revision])

  async function importRun(file: File) {
    setBusy(true)
    setError('')
    try {
      if (file.size > 65536) throw new Error()
      const run: Run = JSON.parse(await file.text())
      if (run.dataset !== 'Synthetic' || !Array.isArray(run.checks)) throw new Error()
      const response = await fetch(endpoint, {
        method: 'POST', signal: AbortSignal.timeout(10000),
        headers: { 'X-PrintMind': 'evaluation', 'Content-Type': 'application/json' },
        body: JSON.stringify(run),
      })
      if (response.status === 409) {
        setError('Already imported.')
        return
      }
      if (!response.ok) throw new Error()
      setSelected(run.id)
      setBaseline('')
      setRevision(n => n + 1)
    } catch {
      setError('Import failed. Choose an unmodified synthetic results.json up to 64 KiB.')
    } finally {
      setBusy(false)
    }
  }

  const run = runs?.find(r => r.id === selected) ?? runs?.[0]
  const compatible = runs?.filter(r => r.id !== run?.id && r.suite === run?.suite && r.engines === run?.engines) ?? []
  const prior = compatible.find(r => r.id === baseline)
  const rows = run ? comparison(run, prior) : []
  const chart = Object.entries(groups).map(([prefix, module]) => {
    const group = rows.filter(r => r.id.startsWith(prefix))
    return { module, Passed: group.filter(r => r.passed).length, Failed: group.filter(r => !r.passed).length }
  })

  return <section className="job-fields">
    <PageHeader title="AI Evaluation" subtitle="Development · Synthetic checks only · Model quality unevaluated"/>
    <Card className="grid p-5 gap-3">
      <p>Run dotnet test tests/PrintMindAI.EvaluationTests locally. Import a trusted report from evaluation-results. Private cases stay outside this panel.</p>
      <label>Import synthetic results.json<input type="file" accept=".json" disabled={busy} onChange={event => {
        const file = event.target.files?.[0]
        event.target.value = ''
        if (file) void importRun(file)
      }}/></label>
      {busy && <p role="status">Importing…</p>}
      {error && <p role="alert">{error}</p>}
      <Button onClick={() => { setError(''); setRevision(n => n + 1) }}>Refresh history</Button>
    </Card>
    {!runs ? !error && <p>Loading runs…</p> : !run ? <p>No reports imported yet.</p> : <>
      <div className="job-grid">
        <label>Run · latest 100<select value={run.id} onChange={event => { setSelected(event.target.value); setBaseline('') }}>
          {runs.map(r => <option key={r.id} value={r.id}>{title(r)} · {passed(r)}/{r.checks.length}</option>)}
        </select></label>
        <label>Compare with<select value={prior?.id ?? ''} onChange={event => setBaseline(event.target.value)}>
          <option value="">Select a matching run</option>
          {compatible.map(r => <option key={r.id} value={r.id}>{title(r)}</option>)}
        </select></label>
      </div>
      <Card className="p-5 min-w-0">
        <h2>{passed(run)}/{rows.length} critical checks passed · {passed(run) === rows.length ? 'Passed' : 'Blocked'}</h2>
        <p>{run.suite} · {run.engines}</p>
        <p>Check time total · {rows.reduce((sum, r) => sum + r.durationMs, 0)} ms</p>
        {prior && <p>Baseline · {passed(prior)}/{prior.checks.length} passed</p>}
        <ResponsiveContainer width="100%" height={220}>
          <BarChart data={chart}><CartesianGrid vertical={false}/><XAxis dataKey="module"/><YAxis allowDecimals={false}/>
            <Tooltip/><Bar dataKey="Passed" fill="#159782" stackId="count"/><Bar dataKey="Failed" fill="#ea674f" stackId="count"/>
          </BarChart>
        </ResponsiveContainer>
      </Card>
      <Card className="overflow-auto p-5 min-w-0">
        <table className="w-full text-left">
          <caption>Deterministic checks · Imported results are not independently verified</caption>
          <thead><tr>{['Case', 'Metric', 'Result', 'Time', 'Change'].map(h => <th className="p-2" key={h}>{h}</th>)}</tr></thead>
          <tbody>{rows.map(r => <tr key={r.id} className="border-t">
            <th className="p-2">{r.id}</th><td>{r.metric}</td><td>{r.passed ? 'Pass' : r.failure}</td>
            <td>{r.durationMs} ms</td><td>{r.change}</td>
          </tr>)}</tbody>
        </table>
      </Card>
    </>}
  </section>
}
