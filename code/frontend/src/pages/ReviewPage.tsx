import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { api } from '../api/client'
import type { Expense } from '../api/types'
import { DecisionDialog } from '../components/DecisionDialog'
import { PendingExpenseCard } from '../components/PendingExpenseCard'
import { Card, EmptyState, ErrorBanner, Spinner } from '../components/ui'

export function ReviewPage() {
  const qc = useQueryClient()
  const [decision, setDecision] = useState<{ expense: Expense; action: 'approve' | 'reject' } | null>(null)
  const pending = useQuery({ queryKey: ['pending'], queryFn: api.pendingTeam })

  const decide = useMutation({
    mutationFn: ({ id, action, comment }: { id: string; action: 'approve' | 'reject'; comment: string }) =>
      action === 'approve' ? api.approve(id, comment) : api.reject(id, comment),
  })

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">Review expenses</h1>
        <p className="text-sm text-slate-500">Pending expenses from your team, oldest first.</p>
      </div>

      {pending.isLoading && <Spinner label="Loading pending expenses" />}
      {pending.isError && <ErrorBanner message="Could not load pending expenses." onRetry={() => void pending.refetch()} />}
      {pending.data && pending.data.length === 0 && (
        <Card><EmptyState title="All caught up" message="There are no pending expenses from your team right now." /></Card>
      )}
      {pending.data && pending.data.length > 0 && (
        <div className="grid gap-4 md:grid-cols-2" data-testid="pending-list">
          {pending.data.map((e) => (
            <PendingExpenseCard key={e.id} expense={e} onApprove={(x) => setDecision({ expense: x, action: 'approve' })} onReject={(x) => setDecision({ expense: x, action: 'reject' })} />
          ))}
        </div>
      )}

      {decision && (
        <DecisionDialog
          expense={decision.expense}
          action={decision.action}
          onClose={() => setDecision(null)}
          onConfirm={async (comment) => {
            await decide.mutateAsync({ id: decision.expense.id, action: decision.action, comment })
            setDecision(null)
            await qc.invalidateQueries({ queryKey: ['pending'] })
          }}
        />
      )}
    </div>
  )
}
