export interface QuestionPsychometrics {
  difficultyP: number;
  discriminationD: number;
  totalAnswers?: number;
  distractorCounts?: Record<string, number>;
}

/**
 * Returns true when a question has healthy difficulty (0.40 <= P < 0.85)
 * and acceptable discrimination (D >= 0.20).
 */
export function isQuestionStandard(q: QuestionPsychometrics): boolean {
  return q.difficultyP >= 0.40 && q.difficultyP < 0.85 && q.discriminationD >= 0.20
}

/**
 * Returns true when a question needs review: inverted or low discrimination (D < 0.20),
 * too easy (P >= 0.85), or too hard (P < 0.20).
 */
export function isQuestionAttention(q: QuestionPsychometrics): boolean {
  return q.discriminationD < 0 || q.difficultyP >= 0.85 || q.difficultyP < 0.20 || q.discriminationD < 0.20
}

/**
 * Calculates the rounded percentage of responses for a given option.
 */
export function getOptionPercent(
  q: Pick<QuestionPsychometrics, 'totalAnswers' | 'distractorCounts'>,
  opt: string
): number {
  if (!q.totalAnswers || q.totalAnswers <= 0) return 0
  return Math.round(((q.distractorCounts?.[opt] || 0) / q.totalAnswers) * 100)
}
