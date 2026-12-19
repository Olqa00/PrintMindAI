import { afterEach, expect, it, vi } from 'vitest';
import { checkApi } from './api/healthApi';
afterEach(() => { vi.unstubAllGlobals(); });
it('accepts a healthy API', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('Healthy')));
    expect(await checkApi()).toBe(true);
});
it('handles network failures', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('offline')));
    expect(await checkApi()).toBe(false);
});
it('rejects a fallback HTML page', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('<html></html>')));
    expect(await checkApi()).toBe(false);
});
