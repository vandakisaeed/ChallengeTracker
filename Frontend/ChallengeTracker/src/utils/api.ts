const API_BASE = (import.meta.env.VITE_API_BASE_URL as string) || 'http://localhost:5031';

type FetchOptions = RequestInit & { unauthenticated?: boolean };

export class ApiError extends Error {
  status: number;
  problem?: any;
  constructor(message: string, status: number, problem?: any) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.problem = problem;
  }
}

export async function apiFetch(path: string, options?: FetchOptions) {
  const url = path.startsWith('http') ? path : `${API_BASE}${path}`;
  const headers: Record<string, string> = {
    'Content-Type': 'application/json',
  };

  if (!options?.unauthenticated) {
    const token = localStorage.getItem('token');
    if (token) headers['Authorization'] = `Bearer ${token}`;
  }

  let res: Response;
  try {
    res = await fetch(url, { headers, ...options });
  } catch (err: any) {
    // Network or CORS error shows up here as a TypeError in browsers
    const message = err?.message || 'Network error';
    throw new Error(`Network error when fetching ${url}: ${message}`);
  }

  if (!res.ok) {
    const text = await res.text().catch(() => '');
    try {
      const json = JSON.parse(text || '{}');
      // If server returned ProblemDetails or validation errors, include them on the error
      if (json && (json.title || json.errors)) {
        throw new ApiError(`${res.status} ${json.title || res.statusText}`, res.status, json);
      }
    } catch (e) {
      // If JSON.parse failed, continue to throw a generic ApiError
      if (e instanceof ApiError) throw e;
    }
    throw new ApiError(`${res.status} ${res.statusText}: ${text}`, res.status, undefined);
  }
  const ct = res.headers.get('content-type') || '';
  if (ct.includes('application/json')) return res.json();
  return res.text();
}

export default API_BASE;
