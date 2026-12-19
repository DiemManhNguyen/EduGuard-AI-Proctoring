<template>
  <div class="min-h-screen flex font-sans bg-[var(--color-paper)] text-[var(--color-ink)]">
    <!-- Left: Official Prussian Indigo Brand Panel + Campus Backdrop -->
    <div class="relative overflow-hidden hidden lg:flex lg:w-1/2 bg-[var(--color-board)] text-[var(--color-board-type)] p-12 flex-col justify-between border-r border-[var(--color-graphite-border)]">
      <img
        :src="campusBg"
        alt=""
        aria-hidden="true"
        class="absolute inset-0 w-full h-full object-cover object-center opacity-65 scale-[1.02] select-none pointer-events-none"
      />
      <div
        aria-hidden="true"
        class="absolute inset-0 bg-gradient-to-t from-[#06152B]/85 via-[#071A33]/45 to-[#071A33]/60 pointer-events-none"
      ></div>

      <router-link to="/" class="relative z-10 flex items-center gap-3 font-semibold text-xl tracking-tight text-[var(--color-board-type)] cursor-pointer w-fit">
        <BrandMark :size="38" class="shrink-0 shadow-md shadow-black/25 rounded-[10px]" />
        <span>EduGuard</span>
      </router-link>

      <div class="relative z-10 max-w-md space-y-5">
        <div class="inline-flex items-center gap-2 px-3 py-1 rounded-md bg-[var(--color-graphite-2)]/85 backdrop-blur-sm border border-[var(--color-graphite-border)] text-xs font-medium text-[var(--color-graphite-muted)]">
          <span class="w-1.5 h-1.5 rounded-full bg-[var(--color-ok)]"></span>
          <span>Giám sát khảo thí AI</span>
        </div>
        <h2 class="text-3xl xl:text-4xl font-semibold leading-tight tracking-tight text-[var(--color-board-type)] drop-shadow-sm">
          Tạo tài khoản khảo thí trực tuyến chuẩn đại học
        </h2>
        <p class="text-slate-200/95 text-base leading-relaxed drop-shadow-sm">
          Sinh viên đăng ký miễn phí để vào phòng thi bằng mã PIN 6 chữ số. Tài khoản Giảng viên yêu cầu mã mời từ Phòng Khảo thí để bảo vệ an toàn đề thi.
        </p>
      </div>

      <div class="relative z-10 text-xs text-[var(--color-graphite-muted)]">
        © 2026 EduGuard · Hệ thống Khảo thí &amp; Giám sát AI.
      </div>
    </div>

    <!-- Right: Warm Paper + Elevated Cotton Card Register Form -->
    <div class="w-full lg:w-1/2 flex flex-col justify-center bg-[var(--color-paper)] px-6 py-10">
      <div class="w-full max-w-[420px] mx-auto">
        <!-- Mobile Brand Header (shown only when left campus panel is hidden) -->
        <div class="flex lg:hidden items-center justify-between mb-7">
          <router-link to="/" class="flex items-center gap-2.5 font-semibold text-lg tracking-tight text-[var(--color-ink)]">
            <BrandMark :size="32" class="shrink-0" />
            <span>EduGuard</span>
          </router-link>
          <router-link to="/" class="inline-flex items-center gap-1 text-xs font-medium text-[var(--color-muted)] hover:text-[var(--color-ink)] transition-colors duration-150">
            <svg aria-hidden="true" class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
            </svg>
            <span>Trang chủ</span>
          </router-link>
        </div>

        <router-link to="/" class="hidden lg:inline-flex items-center gap-1.5 text-sm font-medium text-[var(--color-muted)] hover:text-[var(--color-ink)] transition-colors duration-150 mb-7 group">
          <svg aria-hidden="true" class="w-4 h-4 group-hover:-translate-x-0.5 transition-transform motion-reduce:transition-none duration-150" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
          </svg>
          <span>Trở về trang chủ</span>
        </router-link>

        <div class="dossier-sheet rounded-2xl p-6 sm:p-8 shadow-[0_1px_2px_rgba(15,23,42,0.04),0_14px_34px_-10px_rgba(15,23,42,0.08)]">
          <div class="mb-6">
            <h1 class="text-2xl font-semibold tracking-tight text-[var(--color-ink)]">Đăng ký tài khoản</h1>
            <p class="text-[var(--color-muted)] text-sm mt-1">Điền thông tin để tham gia hệ thống EduGuard</p>
          </div>

          <form @submit.prevent="register" class="space-y-4">
            <div>
              <label for="reg-fullname" class="block font-medium text-[var(--color-ink)] text-xs mb-1.5">Họ và tên</label>
              <input
                id="reg-fullname"
                v-model="form.fullName"
                type="text"
                required
                class="w-full border border-[var(--color-rule-2)] px-3.5 py-2.5 rounded-xl text-sm bg-[var(--color-paper)] hover:bg-[var(--color-paper-card)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] focus:ring-2 focus:ring-[var(--color-accent)]/12 transition-all duration-150"
                placeholder="Nguyễn Văn A"
              >
            </div>

            <div>
              <label for="reg-username" class="block font-medium text-[var(--color-ink)] text-xs mb-1.5">
                {{ form.role === 'Teacher' ? 'Tên đăng nhập (hoặc Mã giảng viên)' : 'Tên đăng nhập (hoặc MSSV)' }}
              </label>
              <input
                id="reg-username"
                v-model="form.username"
                type="text"
                required
                class="w-full border border-[var(--color-rule-2)] px-3.5 py-2.5 rounded-xl text-sm bg-[var(--color-paper)] hover:bg-[var(--color-paper-card)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] focus:ring-2 focus:ring-[var(--color-accent)]/12 transition-all duration-150"
                :placeholder="form.role === 'Teacher' ? 'Ví dụ: gv_nguyenvana hoặc GV001' : 'Ví dụ: 1771020152'"
              >
            </div>

            <div>
              <label for="reg-password" class="block font-medium text-[var(--color-ink)] text-xs mb-1.5">Mật khẩu (tối thiểu 6 ký tự)</label>
              <div class="relative">
                <input
                  id="reg-password"
                  v-model="form.password"
                  :type="showPassword ? 'text' : 'password'"
                  minlength="6"
                  required
                  class="w-full border border-[var(--color-rule-2)] px-3.5 py-2.5 pr-10 rounded-xl text-sm bg-[var(--color-paper)] hover:bg-[var(--color-paper-card)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] focus:ring-2 focus:ring-[var(--color-accent)]/12 transition-all duration-150"
                  placeholder="••••••••"
                >
                <button
                  type="button"
                  @click="showPassword = !showPassword"
                  aria-label="Hiện hoặc ẩn mật khẩu"
                  class="absolute right-3 top-1/2 -translate-y-1/2 text-[var(--color-muted)] hover:text-[var(--color-ink)] transition-colors duration-150 cursor-pointer"
                >
                  <svg aria-hidden="true" v-if="!showPassword" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                  </svg>
                  <svg aria-hidden="true" v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7a9.978 9.978 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.29 3.29m0 0a9.953 9.953 0 015.71-2.29c4.478 0 8.268 2.943 9.542 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" />
                  </svg>
                </button>
              </div>
            </div>

            <div>
              <label for="reg-role" class="block font-medium text-[var(--color-ink)] text-xs mb-1.5">Vai trò</label>
              <BaseSelect
                v-model="form.role"
                :options="registerRoleOptions"
                size="md"
              />
            </div>

            <!-- Mã mời Giảng viên (bắt buộc khi đăng ký quyền Teacher) -->
            <div v-if="form.role === 'Teacher'">
              <label for="reg-invite" class="block font-medium text-[var(--color-ink)] text-xs mb-1.5">Mã mời Giảng viên</label>
              <input
                id="reg-invite"
                v-model="form.teacherInviteCode"
                type="password"
                required
                class="w-full border border-[var(--color-rule-2)] px-3.5 py-2.5 rounded-xl text-sm bg-[var(--color-paper)] hover:bg-[var(--color-paper-card)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] focus:ring-2 focus:ring-[var(--color-accent)]/12 transition-all duration-150 num"
                placeholder="Nhập mã mời từ Phòng Khảo thí…"
              >
              <p class="text-[11px] text-[var(--color-muted)] mt-1">
                Chỉ Giảng viên có mã xác thực mới được cấp quyền tạo đề và giám sát phòng thi.
              </p>
            </div>

            <button
              type="submit"
              :disabled="isSubmitting"
              class="dossier-btn-primary w-full font-medium text-sm py-2.5 rounded-xl mt-2 flex items-center justify-center gap-2 cursor-pointer active:translate-y-px disabled:opacity-60 disabled:cursor-not-allowed"
            >
              <svg v-if="isSubmitting" aria-hidden="true" class="w-4 h-4 animate-spin" viewBox="0 0 24 24" fill="none">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="3"></circle>
                <path class="opacity-85" fill="currentColor" d="M4 12a8 8 0 018-8v3a5 5 0 00-5 5H4z"></path>
              </svg>
              <span>{{ isSubmitting ? (isSlowServer ? 'Đang khởi động máy chủ…' : 'Đang đăng ký…') : 'Đăng ký tài khoản' }}</span>
            </button>

            <div
              v-if="isSubmitting && isSlowServer"
              class="p-3 rounded-xl bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] text-xs text-[var(--color-ink)] leading-relaxed"
            >
              Máy chủ Cloud đang khởi động lại sau thời gian nghỉ (thường mất 20–50 giây ở lượt truy cập đầu tiên). Vui lòng giữ nguyên trang và chờ trong giây lát…
            </div>
          </form>

          <p class="mt-6 text-center text-[var(--color-muted)] text-sm">
            Đã có tài khoản?
            <router-link to="/login" class="text-[var(--color-accent)] font-medium hover:underline">Đăng nhập ngay</router-link>
          </p>
        </div>

        <p class="mt-6 flex items-center justify-center gap-1.5 text-xs text-[var(--color-muted)]">
          <svg aria-hidden="true" class="w-3.5 h-3.5 text-slate-400 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <rect width="18" height="11" x="3" y="11" rx="2" ry="2" />
            <path d="M7 11V7a5 5 0 0 1 10 0v4" />
          </svg>
          <span>Xác thực phân quyền hai lớp JWT · Dữ liệu thi được bảo mật</span>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import api from '../api/axios'
