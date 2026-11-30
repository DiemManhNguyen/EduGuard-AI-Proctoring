import { describe, expect, it } from 'vitest'
import { isQuestionStandard, isQuestionAttention, getOptionPercent } from '../examMetrics'

describe('isQuestionStandard', () => {
  it('returns true at lower and upper valid boundaries', () => {
    expect(isQuestionStandard({ difficultyP: 0.40, discriminationD: 0.20 })).toBe(true)
    expect(isQuestionStandard({ difficultyP: 0.84, discriminationD: 0.45 })).toBe(true)
  })

  it('returns false when difficultyP is out of [0.40, 0.85) or discriminationD < 0.20', () => {
    expect(isQuestionStandard({ difficultyP: 0.39, discriminationD: 0.30 })).toBe(false)
    expect(isQuestionStandard({ difficultyP: 0.85, discriminationD: 0.30 })).toBe(false)
    expect(isQuestionStandard({ difficultyP: 0.60, discriminationD: 0.19 })).toBe(false)
  })
})

describe('isQuestionAttention', () => {
  it('flags inverted discrimination, low discrimination, too-easy, and too-hard items', () => {
    expect(isQuestionAttention({ difficultyP: 0.50, discriminationD: -0.10 })).toBe(true)
    expect(isQuestionAttention({ difficultyP: 0.50, discriminationD: 0.19 })).toBe(true)
    expect(isQuestionAttention({ difficultyP: 0.85, discriminationD: 0.40 })).toBe(true)
    expect(isQuestionAttention({ difficultyP: 0.19, discriminationD: 0.40 })).toBe(true)
  })

  it('returns false for standard items and acceptable medium-hard items', () => {
    expect(isQuestionAttention({ difficultyP: 0.60, discriminationD: 0.35 })).toBe(false)
    expect(isQuestionAttention({ difficultyP: 0.20, discriminationD: 0.20 })).toBe(false)
  })
})

describe('getOptionPercent', () => {
  it('returns 0 when totalAnswers is missing, zero, or negative', () => {
    expect(getOptionPercent({ totalAnswers: 0, distractorCounts: { A: 2 } }, 'A')).toBe(0)
    expect(getOptionPercent({ totalAnswers: -5, distractorCounts: { A: 2 } }, 'A')).toBe(0)
    expect(getOptionPercent({ distractorCounts: { A: 2 } }, 'A')).toBe(0)
  })

  it('returns 0 when distractorCounts or option key is missing', () => {
    expect(getOptionPercent({ totalAnswers: 10 }, 'A')).toBe(0)
    expect(getOptionPercent({ totalAnswers: 10, distractorCounts: { A: 5 } }, 'B')).toBe(0)
  })

  it('calculates rounded percentage for valid option counts', () => {
    expect(getOptionPercent({ totalAnswers: 3, distractorCounts: { A: 1, B: 2 } }, 'A')).toBe(33)
    expect(getOptionPercent({ totalAnswers: 3, distractorCounts: { A: 1, B: 2 } }, 'B')).toBe(67)
    expect(getOptionPercent({ totalAnswers: 10, distractorCounts: { Trống: 5 } }, 'Trống')).toBe(50)
  })
})
