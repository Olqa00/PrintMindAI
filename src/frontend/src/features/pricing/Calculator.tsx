import { useState } from 'react'
import { Button, Card } from '../../components/ui'
import { label } from '../jobs/jobsApi'
import { Breakdown } from './Breakdown'
import { endpoint, pricingRequest, saveRates, type Calculation, type Data, type Rates, type Result, type Snapshot } from './pricingApi'
import type { Job } from '../jobs/jobsApi'

type Props = {
  actual: boolean
  currency: string
  data: Data
  job?: Job
  printerId: string | null
  saved: (snapshot: Snapshot) => void
  updated: (rates: Rates) => void
}

export function Calculator({ actual, currency, data, job, printerId, saved, updated }: Props) {
  const [busy, setBusy] = useState(false)
  const [count, setCount] = useState(1)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [preview, setPreview] = useState<{ input: Calculation, result: Result }>()
  const defaults = data.rates.find(r => r.currency === currency && !r.printerId)
  const printer = data.printers.find(p => p.id === printerId)
  const wear = data.rates.find(r => r.currency === currency && r.printerId === printerId)?.wearRate
  const materials = job?.plan.materials ?? Array.from({ length: count }, () => ({ spoolId: '', estimatedGrams: undefined }))

  function clear() {
    setError('')
    setNotice('')
    setPreview(undefined)
  }

  async function submit(form: HTMLFormElement, action: string) {
    const fields = new FormData(form)
    const value = (key: string) => Number(fields.get(key))
    const optional = (key: string) => fields.get(key) ? value(key) : null
    const rates = { currency, printerId, tariff: optional('tariff'), laborRate: optional('laborRate'),
      wearRate: optional('wear') }
    setBusy(true)
    setError('')
    setNotice('')
    try {
      if (action === 'defaults') {
        const settings = { ...rates, wearRate: printerId ? rates.wearRate : null }
        await saveRates(settings)
        updated(settings)
        setNotice('Defaults saved.')
        return
      }
      const input: Calculation = {
        ...rates, actual, jobId: job?.id ?? null,
        copies: value('copies'), minutes: value('minutes'), watts: optional('watts'),
        laborMinutes: value('labor'), packaging: value('packaging'), extras: value('extras'),
        method: String(fields.get('method')), percent: value('percent'),
        materials: materials.map(({ spoolId }, i) => ({
          spoolId: spoolId || null, grams: value('grams' + i), weightGrams: value('weight' + i),
          currency, price: optional('price' + i),
        })),
      }
      if (action === 'save') {
        const snapshot = await pricingRequest<Snapshot>(endpoint, input)
        saved(snapshot)
        setPreview(snapshot)
        setNotice('Snapshot saved.')
      } else {
        setPreview({ input, result: await pricingRequest<Result>(endpoint + '/preview', input) })
      }
    } catch (e) {
      setError(e instanceof Error && e.name === 'Error' ? e.message : 'Check your connection and history before retrying.')
    } finally {
      setBusy(false)
    }
  }

  return <form className="cost-layout" onChange={clear} onSubmit={event => {
    event.preventDefault()
    const button = (event.nativeEvent as SubmitEvent).submitter
    submit(event.currentTarget, button?.getAttribute('value') ?? 'preview')
  }}>
    <button hidden disabled={busy} type="submit" value="preview">Preview</button>
    <fieldset disabled={busy} className="job-fields">
      <Card className="p-5 grid gap-4">
        <h2>Production run</h2>
        <div className="job-grid">
          <label>Copies<input name="copies" readOnly={!!job} required type="number" min="1" defaultValue={job?.plan.copies ?? 1} /></label>
          <label>Print minutes<input name="minutes" readOnly={!!job} required type="number" min="0"
            defaultValue={actual ? job?.result?.actualMinutes : job?.plan.estimatedMinutes} /></label>
        </div>
        <p>Use totals for all copies. Leave unknown rates blank.</p>
        {materials.map(({ spoolId, estimatedGrams }, i) => {
          const spool = data.spools.find(s => s.id === spoolId)
          const mismatch = spool && spool.details.currency !== currency
          return <fieldset key={i}>
            <legend>{spool ? label(spool) : 'Material ' + (i + 1)}</legend>
            {mismatch && <p role="alert">Source currency {spool.details.currency}. Enter a separate {currency} price or leave blank.</p>}
            <div className="job-grid">
              <label>Used (g)<input required readOnly={!!job} name={'grams' + i} type="number" min="0" step="any"
                defaultValue={actual ? job?.result?.usage.find(u => u.spoolId === spoolId)?.totalGrams : estimatedGrams} /></label>
              <label>Full spool (g)<input required name={'weight' + i} type="number" min="0.001" step="any" defaultValue={spool?.initialWeightGrams} /></label>
              <label>Spool price ({currency})<input name={'price' + i} type="number" min="0" step="0.01"
                defaultValue={mismatch ? '' : spool?.details.purchasePrice ?? ''} /></label>
            </div>
          </fieldset>
        })}
        {!job && <div className="flex flex-wrap gap-2">
          {count < 100 && <Button onClick={() => { clear(); setCount(count + 1) }}>Add material</Button>}
          {count > 1 && <Button onClick={() => { clear(); setCount(count - 1) }}>Remove last</Button>}
        </div>}
      </Card>
      <Card className="p-5 grid gap-4">
        <h2>Rates · {currency}</h2>
        <div className="job-grid">
          <label>Power (W)<input name="watts" type="number" min="0" step="any" defaultValue={printer?.defaultPowerWatts ?? ''} /></label>
          <label>Energy / kWh<input name="tariff" type="number" min="0" step="any" defaultValue={defaults?.tariff ?? ''} /></label>
          <label>Wear / hour<input name="wear" type="number" min="0" step="any" defaultValue={wear ?? ''} /></label>
          <label>Labor / hour<input name="laborRate" type="number" min="0" step="any" defaultValue={defaults?.laborRate ?? ''} /></label>
        </div>
        <p>Save energy and labor rates for {currency}{printer && ' and wear for ' + printer.name}. Edit default power in Printers.</p>
        <Button type="submit" formNoValidate value="defaults">Save rate defaults</Button>
        <h2>Additional costs and pricing</h2>
        <div className="job-grid">
          <label>Labor minutes<input required name="labor" type="number" min="0" defaultValue="0" /></label>
          <label>Packaging<input required name="packaging" type="number" min="0" step="0.01" defaultValue="0" /></label>
          <label>Extras<input required name="extras" type="number" min="0" step="0.01" defaultValue="0" /></label>
          <label>Method<select name="method"><option>Markup</option><option>Margin</option></select></label>
          <label>Percentage<input required name="percent" type="number" min="0" step="any" defaultValue="0" /></label>
        </div>
        <p>Markup is based on cost. Margin is based on sale price and must be below 100%.</p>
      </Card>
    </fieldset>
    <Card className="cost-result p-5 grid gap-4">
      <h2>Cost breakdown</h2>
      {preview ? <Breakdown {...preview} /> : <p>Calculate to review the whole run and each copy.</p>}
      {error && <p role="alert">{error}</p>}
      {notice && <p role="status">{notice}</p>}
      <Button disabled={busy} type="submit" value="preview" className="save">Calculate</Button>
      {preview && <Button disabled={busy} type="submit" value="save">Save snapshot</Button>}
    </Card>
  </form>
}
