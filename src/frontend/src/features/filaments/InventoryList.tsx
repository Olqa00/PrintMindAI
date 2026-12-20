import { useState } from 'react'
import { Button, Card } from '../../components/ui'
import { SpoolCard, stockLabels, type Action } from './SpoolCard'
import type { Inventory, Spool } from './filamentsApi'

export function InventoryList({ data, archived, open }: {
  data: Inventory, archived: boolean, open: (action: Action, spool: Spool) => void
}) {
  const [query, setQuery] = useState('')
  const [material, setMaterial] = useState('')
  const [stock, setStock] = useState('')
  const materials = [...new Set(data.items.map(s => s.details.materialType.toUpperCase()))].sort()
  const terms = query.toLowerCase().trim().split(/\s+/)
  const visible = data.items.filter(s => {
    const d = s.details
    const text = [d.manufacturer, d.materialType, d.productLine, d.colorName, d.storageLocation,
      d.colorHex, '#' + s.id].join(' ').toLowerCase()
    return (!stock || s.stock === stock) && (!material || d.materialType.toUpperCase() === material)
      && terms.every(term => text.includes(term))
  })
  return <>
    <section className="totals" aria-label="Inventory totals">
      <Card><p>{archived ? 'Archived' : 'Active'} spools</p><strong>{data.items.length}</strong></Card>
      <Card><p>Remaining</p><strong>{data.remainingGrams} g</strong></Card>
      <Card><p>Low stock</p><strong>{data.lowCount}</strong></Card>
      <Card><p>Empty</p><strong>{data.emptyCount}</strong></Card>
    </section>
    <div className="filters">
      <input type="search" aria-label="Search spools" placeholder="Search spools, colors or locations"
        value={query} onChange={event => setQuery(event.target.value)} />
      <select aria-label="Filter by material" value={material} onChange={event => setMaterial(event.target.value)}>
        <option value="">All materials</option>
        {materials.map(name => <option key={name}>{name}</option>)}
      </select>
      <select aria-label="Filter by stock" value={stock} onChange={event => setStock(event.target.value)}>
        <option value="">All stock levels</option>
        {Object.entries(stockLabels).map(([key, label]) => <option key={key} value={key}>{label}</option>)}
      </select>
    </div>
    <p className="mb-3 text-sm" role="status">Showing {visible.length} of {data.items.length} spools</p>
    {!visible.length ? <Card className="placeholder"><h2>No matching spools</h2>
      <Button onClick={() => { setStock(''); setMaterial(''); setQuery('') }}>Clear filters</Button></Card>
      : <div className="spool-grid">{visible.map(spool =>
        <SpoolCard key={spool.id} spool={spool} open={action => open(action, spool)} />)}</div>}
  </>
}
