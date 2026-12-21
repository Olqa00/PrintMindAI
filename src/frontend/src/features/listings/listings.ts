import { listSpools, type Spool } from '../filaments/filamentsApi'
import { type Job } from '../jobs/jobsApi'
import { listPrinters, type Printer } from '../printers/printersApi'

export const labels = {
  title: ['Title', 'Tytuł'], summary: ['Short description', 'Krótki opis'],
  description: ['Full description', 'Pełny opis'], features: ['Features', 'Cechy'],
  tags: ['Tags', 'Tagi'], printing: ['Printing details', 'Parametry druku'],
  materials: ['Materials', 'Materiały'], assembly: ['Assembly instructions', 'Instrukcja montażu'],
  notes: ['Additional notes', 'Dodatkowe uwagi'],
}

export type Field = keyof typeof labels
export type Content = Record<Field, string>
export const fields = Object.keys(labels) as Field[]
export const limit = (field: Field) => field === 'title' ? 160 : ['summary', 'tags'].includes(field) ? 500 : 4000

export type Revision = {
  draftId: string, version: number, status: 'Draft' | 'InReview' | 'Approved', action: string,
  createdAtUtc: string, content: Content, facts: Content, language: string, platform: string, template: string,
  projectId: string, jobId: string | null, photoIds: string[], author: string | null, license: string | null,
  originalUrl: string | null, modelUrl: string | null
}

export async function listings<T>(path = '', method = 'GET', body?: unknown): Promise<T> {
  const response = await fetch('/api/v1/listings' + path, {
    method, signal: AbortSignal.timeout(15000), body: JSON.stringify(body),
    headers: body ? { 'Content-Type': 'application/json' } : {},
  })
  if (response.status === 409) throw new Error('Draft changed or cannot enter this state. Reopen it from Drafts.')
  if (response.status === 404) throw new Error('Check the project, job and photo links. Archived or removed sources cannot be used.')
  if (response.status === 400) throw new Error('Check field lengths, title and selected photos.')
  if (!response.ok) throw new Error('Service unavailable. Check Drafts before retrying.')
  return response.json()
}

export async function catalog() {
  const [active, archived, current, previous] = await Promise.all([
    listPrinters(false), listPrinters(true), listSpools(false), listSpools(true),
  ])
  return { printers: [...active, ...archived], spools: [...current.items, ...previous.items] }
}

export function jobFacts(job: Job, printers: Printer[], spools: Spool[], pl: boolean) {
  const printer = printers.find(p => p.id === job.plan.printerId)
  const actual = job.result
  const estimate = pl ? 'Szacunek' : 'Estimated'
  const measured = pl ? 'Wynik' : 'Actual'
  const states = { Draft: 'Szkic', Planned: 'Zaplanowany', Printing: 'W trakcie', Completed: 'Ukończony',
    Failed: 'Nieudany', Cancelled: 'Anulowany' }
  const lines = [
    pl ? 'Status wydruku: ' + states[job.status] : 'Print status: ' + job.status,
    printer && [printer.manufacturer, printer.model].join(' '),
    (pl ? 'Liczba sztuk' : 'Copies') + ': ' + job.plan.copies,
    estimate + ': ' + job.plan.estimatedMinutes + ' min',
    actual && measured + ': ' + actual.actualMinutes + ' min',
  ]
  function material(id: string) {
    const data = spools.find(s => s.id === id)?.details
    return data ? [data.manufacturer, data.materialType, data.colorName].join(' ') : (pl ? 'Nieznany' : 'Unknown')
  }
  return {
    printing: lines.filter(Boolean).join('\n'),
    materials: [
      ...job.plan.materials.map(m => estimate + ' · ' + material(m.spoolId) + ' · ' + m.estimatedGrams + ' g'),
      ...(actual?.usage ?? []).map(m => measured + ' · ' + material(m.spoolId) + ' · ' + m.totalGrams + ' g'),
    ].join('\n'),
  }
}
