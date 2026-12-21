// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { Dashboard } from './Dashboard'
import type { Overview } from './dashboardApi'

const empty: Overview = {
  activity: [], catalog: { activeProjects: 0, alerts: [], printers: [], projects: [], remainingGrams: 0 },
  printing: [], recent: [],
  summary: { completed: 0, cancelled: 0, failed: 0, minutes: 0, grams: 0, cost: null, unpriced: 0, successRate: null },
}

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

it('recovers from errors and requests the selected currency and period', async () => {
  // Arrange
  const fetcher = vi.fn().mockRejectedValueOnce(new Error()).mockImplementation(async () => Response.json(empty))
  vi.stubGlobal('fetch', fetcher)
  render(<MemoryRouter><Dashboard /></MemoryRouter>)

  // Act
  fireEvent.click(await screen.findByText('Retry'))
  await screen.findByText(/No finalized jobs/)
  fireEvent.change(screen.getByLabelText('Activity period'), { target: { value: 'all' } })
  fireEvent.change(screen.getByLabelText('Currency'), { target: { value: 'EUR' } })

  // Assert
  await screen.findByText(/External AI calls are disabled/)
  expect(fetcher.mock.calls.at(-1)?.[0]).toBe('/api/v1/dashboard?period=all&currency=EUR')
  expect(screen.getAllByText('—')).toHaveLength(2)
})

it('shows actual daily totals and distinguishes zero cost from missing data', async () => {
  // Arrange
  vi.stubGlobal('ResizeObserver', class { observe() {} disconnect() {} unobserve() {} })
  const summary = { ...empty.summary, completed: 2, minutes: 60, cost: 0, successRate: 100 }
  vi.stubGlobal('fetch', async () => Response.json({ ...empty, summary, activity: [{ ...summary, date: '2026-03-01' }] }))

  // Act
  render(<MemoryRouter><Dashboard /></MemoryRouter>)
  fireEvent.click(await screen.findByText(/Daily totals/, {}, { timeout: 5000 }))

  // Assert
  screen.getByText('2026-03-01')
  screen.getByText('0.00 PLN')
  screen.getByText('100%')
})
