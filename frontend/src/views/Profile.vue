<template>
    <div class="max-w-2xl mx-auto w-full pt-2 sm:pt-4">
      <header class="mb-5 sm:mb-6 pb-4 border-b border-[var(--color-rule)] flex justify-between items-start gap-3 sm:gap-4">
        <div class="min-w-0">
          <h1 class="text-xl sm:text-2xl font-semibold tracking-tight text-[var(--color-ink)] mb-1">Hồ sơ cá nhân</h1>
          <p class="text-xs sm:text-sm text-[var(--color-muted)]">{{ isTeacher ? 'Quản lý thông tin cá nhân, ảnh đại diện và mật khẩu tài khoản.' : 'Quản lý thông tin, ảnh thẻ sinh viên định danh và mật khẩu.' }}</p>
        </div>
        <button @click="$router.back()" type="button" class="dossier-btn-secondary text-xs font-medium px-3 sm:px-3.5 py-2 rounded-lg cursor-pointer shrink-0">
          &larr; Quay lại
        </button>
      </header>

      <div class="dossier-sheet rounded-xl overflow-hidden mb-6">
        <div class="p-4 sm:p-6 md:p-7 space-y-5 sm:space-y-6">
          
          <!-- Single Unified Profile Header & Avatar Management -->
          <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4 sm:gap-5 pb-5 sm:pb-6 border-b border-[var(--color-rule)]">
            <!-- Left: Avatar + Name + Role -->
            <div class="flex items-center gap-3.5 sm:gap-4 min-w-0">
              <!-- Single Avatar Display -->
              <div class="relative w-16 h-16 sm:w-20 sm:h-20 rounded-xl overflow-hidden bg-[var(--color-paper-2)] border border-[var(--color-rule-2)] shrink-0 flex items-center justify-center">
                <img v-if="formData.avatarUrl" :src="resolveMediaUrl(formData.avatarUrl)" class="w-full h-full object-cover" />
                <span v-else class="text-2xl font-semibold text-[var(--color-muted)]">{{ formData.fullName ? formData.fullName.charAt(0).toUpperCase() : formData.username.charAt(0).toUpperCase() }}</span>
              </div>

              <!-- Info -->
              <div class="space-y-1 min-w-0 flex-1">
                <div class="flex items-center gap-2 flex-wrap">
                  <span class="text-xs font-medium px-2 py-0.5 rounded-md border"
                        :class="isTeacher ? 'bg-[var(--color-warn-soft)] text-[var(--color-warn)] border-[var(--color-warn-border)]' : 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]'">
                    {{ roleName }}
                  </span>
                  <span v-if="!isTeacher && formData.avatarUrl" class="text-xs font-medium text-[var(--color-ok)] bg-[var(--color-ok-soft)] px-2 py-0.5 rounded-md border border-[var(--color-ok-border)]">
                    Đã định danh
                  </span>
                </div>
                <h2 class="text-lg sm:text-xl font-semibold text-[var(--color-ink)] leading-tight truncate">{{ formData.fullName || formData.username }}</h2>
                <p class="text-xs text-[var(--color-muted)] num truncate">@{{ formData.username }}</p>
              </div>
            </div>

            <!-- Right: Action Buttons (Tải ảnh chỉ dành cho GV/Admin; Sinh viên bắt buộc chụp trực tiếp qua Camera) -->
            <div class="flex flex-wrap items-center gap-2 w-full sm:w-auto sm:self-center sm:shrink-0">
              <input v-if="isTeacher" type="file" ref="fileInputRef" accept="image/*" @change="handleFileUpload" class="hidden" />
              
              <button 
                v-if="isTeacher"
                type="button" 
                @click="fileInputRef?.click()" 
                :disabled="isUploadingAvatar"
                class="dossier-btn-secondary flex-1 sm:flex-initial justify-center px-3.5 py-2 text-xs font-medium rounded-lg flex items-center gap-1.5 cursor-pointer disabled:opacity-50"
              >
                <svg class="w-3.5 h-3.5 text-[var(--color-muted)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12" />
                </svg>
                <span>{{ isUploadingAvatar ? 'Đang tải...' : 'Tải ảnh mới' }}</span>
              </button>

              <button 
                type="button" 
                @click="openWebcamModal" 
                :disabled="isUploadingAvatar || isValidatingAvatar"
                class="flex-1 sm:flex-initial justify-center px-3.5 py-2 bg-[var(--color-board)] hover:opacity-90 text-[var(--color-board-type)] text-xs font-medium rounded-lg transition-opacity flex items-center gap-1.5 cursor-pointer disabled:opacity-50"
              >
                <svg class="w-3.5 h-3.5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                </svg>
                <span>{{ isTeacher ? 'Chụp từ Camera' : 'Chụp ảnh định danh bằng Camera' }}</span>
              </button>
            </div>
          </div>

          <!-- Note for Students only -->
          <div v-if="!isTeacher" class="p-3.5 bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] rounded-lg text-xs text-[var(--color-ink)] flex items-start gap-2.5 leading-relaxed">
            <svg class="w-4 h-4 text-[var(--color-accent)] shrink-0 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            <span>Để đảm bảo AI đối soát sinh trắc học chính xác và chống thi hộ, thí sinh bắt buộc chụp ảnh chân dung trực tiếp qua Camera (hệ thống tự căn chỉnh và cắt ảnh thẻ 3:4).</span>
          </div>

          <!-- 2. Form chỉnh sửa thông tin -->
          <form @submit.prevent="updateProfile" class="space-y-5 pt-1">
            <div>
              <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5">{{ isTeacher ? 'Họ và tên Giảng viên / Giám thị' : 'Họ và tên Thí sinh' }}</label>
              <input 
                v-model="formData.fullName" 
                type="text" 
                class="w-full border border-[var(--color-rule-2)] p-2.5 rounded-lg text-sm focus:outline-none focus:border-[var(--color-accent)] transition-colors bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)]"
                required
              >
            </div>

            <hr class="border-[var(--color-rule)]">
            <div>
              <h3 class="text-sm font-semibold text-[var(--color-ink)]">Đổi mật khẩu tài khoản</h3>
              <p class="text-xs text-[var(--color-muted)] mt-0.5">Bỏ trống nếu không muốn thay đổi mật khẩu.</p>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1.5">Mật khẩu hiện tại</label>
                <div class="relative">
                  <input 
                    v-model="formData.currentPassword" 
                    :type="showCurrentPassword ? 'text' : 'password'" 
                    class="w-full border border-[var(--color-rule-2)] p-2.5 pr-10 rounded-lg text-sm focus:outline-none focus:border-[var(--color-accent)] transition-colors bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)]"
                    placeholder="••••••••"
                  >
                  <button type="button" @click="showCurrentPassword = !showCurrentPassword" class="absolute right-3 top-1/2 -translate-y-1/2 text-[var(--color-muted)] hover:text-[var(--color-ink)] cursor-pointer">
                    <svg v-if="!showCurrentPassword" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" /><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" /></svg>
                    <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7a9.978 9.978 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.29 3.29m0 0a9.953 9.953 0 015.71-2.29c4.478 0 8.268 2.943 9.542 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" /></svg>
                  </button>
                </div>
              </div>

              <div>
                <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1.5">Mật khẩu mới</label>
                <div class="relative">
                  <input 
                    v-model="formData.newPassword" 
                    :type="showNewPassword ? 'text' : 'password'" 
                    class="w-full border border-[var(--color-rule-2)] p-2.5 pr-10 rounded-lg text-sm focus:outline-none focus:border-[var(--color-accent)] transition-colors bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)]"
                    placeholder="••••••••"
                  >
                  <button type="button" @click="showNewPassword = !showNewPassword" class="absolute right-3 top-1/2 -translate-y-1/2 text-[var(--color-muted)] hover:text-[var(--color-ink)] cursor-pointer">
                    <svg v-if="!showNewPassword" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" /><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" /></svg>
                    <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7a9.978 9.978 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.29 3.29m0 0a9.953 9.953 0 015.71-2.29c4.478 0 8.268 2.943 9.542 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" /></svg>
                  </button>
                </div>
              </div>
            </div>

            <div class="pt-2">
              <button 
                type="submit" 
                :disabled="isSaving"
                class="dossier-btn-primary w-full sm:w-auto font-semibold py-2.5 px-6 rounded-lg text-sm cursor-pointer disabled:opacity-60"
              >
                {{ isSaving ? 'Đang lưu...' : 'Lưu thông tin hồ sơ' }}
              </button>
            </div>
          </form>

        </div>
      </div>
    </div>

    <!-- Modal Chụp Ảnh Thẻ / Ảnh Đại Diện Bằng Webcam -->
    <div v-if="showWebcamModal" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-3 sm:p-4">
      <div class="dossier-sheet rounded-xl max-w-md w-full p-4 sm:p-6 text-center max-h-[92vh] overflow-y-auto">
        <h3 class="text-base font-semibold text-[var(--color-ink)] mb-1">{{ isTeacher ? 'Chụp ảnh đại diện bằng Webcam' : 'Chụp ảnh thẻ sinh viên định danh' }}</h3>
        <p class="text-xs text-[var(--color-muted)] mb-4">{{ isTeacher ? 'Căn chỉnh khuôn mặt vào giữa khung hình để lưu ảnh đại diện.' : 'Vui lòng ngồi thẳng, cởi kính/khẩu trang và đưa khuôn mặt vào giữa khung oval.' }}</p>

        <div class="relative aspect-4/3 bg-black rounded-lg overflow-hidden mb-3 border border-[var(--color-rule-2)]">
          <video ref="webcamVideoRef" autoplay muted playsinline class="w-full h-full object-cover transform -scale-x-100"></video>
          <div class="absolute inset-0 border-2 border-dashed border-white/40 pointer-events-none flex items-center justify-center">
            <div
              class="w-32 h-44 sm:w-36 sm:h-48 rounded-[50%] border-2 transition-colors duration-150"
              :class="isTeacher
                ? 'border-[var(--color-ok-border)]'
                : (webcamGuideStatus === 'ready'
                    ? 'border-[var(--color-ok-border)]'
                    : (webcamGuideStatus === 'multiple_faces' ? 'border-[var(--color-bad-border)]' : 'border-[var(--color-warn-border)]'))"
            ></div>
          </div>
        </div>

        <!-- Live AI Guidance Strip for Students -->
        <div
          v-if="!isTeacher"
          class="mb-4 px-3 py-2 rounded-lg border text-xs font-medium text-center transition-colors duration-150"
          :class="webcamGuideStatus === 'ready'
            ? 'bg-[var(--color-ok-soft)] border-[var(--color-ok-border)] text-[var(--color-ok)]'
            : (webcamGuideStatus === 'multiple_faces'
                ? 'bg-[var(--color-bad-soft)] border-[var(--color-bad-border)] text-[var(--color-bad)]'
                : 'bg-[var(--color-warn-soft)] border-[var(--color-warn-border)] text-[var(--color-warn)]')"
        >
          {{ webcamGuideMessage }}
        </div>

        <div class="flex items-center gap-2.5">
          <button 
            type="button" 
            @click="closeWebcamModal" 
            class="dossier-btn-secondary flex-1 py-2 font-medium text-xs rounded-lg cursor-pointer"
          >
            Hủy
          </button>
          <button 
            type="button" 
            @click="captureWebcamPhoto" 
            :disabled="isUploadingAvatar || isValidatingAvatar || (!isTeacher && webcamGuideStatus !== 'ready')"
            class="dossier-btn-primary flex-1 py-2 font-semibold text-xs rounded-lg cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {{ isValidatingAvatar ? 'Đang kiểm tra...' : (isUploadingAvatar ? 'Đang lưu...' : 'Chụp ảnh & Lưu') }}
          </button>
        </div>
      </div>
    </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, onUnmounted } from 'vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import { useAuthStore } from '../stores/auth'

