<template>
  <div class="max-w-3xl mx-auto w-full pt-2 sm:pt-4 space-y-5">
    <!-- Page Header -->
    <div class="flex flex-wrap items-start justify-between gap-3">
      <div class="min-w-0">
        <h1 class="text-xl sm:text-2xl font-semibold tracking-tight text-slate-900 m-0">Hồ sơ cá nhân</h1>
        <p class="text-xs sm:text-sm text-slate-500 mt-1 mb-0">
          {{ isTeacher ? 'Quản lý thông tin cá nhân, ảnh đại diện và mật khẩu tài khoản.' : 'Quản lý thông tin, ảnh thẻ sinh viên định danh và mật khẩu.' }}
        </p>
      </div>
      <a-button @click="$router.back()">
        <template #icon><ArrowLeftOutlined /></template>
        Quay lại
      </a-button>
    </div>

    <!-- Main Profile Card -->
    <a-card class="shadow-sm" :bordered="true">
      <!-- Profile Identity & Avatar Actions -->
      <a-row :gutter="[20, 16]" align="middle" justify="space-between">
        <a-col :xs="24" :md="14">
          <div class="flex items-center gap-4 min-w-0">
            <a-avatar
              :size="76"
              shape="square"
              :src="formData.avatarUrl ? resolveMediaUrl(formData.avatarUrl) : undefined"
              class="!rounded-xl !bg-[#1677ff]/10 !text-[#1677ff] !font-semibold !text-2xl shrink-0 border border-slate-200"
            >
              {{ formData.fullName ? formData.fullName.charAt(0).toUpperCase() : (formData.username ? formData.username.charAt(0).toUpperCase() : 'U') }}
            </a-avatar>

            <div class="min-w-0 flex-1 space-y-1">
              <a-space :size="6" wrap>
                <a-tag :color="isTeacher ? 'gold' : 'blue'">{{ roleName }}</a-tag>
                <a-tag v-if="!isTeacher && formData.avatarUrl" color="success">
                  <template #icon><CheckCircleOutlined /></template>
                  Đã định danh
                </a-tag>
              </a-space>
              <h2 class="text-lg sm:text-xl font-semibold text-slate-900 leading-tight truncate m-0">
                {{ formData.fullName || formData.username }}
              </h2>
              <p class="text-xs text-slate-500 num truncate m-0">@{{ formData.username }}</p>
            </div>
          </div>
        </a-col>

        <a-col :xs="24" :md="10" class="md:text-right">
          <input
            v-if="isTeacher"
            type="file"
            ref="fileInputRef"
            accept="image/*"
            @change="handleFileUpload"
            class="hidden"
          />
          <a-space wrap>
            <a-button
              v-if="isTeacher"
              :loading="isUploadingAvatar"
              @click="fileInputRef?.click()"
            >
              <template #icon><UploadOutlined /></template>
              {{ isUploadingAvatar ? 'Đang tải…' : 'Tải ảnh mới' }}
            </a-button>

            <a-button
              type="primary"
              :loading="isUploadingAvatar || isValidatingAvatar"
              @click="openWebcamModal"
            >
              <template #icon><CameraOutlined /></template>
              {{ isTeacher ? 'Chụp từ máy ảnh' : 'Chụp ảnh định danh' }}
            </a-button>
          </a-space>
        </a-col>
      </a-row>

      <!-- Account Summary Descriptions -->
      <a-descriptions
        :column="{ xs: 1, sm: 2 }"
        bordered
        size="small"
        class="mt-6"
      >
        <a-descriptions-item label="Tên đăng nhập">
          <span class="num font-medium">{{ formData.username || '—' }}</span>
        </a-descriptions-item>
        <a-descriptions-item label="Vai trò tài khoản">
          <a-tag :color="isTeacher ? 'gold' : 'blue'" class="!m-0">{{ roleName }}</a-tag>
        </a-descriptions-item>
        <a-descriptions-item label="Họ và tên hiển thị">
          {{ formData.fullName || '—' }}
        </a-descriptions-item>
        <a-descriptions-item label="Ảnh chân dung định danh">
          <a-tag :color="formData.avatarUrl ? 'success' : 'warning'" class="!m-0">
            {{ formData.avatarUrl ? 'Đã cập nhật' : 'Chưa cập nhật' }}
          </a-tag>
        </a-descriptions-item>
      </a-descriptions>

      <!-- Student Biometric Notice -->
      <a-alert
        v-if="!isTeacher"
        type="info"
        show-icon
        class="mt-5"
        message="Yêu cầu chụp ảnh chân dung định danh"
        description="Để đảm bảo hệ thống đối soát sinh trắc học chính xác và chống thi hộ, thí sinh bắt buộc chụp ảnh chân dung trực tiếp qua máy ảnh (hệ thống tự căn chỉnh và cắt ảnh thẻ 3:4)."
      />

      <a-divider class="!my-6" />

      <!-- Profile & Password Update Form -->
      <a-form
        layout="vertical"
        :model="formData"
        @finish="updateProfile"
        :required-mark="false"
      >
        <a-form-item
          :label="isTeacher ? 'Họ và tên Giảng viên / Giám thị' : 'Họ và tên Thí sinh'"
          name="fullName"
          :rules="[{ required: true, message: 'Vui lòng nhập họ và tên' }]"
        >
          <a-input
            v-model:value="formData.fullName"
            size="large"
            placeholder="Nhập họ và tên…"
          >
            <template #prefix>
              <UserOutlined class="text-slate-400" />
            </template>
          </a-input>
        </a-form-item>

        <div class="pt-2 mb-3">
          <h3 class="text-sm font-semibold text-slate-900 m-0">Đổi mật khẩu tài khoản</h3>
          <p class="text-xs text-slate-500 mt-0.5 mb-0">Bỏ trống nếu không muốn thay đổi mật khẩu.</p>
        </div>

        <a-row :gutter="16">
          <a-col :xs="24" :sm="12">
            <a-form-item label="Mật khẩu hiện tại" name="currentPassword">
              <a-input-password
                v-model:value="formData.currentPassword"
                size="large"
                placeholder="••••••••"
                autocomplete="current-password"
              >
                <template #prefix>
                  <LockOutlined class="text-slate-400" />
                </template>
              </a-input-password>
            </a-form-item>
          </a-col>

          <a-col :xs="24" :sm="12">
            <a-form-item label="Mật khẩu mới" name="newPassword">
              <a-input-password
                v-model:value="formData.newPassword"
                size="large"
                placeholder="••••••••"
                autocomplete="new-password"
              >
                <template #prefix>
                  <LockOutlined class="text-slate-400" />
                </template>
              </a-input-password>
            </a-form-item>
          </a-col>
        </a-row>

        <a-form-item class="!mb-0 pt-2">
          <a-button
            type="primary"
            html-type="submit"
            size="large"
            :loading="isSaving"
          >
            <template #icon><SaveOutlined /></template>
            {{ isSaving ? 'Đang lưu…' : 'Lưu thông tin hồ sơ' }}
          </a-button>
        </a-form-item>
      </a-form>
    </a-card>

    <!-- Modal Chụp Ảnh Thẻ / Ảnh Đại Diện Bằng Máy Ảnh -->
    <a-modal
      :open="showWebcamModal"
      :title="isTeacher ? 'Chụp ảnh đại diện bằng máy ảnh' : 'Chụp ảnh thẻ sinh viên định danh'"
      :mask-closable="false"
      :footer="null"
      :width="460"
      centered
      @cancel="closeWebcamModal"
    >
      <p class="text-xs text-slate-500 mb-3">
        {{ isTeacher ? 'Căn chỉnh khuôn mặt vào giữa khung hình để lưu ảnh đại diện.' : 'Vui lòng ngồi thẳng, cởi kính/khẩu trang và đưa khuôn mặt vào giữa khung bầu dục.' }}
      </p>

      <div class="relative aspect-4/3 bg-black rounded-lg overflow-hidden mb-3 border border-slate-200">
        <video
          ref="webcamVideoRef"
          autoplay
          muted
          playsinline
          class="w-full h-full object-cover transform -scale-x-100"
        ></video>
        <div class="absolute inset-0 border-2 border-dashed border-white/40 pointer-events-none flex items-center justify-center">
          <div
            class="w-32 h-44 sm:w-36 sm:h-48 rounded-[50%] border-2 transition-colors duration-150"
            :class="isTeacher
              ? 'border-emerald-400'
              : (webcamGuideStatus === 'ready'
                  ? 'border-emerald-400'
                  : (webcamGuideStatus === 'multiple_faces' ? 'border-rose-400' : 'border-amber-400'))"
          ></div>
        </div>
      </div>

      <!-- Hướng dẫn căn chỉnh khuôn mặt trực tiếp cho Sinh viên -->
      <a-alert
        v-if="!isTeacher"
        :type="webcamGuideAlertType"
        :message="webcamGuideMessage"
        show-icon
        class="mb-4"
      />

      <a-row :gutter="12">
        <a-col :span="12">
          <a-button block size="large" @click="closeWebcamModal">
            Hủy
          </a-button>
        </a-col>
        <a-col :span="12">
          <a-button
            type="primary"
            block
            size="large"
            :loading="isUploadingAvatar || isValidatingAvatar"
            :disabled="!isTeacher && webcamGuideStatus !== 'ready'"
            @click="captureWebcamPhoto"
          >
            {{ isValidatingAvatar ? 'Đang kiểm tra…' : (isUploadingAvatar ? 'Đang lưu…' : 'Chụp ảnh & Lưu') }}
          </a-button>
        </a-col>
      </a-row>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, onUnmounted, nextTick } from 'vue'
