// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { comparison, Evaluations } from './Evaluations'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

it('compares by case and metric instead of array position', () => {
  // Arrange
  const listing = { id: 'L01', metric: 'Facts', passed: true, durationMs: 1, failure: null }
  const image = { ...listing, id: 'I01', metric: 'Pixels', passed: false }
  const run = { id: 'a', createdAtUtc: '', suite: 'v1', dataset: 'Synthetic', engines: 'v1', checks: [listing, image] }

  // Act
  const result = comparison(run, { ...run, checks: [{ ...image, passed: true }, { ...listing, passed: false }] })

  // Assert
  expect(result.map(item => item.change)).toEqual(['Fixed', 'Regression'])
})

it('rejects private reports before any upload', async () => {
  // Arrange
  const fetch = vi.fn().mockResolvedValue(Response.json([]))
  vi.stubGlobal('fetch', fetch)
  render(<Evaluations/>)
  await screen.findByText('No reports imported yet.')

  // Act
  const file = { size: 128, text: async () => JSON.stringify({ dataset: 'Private', checks: [] }) }
  fireEvent.change(screen.getByLabelText('Import synthetic results.json'), { target: { files: [file] } })

  // Assert
  expect(await screen.findByRole('alert')).toBeTruthy()
  expect(fetch).toHaveBeenCalledTimes(1)
})
