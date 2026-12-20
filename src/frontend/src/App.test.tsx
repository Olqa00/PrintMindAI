import { afterEach, expect, it, vi } from 'vitest'
import { checkApi } from './api/healthApi'

afterEach(() => { vi.unstubAllGlobals() })

it('accepts a healthy API', async () => {
  // Arrange
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('Healthy')))

  // Act
  const healthy = await checkApi()

  // Assert
  expect(healthy).toBe(true)
})

it('handles network failures', async () => {
  // Arrange
  vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('offline')))

  // Act
  const healthy = await checkApi()

  // Assert
  expect(healthy).toBe(false)
})

it('rejects a fallback HTML page', async () => {
  // Arrange
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('<html></html>')))

  // Act
  const healthy = await checkApi()

  // Assert
  expect(healthy).toBe(false)
})
