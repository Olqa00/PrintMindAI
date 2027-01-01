import { useEffect, useRef, useState } from 'react'
import { Button } from '../../components/ui'
import { BackgroundGallery } from './BackgroundGallery'
import { paintBackground, type Selection, type Style } from './backgrounds'
import { encodeMask, unpack } from './mask'
import { MaskEditor } from './MaskEditor'
import { change, url, versionUrl, type Photo, type Version } from './mediaApi'

export function BackgroundEditor({ photo, photos, start, close, saved, setBusy }: {
  photo: Photo, photos: Photo[], start?: Version, close: () => void, saved: (message: string) => void,
  setBusy: (busy: boolean) => void
}) {
  const [image, setImage] = useState<HTMLImageElement>()
  const [error, setError] = useState('')
  const [mask, setMask] = useState<Uint8Array>()
  const [approved, setApproved] = useState<Selection>()
  const [style, setStyle] = useState<Style>(start?.background?.style ?? 'Studio')
  const [variant, setVariant] = useState(start?.background?.variant ?? 0)
  const [sourceId, setSourceId] = useState(start?.background?.sourceId ?? null)
  const [ready, setReady] = useState(false)
  const [saving, setSaving] = useState(false)
  const preview = useRef<HTMLCanvasElement>(null)
  const source = photos.find(p => p.id === sourceId)

  useEffect(() => {
    const controller = new AbortController()
    async function load() {
      const original = new Image()
      original.src = url(photo, 'Original')
      await original.decode()
      if (start?.background) {
        const response = await fetch(versionUrl(photo, start.id) + '/mask', { signal: controller.signal })
        if (!response.ok) throw new Error()
        const bytes = new Uint8Array(await response.arrayBuffer())
        setMask(unpack(bytes, start.background.maskWidth * start.background.maskHeight))
      }
      if (!controller.signal.aborted) setImage(original)
    }
    load().catch(() => { if (!controller.signal.aborted) setError('Cannot open this photo or its saved mask.') })
    return () => controller.abort()
  }, [photo, start])

  useEffect(() => {
    if (!approved || !image) return
    let cancelled = false
    async function render(selection: Selection, original: HTMLImageElement) {
      let custom: HTMLImageElement | undefined
      if (style === 'Custom') {
        if (!source) throw new Error()
        custom = new Image()
        custom.src = url(source, 'Original')
        await custom.decode()
      }
      if (cancelled) return
      const { width, height, mask } = selection
      const ctx = preview.current!.getContext('2d')!
      ctx.clearRect(0, 0, width, height)
      ctx.drawImage(original, 0, 0, width, height)
      const print = ctx.getImageData(0, 0, width, height)
      paintBackground(ctx, style, variant, custom)
      const frame = ctx.getImageData(0, 0, width, height)
      const pixels = new Uint32Array(frame.data.buffer)
      const foreground = new Uint32Array(print.data.buffer)
      mask.forEach((v, i) => { if (v) pixels[i] = foreground[i] })
      ctx.putImageData(frame, 0, 0)
      setReady(true)
    }
    render(approved, image).catch(() => { if (!cancelled) setError('Background unavailable. Choose another source.') })
    return () => { cancelled = true }
  }, [approved, image, source, style, variant])

  async function save() {
    if (!approved || !ready || saving) return
    setBusy(true)
    setSaving(true)
    setError('')
    try {
      await change('/' + photo.id + '/backgrounds', { ...approved, approved: true, mask: encodeMask(approved.mask), sourceId, style, variant })
      saved('Composition saved. Open the photo to review the final PNG before export.')
    } catch (reason) {
      setError(reason instanceof Error && reason.name === 'Error' ? reason.message : 'Save unconfirmed. Check versions before retrying.')
    } finally {
      setBusy(false)
      setSaving(false)
    }
  }

  return <>
    <Button onClick={close}>Back to photo</Button>
    {error && <p role="alert">{error}</p>}
    {!image ? !error && <p role="status">Opening original…</p> : !approved ?
      <MaskEditor image={image} initial={mask} approve={(mask, width, height) => {
        setError(''); setReady(false); setApproved({ mask, width, height })
      }} /> :
      <section className="editor">
        <div className="editor-preview">
          <canvas hidden={!ready} ref={preview} width={approved.width} height={approved.height} aria-label="Local preview" />
          {!ready && !error && <p role="status">Preparing preview…</p>}
          <p>Preview · {style === 'Custom' ? source?.name : style + ' ' + (variant + 1)}. Verify edges on the full-size PNG after saving.</p>
          <div className="flex flex-wrap gap-2">
            <Button onClick={() => { setError(''); setMask(approved.mask); setApproved(undefined) }}>Refine mask</Button>
            <Button className="save" disabled={!ready || saving} onClick={save}>{saving ? 'Saving…' : 'Save for review'}</Button>
          </div>
        </div>
        <BackgroundGallery photos={photos.filter(p => p.id !== photo.id && !p.trashedAtUtc && !p.purging)}
          style={style} sourceId={sourceId} variant={variant} choose={(next, n, id) => {
            if (next === style && variant === n && sourceId === id) return
            setReady(false); setError(''); setStyle(next); setSourceId(id); setVariant(n)
          }} />
      </section>}
  </>
}
