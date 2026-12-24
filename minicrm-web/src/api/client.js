// One small wrapper around fetch, used by every API call.
// It turns the API's ProblemDetails (from your ExceptionHandlingMiddleware)
// into a JavaScript error with a friendly message and the HTTP status.

export class ApiError extends Error {
  constructor(status, message) {
    super(message)
    this.status = status
  }
}

export async function request(path, { method = 'GET', body } = {}) {
  let response
  try {
    response = await fetch(`/api${path}`, {
      method,
      headers: body ? { 'Content-Type': 'application/json' } : undefined,
      body: body ? JSON.stringify(body) : undefined,
    })
  } catch {
    throw new ApiError(0, 'Cannot reach the API. Is MiniCrm.Api running?')
  }

  if (response.status === 204) return null

  const text = await response.text()
  let data = null
  try {
    data = text ? JSON.parse(text) : null
  } catch {
    data = null
  }

  if (!response.ok) {
    if (response.status >= 502 && !data) {
      throw new ApiError(0, 'Cannot reach the API. Is MiniCrm.Api running?')
    }
    // ProblemDetails: { title, status, detail }
    const message = data?.detail || data?.title || `Request failed (${response.status})`
    throw new ApiError(response.status, message)
  }

  return data
}
