// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { SpoolForm } from './SpoolForm'
import { FilamentsPage } from './FilamentsPage'
import { InventoryList } from './InventoryList'
import { saveSpool, type Spool } from './filamentsApi'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const spool: Spool = {
  id: '00000000-1111-2222-3333-444444444444', initialWeightGrams: 500, remainingWeightGrams: 100,
  remainingPercentage: 20, archivedAtUtc: null, costPerKilogram: null, stock: 'low',
  details: { manufacturer: 'Custom', materialType: 'PLA', colorName: 'Mint', currency: 'PLN',
    productLine: null, purchasePrice: null, colorHex: null, openedAt: null, storageLocation: null,
    lowStockThresholdGrams: 100 },
}

function fill(label: string, value: string) {
  fireEvent.change(screen.getByLabelText(label), { target: { value } })
}

function setup() {
  const save = vi.fn()
  render(<SpoolForm save={save} close={vi.fn()} busy={false} />)
  fill('Manufacturer', 'Custom')
  fill('Material', 'Special blend')
  fill('Color name', 'Mint')
  fill('Initial net weight (g)', '750')
  return save
}

it('accepts custom values and defaults to full mass, PLN and server threshold', () => {
  // Arrange
  const save = setup()

  // Act
  fireEvent.click(screen.getByText('Save spool'))

  // Assert
  expect(save.mock.calls[0][0]).toMatchObject({
    remainingWeightGrams: 750, details: { materialType: 'Special blend', currency: 'PLN',
      lowStockThresholdGrams: null, purchasePrice: null },
  })
})

it('rejects excess mass and accepts a zero balance with an individual threshold', () => {
  // Arrange
  const save = setup()

  // Act
  fill('Remaining (g)', '751')
  fireEvent.click(screen.getByText('Save spool'))

  // Assert
  screen.getByRole('alert')
  expect(save).not.toHaveBeenCalled()

  // Act
  fill('Remaining (g)', '0')
  fill('Low stock at (g)', '80')
  fill('Currency', 'EUR')
  fireEvent.click(screen.getByText('Save spool'))

  // Assert
  expect(save.mock.calls[0][0]).toMatchObject({ remainingWeightGrams: 0,
    details: { currency: 'EUR', lowStockThresholdGrams: 80 } })
})

it('sends only metadata on edit', async () => {
  // Arrange
  const fetcher = vi.fn().mockResolvedValue(new Response())
  vi.stubGlobal('fetch', fetcher)

  // Act
  await saveSpool(spool, spool.id)

  // Assert
  expect(fetcher.mock.calls[0][1].method).toBe('PUT')
  expect(JSON.parse(fetcher.mock.calls[0][1].body)).toEqual(spool.details)
})

it('combines filters, preserves overall totals and clears filters', () => {
  // Arrange
  const second: Spool = { ...spool, id: 'other', stock: 'available', remainingWeightGrams: 500,
    remainingPercentage: 100, details: { ...spool.details, colorName: 'Blue', materialType: 'PETG' } }
  render(<InventoryList archived={false} open={vi.fn()} data={{ items: [spool, second],
    remainingGrams: 600, lowCount: 1, emptyCount: 0 }} />)

  // Act
  fill('Search spools', 'CUSTOM mint')
  fill('Filter by material', 'PLA')
  fill('Filter by stock', 'low')

  // Assert
  screen.getByText('Showing 1 of 2 spools')
  screen.getByText('600 g')

  // Act
  fill('Filter by stock', 'available')
  fireEvent.click(screen.getByText('Clear filters'))

  // Assert
  screen.getByText('Showing 2 of 2 spools')
})

it('handles an unavailable inventory and retries', async () => {
  // Arrange
  vi.stubGlobal('fetch', vi.fn().mockRejectedValueOnce(new Error('offline'))
    .mockResolvedValueOnce(Response.json({ items: [] })))
  render(<FilamentsPage />)

  // Act
  fireEvent.click(await screen.findByText('Retry'))

  // Assert
  await screen.findByText('No spools yet')
})
