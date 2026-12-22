import { describe, expect, it, vi } from 'vitest';
import { DELETE, GET, POST } from '@/app/api/favourites/route';
import { meal, mockFetch } from './fixtures';

const authorization = 'Bearer example-token';

function request(method: string, query: string, token = authorization) {
  return new Request(`https://app.example.test/api/favourites?${query}`, {
    method,
    headers: token ? { Authorization: token } : {},
  });
}

function list(ids: string[]) {
  return Response.json(ids.map(idMeal => ({ userId: 7, idMeal })));
}

describe('favourites route', () => {
  it.each([
    ['GET', GET, 'userId=7'],
    ['POST', POST, 'recipeId=1'],
    ['DELETE', DELETE, 'recipeId=1'],
  ] as const)('rejects unauthenticated %s requests before contacting the backend', async (method, handle, query) => {
    const fetch = mockFetch();
    const response = await handle(request(method, query, ''));
    expect(response.status).toBe(401);
    expect(response.headers.get('Cache-Control')).toBe('private, no-store');
    expect(fetch).not.toHaveBeenCalled();
  });

  it.each([
    ['GET', GET, 'userId=other'],
    ['POST', POST, 'recipeId='],
    ['DELETE', DELETE, 'recipeId=1/2'],
  ] as const)('rejects invalid IDs on %s', async (method, handle, query) => {
    const fetch = mockFetch();
    expect((await handle(request(method, query))).status).toBe(400);
    expect(fetch).not.toHaveBeenCalled();
  });

  it('fails locally when the backend URL is missing', async () => {
    vi.stubEnv('API_BASE_URL', '');
    const fetch = mockFetch();
    expect((await GET(request('GET', 'userId=7'))).status).toBe(500);
    expect(fetch).not.toHaveBeenCalled();
  });

  it.each([
    ['POST', POST, '/api/recipes/42/favourite'],
    ['DELETE', DELETE, '/api/recipes/42/favourite/delete'],
  ] as const)('forwards %s with the token and treats a repeated change as success', async (method, handle, path) => {
    const fetch = mockFetch()
      .mockResolvedValueOnce(new Response('Changed'))
      .mockResolvedValueOnce(new Response('Already in this state', { status: 409 }));
    const input = request(method, 'recipeId=42');
    for (let attempt = 0; attempt < 2; attempt++) {
      const response = await handle(input);
      expect(response.status).toBe(204);
      expect(await response.text()).toBe('');
    }
    expect(fetch).toHaveBeenCalledWith(new URL(path, 'https://api.example.test'), {
      method, headers: { Authorization: authorization }, signal: input.signal,
    });
  });

  it('preserves a rejected write without exposing the backend error body', async () => {
    mockFetch().mockResolvedValue(new Response('internal detail', { status: 403 }));
    const response = await POST(request('POST', 'recipeId=42'));
    expect(response.status).toBe(403);
    expect(await response.text()).toBe('');
  });

  it('reports a connection failure while removing a favourite', async () => {
    mockFetch().mockRejectedValue(new Error('offline'));
    expect((await DELETE(request('DELETE', 'recipeId=42'))).status).toBe(502);
  });

  it('returns distinct saved IDs in order without fetching the catalogue', async () => {
    const fetch = mockFetch().mockResolvedValueOnce(list(['9', '4', '9']));
    const input = request('GET', 'userId=7&idsOnly');
    const response = await GET(input);
    expect(await response.json()).toEqual(['9', '4']);
    expect(response.headers.get('Cache-Control')).toBe('private, no-store');
    expect(fetch).toHaveBeenCalledTimes(1);
    expect(fetch).toHaveBeenCalledWith(new URL('https://api.example.test/api/users/7/favourites'), {
      headers: { Authorization: authorization }, cache: 'no-store', signal: input.signal,
    });
  });

  it('skips recipe lookups for an empty cookbook', async () => {
    const fetch = mockFetch().mockResolvedValueOnce(list([]));
    const response = await GET(request('GET', 'userId=7'));
    expect(await response.json()).toEqual({ recipes: [], unavailableCount: 0 });
    expect(fetch).toHaveBeenCalledTimes(1);
  });

  it('keeps saved order, looks up missing cards once and counts unavailable meals', async () => {
    const fetch = mockFetch()
      .mockResolvedValueOnce(list(['3', '1', '3', '4', '5', '6', '7']))
      .mockResolvedValueOnce(Response.json([meal(1)]))
      .mockResolvedValueOnce(Response.json([meal(3)]))
      .mockResolvedValueOnce(new Response(null, { status: 404 }))
      .mockResolvedValueOnce(Response.json(meal(99)))
      .mockRejectedValueOnce(new Error('offline'))
      .mockResolvedValueOnce(Response.json(meal(7)));
    const response = await GET(request('GET', 'userId=7'));
    expect(response.status).toBe(200);
    expect(await response.json()).toEqual({
      recipes: [3, 1, 7].map(id => expect.objectContaining({ id: String(id), href: `/recipes/${id}` })),
      unavailableCount: 3,
    });
    const lookups = fetch.mock.calls.slice(2);
    expect(lookups.map(([url]) => new URL(String(url)).pathname)).toEqual([
      '/api/recipes/3', '/api/recipes/4', '/api/recipes/5', '/api/recipes/6', '/api/recipes/7',
    ]);
    for (const [, options] of fetch.mock.calls.slice(1)) {
      expect(new Headers(options?.headers).has('authorization')).toBe(false);
    }
  });

  it('distinguishes deleted recipes from a failed lookup service', async () => {
    const fetch = mockFetch();
    for (const status of [404, 503]) {
      fetch.mockResolvedValueOnce(list(['5']))
        .mockResolvedValueOnce(Response.json([]))
        .mockResolvedValueOnce(new Response(null, { status }));
      const response = await GET(request('GET', 'userId=7'));
      if (status === 404) {
        expect(await response.json()).toEqual({ recipes: [], unavailableCount: 1 });
      } else {
        expect(response.status).toBe(502);
      }
    }
  });

  it('stops on a forbidden cookbook instead of fetching recipe details', async () => {
    const fetch = mockFetch().mockResolvedValue(new Response(null, { status: 403 }));
    expect((await GET(request('GET', 'userId=7'))).status).toBe(403);
    expect(fetch).toHaveBeenCalledTimes(1);
  });

  it('reports a malformed favourites response as a gateway error', async () => {
    mockFetch().mockResolvedValue(Response.json({ error: 'unexpected payload' }));
    expect((await GET(request('GET', 'userId=7'))).status).toBe(502);
  });
});
