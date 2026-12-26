<template>
  <div class="max-w-5xl mx-auto w-full flex flex-col gap-5 pb-10">
    <!-- Hidden file inputs for avatar & cover upload -->
    <input
      v-if="isTeacher"
      type="file"
      ref="fileInputRef"
      accept="image/*"
      style="display: none"
      @change="handleFileUpload"
    />
    <input
      type="file"
      ref="coverInputRef"
      accept="image/*"
      style="display: none"
      @change="handleCoverUpload"
    />

    <!-- 1. KHỐI ĐẦU HỒ SƠ (Ảnh bìa rộng rãi tùy chỉnh + Avatar tròn nổi + Tên trên nền trắng) -->
    <a-card :bordered="true" :body-style="{ padding: '0px' }" class="rounded-xl shadow-xs overflow-hidden">
      <!-- Dải ảnh bìa có thể đổi ảnh nền / màu nền -->
      <div
        class="h-36 sm:h-48 w-full relative bg-cover bg-center transition-all duration-300"
        :style="coverBannerStyle"
      >
        <div
          v-if="customCoverImage"
          class="absolute inset-0 bg-gradient-to-b from-black/20 via-transparent to-black/15 pointer-events-none"
        />

        <!-- Nút 3 chấm góc trên phải (đổi ảnh nền bìa) -->
        <div class="absolute top-3 right-3 z-10">
          <a-dropdown placement="bottomRight" :trigger="['click']">
            <a-tooltip title="Tùy chọn ảnh bìa">
              <button
                type="button"
                class="w-8 h-8 rounded-full bg-black/20 hover:bg-black/35 text-white border-0 flex items-center justify-center transition-colors cursor-pointer"
                aria-label="Tùy chọn ảnh bìa"
              >
                <MoreOutlined class="text-lg" style="color: #ffffff" />
              </button>
            </a-tooltip>
            <template #overlay>
              <a-menu @click="({ key }: any) => handleCoverMenuClick(String(key))">
                <a-menu-item key="upload-cover">
                  <template #icon><PictureOutlined /></template>
                  <span>Đổi ảnh nền từ máy tính</span>
                </a-menu-item>
                <a-sub-menu key="preset-cover" title="Chọn màu nền có sẵn">
                  <template #icon><BgColorsOutlined /></template>
                  <a-menu-item v-for="preset in coverPresets" :key="`preset:${preset.key}`">
                    <span class="inline-flex items-center gap-2">
                      <span
                        class="w-3.5 h-3.5 rounded-full inline-block border border-black/15"
                        :style="{ background: preset.gradient }"
                      />
                      <span>{{ preset.label }}</span>
                    </span>
                  </a-menu-item>
                </a-sub-menu>
                <a-menu-item v-if="customCoverImage || selectedCoverPreset !== 'ocean'" key="reset-cover">
                  <template #icon><UndoOutlined /></template>
                  <span>Khôi phục ảnh bìa mặc định</span>
                </a-menu-item>
                <a-menu-divider />
                <a-menu-item key="go-back">
                  <template #icon><ArrowLeftOutlined /></template>
                  <span>Quay lại trang trước</span>
                </a-menu-item>
              </a-menu>
            </template>
          </a-dropdown>
        </div>
      </div>

      <!-- Thông tin định danh nằm gọn trên nền trắng bên dưới ảnh bìa -->
      <div class="px-5 sm:px-7 pb-6">
        <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <div class="flex items-start sm:items-center gap-4 min-w-0">
            <!-- Chỉ riêng Avatar nổi lên mép ảnh bìa -->
            <div class="relative shrink-0 w-24 h-24 sm:w-28 sm:h-28 -mt-12 sm:-mt-14 z-10">
              <a-avatar
                :size="108"
                :src="formData.avatarUrl ? resolveMediaUrl(formData.avatarUrl) : undefined"
                class="!w-full !h-full !border-4 !border-white shadow-md !text-3xl !font-bold"
                style="background: linear-gradient(135deg, #0b3c5d 0%, #1d7ab3 100%); color: #ffffff"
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

            <!-- Tên & trạng thái nằm hoàn toàn trên nền trắng -->
            <div class="min-w-0 pt-3">
              <h1
                class="text-2xl sm:text-[26px] !font-bold text-[#0f172a] tracking-tight !m-0 leading-tight truncate"
                style="font-weight: 700"
              >
                {{ formData.fullName || formData.username || 'Người dùng' }}
              </h1>

              <div class="flex items-center gap-2 flex-wrap mt-2">
                <a-tag :color="roleTagColor" class="!m-0 font-medium">{{ roleName }}</a-tag>
                <a-tag color="success" class="!m-0">Đang hoạt động</a-tag>
              </div>
            </div>
          </div>

          <!-- Nút chuyển nhanh sang tab chỉnh sửa (chỉ hiện khi đang ở tab khác) -->
          <div v-if="activeTab !== 'personal'" class="shrink-0 sm:pt-3">
            <a-button @click="activeTab = 'personal'">
              <template #icon><EditOutlined /></template>
              Chỉnh sửa hồ sơ
            </a-button>
          </div>
        </div>
      </div>
    </a-card>

    <!-- 2. KHỐI TAB THÔNG TIN & CÀI ĐẶT -->
    <a-card :bordered="true" :body-style="{ padding: '12px 24px 24px' }" class="rounded-xl shadow-xs">
      <a-tabs v-model:activeKey="activeTab">
        <!-- TAB 1: TỔNG QUAN (Tiêu đề nổi bật + đường kẻ ngang + thông tin to rõ chuẩn Ảnh 2) -->
        <a-tab-pane key="overview" tab="Tổng quan">
          <div class="flex flex-col gap-4 pt-3">
            <div class="rounded-xl border border-[#f0f0f0] p-6 bg-white">
              <div class="pb-4 mb-5 border-b border-[#f0f0f0] flex items-center justify-between gap-3">
                <h2
                  class="text-base sm:text-lg !font-bold text-[#0f172a] !m-0 tracking-tight"
                  style="font-weight: 700"
                >
                  {{ isTeacher ? 'Chi tiết tài khoản' : 'Thông tin học tập & định danh' }}
                </h2>
              </div>

              <div class="grid grid-cols-1 sm:grid-cols-3 gap-6">
                <div class="sm:border-r sm:border-[#f0f0f0] sm:pr-5">
                  <div class="text-xs sm:text-[13px] text-[#8c8c8c]">
                    {{ isTeacher ? 'Tên đăng nhập' : 'Mã sinh viên (MSSV)' }}
                  </div>
                  <div class="text-base font-bold text-[#1f2937] font-mono mt-2">
                    {{ formData.username || '—' }}
                  </div>
                </div>

                <div class="sm:border-r sm:border-[#f0f0f0] sm:pr-5">
                  <div class="text-xs sm:text-[13px] text-[#8c8c8c]">Phạm vi sử dụng</div>
                  <div class="text-[15px] sm:text-base font-bold text-[#1f2937] mt-2 leading-snug">
                    {{ roleScopeLabel }}
                  </div>
                </div>

                <div>
                  <div class="text-xs sm:text-[13px] text-[#8c8c8c]">Ảnh chân dung định danh AI</div>
                  <div class="mt-2">
                    <a-tag
                      :color="formData.avatarUrl ? 'success' : 'warning'"
                      class="!m-0 !text-sm !px-3 !py-1 font-semibold inline-flex items-center gap-1"
                    >
                      <template #icon><CheckCircleOutlined v-if="formData.avatarUrl" /></template>
                      {{ formData.avatarUrl ? 'Đã xác thực' : 'Chưa cập nhật' }}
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
          <div class="pt-3">
            <div class="rounded-xl border border-[#f0f0f0] p-5 sm:p-6 bg-white">
              <div class="pb-4 mb-5 border-b border-[#f0f0f0]">
                <h2
                  class="text-base sm:text-lg !font-bold text-[#0f172a] !m-0 tracking-tight"
                  style="font-weight: 700"
                >
                  Thông tin cá nhân
                </h2>
                <p class="text-xs text-[#8c8c8c] mt-1 mb-0">
                  Cập nhật tên hiển thị của tài khoản. Nhấn vào biểu tượng máy ảnh trên ảnh đại diện để đổi ảnh.
                </p>
              </div>

              <a-form
                layout="vertical"
                :model="formData"
                :required-mark="false"
                class="profile-form"
                @finish="savePersonalInfo"
              >
                <a-form-item
                  :label="isTeacher ? 'Họ và tên Giảng viên / Giám thị' : 'Họ và tên Thí sinh'"
                  name="fullName"
                  :rules="[{ required: true, message: 'Vui lòng nhập họ và tên' }]"
                  class="!mb-5"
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

                <!-- Nút Hủy / Lưu thay đổi căn phải gọn gàng giống Ảnh 3 -->
                <div class="pt-5 flex items-center justify-end gap-2">
                  <a-button @click="cancelPersonalEdit">Hủy</a-button>
                  <a-button type="primary" html-type="submit" :loading="isSaving">
                    <template #icon><SaveOutlined /></template>
                    {{ isSaving ? 'Đang lưu...' : 'Lưu thay đổi' }}
                  </a-button>
                </div>
              </a-form>
            </div>
          </div>
        </a-tab-pane>

        <!-- TAB 3: ĐỔI MẬT KHẨU -->
        <a-tab-pane key="security" tab="Đổi mật khẩu">
          <div class="pt-3">
            <div class="rounded-xl border border-[#f0f0f0] p-5 sm:p-6 bg-white">
              <div class="pb-4 mb-5 border-b border-[#f0f0f0]">
                <h2
                  class="text-base sm:text-lg !font-bold text-[#0f172a] !m-0 tracking-tight"
                  style="font-weight: 700"
                >
                  Bảo mật &amp; Đổi mật khẩu
                </h2>
                <p class="text-xs text-[#8c8c8c] mt-1 mb-0">
                  Mật khẩu mới cần tối thiểu 8 ký tự, gồm chữ hoa, chữ thường, chữ số và ký tự đặc biệt.
                </p>
              </div>

              <a-form
                layout="vertical"
                :model="formData"
                :required-mark="false"
                class="profile-form"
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
                      <PasswordStrengthMeter :password="formData.newPassword" />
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

    <!-- Modal Căn Chỉnh & Cắt Vùng Ảnh Nền Bìa -->
    <a-modal
      v-model:open="showCoverCropModal"
      title="Căn chỉnh vùng hiển thị ảnh nền"
      :width="760"
      centered
      ok-text="Áp dụng ảnh nền"
      cancel-text="Hủy"
      @ok="applyCroppedCover"
      @cancel="closeCoverCropModal"
    >
      <div class="flex flex-col gap-4 pt-2">
        <p class="text-xs sm:text-sm text-[#595959] m-0">
          Kéo ảnh trực tiếp trong khung bên dưới để chọn vùng hiển thị mong muốn và dùng thanh trượt để phóng to / thu nhỏ.
        </p>

        <!-- Khung xem trước đúng tỷ lệ ảnh bìa (~5:1) -->
        <div
          ref="coverCropBoxRef"
          class="relative w-full h-36 sm:h-44 rounded-xl overflow-hidden bg-[#0b1929] border-2 border-[#1677ff]/60 select-none touch-none"
          :class="isDraggingCover ? 'cursor-grabbing' : 'cursor-grab'"
          @pointerdown="startCoverDrag"
          @pointermove="onCoverDrag"
          @pointerup="endCoverDrag"
          @pointercancel="endCoverDrag"
        >
          <img
            v-if="pendingCoverSrc"
            :src="pendingCoverSrc"
            alt="Xem trước ảnh bìa"
            draggable="false"
            class="absolute left-1/2 top-1/2 max-w-none pointer-events-none select-none"
            :style="cropPreviewImgStyle"
          />
          <!-- Lưới căn tỷ lệ 1/3 mảnh giúp căn khung dễ hơn -->
          <div class="absolute inset-0 pointer-events-none grid grid-cols-3 grid-rows-3 opacity-35">
            <div v-for="n in 9" :key="n" class="border border-white/30" />
          </div>
        </div>

        <!-- Thanh phóng to / thu nhỏ + đặt lại -->
        <div class="flex flex-col sm:flex-row sm:items-center gap-3 px-3.5 py-2.5 rounded-lg bg-[#fafafa] border border-[#f0f0f0]">
          <span class="text-xs font-medium text-[#595959] shrink-0">
            Thu phóng ({{ Math.round(coverZoom * 100) }}%):
          </span>
          <a-slider
            v-model:value="coverZoom"
            :min="1"
            :max="2.5"
            :step="0.05"
            class="flex-1 !my-0"
          />
          <a-button size="small" class="shrink-0" @click="resetCoverCropPosition">
            <template #icon><UndoOutlined /></template>
            Đặt lại
          </a-button>
        </div>
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, onUnmounted, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import {
  ArrowLeftOutlined,
  UploadOutlined,
  CameraOutlined,
  UserOutlined,
  LockOutlined,
  SaveOutlined,
  CheckCircleOutlined,
  EditOutlined,
  MoreOutlined,
  PictureOutlined,
  BgColorsOutlined,
  UndoOutlined
} from '@ant-design/icons-vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import { useAuthStore } from '../stores/auth'
import PasswordStrengthMeter from '../components/PasswordStrengthMeter.vue'
import { getPasswordErrorMessage } from '../utils/passwordPolicy'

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

