import { useEffect, useState } from 'react'
import { BrowserRouter } from 'react-router'
import { WorkspaceRoutes } from './app/router'
import { AppLayout } from './components/layout/AppLayout'
import { ErrorState, LoadingState } from './components/shared/States'
import { checkApi } from './api/healthApi'

function ApiStatus() {
  const [connected, setConnected] = useState<boolean>()
  const [attempt, setAttempt] = useState(0)
  useEffect(() => {
    let current = true
    const refresh = () => checkApi().then(ok => { if (current) setConnected(ok) })
    void refresh()
    const timer = setInterval(refresh, 30000)
    return () => { current = false; clearInterval(timer) }
  }, [attempt])
  if (connected === undefined) return <LoadingState />
  if (!connected) return <ErrorState retry={() => {
    setConnected(undefined)
    setAttempt(a => a + 1)
  }} />
  return <span role="status" className="status" title="API connected">API connected</span>
}

export function App() {
  return <BrowserRouter>
    <AppLayout status={<ApiStatus />}><WorkspaceRoutes /></AppLayout>
  </BrowserRouter>
}
