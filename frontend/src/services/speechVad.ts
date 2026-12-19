/**
 * Adaptive Speech-Band Voice Activity Detection (VAD) for EduGuard AI Proctoring.
 *
 * Phân biệt tiếng nói / trao đổi liên tục của con người với tiếng bấm chuột,
 * gõ bàn phím, tiếng quạt / điều hòa và tạp âm nền ngắn hạn dựa trên 5 lớp lọc:
 *  1. Tự động hiệu chuẩn nền ồn môi trường (Adaptive Noise Floor EMA + 4s calibration).
 *  2. Năng lượng RMS miền thời gian vượt ngưỡng thích nghi (SNR >= ~10 dB).
 *  3. Tỷ lệ băng tần giọng nói người 300Hz – 3000Hz (loại bỏ tiếng ồn trầm < 260Hz và tiếng click > 3400Hz).
 *  4. Tỷ lệ cắt điểm 0 (Zero-Crossing Rate) & Hệ số đỉnh xung (Crest Factor) để chặn xung nhọn chuột/phím.
 *  5. Cửa sổ trượt thời gian 3 giây (cần >= 1.6s tiếng nói và đoạn liên tục >= 0.6s) + thời gian hạ nhiệt 18s.
 */

export interface SpeechVadConfig {
  /** Chu kỳ lấy mẫu mỗi khung phân tích (ms). Mặc định: 200ms (5 khung/giây). */
  frameIntervalMs: number
  /** Số khung hiệu chuẩn nền ồn ban đầu (20 khung * 200ms = 4 giây). */
  calibrationFrames: number
  /** Độ dài cửa sổ trượt (15 khung * 200ms = 3 giây). */
  windowSize: number
  /** Số khung tiếng nói tối thiểu trong cửa sổ trượt để xác nhận đang nói chuyện (8 * 200ms = 1.6s). */
  minSpeechFramesInWindow: number
  /** Số khung tiếng nói liên tiếp tối thiểu trong cửa sổ (3 * 200ms = 0.6s) để chặn các tiếng ngắn rời rạc. */
  minConsecutiveSpeechFrames: number
  /** Ngưỡng RMS tuyệt đối tối thiểu (chống kích hoạt khi phòng cực kỳ yên tĩnh). */
  minAbsoluteRms: number
  /** Hệ số nhân so với nền ồn thích nghi (SNR gate). */
  noiseFloorMultiplier: number
  /** Phần cộng biên an toàn trên nền ồn. */
  noiseFloorMargin: number
  /** Tỷ lệ năng lượng dải tần giọng nói 300Hz - 3000Hz tối thiểu. */
  minSpeechBandRatio: number
  /** Tỷ lệ năng lượng dải cao 3400Hz - 8000Hz tối đa (lọc tiếng click chuột / gõ phím). */
  maxHighFreqRatio: number
  /** Dải Zero-Crossing Rate hợp lệ của giọng nói người. */
  minZcr: number
  maxZcr: number
  /** Hệ số đỉnh (peak / rms) tối đa; xung nhọn click chuột thường > 7.5. */
  maxCrestFactor: number
  /** Thời gian hạ nhiệt sau khi ghi nhận 1 cảnh báo tiếng nói (ms). */
  cooldownMs: number
}

export const DEFAULT_SPEECH_VAD_CONFIG: SpeechVadConfig = {
  frameIntervalMs: 200,
  calibrationFrames: 20,
  windowSize: 15,
  minSpeechFramesInWindow: 8,
  minConsecutiveSpeechFrames: 3,
  minAbsoluteRms: 0.018,
  noiseFloorMultiplier: 3.2,
  noiseFloorMargin: 0.01,
  minSpeechBandRatio: 0.5,
  maxHighFreqRatio: 0.42,
  minZcr: 0.015,
  maxZcr: 0.24,
  maxCrestFactor: 7.0,
  cooldownMs: 18000
}

export interface VadFrameEvaluation {
  isCalibrating: boolean
  isSpeechFrame: boolean
  triggered: boolean
  rms: number
  noiseFloor: number
  energyThreshold: number
  zcr: number
  crestFactor: number
  speechBandRatio: number
  highFreqRatio: number
  speechFramesInWindow: number
  maxConsecutiveInWindow: number
}

