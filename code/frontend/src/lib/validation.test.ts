import { describe, expect, it } from 'vitest'
import { todayIso, validateDecision, validateExpense, type ExpenseFormValues } from './validation'

const currencies = ['USD', 'EUR']
const categories = ['Travel', 'Meals']
const today = '2024-06-15'

const valid: ExpenseFormValues = {
  amount: '25.50',
  currency: 'USD',
  category: 'Travel',
  expenseDate: '2024-06-14',
  description: 'Taxi',
}

const check = (over: Partial<ExpenseFormValues>) =>
  validateExpense({ ...valid, ...over }, currencies, categories, today)

describe('validateExpense', () => {
  it('accepts a valid expense', () => {
    expect(check({})).toEqual({})
  })
  it('accepts whole numbers and one decimal', () => {
    expect(check({ amount: '10' })).toEqual({})
    expect(check({ amount: '10.5' })).toEqual({})
  })
  it('rejects zero, negative and non-numeric amounts', () => {
    expect(check({ amount: '0' }).amount).toBeDefined()
    expect(check({ amount: '-5' }).amount).toBeDefined()
    expect(check({ amount: 'abc' }).amount).toBeDefined()
    expect(check({ amount: '' }).amount).toBeDefined()
  })
  it('rejects more than two decimals', () => {
    expect(check({ amount: '1.234' }).amount).toMatch(/2 decimal/)
  })
  it('rejects unknown currency and category', () => {
    expect(check({ currency: 'XXX' }).currency).toBeDefined()
    expect(check({ category: 'Nope' }).category).toBeDefined()
  })
  it('rejects future dates but allows today', () => {
    expect(check({ expenseDate: '2024-06-16' }).expenseDate).toMatch(/future/)
    expect(check({ expenseDate: today })).toEqual({})
    expect(check({ expenseDate: '' }).expenseDate).toBeDefined()
  })
  it('requires a description of at most 500 characters', () => {
    expect(check({ description: '   ' }).description).toBeDefined()
    expect(check({ description: 'x'.repeat(501) }).description).toBeDefined()
    expect(check({ description: 'x'.repeat(500) })).toEqual({})
  })
})

describe('validateDecision', () => {
  it('requires a comment on reject only', () => {
    expect(validateDecision('reject', '  ').comment).toBeDefined()
    expect(validateDecision('reject', 'No receipt')).toEqual({})
    expect(validateDecision('approve', '')).toEqual({})
  })
  it('limits comment length', () => {
    expect(validateDecision('approve', 'x'.repeat(1001)).comment).toBeDefined()
  })
})

describe('todayIso', () => {
  it('formats a local date', () => {
    expect(todayIso(new Date(2024, 0, 5))).toBe('2024-01-05')
  })
})
