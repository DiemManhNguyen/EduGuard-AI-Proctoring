<template>
  <div class="min-h-screen flex font-sans bg-[var(--color-paper)] text-[var(--color-ink)]">
    <!-- Left: Academic Campus Backdrop + Brand Panel -->
    <div class="relative overflow-hidden hidden lg:flex lg:w-1/2 bg-[var(--color-board)] text-[var(--color-board-type)] p-12 flex-col justify-between border-r border-[var(--color-graphite-border)]">
      <img
        :src="campusBg"
        alt=""
        aria-hidden="true"
        class="absolute inset-0 w-full h-full object-cover object-center opacity-35 scale-[1.02] select-none pointer-events-none"
      />
      <div
        aria-hidden="true"
        class="absolute inset-0 bg-gradient-to-br from-[#071A33]/92 via-[#091F3D]/72 to-[#041022]/90 pointer-events-none"
      ></div>

      <router-link to="/" class="relative z-10 flex items-center gap-3 font-semibold text-xl tracking-tight text-[var(--color-board-type)] cursor-pointer w-fit">
        <div class="w-9 h-9 rounded-lg bg-[var(--color-accent)] flex items-center justify-center text-[var(--color-accent-ink)]">
          <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round">
            <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
            <path d="m9 12 2 2 4-4"/>
          </svg>
        </div>
        <span>EduGuard</span>
      </router-link>

      <div class="relative z-10 max-w-md space-y-5">
        <div class="inline-flex items-center gap-2 px-3 py-1 rounded-md bg-[var(--color-graphite-2)]/85 backdrop-blur-sm border border-[var(--color-graphite-border)] text-xs font-medium text-[var(--color-graphite-muted)]">
          <span class="w-1.5 h-1.5 rounded-full bg-[var(--color-ok)]"></span>
          <span>Giám sát khảo thí AI</span>
        </div>
        <h2 class="text-3xl xl:text-4xl font-semibold leading-tight tracking-tight text-[var(--color-board-type)] drop-shadow-sm">
          Kiến tạo sự công bằng cho mọi kỳ thi trực tuyến
        </h2>
        <p class="text-[var(--color-graphite-muted)] text-base leading-relaxed">
          Nền tảng khảo thí tích hợp nhận diện khuôn mặt sinh trắc, ghi nhận chuyển tab màn hình và phân tích âm thanh bất thường theo thời gian thực.
        </p>
      </div>

      <div class="relative z-10 text-xs text-[var(--color-graphite-muted)]">
        © 2026 EduGuard · Hệ thống Khảo thí &amp; Giám sát AI.
      </div>
    </div>

    <!-- Right: Warm Paper + Cotton Card Login Form -->
    <div class="w-full lg:w-1/2 flex flex-col justify-center bg-[var(--color-paper)] px-6 py-12">
      <div class="w-full max-w-sm mx-auto">
        <router-link to="/" class="inline-flex items-center gap-1.5 text-sm font-medium text-[var(--color-muted)] hover:text-[var(--color-ink)] transition-colors duration-150 mb-8 group">
          <svg aria-hidden="true" class="w-4 h-4 group-hover:-translate-x-0.5 transition-transform motion-reduce:transition-none duration-150" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
          </svg>
          <span>Trở về trang chủ</span>
        </router-link>

        <div class="dossier-sheet rounded-xl p-6 sm:p-7">
          <div class="mb-6">
            <h1 class="text-2xl font-semibold tracking-tight text-[var(--color-ink)]">Đăng nhập</h1>
            <p class="text-[var(--color-muted)] text-sm mt-1">Truy cập vào bảng điều khiển khảo thí của bạn</p>
          </div>

          <form @submit.prevent="login" class="space-y-4">
            <div>
              <label for="login-username" class="block font-medium text-[var(--color-ink)] text-xs mb-1.5">Tên đăng nhập</label>
              <input
                id="login-username"
                v-model="username"
                type="text"
                required
                class="w-full border border-[var(--color-rule-2)] px-3.5 py-2.5 rounded-lg text-sm bg-[var(--color-paper)] hover:bg-[var(--color-paper-card)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] transition-colors duration-150"
                placeholder="Nhập tên đăng nhập…"
              >
            </div>

            <div>
              <label for="login-password" class="block font-medium text-[var(--color-ink)] text-xs mb-1.5">Mật khẩu</label>
              <div class="relative">
                <input
                  id="login-password"
                  v-model="password"
                  :type="showPassword ? 'text' : 'password'"
                  required
                  class="w-full border border-[var(--color-rule-2)] px-3.5 py-2.5 pr-10 rounded-lg text-sm bg-[var(--color-paper)] hover:bg-[var(--color-paper-card)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] transition-colors duration-150"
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

            <button
              type="submit"
              :disabled="isSubmitting"
              class="dossier-btn-primary w-full font-medium text-sm py-2.5 rounded-lg mt-2 flex items-center justify-center gap-2 cursor-pointer active:translate-y-px disabled:opacity-60 disabled:cursor-not-allowed"
            >
              <svg v-if="isSubmitting" aria-hidden="true" class="w-4 h-4 animate-spin" viewBox="0 0 24 24" fill="none">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="3"></circle>
                <path class="opacity-85" fill="currentColor" d="M4 12a8 8 0 018-8v3a5 5 0 00-5 5H4z"></path>
              </svg>
              <span>{{ isSubmitting ? (isSlowServer ? 'Đang khởi động máy chủ…' : 'Đang đăng nhập…') : 'Đăng nhập' }}</span>
              <svg v-if="!isSubmitting" aria-hidden="true" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M14 5l7 7m0 0l-7 7m7-7H3" />
              </svg>
            </button>

            <div
              v-if="isSubmitting && isSlowServer"
              class="p-3 rounded-lg bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] text-xs text-[var(--color-ink)] leading-relaxed"
            >
              Máy chủ Cloud đang khởi động lại sau thời gian nghỉ (thường mất 20–50 giây ở lượt truy cập đầu tiên). Vui lòng giữ nguyên trang và chờ trong giây lát…
            </div>
          </form>

          <p class="mt-6 text-center text-[var(--color-muted)] text-sm">
            Chưa có tài khoản?
            <router-link to="/register" class="text-[var(--color-accent)] font-medium hover:underline">Đăng ký ngay</router-link>
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import WelcomeToast from '../components/WelcomeToast.vue'
import campusBg from '../assets/campus-bg.webp'

