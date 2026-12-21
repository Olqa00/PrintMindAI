// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { adjust, centered, initial } from './canvas'
import { Editor } from './Editor'
import { Versions } from './Versions'
import type { Photo, Version } from './mediaApi'

const original: Version = {
  id: 'original', kind: 'Original', width: 100, height: 80, mediaType: 'image/png', bytes: 100, createdAtUtc: '2026-01-01',
}
const photo: Photo = {
  id: 'test', name: 'clip.png', isCover: false, projectId: 'project', jobId: null, purging: false,
  createdAtUtc: '2026-01-01', trashedAtUtc: null, versions: [original, {
    ...original, id: 'v1', kind: 'Edited', status: 'Pending', recipe: initial(100, 80),
  }],
}

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
  localStorage.clear()
})

it('matches the server adjustment example and preserves alpha', () => {
  // Arrange
  const pixels = new Uint8ClampedArray([255, 0, 0, 80])

  // Act
  adjust(pixels, { contrast: 0, brightness: 20, saturation: -100, temperature: 0 })

  // Assert
  expect([...pixels]).toEqual([105, 105, 105, 80])
  expect(centered(100, 80, 1)).toEqual({ x: 10, y: 0, width: 80, height: 80 })
})

it('gates approval on viewing the render and hides export until approval', () => {
  // Arrange
  const run = vi.fn()
  render(<Versions photo={photo} edit={vi.fn()} run={run} />)
  const approve = screen.getByText('Approve final render')

  // Act
  fireEvent.click(approve)

  // Assert
  expect(run).not.toHaveBeenCalled()
  expect(screen.queryByText('Export approved photo')).toBeNull()

  // Act
  fireEvent.load(screen.getByAltText('Final PNG'))
  fireEvent.click(approve)

  // Assert
  expect(run).toHaveBeenCalledWith('/versions/v1/approve', 'Version approved.')
})

it('restores geometry through undo and redo and saves only color preset data', async () => {
  // Arrange
  vi.stubGlobal('requestAnimationFrame', () => 1)
  vi.stubGlobal('cancelAnimationFrame', vi.fn())
  vi.stubGlobal('Image', class {
    naturalWidth = 100
    naturalHeight = 80
    onload?: () => void
    set src(source: string) { if (source) queueMicrotask(() => this.onload?.()) }
  })
  render(<Editor photo={photo} close={vi.fn()} saved={vi.fn()} />)

  // Act
  fireEvent.click(await screen.findByText('1:1'))
  fireEvent.click(screen.getByText('Undo'))

  // Assert
  screen.getByText(/Output 100 × 80/)

  // Act
  fireEvent.click(screen.getByText('Redo'))
  fireEvent.change(screen.getByLabelText('New preset name'), { target: { value: 'Studio' } })
  fireEvent.click(screen.getByText('Save preset'))

  // Assert
  screen.getByText(/Output 80 × 80/)
  expect(JSON.parse(localStorage.getItem('printmind.Color.v1')!)).toEqual([{ name: 'Studio', value: initial(1, 1).adjustment }])
})
