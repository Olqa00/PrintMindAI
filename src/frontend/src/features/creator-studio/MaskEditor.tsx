import { useEffect, useRef, useState, type PointerEvent } from 'react'
import { Button } from '../../components/ui'
import { dab, pack, selectColor, unpack } from './mask'

export function MaskEditor({ image, initial, approve }: {
  image: HTMLImageElement, initial?: Uint8Array, approve: (mask: Uint8Array, width: number, height: number) => void
}) {
  const scale = Math.min(1, 2048 / Math.max(image.naturalWidth, image.naturalHeight))
  const width = Math.max(1, Math.round(image.naturalWidth * scale))
  const height = Math.max(1, Math.round(image.naturalHeight * scale))
  const canvas = useRef<HTMLCanvasElement>(null)
  const drag = useRef<{ id: number, x: number, y: number } | null>(null)
  const [mask, setMask] = useState(() => initial ? initial.slice() : new Uint8Array(width * height))
  const [past, setPast] = useState<Uint8Array[]>([])
  const [future, setFuture] = useState<Uint8Array[]>([])
  const [radius, setRadius] = useState(20)
  const [tolerance, setTolerance] = useState(25)
  const [tool, setTool] = useState('Brush')
  const [zoom, setZoom] = useState(1)

  useEffect(() => {
    const ctx = canvas.current!.getContext('2d')!
    ctx.clearRect(0, 0, width, height)
    ctx.drawImage(image, 0, 0, width, height)
    const frame = ctx.getImageData(0, 0, width, height)
    mask.forEach((value, i) => {
      if (!value) return
      const j = i * 4
      frame.data[j] *= .45
      frame.data[j + 1] = frame.data[j + 1] * .45 + 125
      frame.data[j + 2] = frame.data[j + 2] * .45 + 110
    })
    ctx.putImageData(frame, 0, 0)
  }, [height, image, mask, width])

  function remember() {
    setPast([...past.slice(-19), pack(mask)])
    setFuture([])
  }

  function paint(e: PointerEvent<HTMLCanvasElement>) {
    const element = e.currentTarget
    const down = e.type === 'pointerdown'
    const last = drag.current
    if (down ? last || e.button !== 0 : last?.id !== e.pointerId) return
    const rect = element.getBoundingClientRect()
    const x = Math.max(0, Math.min(width - 1, Math.floor((e.clientX - rect.left) * width / rect.width)))
    const y = Math.max(0, Math.min(height - 1, Math.floor((e.clientY - rect.top) * height / rect.height)))
    if (tool === 'Pan') {
      if (last) element.parentElement!.scrollBy(last.x - e.clientX, last.y - e.clientY)
      drag.current = { id: e.pointerId, x: e.clientX, y: e.clientY }
      if (down) element.setPointerCapture(e.pointerId)
      return
    }
    if (down) remember()
    const next = mask.slice()
    if (tool === 'Color') {
      const ctx = element.getContext('2d')!
      ctx.clearRect(0, 0, width, height)
      ctx.drawImage(image, 0, 0, width, height)
      selectColor(next, ctx.getImageData(0, 0, width, height).data, y * width + x, tolerance)
    } else {
      if (down) element.setPointerCapture(e.pointerId)
      const dx = (last?.x ?? x) - x
      const dy = (last?.y ?? y) - y
      const steps = Math.max(1, Math.ceil(Math.hypot(dx, dy) / radius))
      for (let i = 0; i <= steps; i++) {
        dab(next, width, Math.round(x + dx * i / steps), Math.round(y + dy * i / steps), radius, tool === 'Brush' ? 1 : 0)
      }
      drag.current = { id: e.pointerId, x, y }
    }
    setMask(next)
  }

  return <section className="editor">
    <div className="editor-preview">
      <div className="compare-scroll" tabIndex={0} aria-label="Mask workspace">
        <canvas aria-label="Foreground selection" ref={canvas} width={width} height={height}
          style={{ width: zoom * 100 + '%', maxWidth: 'none', maxHeight: 'none', touchAction: 'none', cursor: tool === 'Pan' ? 'grab' : 'crosshair' }}
          onPointerDown={paint} onPointerMove={paint} onLostPointerCapture={e => {
            if (drag.current?.id === e.pointerId) drag.current = null
          }} />
      </div>
      <label>Zoom · {zoom}×<input type="range" min="1" max="6" value={zoom} onChange={e => setZoom(+e.target.value)} /></label>
    </div>
    <div className="job-fields">
      <h3>1 · Protect the print</h3>
      <p>Teal marks pixels to keep. Check holes and thin edges at high zoom. Mask · {width} × {height} px.</p>
      <div className="flex flex-wrap gap-2">{['Brush', 'Erase', 'Color', 'Pan'].map(t =>
        <Button key={t} aria-pressed={tool === t} onClick={() => setTool(t)}>{t}</Button>)}</div>
      {tool === 'Color' ? <label>Select similar colors everywhere · ±{tolerance}<input type="range" min="0" max="100"
        value={tolerance} onChange={e => setTolerance(+e.target.value)} /></label> :
        <label>Brush radius · {radius} px<input type="range" min="1" max="150" value={radius} onChange={e => setRadius(+e.target.value)} /></label>}
      <div className="flex flex-wrap gap-2">
        <Button disabled={!past.length} onClick={() => {
          setFuture([...future, pack(mask)]); setMask(unpack(past.at(-1)!, mask.length)); setPast(past.slice(0, -1))
        }}>Undo</Button>
        <Button disabled={!future.length} onClick={() => {
          setPast([...past, pack(mask)]); setMask(unpack(future.at(-1)!, mask.length)); setFuture(future.slice(0, -1))
        }}>Redo</Button>
        <Button onClick={() => { remember(); setMask(mask.map(v => 1 - v)) }}>Invert</Button>
        <Button onClick={() => { remember(); setMask(new Uint8Array(mask.length)) }}>Clear</Button>
      </div>
      <Button className="save" disabled={!mask.includes(0) || !mask.includes(1)} onClick={() => approve(mask, width, height)}>Approve mask</Button>
    </div>
  </section>
}
