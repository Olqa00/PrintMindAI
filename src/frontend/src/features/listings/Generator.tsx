import { useState } from 'react'
import { Button } from '../../components/ui'
import { url, type Library } from '../creator-studio/mediaApi'
import { catalog, fields, jobFacts, labels, limit, listings, type Revision } from './listings'

export function Generator({ data, initial, done }: {
  data: Library, initial?: Revision, done: (row: Revision) => void
}) {
  const [projectId, setProject] = useState(initial?.projectId ?? '')
  const [language, setLanguage] = useState(initial?.language ?? 'en')
  const [jobId, setJob] = useState(initial?.jobId ?? '')
  const [photoIds, setPhotos] = useState(initial?.photoIds ?? [])
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [printing, setPrinting] = useState(initial?.facts.printing ?? '')
  const [materials, setMaterials] = useState(initial?.facts.materials ?? '')
  const project = data.projects.find(p => p.id === projectId)
  const photos = data.images.filter(p => p.projectId === projectId && !p.purging)
  const jobs = data.jobs.filter(j => j.plan.projectId === projectId)
  const pl = language === 'pl'

  async function selectJob(id: string) {
    const job = jobs.find(j => j.id === id)
    setError('')
    if (!job) {
      setJob('')
      setPrinting('')
      setMaterials('')
      return
    }
    setBusy(true)
    try {
      const { printers, spools } = await catalog()
      const facts = jobFacts(job, printers, spools, pl)
      setJob(id)
      setPrinting(facts.printing)
      setMaterials(facts.materials)
    } catch {
      setError('Cannot load printer or material data. Try again.')
    } finally {
      setBusy(false)
    }
  }

  return <form className="card p-5 job-fields" onSubmit={async event => {
    event.preventDefault()
    const values = Object.fromEntries(new FormData(event.currentTarget))
    setBusy(true)
    setError('')
    try {
      const path = initial ? '/' + initial.draftId + '/regenerate' : ''
      done(await listings<Revision>(path, 'POST', { ...values, projectId, language, jobId: jobId || null,
        photoIds, printing, materials, expectedVersion: initial?.version ?? 0 }))
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Check Drafts before retrying.')
    } finally {
      setBusy(false)
    }
  }}>
    <fieldset disabled={busy} className="grid gap-4 min-w-0">
      <h2>MakerWorld · Simulated</h2>
      <small>Local templates only. Supplied text stays in its original language. Photos are linked without visual analysis.</small>
      <label>Language<select value={language} onChange={e => setLanguage(e.target.value)}>
        <option value="en">English</option><option value="pl">Polski</option>
      </select></label>
      <label>Project<select required disabled={!!initial} value={projectId} onChange={e => {
        setProject(e.target.value)
        setPhotos([])
        void selectJob('')
      }}>
        <option value="">Select a project</option>
        {data.projects.map(p => <option key={p.id} value={p.id}>{p.details.title}</option>)}
      </select></label>
      {!data.projects.length && <p>Add an active project to get started.</p>}
      {project && <div className="grid gap-4 min-w-0" key={projectId}>
        <p className="whitespace-pre-wrap break-words">{project.details.description || 'No project description. Add one in the draft.'}</p>
        <strong>Project photos · {photoIds.length}/10</strong>
        <div className="grid grid-cols-2 gap-3">
          {photos.map(photo => <button key={photo.id} type="button" className="card p-2 overflow-hidden"
            aria-pressed={photoIds.includes(photo.id)} disabled={photoIds.length >= 10 && !photoIds.includes(photo.id)}
            onClick={() => setPhotos(photoIds.includes(photo.id) ? photoIds.filter(id => id !== photo.id) : [...photoIds, photo.id])}>
            <img className="w-full object-contain h-24" src={url(photo, 'Thumbnail')} alt=""/>
            <span className="block truncate">{photoIds.includes(photo.id) && '✓ '}{photo.name}</span>
          </button>)}
        </div>
        {!photos.length && <p>Attach an authorized photo in Photo Library first.</p>}
        {photoIds.some(id => !photos.some(p => p.id === id)) &&
          <Button type="button" onClick={() => setPhotos([])}>Clear unavailable photos</Button>}
        <label>Print job (optional)<select value={jobId} onChange={e => void selectJob(e.target.value)}>
          <option value="">Manual entry</option>
          {jobs.map(j => <option key={j.id} value={j.id}>{j.status} · {new Date(j.createdAtUtc).toLocaleString()} · {j.id.slice(0, 8)}</option>)}
        </select></label>
        <small>Changing the job replaces both technical fields. Check all values before saving.</small>
        <label>Printing details<textarea rows={4} maxLength={4000} value={printing} onChange={e => setPrinting(e.target.value)}/></label>
        <label>Materials<textarea rows={3} maxLength={4000} value={materials} onChange={e => setMaterials(e.target.value)}/></label>
        {fields.filter(key => ['features', 'tags', 'assembly', 'notes'].includes(key)).map(key =>
          <label key={key}>{labels[key][0]}<textarea name={key} maxLength={limit(key)} defaultValue={initial?.facts[key]}/></label>)}
      </div>}
      {(printing.length > 4000 || materials.length > 4000) && <p role="alert">Shorten the technical fields to 4000 characters each.</p>}
      {error && <p role="alert">{error}</p>}
      <Button className="save" type="submit" disabled={!project || !photoIds.length || printing.length > 4000 || materials.length > 4000}>
        {busy ? 'Working…' : initial ? 'Regenerate as new revision' : 'Generate listing'}
      </Button>
    </fieldset>
  </form>
}
