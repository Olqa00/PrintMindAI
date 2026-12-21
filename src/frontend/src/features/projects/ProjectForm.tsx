import { useState, type FormEvent } from 'react'
import { Button } from '../../components/ui'
import { designs, sources, statuses, type Details } from './projectsApi'

export function options(values: Record<string, string>) {
  return Object.entries(values).map(([key, text]) => <option value={key} key={key}>{text}</option>)
}

export function ProjectForm({ initial, save, busy, close }: {
  initial?: Details, save: (details: Details, photo?: File) => void, busy: boolean, close: () => void
}) {
  const [design, setDesign] = useState<Details['design']>(initial?.design ?? 'MyDesign')
  const [photo, setPhoto] = useState<File>()
  const [error, setError] = useState('')
  function choose(files: FileList) {
    if (busy) return
    const file = files[0]
    const valid = files.length === 1 && ['image/jpeg', 'image/png', 'image/webp'].includes(file.type)
      && file.size > 0 && file.size <= 25 * 1024 * 1024
    setError(valid ? '' : 'Choose one JPG, PNG or WebP up to 25 MiB.')
    setPhoto(valid ? file : undefined)
  }
  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const text = (key: string) => String(form.get(key) ?? '').trim()
    const details = {
      title: text('title'), design, status: text('status') as Details['status'],
      description: text('description') || null, license: text('license') || null,
      author: text('author') || null, source: (text('source') || null) as Details['source'],
      modelUrl: text('modelUrl') || null, originalUrl: text('originalUrl') || null,
      attachmentNames: text('files').split('\n').map(n => n.trim()).filter(Boolean),
    }
    if (photo) save(details, photo)
    else save(details)
  }
  return <form onSubmit={submit} onPaste={event => {
    if (event.clipboardData.files?.length) {
      event.preventDefault()
      choose(event.clipboardData.files)
    }
  }} onDragOver={event => event.preventDefault()} onDrop={event => {
    event.preventDefault()
    choose(event.dataTransfer.files)
  }}>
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
      <small className="wide">Up to 20 names only. Attachments are names only.</small>
      <div className="wide rounded-xl border border-dashed p-4 grid gap-2">
        <label>Project photo
          <input type="file" accept="image/jpeg,image/png,image/webp" onChange={event => {
            if (event.target.files?.length) choose(event.target.files)
            event.target.value = ''
          }}/>
        </label>
        <small>Drop or paste one authorized photo (Ctrl+V). The first photo becomes the cover on save. Existing covers stay unchanged.</small>
        {error && <p role="alert">{error}</p>}
        {photo && <>
          <img className="max-h-36 object-contain" ref={element => {
            if (!element) return
            const url = URL.createObjectURL(photo)
            element.src = url
            return () => URL.revokeObjectURL(url)
          }} alt="Selected project photo"/>
          <Button type="button" onClick={() => setPhoto(undefined)}>Remove photo</Button>
        </>}
      </div>
    </fieldset>
    <div className="project-actions">
      <Button type="button" disabled={busy} onClick={close}>Cancel</Button>
      <Button type="submit" disabled={busy} className="save">Save project</Button>
    </div>
  </form>
}
