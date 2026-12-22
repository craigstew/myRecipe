const headers = { 'Cache-Control': 'private, no-store' };

export async function GET(request: Request) {
  const authorization = request.headers.get('authorization');
  if (!authorization?.startsWith('Bearer ')) {
    return new Response(null, { status: 401, headers });
  }

  const userId = new URL(request.url).searchParams.get('userId');
  if (!userId || !/^\d+$/.test(userId)) {
    return new Response(null, { status: 400, headers });
  }

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) return new Response(null, { status: 500, headers });

  try {
    const response = await fetch(
      new URL(`/api/profile/${userId}/recipes`, baseUrl),
      {
        headers: { Authorization: authorization },
        cache: 'no-store',
        signal: request.signal,
      },
    );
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
