import { describe, expect, it } from 'vitest'
import { parseWordText } from '../questionParser'

describe('parseWordText', () => {
  it('returns an empty array for empty or whitespace-only input', () => {
    expect(parseWordText('')).toEqual([])
    expect(parseWordText('   \n\t  \n')).toEqual([])
  })

  it('parses standard Vietnamese question blocks with explicit answer lines', () => {
    const raw = `
Câu 1: Giao thức mạng nào hoạt động ở tầng Transport?
A. IP
B. TCP
C. HTTP
D. Ethernet
Đáp án: B

Câu 2: Cổng mặc định của MySQL là gì?
A. 80
B. 443
C. 3306
D. 5038
Đáp án đúng: C
`
    expect(parseWordText(raw)).toEqual([
      {
        content: 'Giao thức mạng nào hoạt động ở tầng Transport?',
        optA: 'IP',
        optB: 'TCP',
        optC: 'HTTP',
        optD: 'Ethernet',
        correctAnswer: 'B'
      },
      {
        content: 'Cổng mặc định của MySQL là gì?',
        optA: '80',
        optB: '443',
        optC: '3306',
        optD: '5038',
        correctAnswer: 'C'
      }
    ])
  })

  it('splits multiple options on a single line and respects * correct marker', () => {
    const raw = `
1. 1 + 1 bằng mấy?
A. 1   *B. 2   C. 3   D. 4

2) Thủ đô của Việt Nam?
*A) Hà Nội   B) Đà Nẵng   C) Huế   D) Cần Thơ
`
    expect(parseWordText(raw)).toEqual([
      {
        content: '1 + 1 bằng mấy?',
        optA: '1',
        optB: '2',
        optC: '3',
        optD: '4',
        correctAnswer: 'B'
      },
      {
        content: 'Thủ đô của Việt Nam?',
        optA: 'Hà Nội',
        optB: 'Đà Nẵng',
        optC: 'Huế',
        optD: 'Cần Thơ',
        correctAnswer: 'A'
      }
    ])
  })

  it('supports * correct marker on separate option lines', () => {
    const raw = `
Question 1: Which language runs natively in the browser?
A. Python
B. C#
*C. JavaScript
D. Java
`
    expect(parseWordText(raw)).toEqual([
      {
        content: 'Which language runs natively in the browser?',
        optA: 'Python',
        optB: 'C#',
        optC: 'JavaScript',
        optD: 'Java',
        correctAnswer: 'C'
      }
    ])
  })

  it('supports alternative answer labels (ĐA, Answer, Key) and multi-line question content', () => {
    const raw = `
Câu 1: Đoạn văn dòng đầu
nối tiếp sang dòng thứ hai
A. Lựa chọn 1
B. Lựa chọn 2
Key: B

2: Another question
A. First
B. Second
Answer: A

3. Third question
A. X
B. Y
ĐA: B
`
    expect(parseWordText(raw)).toEqual([
      {
        content: 'Đoạn văn dòng đầu nối tiếp sang dòng thứ hai',
        optA: 'Lựa chọn 1',
        optB: 'Lựa chọn 2',
        optC: '',
        optD: '',
        correctAnswer: 'B'
      },
      {
        content: 'Another question',
        optA: 'First',
        optB: 'Second',
        optC: '',
        optD: '',
        correctAnswer: 'A'
      },
      {
        content: 'Third question',
        optA: 'X',
        optB: 'Y',
        optC: '',
        optD: '',
        correctAnswer: 'B'
      }
    ])
  })

  it('normalizes Cyrillic homoglyph option letters (А, В, С)', () => {
    const raw = `
1. Cyrillic options test
А. Alpha   *В. Beta   С. Gamma   D. Delta
`
    expect(parseWordText(raw)).toEqual([
      {
        content: 'Cyrillic options test',
        optA: 'Alpha',
        optB: 'Beta',
        optC: 'Gamma',
        optD: 'Delta',
        correctAnswer: 'B'
      }
    ])
  })

  it('skips incomplete questions without optA and optB and defaults correctAnswer to A', () => {
    const raw = `
1. Incomplete question without optB
A. Only A

2. Valid question without answer marker
A. Option A
B. Option B
`
    expect(parseWordText(raw)).toEqual([
      {
        content: 'Valid question without answer marker',
        optA: 'Option A',
        optB: 'Option B',
        optC: '',
        optD: '',
        correctAnswer: 'A'
      }
    ])
  })
})
