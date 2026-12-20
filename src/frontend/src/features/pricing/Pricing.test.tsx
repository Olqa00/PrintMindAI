// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { Calculator } from './Calculator'
import { Breakdown } from './Breakdown'
import type { Calculation, Data, Result } from './pricingApi'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const data: Data = { jobs: [], projects: [], printers: [], spools: [], rates: [], history: [] }
const result: Result = {
  energy: 0, wear: 0, labor: 0, materials: [5], knownCost: 5, unitCost: 5, sale: 5, unitSale: 5, missing: [],
}

it('previews manual input without saving and invalidates a changed preview', async () => {
  // Arrange
  const fetcher = vi.fn().mockResolvedValue({ ok: true, json: async () => result })
  vi.stubGlobal('fetch', fetcher)
  render(<Calculator data={data} currency="PLN" actual={false} printerId={null} updated={vi.fn()} saved={vi.fn()} />)
  const fill = (name: string, value: string) => fireEvent.change(screen.getByLabelText(name), { target: { value } })
  fill('Print minutes', '0')
  fill('Used (g)', '100')
  fill('Full spool (g)', '1000')
  fill('Spool price (PLN)', '50')

  // Act
  fireEvent.click(screen.getByText('Calculate'))
  await screen.findByText('Save snapshot')
  fill('Used (g)', '90')

  // Assert
  expect(fetcher).toHaveBeenCalledTimes(1)
  expect(fetcher.mock.calls[0][0]).toBe('/api/v1/cost-estimates/preview')
  expect(screen.queryByText('Save snapshot')).toBeNull()
})

it('identifies missing costs and hides the price', () => {
  // Arrange
  const input = { currency: 'EUR', materials: [{ grams: 1 }] } as Calculation

  // Act
  render(<Breakdown input={input} result={{ ...result, missing: ['Wear rate'], sale: null, unitSale: null }} />)

  // Assert
  expect(screen.getByRole('alert').textContent).toContain('Wear rate')
  expect(screen.getByText('Sale price').nextElementSibling?.textContent).toBe('—')
})
