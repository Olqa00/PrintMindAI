import { useEffect, useRef, useState } from 'react'
import { ExternalLink, X } from 'lucide-react'
import { Button } from '../../components/ui'
import { upload } from '../creator-studio/mediaApi'
import { ProjectForm } from './ProjectForm'
import { request, designs, sources, statuses, type Project, type Details } from './projectsApi'

export type Panel = { action: 'edit' | 'details' | 'archive', project: Project } |
  { action: 'add', project?: undefined }

function ExternalModel({ url, label }: { url: string | null, label: string }) {
  if (!url || !URL.canParse(url)) return null
  const link = new URL(url)
  if (link.protocol !== 'https:' || link.username || link.password) return null
  return <a target="_blank" rel="noopener noreferrer" href={link.href}>
    {label} · {link.hostname} <ExternalLink size={15}/></a>
}

function Facts({ details: d }: { details: Details }) {
  return <div className="grid gap-3">
    <p>{designs[d.design]} · {d.status === 'Archived' ? d.status : statuses[d.status]}</p>
    {d.description && <p className="whitespace-pre-wrap">{d.description}</p>}
    <dl>{[['Author', d.author], ['License', d.license], ['Source', d.source && sources[d.source]]]
      .map(([label, value]) => <div key={label} className="flex justify-between gap-4 py-1"><dt>{label}</dt><dd>{value || 'Unspecified'}</dd></div>)}</dl>
    <ExternalModel url={d.modelUrl} label="Open publication"/>
    <ExternalModel url={d.originalUrl} label="Open original"/>
    {!!d.attachmentNames.length && <div><h3>Attachment names</h3>
      {d.attachmentNames.map(name => <p key={name}>{name}</p>)}</div>}
  </div>
}

export function ProjectPanel({ panel, close, saved }: { panel: Panel, close: () => void, saved: () => void }) {
  const ref = useRef<HTMLDialogElement>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  useEffect(() => {
    const dialog = ref.current!
    dialog.showModal()
    return () => dialog.close()
  }, [])
  const { action, project } = panel
  const [savedId, setSavedId] = useState<string>()
  async function submit(data?: Details, photo?: File) {
    setBusy(true)
    setError('')
    try {
      if (action === 'archive') await request('/' + project.id + '/archive', 'POST')
      else {
        let id = project?.id ?? savedId
        if (id) await request('/' + id, 'PUT', data)
        else {
          const created: Project = await (await request('', 'POST', data)).json()
          id = created.id
          setSavedId(id)
        }
        if (photo) {
          try {
            await upload(photo, { projectId: id, jobId: null })
          } catch {
            setSavedId(id)
            throw new Error('Project saved. Photo upload unconfirmed. Check Creator Studio before retrying.')
          }
        }
      }
      saved()
    } catch (e) {
      setError(e instanceof Error && e.name === 'Error' ? e.message : 'Check the catalog before retrying.')
      setBusy(false)
    }
  }
  const dismiss = savedId ? saved : close
  const titles = { add: 'Add project', edit: 'Edit project', details: project?.details.title, archive: 'Archive project?' }
  return <dialog ref={ref} aria-labelledby="project-title" onCancel={e => { e.preventDefault(); if (!busy) dismiss() }}>
    <div className="flex items-center justify-between mb-4">
      <h2 id="project-title">{titles[action]}</h2><Button disabled={busy} onClick={dismiss} aria-label="Close"><X size={18}/></Button>
    </div>
    {action === 'details' ? <Facts details={project.details}/> : action === 'archive' ? <>
      <p>Move “{project.details.title}” to the archive? Archived projects are read-only.</p>
      <div className="project-actions"><Button disabled={busy} onClick={close}>Cancel</Button>
        <Button className="save" disabled={busy} onClick={() => submit()}>Archive project</Button></div>
    </> : <ProjectForm initial={project?.details} save={submit} close={dismiss} busy={busy}/>}
    {error && <p role="alert">{error}</p>}
  </dialog>
}
