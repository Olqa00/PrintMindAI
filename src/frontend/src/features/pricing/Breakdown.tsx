import type { Calculation, Result } from './pricingApi'

export function Breakdown({ input, result }: { input: Calculation, result: Result }) {
  const money = (amount: number | null) => amount == null ? '—' : amount.toFixed(2) + ' ' + input.currency
  const lines: [string, number | null][] = result.materials.map((cost, i) => [
    'Material ' + (i + 1) + ' · ' + input.materials[i].grams + ' g', cost,
  ])
  lines.push(['Energy', result.energy], ['Wear', result.wear], ['Labor', result.labor],
    ['Packaging', input.packaging], ['Extras', input.extras], [result.missing.length ? 'Known costs' : 'Total cost', result.knownCost],
    ['Cost per copy', result.unitCost], ['Sale price', result.sale], ['Price per copy', result.unitSale])
  return <div className="cost-summary">
    {result.missing.length > 0 && <p role="alert">Missing · {result.missing.join(', ')}. Complete before pricing.</p>}
    <dl>{lines.map(([name, value]) => <div key={name}><dt>{name}</dt><dd>{money(value)}</dd></div>)}</dl>
    <p>Totals use unrounded inputs. Displayed amounts may differ by a cent.</p>
    <p>Prices use your assumptions. Unspecified taxes and marketplace fees are excluded.</p>
    <details><summary>Inputs · {input.method} {input.percent}%</summary>
      <p>{input.copies} copies · {input.minutes} min · {input.watts ?? '—'} W · {input.tariff ?? '—'} {input.currency}/kWh</p>
      <p>Wear {input.wearRate ?? '—'}/h · Labor {input.laborMinutes} min at {input.laborRate ?? '—'}/h</p>
      {input.materials.map((m, i) => <p key={i}>Material {i + 1} · {money(m.price)} / {m.weightGrams} g {m.spoolId && '#' + m.spoolId.slice(0, 8)}</p>)}
    </details>
  </div>
}
