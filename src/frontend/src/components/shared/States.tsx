import { FolderOpen, RefreshCw } from 'lucide-react'
import { Button } from '../ui'

export function LoadingState() {
  return <span role="status" className="status" title="Checking API">Checking API…</span>
}

export function ErrorState({ retry }: { retry: () => void }) {
  return <div className="status offline" role="status" title="API unavailable">API unavailable
    <Button aria-label="Retry API connection" onClick={retry}><RefreshCw size={16} /></Button>
  </div>
}

export function EmptyState({ title, message }: { title: string, message: string }) {
  return <div className="empty">
    <FolderOpen size={32} />
    <h3>{title}</h3>
    <p>{message}</p>
  </div>
}

export function PageHeader({ title, subtitle }: { title: string, subtitle: string }) {
  return <div className="page-title"><h1>{title}</h1><p>{subtitle}</p></div>
}
