import { MessageSquare, Pencil, RotateCcw, Trash2 } from 'lucide-react'
import type { Expense } from '../api/types'
import { categoryLabel, formatDate, formatMoney } from '../lib/format'
import { StatusBadge } from './StatusBadge'
import { Button } from './ui'

interface Props {
  expenses: Expense[]
  onEdit: (e: Expense) => void
  onDelete: (e: Expense) => void
  onResubmit: (e: Expense) => void
}

export function ExpenseList({ expenses, onEdit, onDelete, onResubmit }: Props) {
  return (
    <ul className="divide-y divide-slate-100" data-testid="expense-list">
      {expenses.map((e) => (
        <li key={e.id} className="flex flex-col gap-3 px-5 py-4 transition-colors hover:bg-slate-50/60 sm:flex-row sm:items-start sm:justify-between" data-testid="expense-row">
          <div className="min-w-0 space-y-1">
            <div className="flex flex-wrap items-center gap-2">
              <span className="text-base font-semibold text-slate-900">{formatMoney(e.amount, e.currency)}</span>
              <StatusBadge status={e.status} />
              {e.resubmittedFromId && <span className="text-xs text-slate-500">Resubmission</span>}
            </div>
            <p className="truncate text-sm text-slate-700">{e.description}</p>
            <p className="text-xs text-slate-500">{categoryLabel(e.category)} · {formatDate(e.expenseDate)}</p>
            {e.decisionComment && (
              <p className="mt-1 flex items-start gap-1.5 rounded-md bg-slate-50 px-2.5 py-1.5 text-xs text-slate-600">
                <MessageSquare className="mt-0.5 h-3.5 w-3.5 shrink-0" aria-hidden />
                <span>{e.decidedByName ? `${e.decidedByName}: ` : ''}{e.decisionComment}</span>
              </p>
            )}
          </div>
          <div className="flex shrink-0 gap-2">
            {e.status === 'Pending' && (
              <>
                <Button variant="secondary" onClick={() => onEdit(e)} data-testid="edit-expense"><Pencil className="h-4 w-4" aria-hidden /> Edit</Button>
                <Button variant="ghost" onClick={() => onDelete(e)} data-testid="delete-expense"><Trash2 className="h-4 w-4" aria-hidden /> Delete</Button>
              </>
            )}
            {e.status === 'Rejected' && (
              <Button variant="secondary" onClick={() => onResubmit(e)} data-testid="resubmit-expense"><RotateCcw className="h-4 w-4" aria-hidden /> Resubmit</Button>
            )}
          </div>
        </li>
      ))}
    </ul>
  )
}
