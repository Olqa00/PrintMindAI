import { useState, type FormEvent } from 'react'
import { Button } from '../../components/ui'
import { designs, sources, statuses, type Details } from './projectsApi'

export function options(values: Record<string, string>) {
  return Object.entries(values).map(([key, text]) => <option value={key} key={key}>{text}</option>)
}

export function ProjectForm({ initial, save, busy, close }: {
  initial?: Details, save: (details: Details) => void, busy: boolean, close: () => void
}) {
  const [design, setDesign] = useState<Details['design']>(initial?.design ?? 'MyDesign')
  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const text = (key: string) => String(form.get(key) ?? '').trim()
    save({
      title: text('title'), design, status: text('status') as Details['status'],
      description: text('description') || null, license: text('license') || null,
      author: text('author') || null, source: (text('source') || null) as Details['source'],
      modelUrl: text('modelUrl') || null, originalUrl: text('originalUrl') || null,
      attachmentNames: text('files').split('\n').map(n => n.trim()).filter(Boolean),
    })
  }
  return <form onSubmit={submit}>
    <fieldset disabled={busy}>
      <label className="wide">Title<input name="title" required maxLength={160} defaultValue={initial?.title}/></label>
      <label>Status<select name="status" defaultValue={initial?.status}>{options(statuses)}</select></label>
      <label>Design<select name="design" value={design} onChange={e => setDesign(e.target.value as Details['design'])}>{options(designs)}</select></label>
      <label className="wide">Description<textarea name="description" rows={3} maxLength={4000} defaultValue={initial?.description ?? ''}/></label>
      <label>Author<input name="author" maxLength={160} defaultValue={initial?.author ?? ''}/></label>
      <label>License<input name="license" maxLength={200} defaultValue={initial?.license ?? ''}/></label>
      <label className="wide">Source<select name="source" defaultValue={initial?.modelUrl ? '' : initial?.source ?? ''}>
        <option value="">Detect from link</option>{options(sources)}</select></label>
      <label className="wide">Model URL<input type="url" name="modelUrl" placeholder="https://" maxLength={2048} defaultValue={initial?.modelUrl ?? ''}/></label>
      {design === 'Remix' && <label className="wide">Original model URL<input type="url" name="originalUrl" placeholder="https://" maxLength={2048} defaultValue={initial?.originalUrl ?? ''}/></label>}
      <label className="wide">Attachment names<textarea name="files" placeholder="One filename per line" defaultValue={initial?.attachmentNames.join('\n')}/></label>
      <small className="wide">Up to 20 names only. No files are uploaded or downloaded.</small>
    </fieldset>
    <div className="project-actions">
      <Button type="button" disabled={busy} onClick={close}>Cancel</Button>
      <Button type="submit" disabled={busy} className="save">Save project</Button>
    </div>
  </form>
}
