import { describe, it, expect } from 'vitest'
import { SpeechVadDetector } from '../../services/speechVad'

const SAMPLE_RATE = 48000
const FFT_SIZE = 1024
const BIN_COUNT = FFT_SIZE / 2

/** Tạo khung tín hiệu sin tổng hợp ở các tần số xác định cùng phổ tần dB tương ứng */
function synthesizeSignal(
  harmonics: { freqHz: number; amp: number }[],
  sampleRate = SAMPLE_RATE,
  fftSize = FFT_SIZE
): { timeDomain: Float32Array; freqDb: Float32Array } {
  const timeDomain = new Float32Array(fftSize)
  const freqDb = new Float32Array(fftSize / 2).fill(-95)
  const binWidth = sampleRate / fftSize

  for (let i = 0; i < fftSize; i++) {
    let val = 0
    for (const h of harmonics) {
      val += h.amp * Math.sin((2 * Math.PI * h.freqHz * i) / sampleRate)
    }
    timeDomain[i] = val
  }

  for (const h of harmonics) {
    const centerBin = Math.round(h.freqHz / binWidth)
    const peakDb = 20 * Math.log10(Math.max(h.amp, 1e-5))
    for (let offset = -1; offset <= 1; offset++) {
      const idx = centerBin + offset
      if (idx >= 0 && idx < freqDb.length) {
        const attenuation = offset === 0 ? 0 : -6
        freqDb[idx] = Math.max(freqDb[idx] ?? -95, peakDb + attenuation)
      }
    }
  }

  return { timeDomain, freqDb }
}

/** Tạo xung nhọn giống tiếng bấm chuột (spike 2ms + năng lượng tần số cao) */
function synthesizeMouseClick(amp = 0.45): { timeDomain: Float32Array; freqDb: Float32Array } {
  const timeDomain = new Float32Array(FFT_SIZE)
  const freqDb = new Float32Array(BIN_COUNT).fill(-85)
  const binWidth = SAMPLE_RATE / FFT_SIZE

  // Xung nhọn rất ngắn (~10 mẫu ở đầu khung) tạo crest factor cực lớn (> 9)
  for (let i = 100; i < 112; i++) {
    const decay = Math.exp(-(i - 100) / 3)
    timeDomain[i] = amp * decay * (i % 2 === 0 ? 1 : -1)
  }

  // Tiếng click có phổ rộng nghiêng về dải cao > 3500 Hz
  for (let b = Math.round(2500 / binWidth); b < Math.round(7500 / binWidth); b++) {
    freqDb[b] = -28
  }
  return { timeDomain, freqDb }
}

function calibrateQuietRoom(detector: SpeechVadDetector, startTimeMs = 0): number {
  const quiet = synthesizeSignal([{ freqHz: 120, amp: 0.004 }])
  let t = startTimeMs
  for (let i = 0; i < 20; i++) {
    const res = detector.evaluateFrame(quiet.timeDomain, quiet.freqDb, SAMPLE_RATE, FFT_SIZE, t)
    expect(res.triggered).toBe(false)
    t += 200
  }
  return t
}

describe('SpeechVadDetector (Adaptive Speech-Band VAD)', () => {
  it('ignores quiet room noise and continuous low-frequency laptop fan hum', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    // Tiếng quạt / điều hòa tần số thấp 120Hz + 180Hz mạnh hơn nhưng nằm ngoài dải giọng nói
    const fanHum = synthesizeSignal([
      { freqHz: 110, amp: 0.04 },
      { freqHz: 180, amp: 0.025 }
    ])

    let triggers = 0
    for (let i = 0; i < 40; i++) {
      const res = detector.evaluateFrame(fanHum.timeDomain, fanHum.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 200
    }
    expect(triggers).toBe(0)
  })

  it('completely rejects repeated loud mouse clicks during exam taking', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    const quiet = synthesizeSignal([{ freqHz: 120, amp: 0.004 }])
    const click = synthesizeMouseClick(0.55)

    let triggers = 0
    // Mô phỏng bấm chuột liên tục mỗi 0.6 giây trong 15 giây
    for (let i = 0; i < 75; i++) {
      const frame = i % 3 === 0 ? click : quiet
      const res = detector.evaluateFrame(frame.timeDomain, frame.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 200
    }
    expect(triggers).toBe(0)
  })

  it('rejects brief transient vocal sound (single cough / throat clear < 0.8s)', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    const quiet = synthesizeSignal([{ freqHz: 120, amp: 0.004 }])
    const speech = synthesizeSignal([
      { freqHz: 520, amp: 0.06 },
      { freqHz: 1250, amp: 0.045 },
      { freqHz: 2300, amp: 0.025 }
    ])

    let triggers = 0
    // Chỉ ho/hắng giọng 3 khung (0.6s) rồi im lặng trở lại
    for (let i = 0; i < 3; i++) {
      const res = detector.evaluateFrame(speech.timeDomain, speech.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 200
    }
    for (let i = 0; i < 20; i++) {
      const res = detector.evaluateFrame(quiet.timeDomain, quiet.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 200
    }
    expect(triggers).toBe(0)
  })

  it('reliably detects sustained human speech / conversation (>= 1.6s) and enforces cooldown', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    // Giọng nói người thật có các formant đặc trưng 500Hz, 1200Hz, 2200Hz
    const speech = synthesizeSignal([
      { freqHz: 500, amp: 0.065 },
      { freqHz: 1200, amp: 0.045 },
      { freqHz: 2200, amp: 0.025 }
    ])

    let triggers = 0
    // Nói liên tục 6 giây (30 khung * 200ms) -> chỉ kích hoạt đúng 1 lần nhờ cơ chế hạ nhiệt 18s
    for (let i = 0; i < 30; i++) {
      const res = detector.evaluateFrame(speech.timeDomain, speech.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 200
    }
    expect(triggers).toBe(1)

    // Sau khi hết thời gian hạ nhiệt (18s) mà vẫn tiếp tục nói chuyện -> bắt tiếp lần 2
    t += 19000
    let secondTriggers = 0
    for (let i = 0; i < 12; i++) {
      const res = detector.evaluateFrame(speech.timeDomain, speech.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) secondTriggers++
      t += 200
    }
    expect(secondTriggers).toBe(1)
  })
})
