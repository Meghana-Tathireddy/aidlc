import { CheckCircle2, Clock, XCircle } from 'lucide-react'
import type { ExpenseStatus } from '../api/types'

const styles: Record<ExpenseStatus, { cls: string; Icon: typeof Clock }> = {
  Pending: { cls: 'bg-amber-50 text-amber-700 ring-amber-600/20', Icon: Clock },
  Approved: { cls: 'bg-emerald-50 text-emerald-700 ring-emerald-600/20', Icon: CheckCircle2 },
  Rejected: { cls: 'bg-red-50 text-red-700 ring-red-600/20', Icon: XCircle },
}

export function StatusBadge({ status }: { status: ExpenseStatus }) {
  const { cls, Icon } = styles[status]
  return (
    <span className={`inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-medium ring-1 ring-inset ${cls}`} data-testid="status-badge">
      <Icon className="h-3.5 w-3.5" aria-hidden />
      {status}
    </span>
  )
}
