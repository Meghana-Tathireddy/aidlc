export type Role = 'Employee' | 'Manager'
export type ExpenseStatus = 'Pending' | 'Approved' | 'Rejected'

export interface User {
  id: string
  email: string
  fullName: string
  role: Role
  teamId: string
}

export interface LoginResponse {
  token: string
  expiresAt: string
  user: User
}

export interface Option {
  value: string
  label: string
}

export interface Expense {
  id: string
  amount: number
  currency: string
  category: string
  expenseDate: string
  description: string
  status: ExpenseStatus
  ownerName: string | null
  decidedByName: string | null
  decidedAt: string | null
  decisionComment: string | null
  resubmittedFromId: string | null
  createdAt: string
}

export interface ExpenseInput {
  amount: number
  currency: string
  category: string
  expenseDate: string
  description: string
  resubmittedFromId?: string | null
}

export interface SummaryRow {
  category: string
  currency: string
  approvedTotal: number
  pendingTotal: number
}

export interface Summary {
  month: string
  rows: SummaryRow[]
}
