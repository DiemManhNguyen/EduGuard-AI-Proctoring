import { FaceLandmarker, FilesetResolver } from '@mediapipe/tasks-vision'

export interface EyeGazeReading {
  direction: 'center' | 'left' | 'right' | 'down'
  confidence: number
  isBlinking: boolean
  lookLeft: number
  lookRight: number
  lookDown: number
}

const WASM_BASE_URL = 'https://cdn.jsdelivr.net/npm/@mediapipe/tasks-vision@1.2.3/wasm'
const FACE_LANDMARKER_MODEL_URL =
  'https://storage.googleapis.com/mediapipe-models/face_landmarker/face_landmarker/float16/1/face_landmarker.task'

let faceLandmarker: FaceLandmarker | null = null
let initPromise: Promise<boolean> | null = null
let lastTimestampMs = 0

const createLandmarkerWithDelegate = async (
  vision: Awaited<ReturnType<typeof FilesetResolver.forVisionTasks>>,
  delegate: 'GPU' | 'CPU'
): Promise<FaceLandmarker> => {
  return FaceLandmarker.createFromOptions(vision, {
    baseOptions: {
      modelAssetPath: FACE_LANDMARKER_MODEL_URL,
      delegate
    },
    outputFaceBlendshapes: true,
    runningMode: 'VIDEO',
    numFaces: 1
  })
}

/**
 * Khởi tạo singleton MediaPipe FaceLandmarker để theo dõi hướng ánh mắt (Eye Gaze).
 * Tự fallback sang CPU nếu GPU không khả dụng, và trả false nếu không tải được WASM/model.
 */
export const initEyeGazeTracker = async (): Promise<boolean> => {
  if (faceLandmarker) return true
  if (initPromise) return initPromise

  initPromise = (async () => {
    try {
      const vision = await FilesetResolver.forVisionTasks(WASM_BASE_URL)
      try {
        faceLandmarker = await createLandmarkerWithDelegate(vision, 'GPU')
      } catch (gpuErr) {
        console.warn('[EyeGaze] Không thể khởi tạo GPU delegate, chuyển sang CPU:', gpuErr)
        faceLandmarker = await createLandmarkerWithDelegate(vision, 'CPU')
      }
      lastTimestampMs = 0
      return true
    } catch (err) {
      console.warn('[EyeGaze] Không thể khởi tạo MediaPipe FaceLandmarker:', err)
      faceLandmarker = null
      return false
    } finally {
      initPromise = null
    }
  })()

  return initPromise
}

/**
 * Phân tích hướng liếc mắt (trái/phải/xuống) từ blendshapes của khung hình webcam hiện tại.
 */
export const analyzeEyeGaze = (video: HTMLVideoElement, timestampMs: number): EyeGazeReading | null => {
  if (!faceLandmarker || video.readyState < 2 || video.videoWidth === 0 || video.videoHeight === 0) {
    return null
  }

  try {
    const safeTs = Math.max(Math.floor(timestampMs), lastTimestampMs + 1)
    lastTimestampMs = safeTs

    const result = faceLandmarker.detectForVideo(video, safeTs)
    const categories = result.faceBlendshapes?.[0]?.categories
    if (!categories || categories.length === 0) {
      return null
    }

    const scores: Record<string, number> = {}
    for (const cat of categories) {
      scores[cat.categoryName] = cat.score
    }

    const blink = ((scores['eyeBlinkLeft'] ?? 0) + (scores['eyeBlinkRight'] ?? 0)) / 2
    const lookLeft = ((scores['eyeLookOutLeft'] ?? 0) + (scores['eyeLookInRight'] ?? 0)) / 2
    const lookRight = ((scores['eyeLookOutRight'] ?? 0) + (scores['eyeLookInLeft'] ?? 0)) / 2
    const lookDown = ((scores['eyeLookDownLeft'] ?? 0) + (scores['eyeLookDownRight'] ?? 0)) / 2

    if (blink >= 0.52) {
      return {
        direction: 'center',
        confidence: blink,
        isBlinking: true,
        lookLeft,
        lookRight,
        lookDown
      }
    }

    if (lookLeft >= 0.55 && lookLeft > lookRight + 0.12) {
      return {
        direction: 'left',
        confidence: lookLeft,
        isBlinking: false,
        lookLeft,
        lookRight,
        lookDown
      }
    }

    if (lookRight >= 0.55 && lookRight > lookLeft + 0.12) {
      return {
        direction: 'right',
        confidence: lookRight,
        isBlinking: false,
        lookLeft,
        lookRight,
        lookDown
      }
    }

    if (lookDown >= 0.62) {
      return {
        direction: 'down',
        confidence: lookDown,
        isBlinking: false,
        lookLeft,
        lookRight,
        lookDown
      }
    }

    return {
      direction: 'center',
      confidence: Math.max(0, 1 - Math.max(lookLeft, lookRight, lookDown)),
      isBlinking: false,
      lookLeft,
      lookRight,
      lookDown
    }
  } catch (err) {
    console.warn('[EyeGaze] Lỗi phân tích khung hình ánh mắt:', err)
    return null
  }
}

/**
 * Giải phóng tài nguyên MediaPipe WebGL/WASM khi kết thúc hoặc rời phòng thi.
 */
export const disposeEyeGazeTracker = (): void => {
  if (faceLandmarker) {
    try {
      faceLandmarker.close()
    } catch {
      // Bỏ qua lỗi khi đóng instance đã giải phóng
    }
    faceLandmarker = null
  }
  initPromise = null
  lastTimestampMs = 0
}
