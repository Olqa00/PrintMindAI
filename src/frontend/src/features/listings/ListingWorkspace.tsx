import { useEffect, useState } from 'react'
import { Button } from '../../components/ui'
import { url, type Library } from '../creator-studio/mediaApi'
import { DraftEditor } from './DraftEditor'
import { Generator } from './Generator'
import { listings, type Revision } from './listings'

export function Listings({ data, drafts, dirty, onDirty }: {
  data: Library, drafts: boolean, dirty: boolean, onDirty: (value: boolean) => void
}) {
  const [selected, setSelected] = useState<Revision>()
  const [rows, setRows] = useState<Revision[]>()
  const [failed, setFailed] = useState(false)
  const [refresh, setRefresh] = useState(0)
  const [regenerate, setRegenerate] = useState(false)

  useEffect(() => {
    if (!drafts) return
    let current = true
    listings<Revision[]>().then(value => { if (current) setRows(value) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [drafts, refresh])

  function done(row: Revision) {
    setSelected(row)
    setRegenerate(false)
    setRows(old => [row, ...(old ?? []).filter(r => r.draftId !== row.draftId)])
  }

  if (drafts && !selected) {
    if (failed) return <p role="alert">Could not load drafts.
      <Button onClick={() => { setFailed(false); setRefresh(n => n + 1) }}>Retry</Button></p>
    if (!rows) return <p role="status">Loading drafts…</p>
    if (!rows.length) return <p>No drafts yet. Start in Listing Generator.</p>
    return <div className="photo-grid">{rows.map(row => <button className="card" key={row.draftId} onClick={() => setSelected(row)}>
      <small>{row.platform} · {row.language.toUpperCase()} · {row.template}</small>
      <strong>{row.content.title}</strong>
      <small>v{row.version} · {row.status} · {new Date(row.createdAtUtc).toLocaleString()}</small>
    </button>)}</div>
  }
  return <div className="grid gap-5 lg:grid-cols-2 items-start">
    {selected && !regenerate ? <aside className="card p-5 grid gap-4 min-w-0">
      <h2>Source photos</h2>
      {selected.photoIds.map(id => {
        const photo = data.images.find(p => p.id === id && p.projectId === selected.projectId && !p.purging)
        return photo ? <img key={id} src={url(photo, 'Thumbnail')} alt={photo.name} className="w-full max-h-60 object-contain"/>
          : <p key={id}>Unavailable photo. Regenerate with active project photos.</p>
      })}
      <Button onClick={() => {
        if (!dirty || window.confirm('Discard unsaved listing changes?')) setSelected(undefined)
      }}>{drafts ? 'Back to drafts' : 'Start another listing'}</Button>
    </aside> : <Generator data={data} initial={selected} done={done}/>}
    {selected && !regenerate ? <DraftEditor onDirty={onDirty} key={selected.draftId + ':' + selected.version} row={selected}
      done={done} regenerate={() => setRegenerate(true)}/> :
      <aside className="card p-5 grid gap-3">
        <h2>{regenerate ? 'Create a new revision' : 'Your draft will appear here'}</h2>
        <p>Choose photos and supply known facts. Review missing details before approval.</p>
        {regenerate && <Button onClick={() => setRegenerate(false)}>Cancel regeneration</Button>}
      </aside>}
  </div>
}
