// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { adjust, centered, initial } from './canvas'
import { BackgroundEditor } from './BackgroundEditor'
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
  vi.restoreAllMocks()
  vi.unstubAllGlobals()
  localStorage.clear()
})

it('reopens the packed selection and submits only after approval', async () => {
  // Arrange
  const start: Version = { ...original, kind: 'Edited', id: 'bg', background: {
    style: 'Minimalist', variant: 0, sourceId: null, maskWidth: 3, maskHeight: 1,
  } }
  vi.stubGlobal('Image', class {
    naturalWidth = 3
    naturalHeight = 1
    async decode() {}
  })
  const fetcher = vi.fn().mockResolvedValueOnce(new Response(Uint8Array.of(5))).mockResolvedValueOnce(new Response())
  vi.stubGlobal('fetch', fetcher)
  const gradient = () => ({ addColorStop: vi.fn() })
  vi.spyOn(HTMLCanvasElement.prototype, 'getContext').mockReturnValue({
    canvas: { width: 3, height: 1 }, clearRect: vi.fn(), drawImage: vi.fn(), fillRect: vi.fn(),
    getImageData: () => ({ data: new Uint8ClampedArray(12) }), putImageData: vi.fn(),
    createLinearGradient: gradient, createRadialGradient: gradient, beginPath: vi.fn(), fill: vi.fn(), arc: vi.fn(),
  } as unknown as CanvasRenderingContext2D)
  const saved = vi.fn()
  render(<BackgroundEditor photo={photo} photos={[]} start={start} close={vi.fn()} setBusy={vi.fn()} saved={saved} />)

  // Act
  fireEvent.click(await screen.findByText('Invert'))
  fireEvent.click(screen.getByText('Undo'))
  fireEvent.click(screen.getByText('Approve mask'))
  fireEvent.click(screen.getByLabelText('Studio 2'))

  // Assert
  expect(fetcher).toHaveBeenCalledTimes(1)
  expect(fetcher.mock.calls[0][0]).toBe('/api/v1/images/test/versions/bg/mask')

  // Act
  fireEvent.click(screen.getByText('Save for review'))

  // Assert
  expect(fetcher.mock.calls[1][0]).toBe('/api/v1/images/test/backgrounds')
  expect(JSON.parse(fetcher.mock.calls[1][1].body)).toEqual({
    approved: true, height: 1, mask: 'BQ==', sourceId: null, style: 'Studio', variant: 1, width: 3,
  })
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
  render(<Versions photo={photo} edit={vi.fn()} reopen={vi.fn()} run={run} />)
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
