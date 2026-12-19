export async function checkApi() {
    try {
        const response = await fetch('/health', { signal: AbortSignal.timeout(5000), cache: 'no-store' });
        return response.ok && await response.text() === 'Healthy';
    }
    catch {
        return false;
    }
}
