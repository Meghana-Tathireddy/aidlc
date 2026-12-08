export const MAX_DESCRIPTION = 500
export const MAX_COMMENT = 1000

export interface ExpenseFormValues {
  amount: string
  currency: string
  category: string
  expenseDate: string
  description: string
}

export type FieldErrors = Partial<Record<keyof ExpenseFormValues | 'comment', string>>

/** Local (not UTC) today as YYYY-MM-DD, matching what a date input shows the user. */
export function todayIso(now: Date = new Date()): string {
  const m = String(now.getMonth() + 1).padStart(2, '0')
  const d = String(now.getDate()).padStart(2, '0')
  return `${now.getFullYear()}-${m}-${d}`
}

/** Mirrors BR1-BR5 so errors show before the round-trip; the server stays authoritative. */
export function validateExpense(
  v: ExpenseFormValues,
  currencies: string[],
  categories: string[],
  today: string = todayIso(),
): FieldErrors {
  const errors: FieldErrors = {}

  const amountText = v.amount.trim()
  if (!/^\d+(\.\d{1,2})?$/.test(amountText) && !/^\.\d{1,2}$/.test(amountText)) {
    errors.amount = /^\d*\.\d{3,}$/.test(amountText)
      ? 'Use at most 2 decimal places.'
      : 'Enter a valid amount, e.g. 25.50.'
  } else if (Number(amountText) <= 0) {
    errors.amount = 'Amount must be greater than zero.'
  }

  if (!currencies.includes(v.currency)) errors.currency = 'Choose a currency.'
  if (!categories.includes(v.category)) errors.category = 'Choose a category.'

  if (!/^\d{4}-\d{2}-\d{2}$/.test(v.expenseDate)) errors.expenseDate = 'Choose a date.'
  else if (v.expenseDate > today) errors.expenseDate = 'Date cannot be in the future.'

  const desc = v.description.trim()
  if (desc.length === 0) errors.description = 'Description is required.'
  else if (desc.length > MAX_DESCRIPTION) errors.description = `Keep it under ${MAX_DESCRIPTION} characters.`

  return errors
}

export function validateDecision(action: 'approve' | 'reject', comment: string): FieldErrors {
  const c = comment.trim()
  if (action === 'reject' && c.length === 0) return { comment: 'A comment is required when rejecting.' }
  if (c.length > MAX_COMMENT) return { comment: `Keep it under ${MAX_COMMENT} characters.` }
  return {}
}
