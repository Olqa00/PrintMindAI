export interface PrinterInput {
  name: string
  manufacturer: string
  model: string
  buildVolume: { widthMm: number, depthMm: number, heightMm: number }
  defaultPowerWatts: number | null
}

export interface Printer extends PrinterInput {
  id: string
  isArchived: boolean
  createdAtUtc: string
  archivedAtUtc: string | null
}

const url = '/api/v1/printers'

async function request(path: string, method = 'GET', body?: PrinterInput) {
  const response = await fetch(url + path, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : {},
    body: body && JSON.stringify(body),
    signal: AbortSignal.timeout(10000),
  })
  if (!response.ok) {
    if (response.status === 400) throw new Error('Check the printer details and positive numeric values.')
    if (response.status === 404) throw new Error('Printer not found. Refresh the list.')
    if (response.status === 409) throw new Error('This printer is already archived.')
    throw new Error('The printer service is unavailable. Try again later.')
  }
  return response
}

export async function listPrinters(archived: boolean): Promise<Printer[]> {
  const items = await (await request('?archived=' + archived)).json()
  if (!Array.isArray(items)) throw new Error('Unexpected printer list.')
  return items
}

export async function savePrinter(input: PrinterInput, id?: string) {
  await request(id ? '/' + id : '', id ? 'PATCH' : 'POST', input)
}

export async function archivePrinter(id: string) {
  await request('/' + id + '/archive', 'POST')
}
