<template>
  <div class="flex items-center gap-3.5 py-1">
    <!-- Glowing Status Avatar/Icon -->
    <div class="relative shrink-0">
      <div class="w-10 h-10 rounded-xl bg-emerald-500/15 border border-emerald-500/30 flex items-center justify-center shadow-[0_0_15px_rgba(16,185,129,0.2)]">
        <svg v-if="role === 'Teacher'" class="w-5 h-5 text-emerald-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
        </svg>
        <svg v-else class="w-5 h-5 text-emerald-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
        </svg>
      </div>
      <!-- Tiny Pulsing Dot -->
      <span class="absolute -top-0.5 -right-0.5 flex h-2.5 w-2.5">
        <span class="animate-ping absolute inline-flex h-full w-full rounded-full bg-emerald-400 opacity-75"></span>
        <span class="relative inline-flex rounded-full h-2.5 w-2.5 bg-emerald-500 border border-zinc-950"></span>
      </span>
    </div>

    <!-- Text & Identity Hierarchy -->
    <div class="flex-1 min-w-0 pr-1">
      <div class="flex items-center gap-2 mb-0.5">
        <span class="inline-flex items-center gap-1 px-1.5 py-0.5 rounded text-[10px] font-bold tracking-wider uppercase bg-emerald-500/15 text-emerald-400 border border-emerald-500/20">
          Phiên bảo mật
        </span>
        <span class="text-[11px] text-zinc-500 font-medium">Vừa kích hoạt</span>
      </div>
      
      <p class="text-sm font-bold text-white tracking-tight truncate leading-tight">
        Chào mừng trở lại, {{ fullName || 'Quý người dùng' }}!
      </p>
      
      <p class="text-xs text-zinc-400 mt-0.5 flex items-center gap-1.5 font-medium truncate">
        <span class="w-1.5 h-1.5 rounded-full bg-zinc-600"></span>
        {{ role === 'Teacher' ? 'Cổng Giám thị & Quản lý thi' : 'Cổng Thí sinh trực tuyến' }}
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  fullName?: string
  role?: string
}>()
</script>
