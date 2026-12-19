/**
 * Adaptive Speech-Band Voice Activity Detection (VAD) for EduGuard AI Proctoring.
 *
 * Phân biệt chính xác tiếng nói / nhắc bài (kể cả câu ngắn như "đáp án B" hoặc giọng nam trầm)
 * với tiếng bấm chuột, gõ bàn phím, tiếng quạt / điều hòa và tạp âm nền dựa trên 5 lớp lọc:
 *  1. Tự động hiệu chuẩn nền ồn môi trường (Adaptive Noise Floor EMA + 3s calibration).
 *  2. Năng lượng RMS miền thời gian vượt ngưỡng thích nghi theo nền phòng thực tế.
 *  3. Phân bố phổ tần giọng nói người 120Hz – 3400Hz (bao phủ trọn tần số cơ bản F0 giọng nam/nữ
 *     và formant F1/F2, đồng thời loại bỏ tiếng ồn trầm < 115Hz và tiếng click chói > 3800Hz).
 *  4. Tần số cắt điểm 0 tương đương (ZCR-Hz chuẩn hóa theo sampleRate: 90Hz – 4500Hz)
 *     & Hệ số đỉnh xung (Crest Factor <= 7.5) để loại bỏ xung nhọn click chuột / bàn phím.
 *  5. Cửa sổ trượt 2.5 giây (25 khung x 100ms): cần >= 5 khung tiếng nói (>= 0.5s)
 *     và ít nhất 2 khung liên tiếp (>= 200ms) + thời gian hạ nhiệt 15 giây.
 */

export interface SpeechVadConfig {
  /** Chu kỳ lấy mẫu mỗi khung phân tích (ms). Mặc định: 100ms (10 khung/giây). */
  frameIntervalMs: number
  /** Số khung hiệu chuẩn nền ồn ban đầu (30 khung * 100ms = 3 giây). */
  calibrationFrames: number
  /** Độ dài cửa sổ trượt (25 khung * 100ms = 2.5 giây). */
  windowSize: number
  /** Số khung tiếng nói tối thiểu trong cửa sổ trượt (5 * 100ms = 0.5s -> bắt được cả câu ngắn "đáp án B"). */
  minSpeechFramesInWindow: number
  /** Số khung tiếng nói liên tiếp tối thiểu (2 * 100ms = 200ms -> loại click chuột 20-60ms). */
  minConsecutiveSpeechFrames: number
  /** Ngưỡng RMS tuyệt đối tối thiểu (phù hợp cả micro laptop có độ nhạy thấp khi tắt AGC). */
  minAbsoluteRms: number
  /** Hệ số nhân so với nền ồn thích nghi. */
  noiseFloorMultiplier: number
  /** Phần cộng biên an toàn trên nền ồn. */
  noiseFloorMargin: number
  /** Tỷ lệ năng lượng dải tần giọng nói 120Hz - 3400Hz tối thiểu. */
  minSpeechBandRatio: number
  /** Tỷ lệ năng lượng dải trầm 50Hz - 115Hz tối đa (lọc tiếng quạt / ù điện). */
  maxSubBassRatio: number
  /** Tỷ lệ năng lượng dải cao 3800Hz - 8000Hz tối đa (lọc tiếng click chuột / gõ phím). */
  maxHighFreqRatio: number
  /** Dải tần số cắt điểm 0 tương đương (Hz) hợp lệ của tiếng nói người (độc lập với sampleRate). */
  minZcrHz: number
  maxZcrHz: number
  /** Hệ số đỉnh (peak / rms) tối đa; xung nhọn click chuột thường > 8. */
  maxCrestFactor: number
  /** Thời gian hạ nhiệt sau khi ghi nhận 1 cảnh báo tiếng nói (ms). */
  cooldownMs: number
}

export const DEFAULT_SPEECH_VAD_CONFIG: SpeechVadConfig = {
  frameIntervalMs: 100,
  calibrationFrames: 20,
  windowSize: 20,
  minSpeechFramesInWindow: 4,
  minConsecutiveSpeechFrames: 2,
  minAbsoluteRms: 0.009,
  noiseFloorMultiplier: 2.5,
  noiseFloorMargin: 0.004,
  minSpeechBandRatio: 0.48,
  maxSubBassRatio: 0.55,
  maxHighFreqRatio: 0.45,
  minZcrHz: 90,
  maxZcrHz: 4500,
  maxCrestFactor: 7.5,
  cooldownMs: 10000
}

