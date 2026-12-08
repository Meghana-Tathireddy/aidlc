export type Role = 'Employee' | 'Manager';
export type Status = 'Pending' | 'Approved' | 'Rejected';

export interface User {
  id: string;
  email: string;
  fullName: string;
  role: Role;
  teamId: string;
}

export interface LoginResponse {
  token: string;
  user: User;
}

export interface Expense {
  id: string;
  amount: number;
  currency: string;
  category: string;
  expenseDate: string; // YYYY-MM-DD
  description: string;
  status: Status;
  ownerId: string;
  ownerName: string;
  decidedByName: string | null;
  decidedAt: string | null;
  decisionComment: string | null;
  resubmittedFromId: string | null;
  createdAt: string;
}

export interface ExpenseInput {
  amount: number;
  currency: string;
  category: string;
  expenseDate: string;
  description: string;
  resubmittedFromId?: string | null;
}

export interface SummaryRow {
  category: string;
  currency: string;
  approvedTotal: number;
  pendingTotal: number;
}

export interface MonthlySummary {
  month: string;
  rows: SummaryRow[];
}
