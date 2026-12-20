import { useEffect, useState } from 'react'
import { Box, FolderOpen, Plus } from 'lucide-react'
import { Button, Card } from '../../components/ui'
import { PageHeader } from '../../components/shared/States'
import { options } from './ProjectForm'
import { ProjectPanel, type Panel } from './ProjectPanel'
import { designs, listProjects, sources, statuses, type Project } from './projectsApi'
import './projects.css'

export function ProjectsPage({ create = false }: { create?: boolean }) {
  const [panel, setPanel] = useState<Panel | undefined>(create ? { action: 'add' } : undefined)
  const [version, setVersion] = useState(0)
  const [data, setData] = useState<Project[]>()
  const [failed, setFailed] = useState(false)
  const [archived, setArchived] = useState(false)
  const [query, setQuery] = useState('')
  const [status, setStatus] = useState('')
  const [source, setSource] = useState('')
  function reset() {
    setQuery('')
    setStatus('')
    setSource('')
  }
  function refresh(next = archived) {
    reset()
    setArchived(next)
    setFailed(false)
    setData(undefined)
    setVersion(v => v + 1)
  }
  useEffect(() => {
    let current = true
    listProjects(archived).then(items => { if (current) setData(items) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [archived, version])

  const matches = data?.filter(({ details: d }) =>
    (!status || status === d.status) && (!source || source === d.source) &&
    [d.title, d.author].join(' ').toLowerCase().includes(query.trim().toLowerCase())) ?? []

  return <div className="projects">
    <div className="flex items-center justify-between flex-wrap gap-4 mb-5">
      <PageHeader title="Projects" subtitle="Organize your designs, remixes and model links."/>
      <Button className="save" onClick={() => setPanel({ action: 'add' })}><Plus size={17}/>Add project</Button>
    </div>
    <div className="flex gap-2 mb-4">
      <Button aria-pressed={!archived} onClick={() => refresh(false)}>Active</Button>
      <Button aria-pressed={archived} onClick={() => refresh(true)}>Archived</Button>
    </div>
    {!!data?.length && <div className="project-filters">
      <input type="search" aria-label="Search projects" placeholder="Search title or author" value={query} onChange={e => setQuery(e.target.value)}/>
      {!archived && <select aria-label="Filter by status" value={status} onChange={e => setStatus(e.target.value)}>
        <option value="">All statuses</option>{options(statuses)}</select>}
      <select aria-label="Filter by source" value={source} onChange={e => setSource(e.target.value)}>
        <option value="">All sources</option>{options(sources)}</select>
    </div>}
    {failed ? <Card className="placeholder"><p role="alert">Could not load projects.</p>
      <Button onClick={() => refresh()}>Retry</Button></Card> : !data ? <p role="status">Loading projects…</p> :
      !data.length ? <Card className="placeholder"><FolderOpen size={42}/><h2>{archived ? 'No archived projects' : 'No projects yet'}</h2>
        <p>{archived ? 'Archived projects will appear here.' : 'Add your first design or a model you want to print.'}</p></Card> :
        !matches.length ? <Card className="placeholder"><h2>No matches</h2><Button onClick={reset}>Clear filters</Button></Card> :
        <div className="project-grid">{matches.map(project => {
          const d = project.details
          return <Card key={project.id} className="project-card">
            <div className="model-preview"><Box size={48} strokeWidth={1.3}/>
              <span>{d.status === 'Archived' ? d.status : statuses[d.status]}</span></div>
            <small>{designs[d.design]}{d.source && ' · ' + sources[d.source]}</small>
            <h2>{d.title}</h2>
            {d.author && <p>By {d.author}</p>}
            <div className="project-actions">
              <Button onClick={() => setPanel({ action: 'details', project })}>Details</Button>
              {!archived && <>
                <Button onClick={() => setPanel({ action: 'edit', project })}>Edit</Button>
                <Button onClick={() => setPanel({ action: 'archive', project })}>Archive</Button>
              </>}
            </div>
          </Card>
        })}</div>}
    {panel && <ProjectPanel panel={panel} close={() => setPanel(undefined)} saved={() => {
      setPanel(undefined)
      refresh(false)
    }}/>}
  </div>
}
