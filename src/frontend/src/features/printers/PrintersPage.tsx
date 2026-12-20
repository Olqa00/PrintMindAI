import { useEffect, useRef, useState } from 'react'
import { Archive, Box, Plus, Printer as PrinterIcon, X, Zap } from 'lucide-react'
import { Button, Card } from '../../components/ui'
import { PageHeader } from '../../components/shared/States'
import { archivePrinter, listPrinters, savePrinter, type Printer } from './printersApi'
import { PrinterForm } from './PrinterForm'
import './printers.css'

type Panel = { mode: 'add', printer?: undefined } |
  { mode: 'edit' | 'archive' | 'details', printer: Printer }

function Facts({ printer }: { printer: Printer }) {
  const { widthMm, depthMm, heightMm } = printer.buildVolume
  return <dl>
    <dt><Box size={16} /> Build volume</dt><dd>{widthMm} × {depthMm} × {heightMm} mm</dd>
    <dt><Zap size={16} /> Average power</dt>
    <dd>{printer.defaultPowerWatts === null ? 'Not specified' : printer.defaultPowerWatts + ' W'}</dd>
  </dl>
}

function PrinterPanel({ panel, close, saved }: { panel: Panel, close: () => void, saved: () => void }) {
  const ref = useRef<HTMLDialogElement>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  useEffect(() => {
    const dialog = ref.current!
    dialog.showModal()
    return () => dialog.close()
  }, [])
  async function run(action: () => Promise<void>) {
    setBusy(true)
    setError('')
    try {
      await action()
      saved()
    } catch (e) {
      setError(e instanceof Error && e.name === 'Error' ? e.message :
        'Could not confirm the change. Check your printer list before retrying.')
      setBusy(false)
    }
  }
  const p = panel.printer
  const titles = { add: 'Add printer', edit: 'Edit printer', archive: 'Archive printer?', details: 'Printer details' }
  return <dialog ref={ref} aria-labelledby="panel-title" className="printer-panel"
    onCancel={event => { event.preventDefault(); if (!busy) close() }}>
    <div className="flex items-center justify-between mb-4">
      <h2 id="panel-title">{titles[panel.mode]}</h2>
      <Button aria-label="Close" disabled={busy} onClick={close}><X size={20} /></Button>
    </div>
    {panel.mode === 'details' ? <>
      <h3>{panel.printer.name}</h3>
      <p>{panel.printer.manufacturer} · {panel.printer.model}</p>
      <Facts printer={panel.printer} />
      <p>Added {new Date(panel.printer.createdAtUtc).toLocaleDateString('en-GB')}</p>
      {panel.printer.archivedAtUtc && <p>Archived {new Date(panel.printer.archivedAtUtc).toLocaleDateString('en-GB')}</p>}
    </> : panel.mode === 'archive' ? <>
      <p>Move <strong>{panel.printer.name}</strong> to Archived? Its history will remain available. Archived printers are read-only.</p>
      <div className="actions">
        <Button disabled={busy} onClick={close}>Cancel</Button>
        <Button className="primary" disabled={busy} onClick={() => run(() => archivePrinter(panel.printer.id))}>
          {busy ? 'Archiving…' : 'Archive printer'}
        </Button>
      </div>
    </> : <PrinterForm printer={p} submit={input => run(() => savePrinter(input, p?.id))} close={close} busy={busy} />}
    {error && <p role="alert">{error}</p>}
  </dialog>
}

export function PrintersPage({ create = false }: { create?: boolean }) {
  const [archived, setArchived] = useState(false)
  const [version, setVersion] = useState(0)
  const [items, setItems] = useState<Printer[]>()
  const [failed, setFailed] = useState(false)
  const [panel, setPanel] = useState<Panel | undefined>(create ? { mode: 'add' } : undefined)
  const [notice, setNotice] = useState('')
  function refresh(next = archived) {
    setArchived(next)
    setItems(undefined)
    setFailed(false)
    setNotice('')
    setVersion(v => v + 1)
  }
  useEffect(() => {
    let current = true
    listPrinters(archived).then(data => { if (current) setItems(data) })
      .catch(() => { if (current) setFailed(true) })
    return () => { current = false }
  }, [archived, version])

  return <div className="printers">
    <div className="flex flex-wrap gap-4 items-center justify-between">
      <PageHeader title="Printers" subtitle="Manage your printers and build volumes." />
      <Button className="primary" onClick={() => setPanel({ mode: 'add' })}><Plus size={18} /> Add printer</Button>
    </div>
    <div className="printer-tabs" role="group" aria-label="Printer status">
      <Button aria-pressed={!archived} onClick={() => refresh(false)}>Active</Button>
      <Button aria-pressed={archived} onClick={() => refresh(true)}>Archived</Button>
    </div>
    {notice && <p role="status">{notice}</p>}
    {failed ? <Card className="placeholder"><p role="alert">Could not load printers.</p>
      <Button onClick={() => refresh()}>Retry</Button></Card>
      : !items ? <p role="status">Loading printers…</p>
      : !items.length ? <Card className="placeholder"><PrinterIcon size={42} />
        <h2>{archived ? 'No archived printers' : 'No printers yet'}</h2>
        <p>{archived ? 'Archived printers will remain here for reference.' : 'Add a printer manually or start with the Bambu Lab A1 mini profile.'}</p>
      </Card> : <div className="printer-grid">{items.map(printer =>
        <Card key={printer.id}>
          <div className="printer-art"><PrinterIcon size={56} strokeWidth={1.4} /></div>
          <h2>{printer.name}</h2><p>{printer.manufacturer} · {printer.model}</p>
          <Facts printer={printer} />
          <div className="actions">
            <Button onClick={() => setPanel({ mode: 'details', printer })}>View details</Button>
            {!printer.isArchived && <>
              <Button onClick={() => setPanel({ mode: 'edit', printer })}>Edit</Button>
              <Button aria-label={'Archive ' + printer.name} title="Archive" onClick={() => setPanel({ mode: 'archive', printer })}>
                <Archive size={18} />
              </Button>
            </>}
          </div>
        </Card>)}</div>}
    {panel && <PrinterPanel panel={panel} close={() => setPanel(undefined)} saved={() => {
      refresh(false)
      setNotice(panel.mode === 'archive' ? 'Printer archived.' : 'Printer saved.')
      setPanel(undefined)
    }} />}
  </div>
}