type FaceApiModule = typeof import('face-api.js')
let faceapiPromise: Promise<FaceApiModule> | null = null
const getFaceApi = (): Promise<FaceApiModule> => {
  if (!faceapiPromise) {
    faceapiPromise = import('face-api.js').catch((err) => {
      faceapiPromise = null
      throw err
    })
  }
  return faceapiPromise
}

const toast = useToast()
const authStore = useAuthStore()
const isSaving = ref(false)
const isUploadingAvatar = ref(false)
const isValidatingAvatar = ref(false)
const showCurrentPassword = ref(false)
const showNewPassword = ref(false)
let isFaceModelsLoaded = false

const fileInputRef = ref<HTMLInputElement | null>(null)
const showWebcamModal = ref(false)
const webcamVideoRef = ref<HTMLVideoElement | null>(null)
let webcamStream: MediaStream | null = null

type WebcamGuideStatus = 'loading' | 'no_face' | 'multiple_faces' | 'too_far' | 'off_center' | 'ready'
const webcamGuideStatus = ref<WebcamGuideStatus>('loading')
const webcamGuideMessage = ref('Đang khởi động AI kiểm tra khuôn mặt...')
let webcamScanInterval: ReturnType<typeof setInterval> | null = null
let isScanningWebcamFrame = false
let lastDetectedFaceBox: { x: number; y: number; width: number; height: number } | null = null

