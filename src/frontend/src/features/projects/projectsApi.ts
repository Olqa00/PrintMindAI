export const statuses = { Idea: 'Idea', InProgress: 'In progress', ReadyToPrint: 'Ready to print', Completed: 'Completed' }
export const designs = { MyDesign: 'My design', ThirdParty: 'Third-party design', Remix: 'Remix' }
export const sources = { Own: 'Own model', MakerWorld: 'MakerWorld', Printables: 'Printables',
  Thingiverse: 'Thingiverse', Cults3D: 'Cults3D', Other: 'Other' }

export interface Details {
  title: string
  status: keyof typeof statuses | 'Archived'
  design: keyof typeof designs
  source: keyof typeof sources | null
  author: string | null
  license: string | null
  description: string | null
  modelUrl: string | null
  originalUrl: string | null
  attachmentNames: string[]
}

export interface Project {
  id: string
  details: Details
  updatedAtUtc: string
}

export async function request(path: string, method = 'GET', data?: Details) {
  const response = await fetch('/api/v1/projects' + path, {
    method, signal: AbortSignal.timeout(10000),
    headers: data ? { 'Content-Type': 'application/json' } : {},
    body: data && JSON.stringify(data),
  })
  if (response.status === 400) {
    const problem = await response.json()
    const first = Object.values(problem.errors ?? {}).flat()[0]
    throw new Error(typeof first === 'string' ? first : 'Check the project details.')
  }
  if (response.status === 409) throw new Error('Archived projects are read-only.')
  if (!response.ok) throw new Error('Could not access the project. Refresh and try again.')
  return response
}

export async function listProjects(archived: boolean): Promise<Project[]> {
  const result = await (await request('?archived=' + archived)).json()
  if (!Array.isArray(result)) throw new Error('Invalid catalog response.')
  return result
}
