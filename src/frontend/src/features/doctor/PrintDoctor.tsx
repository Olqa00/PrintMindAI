import { useEffect, useState } from 'react'
import { PageHeader } from '../../components/shared/States'
import { Button, Card } from '../../components/ui'
import { type Photo } from '../creator-studio/mediaApi'
import { loadJobs, request, type Catalog } from '../jobs/jobsApi'
import { CaseForm } from './CaseForm'
import { CaseReport } from './CaseReport'
import { categories, doctor, type CaseRow } from './doctorApi'

export function PrintDoctor() {
  const [catalog, setCatalog] = useState<Catalog>()
  const [cases, setCases] = useState<CaseRow[]>([])
  const [images, setImages] = useState<Photo[]>([])
  const [history, setHistory] = useState<CaseRow[]>([])
  const [editing, setEditing] = useState(false)
  const [failed, setFailed] = useState(false)
  const [opening, setOpening] = useState(false)
  const [attempt, setAttempt] = useState(0)
  useEffect(() => {
    let current = true
    Promise.all([loadJobs(), request<Photo[]>('images'), doctor<CaseRow[]>()]).then(([data, photos, rows]) => {
      if (!current) return
      setCatalog(data)
      setImages(photos)
      setCases(rows)
    }).catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [attempt])

  async function open(id: string) {
    setOpening(true)
    try {
      setHistory(await doctor<CaseRow[]>('/' + id))
    } catch {
      setFailed(true)
    } finally {
      setOpening(false)
    }
  }

  function saved(row: CaseRow) {
    setCases(current => [row, ...current.filter(item => item.caseId !== row.caseId)])
    setHistory(current => [row, ...current])
    setEditing(false)
  }

  function reload() {
    setFailed(false)
    setHistory([])
    setEditing(false)
    setCatalog(undefined)
    setAttempt(value => value + 1)
  }

  return <section className="grid gap-5 min-w-0">
    <PageHeader title="Print Doctor" subtitle="Local troubleshooting · reported evidence only · no automated photo analysis"/>
    {failed ? <Card className="p-5"><p role="alert">Cannot load case history or catalog.</p><Button onClick={reload}>Retry</Button></Card>
      : !catalog || opening ? <p role="status">Loading cases…</p>
        : editing ? <>
          <div><Button onClick={() => setEditing(false)}>Cancel</Button></div>
          <CaseForm initial={history[0]} data={catalog} images={images} refresh={setImages} saved={saved}/>
        </> : history.length ? <>
          <div><Button onClick={reload}>Back to cases</Button></div>
          <CaseReport key={history[0].version} rows={history} images={images} edit={() => setEditing(true)} saved={saved}/>
        </> : <>
          <div className="flex flex-wrap gap-3">
            <Button className="save" onClick={() => setEditing(true)}>New case</Button>
            <Button onClick={reload}>Refresh</Button>
          </div>
          {!cases.length ? <Card className="placeholder"><h2>No cases yet</h2><p>Document a defect and keep track of your next print.</p></Card>
            : <div className="grid gap-4 md:grid-cols-2">{cases.map(row => <Card key={row.caseId} className="grid p-5 gap-3 min-w-0">
              <small>{row.report.method} · {row.status} · v{row.version}</small>
              <h2>{categories[row.input.category]}</h2>
              <p className="truncate">{row.input.symptoms}</p>
              <small>{new Date(row.createdAtUtc).toLocaleString()}</small>
              <Button onClick={() => void open(row.caseId)}>Open case</Button>
            </Card>)}</div>}
        </>}
  </section>
}