const formData = ref({
  username: '',
  fullName: '',
  avatarUrl: '',
  currentPassword: '',
  newPassword: ''
})

const isTeacher = computed(() => {
  return authStore.role === 'Teacher' || authStore.role === 'Admin'
})

const roleName = computed(() => {
  return isTeacher.value ? 'Giáo viên' : 'Thí sinh'
})

const ensureFaceModelsLoaded = async () => {
  const faceapi = await getFaceApi()
  if (isFaceModelsLoaded) return faceapi
  await Promise.all([
    faceapi.nets.tinyFaceDetector.loadFromUri('/models'),
    faceapi.nets.faceLandmark68TinyNet.loadFromUri('/models'),
    faceapi.nets.faceRecognitionNet.loadFromUri('/models')
  ])
  isFaceModelsLoaded = true
  return faceapi
}

onMounted(async () => {
  try {
    const res = await api.get('/Auth/profile')
    formData.value.username = res.data.username
    formData.value.fullName = res.data.fullName
    formData.value.avatarUrl = res.data.avatarUrl || ''
    if (res.data.avatarUrl) {
      authStore.avatarUrl = res.data.avatarUrl
    }
  } catch (err) {
    toast.error('Không thể tải thông tin hồ sơ')
  }
})

// Tải ảnh từ file máy tính (dành cho Giảng viên / Admin)
const handleFileUpload = (e: Event) => {
  const target = e.target as HTMLInputElement
  const file = target.files?.[0]
  if (!file) return

  if (file.size > 5 * 1024 * 1024) {
    return toast.error('Kích thước ảnh tối đa là 5MB!')
  }

  const reader = new FileReader()
  reader.onload = async (event) => {
    const base64 = event.target?.result as string
    await saveAvatar(base64)
  }
  reader.readAsDataURL(file)
}

