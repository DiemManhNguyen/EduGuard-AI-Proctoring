<template>
  <div class="min-h-screen flex bg-[#f5f5f5] text-slate-900">
    <!-- Left: Fixed Sticky Academic Campus Panel (stays mounted across /login <-> /register, zero flash/zoom) -->
    <div class="relative overflow-hidden hidden lg:flex lg:w-1/2 lg:sticky lg:top-0 lg:h-screen bg-[#001529] text-white p-12 flex-col justify-between border-r border-white/10 shrink-0">
      <img
        :src="campusBg"
        alt=""
        aria-hidden="true"
        class="absolute inset-0 w-full h-full object-cover object-center opacity-60 scale-[1.02] select-none pointer-events-none"
      />
      <div
        aria-hidden="true"
        class="absolute inset-0 bg-gradient-to-t from-[#001529]/90 via-[#001529]/55 to-[#001529]/65 pointer-events-none"
      />

      <router-link to="/" class="relative z-10 flex items-center gap-3 font-semibold text-xl tracking-tight text-white hover:text-white w-fit">
        <BrandMark :size="36" class="shrink-0" />
        <span>EduGuard</span>
      </router-link>

      <Transition name="auth-copy" mode="out-in">
        <div :key="isRegister ? 'register-copy' : 'login-copy'" class="relative z-10 max-w-md space-y-5">
          <a-tag color="blue" class="!px-3 !py-1 !text-xs !font-medium !border-white/20 !bg-white/10 !text-white">
            <template #icon><SafetyCertificateOutlined /></template>
            Giám sát khảo thí thông minh
          </a-tag>
          <h2 class="text-3xl xl:text-4xl font-semibold leading-tight tracking-tight text-white">
            {{ isRegister ? 'Tạo tài khoản khảo thí trực tuyến chuẩn đại học' : 'Kiến tạo sự công bằng cho mọi kỳ thi trực tuyến' }}
          </h2>
          <p class="text-slate-200/95 text-base leading-relaxed">
            {{
              isRegister
                ? 'Sinh viên đăng ký miễn phí để vào phòng thi bằng mã phòng 6 chữ số. Tài khoản Giảng viên yêu cầu mã mời từ Phòng Khảo thí để bảo vệ an toàn đề thi.'
                : 'Nền tảng khảo thí tích hợp nhận diện khuôn mặt sinh trắc, ghi nhận chuyển thẻ màn hình và phân tích âm thanh bất thường theo thời gian thực.'
            }}
          </p>
        </div>
      </Transition>

      <div class="relative z-10 text-xs text-slate-300">
        © 2026 EduGuard · Hệ thống Khảo thí &amp; Giám sát trực tuyến.
      </div>
    </div>

    <!-- Right: Persistent Clean Ant Design Surface + Smooth Form Card Transition -->
    <div class="w-full lg:w-1/2 min-h-screen flex flex-col justify-start bg-[#f5f5f5] px-6 pt-8 pb-10 lg:pt-14 lg:pb-12">
      <div class="w-full max-w-[440px] mx-auto">
        <!-- Mobile Brand Header -->
        <div class="flex lg:hidden items-center justify-between mb-7">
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

        <router-view v-slot="{ Component, route: currentRoute }">
          <Transition name="auth-card" mode="out-in">
            <component :is="Component" :key="currentRoute.path" />
          </Transition>
        </router-view>

        <p class="mt-6 flex items-center justify-center gap-1.5 text-xs text-slate-500">
          <SafetyCertificateOutlined class="text-slate-400" />
          <span>Xác thực phân quyền hai lớp · Dữ liệu thi được bảo mật</span>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ArrowLeftOutlined, SafetyCertificateOutlined } from '@ant-design/icons-vue'
import campusBg from '../assets/campus-bg.webp'
import BrandMark from './BrandMark.vue'

const route = useRoute()
const isRegister = computed(() => route.path === '/register')

// Tải trước chunk màn hình đối ứng để chuyển Đăng nhập <-> Đăng ký tức thì 0ms ngay lần bấm đầu tiên
onMounted(() => {
  void import('../views/Login.vue')
  void import('../views/Register.vue')
})
</script>

<style scoped>
.auth-card-enter-active,
.auth-card-leave-active {
  transition: opacity 0.18s cubic-bezier(0.22, 1, 0.36, 1), transform 0.18s cubic-bezier(0.22, 1, 0.36, 1);
  will-change: opacity, transform;
}

.auth-card-enter-from {
  opacity: 0;
  transform: translateY(8px);
}

.auth-card-leave-to {
  opacity: 0;
  transform: translateY(-6px);
}

.auth-copy-enter-active,
.auth-copy-leave-active {
  transition: opacity 0.2s ease, transform 0.2s ease;
  will-change: opacity, transform;
}

.auth-copy-enter-from {
  opacity: 0;
  transform: translateY(6px);
}

.auth-copy-leave-to {
  opacity: 0;
  transform: translateY(-6px);
}
</style>