import {
  ArrowLeftOutlined,
  UploadOutlined,
  CameraOutlined,
  UserOutlined,
  LockOutlined,
  SaveOutlined,
  CheckCircleOutlined
} from '@ant-design/icons-vue'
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
let isFaceModelsLoaded = false

const fileInputRef = ref<HTMLInputElement | null>(null)
const showWebcamModal = ref(false)
const webcamVideoRef = ref<HTMLVideoElement | null>(null)
let webcamStream: MediaStream | null = null

type WebcamGuideStatus = 'loading' | 'no_face' | 'multiple_faces' | 'too_far' | 'off_center' | 'ready'
const webcamGuideStatus = ref<WebcamGuideStatus>('loading')
const webcamGuideMessage = ref('Đang khởi động hệ thống kiểm tra khuôn mặt…')
let webcamScanInterval: ReturnType<typeof setInterval> | null = null
let isScanningWebcamFrame = false
let lastDetectedFaceBox: { x: number; y: number; width: number; height: number } | null = null

const webcamGuideAlertType = computed<'success' | 'error' | 'warning' | 'info'>(() => {
  if (webcamGuideStatus.value === 'ready') return 'success'
  if (webcamGuideStatus.value === 'multiple_faces') return 'error'
  if (webcamGuideStatus.value === 'loading') return 'info'
  return 'warning'
})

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
  webcamGuideMessage.value = 'Đang khởi động hệ thống kiểm tra khuôn mặt…'

  let faceapi: FaceApiModule
  try {
    faceapi = await ensureFaceModelsLoaded()
  } catch (err) {
    console.error('Không nạp được mô hình AI hướng dẫn chụp ảnh:', err)
    webcamGuideStatus.value = 'no_face'
    webcamGuideMessage.value = 'Không thể tải mô hình nhận diện. Vui lòng thử mở lại máy ảnh.'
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
        webcamGuideMessage.value = 'Hãy đưa khuôn mặt vào giữa khung bầu dục'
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
          webcamGuideMessage.value = 'Khuôn mặt hơi xa — hãy ngồi gần máy ảnh hơn'
        } else if (centerOffsetX > 0.22 || centerOffsetY > 0.22) {
          lastDetectedFaceBox = null
          webcamGuideStatus.value = 'off_center'
          webcamGuideMessage.value = 'Hãy căn chỉnh khuôn mặt vào giữa khung bầu dục'
        } else {
          lastDetectedFaceBox = { x: box.x, y: box.y, width: box.width, height: box.height }
          webcamGuideStatus.value = 'ready'
          webcamGuideMessage.value = 'Khuôn mặt rõ nét, đạt chuẩn — Sẵn sàng chụp!'
        }
      }
    } catch (err) {
      console.warn('Lỗi quét khung hình máy ảnh:', err)
    } finally {
      isScanningWebcamFrame = false
    }
  }, 400)
}

