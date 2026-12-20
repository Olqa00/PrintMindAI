import { listSpools, type Spool } from '../filaments/filamentsApi'
import { listPrinters } from '../printers/printersApi'
import { listProjects } from '../projects/projectsApi'

export type Plan = {
  copies: number
  estimatedMinutes: number
  materials: { spoolId: string, estimatedGrams: number }[]
  notes: string | null
  printerId: string
  projectId: string
}

export type Job = {
  createdAtUtc: string
  id: string
  plan: Plan
  result: null | {
    actualMinutes: number
    deductStock: boolean
    printedAtUtc: string | null
    usage: { spoolId: string, totalGrams: number, modelGrams?: number, supportGrams?: number, purgeGrams?: number }[]
  }
  status: 'Draft' | 'Planned' | 'Printing' | 'Failed' | 'Completed' | 'Cancelled'
}

export async function request<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  const response = await fetch('/api/v1/' + path, {
    method, signal: AbortSignal.timeout(15000),
    headers: body ? { 'Content-Type': 'application/json' } : {},
    body: JSON.stringify(body),
  })
  if (!response.ok) {
    if (response.status === 409) throw new Error('Check available stock, job status and previous submissions.')
    if (response.status === 404) throw new Error('A selection is unavailable. Refresh and check your catalog.')
    if (response.status === 400) throw new Error('Check the values, including totals and any material breakdown.')
    throw new Error('Service unavailable. Refresh before retrying.')
  }
  return response.json()
}

export async function loadJobs() {
  const [jobs, printers, projects, inventory, oldPrinters, oldProjects, oldInventory] = await Promise.all([
    request<Job[]>('jobs'), listPrinters(false), listProjects(false), listSpools(false),
    listPrinters(true), listProjects(true), listSpools(true),
  ])
  return {
    jobs, printers, projects, spools: inventory.items,
    printerName: (id: string) => [...printers, ...oldPrinters].find(p => p.id === id)?.name ?? id,
    projectName: (id: string) => [...projects, ...oldProjects].find(p => p.id === id)?.details.title ?? id,
    spoolName: (id: string) => {
      const spool = [...inventory.items, ...oldInventory.items].find(s => s.id === id)
      return spool ? label(spool) : id
    },
  }
}

export function label({ id, details }: Spool) {
  return `${details.manufacturer} · ${details.materialType} · ${details.colorName} #${id.slice(0, 8)}`
}

export type Catalog = Awaited<ReturnType<typeof loadJobs>>
export type Submit = (path: string, method?: string, body?: unknown) => void