const router = useRouter()
const toast = useToast()
const authStore = useAuthStore()
const isSaving = ref(false)
const isUploadingAvatar = ref(false)
const isValidatingAvatar = ref(false)
let isFaceModelsLoaded = false

const fileInputRef = ref<HTMLInputElement | null>(null)
const coverInputRef = ref<HTMLInputElement | null>(null)

const coverPresets = [
  { key: 'ocean', label: 'Xanh đại dương (Mặc định)', gradient: 'linear-gradient(120deg, #0b3c5d 0%, #155e8a 52%, #1d7ab3 100%)' },
  { key: 'antd', label: 'Xanh Ant Design', gradient: 'linear-gradient(120deg, #002140 0%, #0958d9 60%, #1677ff 100%)' },
  { key: 'emerald', label: 'Xanh lục bảo', gradient: 'linear-gradient(120deg, #064e3b 0%, #047857 55%, #10b981 100%)' },
  { key: 'slate', label: 'Xám than hiện đại', gradient: 'linear-gradient(120deg, #1e293b 0%, #334155 55%, #475569 100%)' }
]

const coverStorageKey = computed(() => `eduguard_profile_cover_${authStore.userId || formData.value.username || 'default'}`)
const selectedCoverPreset = ref('ocean')
const customCoverImage = ref('')

