<template>
  <MainLayout>
    <div class="max-w-2xl mx-auto w-full pt-8">
      <header class="mb-6 flex justify-between items-start">
        <div>
          <h1 class="text-2xl font-black tracking-tight text-zinc-900 mb-1">Hồ sơ cá nhân</h1>
          <p class="text-sm text-zinc-500">{{ isTeacher ? 'Quản lý thông tin cá nhân, ảnh đại diện và mật khẩu tài khoản.' : 'Quản lý thông tin, ảnh thẻ sinh viên định danh và mật khẩu.' }}</p>
        </div>
        <button @click="$router.back()" class="text-sm font-semibold text-zinc-500 hover:text-zinc-900 transition-colors border border-zinc-200 px-3.5 py-1.5 rounded-lg bg-white shadow-2xs cursor-pointer">
          &larr; Quay lại
        </button>
      </header>

      <div class="bg-white border border-zinc-200 rounded-2xl shadow-sm overflow-hidden mb-6">
        <div class="p-6 md:p-7 space-y-6">
          
          <!-- Single Unified Profile Header & Avatar Management -->
          <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-5 pb-6 border-b border-zinc-100">
            <!-- Left: Avatar + Name + Role -->
            <div class="flex items-center gap-4">
              <!-- Single Avatar Display -->
              <div class="relative w-16 h-16 sm:w-20 sm:h-20 rounded-2xl overflow-hidden bg-zinc-100 border-2 border-zinc-200 shrink-0 shadow-sm flex items-center justify-center">
                <img v-if="formData.avatarUrl" :src="formData.avatarUrl" class="w-full h-full object-cover" />
                <span v-else class="text-2xl font-black text-zinc-500">{{ formData.fullName ? formData.fullName.charAt(0).toUpperCase() : formData.username.charAt(0).toUpperCase() }}</span>
              </div>

              <!-- Info -->
              <div class="space-y-1">
                <div class="flex items-center gap-2">
                  <span class="text-[10px] font-bold tracking-wider uppercase px-2 py-0.5 rounded-full"
                        :class="isTeacher ? 'bg-amber-100 text-amber-900 border border-amber-200' : 'bg-blue-100 text-blue-900 border border-blue-200'">
                    {{ roleName }}
                  </span>
                  <span v-if="!isTeacher && formData.avatarUrl" class="text-[10px] font-bold text-emerald-700 bg-emerald-100 px-2 py-0.5 rounded-full border border-emerald-200">
                    ✓ Đã định danh
                  </span>
                </div>
                <h2 class="text-lg sm:text-xl font-bold text-zinc-900 leading-tight">{{ formData.fullName || formData.username }}</h2>
                <p class="text-xs text-zinc-500 font-mono">@{{ formData.username }}</p>
              </div>
            </div>

            <!-- Right: Action Buttons (Tải ảnh / Chụp Camera) -->
            <div class="flex flex-wrap items-center gap-2 sm:self-center">
              <input type="file" ref="fileInputRef" accept="image/*" @change="handleFileUpload" class="hidden" />
              
              <button 
                type="button" 
                @click="fileInputRef?.click()" 
                :disabled="isUploadingAvatar"
                class="px-3.5 py-2 bg-white border border-zinc-300 hover:bg-zinc-50 text-zinc-800 text-xs font-bold rounded-xl transition-colors flex items-center gap-1.5 cursor-pointer shadow-2xs disabled:opacity-50"
              >
                <svg class="w-3.5 h-3.5 text-zinc-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12" />
                </svg>
                <span>{{ isUploadingAvatar ? 'Đang tải...' : 'Tải ảnh mới' }}</span>
              </button>

              <button 
                type="button" 
                @click="openWebcamModal" 
                class="px-3.5 py-2 bg-zinc-900 hover:bg-zinc-800 text-white text-xs font-bold rounded-xl transition-colors flex items-center gap-1.5 cursor-pointer shadow-2xs"
              >
                <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                </svg>
                <span>Chụp từ Camera</span>
              </button>
            </div>
          </div>

          <!-- Note for Students only -->
          <div v-if="!isTeacher" class="p-3 bg-blue-50/70 border border-blue-200/80 rounded-xl text-xs text-blue-950 flex items-center gap-2">
            <svg class="w-4 h-4 text-blue-600 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            <span>Ảnh chân dung chuẩn làm căn cứ pháp lý để hệ thống AI và Giám thị đối soát sinh trắc học chống thi hộ khi vào phòng thi.</span>
          </div>

          <!-- 2. Form chỉnh sửa thông tin -->
          <form @submit.prevent="updateProfile" class="space-y-5 pt-1">
            <div>
              <label class="block text-xs font-bold uppercase tracking-wider text-zinc-700 mb-1.5">{{ isTeacher ? 'Họ và tên Giáo viên / Giám thị' : 'Họ và tên Thí sinh' }}</label>
              <input 
                v-model="formData.fullName" 
                type="text" 
                class="w-full border border-zinc-200 p-2.5 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all bg-zinc-50 hover:bg-white focus:bg-white text-zinc-900"
                required
              >
            </div>

            <hr class="border-zinc-100">
            <div>
              <h3 class="text-sm font-bold text-zinc-900">Đổi mật khẩu tài khoản</h3>
              <p class="text-xs text-zinc-500 mt-0.5">Bỏ trống nếu không muốn thay đổi mật khẩu.</p>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label class="block text-xs font-semibold text-zinc-700 mb-1.5">Mật khẩu hiện tại</label>
                <div class="relative">
                  <input 
                    v-model="formData.currentPassword" 
                    :type="showCurrentPassword ? 'text' : 'password'" 
                    class="w-full border border-zinc-200 p-2.5 pr-10 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all bg-zinc-50 hover:bg-white focus:bg-white text-zinc-900"
                    placeholder="••••••••"
                  >
                  <button type="button" @click="showCurrentPassword = !showCurrentPassword" class="absolute right-3 top-1/2 -translate-y-1/2 text-zinc-400 hover:text-zinc-600 cursor-pointer">
                    <svg v-if="!showCurrentPassword" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" /><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" /></svg>
                    <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7a9.978 9.978 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.29 3.29m0 0a9.953 9.953 0 015.71-2.29c4.478 0 8.268 2.943 9.542 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" /></svg>
                  </button>
                </div>
              </div>

              <div>
                <label class="block text-xs font-semibold text-zinc-700 mb-1.5">Mật khẩu mới</label>
                <div class="relative">
                  <input 
                    v-model="formData.newPassword" 
                    :type="showNewPassword ? 'text' : 'password'" 
                    class="w-full border border-zinc-200 p-2.5 pr-10 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all bg-zinc-50 hover:bg-white focus:bg-white text-zinc-900"
                    placeholder="••••••••"
                  >
                  <button type="button" @click="showNewPassword = !showNewPassword" class="absolute right-3 top-1/2 -translate-y-1/2 text-zinc-400 hover:text-zinc-600 cursor-pointer">
                    <svg v-if="!showNewPassword" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" /><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" /></svg>
                    <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7a9.978 9.978 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.29 3.29m0 0a9.953 9.953 0 015.71-2.29c4.478 0 8.268 2.943 9.542 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" /></svg>
                  </button>
                </div>
              </div>
            </div>

            <div class="pt-3">
              <button 
                type="submit" 
                :disabled="isSaving"
                class="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2.5 px-6 rounded-xl transition-all shadow-md shadow-blue-600/20 disabled:bg-blue-400 text-sm cursor-pointer hover:scale-[1.01] active:scale-[0.98]"
              >
                {{ isSaving ? 'Đang lưu...' : 'Lưu thông tin hồ sơ' }}
              </button>
            </div>
          </form>

        </div>
      </div>
    </div>

    <!-- Modal Chụp Ảnh Thẻ / Ảnh Đại Diện Bằng Webcam -->
    <div v-if="showWebcamModal" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl max-w-md w-full p-6 shadow-xl border border-zinc-200 text-center">
        <h3 class="text-base font-bold text-zinc-900 mb-1">{{ isTeacher ? 'Chụp ảnh đại diện bằng Webcam' : 'Chụp ảnh thẻ sinh viên định danh' }}</h3>
        <p class="text-xs text-zinc-500 mb-4">{{ isTeacher ? 'Căn chỉnh khuôn mặt vào giữa khung hình để lưu ảnh đại diện.' : 'Vui lòng ngồi thẳng, cởi kính và khẩu trang để ảnh rõ nét.' }}</p>

        <div class="relative aspect-4/3 bg-black rounded-xl overflow-hidden mb-4 border border-zinc-300">
          <video ref="webcamVideoRef" autoplay muted playsinline class="w-full h-full object-cover transform -scale-x-100"></video>
          <div class="absolute inset-0 border-2 border-dashed border-white/40 pointer-events-none flex items-center justify-center">
            <div class="w-32 h-44 rounded-[50%] border-2 border-emerald-400 shadow-[0_0_20px_rgba(52,211,153,0.3)]"></div>
          </div>
        </div>

        <div class="flex items-center gap-2.5">
          <button 
            type="button" 
            @click="closeWebcamModal" 
            class="flex-1 py-2 bg-zinc-100 hover:bg-zinc-200 text-zinc-700 font-bold text-xs rounded-xl cursor-pointer"
          >
            Hủy
          </button>
          <button 
            type="button" 
            @click="captureWebcamPhoto" 
            :disabled="isUploadingAvatar"
            class="flex-1 py-2 bg-emerald-600 hover:bg-emerald-700 text-white font-bold text-xs rounded-xl cursor-pointer shadow-sm"
          >
            {{ isUploadingAvatar ? 'Đang lưu...' : 'Chụp ảnh & Lưu' }}
          </button>
        </div>
      </div>
    </div>
  </MainLayout>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, onUnmounted } from 'vue'