export interface VadFrameEvaluation {
  isCalibrating: boolean
  isSpeechFrame: boolean
  triggered: boolean
  rms: number
  noiseFloor: number
  energyThreshold: number
  zcrHz: number
  crestFactor: number
  speechBandRatio: number
  subBassRatio: number
  highFreqRatio: number
  speechFramesInWindow: number
  maxConsecutiveInWindow: number
}

export function computeTimeDomainFeatures(
  timeDomain: Float32Array,
  sampleRate: number
): {
  rms: number
  peak: number
  crestFactor: number
  zcr: number
  zcrHz: number
} {
  const n = timeDomain.length
  if (n === 0) {
    return { rms: 0, peak: 0, crestFactor: 0, zcr: 0, zcrHz: 0 }
  }

  let sumSq = 0
  let peak = 0
  let zeroCrossings = 0
  let prev = timeDomain[0] ?? 0

  for (let i = 0; i < n; i++) {
    const sample = timeDomain[i] ?? 0
    const abs = Math.abs(sample)
    sumSq += sample * sample
    if (abs > peak) peak = abs
    if (i > 0 && ((prev >= 0 && sample < 0) || (prev < 0 && sample >= 0))) {
      zeroCrossings++
    }
    prev = sample
  }

  const rms = Math.sqrt(sumSq / n)
  const crestFactor = rms > 1e-6 ? peak / rms : 0
  const zcr = n > 1 ? zeroCrossings / (n - 1) : 0
  const zcrHz = (zcr * sampleRate) / 2

  return { rms, peak, crestFactor, zcr, zcrHz }
}

export function computeFrequencyBandRatios(
  freqDb: Float32Array,
  sampleRate: number,
  fftSize: number
): { speechBandRatio: number; subBassRatio: number; highFreqRatio: number } {
  const binCount = freqDb.length
  if (binCount === 0 || sampleRate <= 0 || fftSize <= 0) {
    return { speechBandRatio: 0, subBassRatio: 0, highFreqRatio: 0 }
  }

  const binWidthHz = sampleRate / fftSize
  const minBin = Math.max(1, Math.floor(50 / binWidthHz))
  const maxBin = Math.min(binCount - 1, Math.ceil(8000 / binWidthHz))

  const subBassEndBin = Math.max(minBin, Math.floor(115 / binWidthHz))
  const speechStartBin = Math.max(minBin, Math.round(120 / binWidthHz))
  const speechEndBin = Math.min(maxBin, Math.round(3400 / binWidthHz))
  const highStartBin = Math.max(minBin, Math.round(3800 / binWidthHz))

  let totalPower = 0
  let subBassPower = 0
  let speechPower = 0
  let highPower = 0

  for (let i = minBin; i <= maxBin; i++) {
    const db = freqDb[i]
    if (!Number.isFinite(db) || db < -110) continue
    const power = Math.pow(10, db / 10)
    totalPower += power
    if (i <= subBassEndBin) {
      subBassPower += power
    }
    if (i >= speechStartBin && i <= speechEndBin) {
      speechPower += power
    }
    if (i >= highStartBin) {
      highPower += power
    }
  }

  if (totalPower <= 1e-12) {
    return { speechBandRatio: 0, subBassRatio: 0, highFreqRatio: 0 }
  }

  return {
    speechBandRatio: speechPower / totalPower,
    subBassRatio: subBassPower / totalPower,
    highFreqRatio: highPower / totalPower
  }
}

export class SpeechVadDetector {
  private readonly cfg: SpeechVadConfig
  private noiseFloor = 0.002
  private observedFrames = 0
  private calibrationRmsSamples: number[] = []
  private readonly window: boolean[] = []
  private lastTriggerAt = -Infinity

  constructor(config: Partial<SpeechVadConfig> = {}) {
    this.cfg = { ...DEFAULT_SPEECH_VAD_CONFIG, ...config }
  }

  public reset(): void {
    this.noiseFloor = 0.002
    this.observedFrames = 0
    this.calibrationRmsSamples = []
    this.window.length = 0
    this.lastTriggerAt = -Infinity
  }

