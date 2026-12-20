import { useState } from 'react'
import { Button } from '../../components/ui'
import type { Catalog, Job, Submit } from './jobsApi'

function UsageFields({ name, index }: { name: string, index: number }) {
  const [split, setSplit] = useState(false)
  return <fieldset>
    <legend>{name}</legend>
    <label>Total grams<input name={'total' + index} type="number" step="any" min="0" required /></label>
    <label><input type="checkbox" checked={split} onChange={e => setSplit(e.target.checked)} />Include breakdown</label>
    {split && <div className="job-grid">
      {['Model', 'Supports', 'Purge'].map(key => <label key={key}>{key} (g)
        <input required type="number" min="0" step="any" name={key + index} />
      </label>)}
    </div>}
  </fieldset>
}

export function FinalizeForm({ data, job, submit }: { data: Catalog, job: Job, submit: Submit }) {
  const historical = job.status === 'Draft'
  const cancel = job.status === 'Planned'
  return <details className="job-fields">
    <summary>{historical ? 'Record a past print' : cancel ? 'Cancel planned job' : 'Finalize job'}</summary>
    <form className="job-fields" onSubmit={event => {
      event.preventDefault()
      const fields = new FormData(event.currentTarget)
      const usage = job.plan.materials.map(({ spoolId }, i) => ({
        spoolId, totalGrams: Number(fields.get('total' + i)),
        ...(fields.has('Model' + i) && {
          modelGrams: Number(fields.get('Model' + i)), supportGrams: Number(fields.get('Supports' + i)),
          purgeGrams: Number(fields.get('Purge' + i)),
        }),
      }))
      submit('jobs/' + job.id + '/finalize', 'POST', {
        confirmed: fields.has('confirm'), usage, outcome: fields.get('outcome'),
        actualMinutes: Number(fields.get('minutes')), deductStock: !historical || fields.get('deduct') === 'yes',
        printedAtUtc: historical ? new Date(String(fields.get('date'))).toISOString() : null,
      })
    }}>
      {historical && <div className="job-grid">
        <label>Past print date and time<input required name="date" type="datetime-local" /></label>
        <label>Stock accounting<select name="deduct" required defaultValue="">
          <option value="">Choose how to account</option><option value="no">History only</option><option value="yes">Deduct actual usage</option>
        </select></label>
      </div>}
      <div className="job-grid">
        <label>Outcome<select name="outcome">
          {!cancel && <option>Completed</option>}{!cancel && <option>Failed</option>}<option>Cancelled</option>
        </select></label>
        <label>Actual minutes<input required type="number" min="0" name="minutes" /></label>
      </div>
      <p>Include supports and purge in the total. Enter zero for unused spools.</p>
      {job.plan.materials.map(({ spoolId }, i) => <UsageFields key={spoolId} name={data.spoolName(spoolId)} index={i} />)}
      <label><input name="confirm" type="checkbox" required />
        {historical ? 'Confirm final result and stock choice' : 'Confirm final result and deduct actual usage'}
      </label>
      <Button type="submit" className="save">Save final result</Button>
    </form>
  </details>
}
