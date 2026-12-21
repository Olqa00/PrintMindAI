// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react'
import type { Photo } from '../creator-studio/mediaApi'
import type { Catalog } from '../jobs/jobsApi'
import { CaseForm } from './CaseForm'
import { CaseReport } from './CaseReport'
import { eligible, settings, type CaseRow } from './doctorApi'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const photos = Array.from({ length: 6 }, (_, index) => ({
  id: String(index), name: 'image' + index, versions: [{ id: 'thumbnail', kind: 'Thumbnail' }],
})) as unknown as Photo[]

it('keeps unknown settings separate from zero and false', () => {
  // Arrange
  const form = new FormData()
  form.set('retraction', '0')
  form.set('supports', 'no')

  // Act
  const result = settings(form)

  // Assert
  expect(result).toMatchObject({ retraction: 0, supports: false, nozzleTemperature: null, printer: null })
})

it('rejects mismatched jobs and unavailable photos', () => {
  // Arrange
  const job = { id: 'one', plan: { projectId: 'p' } } as Catalog['jobs'][number]

  // Act
  const filtered = [photos[0], { ...photos[1], jobId: 'other' }, { ...photos[2], purging: true },
    { ...photos[3], projectId: 'unrelated' }].filter(photo => eligible(photo, job))

  // Assert
  expect(filtered).toEqual([photos[0]])
})

it('caps selection at five and resets photo relevance on change', async () => {
  // Arrange
  const saved = vi.fn()
  const fetch = vi.fn().mockResolvedValue(Response.json({ version: 1 }))
  vi.stubGlobal('fetch', fetch)
  render(<CaseForm data={{ jobs: [] } as unknown as Catalog} images={photos} refresh={vi.fn()} saved={saved}/>)

  // Act
  fireEvent.click(screen.getByText('image0'))
  fireEvent.change(screen.getByLabelText('Your assessment of the selected photos'), { target: { value: 'Relevant' } })
  for (let i = 1; i < 5; i++) fireEvent.click(screen.getByText('image' + i))
  fireEvent.change(screen.getByLabelText('What went wrong?'), { target: { value: 'Bands' } })
  fireEvent.click(screen.getByText('Create case'))

  // Assert
  await waitFor(() => expect(saved).toHaveBeenCalled())
  expect(screen.getByText('image5').closest('button')?.disabled).toBe(true)
  expect(JSON.parse(fetch.mock.calls[0][1].body)).toMatchObject({
    expectedVersion: 0, jobId: null, photoAssessment: 'Unknown', photoIds: ['0', '1', '2', '3', '4'],
  })
})

it('records a retest against the displayed revision', async () => {
  // Arrange
  const row = { version: 2, caseId: 'case', input: { language: 'pl', category: 'Unknown', photoIds: [], settings: {} },
    report: { method: 'Simulated v1', hypotheses: [], checks: [], missing: [] } } as unknown as CaseRow
  const fetch = vi.fn().mockResolvedValue(Response.json({ version: 3 }))
  vi.stubGlobal('fetch', fetch)
  const saved = vi.fn()
  render(<CaseReport rows={[row]} images={[]} saved={saved} edit={vi.fn()}/>)

  // Act
  fireEvent.change(screen.getByLabelText('Status'), { target: { value: 'Retesting' } })
  fireEvent.change(screen.getByLabelText('Changes'), { target: { value: 'Checked profile' } })
  fireEvent.click(screen.getByText('Save update'))

  // Assert
  await waitFor(() => expect(saved).toHaveBeenCalled())
  expect(screen.getByText('Nie wskazano przyczyny.')).toBeTruthy()
  expect(JSON.parse(fetch.mock.calls[0][1].body)).toMatchObject({ expectedVersion: 2, changes: 'Checked profile' })
})

it('keeps manually supplied printer and material on independent reanalysis', () => {
  // Arrange
  const initial = { input: { jobId: null, photoIds: ['0'], settings: { printer: 'Example', material: 'PLA' } } } as unknown as CaseRow

  // Act
  render(<CaseForm initial={initial} data={{ jobs: [] } as unknown as Catalog} images={photos} refresh={vi.fn()} saved={vi.fn()}/>)

  // Assert
  expect(screen.getByDisplayValue('Example')).toBeTruthy()
  expect(screen.getByDisplayValue('PLA')).toBeTruthy()
})
