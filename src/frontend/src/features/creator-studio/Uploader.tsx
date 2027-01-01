import { useState } from 'react'
import { Upload } from 'lucide-react'
import { Button, Card } from '../../components/ui'
import { Assignments } from './Assignments'
import { upload, type Library, type Links } from './mediaApi'

export function Uploader({ data, done, busy, setBusy }: {
  data: Library, done: (message: string, failures: string[]) => void, busy: boolean, setBusy: (value: boolean) => void
}) {
  const { maxBytes, maxFiles, maxPixels } = data.limits
  const [error, setError] = useState('')
  const [files, setFiles] = useState<File[]>([])
  const [links, setLinks] = useState<Links>({ projectId: null, jobId: null })
  const [progress, setProgress] = useState('')

  function select(selection: FileList | null) {
    if (busy || !selection?.length) return
    const list = Array.from(selection)
    setFiles([])
    if (list.length > maxFiles) return setError('Select at most ' + maxFiles + ' images.')
    if (list.some(f => f.size > maxBytes || !f.size)) return setError('Check file sizes. Empty files are not allowed.')
    if (list.some(f => !['image/jpeg', 'image/png', 'image/webp'].includes(f.type))) return setError('Choose JPEG, PNG or WebP.')
    setError('')
    setFiles(list)
  }

  return <Card className="p-5">
    <form className="job-fields" onSubmit={async e => {
      e.preventDefault()
      if (busy || !files.length) return
      setBusy(true)
      const failures: string[] = []
      for (const [index, file] of files.entries()) {
        setProgress('Uploading ' + (index + 1) + ' of ' + files.length)
        try {
          await upload(file, links)
        } catch (reason) {
          failures.push(file.name + ' · ' + (reason instanceof Error && reason.name === 'Error'
            ? reason.message : 'Upload unconfirmed. Check the library before retrying.'))
        }
      }
      setFiles([])
      setProgress('')
      setBusy(false)
      done('Uploaded ' + (files.length - failures.length) + ' of ' + files.length + ' photos.', failures)
    }}>
      <label className="drop-area" onDragOver={e => e.preventDefault()} onDrop={e => {
        e.preventDefault()
        select(e.dataTransfer.files)
      }}>
        <Upload size={24} />Drop photos or choose files
        <small>JPEG, PNG, WebP · up to {maxFiles} files · {maxBytes / 1048576} MiB and {maxPixels / 1000000} MP each</small>
        <input aria-label="Choose photos" type="file" accept="image/jpeg,image/png,image/webp" multiple disabled={busy}
          onChange={e => { select(e.target.files); e.target.value = '' }} />
      </label>
      {error && <p role="alert">{error}</p>}
      {files.length > 0 && <>
        <p>{files.map(f => f.name).join(' · ')}</p>
        <Assignments data={data} links={links} update={setLinks} />
        <p>Stored locally. Originals may contain location metadata. No external processing.</p>
        <label><input required type="checkbox" key={files.map(f => f.name).join('/')} />I have permission to use these photos</label>
        <Button type="submit" className="save" disabled={busy}>Upload photos</Button>
        {progress && <p role="status">{progress}</p>}
      </>}
    </form>
  </Card>
}
