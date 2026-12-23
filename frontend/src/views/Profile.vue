<template>
  <div class="max-w-5xl mx-auto w-full flex flex-col gap-5 pb-10">
    <!-- Hidden file input for Teacher/Admin avatar upload -->
    <input
      v-if="isTeacher"
      type="file"
      ref="fileInputRef"
      accept="image/*"
      style="display: none"
      @change="handleFileUpload"
    />

    <!-- 1. KHỐI ĐẦU HỒ SƠ (Ảnh bìa + Avatar tròn nổi + Tên & Vai trò) -->
    <a-card :bordered="true" :body-style="{ padding: '0px' }" class="rounded-xl shadow-xs overflow-hidden">
      <!-- Dải ảnh bìa thương hiệu EduGuard -->
      <div
        class="h-28 sm:h-36 w-full relative"
        style="background: linear-gradient(125deg, #001529 0%, #0958d9 58%, #1677ff 100%)"
      >
        <div class="absolute top-3 right-4">
          <a-button
            size="small"
            class="!bg-white/15 !border-white/30 !text-white hover:!bg-white/25"
            @click="$router.back()"
          >
            <template #icon><ArrowLeftOutlined /></template>
            Quay lại
          </a-button>
        </div>
      </div>

      <!-- Thông tin định danh & nút chỉnh sửa -->
      <div class="px-5 sm:px-7 pb-6">
        <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4 -mt-12 sm:-mt-14 relative z-10">
          <div class="flex flex-col sm:flex-row sm:items-end gap-4 min-w-0">
            <!-- Avatar tròn nổi + nút máy ảnh ở góc dưới -->
            <div class="relative shrink-0 w-24 h-24 sm:w-28 sm:h-28">
              <a-avatar
                :size="108"
                :src="formData.avatarUrl ? resolveMediaUrl(formData.avatarUrl) : undefined"
                class="!w-full !h-full !border-4 !border-white shadow-md !text-3xl !font-bold"
                style="background: linear-gradient(135deg, #0958d9 0%, #1677ff 100%); color: #ffffff"
              >
                {{ avatarInitials }}
              </a-avatar>

              <!-- Nút đổi ảnh đại diện -->
              <a-dropdown v-if="isTeacher" placement="bottomLeft" :trigger="['click']">
                <a-tooltip title="Đổi ảnh đại diện">
                  <button
                    type="button"
                    class="absolute bottom-0.5 right-0.5 w-8 h-8 rounded-full bg-white border border-[#d9d9d9] shadow-sm flex items-center justify-center text-[#1f2937] hover:text-[#1677ff] hover:border-[#1677ff] transition-colors cursor-pointer"
                    aria-label="Đổi ảnh đại diện"
                  >
                    <CameraOutlined class="text-sm" />
                  </button>
                </a-tooltip>
                <template #overlay>
                  <a-menu>
                    <a-menu-item key="webcam" @click="openWebcamModal">
                      <template #icon><CameraOutlined /></template>
                      <span>Chụp từ máy ảnh</span>
                    </a-menu-item>
                    <a-menu-item key="upload" @click="fileInputRef?.click()">
                      <template #icon><UploadOutlined /></template>
                      <span>Tải ảnh từ máy tính</span>
                    </a-menu-item>
                  </a-menu>
                </template>
              </a-dropdown>

              <a-tooltip v-else title="Chụp ảnh thẻ sinh viên định danh">
                <button
                  type="button"
                  class="absolute bottom-0.5 right-0.5 w-8 h-8 rounded-full bg-white border border-[#d9d9d9] shadow-sm flex items-center justify-center text-[#1f2937] hover:text-[#1677ff] hover:border-[#1677ff] transition-colors cursor-pointer"
                  aria-label="Chụp ảnh định danh"
                  @click="openWebcamModal"
                >
                  <CameraOutlined class="text-sm" />
                </button>
              </a-tooltip>
            </div>

            <!-- Tên, vai trò, trạng thái & mã định danh -->
            <div class="min-w-0 sm:pb-1">
              <h1 class="text-xl sm:text-2xl font-bold text-[#1f2937] tracking-tight !m-0 leading-tight truncate">
                {{ formData.fullName || formData.username || 'Người dùng' }}
              </h1>

              <div class="flex items-center gap-2 flex-wrap mt-2">
                <a-tag :color="roleTagColor" class="!m-0 font-medium">{{ roleName }}</a-tag>
                <a-tag color="success" class="!m-0">Đang hoạt động</a-tag>
                <a-tag v-if="formData.avatarUrl" color="blue" class="!m-0">
                  <template #icon><CheckCircleOutlined /></template>
                  Đã định danh AI
                </a-tag>
              </div>

              <div class="mt-2 flex items-center gap-2 text-xs sm:text-sm text-[#595959]">
                <IdcardOutlined class="text-[#8c8c8c]" />
                <span>{{ isTeacher ? 'Tên đăng nhập:' : 'Mã sinh viên (MSSV):' }}</span>
                <strong class="font-mono text-[#1f2937]">{{ formData.username || '—' }}</strong>
              </div>
            </div>
          </div>

          <!-- Nút chuyển nhanh sang tab chỉnh sửa -->
          <div class="shrink-0 sm:pb-1">
            <a-button
              v-if="activeTab !== 'personal'"
              @click="activeTab = 'personal'"
            >
              <template #icon><EditOutlined /></template>
              Chỉnh sửa hồ sơ
            </a-button>
            <a-button
              v-else
              type="primary"
              :loading="isUploadingAvatar || isValidatingAvatar"
              @click="openWebcamModal"
            >
              <template #icon><CameraOutlined /></template>
              {{ isTeacher ? 'Chụp ảnh đại diện' : 'Chụp ảnh định danh' }}
            </a-button>
          </div>
        </div>
      </div>
    </a-card>

    <!-- 2. KHỐI TAB THÔNG TIN & CÀI ĐẶT -->
    <a-card :bordered="true" :body-style="{ padding: '12px 24px 24px' }" class="rounded-xl shadow-xs">
      <a-tabs v-model:activeKey="activeTab">
        <!-- TAB 1: TỔNG QUAN -->
        <a-tab-pane key="overview" tab="Tổng quan">
          <div class="flex flex-col gap-4 pt-2">
            <!-- Khung thông tin tài khoản 4 cột chuẩn Ảnh 2 -->
            <div class="rounded-xl border border-[#f0f0f0] p-5 bg-white">
              <div class="flex items-center justify-between gap-2 mb-4">
                <h2 class="text-base font-semibold text-[#1f2937] !m-0">
                  {{ isTeacher ? 'Thông tin tài khoản giảng dạy' : 'Thông tin học tập & định danh' }}
                </h2>
                <a-tag :color="roleTagColor" class="!m-0">{{ roleName }}</a-tag>
              </div>

              <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
                <div class="sm:border-r sm:border-[#f0f0f0] sm:pr-4">
                  <div class="text-xs text-[#8c8c8c]">{{ isTeacher ? 'Tên đăng nhập' : 'Mã sinh viên' }}</div>
                  <div class="text-sm font-semibold text-[#1f2937] font-mono mt-1.5">
                    {{ formData.username || '—' }}
                  </div>
                </div>

                <div class="lg:border-r lg:border-[#f0f0f0] lg:pr-4">
                  <div class="text-xs text-[#8c8c8c]">Họ và tên hiển thị</div>
                  <div class="text-sm font-semibold text-[#1f2937] mt-1.5">
                    {{ formData.fullName || '—' }}
                  </div>
                </div>

                <div class="sm:border-r sm:border-[#f0f0f0] sm:pr-4">
                  <div class="text-xs text-[#8c8c8c]">Vai trò hệ thống</div>
                  <div class="text-sm font-semibold text-[#1f2937] mt-1.5">
                    {{ roleName }}
                  </div>
                </div>

                <div>
                  <div class="text-xs text-[#8c8c8c]">Ảnh chân dung định danh AI</div>
                  <div class="mt-1.5">
                    <a-tag :color="formData.avatarUrl ? 'success' : 'warning'" class="!m-0 font-medium">
                      {{ formData.avatarUrl ? 'Đã cập nhật' : 'Chưa cập nhật' }}
                    </a-tag>
                  </div>
                </div>
              </div>
            </div>

            <!-- Lưu ý sinh trắc học dành cho Sinh viên -->
            <a-alert
              v-if="!isTeacher"
              type="info"
              show-icon
              message="Yêu cầu chụp ảnh chân dung định danh"
              description="Để đảm bảo hệ thống đối soát sinh trắc học chính xác và chống thi hộ, thí sinh bắt buộc chụp ảnh chân dung trực tiếp qua máy ảnh (hệ thống tự căn chỉnh và cắt ảnh thẻ 3:4)."
            >
              <template #action>
                <a-button size="small" type="primary" @click="openWebcamModal">
                  Chụp ngay
                </a-button>
              </template>
            </a-alert>
          </div>
        </a-tab-pane>

        <!-- TAB 2: THÔNG TIN CÁ NHÂN -->
        <a-tab-pane key="personal" tab="Thông tin cá nhân">
          <div class="pt-2">
            <div class="rounded-xl border border-[#f0f0f0] p-5 bg-white">
              <h2 class="text-base font-semibold text-[#1f2937] !m-0 mb-4">Thông tin cá nhân</h2>

              <a-form
                layout="vertical"
                :model="formData"
                :required-mark="false"
                @finish="savePersonalInfo"
              >
                <a-form-item
                  :label="isTeacher ? 'Họ và tên Giảng viên / Giám thị' : 'Họ và tên Thí sinh'"
                  name="fullName"
                  :rules="[{ required: true, message: 'Vui lòng nhập họ và tên' }]"
                  class="!mb-4"
                >
                  <a-input
                    v-model:value="formData.fullName"
                    size="large"
                    placeholder="Nhập họ và tên..."
                    style="max-width: 480px"
                  >
                    <template #prefix>
                      <UserOutlined class="text-slate-400" />
                    </template>
                  </a-input>
                </a-form-item>

                <!-- Các trường định danh cố định (khóa chỉnh sửa) giống Ảnh 3 -->
                <div class="pt-4 pb-5 border-t border-b border-[#f0f0f0] flex flex-wrap items-center gap-x-8 gap-y-2 text-xs sm:text-sm text-[#595959]">
                  <span class="inline-flex items-center gap-1.5">
                    <span>{{ isTeacher ? 'Tên đăng nhập:' : 'Mã định danh (MSSV):' }}</span>
                    <strong class="font-mono text-[#1f2937]">{{ formData.username || '—' }}</strong>
                    <LockOutlined class="text-[#8c8c8c] text-xs" />
                  </span>

                  <span class="inline-flex items-center gap-1.5">
                    <span>Vai trò tài khoản:</span>
                    <strong class="text-[#1f2937]">{{ roleName }}</strong>
                    <LockOutlined class="text-[#8c8c8c] text-xs" />
                  </span>
                </div>

                <!-- Nút Hủy / Lưu thay đổi căn phải giống Ảnh 3 -->
                <div class="pt-5 flex items-center justify-between flex-wrap gap-3">
                  <a-space wrap>
                    <a-button
                      v-if="isTeacher"
                      :loading="isUploadingAvatar"
                      @click="fileInputRef?.click()"
                    >
                      <template #icon><UploadOutlined /></template>
                      Tải ảnh mới
                    </a-button>
                    <a-button
                      :loading="isUploadingAvatar || isValidatingAvatar"
                      @click="openWebcamModal"
                    >
                      <template #icon><CameraOutlined /></template>
                      {{ isTeacher ? 'Chụp từ máy ảnh' : 'Chụp ảnh thẻ định danh' }}
                    </a-button>
                  </a-space>

                  <a-space>
                    <a-button @click="cancelPersonalEdit">Hủy</a-button>
                    <a-button type="primary" html-type="submit" :loading="isSaving">
                      <template #icon><SaveOutlined /></template>
                      {{ isSaving ? 'Đang lưu...' : 'Lưu thay đổi' }}
                    </a-button>
                  </a-space>
                </div>
              </a-form>
            </div>
          </div>
        </a-tab-pane>

        <!-- TAB 3: ĐỔI MẬT KHẨU -->
        <a-tab-pane key="security" tab="Đổi mật khẩu">
          <div class="pt-2">
            <div class="rounded-xl border border-[#f0f0f0] p-5 bg-white">
              <div class="mb-4">
                <h2 class="text-base font-semibold text-[#1f2937] !m-0">Bảo mật &amp; Đổi mật khẩu</h2>
                <p class="text-xs text-[#8c8c8c] mt-1 mb-0">
                  Nhập mật khẩu hiện tại và mật khẩu mới (tối thiểu 6 ký tự) để bảo vệ tài khoản của bạn.
                </p>
              </div>

              <a-form
                layout="vertical"
                :model="formData"
                :required-mark="false"
                @finish="savePasswordChange"
              >
                <a-row :gutter="16">
                  <a-col :xs="24" :sm="12">
                    <a-form-item label="Mật khẩu hiện tại" name="currentPassword">
                      <a-input-password
                        v-model:value="formData.currentPassword"
                        size="large"
                        placeholder="Nhập mật khẩu hiện tại..."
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
                        placeholder="Nhập mật khẩu mới..."
                        autocomplete="new-password"
                      >
                        <template #prefix>
                          <LockOutlined class="text-slate-400" />
                        </template>
                      </a-input-password>
                    </a-form-item>
                  </a-col>
                </a-row>

                <div class="pt-3 border-t border-[#f0f0f0] flex items-center justify-end gap-2">
                  <a-button @click="formData.currentPassword = ''; formData.newPassword = ''">
                    Hủy
                  </a-button>
                  <a-button
                    type="primary"
                    html-type="submit"
                    :loading="isSaving"
                    :disabled="!formData.currentPassword || !formData.newPassword"
                  >
                    <template #icon><SaveOutlined /></template>
                    Cập nhật mật khẩu
                  </a-button>
                </div>
              </a-form>
            </div>
          </div>
        </a-tab-pane>
      </a-tabs>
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
  CheckCircleOutlined,
  EditOutlined,
  IdcardOutlined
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

