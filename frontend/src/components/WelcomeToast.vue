<template>
  <div class="flex items-center gap-3.5 py-0.5 min-w-[260px]">
    <!-- Institutional Prussian Indigo Crest -->
    <div class="relative shrink-0">
      <div class="w-10 h-10 rounded-lg bg-[var(--color-board)] text-[var(--color-board-type)] flex items-center justify-center border border-[var(--color-graphite-border)]">
        <svg v-if="isStaff" aria-hidden="true" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
          <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
          <path d="m9 12 2 2 4-4"/>
        </svg>
        <svg v-else aria-hidden="true" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
          <path d="M22 10v6M2 10l10-5 10 5-10 5z"/>
          <path d="M6 12v5c3 3 9 3 12 0v-5"/>
        </svg>
      </div>
      <span
        class="absolute -bottom-1 -right-1 w-4 h-4 rounded-full bg-[var(--color-ok)] text-white flex items-center justify-center ring-2 ring-[var(--color-paper-card)]"
        aria-hidden="true"
      >
        <svg class="w-2.5 h-2.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round">
          <polyline points="20 6 9 17 4 12"/>
        </svg>
      </span>
    </div>

    <!-- Clean Editorial Identity Hierarchy -->
    <div class="flex-1 min-w-0 pr-1">
      <div class="flex items-center justify-between gap-2">
        <p class="text-sm font-semibold text-[var(--color-ink)] tracking-tight truncate leading-snug">
          Chào mừng trở lại, {{ fullName || 'Người dùng' }}
        </p>
      </div>

      <div class="flex items-center gap-2 mt-1 flex-wrap">
        <span class="inline-flex items-center px-1.5 py-0.5 rounded text-[11px] font-medium bg-[var(--color-ok-soft)] text-[var(--color-ok)] border border-[var(--color-ok-border)] leading-none">
          Đã xác thực
        </span>
        <span class="text-xs text-[var(--color-muted)] truncate">
          {{ portalLabel }}
        </span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{
  fullName?: string
  role?: string
}>()

const isStaff = computed(() => props.role === 'Teacher' || props.role === 'Admin')

const portalLabel = computed(() => {
  if (props.role === 'Admin') return 'Cổng Quản trị hệ thống'
  if (props.role === 'Teacher') return 'Cổng Giám thị và Quản lý thi'
  return 'Cổng Thí sinh trực tuyến'
})
</script>
