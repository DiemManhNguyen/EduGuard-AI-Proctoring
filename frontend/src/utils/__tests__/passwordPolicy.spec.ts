import { describe, it, expect } from 'vitest'
import { evaluatePasswordPolicy, getPasswordErrorMessage } from '../passwordPolicy'

describe('passwordPolicy', () => {
  it('rejects 6-digit numeric passwords', () => {
    const res = evaluatePasswordPolicy('123456')
    expect(res.isValid).toBe(false)
    expect(res.minLength).toBe(false)
    expect(res.hasUpper).toBe(false)
    expect(res.hasLower).toBe(false)
    expect(res.hasNumber).toBe(true)
    expect(res.hasSpecial).toBe(false)
    expect(getPasswordErrorMessage('123456')).toContain('tối thiểu 8 ký tự')
  })

  it('rejects passwords without special characters', () => {
    const res = evaluatePasswordPolicy('Abcdef12')
    expect(res.isValid).toBe(false)
    expect(res.hasSpecial).toBe(false)
    expect(getPasswordErrorMessage('Abcdef12')).toContain('ký tự đặc biệt')
  })

  it('rejects passwords without uppercase or lowercase letters', () => {
    expect(evaluatePasswordPolicy('abcdef1@').isValid).toBe(false)
    expect(evaluatePasswordPolicy('ABCDEF1@').isValid).toBe(false)
  })

  it('rejects passwords containing whitespace', () => {
    const res = evaluatePasswordPolicy('Admin@ 123')
    expect(res.isValid).toBe(false)
    expect(res.noSpaces).toBe(false)
    expect(getPasswordErrorMessage('Admin@ 123')).toBe('Mật khẩu không được chứa khoảng trắng.')
  })

  it('accepts strong passwords meeting all criteria', () => {
    const res = evaluatePasswordPolicy('Admin@123')
    expect(res.isValid).toBe(true)
    expect(res.percent).toBe(100)
    expect(res.strengthLabel).toBe('Mạnh')
    expect(getPasswordErrorMessage('Admin@123')).toBeNull()
  })
})
