import { useState, type FormEvent } from 'react'
import { Button, Input } from '../../components/ui'
import type { Printer, PrinterInput } from './printersApi'

const axes = ['widthMm', 'depthMm', 'heightMm'] as const
const labels = ['Width', 'Depth', 'Height']

export function PrinterForm({ printer, submit, close, busy }: {
  printer?: Printer, submit: (input: PrinterInput) => void, close: () => void, busy: boolean
}) {
  const [profile, setProfile] = useState('manual')
  const [error, setError] = useState('')
  const mini = profile === 'mini'
  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const data = new FormData(event.currentTarget)
    const text = (key: string) => String(data.get(key) ?? '').trim()
    const name = text('name'), manufacturer = text('manufacturer'), model = text('model')
    if (!name || !manufacturer || !model) {
      setError('Enter a name, manufacturer and model.')
      return
    }
    const [widthMm, depthMm, heightMm] = axes.map(key => Number(text(key)))
    const power = text('power') ? Number(text('power')) : null
    if ([widthMm, depthMm, heightMm, power].some(n => n !== null && (!Number.isFinite(n) || n <= 0))) {
      setError('Dimensions and any supplied power must be positive.')
      return
    }
    setError('')
    submit({ name, manufacturer, model, buildVolume: { widthMm, depthMm, heightMm }, defaultPowerWatts: power })
  }
  return <form onSubmit={save}>
    <fieldset disabled={busy} className="grid gap-4">
      {!printer && <label className="grid gap-2">Starting profile
        <select value={profile} onChange={e => setProfile(e.target.value)}>
          <option value="manual">Enter manually</option>
          <option value="mini">Bambu Lab A1 mini</option>
        </select>
      </label>}
      <Input name="name" label="Printer name" required defaultValue={printer?.name} placeholder="e.g. Studio printer" />
      <div key={profile} className="grid gap-4">
        <Input label="Manufacturer" name="manufacturer" required defaultValue={mini ? 'Bambu Lab' : printer?.manufacturer} />
        <Input label="Model" name="model" required defaultValue={mini ? 'A1 mini' : printer?.model} />
        <fieldset><legend>Build volume (mm)</legend>
          <div className="grid grid-cols-3 gap-3 mt-2">{axes.map((axis, i) =>
            <Input type="number" step="any" min="0" required key={axis} name={axis}
              label={labels[i]} defaultValue={mini ? 180 : printer?.buildVolume[axis]} />)}
          </div>
        </fieldset>
      </div>
      <Input name="power" type="number" step="any" min="0" label="Average power (W)"
        defaultValue={printer?.defaultPowerWatts ?? ''} aria-describedby="power-hint" />
      <p id="power-hint">Optional. Leave blank if unknown.</p>
      {error && <p role="alert">{error}</p>}
      <div className="actions"><Button onClick={close}>Cancel</Button>
        <Button type="submit" className="primary">{busy ? 'Saving…' : 'Save printer'}</Button></div>
    </fieldset>
  </form>
}
