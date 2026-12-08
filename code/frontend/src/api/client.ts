import type { Expense, ExpenseInput, LoginResponse, Option, Summary } from './types'

const TOKEN_KEY = 'et_token'

export const tokenStore = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (t: string) => localStorage.setItem(TOKEN_KEY, t),
  clear: () => localStorage.removeItem(TOKEN_KEY),
}

export class ApiError extends Error {
  constructor(
    public status: number,
    message: string,
    public fieldErrors: Record<string, string> = {},
  ) {
    super(message)
  }
}

let onUnauthorized: () => void = () => {}
export const setUnauthorizedHandler = (fn: () => void) => {
  onUnauthorized = fn
}

async function request<T>(method: string, path: string, body?: unknown): Promise<T> {
  const headers: Record<string, string> = {}
  const token = tokenStore.get()
  if (token) headers.Authorization = `Bearer ${token}`
  if (body !== undefined) headers['Content-Type'] = 'application/json'

  let res: Response
  try {
    res = await fetch(path, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) })
  } catch {
    throw new ApiError(0, 'Cannot reach the server. Check your connection and try again.')
  }

  if (res.ok) {
    if (res.status === 204) return undefined as T
    return (await res.json()) as T
  }

  let message = 'Something went wrong. Please try again.'
  const fieldErrors: Record<string, string> = {}
  try {
    const p = await res.json()
    if (p?.detail) message = p.detail
    else if (p?.title) message = p.title
    if (p?.errors) {
      for (const [k, v] of Object.entries(p.errors as Record<string, string[]>)) {
        fieldErrors[k.charAt(0).toLowerCase() + k.slice(1)] = v[0]
      }
    }
  } catch {
    /* non-JSON error body */
  }
  // A 401 on the login call itself is just bad credentials, not an expired session.
  if (res.status === 401 && !path.endsWith('/auth/login')) onUnauthorized()
  throw new ApiError(res.status, message, fieldErrors)
}

export const api = {
  login: (email: string, password: string) => request<LoginResponse>('POST', '/api/auth/login', { email, password }),
  categories: () => request<Option[]>('GET', '/api/categories'),
  currencies: () => request<string[]>('GET', '/api/currencies'),
  listExpenses: () => request<Expense[]>('GET', '/api/expenses'),
  createExpense: (input: ExpenseInput) => request<Expense>('POST', '/api/expenses', input),
  updateExpense: (id: string, input: ExpenseInput) => request<Expense>('PUT', `/api/expenses/${id}`, input),
  deleteExpense: (id: string) => request<void>('DELETE', `/api/expenses/${id}`),
  summary: (month: string) => request<Summary>('GET', `/api/expenses/summary?month=${encodeURIComponent(month)}`),
  pendingTeam: () => request<Expense[]>('GET', '/api/team/expenses/pending'),
  approve: (id: string, comment: string) => request<Expense>('POST', `/api/expenses/${id}/approve`, { comment }),
  reject: (id: string, comment: string) => request<Expense>('POST', `/api/expenses/${id}/reject`, { comment }),
}
