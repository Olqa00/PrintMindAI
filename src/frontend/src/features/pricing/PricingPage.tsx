import { useEffect, useState } from 'react'
import { PageHeader } from '../../components/shared/States'
import { Button, Card } from '../../components/ui'
import { Breakdown } from './Breakdown'
import { Calculator } from './Calculator'
import { loadPricing, type Data, type Rates } from './pricingApi'
import './pricing.css'

export function PricingPage() {
  const [data, setData] = useState<Data>()
  const [failed, setFailed] = useState(false)
  const [version, setVersion] = useState(0)
  useEffect(() => {
    let current = true
    loadPricing().then(value => { if (current) setData(value) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [version])

  return <div className="jobs inventory">
    <PageHeader title="Cost calculator" subtitle="Compare planned and actual costs or price a new run." />
    {failed ? <Card className="placeholder"><p role="alert">Could not load pricing.</p>
      <Button onClick={() => { setFailed(false); setVersion(v => v + 1) }}>Retry</Button></Card>
      : data ? <Workspace initial={data} /> : <p role="status">Loading calculator…</p>}
  </div>
}

function Workspace({ initial }: { initial: Data }) {
  const [actual, setActual] = useState(false)
  const [currency, setCurrency] = useState('PLN')
  const [data, setData] = useState(initial)
  const [jobId, setJobId] = useState('')
  const [manualPrinter, setManualPrinter] = useState('')
  const job = data.jobs.find(j => j.id === jobId)
  const printerId = job?.plan.printerId ?? (manualPrinter || null)
  const history = data.history.filter(s => !job || s.input.jobId === job.id)
  function updated(rates: Rates) {
    const next = data.rates.filter(r => r.currency !== currency || (r.printerId && r.printerId !== printerId))
    next.push({ ...rates, printerId: null, wearRate: null })
    if (printerId) next.push({ ...rates, tariff: null, laborRate: null })
    setData(d => ({ ...d, rates: next }))
  }
  return <>
    <Card className="job-fields p-5">
      <div className="job-grid">
        <label>Source<select value={jobId} onChange={e => {
          const selected = data.jobs.find(j => j.id === e.target.value)
          const spool = data.spools.find(s => s.id === selected?.plan.materials[0]?.spoolId)
          if (spool) setCurrency(spool.details.currency)
          setJobId(e.target.value)
          setActual(false)
        }}>
          <option value="">Manual estimate</option>
          {data.jobs.map(j => <option key={j.id} value={j.id}>
            {data.projects.find(p => p.id === j.plan.projectId)?.details.title} · {j.status} #{j.id.slice(0, 8)}
          </option>)}
        </select></label>
        {job && <label>Quantities<select value={actual ? 'actual' : 'planned'} onChange={e => setActual(e.target.value === 'actual')}>
          <option value="planned">Planned</option><option disabled={!job.result} value="actual">Actual</option>
        </select></label>}
        <label>Printer<select disabled={!!job} value={printerId ?? ''} onChange={e => setManualPrinter(e.target.value)}>
          <option value="">Manual power and wear</option>
          {data.printers.filter(p => !p.isArchived || p.id === printerId).map(p => <option key={p.id} value={p.id}>{p.name}</option>)}
        </select></label>
        <label>Currency<select value={currency} onChange={e => setCurrency(e.target.value)}>
          <option>PLN</option><option>EUR</option><option>USD</option>
        </select></label>
      </div>
      <p>Changing these selections resets unsaved inputs. No currency conversion.</p>
    </Card>
    <Calculator key={[jobId, actual, printerId, currency].join('/')} {...{ job, data, currency, actual, printerId, updated }}
      saved={row => setData(d => ({ ...d, history: [row, ...d.history] }))} />
    <h2>Saved estimates</h2>
    {!history.length && <p>No snapshots yet.</p>}
    <div className="cost-history">
      {history.map(s =>
        <Card key={s.id} className="p-5">
          <h3>{s.input.jobId ? (s.input.actual ? 'Actual' : 'Planned') + ' #' + s.input.jobId.slice(0, 8) : 'Manual estimate'}</h3>
          <p>{new Date(s.createdAtUtc).toLocaleString()}</p>
          <Breakdown input={s.input} result={s.result} />
        </Card>)}
    </div>
  </>
}
