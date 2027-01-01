import { request, type Job } from '../jobs/jobsApi'
import { listProjects } from '../projects/projectsApi'

export interface Version {
  background?: import('./backgrounds').Background | null
  bytes: number
  createdAtUtc: string
  height: number
  id: string
  kind: 'Original' | 'Thumbnail' | 'Edited'
  recipe?: Recipe | null
  status?: 'Approved' | 'Pending' | 'Rejected' | null
  mediaType: string
  width: number
}

export type Adjustment = { brightness: number, contrast: number, saturation: number, temperature: number }
export type Crop = { x: number, y: number, width: number, height: number }
export type Recipe = {
  adjustment: Adjustment
  crop: Crop
  flipX: boolean
  flipY: boolean
  rotation: number
  width: number
  height: number
}

export interface Photo {
  coverVersionId?: string | null
  createdAtUtc: string
  id: string
  isCover: boolean
  jobId: string | null
  name: string
  projectId: string | null
  purging: boolean
  trashedAtUtc: string | null
  versions: Version[]
}

export type Limits = { maxBytes: number, maxFiles: number, maxPixels: number }
export type Links = { projectId: string | null, jobId: string | null }

export function versionUrl(photo: Photo, versionId: string) {
  return '/api/v1/images/' + photo.id + '/versions/' + versionId
}

export function url(photo: Photo, kind: Version['kind']) {
  return '/api/v1/images/' + photo.id + '/versions/' + photo.versions.find(v => v.kind === kind)!.id
}

export async function library(trash: boolean) {
  const [images, projects, archived, jobs, limits] = await Promise.all([
    request<Photo[]>('images?trash=' + trash), listProjects(false), listProjects(true),
    request<Job[]>('jobs'), request<Limits>('images/limits'),
  ])
  return { images, projects, archived, jobs, limits }
}

export type Library = Awaited<ReturnType<typeof library>>

type Composition = { approved: boolean, height: number, mask: string, sourceId: string | null, style: string, variant: number, width: number }

export async function change(path: string, body?: FormData | Links | Composition, remove = false) {
  const multipart = body instanceof FormData
  const headers: Record<string, string> = { 'X-PrintMind': 'media' }
  if (body && !multipart) headers['Content-Type'] = 'application/json'
  const response = await fetch('/api/v1/images' + path, {
    method: remove ? 'DELETE' : 'POST', headers, signal: AbortSignal.timeout(60000),
    body: multipart ? body : JSON.stringify(body),
  })
  if (response.status === 429) throw new Error('Workspace busy. Wait a moment and retry this photo.')
  if (response.status === 413) throw new Error('Image exceeds the size limit.')
  if (response.status === 400) throw new Error('Check image format, dimensions and project selection.')
  if (response.status === 404 || response.status === 409) throw new Error('Image or selection changed. Refresh and retry.')
  if (!response.ok) throw new Error('Storage unavailable. Check the library before retrying.')
}

export async function upload(file: File, links: Links) {
  const form = new FormData()
  form.append('file', file)
  if (links.projectId) form.append('projectId', links.projectId)
  if (links.jobId) form.append('jobId', links.jobId)
  await change('', form)
}
