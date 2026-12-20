import { lazy, Suspense, useEffect, useState } from 'react'
import { CircleCheck, Clock3, Coins, Disc3, FolderOpen, Target } from 'lucide-react'
import { Link } from 'react-router'
import { Button, Card } from '../../components/ui'
import { PageHeader } from '../../components/shared/States'
import { Operations, QuickActions } from './Operations'
import { getDashboard, type Overview } from './dashboardApi'
import './dashboard.css'

const Charts = lazy(() => import('./Charts'))

function Metrics({ data, currency }: { data: Overview, currency: string }) {
  const { catalog, summary } = data
  const metrics = [
    { icon: FolderOpen, name: 'Active projects', value: catalog.activeProjects, hint: 'Current · unarchived', path: '/projects' },
    { icon: Disc3, name: 'Filament remaining', value: (catalog.remainingGrams / 1000).toLocaleString('en', { maximumFractionDigits: 5 }) + ' kg',
      hint: catalog.alerts.length + ' low or empty now', path: '/filaments' },
    { icon: CircleCheck, name: 'Completed', value: summary.completed, hint: summary.failed + ' failed · ' + summary.cancelled + ' cancelled', path: '/print-jobs' },
    { icon: Clock3, name: 'Print time', value: Math.floor(summary.minutes / 60) + 'h ' + summary.minutes % 60 + 'm',
      hint: summary.grams.toLocaleString('en') + ' g consumed', path: '/print-jobs' },
    { icon: Target, name: 'Success rate', value: summary.successRate == null ? '—' : summary.successRate + '%',
      hint: 'Excludes cancellations', path: '/print-jobs' },
    { icon: Coins, name: 'Known production costs', value: summary.cost == null ? '—' : summary.cost.toFixed(2) + ' ' + currency,
      hint: summary.unpriced + ' without a complete ' + currency + ' cost', path: '/cost-calculator' },
  ]
  return <section className="overview-metrics" aria-label="Workspace metrics">
    {metrics.map(({ icon: Icon, name, value, hint, path }) => <Link key={name} to={path} className="card">
      <span className="flex gap-2 items-center"><Icon size={17} />{name}</span><strong>{value}</strong><small>{hint}</small>
    </Link>)}
  </section>
}

export function Dashboard() {
  const [currency, setCurrency] = useState('PLN')
  const [data, setData] = useState<Overview>()
  const [failed, setFailed] = useState(false)
  const [period, setPeriod] = useState('30d')
  const [version, setVersion] = useState(0)

  function reload() {
    setFailed(false)
    setData(undefined)
    setVersion(v => v + 1)
  }

  useEffect(() => {
    const controller = new AbortController()
    getDashboard(period, currency, controller.signal)
      .then(value => { if (!controller.signal.aborted) setData(value) })
      .catch(() => { if (!controller.signal.aborted) setFailed(true) })
    return () => controller.abort()
  }, [currency, period, version])

  return <div className="dashboard overview">
    <div className="flex flex-wrap gap-4 justify-between items-center">
      <PageHeader title="Dashboard" subtitle="Current inventory and print activity by UTC date." />
      <div className="flex flex-wrap gap-3 items-end">
        <label>Activity period<select value={period} onChange={e => { setPeriod(e.target.value); reload() }}>
          <option value="7d">Last 7 days</option><option value="30d">Last 30 days</option>
          <option value="90d">Last 90 days</option><option value="month">This month</option><option value="all">All time</option>
        </select></label>
        <label>Currency<select value={currency} onChange={e => { setCurrency(e.target.value); reload() }}>
          <option>PLN</option><option>EUR</option><option>USD</option>
        </select></label>
        <Button onClick={reload}>Refresh</Button>
      </div>
    </div>
    <QuickActions />
    {failed ? <Card className="placeholder"><p role="alert">Could not load dashboard.</p>
      <Button onClick={reload}>Retry</Button></Card>
      : !data ? <p role="status">Loading dashboard…</p> : <>
        <Metrics data={data} currency={currency} />
        {data.activity.length ? <Suspense fallback={<p role="status">Loading charts…</p>}>
          <Charts data={data} currency={currency} />
        </Suspense> : <Card><h2>Print activity</h2><p>No finalized jobs in this period. Try a wider period or finalize a print.</p></Card>}
        <Operations data={data} />
      </>}
  </div>
}