export function computeTimeDomainFeatures(timeDomain: Float32Array): {
  rms: number
  peak: number
  crestFactor: number
  zcr: number
} {
  const n = timeDomain.length
  if (n === 0) {
    return { rms: 0, peak: 0, crestFactor: 0, zcr: 0 }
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

  return { rms, peak, crestFactor, zcr }
}

export function computeFrequencyBandRatios(
  freqDb: Float32Array,
  sampleRate: number,
  fftSize: number
): { speechBandRatio: number; highFreqRatio: number } {
  const binCount = freqDb.length
  if (binCount === 0 || sampleRate <= 0 || fftSize <= 0) {
    return { speechBandRatio: 0, highFreqRatio: 0 }
  }

  const binWidthHz = sampleRate / fftSize
  const minBin = Math.max(1, Math.floor(80 / binWidthHz))
  const maxBin = Math.min(binCount - 1, Math.ceil(8000 / binWidthHz))

  const speechStartBin = Math.max(minBin, Math.round(300 / binWidthHz))
  const speechEndBin = Math.min(maxBin, Math.round(3000 / binWidthHz))

  const highStartBin = Math.max(minBin, Math.round(3400 / binWidthHz))

  let totalPower = 0
  let speechPower = 0
  let highPower = 0

  for (let i = minBin; i <= maxBin; i++) {
    const db = freqDb[i]
    if (!Number.isFinite(db) || db < -110) continue
    const power = Math.pow(10, db / 10)
    totalPower += power
    if (i >= speechStartBin && i <= speechEndBin) {
      speechPower += power
    }
    if (i >= highStartBin) {
      highPower += power
    }
  }

  if (totalPower <= 1e-12) {
    return { speechBandRatio: 0, highFreqRatio: 0 }
  }

  return {
    speechBandRatio: speechPower / totalPower,
    highFreqRatio: highPower / totalPower
  }
}

export class SpeechVadDetector {
  private readonly cfg: SpeechVadConfig
  private noiseFloor = 0.004
  private observedFrames = 0
  private calibrationRmsSamples: number[] = []
  private readonly window: boolean[] = []
  private lastTriggerAt = -Infinity

  constructor(config: Partial<SpeechVadConfig> = {}) {
    this.cfg = { ...DEFAULT_SPEECH_VAD_CONFIG, ...config }
  }

  public reset(): void {
    this.noiseFloor = 0.004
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
    nowMs = Date.now()
  ): VadFrameEvaluation {
    const { rms, crestFactor, zcr } = computeTimeDomainFeatures(timeDomain)
    const { speechBandRatio, highFreqRatio } = computeFrequencyBandRatios(freqDb, sampleRate, fftSize)

    this.observedFrames++

    // Giai đoạn 1: Hiệu chuẩn nền ồn môi trường trong 4 giây đầu tiên (không báo động)
    if (this.observedFrames <= this.cfg.calibrationFrames) {
      this.calibrationRmsSamples.push(rms)
      if (this.observedFrames === this.cfg.calibrationFrames) {
        const sorted = [...this.calibrationRmsSamples].sort((a, b) => a - b)
        // Dùng trung vị (median) để tiếng click hay tiếng mở mic lúc đầu không làm lệch nền ồn
        const median = sorted[Math.floor(sorted.length / 2)] ?? 0.004
        this.noiseFloor = Math.min(0.035, Math.max(0.002, median))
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
        zcr,
        crestFactor,
        speechBandRatio,
        highFreqRatio,
        speechFramesInWindow: 0,
        maxConsecutiveInWindow: 0
      }
    }

    const energyThreshold = Math.max(
      this.cfg.minAbsoluteRms,
      this.noiseFloor * this.cfg.noiseFloorMultiplier + this.cfg.noiseFloorMargin
    )

    // Kiểm tra đồng thời 4 đặc trưng âm học của tiếng nói người
    const passesEnergy = rms >= energyThreshold
    const passesZcr = zcr >= this.cfg.minZcr && zcr <= this.cfg.maxZcr
    const passesCrest = crestFactor <= this.cfg.maxCrestFactor
    const passesSpectrum =
      speechBandRatio >= this.cfg.minSpeechBandRatio &&
      highFreqRatio <= this.cfg.maxHighFreqRatio

    const isSpeechFrame = passesEnergy && passesZcr && passesCrest && passesSpectrum

    // Cập nhật thích nghi nền ồn môi trường chỉ khi không phải tiếng nói
    if (!isSpeechFrame) {
      // Bỏ qua các xung click chuột lớn đột ngột khi cập nhật nền ồn
      const clampedRms = Math.min(rms, this.noiseFloor * 2.5 + 0.008)
      const alpha = clampedRms < this.noiseFloor ? 0.08 : 0.03
      this.noiseFloor = Math.min(
        0.04,
        Math.max(0.002, this.noiseFloor * (1 - alpha) + clampedRms * alpha)
      )
    }

    // Cửa sổ trượt 3 giây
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
      zcr,
      crestFactor,
      speechBandRatio,
      highFreqRatio,
      speechFramesInWindow,
      maxConsecutiveInWindow
    }
  }
}
