<template>
  <div class="min-h-screen flex bg-[#f5f5f5] text-slate-900">
    <!-- Left: Academic Campus Backdrop + Brand Panel -->
    <div class="relative overflow-hidden hidden lg:flex lg:w-1/2 bg-[#001529] text-white p-12 flex-col justify-between border-r border-white/10">
      <img
        :src="campusBg"
        alt=""
        aria-hidden="true"
        class="absolute inset-0 w-full h-full object-cover object-center opacity-60 scale-[1.02] select-none pointer-events-none"
      />
      <div
        aria-hidden="true"
        class="absolute inset-0 bg-gradient-to-t from-[#001529]/90 via-[#001529]/55 to-[#001529]/65 pointer-events-none"
      ></div>

      <router-link to="/" class="relative z-10 flex items-center gap-3 font-semibold text-xl tracking-tight text-white hover:text-white w-fit">
        <BrandMark :size="38" class="shrink-0 shadow-md shadow-black/25 rounded-[10px]" />
        <span>EduGuard</span>
      </router-link>

      <div class="relative z-10 max-w-md space-y-5">
        <a-tag color="blue" class="!px-3 !py-1 !text-xs !font-medium !border-white/20 !bg-white/10 !text-white">
          <template #icon><SafetyCertificateOutlined /></template>
          Giám sát khảo thí thông minh
        </a-tag>
        <h2 class="text-3xl xl:text-4xl font-semibold leading-tight tracking-tight text-white">
          Kiến tạo sự công bằng cho mọi kỳ thi trực tuyến
        </h2>
        <p class="text-slate-200/95 text-base leading-relaxed">
          Nền tảng khảo thí tích hợp nhận diện khuôn mặt sinh trắc, ghi nhận chuyển thẻ màn hình và phân tích âm thanh bất thường theo thời gian thực.
        </p>
      </div>

      <div class="relative z-10 text-xs text-slate-300">
        © 2026 EduGuard · Hệ thống Khảo thí &amp; Giám sát trực tuyến.
      </div>
    </div>

    <!-- Right: Clean Ant Design Surface + Login Form Card -->
    <div class="w-full lg:w-1/2 flex flex-col justify-center bg-[#f5f5f5] px-6 py-10 sm:py-12">
      <div class="w-full max-w-[420px] mx-auto">
        <!-- Mobile Brand Header -->
        <div class="flex lg:hidden items-center justify-between mb-8">
          <router-link to="/" class="flex items-center gap-2.5 font-semibold text-lg tracking-tight text-slate-900 hover:text-slate-900">
            <BrandMark :size="32" class="shrink-0" />
            <span>EduGuard</span>
          </router-link>
          <router-link to="/" class="inline-flex items-center gap-1.5 text-xs font-medium text-slate-500 hover:text-[#1677ff] transition-colors">
            <ArrowLeftOutlined />
            <span>Trang chủ</span>
          </router-link>
        </div>

        <router-link to="/" class="hidden lg:inline-flex items-center gap-1.5 text-sm font-medium text-slate-500 hover:text-[#1677ff] transition-colors mb-6">
          <ArrowLeftOutlined />
          <span>Trở về trang chủ</span>
        </router-link>

        <a-card class="shadow-sm" :bordered="false" :body-style="{ padding: '32px' }">
          <div class="mb-6">
            <h1 class="text-2xl font-semibold tracking-tight text-slate-900 m-0">Đăng nhập</h1>
            <p class="text-slate-500 text-sm mt-1 mb-0">Truy cập vào bảng điều khiển khảo thí của bạn</p>
          </div>

          <a-form
            layout="vertical"
            :model="formState"
            @finish="login"
            :required-mark="false"
          >
            <a-form-item
              label="Tên đăng nhập"
              name="username"
              :rules="[{ required: true, message: 'Vui lòng nhập tên đăng nhập' }]"
            >
              <a-input
                v-model:value="formState.username"
                size="large"
                placeholder="Nhập tên đăng nhập…"
                autocomplete="username"
              >
                <template #prefix>
                  <UserOutlined class="text-slate-400" />
                </template>
              </a-input>
            </a-form-item>

            <a-form-item
              label="Mật khẩu"
              name="password"
              :rules="[{ required: true, message: 'Vui lòng nhập mật khẩu' }]"
            >
              <a-input-password
                v-model:value="formState.password"
                size="large"
                placeholder="••••••••"
                autocomplete="current-password"
              >
                <template #prefix>
                  <LockOutlined class="text-slate-400" />
                </template>
              </a-input-password>
            </a-form-item>

            <a-form-item class="!mb-3 !pt-1">
              <a-button
                type="primary"
                html-type="submit"
                size="large"
                block
                :loading="isSubmitting"
              >
                <template #icon>
                  <LoginOutlined v-if="!isSubmitting" />
                </template>
                {{ isSubmitting ? (isSlowServer ? 'Đang khởi động máy chủ…' : 'Đang đăng nhập…') : 'Đăng nhập' }}
              </a-button>
            </a-form-item>

            <a-alert
              v-if="isSubmitting && isSlowServer"
              type="info"
              show-icon
              class="mb-4"
              message="Máy chủ đang khởi động lại"
              description="Máy chủ đang khởi động lại sau thời gian nghỉ (thường mất 20–50 giây ở lượt truy cập đầu tiên). Vui lòng giữ nguyên trang và chờ trong giây lát…"
            />
          </a-form>

          <p class="mt-5 mb-0 text-center text-slate-500 text-sm">
            Chưa có tài khoản?
            <router-link to="/register" class="text-[#1677ff] font-medium hover:underline">Đăng ký ngay</router-link>
          </p>
        </a-card>

        <p class="mt-6 flex items-center justify-center gap-1.5 text-xs text-slate-500">
          <SafetyCertificateOutlined class="text-slate-400" />
          <span>Xác thực phân quyền hai lớp · Dữ liệu thi được bảo mật</span>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, onMounted, onUnmounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  UserOutlined,
  LockOutlined,
  LoginOutlined,
  ArrowLeftOutlined,
  SafetyCertificateOutlined
} from '@ant-design/icons-vue'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import WelcomeToast from '../components/WelcomeToast.vue'
import campusBg from '../assets/campus-bg.webp'
import BrandMark from '../components/BrandMark.vue'

const formState = reactive({
  username: '',
  password: ''
})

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
    await auth.login(formState.username, formState.password)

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
      toast.error(serverMsg || `Lỗi máy chủ (mã ${status}). Vui lòng thử lại sau.`)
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
