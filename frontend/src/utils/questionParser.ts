export interface QuestionForm {
  content: string;
  optA: string;
  optB: string;
  optC: string;
  optD: string;
  correctAnswer: string;
  imageUrl?: string;
  [key: string]: string | undefined;
}

/**
 * Parses raw Word/plain-text exam content into structured multiple-choice questions.
 * Supports multi-option lines (e.g. "A. 1   B. 2   C. 3   D. 4"), `*` correct markers,
 * Cyrillic homoglyphs (А, В, С), and explicit answer lines ("Đáp án: B", "Answer: C", etc.).
 */
export function parseWordText(rawText: string): QuestionForm[] {
  const text = rawText.trim()
  if (!text) return []

  const rawLines = text.split('\n').map(l => l.trim()).filter(l => l.length > 0)
  // Tách các đáp án nằm chung trên cùng 1 dòng (VD: "A. 1   B. 2   C. 3   D. 4")
  const lines: string[] = []
  for (const rawLine of rawLines) {
    if (/^\*?[AА][\.\)]/i.test(rawLine) && /\s+\*?[BВ][\.\)]/i.test(rawLine)) {
      const parts = rawLine.split(/\s+(?=\*?[B-DВС][\.\)])/i).map(p => p.trim()).filter(Boolean)
      lines.push(...parts)
    } else {
      lines.push(rawLine)
    }
  }

  const result: QuestionForm[] = []
  let currentQ: Partial<QuestionForm> = {}

  const pushCurrent = () => {
    if (currentQ.content && currentQ.optA && currentQ.optB) {
      result.push({
        content: currentQ.content,
        optA: currentQ.optA || '',
        optB: currentQ.optB || '',
        optC: currentQ.optC || '',
        optD: currentQ.optD || '',
        correctAnswer: currentQ.correctAnswer || 'A'
      })
    }
  }

  for (const line of lines) {
    // 1. Nhận diện bắt đầu câu hỏi mới: "Câu 1:", "Câu 1.", "1.", "1:", "Question 1:"
    const questionMatch = line.match(/^(?:Câu\s*\d+[\.:\)]|\d+[\.:\)]|Question\s*\d+[\.:\)])\s*(.+)$/i)
    if (questionMatch) {
      pushCurrent()
      currentQ = { content: questionMatch[1].trim(), correctAnswer: 'A' }
      continue
    }

    // 2. Nhận diện đáp án A, B, C, D (hỗ trợ dấu * ở đầu để đánh dấu đáp án đúng)
    const optMatch = line.match(/^(\*)?([A-DАВС])[\.\)]\s*(.+)$/i)
    if (optMatch) {
      const isMarkedCorrect = Boolean(optMatch[1])
      const rawLetter = optMatch[2].toUpperCase()
      const letter = rawLetter === 'А' ? 'A' : rawLetter === 'В' ? 'B' : rawLetter === 'С' ? 'C' : rawLetter
      const optText = optMatch[3].trim()
      if (letter === 'A') currentQ.optA = optText
      if (letter === 'B') currentQ.optB = optText
      if (letter === 'C') currentQ.optC = optText
      if (letter === 'D') currentQ.optD = optText
      if (isMarkedCorrect) currentQ.correctAnswer = letter
      continue
    }

    // 3. Nhận diện đáp án đúng: "Đáp án: A", "Đáp án đúng: B", "ĐA: B", "Answer: C", "Key: D"
    const ansMatch = line.match(/^(?:Đáp\s*án(?:\s*đúng)?|ĐA|Answer|Key)[\s.:=]+([A-D])/i)
    if (ansMatch) {
      currentQ.correctAnswer = ansMatch[1].toUpperCase()
      continue
    }

    // 4. Nếu dòng phụ nối dài nội dung câu hỏi
    if (currentQ.content && !currentQ.optA) {
      currentQ.content += ' ' + line
    }
  }

  pushCurrent()
  return result
}