const loadSavedCover = () => {
  try {
    const raw = localStorage.getItem(coverStorageKey.value)
    if (!raw) return
    const parsed = JSON.parse(raw)
    if (parsed.image) customCoverImage.value = parsed.image
    if (parsed.preset) selectedCoverPreset.value = parsed.preset
  } catch {
    // ignore corrupted storage
  }
}

const persistCover = () => {
  try {
    localStorage.setItem(
      coverStorageKey.value,
      JSON.stringify({ preset: selectedCoverPreset.value, image: customCoverImage.value })
    )
  } catch {
    toast.warning('Ảnh bìa quá lớn để lưu cục bộ, vui lòng chọn ảnh nhẹ hơn.')
  }
}

const coverBannerStyle = computed(() => {
  if (customCoverImage.value) {
    return { backgroundImage: `url(${customCoverImage.value})` }
  }
  const preset = coverPresets.find(p => p.key === selectedCoverPreset.value) || coverPresets[0]
  return { background: preset.gradient }
})

const handleCoverMenuClick = (key: string) => {
  if (key === 'upload-cover') {
    coverInputRef.value?.click()
  } else if (key.startsWith('preset:')) {
    selectedCoverPreset.value = key.replace('preset:', '')
    customCoverImage.value = ''
    persistCover()
    toast.success('Đã đổi màu ảnh bìa!')
  } else if (key === 'reset-cover') {
    selectedCoverPreset.value = 'ocean'
    customCoverImage.value = ''
    localStorage.removeItem(coverStorageKey.value)
    toast.success('Đã khôi phục ảnh bìa mặc định!')
  } else if (key === 'go-back') {
    router.back()
  }
}

