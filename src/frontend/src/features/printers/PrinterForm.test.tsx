// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { PrinterForm } from './PrinterForm'
import { PrintersPage } from './PrintersPage'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

function fill(label: string, value: string) {
  fireEvent.change(screen.getByLabelText(label), { target: { value } })
}

function form() {
  const submit = vi.fn()
  render(<PrinterForm busy={false} close={vi.fn()} submit={submit} />)
  fill('Printer name', ' Studio ')
  return submit
}

it('uses an editable A1 mini profile with unknown average power', () => {
  // Arrange
  const submit = form()

  // Act
  fireEvent.change(screen.getByRole('combobox'), { target: { value: 'mini' } })

  // Assert
  expect((screen.getByLabelText('Depth') as HTMLInputElement).value).toBe('180')

  // Act
  fill('Depth', '170')
  fireEvent.click(screen.getByText('Save printer'))

  // Assert
  expect(submit).toHaveBeenCalledWith({
    name: 'Studio', manufacturer: 'Bambu Lab', model: 'A1 mini',
    buildVolume: { widthMm: 180, depthMm: 170, heightMm: 180 }, defaultPowerWatts: null,
  })
})

it('validates manual dimensions and accepts decimal power', () => {
  // Arrange
  const submit = form()

  // Act
  fill('Manufacturer', 'Maker')
  fill('Model', 'Printer')
  fill('Width', '0')
  fill('Depth', '200')
  fill('Height', '300')
  fill('Average power (W)', '42.5')
  fireEvent.click(screen.getByText('Save printer'))

  // Assert
  expect(submit).not.toHaveBeenCalled()
  screen.getByRole('alert')

  // Act
  fill('Width', '100')
  fireEvent.click(screen.getByText('Save printer'))

  // Assert
  expect(submit).toHaveBeenCalledWith(expect.objectContaining({ defaultPowerWatts: 42.5 }))
})

it('recovers from a failed list request and switches to the archive', async () => {
  // Arrange
  const fetcher = vi.fn().mockRejectedValueOnce(new Error('offline'))
    .mockImplementation(async () => Response.json([]))
  vi.stubGlobal('fetch', fetcher)
  render(<PrintersPage />)

  // Act
  fireEvent.click(await screen.findByText('Retry'))

  // Assert
  await screen.findByText('No printers yet')

  // Act
  fireEvent.click(screen.getByText('Archived'))

  // Assert
  await screen.findByText('No archived printers')
  expect(fetcher.mock.lastCall?.[0]).toBe('/api/v1/printers?archived=true')
})
