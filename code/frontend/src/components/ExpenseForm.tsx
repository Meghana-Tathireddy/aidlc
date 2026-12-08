import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { api, ApiError } from '../api/client'
import type { Expense, ExpenseInput } from '../api/types'
import { todayIso, validateExpense, MAX_DESCRIPTION, type ExpenseFormValues, type FieldErrors } from '../lib/validation'
import { Button, ErrorBanner, Field, Input, Select, Spinner, Textarea } from './ui'

export type FormMode = 'create' | 'edit' | 'resubmit'

interface Props {
  mode: FormMode
  initial?: Expense
  onSubmit: (input: ExpenseInput) => Promise<void>
  onCancel: () => void
}

export function ExpenseForm({ mode, initial, onSubmit, onCancel }: Props) {
  const categories = useQuery({ queryKey: ['categories'], queryFn: api.categories, staleTime: Infinity })
  const currencies = useQuery({ queryKey: ['currencies'], queryFn: api.currencies, staleTime: Infinity })

  const [values, setValues] = useState<ExpenseFormValues>({
    amount: initial ? String(initial.amount) : '',
    currency: initial?.currency ?? 'USD',
    category: initial?.category ?? '',
    // A resubmission is a new expense, so start with today's date rather than the old one.
    expenseDate: initial && mode === 'edit' ? initial.expenseDate : todayIso(),
    description: initial?.description ?? '',
  })
  const [errors, setErrors] = useState<FieldErrors>({})
  const [formError, setFormError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  if (categories.isLoading || currencies.isLoading) return <Spinner label="Loading form" />
  if (categories.isError || currencies.isError || !categories.data || !currencies.data) {
    return <ErrorBanner message="Could not load the form options." onRetry={() => { void categories.refetch(); void currencies.refetch() }} />
  }

  const set = (k: keyof ExpenseFormValues) => (e: { target: { value: string } }) =>
    setValues((v) => ({ ...v, [k]: e.target.value }))

  const submit = async (e: React.FormEvent) => {
    e.preventDefault()
    setFormError(null)
    const found = validateExpense(values, currencies.data, categories.data.map((c) => c.value))
    setErrors(found)
    if (Object.keys(found).length > 0) return

    setSaving(true)
    try {
      await onSubmit({
        amount: Number(values.amount),
        currency: values.currency,
        category: values.category,
        expenseDate: values.expenseDate,
        description: values.description.trim(),
        resubmittedFromId: mode === 'resubmit' ? initial?.id : null,
      })
    } catch (err) {
      if (err instanceof ApiError) {
        setErrors((prev) => ({ ...prev, ...err.fieldErrors }))
        setFormError(Object.keys(err.fieldErrors).length ? null : err.message)
      } else setFormError('Something went wrong. Please try again.')
    } finally {
      setSaving(false)
    }
  }

  const invalid = (k: keyof ExpenseFormValues) => Boolean(errors[k])

  return (
    <form onSubmit={submit} noValidate className="space-y-4" data-testid="expense-form">
      {mode === 'resubmit' && initial?.decisionComment && (
        <div className="rounded-lg bg-amber-50 p-3 text-sm text-amber-800">
          <span className="font-medium">Manager comment:</span> {initial.decisionComment}
        </div>
      )}
      {formError && <ErrorBanner message={formError} />}
      <div className="grid grid-cols-3 gap-3">
        <div className="col-span-2">
          <Field label="Amount" htmlFor="amount" error={errors.amount}>
            <Input id="amount" inputMode="decimal" placeholder="0.00" value={values.amount} onChange={set('amount')} invalid={invalid('amount')} />
          </Field>
        </div>
        <Field label="Currency" htmlFor="currency" error={errors.currency}>
          <Select id="currency" value={values.currency} onChange={set('currency')} invalid={invalid('currency')}>
            {currencies.data.map((c) => <option key={c}>{c}</option>)}
          </Select>
        </Field>
      </div>
      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
        <Field label="Category" htmlFor="category" error={errors.category}>
          <Select id="category" value={values.category} onChange={set('category')} invalid={invalid('category')}>
            <option value="">Select…</option>
            {categories.data.map((c) => <option key={c.value} value={c.value}>{c.label}</option>)}
          </Select>
        </Field>
        <Field label="Date" htmlFor="expenseDate" error={errors.expenseDate}>
          <Input id="expenseDate" type="date" max={todayIso()} value={values.expenseDate} onChange={set('expenseDate')} invalid={invalid('expenseDate')} />
        </Field>
      </div>
      <Field label="Description" htmlFor="description" error={errors.description} hint={`${values.description.length}/${MAX_DESCRIPTION}`}>
        <Textarea id="description" rows={3} value={values.description} onChange={set('description')} invalid={invalid('description')} />
      </Field>
      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="secondary" onClick={onCancel}>Cancel</Button>
        <Button type="submit" loading={saving} data-testid="expense-submit">
          {mode === 'edit' ? 'Save changes' : mode === 'resubmit' ? 'Resubmit' : 'Submit expense'}
        </Button>
      </div>
    </form>
  )
}
