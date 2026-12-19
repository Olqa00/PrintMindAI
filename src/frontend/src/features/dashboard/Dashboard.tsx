import { ArrowRight, ArrowUpRight, Layers3 } from 'lucide-react'
import { Link } from 'react-router'
import { pages } from '../../app/pages'
import { Card, Badge } from '../../components/ui'
import { EmptyState, PageHeader } from '../../components/shared/States'
import { Model } from './Model'

export function Dashboard() {
  return <div className="dashboard">
    <PageHeader title="Dashboard" subtitle="Your 3D printing workspace at a glance." />
    <section className="hero">
      <div>
        <div className="eyebrow"><Layers3 size={16} /> Getting started</div>
        <h2>Welcome to PrintMind <span>AI</span></h2>
        <p>Explore your workspace, from printer setup and filament inventory to the final print.</p>
        <Link to="/printers">Explore printers <ArrowRight size={17} /></Link>
      </div>
      <Model />
    </section>
    <div className="metrics">
      {pages.slice(1,5).map(({ path, title, icon: Icon }) =>
        <Link key={path} to={path} className="card metric">
          <div className="flex items-center gap-3"><Icon size={20} />{title}<ArrowUpRight size={16} className="ml-auto" /></div>
          <div className="flex items-center gap-3">{['/printers', '/filaments'].includes(path) ? <small>Manage {title.toLowerCase()}</small> :
              <><b aria-hidden="true">—</b> <small>No data yet</small></>}</div>
        </Link>)}
    </div>
    <div className="panels">
      <Card>
        <div className="flex items-center justify-between gap-2">
          <h2>Recent projects</h2><Link to="/projects">View all <ArrowRight size={15} /></Link>
        </div>
        <EmptyState title="No projects to show" message="Your latest models will appear here." />
      </Card>
      <Card>
        <div className="flex items-center justify-between"><h2>AI tools</h2><Badge>Planned</Badge></div>
        {pages.slice(6,8).map(({ path, title, icon: Icon }, index) =>
          <Link className="tool" key={path} to={path}>
            <Icon size={23} /><div><h3>{title}</h3>
            <p>{index ? 'Investigate print defects' : 'Prepare photos and listings'}</p></div>
            <ArrowUpRight size={17} className="ml-auto" />
          </Link>)}
      </Card>
    </div>
  </div>
}