const stopWebcamGuideScan = () => {
  if (webcamScanInterval) {
    clearInterval(webcamScanInterval)
    webcamScanInterval = null
  }
  isScanningWebcamFrame = false
  lastDetectedFaceBox = null
}

const startWebcamGuideScan = async () => {
  if (isTeacher.value) return
  stopWebcamGuideScan()
  webcamGuideStatus.value = 'loading'
  webcamGuideMessage.value = 'Đang khởi động AI kiểm tra khuôn mặt...'

  let faceapi: FaceApiModule
  try {
    faceapi = await ensureFaceModelsLoaded()
  } catch (err) {
    console.error('Không nạp được mô hình AI hướng dẫn chụp ảnh:', err)
    webcamGuideStatus.value = 'no_face'
    webcamGuideMessage.value = 'Không thể tải mô hình AI. Vui lòng thử mở lại Camera.'
    return
  }

  if (!showWebcamModal.value || !webcamStream) return

  webcamScanInterval = setInterval(async () => {
    if (isScanningWebcamFrame || !showWebcamModal.value) return
    const video = webcamVideoRef.value
    if (!video || video.paused || video.ended || video.videoWidth === 0) return

    isScanningWebcamFrame = true
    try {
      const detections = await faceapi.detectAllFaces(
        video,
        new faceapi.TinyFaceDetectorOptions({ inputSize: 224, scoreThreshold: 0.5 })
      )

      if (detections.length === 0) {
        lastDetectedFaceBox = null
        webcamGuideStatus.value = 'no_face'
        webcamGuideMessage.value = 'Hãy đưa khuôn mặt vào giữa khung oval'
      } else if (detections.length > 1) {
        lastDetectedFaceBox = null
        webcamGuideStatus.value = 'multiple_faces'
        webcamGuideMessage.value = 'Phát hiện nhiều người — chỉ 1 người trong khung hình'
      } else {
        const box = detections[0].box
        const widthRatio = video.videoWidth > 0 ? box.width / video.videoWidth : 0
        const centerOffsetX = Math.abs((box.x + box.width / 2) / video.videoWidth - 0.5)
        const centerOffsetY = Math.abs((box.y + box.height / 2) / video.videoHeight - 0.48)

        if (box.width < 110 || widthRatio < 0.20) {
          lastDetectedFaceBox = null
          webcamGuideStatus.value = 'too_far'
          webcamGuideMessage.value = 'Khuôn mặt hơi xa — hãy ngồi gần camera hơn'
        } else if (centerOffsetX > 0.22 || centerOffsetY > 0.22) {
          lastDetectedFaceBox = null
          webcamGuideStatus.value = 'off_center'
          webcamGuideMessage.value = 'Hãy căn chỉnh khuôn mặt vào giữa khung oval'
        } else {
          lastDetectedFaceBox = { x: box.x, y: box.y, width: box.width, height: box.height }
          webcamGuideStatus.value = 'ready'
          webcamGuideMessage.value = 'Khuôn mặt rõ nét, đạt chuẩn — Sẵn sàng chụp!'
        }
      }
    } catch (err) {
      console.warn('Lỗi quét khung hình webcam:', err)
    } finally {
      isScanningWebcamFrame = false
    }
  }, 400)
}

