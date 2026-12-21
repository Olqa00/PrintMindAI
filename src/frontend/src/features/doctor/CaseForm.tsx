import { useState } from 'react'
import { Button, Card } from '../../components/ui'
import { url, type Photo } from '../creator-studio/mediaApi'
import { type Catalog, request } from '../jobs/jobsApi'
import { categories, doctor, eligible, numbers, settings, texts, type CaseRow } from './doctorApi'

export function CaseForm({ initial, data, images, refresh, saved }: {
  initial?: CaseRow, data: Catalog, images: Photo[], refresh: (images: Photo[]) => void, saved: (row: CaseRow) => void
}) {
  const input = initial?.input
  const [jobId, setJob] = useState(input?.jobId ?? '')
  const [selected, setSelected] = useState(input?.photoIds ?? [])
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [mode, setMode] = useState(input?.mode ?? 'Rules')
  const [query, setQuery] = useState('')
  const job = data.jobs.find(j => j.id === jobId)
  const available = images.filter(p => eligible(p, job))
  const invalid = selected.some(id => !available.some(p => p.id === id))
  const preset = (input?.jobId ?? '') === jobId
  const supports = input?.settings.supports

  async function addPhoto(file: File) {
    setBusy(true)
    setError('')
    try {
      const body = new FormData()
      body.append('file', file)
      const response = await fetch('/api/v1/images', {
        method: 'POST', headers: { 'X-PrintMind': 'media' }, body, signal: AbortSignal.timeout(60000),
      })
      if (!response.ok) throw new Error()
      const photo = await response.json()
      refresh(await request<Photo[]>('images'))
      setSelected(ids => [...ids, photo.id])
    } catch {
      setError('Upload not confirmed. Check the local photo library, format and file size before retrying.')
    } finally {
      setBusy(false)
    }
  }

  return <form className="job-fields" onSubmit={async event => {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    setBusy(true)
    setError('')
    try {
      saved(await doctor<CaseRow>(initial ? '/' + initial.caseId + '/analyze' : '', {
        expectedVersion: initial?.version ?? 0, language: form.get('language'), mode,
        category: form.get('category'), photoAssessment: form.get('assessment'), jobId: jobId || null,
        photoIds: selected, symptoms: String(form.get('symptoms')).trim(), settings: settings(form),
      }))
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Check case history before retrying.')
    } finally {
      setBusy(false)
    }
  }}>
    <fieldset disabled={busy}>
      <div className="grid gap-5 lg:grid-cols-2 items-start">
        <Card className="p-5 min-w-0 grid gap-4">
          <h2>Reported symptoms</h2>
          <div className="job-grid">
            <label>Method<select value={mode} onChange={e => setMode(e.target.value as 'Rules' | 'Simulation')}>
              <option value="Rules">Local rules</option><option value="Simulation">Simulation</option>
            </select></label>
            <label>Report language<select name="language" defaultValue={input?.language ?? 'en'}>
              <option value="en">English</option><option value="pl">Polski</option>
            </select></label>
          </div>
          <p>{mode === 'Rules' ? 'Suggestions use the category and settings you report.' :
            'Simulated response only. No cause detection.'} Photos stay local and are not analyzed.</p>
          <label>Print job (optional)<select value={jobId} onChange={e => {
            const next = data.jobs.find(j => j.id === e.target.value)
            setJob(e.target.value)
            setSelected(ids => ids.filter(id => images.some(p => p.id === id && eligible(p, next))))
          }}>
            <option value="">Independent case</option>
            {data.jobs.map(j => <option key={j.id} value={j.id}>{data.projectName(j.plan.projectId)} · {j.status} · {j.id.slice(0, 8)}</option>)}
          </select></label>
          <label>Primary symptom<select name="category" defaultValue={input?.category ?? 'Unknown'}>
            {Object.entries(categories).map(([key, text]) => <option key={key} value={key}>{text}</option>)}
          </select></label>
          <label>What went wrong?<textarea name="symptoms" rows={4} required maxLength={4000} defaultValue={input?.symptoms}/></label>
          <details open>
            <summary>Print settings · leave unknown values blank</summary>
            <div className="job-grid mt-3">
              {Object.entries(texts).map(([key, label]) => {
                let value = String(input?.settings[key] ?? '')
                if (!preset && key === 'printer') value = job ? data.printerName(job.plan.printerId) : ''
                if (!preset && key === 'material') value = job ? job.plan.materials.map(m => data.spoolName(m.spoolId)).join(', ') : ''
                return <label key={key + (['printer', 'material'].includes(key) ? jobId : '')}>{label}
                  <textarea rows={2} name={key} maxLength={2000} defaultValue={value}/></label>
              })}
              {Object.entries(numbers).map(([key, label]) => <label key={key}>{label}
                <input type="number" step="any" min={['nozzleDiameter', 'layerHeight', 'speed'].includes(key) ? 0.0001 : 0}
                  max={['cooling', 'infill'].includes(key) ? 100 : undefined} name={key} defaultValue={String(input?.settings[key] ?? '')}/>
              </label>)}
              <label>Supports<select name="supports" defaultValue={supports == null ? '' : supports ? 'yes' : 'no'}>
                <option value="">Unknown</option><option value="yes">Yes</option><option value="no">No</option>
              </select></label>
            </div>
          </details>
        </Card>
        <Card className="p-5 min-w-0 grid gap-4">
          <h2>Evidence · {selected.length}/5</h2>
          <p>Choose photos you may use. Uploading saves a separate local library photo immediately, even if you leave this form.</p>
          <label>Add a photo<input type="file" accept="image/jpeg,image/png,image/webp" disabled={selected.length >= 5}
            onChange={e => {
              const file = e.target.files?.[0]
              e.target.value = ''
              if (file) void addPhoto(file)
            }}/></label>
          <label>Filter photos<input type="search" value={query} onChange={e => setQuery(e.target.value)}/></label>
          {!available.length && <p>No matching library photos. Upload one to continue.</p>}
          {invalid && <Button onClick={() => setSelected([])}>Clear unavailable photos</Button>}
          <div className="grid grid-cols-2 gap-3 max-h-96 overflow-auto">
            {available.filter(p => p.name.toLowerCase().includes(query.toLowerCase())).map(p => {
              const chosen = selected.includes(p.id)
              return <button type="button" className="card p-2 min-w-0" key={p.id} aria-pressed={chosen}
                disabled={!chosen && selected.length >= 5}
                onClick={() => setSelected(chosen ? selected.filter(id => id !== p.id) : [...selected, p.id])}>
                <img className="object-contain w-full h-24" src={url(p, 'Thumbnail')} alt=""/>
                <span className="block truncate">{chosen && '✓ '}{p.name}</span>
              </button>
            })}
          </div>
          <label>Your assessment of the selected photos<select name="assessment" key={selected.join()} defaultValue={
            selected.join() === input?.photoIds.join() ? input.photoAssessment : 'Unknown'}>
            <option value="Unknown">Not assessed</option><option value="Relevant">Clear and relevant</option>
            <option value="Unclear">Blurry or ambiguous</option><option value="Unrelated">Unrelated</option>
          </select></label>
          {error && <p role="alert">{error}</p>}
          <Button type="submit" className="save" disabled={invalid || !selected.length}>
            {busy ? 'Working…' : initial ? 'Save new analysis' : 'Create case'}
          </Button>
        </Card>
      </div>
    </fieldset>
  </form>
}
