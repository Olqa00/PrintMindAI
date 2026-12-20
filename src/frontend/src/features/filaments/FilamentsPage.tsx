import { useEffect, useRef, useState } from 'react'
import { Disc3, Plus, X } from 'lucide-react'
import { Button, Card } from '../../components/ui'
import { PageHeader } from '../../components/shared/States'
import { archiveSpool, listSpools, saveSpool, type Inventory, type Spool } from './filamentsApi'
import { StockHistory } from '../jobs/StockHistory'
import { InventoryList } from './InventoryList'
import { SpoolFacts, type Action } from './SpoolCard'
import { SpoolForm } from './SpoolForm'
import './filaments.css'

type Panel = { action: Action, spool: Spool } | { action: 'add', spool?: undefined }

function SpoolPanel({ panel, close, saved }: { panel: Panel, close: () => void, saved: () => void }) {
  const ref = useRef<HTMLDialogElement>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  useEffect(() => {
    const dialog = ref.current!
    dialog.showModal()
    return () => dialog.close()
  }, [])
  async function run(action: () => Promise<Response>) {
    setBusy(true)
    setError('')
    try {
      await action()
      saved()
    } catch (e) {
      setError(e instanceof Error && e.name === 'Error' ? e.message :
        'Could not confirm the change. Check your inventory before retrying.')
      setBusy(false)
    }
  }
  const titles = { add: 'Add spool', edit: 'Edit spool', archive: 'Archive spool?', details: 'Spool details' }
  return <dialog ref={ref} className="spool-panel" aria-labelledby="spool-title"
    onCancel={event => { event.preventDefault(); if (!busy) close() }}>
    <div className="flex items-center justify-between mb-4">
      <h2 id="spool-title">{titles[panel.action]}</h2>
      <Button aria-label="Close" disabled={busy} onClick={close}><X size={20}/></Button>
    </div>
    {panel.spool && <h3 className="mb-3">{panel.spool.details.manufacturer} · {panel.spool.details.materialType} {panel.spool.details.productLine} · {panel.spool.details.colorName}</h3>}
    {panel.action === 'details' ? <><SpoolFacts spool={panel.spool} /><StockHistory spool={panel.spool} saved={saved} /></> :
      panel.action === 'archive' ? <>
        <p>Remove spool #{panel.spool.id.slice(0,8)} from active inventory? Its {panel.spool.remainingWeightGrams} g will be excluded from active totals. Archived spools are read-only.</p>
        <div className="spool-actions">
          <Button disabled={busy} onClick={close}>Cancel</Button>
          <Button className="save" disabled={busy} onClick={() => run(() => archiveSpool(panel.spool.id))}>Archive spool</Button>
        </div>
      </> : <SpoolForm spool={panel.spool} save={input => run(() => saveSpool(input, panel.spool?.id))} close={close} busy={busy} />}
    {error && <p role="alert">{error}</p>}
  </dialog>
}

export function FilamentsPage({ create = false }: { create?: boolean }) {
  const [panel, setPanel] = useState<Panel | undefined>(create ? { action: 'add' } : undefined)
  const [archived, setArchived] = useState(false)
  const [version, setVersion] = useState(0)
  const [data, setData] = useState<Inventory>()
  const [failed, setFailed] = useState(false)
  const [notice, setNotice] = useState('')
  function refresh(next: boolean) {
    setData(undefined)
    setFailed(false)
    setNotice('')
    setArchived(next)
    setVersion(v => v + 1)
  }
  useEffect(() => {
    let current = true
    listSpools(archived).then(result => { if (current) setData(result) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [archived, version])

  return <div className="inventory">
    <div className="flex flex-wrap gap-4 items-center justify-between">
      <PageHeader title="Filaments" subtitle="Track individual spools and remaining filament." />
      <Button className="save" onClick={() => setPanel({ action: 'add' })}><Plus size={17} />Add spool</Button>
    </div>
    <div className="flex gap-2 my-5" role="group" aria-label="Inventory status">
      <Button aria-pressed={!archived} onClick={() => refresh(false)}>Active</Button>
      <Button aria-pressed={archived} onClick={() => refresh(true)}>Archived</Button>
    </div>
    {notice && <p role="status">{notice}</p>}
    {failed ? <Card className="placeholder"><p role="alert">Could not load inventory.</p>
      <Button onClick={() => refresh(archived)}>Retry</Button></Card>
      : !data ? <p role="status">Loading inventory…</p>
      : !data.items.length ? <Card className="placeholder"><Disc3 size={42} />
        <h2>{archived ? 'No archived spools' : 'No spools yet'}</h2>
        <p>{archived ? 'Archived spools will appear here.' : 'Add a full or partially used spool to start tracking stock.'}</p>
      </Card> : <InventoryList data={data} archived={archived} open={(action, spool) => setPanel({ action, spool })} />}
    {panel && <SpoolPanel panel={panel} close={() => setPanel(undefined)} saved={() => {
      refresh(false)
      setNotice(panel.action === 'archive' ? 'Spool archived.' : 'Spool saved.')
      setPanel(undefined)
    }} />}
  </div>
}
