export type Item = { id: string, name: string, detail: string, updatedAtUtc: string }
export type Activity = {
  cancelled: number
  completed: number
  cost: number | null
  date: string
  failed: number
  grams: number
  minutes: number
  unpriced: number
}

export type Overview = {
  activity: Activity[]
  catalog: {
    activeProjects: number
    alerts: Item[]
    printers: Item[]
    projects: Item[]
    remainingGrams: number
  }
  printing: Item[]
  recent: Item[]
  summary: Omit<Activity, 'date'> & { successRate: number | null }
}

export async function getDashboard(period: string, currency: string, signal: AbortSignal): Promise<Overview> {
  const params = new URLSearchParams({ period, currency })
  const response = await fetch('/api/v1/dashboard?' + params, {
    signal: AbortSignal.any([signal, AbortSignal.timeout(15000)]),
  })
  if (!response.ok) throw new Error('Dashboard unavailable.')
  const data = await response.json()
  if (!data?.catalog || !data.summary || !Array.isArray(data.activity)) throw new Error('Invalid dashboard.')
  return data
}
