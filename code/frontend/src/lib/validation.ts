export type FieldErrors<K extends string> = Partial<Record<K, string>>;

export interface ExpenseFormValues {
  amount: string;
  currency: string;
  category: string;
  expenseDate: string;
  description: string;
}

export function todayIso(now: Date = new Date()): string {
  const y = now.getUTCFullYear();
  const m = String(now.getUTCMonth() + 1).padStart(2, '0');
  const d = String(now.getUTCDate()).padStart(2, '0');
  return `${y}-${m}-${d}`;
}

export function validateExpense(
  v: ExpenseFormValues,
  opts: { currencies: string[]; categories: string[]; today?: string },
): FieldErrors<keyof ExpenseFormValues> {
  const errors: FieldErrors<keyof ExpenseFormValues> = {};
  const amountText = v.amount.trim();

  if (!amountText) errors.amount = 'Amount is required.';
  else if (!/^\d+(\.\d{1,2})?$/.test(amountText)) {
    errors.amount = /^\d+(\.\d+)?$/.test(amountText)
      ? 'Amount can have at most 2 decimal places.'
      : 'Enter a valid positive amount.';
  } else if (Number(amountText) <= 0) errors.amount = 'Amount must be greater than 0.';

  if (!opts.currencies.includes(v.currency)) errors.currency = 'Choose a currency.';
  if (!opts.categories.includes(v.category)) errors.category = 'Choose a category.';

  if (!v.expenseDate) errors.expenseDate = 'Date is required.';
  else if (v.expenseDate > (opts.today ?? todayIso())) errors.expenseDate = 'Date cannot be in the future.';

  const desc = v.description.trim();
  if (!desc) errors.description = 'Description is required.';
  else if (desc.length > 500) errors.description = 'Description must be 500 characters or fewer.';

  return errors;
}

export function validateRejectComment(comment: string): string | null {
  const c = comment.trim();
  if (!c) return 'A comment is required when rejecting.';
  if (c.length > 1000) return 'Comment must be 1000 characters or fewer.';
  return null;
}