// Bật máy ảnh chụp ảnh thẻ
const openWebcamModal = async () => {
  webcamGuideStatus.value = 'loading'
  webcamGuideMessage.value = 'Đang khởi động hệ thống kiểm tra khuôn mặt…'
  lastDetectedFaceBox = null
  showWebcamModal.value = true

  await nextTick()

  try {
    const stream = await navigator.mediaDevices.getUserMedia({
      video: { width: { ideal: 640 }, height: { ideal: 480 }, facingMode: 'user' },
      audio: false
    })
    webcamStream = stream
    await nextTick()
    if (webcamVideoRef.value) {
      webcamVideoRef.value.srcObject = stream
      if (!isTeacher.value) {
        webcamVideoRef.value.onplay = () => {
          startWebcamGuideScan()
        }
      }
    }
  } catch (err: any) {
    toast.error('Không thể mở máy ảnh: ' + (err.message || 'Thiết bị không hỗ trợ'))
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
    // Khung xem trước dùng CSS -scale-x-100 nên lật ngang canvas để ảnh lưu đúng chiều thí sinh nhìn thấy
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
      return 'Khuôn mặt trong ảnh quá nhỏ hoặc chụp quá xa. Vui lòng ngồi gần máy ảnh hơn rồi chụp lại.'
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
