import { useState, type FormEvent } from 'react'
import { Button, Input } from '../../components/ui'
import type { NewSpool, Spool } from './filamentsApi'

export function SpoolForm({ spool, save, close, busy }: {
  spool?: Spool, save: (input: NewSpool) => void, close: () => void, busy: boolean
}) {
  const d = spool?.details
  const [hex, setHex] = useState(d?.colorHex ?? '')
  const [error, setError] = useState('')
  function submit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    const values = new FormData(e.currentTarget)
    const text = (key: string) => String(values.get(key) ?? '').trim()
    const manufacturer = text('manufacturer'), materialType = text('material'), colorName = text('color')
    const initial = spool?.initialWeightGrams ?? Number(text('initial'))
    const remaining = spool?.remainingWeightGrams ?? (text('remaining') ? Number(text('remaining')) : initial)
    const threshold = text('threshold') ? Number(text('threshold')) : null
    if (!manufacturer || !materialType || !colorName) return setError('Enter the manufacturer, material and color.')
    if (initial <= 0 || remaining < 0 || remaining > initial)
      return setError('Initial weight must be positive. Remaining weight must be between zero and initial weight.')
    if (threshold !== null && (threshold < 0 || threshold > initial))
      return setError('The threshold must be between zero and initial weight.')
    setError('')
    save({
      initialWeightGrams: initial, remainingWeightGrams: remaining,
      details: {
        manufacturer, materialType, colorName, colorHex: hex || null, productLine: text('line') || null,
        storageLocation: text('location') || null, openedAt: text('opened') || null,
        currency: text('currency'), purchasePrice: text('price') ? Number(text('price')) : null,
        lowStockThresholdGrams: threshold,
      },
    })
  }
  return <form onSubmit={submit}>
    <fieldset disabled={busy} className="spool-fields">
      <Input required label="Manufacturer" name="manufacturer" list="makers" defaultValue={d?.manufacturer} />
      <datalist id="makers">{['Bambu Lab', 'eSUN', 'Polymaker', 'Prusament', 'SUNLU', 'Fiberlogy'].map(x => <option key={x}>{x}</option>)}</datalist>
      <Input required label="Material" name="material" list="materials" defaultValue={d?.materialType} />
      <datalist id="materials">{['PLA', 'PETG', 'TPU', 'ABS', 'ASA', 'PA', 'PC', 'PVA'].map(x => <option key={x}>{x}</option>)}</datalist>
      <Input label="Product line (optional)" name="line" defaultValue={d?.productLine ?? ''} placeholder="e.g. Matte" />
      <Input required label="Color name" name="color" defaultValue={d?.colorName} />
      <div className="wide flex items-end gap-3">
        <Input label="Color HEX (optional)" placeholder="#RRGGBB" value={hex} pattern="#[a-fA-F0-9]{6}"
          onChange={e => setHex(e.target.value)} />
        <input aria-label="Pick color" type="color" value={/^#[a-f0-9]{6}$/i.test(hex) ? hex : '#44cbb8'}
          onChange={e => setHex(e.target.value)} />
      </div>
      {spool ? <p className="wide">Net stock: {spool.remainingWeightGrams} g of {spool.initialWeightGrams} g. Weight cannot be changed here.</p> : <>
        <Input label="Initial net weight (g)" name="initial" type="number" step="any" min="0" required />
        <Input label="Remaining (g)" name="remaining" type="number" step="any" min="0" placeholder="Full spool" />
      </>}
      <Input label="Low stock at (g)" name="threshold" type="number" step="any" min="0"
        defaultValue={d?.lowStockThresholdGrams ?? ''} placeholder="20% of initial weight" />
      <Input label="Purchase price (optional)" name="price" type="number" min="0" step="0.01"
        defaultValue={d?.purchasePrice ?? ''} />
      <label>Currency<select name="currency" defaultValue={d?.currency ?? 'PLN'}>
        {['PLN', 'EUR', 'USD'].map(code => <option key={code}>{code}</option>)}
      </select></label>
      <Input label="Opened on (optional)" name="opened" type="date" defaultValue={d?.openedAt ?? ''} />
      <Input label="Storage location (optional)" name="location" defaultValue={d?.storageLocation ?? ''} />
      <p className="wide">Use filament mass only, excluding the reel. Blank threshold uses 20% of initial weight.</p>
      {error && <p className="wide" role="alert">{error}</p>}
      <div className="wide spool-actions"><Button onClick={close}>Cancel</Button>
        <Button type="submit" className="save">{busy ? 'Saving…' : 'Save spool'}</Button></div>
    </fieldset>
  </form>
}