// ==================== CĂN CHỈNH & CẮT VÙNG ẢNH BÌA ====================
const showCoverCropModal = ref(false)
const coverCropBoxRef = ref<HTMLElement | null>(null)
const pendingCoverSrc = ref('')
const pendingCoverDims = ref({ width: 1, height: 1 })
const cropBoxDims = ref({ width: 712, height: 176 })
const coverZoom = ref(1)
const coverPanX = ref(0)
const coverPanY = ref(0)
const isDraggingCover = ref(false)
let dragStartX = 0
let dragStartY = 0
let dragOriginPanX = 0
let dragOriginPanY = 0

const measureCropBox = () => {
  if (!coverCropBoxRef.value) return
  const rect = coverCropBoxRef.value.getBoundingClientRect()
  if (rect.width > 0 && rect.height > 0) {
    cropBoxDims.value = { width: rect.width, height: rect.height }
  }
}

const resetCoverCropPosition = () => {
  coverZoom.value = 1
  coverPanX.value = 0
  coverPanY.value = 0
}

const cropMetrics = computed(() => {
  const { width: boxW, height: boxH } = cropBoxDims.value
  const { width: imgW, height: imgH } = pendingCoverDims.value
  const baseScale = Math.max(boxW / imgW, boxH / imgH)
  const dispW = imgW * baseScale * coverZoom.value
  const dispH = imgH * baseScale * coverZoom.value
  const maxOffsetX = Math.max(0, (dispW - boxW) / 2)
  const maxOffsetY = Math.max(0, (dispH - boxH) / 2)
  return { dispW, dispH, maxOffsetX, maxOffsetY }
})

