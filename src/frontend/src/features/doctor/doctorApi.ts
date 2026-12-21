import type { Job } from '../jobs/jobsApi'
import type { Photo } from '../creator-studio/mediaApi'

export const categories = {
  Unknown: 'Unknown / multiple symptoms', Bridging: 'Bridging issues', ElephantFoot: "Elephant’s foot",
  LayerSeparation: 'Layer separation', LayerShifting: 'Layer shifting', OverExtrusion: 'Over-extrusion',
  PoorBedAdhesion: 'Poor bed adhesion', Stringing: 'Stringing', Supports: 'Support issues',
  SurfaceDefects: 'Surface bumps', UnderExtrusion: 'Under-extrusion', Warping: 'Warping', ZBanding: 'Z-banding',
}
export const numbers = {
  nozzleDiameter: 'Nozzle diameter (mm)', layerHeight: 'Layer height (mm)', nozzleTemperature: 'Nozzle (°C)',
  bedTemperature: 'Bed (°C)', speed: 'Print speed (mm/s)', retraction: 'Retraction (mm)',
  cooling: 'Cooling (%)', infill: 'Infill (%)',
}
export const texts = { printer: 'Printer', material: 'Material', bedType: 'Build plate', slicer: 'Slicer',
  drying: 'Filament drying', context: 'Additional context' }

export type Settings = Record<string, string | boolean | number | null>
export type CaseInput = {
  category: keyof typeof categories, jobId: string | null, photoIds: string[], language: 'en' | 'pl',
  mode: 'Rules' | 'Simulation', photoAssessment: string, symptoms: string, settings: Settings,
}
export type CaseRow = {
  caseId: string, version: number, status: string, action: string, createdAtUtc: string, input: CaseInput,
  changes: string | null, outcome: string | null, feedback: string | null,
  report: { method: string, observation: string, hypotheses: string[], evidence: string,
    uncertainty: string, missing: string[], checks: string[], nextAttempt: string, source: string | null },
}

export function eligible(photo: Photo, job?: Job) {
  return !photo.purging && !photo.trashedAtUtc && (!job ||
    ((!photo.jobId || photo.jobId === job.id) && (!photo.projectId || photo.projectId === job.plan.projectId)))
}

export function settings(form: FormData) {
  const values: Settings = {}
  for (const key of Object.keys(texts)) values[key] = String(form.get(key) ?? '').trim() || null
  for (const key of Object.keys(numbers)) values[key] = form.get(key) ? Number(form.get(key)) : null
  values.supports = form.get('supports') ? form.get('supports') === 'yes' : null
  return values
}

export async function doctor<T>(path = '', body?: unknown): Promise<T> {
  const response = await fetch('/api/v1/diagnoses' + path, {
    method: body ? 'POST' : 'GET', signal: AbortSignal.timeout(15000),
    headers: body ? { 'Content-Type': 'application/json', 'X-PrintMind': 'doctor' } : {},
    body: body ? JSON.stringify(body) : undefined,
  })
  if (response.status === 409) throw new Error('Case changed. Reload the case before retrying.')
  if (response.status === 404) throw new Error('Case, job or selected photos unavailable. Refresh and check your selection.')
  if (response.status === 400) throw new Error('Check settings, required fields and photo selection.')
  if (response.status === 503) {
    const problem = await response.json()
    const reason = ({ Refused: 'Simulation refused.', TimedOut: 'Simulation timed out.',
      InvalidResponse: 'Invalid simulation response.' } as Record<string, string>)[problem.title]
    throw new Error((reason || 'Simulation unavailable.') + ' Try local rules.')
  }
  if (!response.ok) throw new Error('Service unavailable. Check history before retrying.')
  return response.json()
}
