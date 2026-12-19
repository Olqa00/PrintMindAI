import { WorkspaceRoutes } from './app/router'
import { BrowserRouter } from 'react-router'
import { AppLayout } from './components/layout/AppLayout'
import { useState, useEffect } from 'react'

export type Status = 'Checking API…' | 'API connected' | 'API unavailable'

export async function checkApi(): Promise<Status> {
  try {
    const response = await fetch('/health', { signal: AbortSignal.timeout(5000) })
    if (response.ok && await response.text() === 'Healthy') return 'API connected'
  } catch {
    // Network failures and timeouts share the same recovery action.
  }
  return 'API unavailable'
}

export function Screen({ status }: { status: Status }) {
  return <>
    <p>LOCAL WORKSPACE</p>
    <h1>PrintMind <span>AI</span></h1>
    <div role="status">{status}</div>
    {status === 'API unavailable' && <button onClick={() => location.reload()}>Retry</button>}
  </>
}

export function App() {
  const [status, setStatus] = useState<Status>('Checking API…')
  useEffect(() => { void checkApi().then(setStatus) }, [])
  return <BrowserRouter><AppLayout status={status}><WorkspaceRoutes /></AppLayout></BrowserRouter>
}
