import { renderToStaticMarkup } from 'react-dom/server'
import { afterEach, expect, it, vi } from 'vitest'
import { checkApi, Screen } from './App'

afterEach(() => { vi.unstubAllGlobals() })

it('renders a verified API status', async () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('Healthy')))
  const html = renderToStaticMarkup(<Screen status={await checkApi()} />)
  expect(html).toContain('PrintMind')
  expect(html).toContain('API connected')
})

it('offers a retry after a network failure', async () => {
  vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('offline')))
  const html = renderToStaticMarkup(<Screen status={await checkApi()} />)
  expect(html).toContain('API unavailable')
  expect(html).toContain('Retry')
})

it('rejects a fallback HTML page', async () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('<html></html>')))
  expect(await checkApi()).toBe('API unavailable')
})