// Bật camera chụp ảnh thẻ
const openWebcamModal = async () => {
  webcamGuideStatus.value = 'loading'
  webcamGuideMessage.value = 'Đang khởi động AI kiểm tra khuôn mặt...'
  lastDetectedFaceBox = null
  showWebcamModal.value = true

  try {
    const stream = await navigator.mediaDevices.getUserMedia({
      video: { width: { ideal: 640 }, height: { ideal: 480 }, facingMode: 'user' },
      audio: false
    })
    webcamStream = stream
    if (webcamVideoRef.value) {
      webcamVideoRef.value.srcObject = stream
      if (!isTeacher.value) {
        webcamVideoRef.value.onplay = () => {
          startWebcamGuideScan()
        }
      }
    }
  } catch (err: any) {
    toast.error('Không thể mở camera: ' + (err.message || 'Thiết bị không hỗ trợ'))
    closeWebcamModal()
  }
}

const closeWebcamModal = () => {
  stopWebcamGuideScan()
  if (webcamStream) {
    webcamStream.getTracks().forEach(t => t.stop())
    webcamStream = null
  }
  showWebcamModal.value = false
}

const captureWebcamPhoto = async () => {
  const video = webcamVideoRef.value
  if (!video || video.videoWidth === 0 || video.videoHeight === 0) return

  const videoW = video.videoWidth
  const videoH = video.videoHeight
  const canvas = document.createElement('canvas')
  const ctx = canvas.getContext('2d')

  let sx = 0
  let sy = 0
  let sw = videoW
  let sh = videoH
  let targetW = videoW
  let targetH = videoH
  let quality = 0.88

  if (lastDetectedFaceBox) {
    const box = lastDetectedFaceBox
    let cropWidth = Math.min(videoW, Math.max(box.width * 2.1, box.height * 1.65))
    let cropHeight = cropWidth * (4 / 3)
    if (cropHeight > videoH) {
      cropHeight = videoH
      cropWidth = cropHeight * (3 / 4)
    }
    const faceCenterX = box.x + box.width / 2
    const faceAnchorY = box.y + box.height * 0.42
    sx = Math.max(0, Math.min(videoW - cropWidth, faceCenterX - cropWidth / 2))
    sy = Math.max(0, Math.min(videoH - cropHeight, faceAnchorY - cropHeight / 2))
    sw = cropWidth
    sh = cropHeight
    targetW = 360
    targetH = 480
    quality = 0.90
  }

  canvas.width = targetW
  canvas.height = targetH
  if (ctx) {
    // Khung preview dùng CSS -scale-x-100 nên lật ngang canvas để ảnh lưu đúng chiều thí sinh nhìn thấy
    ctx.translate(targetW, 0)
    ctx.scale(-1, 1)
    ctx.drawImage(video, sx, sy, sw, sh, 0, 0, targetW, targetH)
  }
  const base64 = canvas.toDataURL('image/jpeg', quality)

  closeWebcamModal()
  await saveAvatar(base64)
}

