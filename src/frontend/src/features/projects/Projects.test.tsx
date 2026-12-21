// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { ProjectsPage } from './ProjectsPage'
import { ProjectForm } from './ProjectForm'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const project = { id: 'a', details: { title: 'Clip', status: 'Idea', design: 'Remix', source: 'MakerWorld',
  author: 'Alex', attachmentNames: ['clip.stl'], modelUrl: 'https://makerworld.com/model', originalUrl: 'javascript:alert(1)' } }

function fill(label: string, value: string) {
  fireEvent.change(screen.getByLabelText(label), { target: { value } })
}

it('sends filenames and only includes original attribution for remixes', () => {
  // Arrange
  const save = vi.fn()
  render(<ProjectForm busy={false} close={vi.fn()} save={save}/>)

  // Act
  fill('Title', ' Clip ')
  fill('Design', 'Remix')
  fill('Original model URL', 'https://example.org/model')
  fill('Attachment names', 'a.stl\nb.stl')
  fireEvent.click(screen.getByText('Save project'))

  // Assert
  expect(save).toHaveBeenCalledWith(expect.objectContaining({ title: 'Clip', attachmentNames: ['a.stl', 'b.stl'],
    originalUrl: 'https://example.org/model' }))

  // Act
  fill('Design', 'MyDesign')
  fireEvent.click(screen.getByText('Save project'))

  // Assert
  expect(save.mock.lastCall?.[0].originalUrl).toBeNull()
})

it('combines author, status and source filters and clears them', async () => {
  // Arrange
  vi.stubGlobal('fetch', async () => Response.json([project]))
  render(<ProjectsPage/>)
  await screen.findByText('Clip')

  // Act
  fill('Search projects', 'alex')
  fill('Filter by status', 'Idea')
  fill('Filter by source', 'MakerWorld')

  // Assert
  expect(screen.getByText('Clip')).toBeTruthy()

  // Act
  fill('Filter by source', 'Other')
  fireEvent.click(screen.getByText('Clear filters'))

  // Assert
  expect(screen.getByText('Clip')).toBeTruthy()
})

it('recovers from a failed load and hides edits in the archive', async () => {
  // Arrange
  const fetch = vi.fn().mockResolvedValueOnce(new Response(null, { status: 500 }))
    .mockResolvedValueOnce(Response.json([])).mockResolvedValueOnce(Response.json([project]))
  vi.stubGlobal('fetch', (path: string) => path === '/api/v1/images' ? Promise.resolve(Response.json([])) : fetch(path))
  render(<ProjectsPage/>)

  // Act
  fireEvent.click(await screen.findByText('Retry'))

  // Assert
  await screen.findByText('No projects yet')

  // Act
  fireEvent.click(screen.getByText('Archived'))

  // Assert
  await screen.findByText('Clip')
  expect(fetch.mock.lastCall?.[0]).toBe('/api/v1/projects?archived=true')
  expect(screen.queryByText('Edit')).toBeNull()
})

it('shows only safe external links and isolates the new tab', async () => {
  // Arrange
  vi.stubGlobal('fetch', async () => Response.json([project]))
  // jsdom lacks the native dialog lifecycle.
  HTMLDialogElement.prototype.showModal = function () { this.open = true }
  HTMLDialogElement.prototype.close = function () { this.open = false }
  render(<ProjectsPage/>)

  // Act
  fireEvent.click(await screen.findByText('Details'))

  // Assert
  expect(screen.getByRole('link').getAttribute('rel')).toBe('noopener noreferrer')
  expect(screen.getByText('clip.stl')).toBeTruthy()
})

it.each(['paste', 'drop'])('stages a local photo via %s until save', action => {
  // Arrange
  const save = vi.fn()
  const file = new File(['photo'], 'print.png', { type: 'image/png' })
  vi.stubGlobal('URL', { createObjectURL: () => 'blob:preview', revokeObjectURL: vi.fn() })
  render(<ProjectForm busy={false} close={vi.fn()} save={save}/>)
  fill('Title', 'Clip')
  const field = screen.getByLabelText('Title')

  // Act
  if (action === 'paste') fireEvent.paste(field, { clipboardData: { files: [file] } })
  else fireEvent.drop(field, { dataTransfer: { files: [file] } })

  // Assert
  expect(save).not.toHaveBeenCalled()
  expect(screen.getByAltText('Selected project photo')).toBeTruthy()
  fireEvent.click(screen.getByText('Save project'))
  expect(save).toHaveBeenCalledWith(expect.objectContaining({ title: 'Clip' }), file)
})

it('rejects dropped documents', () => {
  // Arrange
  render(<ProjectForm busy={false} close={vi.fn()} save={vi.fn()}/>)

  // Act
  fireEvent.drop(screen.getByLabelText('Title'), { dataTransfer: { files: [new File(['x'], 'x.html')] } })

  // Assert
  expect(screen.getByRole('alert').textContent).toContain('Choose one')
})
