import { useRef } from 'react'
import { Button, Card } from '../../components/ui'
import { type Photo } from '../creator-studio/mediaApi'
import { reorder, type Choice } from './publicationApi'

export function PhotoOrder({ available, photos, change }: {
  available: Photo[], photos: Choice[], change: (next: Choice[]) => void
}) {
  const dragged = useRef(-1)
  return <Card className="p-5 grid gap-3">
    <h2>Images · {photos.length} selected</h2>
    <small>First image is the cover. Drag to reorder or use the buttons. Original versions are selected by default.</small>
    {photos.map((item, index) => {
      const photo = available.find(p => p.id === item.id)!
      return <div key={item.id} className="grid gap-2 min-w-0 border rounded-xl p-3" draggable
        onDragStart={e => {
          dragged.current = index
          e.dataTransfer.setData('text/plain', String(index))
        }}
        onDragEnd={() => { dragged.current = -1 }}
        onDragOver={e => e.preventDefault()}
        onDrop={e => {
          e.preventDefault()
          change(reorder(photos, dragged.current, index))
          dragged.current = -1
        }}>
        <label><span className="truncate">{index === 0 ? 'Cover' : index + 1} · {photo.name}</span>
          <select value={item.versionId} onChange={e => change(photos.map(p =>
            p.id === item.id ? { ...p, versionId: e.target.value } : p))}>
            {photo.versions.filter(v => v.kind === 'Original' || v.status === 'Approved').map(v =>
              <option key={v.id} value={v.id}>{v.kind === 'Original' ? 'Original' : 'Approved edit · ' + v.id.slice(0, 8)}
                {' · '}{v.width} × {v.height}</option>)}
          </select>
        </label>
        <div className="flex flex-wrap gap-2">
          {index > 0 && <Button onClick={() => change(reorder(photos, index, 0))}>Make cover</Button>}
          <Button disabled={index === 0} onClick={() => change(reorder(photos, index, index - 1))}>Up</Button>
          <Button disabled={index === photos.length - 1} onClick={() => change(reorder(photos, index, index + 1))}>Down</Button>
          <Button onClick={() => change(photos.filter(p => p.id !== item.id))}>Remove</Button>
        </div>
      </div>
    })}
    {available.filter(p => !photos.some(item => item.id === p.id)).map(photo => {
      const original = photo.versions.find(v => v.kind === 'Original')
      return original && <Button key={photo.id} onClick={() => change([...photos, { id: photo.id, versionId: original.id }])}>
        Add {photo.name}</Button>
    })}
  </Card>
}
