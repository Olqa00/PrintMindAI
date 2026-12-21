// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react'
import type { Library } from '../creator-studio/mediaApi'
import { Generator } from './Generator'
import { DraftEditor, markdown } from './DraftEditor'
import { jobFacts, type Revision } from './listings'
import type { Job } from '../jobs/jobsApi'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const content = {
  title: 'Clip', summary: '3D print', description: 'Manual', features: '', tags: '', printing: '',
  materials: '', assembly: '', notes: '',
}
const row: Revision = {
  draftId: 'draft', version: 2, status: 'Draft', action: 'Edit', createdAtUtc: '2026-01-01T10:00:00Z',
  content, facts: content, language: 'en', platform: 'MakerWorld', template: 'Simulated v1', projectId: 'project',
  jobId: null, photoIds: ['photo'], author: null, license: null, originalUrl: null, modelUrl: null,
}

it('keeps entered text and omits unknown fields from Polish Markdown', () => {
  // Arrange
  const data = { ...content, description: '<script>text</script>' }

  // Act
  const text = markdown(data, 'pl')

  // Assert
  expect(text).toContain('## Pełny opis')
  expect(text).toContain(data.description)
  expect(text).not.toContain('Materiały')
})

it('distinguishes estimated and actual values without leaking notes', () => {
  // Arrange
  const job: Job = {
    createdAtUtc: '', id: 'job', status: 'Completed',
    plan: { copies: 1, estimatedMinutes: 21, materials: [{ spoolId: 's', estimatedGrams: 12 }],
      notes: 'private', printerId: 'p', projectId: 'project' },
    result: { actualMinutes: 30, deductStock: false, printedAtUtc: null, usage: [{ spoolId: 's', totalGrams: 14 }] },
  }

  // Act
  const result = jobFacts(job, [], [], false)

  // Assert
  expect(result.printing).toContain('Estimated: 21 min')
  expect(result.printing).toContain('Actual: 30 min')
  expect(result.materials).toContain('14 g')
  expect(result.printing).not.toContain('private')
})

it('restores by version without replacing the existing history', async () => {
  // Arrange
  const done = vi.fn()
  const fetch = vi.fn().mockResolvedValueOnce(Response.json([row, { ...row, version: 1 }]))
    .mockResolvedValueOnce(Response.json({ ...row, version: 3 }))
  vi.stubGlobal('fetch', fetch)
  render(<DraftEditor row={row} done={done} regenerate={vi.fn()}/>)
  await screen.findByText('Select an earlier revision')

  // Act
  fireEvent.change(screen.getByRole('combobox'), { target: { value: '1' } })
  fireEvent.click(screen.getByText('Restore v1 as new draft'))

  // Assert
  await waitFor(() => expect(done).toHaveBeenCalledWith(expect.objectContaining({ version: 3 })))
  expect(JSON.parse(fetch.mock.calls[1][1].body)).toEqual({ expectedVersion: 2, restoreVersion: 1 })
})

it('requires explicit confirmation before approval', async () => {
  // Arrange
  const fetch = vi.fn().mockResolvedValueOnce(Response.json([row])).mockResolvedValueOnce(Response.json(row))
  vi.stubGlobal('fetch', fetch)
  render(<DraftEditor row={{ ...row, status: 'InReview' }} done={vi.fn()} regenerate={vi.fn()}/>)
  const button = screen.getByText('Approve locally')
  expect(button.hasAttribute('disabled')).toBe(true)

  // Act
  fireEvent.click(screen.getByRole('checkbox'))
  fireEvent.click(button)

  // Assert
  await waitFor(() => expect(fetch.mock.calls[1][0]).toBe('/api/v1/listings/draft/Approve'))
})

it('submits only selected project photos and entered facts to the local generator', async () => {
  // Arrange
  const fetch = vi.fn().mockResolvedValueOnce(Response.json(row))
  vi.stubGlobal('fetch', fetch)
  const data = {
    projects: [{ id: 'project', details: { title: 'Clip', description: 'Manual' } }],
    jobs: [], images: [
      { id: 'photo', projectId: 'project', name: 'clip.png', versions: [{ id: 'v', kind: 'Thumbnail' }] },
      { id: 'other', projectId: 'another', name: 'other.png' },
    ],
  } as unknown as Library
  const done = vi.fn()
  render(<Generator data={data} done={done}/>)

  // Act
  fireEvent.change(screen.getByLabelText('Language'), { target: { value: 'pl' } })
  fireEvent.change(screen.getByLabelText('Project'), { target: { value: 'project' } })
  fireEvent.click(screen.getByText('clip.png'))
  fireEvent.change(screen.getByLabelText('Materials'), { target: { value: 'PETG' } })
  fireEvent.click(screen.getByText('Generate listing'))

  // Assert
  await waitFor(() => expect(done).toHaveBeenCalledWith(row))
  expect(screen.queryByText('other.png')).toBeNull()
  expect(fetch.mock.calls[0][0]).toBe('/api/v1/listings')
  expect(JSON.parse(fetch.mock.calls[0][1].body)).toMatchObject({
    projectId: 'project', photoIds: ['photo'], language: 'pl', materials: 'PETG', jobId: null,
  })
})
