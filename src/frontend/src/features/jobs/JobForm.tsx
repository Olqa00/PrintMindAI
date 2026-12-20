import { useState } from 'react'
import { Button } from '../../components/ui'
import { label, type Catalog, type Job, type Submit } from './jobsApi'

export function JobForm({ data, job, submit }: { data: Catalog, job?: Job, submit: Submit }) {
  const plan = job?.plan
  const [rows, setRows] = useState(plan?.materials.map(m => ({ id: m.spoolId, grams: String(m.estimatedGrams) })) ??
    [{ id: '', grams: '' }])
  function change(index: number, patch: Partial<typeof rows[number]>) {
    setRows(rows.map((item, i) => i === index ? { ...item, ...patch } : item))
  }
  return <form className="job-fields" onSubmit={event => {
    event.preventDefault()
    const values = new FormData(event.currentTarget)
    submit(job ? 'jobs/' + job.id : 'jobs', job ? 'PUT' : 'POST', {
      projectId: values.get('project'), printerId: values.get('printer'), notes: values.get('notes'),
      copies: Number(values.get('copies')), estimatedMinutes: Number(values.get('minutes')),
      materials: rows.map(row => ({ spoolId: row.id, estimatedGrams: Number(row.grams) })),
    })
  }}>
    <h2>{job ? 'Edit job' : 'New print job'}</h2>
    <div className="job-grid">
      <label>Project<select required name="project" defaultValue={plan?.projectId ?? ''}>
        <option value="">Select project</option>
        {data.projects.map(p => <option key={p.id} value={p.id}>{p.details.title}</option>)}
      </select></label>
      <label>Printer<select required name="printer" defaultValue={plan?.printerId ?? ''}>
        <option value="">Select printer</option>
        {data.printers.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}
      </select></label>
      <label>Copies<input required type="number" min="1" defaultValue={plan?.copies ?? 1} name="copies" /></label>
      <label>Estimated minutes<input required type="number" min="1" defaultValue={plan?.estimatedMinutes} name="minutes" /></label>
    </div>
    <p>Enter totals for all copies. Planning does not reserve stock.</p>
    {rows.map(({ id, grams }, i) => {
      const spool = data.spools.find(s => s.id === id)
      return <div key={i}>
        <div className="job-grid">
          <label>Spool {i + 1}<select required value={spool ? id : ''} onChange={e => change(i, { id: e.target.value })}>
            <option value="">Select spool</option>
            {data.spools.map(s => <option key={s.id} value={s.id} disabled={rows.some(r => r.id === s.id && r.id !== id)}>
              {label(s)} · {s.remainingWeightGrams} g
            </option>)}
          </select></label>
          <label>Estimated grams<input required type="number" min="0.001" step="any" value={grams}
            onChange={e => change(i, { grams: e.target.value })} /></label>
        </div>
        {spool && Number(grams) > spool.remainingWeightGrams && <p role="alert">Shortage · only {spool.remainingWeightGrams} g available.</p>}
        {rows.length > 1 && <Button onClick={() => setRows(rows.filter((_, n) => n !== i))}>Remove spool {i + 1}</Button>}
      </div>
    })}
    {rows.length < data.spools.length && <Button onClick={() => setRows([...rows, { id: '', grams: '' }])}>Add spool</Button>}
    <label>Notes<textarea maxLength={2000} name="notes" defaultValue={plan?.notes ?? ''} /></label>
    <Button className="save" type="submit">{job ? 'Save changes' : 'Save draft'}</Button>
  </form>
}
