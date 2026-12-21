import { Link } from 'react-router'
import { Card } from '../../components/ui'
import type { Item, Overview } from './dashboardApi'

function List({ title, items, path, empty, dates = false }: {
  title: string, items: Item[], path: string, empty: string, dates?: boolean
}) {
  return <Card>
    <div className="flex items-center justify-between gap-2"><h2>{title} · {items.length}</h2><Link to={path}>View all</Link></div>
    {!items.length ? <p>{empty}</p> : <ul>
      {items.map(item => <li key={item.id}>
        <div>{item.name}
          {dates && <small className="block">{new Date(item.updatedAtUtc).toLocaleDateString('en-GB', { timeZone: 'UTC' })}</small>}
          {path === '/filaments' && <small className="block">#{item.id.slice(0, 8)}</small>}
        </div>
        <span>{item.detail}</span>
      </li>)}
    </ul>}
  </Card>
}

export function Operations({ data }: { data: Overview }) {
  return <section className="overview-grid operations" aria-label="Workspace activity">
    <List title="Printing now" items={data.printing} path="/print-jobs" empty="No jobs marked as printing." />
    <List title="Low stock" items={data.catalog.alerts} path="/filaments" empty="No low or empty active spools." />
    <List title="Recent jobs" items={data.recent} path="/print-jobs" empty="No jobs in this period." dates />
    <List title="Recent projects" items={data.catalog.projects} path="/projects" empty="No active projects." dates />
    <List title="Active printers" items={data.catalog.printers} path="/printers" empty="Add a printer to get started." />
    <Card><h2>Recent AI activity</h2><p>External AI calls are disabled.</p>
      {import.meta.env.DEV && <a className="underline" href="/ai-diagnostics">View simulated activity</a>}</Card>
  </section>
}

export function QuickActions() {
  return <div className="quick-actions flex gap-2 flex-wrap">
    <Link to="/print-jobs" state={{ create: true }}>+ New print job</Link>
    <Link to="/projects" state={{ create: true }}>+ Project</Link>
    <Link to="/filaments" state={{ create: true }}>+ Spool</Link>
    <Link to="/printers" state={{ create: true }}>+ Printer</Link>
    <Link to="/cost-calculator">Estimate cost</Link>
  </div>
}
