import type { Expense, ExpenseInput, LoginResponse, MonthlySummary } from './types';

const TOKEN_KEY = 'expense-tracker.token';

export const tokenStore = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (t: string) => localStorage.setItem(TOKEN_KEY, t),
  clear: () => localStorage.removeItem(TOKEN_KEY),
};

export class ApiError extends Error {
  constructor(
    public status: number,
    message: string,
    public fieldErrors: Record<string, string> = {},
  ) {
    super(message);
  }
}

let onUnauthorized: (() => void) | null = null;
export const setUnauthorizedHandler = (fn: (() => void) | null) => {
  onUnauthorized = fn;
};

async function request<T>(method: string, path: string, body?: unknown): Promise<T> {
  const headers: Record<string, string> = {};
  const token = tokenStore.get();
  if (token) headers.Authorization = `Bearer ${token}`;
  if (body !== undefined) headers['Content-Type'] = 'application/json';

  let res: Response;
  try {
    res = await fetch(path, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
  } catch {
    throw new ApiError(0, 'Cannot reach the server. Check your connection and try again.');
  }

  if (res.ok) {
    if (res.status === 204) return undefined as T;
    return (await res.json()) as T;
  }

  let title = 'Something went wrong. Please try again.';
  const fieldErrors: Record<string, string> = {};
  try {
    const problem = await res.json();
    if (problem?.title) title = problem.title;
    if (problem?.errors) {
      for (const [k, v] of Object.entries(problem.errors as Record<string, string[]>)) {
        fieldErrors[k.charAt(0).toLowerCase() + k.slice(1)] = v[0];
      }
      const first = Object.values(fieldErrors)[0];
      if (first) title = first;
    }
  } catch {
    /* non-JSON error body */
  }

  // A 401 on the login call just means bad credentials; elsewhere it means the session expired.
  if (res.status === 401 && path !== '/api/auth/login') onUnauthorized?.();
  throw new ApiError(res.status, title, fieldErrors);
}

export const api = {
  login: (email: string, password: string) => request<LoginResponse>('POST', '/api/auth/login', { email, password }),
  categories: () => request<string[]>('GET', '/api/categories'),
  currencies: () => request<string[]>('GET', '/api/currencies'),
  listExpenses: () => request<Expense[]>('GET', '/api/expenses'),
  createExpense: (input: ExpenseInput) => request<Expense>('POST', '/api/expenses', input),
  updateExpense: (id: string, input: ExpenseInput) => request<Expense>('PUT', `/api/expenses/${id}`, input),
  deleteExpense: (id: string) => request<void>('DELETE', `/api/expenses/${id}`),
  summary: (month: string) => request<MonthlySummary>('GET', `/api/expenses/summary?month=${encodeURIComponent(month)}`),
  pendingTeam: () => request<Expense[]>('GET', '/api/team/expenses/pending'),
  approve: (id: string, comment?: string) => request<Expense>('POST', `/api/expenses/${id}/approve`, { comment: comment ?? null }),
  reject: (id: string, comment: string) => request<Expense>('POST', `/api/expenses/${id}/reject`, { comment }),
};
