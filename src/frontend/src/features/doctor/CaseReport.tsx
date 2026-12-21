import { useState } from 'react'
import { Button, Card } from '../../components/ui'
import { url, type Photo } from '../creator-studio/mediaApi'
import { categories, doctor, numbers, texts, type CaseRow } from './doctorApi'

function Snapshot({ row, images }: { row: CaseRow, images: Photo[] }) {
  const { input, report } = row
  const pl = input.language === 'pl'
  const fields: Record<string, string> = { ...numbers, ...texts, supports: 'Supports' }
  return <div className="grid gap-3 break-words min-w-0">
    <strong>{report.method} · {categories[input.category]}</strong>
    <p>{row.status} · v{row.version} · {new Date(row.createdAtUtc).toLocaleString()}</p>
    <p>{report.uncertainty}</p>
    <h3>{pl ? 'Zgłoszone objawy' : 'Reported symptoms'}</h3>
    <p className="whitespace-pre-wrap">{report.observation}</p>
    <div className="flex flex-wrap gap-2">
      {input.photoIds.map(id => {
        const photo = images.find(p => p.id === id && !p.purging)
        return photo ? <a key={id} href={url(photo, 'Original')} target="_blank" rel="noreferrer">
          <img className="rounded-lg w-24 h-24 object-contain" src={url(photo, 'Thumbnail')} alt={photo.name}/>
        </a> : <p key={id}>Photo unavailable</p>
      })}
    </div>
    <details>
      <summary>Reported settings · {input.photoAssessment}</summary>
      <p>Print job · {input.jobId ?? 'Independent'}</p>
      {Object.entries(fields).map(([key, label]) => <p key={key}>{label} · {String(input.settings[key] ?? 'Unknown')}</p>)}
    </details>
    <h3>{pl ? 'Możliwe przyczyny' : 'Possible causes'}</h3>
    {report.hypotheses.length ? report.hypotheses.map(item => <p key={item}>{item}</p>) :
      <p>{pl ? 'Nie wskazano przyczyny.' : 'No cause suggested.'}</p>}
    <p>{report.evidence}</p>
    {report.source && <a className="underline" href={report.source} target="_blank" rel="noreferrer">
      {pl ? 'Dokumentacja' : 'Source'} · {new URL(report.source).hostname}</a>}
    {!!report.missing.length && <p>{pl ? 'Brakujące dane' : 'Missing information'} · {report.missing.join(', ')}</p>}
    <h3>{pl ? 'Co sprawdzić' : 'Checks'}</h3>
    <ul className="list-disc pl-5">{report.checks.map(item => <li key={item}>{item}</li>)}</ul>
    <h3>{pl ? 'Kolejna próba' : 'Next attempt'}</h3>
    <p>{report.nextAttempt}</p>
    {row.changes && <p>Changes · {row.changes}</p>}
    {row.outcome && <p>Outcome · {row.outcome}</p>}
    {row.feedback && <p>Feedback · {row.feedback}</p>}
  </div>
}

export function CaseReport({ rows, images, edit, saved }: {
  rows: CaseRow[], images: Photo[], edit: () => void, saved: (row: CaseRow) => void
}) {
  const row = rows[0]
  const [status, setStatus] = useState('Investigating')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  return <div className="grid gap-5 lg:grid-cols-2 items-start job-fields">
    <Card className="p-5 min-w-0 grid gap-4">
      <Snapshot row={row} images={images}/>
      <Button disabled={busy} onClick={edit}>Edit context & reanalyze</Button>
    </Card>
    <div className="grid gap-4 min-w-0">
      <form className="card p-5" onSubmit={async event => {
        event.preventDefault()
        const form = new FormData(event.currentTarget)
        const value = (key: string) => String(form.get(key) ?? '').trim() || null
        setBusy(true)
        setError('')
        try {
          saved(await doctor<CaseRow>('/' + row.caseId + '/attempts', {
            expectedVersion: row.version, status, changes: value('changes'), outcome: value('outcome'), feedback: value('feedback'),
          }))
        } catch (e) {
          setError(e instanceof Error ? e.message : 'Check case history before retrying.')
        } finally {
          setBusy(false)
        }
      }}>
        <fieldset disabled={busy}>
          <h2>Record progress</h2>
          <label>Status<select value={status} onChange={event => setStatus(event.target.value)}>
            {['Investigating', 'Retesting', 'Resolved', 'Unresolved'].map(item => <option key={item}>{item}</option>)}
          </select></label>
          <small>Enter at least one note. Retests require changes. Conclusions require an outcome.</small>
          <label>Changes<textarea name="changes" rows={3} maxLength={2000} required={status === 'Retesting'}/></label>
          <label>Outcome<textarea name="outcome" rows={3} maxLength={2000} required={['Resolved', 'Unresolved'].includes(status)}/></label>
          <label>Feedback<textarea name="feedback" rows={2} maxLength={2000}/></label>
          {error && <p role="alert">{error}</p>}
          <Button type="submit" className="save">{busy ? 'Saving…' : 'Save update'}</Button>
        </fieldset>
      </form>
      <Card className="p-5 grid gap-3 min-w-0">
        <h2>Earlier revisions · {rows.length - 1}</h2>
        {rows.length === 1 && <p>No previous attempts.</p>}
        {rows.slice(1).map(item => <details key={item.version}>
          <summary>v{item.version} · {item.action} · {item.status} · {new Date(item.createdAtUtc).toLocaleString()}</summary>
          <Snapshot row={item} images={images}/>
        </details>)}
      </Card>
    </div>
  </div>
}
