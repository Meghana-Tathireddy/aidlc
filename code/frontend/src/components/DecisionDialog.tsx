import { useState } from 'react'
import { ApiError } from '../api/client'
import type { Expense } from '../api/types'
import { formatMoney } from '../lib/format'
import { MAX_COMMENT, validateDecision } from '../lib/validation'
import { Button, ErrorBanner, Field, Modal, Textarea } from './ui'

interface Props {
  expense: Expense
  action: 'approve' | 'reject'
  onConfirm: (comment: string) => Promise<void>
  onClose: () => void
}

export function DecisionDialog({ expense, action, onConfirm, onClose }: Props) {
  const [comment, setComment] = useState('')
  const [error, setError] = useState<string | undefined>()
  const [formError, setFormError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  const submit = async (e: React.FormEvent) => {
    e.preventDefault()
    const found = validateDecision(action, comment)
    setError(found.comment)
    if (found.comment) return
    setSaving(true)
    setFormError(null)
    try {
      await onConfirm(comment.trim())
    } catch (err) {
      if (err instanceof ApiError && err.fieldErrors.comment) setError(err.fieldErrors.comment)
      else setFormError(err instanceof ApiError ? err.message : 'Something went wrong. Please try again.')
    } finally {
      setSaving(false)
    }
  }

  const reject = action === 'reject'
  return (
    <Modal title={reject ? 'Reject expense' : 'Approve expense'} onClose={onClose}>
      <form onSubmit={submit} noValidate className="space-y-4" data-testid="decision-form">
        <p className="text-sm text-slate-600">
          {expense.ownerName} · <span className="font-medium text-slate-900">{formatMoney(expense.amount, expense.currency)}</span> · {expense.description}
        </p>
        {formError && <ErrorBanner message={formError} />}
        <Field label={reject ? 'Comment (required)' : 'Comment (optional)'} htmlFor="comment" error={error} hint={`${comment.length}/${MAX_COMMENT}`}>
          <Textarea id="comment" rows={3} value={comment} onChange={(e) => setComment(e.target.value)} invalid={Boolean(error)} autoFocus />
        </Field>
        <div className="flex justify-end gap-2">
          <Button type="button" variant="secondary" onClick={onClose}>Cancel</Button>
          <Button type="submit" variant={reject ? 'danger' : 'primary'} loading={saving} data-testid="decision-confirm">
            {reject ? 'Reject' : 'Approve'}
          </Button>
        </div>
      </form>
    </Modal>
  )
}
