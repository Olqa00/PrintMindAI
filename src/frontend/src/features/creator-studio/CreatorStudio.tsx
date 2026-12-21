import { useEffect, useState } from 'react'
import { ImageIcon, Trash2 } from 'lucide-react'
import { Publication } from '../publications/Publication'
import { Listings } from '../listings/ListingWorkspace'
import { PageHeader } from '../../components/shared/States'
import { Button, Card } from '../../components/ui'
import { library, url, type Library, type Photo } from './mediaApi'
import { ExportPanel } from './ExportPanel'
import { PhotoPanel } from './PhotoPanel'
import { Uploader } from './Uploader'
import './studio.css'

export function CreatorStudio() {
  const [busy, setBusy] = useState(false)
  const [data, setData] = useState<Library>()
  const [dirty, setDirty] = useState(false)
  const [failed, setFailed] = useState(false)
  const [failures, setFailures] = useState<string[]>([])
  const [filter, setFilter] = useState('')
  const [notice, setNotice] = useState('')
  const [query, setQuery] = useState('')
  const [selected, setSelected] = useState<Photo>()
  const [tab, setTab] = useState('Photo Library')
  const [trash, setTrash] = useState(false)
  const [version, setVersion] = useState(0)

  function refresh(message = '', errors: string[] = []) {
    setSelected(undefined)
    setFailed(false)
    setData(undefined)
    setNotice(message)
    setFailures(errors)
    setVersion(v => v + 1)
  }

  useEffect(() => {
    let current = true
    library(trash).then(value => { if (current) setData(value) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [trash, version])

  const photos = data?.images.filter(photo => (!filter || (photo.projectId ?? 'none') === filter) &&
    photo.name.toLowerCase().includes(query.trim().toLowerCase())) ?? []
  const approved = photos.flatMap(photo => photo.versions.filter(v => v.status === 'Approved').map(version => ({ photo, version })))
  return <fieldset disabled={busy} className="studio inventory">
    <PageHeader title="Creator Studio" subtitle="Local photos and publication drafts · originals stay untouched." />
    <div className="flex flex-wrap gap-2">
      {['Photo Library', 'Photo Editor', 'Listing Generator', 'Drafts', 'Publication'].map(name =>
        <Button key={name} aria-pressed={tab === name} onClick={() => {
          if (tab !== name) {
            if (dirty && !window.confirm('Discard unsaved listing changes?')) return
            setTab(name)
            setTrash(false)
            setFilter('')
            setQuery('')
            refresh()
          }
        }}>{name}</Button>)}
    </div>
    {tab === 'Photo Library' && <div className="flex flex-wrap gap-2">
      <Button aria-pressed={!trash} onClick={() => { setTrash(false); refresh() }}><ImageIcon size={17} />Library</Button>
      <Button aria-pressed={trash} onClick={() => { setTrash(true); refresh() }}><Trash2 size={17} />Trash</Button>
    </div>}
    {notice && <p role="status">{notice}</p>}
    {failures.map((error, i) => <p role="alert" key={i}>{error}</p>)}
    {failed ? <Card className="placeholder"><p role="alert">Could not load photos.</p>
      <Button onClick={() => refresh()}>Retry</Button></Card>
      : !data ? <p role="status">Loading photos…</p> : tab === 'Publication'
        ? <Publication data={data}/> : tab === 'Listing Generator' || tab === 'Drafts'
        ? <Listings dirty={dirty} onDirty={setDirty} key={tab} drafts={tab === 'Drafts'} data={data}/> : <>
        {tab === 'Photo Editor' && <p>Select a photo to edit its original.</p>}
        {tab === 'Photo Library' && !trash && <Uploader data={data} busy={busy} setBusy={setBusy} done={(message, errors) => {
          setFilter('')
          setQuery('')
          refresh(message, errors)
        }} />}
        <div className="job-fields">
          <div className="job-grid">
            <label>Filter by project<select value={filter} onChange={e => setFilter(e.target.value)}>
              <option value="">All projects</option><option value="none">Unassigned</option>
              {[...data.projects, ...data.archived].map(p => <option key={p.id} value={p.id}>{p.details.title}</option>)}
            </select></label>
            <label>Search photos<input type="search" placeholder="File name" value={query} onChange={e => setQuery(e.target.value)} /></label>
          </div>
        </div>
        {!trash && approved.length > 0 && <details className="card p-5">
          <summary>Export approved versions as ZIP · {approved.length}</summary>
          <ExportPanel entries={approved} batch />
        </details>}
        {!photos.length ? <Card className="placeholder"><ImageIcon size={36} />
          <h2>{data.images.length ? 'No matching photos' : trash ? 'Trash is empty' : 'No photos yet'}</h2></Card>
          : <div className="photo-grid">
            {photos.map(photo => <button key={photo.id} className="card" onClick={() => setSelected(photo)}>
              {!photo.purging && <img loading="lazy" src={url(photo, 'Thumbnail')} alt="" />}
              <strong>{photo.name}</strong>
              <small>{[...data.projects, ...data.archived].find(p => p.id === photo.projectId)?.details.title ?? 'Unassigned'}
                {photo.isCover && ' · ★ Cover'}{photo.purging && ' · Deletion pending'}</small>
            </button>)}
          </div>}
        {selected && <PhotoPanel editOriginal={tab === 'Photo Editor' && !selected.purging} photo={selected} data={data} close={() => setSelected(undefined)} saved={refresh} />}
      </>}
  </fieldset>
}