import api from '../api/axios'
import { useToast } from 'vue-toastification'
import MainLayout from '../components/MainLayout.vue'
import { useAuthStore } from '../stores/auth'

const toast = useToast()
const authStore = useAuthStore()
const isSaving = ref(false)
const isUploadingAvatar = ref(false)
const showCurrentPassword = ref(false)
const showNewPassword = ref(false)

const fileInputRef = ref<HTMLInputElement | null>(null)
const showWebcamModal = ref(false)
const webcamVideoRef = ref<HTMLVideoElement | null>(null)
let webcamStream: MediaStream | null = null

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

// Tải ảnh từ file máy tính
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

// Bật camera chụp ảnh thẻ
const openWebcamModal = async () => {
  showWebcamModal.value = true
  try {
    const stream = await navigator.mediaDevices.getUserMedia({
      video: { width: { ideal: 640 }, height: { ideal: 480 }, facingMode: 'user' },
      audio: false
    })
    webcamStream = stream
    if (webcamVideoRef.value) {
      webcamVideoRef.value.srcObject = stream
    }
  } catch (err: any) {
    toast.error('Không thể mở camera: ' + (err.message || 'Thiết bị không hỗ trợ'))
    showWebcamModal.value = false
  }
}

const closeWebcamModal = () => {
  if (webcamStream) {
    webcamStream.getTracks().forEach(t => t.stop())
    webcamStream = null
  }
  showWebcamModal.value = false
}

const captureWebcamPhoto = async () => {
  if (!webcamVideoRef.value || webcamVideoRef.value.videoWidth === 0) return
  const canvas = document.createElement('canvas')
  canvas.width = webcamVideoRef.value.videoWidth
  canvas.height = webcamVideoRef.value.videoHeight
  const ctx = canvas.getContext('2d')
  ctx?.drawImage(webcamVideoRef.value, 0, 0, canvas.width, canvas.height)
  const base64 = canvas.toDataURL('image/jpeg', 0.88)
  
  closeWebcamModal()
  await saveAvatar(base64)
}

// Gửi ảnh đại diện lên máy chủ
const saveAvatar = async (base64Image: string) => {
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