const activeTab = ref<'overview' | 'personal' | 'security'>('overview')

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
  if (authStore.role === 'Admin') return 'Quản trị viên'
  if (authStore.role === 'Teacher') return 'Giảng viên'
  return 'Sinh viên'
})

const roleTagColor = computed(() => {
  if (authStore.role === 'Admin') return 'purple'
  if (authStore.role === 'Teacher') return 'gold'
  return 'blue'
})

const avatarInitials = computed(() => {
  const name = (formData.value.fullName || formData.value.username || 'U').trim()
  const parts = name.split(/\s+/).filter(Boolean)
  if (parts.length >= 2) {
    return `${parts[parts.length - 2].charAt(0)}${parts[parts.length - 1].charAt(0)}`.toUpperCase()
  }
  return name.charAt(0).toUpperCase()
})

const cancelPersonalEdit = () => {
  formData.value.fullName = authStore.fullName || formData.value.fullName
  activeTab.value = 'overview'
}

const savePersonalInfo = async () => {
  formData.value.currentPassword = ''
  formData.value.newPassword = ''
  await updateProfile()
}

const savePasswordChange = async () => {
  if (!formData.value.currentPassword || !formData.value.newPassword) {
    toast.warning('Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.')
    return
  }
  await updateProfile()
}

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
