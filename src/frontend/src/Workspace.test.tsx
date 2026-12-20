// @vitest-environment jsdom
import { afterEach, beforeEach, expect, it, vi } from 'vitest'
import { cleanup, fireEvent, render, screen, within } from '@testing-library/react'
import { App } from './App'
import { initializeTheme } from './app/theme'
import { pages } from './app/pages'
import { Input } from './components/ui'

beforeEach(() => {
  history.replaceState(null, '', '/')
  localStorage.clear()
  initializeTheme()
  vi.stubGlobal('fetch', vi.fn(async () => new Response('Healthy')))
})

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

it('remembers the theme and defaults to dark', async () => {
  // Arrange
  render(<App />)

  // Act
  await screen.findByText('API connected')

  // Assert
  expect(document.documentElement.dataset.theme).toBe('dark')

  // Act
  fireEvent.click(screen.getByLabelText('Switch to light mode'))
  initializeTheme()

  // Assert
  expect(document.documentElement.dataset.theme).toBe('light')

  // Act
  fireEvent.click(screen.getByLabelText('Switch to dark mode'))

  // Assert
  expect(document.documentElement.dataset.theme).toBe('dark')
})

it('navigates through every page and focuses the main content', async () => {
  // Arrange
  render(<App />)
  const nav = within(screen.getByRole('navigation'))
  for (const page of pages.slice(1)) {

    // Act
    fireEvent.click(nav.getByText(page.title))

    // Assert
    await screen.findByRole('heading', { name: page.title, level: 1 })
    expect(location.pathname).toBe(page.path)
    expect(nav.getByText(page.title).getAttribute('aria-current')).toBe('page')
    expect(document.activeElement).toBe(screen.getByRole('main'))
  }
})

it('offers a route back from an invalid address', async () => {
  // Arrange
  history.replaceState(null, '', '/missing')
  render(<App />)
  screen.getByRole('heading', { name: 'Page not found' })

  // Act
  fireEvent.click(screen.getByText('Back to dashboard'))

  // Assert
  await screen.findByRole('heading', { name: 'Dashboard' })
})

it('recovers after a failed health check', async () => {
  // Arrange
  vi.mocked(fetch).mockRejectedValueOnce(new Error('offline'))
  render(<App />)
  screen.getByText('Checking API…')

  // Act
  fireEvent.click(await screen.findByLabelText('Retry API connection'))

  // Assert
  await screen.findByText('API connected')
})

it('associates the shared input with its label', () => {
  // Arrange
  render(<Input label="Printer name" />)

  // Act
  const input = screen.getByLabelText('Printer name')

  // Assert
  expect(input.tagName).toBe('INPUT')
})
it('opens mobile navigation and closes it after choosing printers', async () => {
  // Arrange
  render(<App />)
  // jsdom lacks the native dialog methods. Focus trapping and Escape need a browser.
  const menu = document.querySelector('dialog')!
  menu.showModal ??= () => { menu.open = true }
  menu.close ??= () => { menu.open = false }

  // Act
  fireEvent.click(screen.getByLabelText('Open menu'))
  const dialog = screen.getByRole('dialog')
  fireEvent.click(within(dialog).getByText('Printers'))

  // Assert
  await screen.findByRole('heading', { name: 'Printers' })
  expect(screen.queryByRole('dialog')).toBeNull()
})
