<template>
  <div class="min-h-screen bg-[var(--color-paper)] text-[var(--color-ink)] flex flex-col">
    <!-- Official Masthead Strip -->
    <header class="bg-[var(--color-board)] text-[var(--color-board-type)] border-b border-[var(--color-graphite-border)]">
      <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between">
        <router-link to="/" class="flex items-center gap-2.5">
          <div class="w-8 h-8 rounded-sm border-2 border-[var(--color-board-type)] flex items-center justify-center">
            <svg aria-hidden="true" class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span class="font-editorial font-bold text-lg text-[var(--color-board-type)]">EduGuard</span>
        </router-link>
      </div>
    </header>

    <!-- Centered 404 Archival Notice -->
    <main class="flex-1 flex items-center justify-center px-4 py-16">
      <div class="bg-[var(--color-paper-card)] border-2 border-[var(--color-rule-heavy)] rounded-sm max-w-md w-full p-8 space-y-5">
        <div class="flex items-center justify-between pb-3 border-b border-[var(--color-rule)]">
          <span class="num text-sm font-semibold text-[var(--color-muted)]">Mã lỗi 404</span>
          <span class="registry-stamp text-[var(--color-bad)] border-[var(--color-bad)] bg-[var(--color-bad-soft)]">
            KHÔNG TÌM THẤY
          </span>
        </div>

        <div class="space-y-2">
          <h1 class="font-editorial text-2xl font-bold text-[var(--color-ink)]">
            Đường dẫn không tồn tại.
          </h1>
          <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
            Trang hoặc phòng thi bạn vừa truy cập không có trong hệ thống EduGuard, hoặc địa chỉ đã thay đổi.
          </p>
        </div>

        <div class="pt-2 flex flex-wrap items-center gap-2.5">
          <router-link
            :to="homeRoute"
            class="dossier-btn-primary px-4 py-2.5 rounded-sm text-xs sm:text-sm font-medium cursor-pointer whitespace-nowrap"
          >
            {{ auth.token ? 'Về bảng điều khiển' : 'Về trang chủ' }}
          </router-link>
          <button
            @click="$router.back()"
            type="button"
            class="dossier-btn-secondary px-4 py-2.5 rounded-sm text-xs sm:text-sm font-medium cursor-pointer whitespace-nowrap"
          >
            Quay lại trang trước
          </button>
        </div>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useAuthStore, normalizeRole } from '../stores/auth'

const auth = useAuthStore()

const homeRoute = computed(() => {
  const role = normalizeRole(auth.role)
  if (auth.token && (role === 'Teacher' || role === 'Admin')) return '/teacher'
  if (auth.token && role === 'Student') return '/student'
  return '/'
})
</script>