// Kiểm tra ảnh chân dung hợp lệ (đúng 1 khuôn mặt rõ nét) trước khi lưu hồ sơ sinh viên
const validateStudentAvatarFace = async (base64Image: string): Promise<string | null> => {
  try {
    const faceapi = await ensureFaceModelsLoaded()

    const img = new Image()
    img.src = base64Image
    await new Promise<void>((resolve, reject) => {
      img.onload = () => resolve()
      img.onerror = () => reject(new Error('Không đọc được dữ liệu ảnh'))
    })

    const detections = await faceapi
      .detectAllFaces(img, new faceapi.TinyFaceDetectorOptions({ inputSize: 416, scoreThreshold: 0.5 }))
      .withFaceLandmarks(true)
      .withFaceDescriptors()

    if (detections.length === 0) {
      return 'Ảnh chưa nhận diện được khuôn mặt rõ nét. Vui lòng chụp trực tiếp cận mặt, đủ sáng và không bị che.'
    }
    if (detections.length > 1) {
      return 'Ảnh có nhiều hơn 1 khuôn mặt. Vui lòng dùng ảnh chân dung cá nhân chỉ có 1 người.'
    }

    const det = detections[0]
    const box = det.detection.box
    const widthRatio = img.naturalWidth > 0 ? box.width / img.naturalWidth : 0
    if (!det.descriptor || box.width < 55 || box.height < 55 || widthRatio < 0.14) {
      return 'Khuôn mặt trong ảnh quá nhỏ hoặc chụp quá xa. Vui lòng ngồi gần camera hơn rồi chụp lại.'
    }

    return null
  } catch (err) {
    console.error('Lỗi kiểm tra khuôn mặt ảnh đại diện:', err)
    return 'Không thể kiểm tra khuôn mặt từ ảnh đã chụp. Vui lòng thử chụp lại rõ nét hơn.'
  }
}

// Gửi ảnh đại diện lên máy chủ
const saveAvatar = async (base64Image: string) => {
  if (!isTeacher.value) {
    isValidatingAvatar.value = true
    try {
      const validationError = await validateStudentAvatarFace(base64Image)
      if (validationError) {
        toast.error(validationError)
        if (fileInputRef.value) fileInputRef.value.value = ''
        return
      }
    } finally {
      isValidatingAvatar.value = false
    }
  }

  isUploadingAvatar.value = true
  try {
    const res = await api.post('/Auth/upload-avatar', { base64Image })
    formData.value.avatarUrl = res.data.avatarUrl
    authStore.avatarUrl = res.data.avatarUrl
    toast.success('Đã lưu ảnh thẻ sinh viên thành công!')
  } catch (err: any) {
    toast.error(err.response?.data?.message || err.response?.data || 'Không thể lưu ảnh đại diện!')
  } finally {
    isUploadingAvatar.value = false
    if (fileInputRef.value) fileInputRef.value.value = ''
  }
}

const updateProfile = async () => {
  isSaving.value = true
  try {
    const res = await api.put('/Auth/profile', {
      fullName: formData.value.fullName,
      currentPassword: formData.value.currentPassword,
      newPassword: formData.value.newPassword
    })
    
    authStore.fullName = res.data.fullName
    formData.value.currentPassword = ''
    formData.value.newPassword = ''
    
    toast.success(res.data.message || 'Cập nhật thành công!')
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Có lỗi xảy ra khi cập nhật!')
  } finally {
    isSaving.value = false
  }
}

onUnmounted(() => {
  closeWebcamModal()
})
</script>
