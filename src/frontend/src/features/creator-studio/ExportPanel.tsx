import { useState } from 'react'
import { Button } from '../../components/ui'
import { Presets } from './Presets'
import type { Photo, Version } from './mediaApi'

type Settings = { format: string, quality: number, maxEdge: number | null }
type Entry = { photo: Photo, version: Version }

export function ExportPanel({ entries, batch = false }: { entries: Entry[], batch?: boolean }) {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [options, setOptions] = useState<Settings>({ format: 'png', quality: 90, maxEdge: null })
  const [selected, setSelected] = useState<string[]>([])
  const chosen = batch ? entries.filter(e => selected.includes(e.version.id)) : entries
  async function download() {
    setBusy(true)
    setError('')
    try {
      const items = chosen.map(({ photo, version }) => ({ id: photo.id, versionId: version.id }))
      const response = await fetch('/api/v1/images/export', {
        method: 'POST', headers: { 'Content-Type': 'application/json', 'X-PrintMind': 'media' },
        body: JSON.stringify({ items, options, zip: batch }), signal: AbortSignal.timeout(180000),
      })
      if (!response.ok) throw new Error()
      const anchor = document.createElement('a')
      anchor.href = URL.createObjectURL(await response.blob())
      anchor.download = batch ? 'PrintMind.zip' : 'PrintMind-' + chosen[0].version.id.slice(0, 8) + '.' + options.format
      anchor.click()
      setTimeout(() => URL.revokeObjectURL(anchor.href), 60000)
    } catch {
      setError('Export failed. Check approval, size and settings or try fewer photos.')
    } finally {
      setBusy(false)
    }
  }
  return <fieldset disabled={busy} className="job-fields">
    {batch && <div className="export-list">
      <p>Choose up to 10 approved versions · 256 MiB total</p>
      {entries.map(({ photo, version }) => <label key={version.id}>
        <input type="checkbox" checked={selected.includes(version.id)}
          disabled={selected.length >= 10 && !selected.includes(version.id)}
          onChange={event => setSelected(event.target.checked ? [...selected, version.id] : selected.filter(id => id !== version.id))} />
        {photo.name} · {version.width} × {version.height} · #{version.id.slice(0, 8)}
      </label>)}
    </div>}
    <div className="job-grid">
      <label>Format<select value={options.format} onChange={e => setOptions({ ...options, format: e.target.value })}>
        <option value="png">PNG</option><option value="jpeg">JPEG</option><option value="webp">WebP</option>
      </select></label>
      {options.format !== 'png' && <label>Quality · {options.quality}
        <input type="range" min="1" max="100" value={options.quality}
          onChange={e => setOptions({ ...options, quality: Number(e.target.value) })} /></label>}
      <label>Maximum edge (px)<input type="number" min="1" max="32768" placeholder="Keep size"
        value={options.maxEdge ?? ''} onChange={e => setOptions({ ...options, maxEdge: e.target.value ? Number(e.target.value) : null })} /></label>
    </div>
    {options.format === 'jpeg' && <p>JPEG replaces transparent areas with white.</p>}
    <Presets group="Export" value={options} apply={setOptions} />
    <Button className="save" disabled={busy || !chosen.length ||
      (options.maxEdge != null && (!Number.isInteger(options.maxEdge) || options.maxEdge < 1 || options.maxEdge > 32768))}
      onClick={download}>{busy ? 'Exporting…' : batch ? 'Download ZIP' : 'Export approved photo'}</Button>
    {error && <p role="alert">{error}</p>}
  </fieldset>
}
