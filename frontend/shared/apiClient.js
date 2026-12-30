export function queryPath(path, parameters = {}) {
  const query = new URLSearchParams()
  for (const [key, value] of Object.entries(parameters)) {
    if (value !== '' && value != null) query.set(key, String(value))
  }
  return query.size ? `${path}?${query}` : path
}

function parseResponse(text) {
  if (!text) return null
  try {
    return JSON.parse(text)
  } catch {
    return text
  }
}

export function createApiClient(env, { token = () => '', onUnauthorized = () => { } } = {}) {
  const base = String(env.VITE_API_BASE || env.VITE_API_URL || '/api')
    .replace(/\/+$/, '').replace(/\/api\/api$/i, '/api')
  const apiOrigin = /^https?:/i.test(base) ? new URL(base).origin : ''
  const appBase = String(env.BASE_URL || '/').replace(/\/+$/, '')

  function resolveImageUrl(source) {
    let path = String(source?.url ?? source ?? '').trim().replace(/\\/g, '/')
    if (!path || /^(https?:|data:|blob:)/i.test(path)) return path
    path = '/' + path.replace(/^\/+/, '')
    if (/^\/(icons|images|assets|reviews)\//i.test(path)) return appBase + path
    return apiOrigin + path
  }

  async function request(path, { method = 'GET', body, headers = {}, responseType, signal } = {}) {
    const json = body != null && !(body instanceof FormData) && typeof body !== 'string'
    const bearer = token()
    const response = await fetch(`${base}/${path.replace(/^\/+/, '')}`, {
      method, signal, credentials: 'include',
      headers: {
        Accept: responseType === 'blob' ? 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' : 'application/json',
        ...(json ? { 'Content-Type': 'application/json' } : {}),
        ...(bearer ? { Authorization: `Bearer ${bearer}` } : {}),
        ...headers,
      },
      body: json ? JSON.stringify(body) : body,
    })

    if (response.ok && responseType === 'blob') return response.blob()
    const text = await response.text()
    const data = parseResponse(text)
    if (!response.ok) {
      if (response.status === 401 && bearer) onUnauthorized(bearer)
      const message = data?.message || data?.title || (typeof data === 'string' && data) || `HTTP ${response.status}`
      throw Object.assign(new Error(message), { status: response.status, data, body: text })
    }
    return data
  }

  return { request, resolveImageUrl }
}
