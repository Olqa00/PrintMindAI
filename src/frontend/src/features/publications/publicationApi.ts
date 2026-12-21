import type { Revision } from '../listings/listings'
import type { Library } from '../creator-studio/mediaApi'

export type Choice = { id: string, versionId: string }
export type Selection = {
  draft: boolean, version: number, photos: Choice[], format: string, quality: number,
  maxEdge: number | null, output: string
}
export type HistoryItem = { id: string, createdAtUtc: string, language: string, platform: string, selection: Selection }

export function checks(row: Revision, data: Library, photos: Choice[]) {
  const project = data.projects.find(p => p.id === row.projectId)?.details
  const blocks: string[] = []
  const warnings: string[] = []
  if (!project) blocks.push('An active project is required.')
  if (row.status !== 'Approved') blocks.push('Approve the current revision in Drafts.')
  if (!row.content.title.trim() || !row.content.description.trim()) blocks.push('Complete the title and description.')
  if (!photos.length) blocks.push('Choose a cover photo.')
  if (!row.content.printing.trim()) warnings.push('Print settings unspecified.')
  if (project && (row.author !== project.author || row.license !== project.license ||
      row.originalUrl !== project.originalUrl || row.modelUrl !== project.modelUrl))
    blocks.push('Attribution changed. Regenerate and approve a new draft.')
  if (project && project.design !== 'MyDesign') {
    const link = project.design === 'Remix' ? row.originalUrl : row.modelUrl || row.originalUrl
    if (!row.author || !link || !row.license) blocks.push('Provide author, source and license in the project.')
  } else if (!row.license) warnings.push('License unspecified.')
  return { blocks, warnings }
}

export function reorder(items: Choice[], from: number, to: number) {
  if (from < 0 || from >= items.length || to < 0 || to >= items.length) return items
  const next = [...items]
  const [moved] = next.splice(from, 1)
  next.splice(to, 0, moved)
  return next
}

export async function download(id: string, selection: Selection) {
  const response = await fetch('/api/v1/listings/' + id + '/exports', {
    method: 'POST', signal: AbortSignal.timeout(120000), body: JSON.stringify(selection),
    headers: { 'X-PrintMind': 'publication', 'Content-Type': 'application/json' },
  })
  if (response.status === 400) throw new Error('Check image choices, size and settings. ZIP limit is 256 MiB.')
  if (response.status === 409 || response.status === 404) throw new Error('Refresh and check the revision, attribution and photo availability.')
  if (!response.ok) throw new Error('Export unavailable. Check history before retrying.')
  const url = URL.createObjectURL(await response.blob())
  const link = document.createElement('a')
  link.download = response.headers.get('Content-Disposition')?.match(/filename="?([a-z0-9.-]+)/i)?.[1] ??
    (selection.draft ? 'DRAFT' : 'APPROVED') + '.' + (['tags', 'attribution'].includes(selection.output) ? 'txt' : selection.output)
  link.href = url
  link.click()
  setTimeout(() => URL.revokeObjectURL(url), 30000)
}
