export interface Metadata {
  manufacturer: string
  materialType: string
  productLine: string | null
  colorName: string
  colorHex: string | null
  storageLocation: string | null
  openedAt: string | null
  currency: string
  purchasePrice: number | null
  lowStockThresholdGrams: number | null
}

export interface NewSpool {
  details: Metadata
  initialWeightGrams: number
  remainingWeightGrams: number
}

export interface Spool extends NewSpool {
  id: string
  stock: 'available' | 'low' | 'empty'
  remainingPercentage: number
  costPerKilogram: number | null
  archivedAtUtc: string | null
}

export interface Inventory {
  items: Spool[]
  remainingGrams: number
  lowCount: number
  emptyCount: number
}

async function request(path: string, method = 'GET', data?: NewSpool | Metadata) {
  const response = await fetch('/api/v1/filaments' + path, {
    method,
    headers: data ? { 'Content-Type': 'application/json' } : {},
    body: data && JSON.stringify(data),
    signal: AbortSignal.timeout(10000),
  })
  if (!response.ok) {
    if (response.status === 400) throw new Error('Check the spool details, price and weights.')
    if (response.status === 409) throw new Error('Archived spools are read-only.')
    if (response.status === 404) throw new Error('Spool not found. Refresh the list.')
    throw new Error('The filament service is unavailable.')
  }
  return response
}

export async function listSpools(archived: boolean): Promise<Inventory> {
  const result = await (await request('?archived=' + archived)).json()
  if (!Array.isArray(result?.items)) throw new Error('Invalid inventory response.')
  return result
}

export function saveSpool(input: NewSpool, id?: string) {
  return id ? request('/' + id + '/details', 'PUT', input.details) : request('', 'POST', input)
}

export function archiveSpool(id: string) {
  return request('/' + id + '/archive', 'POST')
}
