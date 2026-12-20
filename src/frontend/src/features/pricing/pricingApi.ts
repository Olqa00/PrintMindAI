import { listSpools } from '../filaments/filamentsApi'
import { request, type Job } from '../jobs/jobsApi'
import { listPrinters } from '../printers/printersApi'
import { listProjects } from '../projects/projectsApi'

export const endpoint = 'cost-estimates'
export type Rates = {
  currency: string
  laborRate: number | null
  printerId: string | null
  tariff: number | null
  wearRate: number | null
}

export type Calculation = Rates & {
  actual: boolean
  copies: number
  extras: number
  jobId: string | null
  laborMinutes: number
  materials: { grams: number, weightGrams: number, price: number | null, currency: string, spoolId: string | null }[]
  method: string
  minutes: number
  packaging: number
  percent: number
  watts: number | null
}

export type Result = {
  energy: number | null
  knownCost: number
  labor: number | null
  materials: (number | null)[]
  missing: string[]
  sale: number | null
  unitCost: number | null
  unitSale: number | null
  wear: number | null
}

export type Snapshot = { id: string, createdAtUtc: string, input: Calculation, result: Result }

export async function loadPricing() {
  const [jobs, printers, archivedPrinters, projects, archivedProjects, stock, archivedStock, rates, history] =
    await Promise.all([request<Job[]>('jobs'), listPrinters(false), listPrinters(true), listProjects(false),
      listProjects(true), listSpools(false), listSpools(true), request<Rates[]>(endpoint + '/settings'), request<Snapshot[]>(endpoint)])
  return {
    jobs, printers: [...printers, ...archivedPrinters], projects: [...projects, ...archivedProjects],
    spools: [...stock.items, ...archivedStock.items], rates, history,
  }
}

export type Data = Awaited<ReturnType<typeof loadPricing>>

export async function pricingRequest<T>(path: string, input: Calculation): Promise<T> {
  const response = await fetch('/api/v1/' + path, {
    method: 'POST', headers: { 'Content-Type': 'application/json' },
    signal: AbortSignal.timeout(15000), body: JSON.stringify(input),
  })
  if (!response.ok) throw new Error('Check job quantities, prices and margin. Refresh if the job changed.')
  return response.json()
}

export async function saveRates(rates: Rates) {
  const response = await fetch('/api/v1/' + endpoint + '/settings', {
    method: 'PUT', headers: { 'Content-Type': 'application/json' },
    signal: AbortSignal.timeout(15000), body: JSON.stringify(rates),
  })
  if (!response.ok) throw new Error('Could not save defaults.')
}