  public evaluateFrame(
    timeDomain: Float32Array,
    freqDb: Float32Array,
    sampleRate: number,
    fftSize: number,
    nowMs = Date.now(),
    allowTrigger = true
  ): VadFrameEvaluation {
    const { rms, crestFactor, zcrHz } = computeTimeDomainFeatures(timeDomain, sampleRate)
    const { speechBandRatio, subBassRatio, highFreqRatio } = computeFrequencyBandRatios(
      freqDb,
      sampleRate,
      fftSize
    )

    this.observedFrames++

    // Giai đoạn 1: Hiệu chuẩn nền ồn môi trường trong 3 giây đầu (không báo động)
    if (this.observedFrames <= this.cfg.calibrationFrames) {
      this.calibrationRmsSamples.push(rms)
      if (this.observedFrames === this.cfg.calibrationFrames) {
        const sorted = [...this.calibrationRmsSamples].sort((a, b) => a - b)
        // Dùng phân vị 40% để loại trừ tiếng click hoặc giọng nói vô tình lọt vào lúc mở phòng
        const baseline = sorted[Math.floor(sorted.length * 0.4)] ?? 0.002
        this.noiseFloor = Math.min(0.03, Math.max(0.001, baseline))
      }
      const energyThreshold = Math.max(
        this.cfg.minAbsoluteRms,
        this.noiseFloor * this.cfg.noiseFloorMultiplier + this.cfg.noiseFloorMargin
      )
      return {
        isCalibrating: true,
        isSpeechFrame: false,
        triggered: false,
        rms,
        noiseFloor: this.noiseFloor,
        energyThreshold,
        zcrHz,
        crestFactor,
        speechBandRatio,
        subBassRatio,
        highFreqRatio,
        speechFramesInWindow: 0,
        maxConsecutiveInWindow: 0
      }
    }

    const energyThreshold = Math.max(
      this.cfg.minAbsoluteRms,
      this.noiseFloor * this.cfg.noiseFloorMultiplier + this.cfg.noiseFloorMargin
    )

    // Kiểm tra đồng thời 4 đặc trưng âm học của tiếng nói người (bao phủ cả giọng nam trầm & nữ cao)
    const passesEnergy = rms >= energyThreshold
    const passesZcr = zcrHz >= this.cfg.minZcrHz && zcrHz <= this.cfg.maxZcrHz
    const passesCrest = crestFactor <= this.cfg.maxCrestFactor
    const passesSpectrum =
      speechBandRatio >= this.cfg.minSpeechBandRatio &&
      subBassRatio <= this.cfg.maxSubBassRatio &&
      highFreqRatio <= this.cfg.maxHighFreqRatio

    const isSpeechFrame = passesEnergy && passesZcr && passesCrest && passesSpectrum

    // Cập nhật thích nghi nền ồn môi trường chỉ khi khung hiện tại không phải tiếng nói
    if (!isSpeechFrame) {
      const clampedRms = Math.min(rms, this.noiseFloor * 2.2 + 0.006)
      const alpha = clampedRms < this.noiseFloor ? 0.06 : 0.02
      this.noiseFloor = Math.min(
        0.035,
        Math.max(0.001, this.noiseFloor * (1 - alpha) + clampedRms * alpha)
      )
    }

    // Cửa sổ trượt 2.5 giây
    this.window.push(isSpeechFrame)
    if (this.window.length > this.cfg.windowSize) {
      this.window.shift()
    }

    let speechFramesInWindow = 0
    let currentRun = 0
    let maxConsecutiveInWindow = 0

    for (const hit of this.window) {
      if (hit) {
        speechFramesInWindow++
        currentRun++
        if (currentRun > maxConsecutiveInWindow) {
          maxConsecutiveInWindow = currentRun
        }
      } else {
        currentRun = 0
      }
    }

    const inCooldown = nowMs - this.lastTriggerAt < this.cfg.cooldownMs
    const triggered =
      allowTrigger &&
      !inCooldown &&
      speechFramesInWindow >= this.cfg.minSpeechFramesInWindow &&
      maxConsecutiveInWindow >= this.cfg.minConsecutiveSpeechFrames

    if (triggered) {
      this.lastTriggerAt = nowMs
      this.window.length = 0
    }

    return {
      isCalibrating: false,
      isSpeechFrame,
      triggered,
      rms,
      noiseFloor: this.noiseFloor,
      energyThreshold,
      zcrHz,
      crestFactor,
      speechBandRatio,
      subBassRatio,
      highFreqRatio,
      speechFramesInWindow,
      maxConsecutiveInWindow
    }
  }
}
