import { describe, expect, it } from 'vitest';
import { validateExpense, validateRejectComment, type ExpenseFormValues } from './validation';

const opts = { currencies: ['USD', 'EUR'], categories: ['Meals', 'Travel'], today: '2024-06-15' };
const valid: ExpenseFormValues = {
  amount: '12.50',
  currency: 'USD',
  category: 'Meals',
  expenseDate: '2024-06-15',
  description: 'Team lunch',
};

describe('validateExpense', () => {
  it('accepts a valid expense', () => {
    expect(validateExpense(valid, opts)).toEqual({});
  });

  it.each([
    ['', 'Amount is required.'],
    ['0', 'Amount must be greater than 0.'],
    ['-3', 'Enter a valid positive amount.'],
    ['abc', 'Enter a valid positive amount.'],
    ['1.234', 'Amount can have at most 2 decimal places.'],
  ])('rejects amount %j', (amount, message) => {
    expect(validateExpense({ ...valid, amount }, opts).amount).toBe(message);
  });

  it('rejects unsupported currency and category', () => {
    const e = validateExpense({ ...valid, currency: 'XXX', category: 'Nope' }, opts);
    expect(e.currency).toBeDefined();
    expect(e.category).toBeDefined();
  });

  it('rejects future dates but allows today', () => {
    expect(validateExpense({ ...valid, expenseDate: '2024-06-16' }, opts).expenseDate).toBe('Date cannot be in the future.');
    expect(validateExpense({ ...valid, expenseDate: '2024-06-15' }, opts).expenseDate).toBeUndefined();
  });

  it('requires a trimmed description up to 500 chars', () => {
    expect(validateExpense({ ...valid, description: '   ' }, opts).description).toBeDefined();
    expect(validateExpense({ ...valid, description: 'x'.repeat(501) }, opts).description).toBeDefined();
    expect(validateExpense({ ...valid, description: 'x'.repeat(500) }, opts).description).toBeUndefined();
  });
});

describe('validateRejectComment', () => {
  it('requires a non-empty comment', () => {
    expect(validateRejectComment('  ')).not.toBeNull();
    expect(validateRejectComment('Missing receipt')).toBeNull();
    expect(validateRejectComment('x'.repeat(1001))).not.toBeNull();
  });
});