const cropPreviewImgStyle = computed(() => {
  const { dispW, dispH, maxOffsetX, maxOffsetY } = cropMetrics.value
  const offsetX = coverPanX.value * maxOffsetX
  const offsetY = coverPanY.value * maxOffsetY
  return {
    width: `${dispW}px`,
    height: `${dispH}px`,
    transform: `translate(calc(-50% + ${offsetX}px), calc(-50% + ${offsetY}px))`
  }
})

const startCoverDrag = (e: PointerEvent) => {
  measureCropBox()
  isDraggingCover.value = true
  dragStartX = e.clientX
  dragStartY = e.clientY
  dragOriginPanX = coverPanX.value
  dragOriginPanY = coverPanY.value
  ;(e.currentTarget as HTMLElement)?.setPointerCapture?.(e.pointerId)
}

const onCoverDrag = (e: PointerEvent) => {
  if (!isDraggingCover.value) return
  const dx = e.clientX - dragStartX
  const dy = e.clientY - dragStartY
  const { maxOffsetX, maxOffsetY } = cropMetrics.value
  if (maxOffsetX > 0) {
    coverPanX.value = Math.max(-1, Math.min(1, dragOriginPanX + dx / maxOffsetX))
  }
  if (maxOffsetY > 0) {
    coverPanY.value = Math.max(-1, Math.min(1, dragOriginPanY + dy / maxOffsetY))
  }
}

const endCoverDrag = (e: PointerEvent) => {
  if (!isDraggingCover.value) return
  isDraggingCover.value = false
  ;(e.currentTarget as HTMLElement)?.releasePointerCapture?.(e.pointerId)
}

const closeCoverCropModal = () => {
  showCoverCropModal.value = false
  pendingCoverSrc.value = ''
}

const applyCroppedCover = () => {
  if (!pendingCoverSrc.value) return
  const img = new Image()
  img.onload = () => {
    const { width: boxW, height: boxH } = cropBoxDims.value
    const outW = 1280
    const outH = Math.max(220, Math.round(outW * (boxH / Math.max(1, boxW))))
    const canvas = document.createElement('canvas')
    canvas.width = outW
    canvas.height = outH
    const ctx = canvas.getContext('2d')
    if (!ctx) return

    const outBaseScale = Math.max(outW / img.width, outH / img.height)
    const drawW = img.width * outBaseScale * coverZoom.value
    const drawH = img.height * outBaseScale * coverZoom.value
    const outMaxX = Math.max(0, (drawW - outW) / 2)
    const outMaxY = Math.max(0, (drawH - outH) / 2)
    const drawX = (outW - drawW) / 2 + coverPanX.value * outMaxX
    const drawY = (outH - drawH) / 2 + coverPanY.value * outMaxY

    ctx.drawImage(img, drawX, drawY, drawW, drawH)
    customCoverImage.value = canvas.toDataURL('image/jpeg', 0.85)
    persistCover()
    showCoverCropModal.value = false
    pendingCoverSrc.value = ''
    toast.success('Đã lưu vùng ảnh nền bìa thành công!')
  }
  img.src = pendingCoverSrc.value
}

const handleCoverUpload = (event: Event) => {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return
  if (!file.type.startsWith('image/')) {
    toast.error('Vui lòng chọn tệp hình ảnh hợp lệ.')
    return
  }
  const reader = new FileReader()
  reader.onload = () => {
    const dataUrl = String(reader.result || '')
    const img = new Image()
    img.onload = async () => {
      pendingCoverDims.value = { width: img.width || 1, height: img.height || 1 }
      pendingCoverSrc.value = dataUrl
      resetCoverCropPosition()
      showCoverCropModal.value = true
      await nextTick()
      setTimeout(measureCropBox, 50)
    }
    img.src = dataUrl
  }
  reader.readAsDataURL(file)
  input.value = ''
}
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

const roleScopeLabel = computed(() => {
  if (authStore.role === 'Admin') return 'Quản trị toàn hệ thống & tài khoản'
  if (authStore.role === 'Teacher') return 'Tổ chức ca thi, giám sát AI & báo cáo'
  return 'Tham gia dự thi trực tuyến & xem điểm'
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
  const passwordError = getPasswordErrorMessage(formData.value.newPassword)
  if (passwordError) {
    toast.error(passwordError)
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
  loadSavedCover()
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

<style scoped>
.profile-form :deep(.ant-form-item-label > label) {
  font-weight: 600;
  color: #1f2937;
}
</style>
