const headers = { 'Cache-Control': 'private, no-store' };

async function forwardRecipe(
  request: Request,
  { params }: { params: Promise<{ id: string }> },
  method: 'GET' | 'DELETE' | 'PATCH',
) {
  const authorization = request.headers.get('authorization');
  if (!authorization?.startsWith('Bearer ')) {
    return new Response(null, { status: 401, headers });
  }

  const { id } = await params;
  const userId = new URL(request.url).searchParams.get('userId');
  if (!/^\d+$/.test(id) || !userId || !/^\d+$/.test(userId)) {
    return new Response(null, { status: 400, headers });
  }

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) return new Response(null, { status: 500, headers });

  try {
    const response = await fetch(
      new URL(`/api/profile/${userId}/recipe/${id}`, baseUrl),
      {
        method,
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

export function GET(
  request: Request,
  context: { params: Promise<{ id: string }> },
) {
  return forwardRecipe(request, context, 'GET');
}

export function DELETE(
  request: Request,
  context: { params: Promise<{ id: string }> },
) {
  return forwardRecipe(request, context, 'DELETE');
}

export async function PATCH(
  request: Request,
  context: { params: Promise<{ id: string }> },
) {
  const authorization = request.headers.get('authorization');
  if (!authorization?.startsWith('Bearer ')) {
    return new Response(null, { status: 401, headers });
  }

  const { id } = await context.params;
  const userId = new URL(request.url).searchParams.get('userId');
  if (!/^\d+$/.test(id) || !userId || !/^\d+$/.test(userId)) {
    return new Response(null, { status: 400, headers });
  }

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) return new Response(null, { status: 500, headers });

  try {
    const response = await fetch(
      new URL(`/api/profile/${userId}/recipe/${id}`, baseUrl),
      {
        method: 'PATCH',
        headers: {
          Authorization: authorization,
          'Content-Type': 'application/json',
        },
        body: await request.text(),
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
