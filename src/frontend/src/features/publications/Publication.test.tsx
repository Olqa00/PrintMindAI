// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import type { Library } from '../creator-studio/mediaApi'
import type { Revision } from '../listings/listings'
import { Publication } from './Publication'
import { checks, reorder } from './publicationApi'

const row = {
  draftId: 'draft', projectId: 'project', photoIds: ['a', 'b'], version: 3, status: 'Approved',
  language: 'en', template: 'Simulated v1', platform: 'MakerWorld', author: null, license: null,
  originalUrl: null, modelUrl: null,
  content: { title: 'Clip', description: 'Printable', assembly: '', notes: '', features: '', tags: '',
    printing: '', materials: '', summary: '' },
} as Revision
const data = {
  projects: [{ id: 'project', details: { design: 'MyDesign', author: null, license: null, originalUrl: null, modelUrl: null } }],
  images: ['a', 'b'].map(id => ({
    id, name: id + '.png', projectId: 'project', versions: [
      { id: id + 'original', kind: 'Original' }, { id: id + 'pending', kind: 'Edited', status: 'Pending' },
      { id: id + 'edit', kind: 'Edited', status: 'Approved' },
    ],
  })),
} as unknown as Library

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

it('changes the cover without mutating the old selection', () => {
  // Arrange
  const items = data.images.map(p => ({ id: p.id, versionId: p.versions[0].id }))

  // Act
  const ordered = reorder(items, 1, 0)

  // Assert
  expect(ordered[0].id).toBe('b')
  expect(items[0].id).toBe('a')
  expect(reorder(items, -1, 0)).toEqual(items)
})

it('blocks incomplete attribution and a missing cover', () => {
  // Arrange
  const other = { ...data, projects: data.projects.map(p => ({ ...p, details: { ...p.details, design: 'Remix' as const } })) }

  // Act
  const { blocks } = checks(row, other, [])

  // Assert
  expect(blocks).toContain('Choose a cover photo.')
  expect(blocks).toContain('Provide author, source and license in the project.')
})

it('shows only permitted versions and gates downloads after removing all photos', async () => {
  // Arrange
  vi.stubGlobal('fetch', vi.fn().mockResolvedValueOnce(Response.json([row])).mockResolvedValueOnce(Response.json([])))
  render(<Publication data={data}/>)
  await screen.findByText('No exports yet.')
  expect(screen.queryByText(/apending/)).toBeNull()
  expect(screen.getAllByText(/Approved edit/)).toHaveLength(2)

  // Act
  fireEvent.click(screen.getByText('Make cover'))
  expect(screen.getAllByText('Cover · b.png').length).toBeGreaterThan(0)
  fireEvent.click(screen.getAllByText('Remove')[0])
  fireEvent.click(screen.getByText('Remove'))

  // Assert
  expect(screen.getByText('Download APPROVED').hasAttribute('disabled')).toBe(true)
  expect(screen.getByText('Download DRAFT').hasAttribute('disabled')).toBe(false)
})
