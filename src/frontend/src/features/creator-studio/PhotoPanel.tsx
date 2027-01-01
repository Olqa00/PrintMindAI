import { useEffect, useRef, useState } from 'react'
import { X } from 'lucide-react'
import { Button } from '../../components/ui'
import { BackgroundEditor } from './BackgroundEditor'
import { Editor } from './Editor'
import type { Version } from './mediaApi'
import { Assignments } from './Assignments'
import { Versions } from './Versions'
import { change, url, type Library, type Links, type Photo, type Recipe } from './mediaApi'

export function PhotoPanel({ editOriginal, photo, data, close, saved }: {
  editOriginal?: boolean, photo: Photo, data: Library, close: () => void, saved: (message: string) => void
}) {
  const [background, setBackground] = useState<Version | 'new'>()
  const [busy, setBusy] = useState(false)
  const [confirm, setConfirm] = useState(false)
  const dialog = useRef<HTMLDialogElement>(null)
  const [editing, setEditing] = useState<Recipe | 'original' | undefined>(editOriginal ? 'original' : undefined)
  const [error, setError] = useState('')
  const [links, setLinks] = useState<Links>({ projectId: photo.projectId, jobId: photo.jobId })
  const [original, setOriginal] = useState(false)
  const [unavailable, setUnavailable] = useState(false)
  const trash = !!photo.trashedAtUtc

  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    return () => element.close()
  }, [])

  async function run(action: string, message: string, body?: Links) {
    if (busy) return
    setBusy(true)
    setError('')
    try {
      await change('/' + photo.id + action, body, action === '?confirmed=true')
      saved(message)
    } catch (reason) {
      setError(reason instanceof Error && reason.name === 'Error' ? reason.message : 'Change unconfirmed. Refresh the library.')
      setBusy(false)
    }
  }

  return <dialog className="photo-panel" ref={dialog} aria-labelledby="photo-title"
    onCancel={e => { e.preventDefault(); if (!busy) close() }}>
    <fieldset disabled={busy} className="job-fields">
      <div className="flex items-center justify-between gap-3">
        <h2 id="photo-title">{photo.name}</h2><Button aria-label="Close preview" onClick={close}><X size={20} /></Button>
      </div>
      {background ? <BackgroundEditor photo={photo} photos={data.images} start={background === 'new' ? undefined : background}
        close={() => setBackground(undefined)} saved={saved} setBusy={setBusy} /> :
      editing ? <Editor photo={photo} start={editing === 'original' ? undefined : editing} close={() => setEditing(undefined)} saved={saved} /> : <>
      {!photo.purging && <>
        {unavailable ? <p role="alert">Preview unavailable. Check your local storage.</p> :
          <img alt={photo.name} src={url(photo, original ? 'Original' : 'Thumbnail')} onError={() => setUnavailable(true)} />}
        <div className="flex gap-2 flex-wrap items-center">
          <Button aria-pressed={original} onClick={() => { setOriginal(!original); setUnavailable(false) }}>
            {original ? 'Show thumbnail' : 'View original'}
          </Button>
          <a href={url(photo, 'Original') + '?download=true'} download={photo.name}>Download original</a>
        </div>
        <p>Originals may include private EXIF and location data.</p>
        <h3>Versions</h3>
        {photo.versions.filter(v => v.kind !== 'Edited').map(v => <p key={v.id}><strong>{v.kind}</strong> · {v.mediaType} · {v.width} × {v.height} px ·
          {' '}{(v.bytes / 1024).toFixed(1)} KiB · {new Date(v.createdAtUtc).toLocaleString()}</p>)}
        <Versions photo={photo} edit={setEditing} reopen={setBackground} run={run} />
      </>}
      {!trash && <>
        <Button className="save" onClick={() => setEditing('original')}>Edit original</Button>
        <Button onClick={() => setBackground('new')}>Replace background</Button>
        <Assignments data={data} links={links} update={setLinks} />
        <div className="flex flex-wrap gap-2">
          <Button className="save" onClick={() => run('/assign', 'Assignment saved.', links)}>Save assignment</Button>
          {photo.projectId && (!photo.isCover || photo.coverVersionId) && photo.projectId === links.projectId &&
            <Button onClick={() => run('/cover', 'Project cover updated.')}>Use original as cover</Button>}
          {photo.isCover && <strong>★ Project cover</strong>}
        </div>
      </>}
      {photo.purging && <p role="alert">Permanent deletion was interrupted. Retry to finish cleanup.</p>}
      {trash && !photo.purging && <Button className="save" onClick={() => run('/restore', 'Photo restored.')}>Restore</Button>}
      {!confirm ? <Button className="danger" onClick={() => setConfirm(true)}>
        {trash ? 'Delete permanently' : 'Move to trash'}
      </Button> : <div className="grid gap-3">
        <p>{trash ? 'Permanently delete the original and all versions? This cannot be undone.' :
          'Move this photo and all versions to trash? You can restore them later.'}</p>
        <div className="flex gap-2 flex-wrap">
          <Button onClick={() => setConfirm(false)}>Cancel</Button>
          <Button className="danger" onClick={() => trash
            ? run('?confirmed=true', 'Photo permanently deleted.') : run('/trash', 'Photo moved to trash.')}>
            {trash ? 'Confirm permanent deletion' : 'Confirm move'}
          </Button>
        </div>
      </div>}
      {error && <p role="alert">{error}</p>}
      </>}
    </fieldset>
  </dialog>
}
