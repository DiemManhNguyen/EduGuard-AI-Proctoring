<template>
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
</template>

<script setup lang="ts">
import { reactive, ref, onMounted, onUnmounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  UserOutlined,
  LockOutlined,
  LoginOutlined
} from '@ant-design/icons-vue'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import WelcomeToast from '../components/WelcomeToast.vue'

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
