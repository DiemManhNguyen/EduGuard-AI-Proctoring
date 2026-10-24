<template>
  <div class="min-h-screen bg-zinc-50 flex font-sans selection:bg-blue-200 text-zinc-900 w-full max-w-full overflow-x-hidden">
    
    <!-- Sidebar -->
    <aside 
      class="w-64 bg-[#0a0a0a] text-zinc-400 flex flex-col transition-transform duration-300 fixed inset-y-0 left-0 z-40 border-r border-zinc-800"
      :class="isMobileMenuOpen ? 'translate-x-0' : '-translate-x-full md:translate-x-0'"
    >
      <!-- Logo -->
      <div class="h-16 flex items-center px-6 border-b border-zinc-800/60">
        <router-link to="/" class="text-white font-bold text-lg tracking-tight flex items-center gap-2.5 group">
          <div class="w-8 h-8 rounded-lg bg-blue-600 flex items-center justify-center text-white shadow-sm shadow-blue-500/25 group-hover:scale-105 transition-all">
            <!-- Lucide: ShieldCheck -->
            <svg class="w-4.5 h-4.5 text-white" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span class="group-hover:text-blue-400 transition-colors">EduGuard</span>
        </router-link>
      </div>

      <!-- Navigation Links -->
      <nav class="flex-1 overflow-y-auto py-5 px-3 space-y-1 custom-scrollbar">
        <!-- Menu Giám Thị -->
        <template v-if="auth.role === 'Teacher'">
          <p class="px-3.5 text-xs font-bold text-zinc-400 uppercase tracking-wider mb-2 mt-2">Tổng quan</p>
          <router-link to="/teacher" class="flex items-center gap-3 px-3 py-2 rounded-lg hover:bg-zinc-800/60 hover:text-zinc-100 transition-colors font-semibold text-sm" active-class="bg-blue-600/15 text-blue-400 font-bold">
            <!-- Lucide: LayoutDashboard -->
            <svg class="w-4.5 h-4.5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <rect width="7" height="9" x="3" y="3" rx="1"/>
              <rect width="7" height="5" x="14" y="3" rx="1"/>
              <rect width="7" height="9" x="14" y="12" rx="1"/>
              <rect width="7" height="5" x="3" y="16" rx="1"/>
            </svg>
            Bảng điều khiển
          </router-link>

          <router-link to="/teacher/logs" class="flex items-center gap-3 px-3 py-2 rounded-lg hover:bg-zinc-800/60 hover:text-zinc-100 transition-colors font-semibold text-sm" active-class="bg-blue-600/15 text-blue-400 font-bold">
            <!-- Lucide: ShieldAlert -->
            <svg class="w-4.5 h-4.5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <line x1="12" x2="12" y1="8" y2="12"/>
              <line x1="12" x2="12.01" y1="16" y2="16"/>
            </svg>
            Nhật ký vi phạm
          </router-link>

          <p class="px-3.5 text-xs font-bold text-zinc-400 uppercase tracking-wider mb-2 mt-5">Quản lý</p>
          <router-link to="/teacher/create-exam" class="flex items-center gap-3 px-3 py-2 rounded-lg hover:bg-zinc-800/60 hover:text-zinc-100 transition-colors font-semibold text-sm" active-class="bg-blue-600/15 text-blue-400 font-bold">
            <!-- Lucide: PlusCircle -->
            <svg class="w-4.5 h-4.5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <circle cx="12" cy="12" r="10"/>
              <line x1="12" x2="12" y1="8" y2="16"/>
              <line x1="8" x2="16" y1="12" y2="12"/>
            </svg>
            Tạo đề thi mới
          </router-link>
        </template>

        <!-- Menu Thí Sinh -->
        <template v-if="auth.role === 'Student'">
          <p class="px-3.5 text-xs font-bold text-zinc-400 uppercase tracking-wider mb-2 mt-2">Học tập</p>
          <router-link to="/student" class="flex items-center gap-3 px-3 py-2 rounded-lg hover:bg-zinc-800/60 hover:text-zinc-100 transition-colors font-semibold text-sm" active-class="bg-blue-600/15 text-blue-400 font-bold">
            <svg class="w-4.5 h-4.5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253" /></svg>
            Kỳ thi của tôi
          </router-link>
        </template>
      </nav>

      <!-- User Profile & Logout -->
      <div class="p-3 border-t border-zinc-800/60">
        <router-link to="/profile" class="flex items-center gap-2.5 px-2 py-1.5 mb-1.5 rounded-lg hover:bg-zinc-800/60 cursor-pointer transition-colors group">
          <div class="w-8 h-8 rounded-lg bg-blue-600/20 border border-blue-500/30 flex items-center justify-center text-blue-400 font-bold text-xs group-hover:bg-blue-600 group-hover:text-white transition-colors">
            {{ auth.fullName?.charAt(0) || 'U' }}
          </div>
          <div class="flex-1 min-w-0">
            <p class="text-sm font-semibold text-zinc-200 truncate group-hover:text-white transition-colors">{{ auth.fullName }}</p>
            <p class="text-[11px] text-zinc-400 font-semibold truncate uppercase tracking-wider">{{ auth.role === 'Teacher' ? 'Giám thị' : 'Thí sinh' }}</p>
          </div>
        </router-link>
        <button @click="logout" class="flex items-center gap-3 px-3 py-2.5 w-full rounded-lg hover:bg-zinc-800/60 hover:text-zinc-200 transition-colors text-zinc-400 text-sm font-semibold cursor-pointer">
          <svg class="w-5 h-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" /></svg>
          Đăng xuất
        </button>
      </div>
    </aside>

    <!-- Overlay for Mobile Sidebar -->
    <div v-if="isMobileMenuOpen" @click="isMobileMenuOpen = false" class="md:hidden fixed inset-0 bg-zinc-900/60 backdrop-blur-sm z-30"></div>

    <!-- Main Content Area -->
    <main class="flex-1 md:ml-64 flex flex-col min-h-screen transition-all duration-300 min-w-0 max-w-full w-full overflow-x-hidden">
      
      <!-- Mobile Header -->
      <header class="md:hidden h-16 bg-white border-b border-zinc-200 flex items-center justify-between px-4 sticky top-0 z-20 shadow-sm">
        <router-link to="/" class="flex items-center gap-2.5 font-bold text-zinc-900">
          <div class="w-8 h-8 rounded-lg bg-blue-600 flex items-center justify-center text-white shadow-xs">
            <svg class="w-4.5 h-4.5 text-white" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span>EduGuard</span>
        </router-link>
        <button @click="isMobileMenuOpen = !isMobileMenuOpen" class="p-2 rounded-md text-zinc-600 hover:bg-zinc-100 transition-colors">
          <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path v-if="!isMobileMenuOpen" stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
            <path v-else stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </header>

      <!-- Page Content -->
      <div class="flex-1 p-3 sm:p-5 md:p-6 lg:p-8 overflow-x-hidden w-full max-w-full min-w-0">
        <div class="max-w-7xl mx-auto space-y-6 sm:space-y-8 w-full min-w-0">
          <slot />
        </div>
      </div>
      
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
const toast = useToast()
const isMobileMenuOpen = ref(false)

// Đóng menu mobile khi chuyển trang
watch(() => route.path, () => {
  isMobileMenuOpen.value = false
})

const logout = () => {
  auth.logout()
  toast.info('Đã đăng xuất thành công.')
  router.push('/login')
}
</script>

<style scoped>
.custom-scrollbar::-webkit-scrollbar { width: 4px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background-color: #3f3f46; border-radius: 10px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background-color: #52525b; }
</style>
