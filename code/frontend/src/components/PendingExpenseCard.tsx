import { Check, X } from 'lucide-react'
import type { Expense } from '../api/types'
import { categoryLabel, formatDate, formatDateTime, formatMoney } from '../lib/format'
import { Button, Card } from './ui'

interface Props {
  expense: Expense
  onApprove: (e: Expense) => void
  onReject: (e: Expense) => void
}

export function PendingExpenseCard({ expense, onApprove, onReject }: Props) {
  return (
    <Card className="animate-fade-in p-5 transition-shadow hover:shadow-md" >
      <div data-testid="pending-card">
        <div className="flex items-start justify-between gap-3">
          <div>
            <p className="text-sm font-medium text-slate-500">{expense.ownerName}</p>
            <p className="mt-0.5 text-xl font-semibold text-slate-900">{formatMoney(expense.amount, expense.currency)}</p>
          </div>
          <span className="rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-medium text-indigo-700">{categoryLabel(expense.category)}</span>
        </div>
        <p className="mt-3 text-sm text-slate-700">{expense.description}</p>
        <p className="mt-1 text-xs text-slate-500">Expense date {formatDate(expense.expenseDate)} · submitted {formatDateTime(expense.createdAt)}</p>
        <div className="mt-4 flex gap-2">
          <Button onClick={() => onApprove(expense)} data-testid="approve"><Check className="h-4 w-4" aria-hidden /> Approve</Button>
          <Button variant="secondary" onClick={() => onReject(expense)} data-testid="reject"><X className="h-4 w-4" aria-hidden /> Reject</Button>
        </div>
      </div>
    </Card>
  )
}
