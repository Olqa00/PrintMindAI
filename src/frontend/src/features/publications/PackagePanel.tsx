import { useState, useEffect } from 'react'
import { Button, Card } from '../../components/ui'
import { listings, type Revision } from '../listings/listings'
import { download, type Choice, type HistoryItem } from './publicationApi'

const outputs = { zip: 'ZIP · Documents and images', md: 'Markdown', txt: 'Plain text',
  json: 'JSON manifest', tags: 'Tags only', attribution: 'Attribution only' }

export function PackagePanel({ row, photos, ready, active }: {
  row: Revision, photos: Choice[], ready: boolean, active: boolean
}) {
  const [format, setFormat] = useState('jpeg')
  const [quality, setQuality] = useState('90')
  const [edge, setEdge] = useState('')
  const [output, setOutput] = useState('zip')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [history, setHistory] = useState<HistoryItem[]>()
  const [failed, setFailed] = useState(false)
  const [refresh, setRefresh] = useState(0)

  useEffect(() => {
    let current = true
    listings<HistoryItem[]>('/' + row.draftId + '/exports').then(rows => {
      if (current) {
        setHistory(rows)
        setFailed(false)
      }
    }).catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [row.draftId, refresh])

  async function save(draft: boolean) {
    setBusy(true)
    setError('')
    setNotice('')
    try {
      await download(row.draftId, { draft, version: row.version, photos, format, output,
        quality: format === 'png' ? 100 : Number(quality), maxEdge: edge ? Number(edge) : null })
      setNotice((draft ? 'DRAFT' : 'APPROVED') + ' · Download requested. Nothing was published.')
    } catch (e) {
      setError(e instanceof Error && e.name === 'Error' ? e.message : 'Download interrupted. Check history before retrying.')
    } finally {
      setRefresh(n => n + 1)
      setBusy(false)
    }
  }

  return <>
    <Card className="p-5">
      <fieldset disabled={busy || !active}>
        <h2>Download</h2>
        <label>Output<select value={output} onChange={event => setOutput(event.target.value)}>
          {Object.entries(outputs).map(([key, text]) => <option key={key} value={key}>{text}</option>)}
        </select></label>
        <label>Image format<select value={format} onChange={event => setFormat(event.target.value)}>
          <option value="jpeg">JPEG · white background</option>
          <option value="png">PNG · lossless</option>
          <option value="webp">WebP</option>
        </select></label>
        {format !== 'png' && <label>Quality · {quality}<input type="range" min="1" max="100" value={quality}
          onChange={event => setQuality(event.target.value)}/></label>}
        <label>Maximum edge in pixels<input type="number" min="1" max="32768" placeholder="Original size"
          value={edge} onChange={event => setEdge(event.target.value)}/></label>
        <small>Only ZIP contains photos. Maximum archive size is 256 MiB.</small>
        <fieldset disabled={!!edge && (!Number.isInteger(Number(edge)) || Number(edge) < 1 || Number(edge) > 32768)}>
          <Button onClick={() => void save(true)}>Download DRAFT</Button>
          <Button className="save" disabled={!ready} onClick={() => void save(false)}>Download APPROVED</Button>
        </fieldset>
      </fieldset>
      {error && <p role="alert">{error}</p>}
      <p role="status">{busy ? 'Preparing download…' : notice}</p>
    </Card>
    <Card className="p-5 grid gap-3">
      <h2>Export history</h2>
      <small>Prepared files only. Archives are generated on demand.</small>
      {failed ? <p role="alert">History unavailable. <Button onClick={() => setRefresh(n => n + 1)}>Retry</Button></p>
        : !history ? <p>Loading history…</p> : !history.length ? <p>No exports yet.</p> :
          history.map(({ id, selection: s, createdAtUtc }) => <details key={id}>
            <summary>{new Date(createdAtUtc).toLocaleString()} · v{s.version} · {s.draft ? 'DRAFT' : 'APPROVED'} · {s.output.toUpperCase()}</summary>
            {s.version !== row.version && <p>Listing changed since export.</p>}
            <p>{s.format.toUpperCase()} · {s.format === 'png' ? 'Lossless' : 'Quality ' + s.quality} · {s.maxEdge ? s.maxEdge + ' px' : 'Original size'}</p>
            {s.photos.map((p, index) => <p className="break-all" key={p.id}>{index === 0 ? 'Cover' : index + 1} · {p.id} · Version {p.versionId}</p>)}
          </details>)}
    </Card>
  </>
}
