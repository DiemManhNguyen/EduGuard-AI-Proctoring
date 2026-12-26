<template>
  <a-card class="shadow-sm" :bordered="false" :body-style="{ padding: '32px' }">
    <div class="mb-6">
      <h1 class="text-2xl font-semibold tracking-tight text-slate-900 m-0">Đăng ký tài khoản</h1>
      <p class="text-slate-500 text-sm mt-1 mb-0">Điền thông tin để tham gia hệ thống EduGuard</p>
    </div>

    <a-form
      layout="vertical"
      :model="form"
      @finish="register"
      :required-mark="false"
    >
      <a-form-item
        label="Họ và tên"
        name="fullName"
        :rules="[{ required: true, message: 'Vui lòng nhập họ và tên' }]"
      >
        <a-input
          v-model:value="form.fullName"
          size="large"
          placeholder="Nguyễn Văn A"
          autocomplete="name"
        >
          <template #prefix>
            <IdcardOutlined class="text-slate-400" />
          </template>
        </a-input>
      </a-form-item>

      <a-form-item
        :label="form.role === 'Teacher' ? 'Tên đăng nhập (hoặc Mã giảng viên)' : 'Tên đăng nhập (hoặc MSSV)'"
        name="username"
        :rules="[{ required: true, message: 'Vui lòng nhập tên đăng nhập' }]"
      >
        <a-input
          v-model:value="form.username"
          size="large"
          :placeholder="form.role === 'Teacher' ? 'Ví dụ: gv_nguyenvana hoặc GV001' : 'Ví dụ: 1771020152'"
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
        :rules="[
          { validator: validateStrongPasswordRule, trigger: ['change', 'blur'] }
        ]"
      >
        <a-input-password
          v-model:value="form.password"
          size="large"
          placeholder="VD: EduGuard@2026"
          autocomplete="new-password"
        >
          <template #prefix>
            <LockOutlined class="text-slate-400" />
          </template>
        </a-input-password>
        <PasswordStrengthMeter :password="form.password" always-visible />
      </a-form-item>

      <a-form-item
        label="Xác nhận mật khẩu"
        name="confirmPassword"
        :dependencies="['password']"
        :rules="[
          { required: true, message: 'Vui lòng nhập lại mật khẩu để xác nhận' },
          { validator: validateConfirmPasswordRule, trigger: ['change', 'blur'] }
        ]"
      >
        <a-input-password
          v-model:value="form.confirmPassword"
          size="large"
          placeholder="Nhập lại mật khẩu..."
          autocomplete="new-password"
        >
          <template #prefix>
            <LockOutlined class="text-slate-400" />
          </template>
        </a-input-password>
      </a-form-item>

      <a-form-item label="Vai trò" name="role">
        <a-select
          v-model:value="form.role"
          size="large"
          :options="registerRoleOptions"
        />
      </a-form-item>

      <!-- Mã mời Giảng viên (bắt buộc khi đăng ký quyền Giảng viên) -->
      <a-form-item
        v-if="form.role === 'Teacher'"
        label="Mã mời Giảng viên"
        name="teacherInviteCode"
        :rules="[{ required: true, message: 'Vui lòng nhập mã mời từ Phòng Khảo thí' }]"
        extra="Chỉ Giảng viên có mã xác thực mới được cấp quyền tạo đề và giám sát phòng thi."
      >
        <a-input-password
          v-model:value="form.teacherInviteCode"
          size="large"
          placeholder="Nhập mã mời từ Phòng Khảo thí…"
        >
          <template #prefix>
            <KeyOutlined class="text-slate-400" />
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
            <UserAddOutlined v-if="!isSubmitting" />
          </template>
          {{ isSubmitting ? (isSlowServer ? 'Đang khởi động máy chủ…' : 'Đang đăng ký…') : 'Đăng ký tài khoản' }}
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
      Đã có tài khoản?
      <router-link to="/login" class="text-[#1677ff] font-medium hover:underline">Đăng nhập ngay</router-link>
    </p>
  </a-card>
</template>

<script setup lang="ts">
import { ref, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import {
  IdcardOutlined,
  UserOutlined,
  LockOutlined,
  KeyOutlined,
  UserAddOutlined
} from '@ant-design/icons-vue'
import api from '../api/axios'
import { useToast } from 'vue-toastification'
import PasswordStrengthMeter from '../components/PasswordStrengthMeter.vue'
import { validateStrongPasswordRule, getPasswordErrorMessage } from '../utils/passwordPolicy'

const registerRoleOptions = [
  { value: 'Student', label: 'Sinh viên / Thí sinh' },
  { value: 'Teacher', label: 'Giảng viên / Giám thị' }
]

const form = ref({
  username: '',
  password: '',
  confirmPassword: '',
  fullName: '',
  role: 'Student',
  teacherInviteCode: ''
})

const validateConfirmPasswordRule = (_rule: unknown, value: string) => {
  if (!value) return Promise.resolve()
  if (value !== form.value.password) {
    return Promise.reject(new Error('Mật khẩu xác nhận không khớp'))
  }
  return Promise.resolve()
}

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
  const passwordError = getPasswordErrorMessage(form.value.password)
  if (passwordError) {
    toast.error(passwordError)
    return
  }
  if (form.value.password !== form.value.confirmPassword) {
    toast.error('Mật khẩu xác nhận không khớp.')
    return
  }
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
      toast.error(serverMsg || `Đăng ký thất bại (mã ${status}). Vui lòng kiểm tra lại thông tin.`)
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
