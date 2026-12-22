<template>
  <a-layout class="min-h-screen !bg-[#f5f5f5]">
    <a-layout-header class="!bg-[#001529] !px-4 sm:!px-6 lg:!px-8 !h-16 flex items-center border-b border-white/10">
      <div class="max-w-[1280px] w-full mx-auto flex items-center justify-between">
        <router-link to="/" class="flex items-center gap-2.5 text-white hover:text-white">
          <BrandMark :size="34" class="shrink-0" />
          <span class="font-semibold text-lg tracking-tight text-white">EduGuard</span>
        </router-link>
      </div>
    </a-layout-header>

    <a-layout-content class="flex-1 flex items-center justify-center px-4 py-16">
      <a-card class="w-full max-w-lg shadow-sm" :bordered="false">
        <a-result
          status="404"
          title="404"
          sub-title="Đường dẫn hoặc phòng thi không tồn tại trong hệ thống EduGuard."
        >
          <template #extra>
            <a-space wrap>
              <a-button type="primary" size="large" @click="router.push(homeRoute)">
                <template #icon><HomeOutlined /></template>
                {{ auth.token ? 'Về bảng điều khiển' : 'Về trang chủ' }}
              </a-button>
              <a-button size="large" @click="router.back()">
                <template #icon><ArrowLeftOutlined /></template>
                Quay lại trang trước
              </a-button>
            </a-space>
          </template>
        </a-result>
      </a-card>
    </a-layout-content>
  </a-layout>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { HomeOutlined, ArrowLeftOutlined } from '@ant-design/icons-vue'
import { useAuthStore, normalizeRole } from '../stores/auth'
import BrandMark from '../components/BrandMark.vue'

const auth = useAuthStore()
const router = useRouter()

const homeRoute = computed(() => {
  const role = normalizeRole(auth.role)
  if (auth.token && (role === 'Teacher' || role === 'Admin')) return '/teacher'
  if (auth.token && role === 'Student') return '/student'
  return '/'
})
</script>
