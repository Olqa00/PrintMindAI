import { useEffect, useState } from 'react'
import { Box, FolderOpen, Plus } from 'lucide-react'
import { Button, Card } from '../../components/ui'
import { PageHeader } from '../../components/shared/States'
import { ProjectPanel, type Panel } from './ProjectPanel'
import { designs, listProjects, sources, statuses, type Project } from './projectsApi'
import './projects.css'

export function ProjectsPage() {
  const [panel, setPanel] = useState<Panel>()
  const [version, setVersion] = useState(0)
  const [data, setData] = useState<Project[]>()
  const [failed, setFailed] = useState(false)
  function refresh() {
    setFailed(false)
    setData(undefined)
    setVersion(v => v + 1)
  }
  useEffect(() => {
    let current = true
    listProjects(false).then(items => { if (current) setData(items) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [version])

  return <div className="projects">
    <div className="flex items-center justify-between flex-wrap gap-4 mb-5">
      <PageHeader title="Projects" subtitle="Organize your designs, remixes and model links."/>
      <Button className="save" onClick={() => setPanel({ action: 'add' })}><Plus size={17}/>Add project</Button>
    </div>
    {failed ? <Card className="placeholder"><p role="alert">Could not load projects.</p>
      <Button onClick={refresh}>Retry</Button></Card> : !data ? <p role="status">Loading projects…</p> :
      !data.length ? <Card className="placeholder"><FolderOpen size={42}/><h2>No projects yet</h2>
        <p>Add your first design or a model you want to print.</p></Card> :
        <div className="project-grid">{data.map(project => {
          const d = project.details
          return <Card key={project.id} className="project-card">
            <div className="model-preview"><Box size={48} strokeWidth={1.3}/>
              <span>{d.status === 'Archived' ? d.status : statuses[d.status]}</span></div>
            <small>{designs[d.design]}{d.source && ' · ' + sources[d.source]}</small>
            <h2>{d.title}</h2>
            {d.author && <p>By {d.author}</p>}
            <div className="project-actions">
              <Button onClick={() => setPanel({ action: 'details', project })}>Details</Button>
              <Button onClick={() => setPanel({ action: 'edit', project })}>Edit</Button>
            </div>
          </Card>
        })}</div>}
    {panel && <ProjectPanel panel={panel} close={() => setPanel(undefined)} saved={() => {
      setPanel(undefined)
      refresh()
    }}/>}
  </div>
}
