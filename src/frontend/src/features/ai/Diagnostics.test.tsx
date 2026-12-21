// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { Diagnostics } from './Diagnostics'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

it('runs only an explicit synthetic scenario and labels history', async () => {
  // Arrange
  const fetch = vi.fn().mockResolvedValueOnce(Response.json([])).mockResolvedValueOnce(Response.json({
    id: 'one', mode: 'Simulated', capability: 'Diagnosis', status: 'Refused',
    createdAtUtc: '2026-01-01T10:00:00Z', durationMs: 1,
  }))
  vi.stubGlobal('fetch', fetch)
  render(<Diagnostics/>)
  await screen.findByText('No simulations yet.')

  // Act
  fireEvent.change(screen.getByLabelText('Capability'), { target: { value: 'Diagnosis' } })
  fireEvent.change(screen.getByLabelText('Scenario'), { target: { value: 'Refusal' } })
  fireEvent.click(screen.getByText('Run simulation'))

  // Assert
  expect(await screen.findByText('Refused')).toBeTruthy()
  expect(screen.getByText('Simulated · Diagnosis')).toBeTruthy()
  expect(fetch.mock.calls[1][1].body).toBe(JSON.stringify({ capability: 'Diagnosis', scenario: 'Refusal' }))
})

it('blocks execution while history is unavailable', async () => {
  // Arrange
  vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error()))

  // Act
  render(<Diagnostics/>)

  // Assert
  expect(await screen.findByRole('alert')).toBeTruthy()
  expect(screen.getByText('Run simulation').hasAttribute('disabled')).toBe(true)
})
