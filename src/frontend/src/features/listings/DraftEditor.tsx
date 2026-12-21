import { useEffect, useState } from 'react'
import { Button } from '../../components/ui'
import { fields, labels, limit, listings, type Content, type Revision } from './listings'

export function markdown(content: Content, language: string) {
  return fields.filter(key => content[key].trim()).map(key => key === 'title' ? '# ' + content.title :
    '## ' + labels[key][language === 'pl' ? 1 : 0] + '\n\n' + content[key]).join('\n\n')
}

export function DraftEditor({ row, done, regenerate, onDirty }: {
  onDirty?: (value: boolean) => void
  row: Revision, done: (row: Revision) => void, regenerate: () => void
}) {
  const [confirmed, setConfirmed] = useState(false)
  const [content, setContent] = useState(row.content)
  const [history, setHistory] = useState<Revision[]>()
  const [compare, setCompare] = useState(0)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [reload, setReload] = useState(0)
  const dirty = fields.some(key => content[key] !== row.content[key])
  const missing = fields.filter(key => ['description', 'features', 'materials', 'printing'].includes(key) && !content[key].trim())
  const prior = history?.find(r => r.version === compare)
  const language = row.language === 'pl' ? 1 : 0
  useEffect(() => {
    if (!dirty) return
    onDirty?.(true)
    const warn = (event: BeforeUnloadEvent) => event.preventDefault()
    window.addEventListener('beforeunload', warn)
    return () => {
      onDirty?.(false)
      window.removeEventListener('beforeunload', warn)
    }
  }, [dirty, onDirty])
  const path = '/' + row.draftId

  useEffect(() => {
    let current = true
    listings<Revision[]>(path).then(value => {
      if (current) setHistory(value)
    }).catch(() => { if (current) setError('Cannot load history. Retry or reopen the draft.') })
    return () => { current = false }
  }, [path, reload])

  async function apply(action: string) {
    setBusy(true)
    setError('')
    try {
      const expectedVersion = row.version
      done(action === 'Edit'
        ? await listings<Revision>(path, 'PUT', { expectedVersion, content })
        : await listings<Revision>(path + '/' + action, 'POST', { expectedVersion, restoreVersion: prior?.version }))
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Check Drafts before retrying.')
    } finally {
      setBusy(false)
    }
  }

  return <fieldset disabled={busy} className="grid gap-4 min-w-0 job-fields">
    <div className="card p-5 grid gap-3">
      <small>{row.platform} · {row.template} · {row.language.toUpperCase()}</small>
      <h2>{row.content.title} · v{row.version} · {row.status}</h2>
      <p>{dirty ? 'Unsaved changes. Save before switching views.' : 'Saved locally · No publication'}</p>
      <details>
        <summary>Source & attribution · {row.photoIds.length} photos</summary>
        <p>{row.author || 'Author unspecified'} · {row.license || 'License unspecified'}</p>
        <p className="break-all">{row.originalUrl} {row.modelUrl}</p>
        <p>Project {row.projectId} · Job {row.jobId || 'Manual'}</p>
        <pre className="whitespace-pre-wrap break-words">{markdown(row.facts, row.language)}</pre>
      </details>
      <label>Compare with
        <select value={compare} onChange={event => setCompare(Number(event.target.value))}>
          <option value="0">{history ? 'Select an earlier revision' : 'Loading history…'}</option>
          {history?.filter(item => item.version < row.version).map(item =>
            <option value={item.version} key={item.version}>v{item.version} · {item.action} · {item.status} · {new Date(item.createdAtUtc).toLocaleString()}</option>)}
        </select>
      </label>
      {prior && <>
        <p>v{prior.version} · {prior.language} · {prior.photoIds.length} photos · {prior.jobId || 'Manual'}</p>
        <p>{prior.photoIds.join() === row.photoIds.join() ? 'Same photo selection' : 'Photo selection changed'}</p>
        <p>{prior.author || 'Author unspecified'} · {prior.license || 'License unspecified'}</p>
        <Button disabled={dirty} onClick={() => void apply('Restore')}>Restore v{prior.version} as new draft</Button>
      </>}
      <Button disabled={dirty} onClick={regenerate}>Change inputs & regenerate</Button>
    </div>
    <div className="job-fields card p-5 grid gap-4">
      {fields.map(key => <div key={key} className="grid gap-2 min-w-0">
        <label>{labels[key][language]}
          <textarea maxLength={limit(key)} rows={key === 'description' ? 5 : 2}
            value={content[key]} onChange={e => setContent({ ...content, [key]: e.target.value })}/>
        </label>
        {prior && <p className="whitespace-pre-wrap break-words">v{prior.version} · {prior.content[key] === content[key]
          ? 'Unchanged' : prior.content[key] || 'Empty'}</p>}
        <Button disabled={!content[key]} onClick={async () => {
          try {
            await navigator.clipboard.writeText(content[key])
            setNotice('Copied ' + labels[key][language])
          } catch {
            setNotice('Clipboard unavailable. Select and copy the text manually.')
          }
        }}>Copy {labels[key][language]}</Button>
      </div>)}
      <p role="status">{notice}</p>
      <Button disabled={!dirty || !content.title.trim()} className="save" onClick={() => void apply('Edit')}>Save as new revision</Button>
    </div>
    <section className="card p-5 grid gap-3">
      <h2>Review · v{row.version}</h2>
      {missing.length > 0 && <p>Unspecified · {missing.map(key => labels[key][language]).join(', ')}</p>}
      <p>Check the description, photos and attribution. Layer height, temperatures and supports are never inferred from print time. Approval stays local.</p>
      {row.status === 'Draft' && <>
        {!content.description.trim() && <p>Add a full description and save before review.</p>}
        <Button disabled={dirty || !content.description.trim()} onClick={() => void apply('Review')}>Send to review</Button>
      </>}
      {row.status === 'InReview' && <>
        <label><input type="checkbox" checked={confirmed} disabled={dirty}
          onChange={event => setConfirmed(event.target.checked)}/> I reviewed this version and any missing information.</label>
        <Button disabled={dirty || !confirmed} className="save" onClick={() => void apply('Approve')}>Approve locally</Button>
      </>}
      {row.status === 'Approved' && <p>Approved locally. Saving changes creates a separate draft revision.</p>}
      {busy && <p role="status">Saving…</p>}
    </section>
    {error && <div role="alert">{error}
      {!history && <Button onClick={() => { setError(''); setReload(n => n + 1) }}>Retry history</Button>}
    </div>}
    <section className="card p-5 grid gap-3">
      <h2>Markdown preview</h2>
      <pre className="whitespace-pre-wrap break-words">{markdown(content, row.language)}</pre>
    </section>
  </fieldset>
}
