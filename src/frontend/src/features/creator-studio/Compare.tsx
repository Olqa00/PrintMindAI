import { useState, type ReactNode } from 'react'
import { Button } from '../../components/ui'

export function Compare({ before, children }: { before: string, children: ReactNode }) {
  const [mode, setMode] = useState('After')
  const [split, setSplit] = useState(50)
  const [zoom, setZoom] = useState(100)
  return <section className="comparison">
    <div className="flex flex-wrap gap-2">
      {['After', 'Slider', 'Side by side'].map(item =>
        <Button key={item} aria-pressed={mode === item} onClick={() => setMode(item)}>{item}</Button>)}
    </div>
    <div className="compare-scroll">
      <div className={'compare-stage ' + (mode === 'Side by side' ? 'side' : '')} style={{ width: zoom + '%' }}>
        {mode !== 'After' && <div className="compare-before" style={mode === 'Slider'
          ? { clipPath: 'inset(0 ' + (100 - split) + '% 0 0)' } : undefined}>
          <img alt="Before" src={before} /><span>Before</span>
        </div>}
        <div className="compare-after">{children}<span>After</span></div>
        {mode === 'Slider' && <i style={{ left: split + '%' }} />}
      </div>
    </div>
    {mode === 'Slider' && <label>Before / after
      <input type="range" min="0" max="100" value={split} onChange={e => setSplit(Number(e.target.value))} /></label>}
    <label>Zoom · {zoom}%<input type="range" min="100" max="300" step="25" value={zoom}
      onChange={e => setZoom(Number(e.target.value))} /></label>
  </section>
}