import { useToast } from 'vue-toastification'
import BaseSelect from '../components/BaseSelect.vue'
import campusBg from '../assets/campus-bg.webp'
import BrandMark from '../components/BrandMark.vue'

const registerRoleOptions = [
  { value: 'Student', label: 'Sinh viên / Thí sinh' },
  { value: 'Teacher', label: 'Giảng viên / Giám thị' }
]

const form = ref({
  username: '',
  password: '',
  fullName: '',
  role: 'Student',
  teacherInviteCode: ''
})
const showPassword = ref(false)
const isSubmitting = ref(false)
const isSlowServer = ref(false)
let slowServerTimer: ReturnType<typeof setTimeout> | null = null
const router = useRouter()
const toast = useToast()

onUnmounted(() => {
  if (slowServerTimer) clearTimeout(slowServerTimer)
})

const register = async () => {
  if (isSubmitting.value) return
  isSubmitting.value = true
  isSlowServer.value = false
  slowServerTimer = setTimeout(() => {
    isSlowServer.value = true
  }, 3500)

  try {
    const payload = {
      username: form.value.username.trim(),
      password: form.value.password,
      fullName: form.value.fullName.trim(),
      role: form.value.role,
      teacherInviteCode: form.value.role === 'Teacher' ? form.value.teacherInviteCode.trim() : undefined
    }
    await api.post('/Auth/register', payload)
    toast.success('Đăng ký thành công! Vui lòng đăng nhập.')
    router.push('/login')
  } catch (error: any) {
    const status = error?.response?.status
    const serverMsg = typeof error?.response?.data === 'string'
      ? error.response.data.trim()
      : error?.response?.data?.message
    if (status) {
      toast.error(serverMsg || `Đăng ký thất bại (HTTP ${status}). Vui lòng kiểm tra lại thông tin.`)
    } else {
      toast.error('Không thể kết nối tới máy chủ. Vui lòng thử lại sau.')
    }
  } finally {
    if (slowServerTimer) {
      clearTimeout(slowServerTimer)
      slowServerTimer = null
    }
    isSubmitting.value = false
    isSlowServer.value = false
  }
}
</script>
