import { useEffect, useState } from 'react'
import { Button, Card } from '../../components/ui'
import { versionUrl, type Library } from '../creator-studio/mediaApi'
import { fields, labels, listings, type Revision } from '../listings/listings'
import { PhotoOrder } from './PhotoOrder'
import { PackagePanel } from './PackagePanel'
import { checks, type Choice } from './publicationApi'

export function Publication({ data }: { data: Library }) {
  const [rows, setRows] = useState<Revision[]>()
  const [id, setId] = useState('')
  const [failed, setFailed] = useState(false)
  const [attempt, setAttempt] = useState(0)
  useEffect(() => {
    let current = true
    listings<Revision[]>().then(items => { if (current) setRows(items) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [attempt])
  if (failed) return <p role="alert">Cannot load listings.
    <Button onClick={() => { setFailed(false); setAttempt(n => n + 1) }}>Retry</Button></p>
  if (!rows) return <p role="status">Loading publications…</p>
  if (!rows.length) return <Card className="placeholder"><h2>No publications yet</h2>
    <p>Create a listing in Listing Generator first.</p></Card>
  const row = rows.find(item => item.draftId === id) ?? rows[0]
  return <section className="job-fields">
    <div className="flex items-end gap-3 flex-wrap">
      <label className="grow">Publication review
        <select value={row.draftId} onChange={event => setId(event.target.value)}>
          {rows.map(item => <option key={item.draftId} value={item.draftId}>
            {item.content.title} · {item.language.toUpperCase()} · v{item.version} · {item.status} · {item.draftId.slice(0, 6)}
          </option>)}
        </select>
      </label>
      <Button onClick={() => { setRows(undefined); setAttempt(n => n + 1) }}>Refresh listings</Button>
    </div>
    <Review key={row.draftId} row={row} data={data}/>
  </section>
}

function Review({ row, data }: { row: Revision, data: Library }) {
  const available = row.photoIds.flatMap(id => data.images.filter(p =>
    p.id === id && p.projectId === row.projectId && !p.purging && !p.trashedAtUtc))
  const [photos, setPhotos] = useState<Choice[]>(() => available.flatMap(photo => {
    const original = photo.versions.find(v => v.kind === 'Original')
    return original ? [{ id: photo.id, versionId: original.id }] : []
  }))
  const { blocks, warnings } = checks(row, data, photos)
  const language = row.language === 'pl' ? 1 : 0
  return <div className="grid gap-5 lg:grid-cols-2 items-start">
    <article className="card p-5 grid gap-4 min-w-0 break-words">
      <small>{row.platform} · {row.template} · {row.status}</small>
      <h2>{row.content.title}</h2>
      {photos.map((item, index) => {
        const photo = available.find(p => p.id === item.id)!
        return <figure key={item.id}>
          <img className="w-full max-h-80 object-contain rounded-lg" src={versionUrl(photo, item.versionId)} alt={photo.name}/>
          <figcaption>{index === 0 ? 'Cover' : 'Photo ' + (index + 1)} · {photo.name}</figcaption>
        </figure>
      })}
      {fields.filter(key => key !== 'title' && row.content[key].trim()).map(key => <section key={key}>
        <strong>{labels[key][language]}</strong>
        <p className="whitespace-pre-wrap">{row.content[key]}</p>
      </section>)}
      <section>
        <strong>Attribution</strong>
        <p>{row.author || 'Author unspecified'} · {row.license || 'License unspecified'}</p>
        <p className="break-all">{row.originalUrl}</p><p className="break-all">{row.modelUrl}</p>
      </section>
    </article>
    <div className="grid gap-4 min-w-0">
      <Card className="p-5 grid gap-2">
        <h2>{blocks.length ? 'Draft only' : 'Ready for local export'}</h2>
        {blocks.map(message => <p key={message}>Required · {message}</p>)}
        {warnings.map(message => <p key={message}>Check · {message}</p>)}
        {row.photoIds.length !== available.length && <p>Unavailable photos have been excluded.</p>}
        <small>Verify rights and platform requirements yourself. Downloads stay local.</small>
      </Card>
      <PhotoOrder available={available} photos={photos} change={setPhotos}/>
      <PackagePanel row={row} photos={photos} ready={!blocks.length} active={data.projects.some(p => p.id === row.projectId)}/>
    </div>
  </div>
}
