import { useEffect, useRef, useState } from 'react'
import { Button } from '../../components/ui'
import { centered, draw, initial, neutral } from './canvas'
import { url, type Adjustment, type Crop, type Photo, type Recipe } from './mediaApi'
import { Compare } from './Compare'
import { Presets } from './Presets'
import './editor.css'

export function Editor({ photo, start, close, saved }: {
  photo: Photo, start?: Recipe, close: () => void, saved: (message: string) => void
}) {
  const [image, setImage] = useState<HTMLImageElement>()
  const [failed, setFailed] = useState(false)
  useEffect(() => {
    const source = new Image()
    source.onload = () => setImage(source)
    source.onerror = () => setFailed(true)
    source.src = url(photo, 'Original')
    return () => { source.onload = source.onerror = null }
  }, [photo])
  if (!image) return <><p>{failed ? 'Cannot open original.' : 'Loading original…'}</p><Button onClick={close}>Back</Button></>
  return <Workspace image={image} photo={photo} start={start ?? initial(image.naturalWidth, image.naturalHeight)}
    close={close} saved={saved} />
}

function Workspace({ image, photo, start, close, saved }: {
  image: HTMLImageElement, photo: Photo, start: Recipe, close: () => void, saved: (message: string) => void
}) {
  const canvas = useRef<HTMLCanvasElement>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [locked, setLocked] = useState(true)
  const [history, setHistory] = useState({ items: [start], index: 0 })
  const recipe = history.items[history.index]
  const { adjustment, crop, height, rotation, width } = recipe
  const w = image.naturalWidth
  const h = image.naturalHeight
  const valid = [width, height, crop.width, crop.height].every(n => Number.isInteger(n) && n > 0) &&
    width <= 32768 && height <= 32768 && width * height <= w * h && crop.x >= 0 && crop.y >= 0 &&
    crop.x + crop.width <= w && crop.y + crop.height <= h

  useEffect(() => {
    if (!valid) return
    const id = requestAnimationFrame(() => {
      if (canvas.current) draw(canvas.current, image, recipe)
    })
    return () => cancelAnimationFrame(id)
  }, [image, recipe, valid])

  function update(patch: Partial<Recipe>) {
    const items = [...history.items.slice(0, history.index + 1), { ...recipe, ...patch }].slice(-150)
    setHistory({ items, index: items.length - 1 })
  }

  function applyCrop(next: Crop) {
    const turn = rotation % 180 !== 0
    update({ crop: next, width: turn ? next.height : next.width, height: turn ? next.width : next.height })
  }

  function resize(key: 'width' | 'height', value: number) {
    if (!locked) return update({ [key]: value })
    const ratio = rotation % 180 ? crop.height / crop.width : crop.width / crop.height
    if (!Number.isFinite(ratio) || ratio <= 0) return
    update(key === 'width' ? { width: value, height: Math.max(1, Math.round(value / ratio)) } :
      { width: Math.max(1, Math.round(value * ratio)), height: value })
  }

  async function save() {
    setBusy(true)
    setError('')
    try {
      const result = await fetch('/api/v1/images/' + photo.id + '/edits', {
        method: 'POST', headers: { 'Content-Type': 'application/json', 'X-PrintMind': 'media' },
        body: JSON.stringify({ recipe }), signal: AbortSignal.timeout(90000),
      })
      if (!result.ok) throw new Error()
      saved('Version saved. Open the photo to review the final render.')
    } catch {
      setError('Could not confirm save. Check the version history before retrying.')
      setBusy(false)
    }
  }

  return <fieldset disabled={busy} className="editor">
    <div className="editor-preview">
      <div className="flex flex-wrap gap-2">
        <Button onClick={close}>Back</Button>
        <Button disabled={!history.index} onClick={() => setHistory({ ...history, index: history.index - 1 })}>Undo</Button>
        <Button disabled={history.index === history.items.length - 1}
          onClick={() => setHistory({ ...history, index: history.index + 1 })}>Redo</Button>
        <Button onClick={() => update(initial(w, h))}>Reset all</Button>
      </div>
      <Compare before={image.src}><canvas ref={canvas} hidden={!valid} aria-label="Local edit preview" /></Compare>
      {!valid && <p role="alert">Keep the crop inside the original and the output within its pixel count.</p>}
      <p>Original {w} × {h} · Output {width} × {height} px</p>
      <p>Canvas preview · Review the saved PNG before approval.</p>
      {error && <p role="alert">{error}</p>}
      <Button className="save" disabled={!valid || busy} onClick={save}>{busy ? 'Rendering…' : 'Save new version'}</Button>
    </div>
    <div className="job-fields">
      <h3>Crop in original pixels</h3>
      <div className="flex gap-2 flex-wrap">
        <Button onClick={() => applyCrop(initial(w, h).crop)}>Full</Button>
        {['1:1', '4:3', '3:2', '16:9'].map(label => <Button key={label} onClick={() => {
          const [a, b] = label.split(':').map(Number)
          applyCrop(centered(w, h, a / b))
        }}>{label}</Button>)}
      </div>
      <div className="edit-numbers">
        {(['x', 'y', 'width', 'height'] as const).map(key => <label key={key}>Crop {key}
          <input type="number" min={key === 'x' || key === 'y' ? 0 : 1} value={crop[key]}
            onChange={e => applyCrop({ ...crop, [key]: Math.trunc(Number(e.target.value)) })} /></label>)}
      </div>
      <div className="flex flex-wrap gap-2">
        <Button onClick={() => update({ rotation: (rotation + 90) % 360, width: height, height: width })}>Rotate · {rotation}°</Button>
        <Button aria-pressed={recipe.flipX} onClick={() => update({ flipX: !recipe.flipX })}>Flip X</Button>
        <Button aria-pressed={recipe.flipY} onClick={() => update({ flipY: !recipe.flipY })}>Flip Y</Button>
      </div>
      <div className="edit-numbers">
        {(['width', 'height'] as const).map(key => <label key={key}>Output {key}
          <input type="number" min="1" value={recipe[key]} onChange={e => resize(key, Number(e.target.value))} /></label>)}
      </div>
      <label><input type="checkbox" checked={locked} onChange={e => setLocked(e.target.checked)} />Keep crop proportions</label>
      <h3>Adjustments</h3>
      {(Object.keys(neutral) as (keyof Adjustment)[]).map(key => <div key={key} className="edit-range">
        <label>{key} · {adjustment[key]}<input type="range" min="-100" max="100" value={adjustment[key]}
          onChange={e => update({ adjustment: { ...adjustment, [key]: Number(e.target.value) } })} /></label>
        <Button aria-label={'Reset ' + key} onClick={() => update({ adjustment: { ...adjustment, [key]: 0 } })}>Reset</Button>
      </div>)}
      <Presets group="Color" value={adjustment} apply={next => update({ adjustment: next })} />
    </div>
  </fieldset>
}
