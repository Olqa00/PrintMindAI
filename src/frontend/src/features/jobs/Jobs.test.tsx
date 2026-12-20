// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { FinalizeForm } from './FinalizeForm'
import { JobForm } from './JobForm'
import type { Catalog, Job } from './jobsApi'

afterEach(cleanup)

const data = {
  printers: [{ id: 'p', name: 'Desk' }],
  projects: [{ id: 'c', details: { title: 'Clip' } }],
  spools: [{ id: 's', remainingWeightGrams: 50, details: { manufacturer: 'Maker', materialType: 'PLA', colorName: 'Mint' } }],
  spoolName: () => 'Mint',
} as unknown as Catalog

const draft: Job = {
  id: 'job', status: 'Draft', result: null, createdAtUtc: '2026-01-01T00:00:00Z',
  plan: { copies: 3, estimatedMinutes: 25, notes: null, printerId: 'p', projectId: 'c',
    materials: [{ spoolId: 's', estimatedGrams: 60 }] },
}

it('warns without blocking a shortage or multiplying whole-run estimates', () => {
  // Arrange
  const submit = vi.fn()
  render(<JobForm data={data} job={draft} submit={submit} />)

  // Act
  fireEvent.click(screen.getByText('Save changes'))

  // Assert
  expect(screen.getByRole('alert').textContent).toContain('50 g')
  expect(submit).toHaveBeenCalledWith('jobs/job', 'PUT', { ...draft.plan, notes: '' })
})

it('requires confirmation and sends the explicit historical choice', () => {
  // Arrange
  const submit = vi.fn()
  render(<FinalizeForm data={data} job={draft} submit={submit} />)
  fireEvent.click(screen.getByText('Record a past print'))
  fireEvent.change(screen.getByLabelText('Actual minutes'), { target: { value: '12' } })
  fireEvent.change(screen.getByLabelText('Total grams'), { target: { value: '15' } })
  fireEvent.change(screen.getByLabelText('Past print date and time'), { target: { value: '2025-01-01T12:00' } })
  fireEvent.change(screen.getByLabelText(/Stock accounting/), { target: { value: 'no' } })

  // Act
  fireEvent.click(screen.getByText('Save final result'))
  fireEvent.click(screen.getByLabelText('Confirm final result and stock choice'))
  fireEvent.click(screen.getByText('Save final result'))

  // Assert
  expect(submit).toHaveBeenCalledTimes(1)
  expect(submit).toHaveBeenCalledWith('jobs/job/finalize', 'POST', expect.objectContaining({
    confirmed: true, deductStock: false, actualMinutes: 12, usage: [{ spoolId: 's', totalGrams: 15 }],
  }))
})