const username = ref('')
const password = ref('')
const showPassword = ref(false)
const isSubmitting = ref(false)
const isSlowServer = ref(false)
let slowServerTimer: ReturnType<typeof setTimeout> | null = null
const router = useRouter()
const route = useRoute()
const auth = useAuthStore()
const toast = useToast()

onMounted(() => {
  if (route.query.expired) {
    toast.warning('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.')
  }
})

onUnmounted(() => {
  if (slowServerTimer) clearTimeout(slowServerTimer)
})

const login = async () => {
  if (isSubmitting.value) return
  isSubmitting.value = true
  isSlowServer.value = false
  slowServerTimer = setTimeout(() => {
    isSlowServer.value = true
  }, 3500)

  try {
    await auth.login(username.value, password.value)

    toast(
      {
        component: WelcomeToast,
        props: {
          fullName: auth.fullName,
          role: auth.role
        }
      },
      {
        timeout: 3000,
        icon: false,
        closeButton: false,
        hideProgressBar: false
      }
    )

    if (auth.role === 'Teacher' || auth.role === 'Admin') router.push('/teacher')
    else router.push('/student')
  } catch (error: any) {
    const status = error?.response?.status
    const serverMsg = typeof error?.response?.data === 'string'
      ? error.response.data.trim()
      : error?.response?.data?.message
    if (status === 401 || status === 400) {
      toast.error(serverMsg || 'Sai tài khoản hoặc mật khẩu!')
    } else if (status) {
      toast.error(serverMsg || `Lỗi máy chủ (HTTP ${status}). Vui lòng thử lại sau.`)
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
