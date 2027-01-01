import { useEffect, useRef } from 'react'
import { Button } from '../../components/ui'
import { paintBackground, styles, type Style } from './backgrounds'
import { url, type Photo } from './mediaApi'

function Swatch({ style, variant }: { style: Style, variant: number }) {
  const ref = useRef<HTMLCanvasElement>(null)
  useEffect(() => {
    paintBackground(ref.current!.getContext('2d')!, style, variant)
  }, [style, variant])
  return <canvas aria-hidden="true" ref={ref} width={44} height={32} className="rounded" />
}

export function BackgroundGallery({ photos, style, sourceId, variant, choose }: {
  photos: Photo[], style: Style, sourceId: string | null, variant: number,
  choose: (style: Style, variant: number, sourceId: string | null) => void
}) {
  return <section className="job-fields">
    <h3>2 · Choose a background</h3>
    <p>Local patterns and library photos. No AI generation or external transfer.</p>
    {styles.map(item => item === 'Custom' ? <div key={item}>
      <h3>Custom · Photo Library</h3>
      <p>Upload a second photo in the library first. It will be centered and cropped to fill.</p>
      <div className="grid gap-2 max-h-48 overflow-auto p-2">
        {photos.map(photo => <Button key={photo.id} aria-pressed={sourceId === photo.id}
          onClick={() => choose('Custom', 0, photo.id)}>
          <img alt="" src={url(photo, 'Thumbnail')} loading="lazy" style={{ width: 44, height: 32, objectFit: 'cover' }} />
          <span className="truncate">{photo.name}</span>
        </Button>)}
      </div>
    </div> : <div key={item}>
      <strong>{item}</strong>
      <div className="flex flex-wrap gap-2 mt-1">{[0, 1, 2].map(n =>
        <Button key={n} aria-label={item + ' ' + (n + 1)} aria-pressed={style === item && variant === n}
          onClick={() => choose(item, n, null)}><Swatch style={item} variant={n} /></Button>)}</div>
    </div>)}
  </section>
}
