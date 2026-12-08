import { useQuery } from '@tanstack/react-query'
import { api } from '../api/client'
import { categoryLabel, formatMoney } from '../lib/format'
import { Card, EmptyState, ErrorBanner, Input, Spinner } from './ui'

interface Props {
  month: string
  onMonthChange: (m: string) => void
}

export function SummaryPanel({ month, onMonthChange }: Props) {
  const q = useQuery({ queryKey: ['summary', month], queryFn: () => api.summary(month) })

  const byCurrency = new Map<string, NonNullable<typeof q.data>['rows']>()
  for (const r of q.data?.rows ?? []) byCurrency.set(r.currency, [...(byCurrency.get(r.currency) ?? []), r])

  return (
    <Card data-testid="summary-panel">
      <div className="flex items-center justify-between gap-3 border-b border-slate-100 px-5 py-4">
        <div>
          <h2 className="text-base font-semibold text-slate-900">Monthly totals</h2>
          <p className="text-xs text-slate-500">Approved, with pending shown separately</p>
        </div>
        <Input type="month" aria-label="Month" value={month} onChange={(e) => e.target.value && onMonthChange(e.target.value)} className="!w-40" data-testid="month-picker" />
      </div>
      <div className="p-5">
        {q.isLoading && <Spinner label="Loading totals" />}
        {q.isError && <ErrorBanner message="Could not load the monthly totals." onRetry={() => void q.refetch()} />}
        {q.data && q.data.rows.length === 0 && (
          <EmptyState title="No expenses this month" message="Approved and pending expenses for this month will be totalled here." />
        )}
        <div className="space-y-5">
          {[...byCurrency.entries()].map(([currency, rows]) => (
            <div key={currency} data-testid={`summary-${currency}`}>
              <h3 className="mb-2 text-xs font-semibold uppercase tracking-wide text-slate-500">{currency}</h3>
              <table className="w-full text-sm">
                <thead>
                  <tr className="text-left text-xs text-slate-500">
                    <th className="pb-1 font-medium">Category</th>
                    <th className="pb-1 text-right font-medium">Approved</th>
                    <th className="pb-1 text-right font-medium">Pending</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {rows.map((r) => (
                    <tr key={r.category} data-testid="summary-row">
                      <td className="py-2 text-slate-700">{categoryLabel(r.category)}</td>
                      <td className="py-2 text-right font-medium tabular-nums text-slate-900">{formatMoney(r.approvedTotal, currency)}</td>
                      <td className="py-2 text-right tabular-nums text-amber-700">{r.pendingTotal > 0 ? formatMoney(r.pendingTotal, currency) : '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ))}
        </div>
      </div>
    </Card>
  )
}
