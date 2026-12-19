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
function synthesizeMouseClick(amp = 0.5): { timeDomain: Float32Array; freqDb: Float32Array } {
  const timeDomain = new Float32Array(FFT_SIZE)
  const freqDb = new Float32Array(BIN_COUNT).fill(-85)
  const binWidth = SAMPLE_RATE / FFT_SIZE

  for (let i = 100; i < 112; i++) {
    const decay = Math.exp(-(i - 100) / 3)
    timeDomain[i] = amp * decay * (i % 2 === 0 ? 1 : -1)
  }

  for (let b = Math.round(3500 / binWidth); b < Math.round(7800 / binWidth); b++) {
    freqDb[b] = -26
  }
  return { timeDomain, freqDb }
}

function calibrateQuietRoom(detector: SpeechVadDetector, startTimeMs = 0): number {
  const quiet = synthesizeSignal([{ freqHz: 80, amp: 0.003 }])
  let t = startTimeMs
  for (let i = 0; i < 20; i++) {
    const res = detector.evaluateFrame(quiet.timeDomain, quiet.freqDb, SAMPLE_RATE, FFT_SIZE, t, false)
    expect(res.triggered).toBe(false)
    t += 100
  }
  return t
}

describe('SpeechVadDetector (Adaptive Speech-Band VAD)', () => {
  it('ignores quiet room noise and continuous low-frequency fan/AC hum (< 115Hz)', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    const fanHum = synthesizeSignal([
      { freqHz: 60, amp: 0.035 },
      { freqHz: 100, amp: 0.025 }
    ])

    let triggers = 0
    for (let i = 0; i < 60; i++) {
      const res = detector.evaluateFrame(fanHum.timeDomain, fanHum.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 100
    }
    expect(triggers).toBe(0)
  })

  it('completely rejects repeated loud mouse clicks and keyboard taps', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    const quiet = synthesizeSignal([{ freqHz: 80, amp: 0.003 }])
    const click = synthesizeMouseClick(0.6)

    let triggers = 0
    // Bấm chuột mạnh liên tục mỗi 0.4 giây trong 15 giây
    for (let i = 0; i < 150; i++) {
      const frame = i % 4 === 0 ? click : quiet
      const res = detector.evaluateFrame(frame.timeDomain, frame.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 100
    }
    expect(triggers).toBe(0)
  })

  it('rejects a single brief cough / click sound (< 0.3s)', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    const quiet = synthesizeSignal([{ freqHz: 80, amp: 0.003 }])
    const briefSound = synthesizeSignal([
      { freqHz: 500, amp: 0.05 },
      { freqHz: 1200, amp: 0.03 }
    ])

    let triggers = 0
    for (let i = 0; i < 2; i++) {
      const res = detector.evaluateFrame(briefSound.timeDomain, briefSound.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 100
    }
    for (let i = 0; i < 30; i++) {
      const res = detector.evaluateFrame(quiet.timeDomain, quiet.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 100
    }
    expect(triggers).toBe(0)
  })

  it('reliably detects deep male voice saying a short hint like "đáp án B" (~0.7s)', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    // Giọng nam trầm (F0 = 135Hz chủ đạo + formant F1 = 520Hz, F2 = 1350Hz) kể cả âm lượng vừa phải (micro laptop)
    const maleVoice = synthesizeSignal([
      { freqHz: 135, amp: 0.022 },
      { freqHz: 520, amp: 0.014 },
      { freqHz: 1350, amp: 0.008 }
    ])
    const quiet = synthesizeSignal([{ freqHz: 80, amp: 0.003 }])

    // Mô phỏng "đáp" (200ms) - nghỉ (100ms) - "án" (200ms) - nghỉ (100ms) - "B" (200ms)
    const pattern = [true, true, false, true, true, false, true, true, false, false]
    let triggers = 0
    for (const active of pattern) {
      const sig = active ? maleVoice : quiet
      const res = detector.evaluateFrame(sig.timeDomain, sig.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) triggers++
      t += 100
    }
    expect(triggers).toBe(1)
  })

  it('detects loud sustained speaking rapidly (~0.4s) once and enforces 10s cooldown', () => {
    const detector = new SpeechVadDetector()
    let t = calibrateQuietRoom(detector, 1000)

    const loudSpeech = synthesizeSignal([
      { freqHz: 180, amp: 0.14 },
      { freqHz: 700, amp: 0.10 },
      { freqHz: 1900, amp: 0.05 }
    ])

    let triggers = 0
    let firstTriggerFrame = -1
    // Nói to liên tục 5 giây -> bắt ngay ở khung thứ 4 (~400ms) và chỉ kích hoạt đúng 1 lần nhờ hạ nhiệt 10s
    for (let i = 0; i < 50; i++) {
      const res = detector.evaluateFrame(loudSpeech.timeDomain, loudSpeech.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) {
        if (firstTriggerFrame === -1) firstTriggerFrame = i + 1
        triggers++
      }
      t += 100
    }
    expect(firstTriggerFrame).toBeLessThanOrEqual(5)
    expect(triggers).toBe(1)

    // Hết hạ nhiệt 10s mà vẫn nói -> kích hoạt lần 2 ngay lập tức
    t += 11000
    let secondTriggers = 0
    for (let i = 0; i < 6; i++) {
      const res = detector.evaluateFrame(loudSpeech.timeDomain, loudSpeech.freqDb, SAMPLE_RATE, FFT_SIZE, t)
      if (res.triggered) secondTriggers++
      t += 100
    }
    expect(secondTriggers).toBe(1)
  })
})
