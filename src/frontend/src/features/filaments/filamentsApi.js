async function request(path, method = 'GET', data) {
    const response = await fetch('/api/v1/filaments' + path, {
        method,
        headers: data ? { 'Content-Type': 'application/json' } : {},
        body: data && JSON.stringify(data),
        signal: AbortSignal.timeout(10000),
    });
    if (!response.ok) {
        if (response.status === 400)
            throw new Error('Check the spool details, price and weights.');
        if (response.status === 409)
            throw new Error('Archived spools are read-only.');
        if (response.status === 404)
            throw new Error('Spool not found. Refresh the list.');
        throw new Error('The filament service is unavailable.');
    }
    return response;
}
export async function listSpools(archived) {
    const result = await (await request('?archived=' + archived)).json();
    if (!Array.isArray(result?.items))
        throw new Error('Invalid inventory response.');
    return result;
}
export function saveSpool(input, id) {
    return id ? request('/' + id + '/details', 'PUT', input.details) : request('', 'POST', input);
}
export function archiveSpool(id) {
    return request('/' + id + '/archive', 'POST');
}
