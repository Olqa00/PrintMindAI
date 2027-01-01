// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react'
import { PhotoPanel } from './PhotoPanel'
import { Uploader } from './Uploader'
import type { Library, Photo } from './mediaApi'

const data: Library = {
  archived: [], projects: [], jobs: [], images: [],
  limits: { maxBytes: 26214400, maxPixels: 50000000, maxFiles: 10 },
}

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

it('blocks excessive selections and reports individual upload failures', async () => {
  // Arrange
  const done = vi.fn()
  const fetcher = vi.fn().mockResolvedValueOnce(new Response()).mockResolvedValueOnce(new Response(null, { status: 400 }))
  vi.stubGlobal('fetch', fetcher)
  render(<Uploader data={data} busy={false} setBusy={vi.fn()} done={done} />)
  const input = screen.getByLabelText('Choose photos')
  const file = new File(['test'], 'photo.png', { type: 'image/png' })

  // Act
  fireEvent.change(input, { target: { files: Array(11).fill(file) } })

  // Assert
  screen.getByText('Select at most 10 images.')
  expect(fetcher).not.toHaveBeenCalled()

  // Act
  fireEvent.change(input, { target: { files: [file, file] } })
  fireEvent.click(screen.getByRole('checkbox'))
  fireEvent.click(screen.getByText('Upload photos'))

  // Assert
  await waitFor(() => expect(done).toHaveBeenCalledWith('Uploaded 1 of 2 photos.', [expect.stringContaining('photo.png')]))
  expect(fetcher).toHaveBeenCalledTimes(2)
  expect(screen.queryByText('Upload photos')).toBeNull()
  expect(screen.queryByRole('status')).toBeNull()
})

it('requires a separate permanent deletion confirmation in trash', async () => {
  // Arrange
  HTMLDialogElement.prototype.showModal ??= function () { this.open = true }
  HTMLDialogElement.prototype.close ??= function () { this.open = false }
  const fetcher = vi.fn().mockResolvedValue(new Response(null, { status: 204 }))
  vi.stubGlobal('fetch', fetcher)
  const photo: Photo = {
    name: 'clip.png', id: 'asset', projectId: null, jobId: null, createdAtUtc: '2026-01-01',
    trashedAtUtc: '2026-01-02', isCover: false, purging: false,
    versions: (['Original', 'Thumbnail'] as const).map(kind => ({
      id: kind, kind, createdAtUtc: '2026-01-01', width: 10, height: 10, bytes: 100, mediaType: 'image/png',
    })),
  }
  render(<PhotoPanel data={data} photo={photo} saved={vi.fn()} close={vi.fn()} />)

  // Act
  fireEvent.click(screen.getByText('Delete permanently'))

  // Assert
  expect(fetcher).not.toHaveBeenCalled()

  // Act
  fireEvent.click(screen.getByText('Confirm permanent deletion'))

  // Assert
  await waitFor(() => expect(fetcher).toHaveBeenCalledWith('/api/v1/images/asset?confirmed=true', expect.objectContaining({ method: 'DELETE' })))
})
