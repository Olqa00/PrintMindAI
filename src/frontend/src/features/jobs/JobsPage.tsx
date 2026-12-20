import { useEffect, useState } from 'react'
import { PageHeader } from '../../components/shared/States'
import { Button, Card } from '../../components/ui'
import { FinalizeForm } from './FinalizeForm'
import { JobForm } from './JobForm'
import { loadJobs, request, type Catalog, type Job } from './jobsApi'
import './jobs.css'

export function JobsPage({ create = false }: { create?: boolean }) {
  const [busy, setBusy] = useState(false)
  const [data, setData] = useState<Catalog>()
  const [error, setError] = useState('')
  const [editing, setEditing] = useState<Job | 'new' | undefined>(create ? 'new' : undefined)
  const [version, setVersion] = useState(0)

  useEffect(() => {
    let current = true
    loadJobs().then(value => { if (current) setData(value) })
      .catch(() => { if (current) setError('Could not load jobs and catalog.') })
    return () => { current = false }
  }, [version])

  function refresh() {
    setError('')
    setEditing(undefined)
    setData(undefined)
    setVersion(v => v + 1)
  }

  async function submit(path: string, method = 'POST', body?: unknown) {
    setBusy(true)
    setError('')
    try {
      await request(path, method, body)
      refresh()
    } catch (e) {
      setError(e instanceof Error && e.name === 'Error' ? e.message : 'Check job history before retrying.')
    } finally {
      setBusy(false)
    }
  }

  const ready = data && data.projects.length && data.printers.length && data.spools.length
  return <fieldset disabled={busy} className="jobs inventory">
    <PageHeader title="Print jobs" subtitle="Plan a run and compare actual usage with your estimates." />
    {error && <div role="alert">{error} <Button onClick={refresh}>Refresh</Button></div>}
    {!data && !error && <p role="status">Loading jobs…</p>}
    {data && (editing && (editing !== 'new' || ready) ? <Card className="p-5">
      <Button onClick={() => { setEditing(undefined); setError('') }}>Back to jobs</Button>
      <JobForm data={data} job={editing === 'new' ? undefined : editing} submit={submit} />
    </Card> : <>
      {ready ? <Button className="save" onClick={() => setEditing('new')}>New job</Button> :
        <p>Add an active project, printer and spool to create a job.</p>}
      {!data.jobs.length && <Card className="placeholder"><h2>No print jobs yet</h2></Card>}
      {data.jobs.map(job => {
        const { id, plan, result, status } = job
        return <Card className="p-5 grid gap-3" key={id}>
          <div className="flex flex-wrap gap-3 justify-between">
            <h2>{data.projectName(plan.projectId)}</h2><strong>{status}</strong>
          </div>
          <p>{data.printerName(plan.printerId)} · {plan.copies} × · {new Date(result?.printedAtUtc ?? job.createdAtUtc).toLocaleString()} · #{id.slice(0, 8)}</p>
          <p>Estimate {plan.estimatedMinutes} min {result && <> · Actual {result.actualMinutes} min · {result.deductStock ? 'Stock accounted for' : 'No deduction'}</>}</p>
          {plan.materials.map(m => {
            const actual = result?.usage.find(u => u.spoolId === m.spoolId)
            return <div key={m.spoolId}>{data.spoolName(m.spoolId)} · {m.estimatedGrams} g planned
              {actual && <> · {actual.totalGrams} g actual
                {actual.modelGrams != null && <> ({actual.modelGrams} model, {actual.supportGrams} supports, {actual.purgeGrams} purge)</>}</>}
            </div>
          })}
          {plan.notes && <p>{plan.notes}</p>}
          <div className="flex gap-2 flex-wrap">
            {(status === 'Draft' || status === 'Planned') && <Button onClick={() => setEditing(job)}>Edit</Button>}
            {status === 'Draft' && <Button className="save" onClick={() => submit('jobs/' + id + '/plan')}>Plan</Button>}
            {status === 'Planned' && <Button className="save" onClick={() => submit('jobs/' + id + '/start')}>Start printing</Button>}
          </div>
          {!result && <FinalizeForm data={data} job={job} submit={submit} />}
        </Card>
      })}
    </>)}
  </fieldset>
}
