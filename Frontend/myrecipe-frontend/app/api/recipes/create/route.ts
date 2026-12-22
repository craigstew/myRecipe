const headers = { 'Cache-Control': 'private, no-store' };

export async function POST(request: Request) {
  const authorization = request.headers.get('authorization');
  if (!authorization?.startsWith('Bearer ')) {
    return new Response(null, { status: 401, headers });
  }

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) return new Response(null, { status: 500, headers });

  try {
    const response = await fetch(new URL('/api/recipes/create', baseUrl), {
      method: 'POST',
      headers: {
        Authorization: authorization,
        'Content-Type': 'application/json',
      },
      body: await request.text(),
      signal: request.signal,
    });
    const body = await response.text();
    const contentType = response.headers.get('content-type');
    return new Response(body || null, {
      status: response.status,
      headers: {
        ...headers,
        ...(contentType ? { 'Content-Type': contentType } : {}),
      },
    });
  } catch {
    return new Response(null, { status: 502, headers });
  }
}
