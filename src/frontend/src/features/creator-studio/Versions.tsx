import { useState } from 'react'
import { Button } from '../../components/ui'
import { Compare } from './Compare'
import { ExportPanel } from './ExportPanel'
import { url, versionUrl, type Photo, type Recipe } from './mediaApi'

export function Versions({ photo, edit, reopen, run }: {
  reopen: (version: Photo['versions'][number]) => void,
  photo: Photo, edit: (recipe: Recipe) => void, run: (path: string, message: string) => void
}) {
  const versions = photo.versions.filter(v => v.kind === 'Edited')
  const [id, setId] = useState(versions[0]?.id)
  const [loaded, setLoaded] = useState('')
  const [failed, setFailed] = useState('')
  const version = versions.find(v => v.id === id)
  if (!version) return null
  return <section className="job-fields">
    <label>Saved edits<select value={id} onChange={e => { setId(e.target.value); setFailed('') }}>
      {versions.map(v => <option key={v.id} value={v.id}>
        {v.status} · {v.background && v.background.style + ' · '}{new Date(v.createdAtUtc).toLocaleString()} · #{v.id.slice(0, 8)}
      </option>)}
    </select></label>
    <Compare before={url(photo, 'Original')}>
      <img key={id} src={versionUrl(photo, id)} alt="Final PNG" onLoad={() => setLoaded(id)} onError={() => setFailed(id)} />
    </Compare>
    {failed === id && <p role="alert">Cannot display this render.</p>}
    <p>{version.width} × {version.height} px · {version.status} · PNG</p>
    {version.background && <p>
      {version.background.sourceId ? 'Library photo · #' + version.background.sourceId.slice(0, 8) :
        'Local pattern · ' + version.background.style + ' ' + (version.background.variant + 1)}
      {' · '}Mask {version.background.maskWidth} × {version.background.maskHeight} px.
      Check edges, gaps and thin parts. Reject if print details changed.
    </p>}
    {!photo.trashedAtUtc && <>
      {version.background && <Button onClick={() => reopen(version)}>Reopen mask and background</Button>}
      {version.recipe && <Button onClick={() => edit(version.recipe!)}>Reopen settings on original</Button>}
      {version.status === 'Pending' && <div className="flex flex-wrap gap-2">
        <Button className="save" disabled={loaded !== id || failed === id}
          onClick={() => run('/versions/' + id + '/approve', 'Version approved.')}>Approve final render</Button>
        <Button onClick={() => run('/versions/' + id + '/reject', 'Version rejected.')}>Reject version</Button>
      </div>}
      {version.status === 'Approved' && <>
        {photo.projectId && <Button disabled={photo.isCover && photo.coverVersionId === id}
          onClick={() => run('/cover?versionId=' + id, 'Edited cover selected.')}>Use edit as project cover</Button>}
        <ExportPanel entries={[{ photo, version }]} />
      </>}
    </>}
  </section>
}
