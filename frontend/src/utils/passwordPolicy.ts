export const PASSWORD_MIN_LENGTH = 8

export interface PasswordPolicyResult {
  minLength: boolean
  hasUpper: boolean
  hasLower: boolean
  hasNumber: boolean
  hasSpecial: boolean
  noSpaces: boolean
  isValid: boolean
  metCriteriaCount: number
  percent: number
  strengthLabel: string
  strengthColor: string
}

const SPECIAL_CHAR_REGEX = /[^A-Za-z0-9\s]/

export function evaluatePasswordPolicy(rawPassword: string | null | undefined): PasswordPolicyResult {
  const password = rawPassword ?? ''
  const minLength = password.length >= PASSWORD_MIN_LENGTH
  const hasUpper = /[A-Z]/.test(password)
  const hasLower = /[a-z]/.test(password)
  const hasNumber = /\d/.test(password)
  const hasSpecial = SPECIAL_CHAR_REGEX.test(password)
  const noSpaces = password.length > 0 && !/\s/.test(password)

  const criteria = [minLength, hasUpper, hasLower, hasNumber, hasSpecial]
  const metCriteriaCount = criteria.filter(Boolean).length
  const isValid = metCriteriaCount === criteria.length && noSpaces

  let percent = 0
  let strengthLabel = 'Chưa nhập'
  let strengthColor = '#d9d9d9'

  if (password.length > 0) {
    if (!noSpaces) {
      percent = 20
      strengthLabel = 'Không hợp lệ'
      strengthColor = '#ff4d4f'
    } else if (metCriteriaCount <= 2) {
      percent = 25
      strengthLabel = 'Yếu'
      strengthColor = '#ff4d4f'
    } else if (metCriteriaCount === 3) {
      percent = 50
      strengthLabel = 'Trung bình'
      strengthColor = '#fa8c16'
    } else if (metCriteriaCount === 4) {
      percent = 75
      strengthLabel = 'Khá mạnh'
      strengthColor = '#1677ff'
    } else {
      percent = 100
      strengthLabel = 'Mạnh'
      strengthColor = '#52c41a'
    }
  }

  return {
    minLength,
    hasUpper,
    hasLower,
    hasNumber,
    hasSpecial,
    noSpaces,
    isValid,
    metCriteriaCount,
    percent,
    strengthLabel,
    strengthColor
  }
}

export function getPasswordErrorMessage(rawPassword: string | null | undefined): string | null {
  const password = rawPassword ?? ''
  if (!password) {
    return 'Vui lòng nhập mật khẩu.'
  }

  if (/\s/.test(password)) {
    return 'Mật khẩu không được chứa khoảng trắng.'
  }

  const check = evaluatePasswordPolicy(password)
  const missing: string[] = []
  if (!check.minLength) missing.push(`tối thiểu ${PASSWORD_MIN_LENGTH} ký tự`)
  if (!check.hasUpper) missing.push('chữ hoa (A–Z)')
  if (!check.hasLower) missing.push('chữ thường (a–z)')
  if (!check.hasNumber) missing.push('chữ số (0–9)')
  if (!check.hasSpecial) missing.push('ký tự đặc biệt (!@#$...)')

  if (missing.length > 0) {
    return `Mật khẩu cần bổ sung: ${missing.join(', ')}.`
  }

  return null
}

export function validateStrongPasswordRule(_rule: unknown, value: string) {
  const error = getPasswordErrorMessage(value)
  if (error) {
    return Promise.reject(new Error(error))
  }
  return Promise.resolve()
}
