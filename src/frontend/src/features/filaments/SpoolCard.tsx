import { useId } from 'react'
import { Archive, MapPin } from 'lucide-react'
import { Button, Card } from '../../components/ui'
import type { Spool } from './filamentsApi'

export const stockLabels = { available: 'In stock', low: 'Low stock', empty: 'Empty' }

function Reel({ color, fraction }: { color: string, fraction: number }) {
  const id = useId()
  const radius = 20 + 26 * Math.sqrt(fraction)
  return <svg viewBox="0 0 180 128" width="172" aria-hidden="true">
    <defs>
      <linearGradient id={id} x2="0" y2="1">
        <stop stopColor="#000" stopOpacity=".4"/><stop offset=".27" stopColor="#fff" stopOpacity=".35"/>
        <stop offset=".5" stopColor="#fff" stopOpacity="0"/><stop offset="1" stopOpacity=".54"/>
      </linearGradient>
      <ellipse id={id+'-end'} rx="25" ry="55" fill="#263346" stroke="#60728b" strokeWidth="2"/>
    </defs>
    <g transform="translate(90 64) rotate(-13)">
      <use href={'#'+id+'-end'} x="37"/>
      <path d="M-37 -18H37V18H-37Z" fill="#728299"/>
      {fraction > 0 && Array.from({ length: 38 }, (_, i) =>
        <g key={i} transform={'translate(' + (37 - i * 2) + ' 0)'}>
          <ellipse rx={radius * .45} ry={radius} fill={color} stroke="#0003" />
          <ellipse rx={radius * .45} ry={radius} fill={'url(#'+id+')'} />
        </g>)}
      <use href={'#'+id+'-end'} x="-37"/>
      <ellipse cx="-37" rx="19" ry="45" fill="none" stroke="#435268" strokeWidth="3" />
      <ellipse cx="-37" rx="8" ry="17" fill="#0b121e" stroke="#728299" strokeWidth="2"/>
    </g>
  </svg>
}

export function SpoolFacts({ spool }: { spool: Spool }) {
  const d = spool.details
  return <dl>
    <dt>Spool ID</dt><dd>{spool.id.slice(0,8)}</dd>
    <dt>Color HEX</dt><dd>{d.colorHex ?? 'Not specified'}</dd>
    <dt>Net weight</dt><dd>{spool.remainingWeightGrams} / {spool.initialWeightGrams} g</dd>
    <dt>Low stock at</dt><dd>{d.lowStockThresholdGrams} g</dd>
    <dt>Purchase price</dt><dd>{d.purchasePrice === null ? 'Unknown' : d.purchasePrice.toFixed(2) + ' ' + d.currency}</dd>
    <dt>Location</dt><dd>{d.storageLocation ?? 'Not specified'}</dd>
    <dt>Opened</dt><dd>{d.openedAt ?? 'Not specified'}</dd>
  </dl>
}

export type Action = 'details' | 'edit' | 'archive'

export function SpoolCard({ spool, open }: { spool: Spool, open: (action: Action) => void }) {
  const d = spool.details
  const percent = spool.remainingPercentage
  return <Card className="spool-card">
    <div className="reel">
      <span className={'stock ' + spool.stock}>{stockLabels[spool.stock]}</span>
      <Reel color={d.colorHex ?? '#94a3b8'} fraction={percent / 100} />
      <small>#{spool.id.slice(0,8)}</small>
    </div>
    <p>{d.manufacturer}</p>
    <h2>{d.materialType} {d.productLine}</h2>
    <div className="flex items-center gap-2"><i style={{ background: d.colorHex ?? 'transparent' }} />{d.colorName}</div>
    <div className="flex justify-between gap-2 mt-4">
      <span>{spool.remainingWeightGrams} / {spool.initialWeightGrams} g</span>
      <strong>{Number(percent.toFixed(1))}%</strong>
    </div>
    <progress aria-label="Remaining filament" max="100" value={percent} />
    <div>{spool.costPerKilogram === null ? 'Price unknown' : spool.costPerKilogram.toFixed(2) + ' ' + d.currency + ' / kg'}</div>
    {d.storageLocation && <p className="flex items-center gap-1 mt-2"><MapPin size={15}/>{d.storageLocation}</p>}
    <div className="spool-actions">
      <Button onClick={() => open('details')}>Details</Button>
      {!spool.archivedAtUtc && <>
        <Button onClick={() => open('edit')}>Edit</Button>
        <Button title="Archive" aria-label={'Archive ' + d.colorName + ' ' + spool.id.slice(0,8)} onClick={() => open('archive')}><Archive size={17} /></Button>
      </>}
    </div>
  </Card>
}
