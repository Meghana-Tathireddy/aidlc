import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Plus } from 'lucide-react'
import { api } from '../api/client'
import type { Expense, ExpenseInput } from '../api/types'
import { ExpenseForm, type FormMode } from '../components/ExpenseForm'
import { ExpenseList } from '../components/ExpenseList'
import { SummaryPanel } from '../components/SummaryPanel'
import { Button, Card, EmptyState, ErrorBanner, Modal, Spinner } from '../components/ui'
import { currentMonth, formatMoney } from '../lib/format'

type Editing = { mode: FormMode; expense?: Expense } | null

export function MyExpensesPage() {
  const qc = useQueryClient()
  const [month, setMonth] = useState(currentMonth())
  const [editing, setEditing] = useState<Editing>(null)
  const [deleting, setDeleting] = useState<Expense | null>(null)
  const [deleteError, setDeleteError] = useState<string | null>(null)

  const list = useQuery({ queryKey: ['expenses'], queryFn: api.listExpenses })

  const refresh = () => {
    void qc.invalidateQueries({ queryKey: ['expenses'] })
    void qc.invalidateQueries({ queryKey: ['summary'] })
  }

  const save = useMutation({
    mutationFn: (input: ExpenseInput) =>
      editing?.mode === 'edit' && editing.expense ? api.updateExpense(editing.expense.id, input) : api.createExpense(input),
    onSuccess: () => {
      setEditing(null)
      refresh()
    },
  })

  const remove = useMutation({
    mutationFn: (id: string) => api.deleteExpense(id),
    onSuccess: () => {
      setDeleting(null)
      setDeleteError(null)
      refresh()
    },
    onError: (e: Error) => {
      setDeleteError(e.message)
      refresh()
    },
  })

  return (
    <div className="space-y-8">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-slate-900">My expenses</h1>
          <p className="text-sm text-slate-500">Submit expenses and track their approval status.</p>
        </div>
        <Button onClick={() => setEditing({ mode: 'create' })} data-testid="new-expense">
          <Plus className="h-4 w-4" aria-hidden /> New expense
        </Button>
      </div>

      <div className="grid gap-6 lg:grid-cols-5">
        <Card className="lg:col-span-3">
          <div className="border-b border-slate-100 px-5 py-4">
            <h2 className="text-base font-semibold text-slate-900">All expenses</h2>
          </div>
          {list.isLoading && <Spinner label="Loading expenses" />}
          {list.isError && (
            <div className="p-5"><ErrorBanner message="Could not load your expenses." onRetry={() => void list.refetch()} /></div>
          )}
          {list.data && list.data.length === 0 && (
            <EmptyState
              title="No expenses yet"
              message="Submit your first expense and it will show up here with its approval status."
              action={<Button onClick={() => setEditing({ mode: 'create' })}><Plus className="h-4 w-4" aria-hidden /> New expense</Button>}
            />
          )}
          {list.data && list.data.length > 0 && (
            <ExpenseList
              expenses={list.data}
              onEdit={(e) => setEditing({ mode: 'edit', expense: e })}
              onDelete={(e) => { setDeleteError(null); setDeleting(e) }}
              onResubmit={(e) => setEditing({ mode: 'resubmit', expense: e })}
            />
          )}
        </Card>
        <div className="lg:col-span-2">
          <SummaryPanel month={month} onMonthChange={setMonth} />
        </div>
      </div>

      {editing && (
        <Modal
          title={editing.mode === 'edit' ? 'Edit expense' : editing.mode === 'resubmit' ? 'Resubmit expense' : 'New expense'}
          onClose={() => setEditing(null)}
        >
          <ExpenseForm
            mode={editing.mode}
            initial={editing.expense}
            onCancel={() => setEditing(null)}
            onSubmit={async (input) => { await save.mutateAsync(input) }}
          />
        </Modal>
      )}

      {deleting && (
        <Modal title="Delete expense" onClose={() => setDeleting(null)}>
          <p className="text-sm text-slate-600">
            Delete the {formatMoney(deleting.amount, deleting.currency)} expense “{deleting.description}”? This cannot be undone.
          </p>
          {deleteError && <div className="mt-4"><ErrorBanner message={deleteError} /></div>}
          <div className="mt-5 flex justify-end gap-2">
            <Button variant="secondary" onClick={() => setDeleting(null)}>Cancel</Button>
            <Button variant="danger" loading={remove.isPending} onClick={() => remove.mutate(deleting.id)} data-testid="confirm-delete">Delete</Button>
          </div>
        </Modal>
      )}
    </div>
  )
}
