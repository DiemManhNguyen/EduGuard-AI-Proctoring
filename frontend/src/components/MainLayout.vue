<template>
  <div class="min-h-screen bg-zinc-50 flex font-sans selection:bg-blue-200 text-zinc-900 w-full max-w-full overflow-x-hidden">
    
    <!-- Sidebar -->
    <aside 
      class="bg-[#0a0a0a] text-zinc-400 flex flex-col transition-all duration-300 fixed inset-y-0 left-0 z-40 border-r border-zinc-800 select-none"
      :class="[
        isMobileMenuOpen ? 'translate-x-0 w-72' : '-translate-x-full md:translate-x-0',
        isCollapsed ? 'md:w-20' : 'md:w-64'
      ]"
    >
      <!-- Top Header: Logo + Collapse Button -->
      <div class="h-16 flex items-center px-4 border-b border-zinc-800/80 justify-between shrink-0">
        <!-- Brand Link -->
        <router-link 
          to="/" 
          class="text-white font-bold text-lg tracking-tight flex items-center gap-2.5 group overflow-hidden"
          :title="isCollapsed ? 'EduGuard AI Proctoring' : ''"
        >
          <div class="w-9 h-9 rounded-xl bg-gradient-to-br from-blue-600 to-indigo-600 flex items-center justify-center text-white shadow-md shadow-blue-500/25 group-hover:scale-105 transition-all shrink-0">
            <!-- ShieldCheck Icon -->
            <svg class="w-5 h-5 text-white" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <div v-show="!isCollapsed" class="flex flex-col min-w-0 transition-opacity duration-200">
            <span class="group-hover:text-blue-400 transition-colors font-black text-base tracking-tight leading-none text-white">EduGuard</span>
            <span class="text-[10px] text-zinc-400 font-semibold tracking-wider uppercase mt-1">AI Proctoring</span>
          </div>
        </router-link>

        <!-- Desktop Collapse / Expand Toggle Button -->
        <button 
          @click="toggleCollapse" 
          type="button"
          class="hidden md:flex items-center justify-center w-7 h-7 rounded-lg text-zinc-400 hover:text-zinc-100 hover:bg-zinc-800/80 transition-colors cursor-pointer shrink-0"
          :title="isCollapsed ? 'Mở rộng thanh điều hướng (Ctrl+B)' : 'Thu gọn thanh điều hướng (Ctrl+B)'"
        >
          <svg v-if="!isCollapsed" class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <polyline points="11 17 6 12 11 7"></polyline>
            <polyline points="18 17 13 12 18 7"></polyline>
          </svg>
          <svg v-else class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <polyline points="13 17 18 12 13 7"></polyline>
            <polyline points="6 17 11 12 6 7"></polyline>
          </svg>
        </button>

        <!-- Mobile Close Button -->
        <button 
          @click="isMobileMenuOpen = false" 
          type="button"
          class="md:hidden p-1.5 rounded-lg text-zinc-400 hover:text-white hover:bg-zinc-800 transition-colors"
        >
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </div>

      <!-- Navigation Links -->
      <nav class="flex-1 overflow-y-auto py-4 px-2.5 space-y-1 custom-scrollbar">
        
        <!-- ==================== TEACHER / PROCTOR MENU ==================== -->
        <template v-if="auth.role === 'Teacher'">
          <!-- Section 1: Tổng quan -->
          <div class="px-2 pt-1 pb-1">
            <p v-if="!isCollapsed" class="text-[11px] font-bold text-zinc-400 uppercase tracking-wider mb-1.5">Tổng quan</p>
            <div v-else class="h-px bg-zinc-800/80 my-2 mx-1"></div>
          </div>

          <!-- 1. Bảng điều khiển -->
          <router-link 
            to="/teacher" 
            class="group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm"
            :class="[
              route.path === '/teacher' ? 'bg-blue-600/15 text-blue-400 font-bold border border-blue-500/20' : 'text-zinc-400',
              isCollapsed ? 'justify-center px-0' : ''
            ]"
            :title="isCollapsed ? 'Bảng điều khiển' : ''"
          >
            <!-- LayoutDashboard Icon -->
            <svg class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <rect width="7" height="9" x="3" y="3" rx="1"/>
              <rect width="7" height="5" x="14" y="3" rx="1"/>
              <rect width="7" height="9" x="14" y="12" rx="1"/>
              <rect width="7" height="5" x="3" y="16" rx="1"/>
            </svg>
            <span v-if="!isCollapsed" class="truncate">Bảng điều khiển</span>

            <!-- Tooltip when collapsed -->
            <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50">
              Bảng điều khiển
            </div>
          </router-link>

          <!-- 2. Giám sát trực tiếp (Live Proctoring Hub) -->
          <button 
            @click="openExamPicker('live')"
            type="button"
            class="w-full text-left group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm cursor-pointer"
            :class="[
              isLiveRoute ? 'bg-emerald-600/15 text-emerald-400 font-bold border border-emerald-500/20' : 'text-zinc-400',
              isCollapsed ? 'justify-center px-0' : ''
            ]"
            :title="isCollapsed ? 'Giám sát trực tiếp (LIVE)' : ''"
          >
            <div class="relative shrink-0 flex items-center justify-center">
              <!-- Video / Radio Camera Icon -->
              <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="m22 8-6 4 6 4V8Z"/>
                <rect width="14" height="12" x="2" y="6" rx="2" ry="2"/>
              </svg>
              <!-- Collapsed Live indicator dot -->
              <span v-if="isCollapsed" class="absolute -top-1 -right-1 w-2.5 h-2.5 rounded-full bg-emerald-500 ring-2 ring-[#0a0a0a] animate-pulse"></span>
            </div>

            <span v-if="!isCollapsed" class="truncate flex-1">Giám sát trực tiếp</span>
            
            <!-- Live badge when expanded -->
            <span v-if="!isCollapsed" class="ml-auto inline-flex items-center gap-1.5 px-2 py-0.5 rounded-md text-[10px] font-black bg-emerald-500/15 text-emerald-400 border border-emerald-500/30 uppercase tracking-wider shrink-0">
              <span class="w-1.5 h-1.5 rounded-full bg-emerald-400 animate-ping"></span>
              LIVE
            </span>

            <!-- Tooltip when collapsed -->
            <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50 flex items-center gap-1.5">
              <span class="w-2 h-2 rounded-full bg-emerald-400 animate-pulse"></span>
              <span>Giám sát trực tiếp (LIVE)</span>
            </div>
          </button>

          <!-- 3. Nhật ký vi phạm (With Incident Counter Badge) -->
          <router-link 
            to="/teacher/logs" 
            class="group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm"
            :class="[
              route.path === '/teacher/logs' ? 'bg-blue-600/15 text-blue-400 font-bold border border-blue-500/20' : 'text-zinc-400',
              isCollapsed ? 'justify-center px-0' : ''
            ]"
            :title="isCollapsed ? 'Nhật ký vi phạm' : ''"
          >
            <div class="relative shrink-0 flex items-center justify-center">
              <!-- ShieldAlert Icon -->
              <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
                <line x1="12" x2="12" y1="8" y2="12"/>
                <line x1="12" x2="12.01" y1="16" y2="16"/>
              </svg>
              <!-- Mini badge when collapsed -->
              <span 
                v-if="isCollapsed && violationCount > 0" 
                class="absolute -top-1.5 -right-1.5 min-w-[16px] h-4 px-1 rounded-full bg-rose-500 text-white text-[9px] font-extrabold flex items-center justify-center ring-2 ring-[#0a0a0a]"
              >
                {{ violationCount > 99 ? '99+' : violationCount }}
              </span>
            </div>

            <span v-if="!isCollapsed" class="truncate flex-1">Nhật ký vi phạm</span>

            <!-- Counter badge when expanded -->
            <span 
              v-if="!isCollapsed && violationCount > 0" 
              class="ml-auto inline-flex items-center px-2 py-0.5 rounded-full text-[10px] font-mono font-bold bg-rose-500/15 text-rose-400 border border-rose-500/30 shrink-0"
              :class="{ 'animate-pulse': violationCount > 0 }"
              title="Tổng số sự vụ vi phạm được AI ghi nhận"
            >
              {{ violationCount > 99 ? '99+' : violationCount }}
            </span>

            <!-- Tooltip when collapsed -->
            <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50 flex items-center gap-1.5">
              <span>Nhật ký vi phạm</span>
              <span v-if="violationCount > 0" class="text-rose-400 font-bold">({{ violationCount }})</span>
            </div>
          </router-link>

          <!-- Section 2: Quản lý -->
          <div class="px-2 pt-3 pb-1">
            <p v-if="!isCollapsed" class="text-[11px] font-bold text-zinc-400 uppercase tracking-wider mb-1.5">Quản lý thi cử</p>
            <div v-else class="h-px bg-zinc-800/80 my-2 mx-1"></div>
          </div>

          <!-- 4. Tạo đề thi mới -->
          <router-link 
            to="/teacher/create-exam" 
            class="group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm"
            :class="[
              route.path === '/teacher/create-exam' ? 'bg-blue-600/15 text-blue-400 font-bold border border-blue-500/20' : 'text-zinc-400',
              isCollapsed ? 'justify-center px-0' : ''
            ]"
            :title="isCollapsed ? 'Tạo đề thi mới' : ''"
          >
            <!-- PlusCircle Icon -->
            <svg class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <circle cx="12" cy="12" r="10"/>
              <line x1="12" x2="12" y1="8" y2="16"/>
              <line x1="8" x2="16" y1="12" y2="12"/>
            </svg>
            <span v-if="!isCollapsed" class="truncate">Tạo đề thi mới</span>

            <!-- Tooltip when collapsed -->
            <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50">
              Tạo đề thi mới
            </div>
          </router-link>

          <!-- 5. Phổ điểm & Đo lường CTT -->
          <button 
            @click="openExamPicker('leaderboard')"
            type="button"
            class="w-full text-left group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm cursor-pointer"
            :class="[
              isLeaderboardRoute ? 'bg-blue-600/15 text-blue-400 font-bold border border-blue-500/20' : 'text-zinc-400',
              isCollapsed ? 'justify-center px-0' : ''
            ]"
            :title="isCollapsed ? 'Báo cáo & Phổ điểm CTT' : ''"
          >
            <!-- BarChart3 Icon -->
            <svg class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M3 3v18h18"/>
              <path d="M18 17V9"/>
              <path d="M13 17V5"/>
              <path d="M8 17v-3"/>
            </svg>
            <span v-if="!isCollapsed" class="truncate flex-1">Báo cáo & Đo lường CTT</span>

            <!-- Tooltip when collapsed -->
            <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50">
              Báo cáo & Phổ điểm CTT
            </div>
          </button>
        </template>

        <!-- ==================== STUDENT MENU ==================== -->
        <template v-if="auth.role === 'Student'">
          <div class="px-2 pt-1 pb-1">
            <p v-if="!isCollapsed" class="text-[11px] font-bold text-zinc-400 uppercase tracking-wider mb-1.5">Học tập</p>
            <div v-else class="h-px bg-zinc-800/80 my-2 mx-1"></div>
          </div>

          <router-link 
            to="/student" 
            class="group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm"
            :class="[
              route.path === '/student' ? 'bg-blue-600/15 text-blue-400 font-bold border border-blue-500/20' : 'text-zinc-400',
              isCollapsed ? 'justify-center px-0' : ''
            ]"
            :title="isCollapsed ? 'Kỳ thi của tôi' : ''"
          >
            <!-- BookOpen Icon -->
            <svg class="w-5 h-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253" />
            </svg>
            <span v-if="!isCollapsed" class="truncate">Kỳ thi của tôi</span>

            <!-- Tooltip when collapsed -->
            <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50">
              Kỳ thi của tôi
            </div>
          </router-link>
        </template>

        <!-- ==================== SYSTEM & GUIDELINES (ALL ROLES) ==================== -->
        <div class="px-2 pt-3 pb-1">
          <p v-if="!isCollapsed" class="text-[11px] font-bold text-zinc-400 uppercase tracking-wider mb-1.5">Hệ thống</p>
          <div v-else class="h-px bg-zinc-800/80 my-2 mx-1"></div>
        </div>

        <!-- Cổng thông tin (Landing) -->
        <router-link 
          to="/" 
          class="group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm text-zinc-400"
          :class="isCollapsed ? 'justify-center px-0' : ''"
          :title="isCollapsed ? 'Cổng thông tin & Giới thiệu' : ''"
        >
          <!-- Globe / External Icon -->
          <svg class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <circle cx="12" cy="12" r="10"/>
            <line x1="2" x2="22" y1="12" y2="12"/>
            <path d="M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"/>
          </svg>
          <span v-if="!isCollapsed" class="truncate flex-1">Cổng thông tin</span>
          <span v-if="!isCollapsed" class="text-[10px] text-zinc-400 font-mono">Hub</span>

          <!-- Tooltip when collapsed -->
          <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50">
            Cổng thông tin & Trang chủ
          </div>
        </router-link>

        <!-- Quy chế & Hướng dẫn AI Proctoring -->
        <button 
          @click="showGuidelinesModal = true"
          type="button"
          class="w-full text-left group relative flex items-center gap-3 px-3 py-2 rounded-xl hover:bg-zinc-800/60 hover:text-zinc-100 transition-all font-semibold text-sm text-zinc-400 cursor-pointer"
          :class="isCollapsed ? 'justify-center px-0' : ''"
          :title="isCollapsed ? 'Quy chế & Hướng dẫn AI' : ''"
        >
          <!-- BookOpen / Info Icon -->
          <svg class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <circle cx="12" cy="12" r="10"/>
            <path d="M12 16v-4"/>
            <path d="M12 8h.01"/>
          </svg>
          <span v-if="!isCollapsed" class="truncate flex-1">Quy chế & Hướng dẫn AI</span>

          <!-- Tooltip when collapsed -->
          <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-zinc-100 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50">
            Quy chế & Hướng dẫn AI
          </div>
        </button>

        <!-- AI Engine Status Widget (Expanded Mode) -->
        <div v-if="!isCollapsed" class="pt-4 px-1">
          <div class="p-2.5 rounded-xl bg-zinc-900/80 border border-zinc-800/80 flex items-center justify-between text-xs">
            <div class="flex items-center gap-2">
              <span class="relative flex h-2 w-2">
                <span class="animate-ping absolute inline-flex h-full w-full rounded-full bg-emerald-400 opacity-75"></span>
                <span class="relative inline-flex rounded-full h-2 w-2 bg-emerald-500"></span>
              </span>
              <span class="text-zinc-300 font-medium text-[11px]">AI Proctor Engine</span>
            </div>
            <span class="text-[9px] font-mono font-bold text-emerald-400 bg-emerald-500/10 px-1.5 py-0.5 rounded border border-emerald-500/20">
              ACTIVE
            </span>
          </div>
        </div>

      </nav>

      <!-- User Profile & Logout -->
      <div class="p-2.5 border-t border-zinc-800/80 shrink-0 bg-[#090909]">
        <!-- Profile Link -->
        <router-link 
          to="/profile" 
          class="flex items-center gap-2.5 p-2 mb-1.5 rounded-xl hover:bg-zinc-800/60 cursor-pointer transition-all group"
          :class="isCollapsed ? 'justify-center p-1.5' : ''"
          :title="isCollapsed ? `${auth.fullName} (${auth.role === 'Teacher' ? 'Giám thị' : 'Thí sinh'})` : ''"
        >
          <!-- User Avatar with Online Indicator -->
          <div class="relative shrink-0">
            <div 
              v-if="auth.avatarUrl"
              class="w-9 h-9 rounded-xl overflow-hidden border border-zinc-700 group-hover:border-blue-500 transition-colors"
            >
              <img :src="auth.avatarUrl" :alt="auth.fullName" class="w-full h-full object-cover" />
            </div>
            <div 
              v-else 
              class="w-9 h-9 rounded-xl bg-gradient-to-br from-blue-600/30 to-indigo-600/30 border border-blue-500/30 flex items-center justify-center text-blue-400 font-extrabold text-sm group-hover:bg-blue-600 group-hover:text-white transition-all shadow-inner"
            >
              {{ auth.fullName?.charAt(0) || 'U' }}
            </div>
            <!-- Online status green dot -->
            <span class="absolute -bottom-0.5 -right-0.5 w-2.5 h-2.5 rounded-full bg-emerald-500 ring-2 ring-[#0a0a0a]"></span>
          </div>

          <!-- Profile Details (Hidden when collapsed) -->
          <div v-if="!isCollapsed" class="flex-1 min-w-0">
            <p class="text-sm font-bold text-zinc-200 truncate group-hover:text-white transition-colors leading-snug">
              {{ auth.fullName }}
            </p>
            <div class="flex items-center gap-1.5 mt-0.5">
              <span 
                class="text-[9px] font-extrabold px-1.5 py-0.5 rounded uppercase tracking-wider font-mono"
                :class="auth.role === 'Teacher' ? 'bg-blue-500/15 text-blue-400 border border-blue-500/30' : 'bg-emerald-500/15 text-emerald-400 border border-emerald-500/30'"
              >
                {{ auth.role === 'Teacher' ? 'Giám thị' : 'Thí sinh' }}
              </span>
            </div>
          </div>

          <!-- Chevron when expanded -->
          <svg v-if="!isCollapsed" class="w-4 h-4 text-zinc-400 group-hover:text-zinc-300 transition-colors shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
          </svg>
        </router-link>

        <!-- Logout Button -->
        <button 
          @click="logout" 
          type="button"
          class="flex items-center gap-2.5 px-3 py-2 w-full rounded-xl hover:bg-rose-500/10 hover:text-rose-400 transition-all text-zinc-400 text-xs font-semibold cursor-pointer group"
          :class="isCollapsed ? 'justify-center px-0' : ''"
          :title="isCollapsed ? 'Đăng xuất khỏi hệ thống' : ''"
        >
          <!-- LogOut Icon -->
          <svg class="w-4.5 h-4.5 shrink-0 group-hover:text-rose-400 transition-colors" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" />
          </svg>
          <span v-if="!isCollapsed" class="truncate group-hover:text-rose-400 transition-colors">Đăng xuất</span>

          <!-- Tooltip when collapsed -->
          <div v-if="isCollapsed" class="absolute left-full ml-3 px-2.5 py-1 bg-zinc-900 text-rose-300 text-xs font-semibold rounded-lg shadow-xl border border-zinc-700 whitespace-nowrap opacity-0 pointer-events-none group-hover:opacity-100 transition-opacity z-50">
            Đăng xuất
          </div>
        </button>
      </div>
    </aside>

    <!-- Overlay for Mobile Sidebar -->
    <div 
      v-if="isMobileMenuOpen" 
      @click="isMobileMenuOpen = false" 
      class="md:hidden fixed inset-0 bg-zinc-950/70 backdrop-blur-xs z-30 transition-opacity"
    ></div>

    <!-- Main Content Area -->
    <main 
      class="flex-1 flex flex-col min-h-screen transition-all duration-300 min-w-0 max-w-full w-full overflow-x-hidden"
      :class="isCollapsed ? 'md:ml-20' : 'md:ml-64'"
    >
      <!-- Mobile Header -->
      <header class="md:hidden h-16 bg-white border-b border-zinc-200 flex items-center justify-between px-4 sticky top-0 z-20 shadow-xs">
        <router-link to="/" class="flex items-center gap-2.5 font-bold text-zinc-900">
          <div class="w-8 h-8 rounded-lg bg-blue-600 flex items-center justify-center text-white shadow-xs">
            <svg class="w-4.5 h-4.5 text-white" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span class="font-black text-base">EduGuard</span>
        </router-link>

        <button 
          @click="isMobileMenuOpen = !isMobileMenuOpen" 
          type="button"
          class="p-2 rounded-xl text-zinc-700 hover:bg-zinc-100 transition-colors cursor-pointer"
          aria-label="Toggle Navigation Menu"
        >
          <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path v-if="!isMobileMenuOpen" stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
            <path v-else stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </header>

      <!-- Page Content Slot -->
      <div class="flex-1 p-3 sm:p-5 md:p-6 lg:p-8 overflow-x-hidden w-full max-w-full min-w-0">
        <div class="max-w-7xl mx-auto space-y-6 sm:space-y-8 w-full min-w-0">
          <slot />
        </div>
      </div>
    </main>

    <!-- ==================== QUICK EXAM SELECTOR MODAL (TELEPORT) ==================== -->
    <Teleport to="body">
      <div 
        v-if="showExamPickerModal" 
        class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-zinc-950/75 backdrop-blur-sm transition-opacity"
        @click.self="showExamPickerModal = false"
      >
        <div class="bg-zinc-900 border border-zinc-800 rounded-2xl w-full max-w-2xl max-h-[85vh] flex flex-col shadow-2xl overflow-hidden animate-in fade-in zoom-in-95 duration-150">
          <!-- Modal Header -->
          <div class="p-5 border-b border-zinc-800 flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div 
                class="w-10 h-10 rounded-xl flex items-center justify-center text-white"
                :class="pickerTarget === 'live' ? 'bg-emerald-600/20 text-emerald-400 border border-emerald-500/30' : 'bg-blue-600/20 text-blue-400 border border-blue-500/30'"
              >
                <svg v-if="pickerTarget === 'live'" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="m22 8-6 4 6 4V8Z"/>
                  <rect width="14" height="12" x="2" y="6" rx="2" ry="2"/>
                </svg>
                <svg v-else class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M3 3v18h18"/>
                  <path d="M18 17V9"/>
                  <path d="M13 17V5"/>
                  <path d="M8 17v-3"/>
                </svg>
              </div>
              <div>
                <h3 class="text-lg font-bold text-white">
                  {{ pickerTarget === 'live' ? 'Chọn phòng thi giám sát trực tiếp' : 'Chọn đề thi xem phổ điểm & CTT' }}
                </h3>
                <p class="text-xs text-zinc-400 mt-0.5">
                  {{ pickerTarget === 'live' ? 'Quan sát lưới webcam thí sinh theo thời gian thực với AI' : 'Xem thống kê độ khó p-value, độ phân biệt D-index và bảng điểm' }}
                </p>
              </div>
            </div>

            <button 
              @click="showExamPickerModal = false" 
              class="w-8 h-8 rounded-lg flex items-center justify-center text-zinc-400 hover:text-white hover:bg-zinc-800 transition-colors"
            >
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>

          <!-- Search Bar in Modal -->
          <div class="px-5 pt-4 pb-2">
            <div class="relative">
              <svg class="w-4 h-4 text-zinc-400 absolute left-3.5 top-1/2 -translate-y-1/2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
              </svg>
              <input 
                v-model="examSearchQuery" 
                type="text" 
                placeholder="Tìm theo tên đề thi hoặc mã PIN..." 
                class="w-full bg-zinc-800/80 border border-zinc-700 text-sm text-zinc-200 placeholder-zinc-500 rounded-xl pl-10 pr-4 py-2.5 focus:outline-none focus:border-blue-500 transition-colors"
              />
            </div>
          </div>

          <!-- Exam List Body -->
          <div class="flex-1 overflow-y-auto px-5 py-3 space-y-2.5 custom-scrollbar min-h-[220px]">
            <div v-if="isLoadingExams" class="flex flex-col items-center justify-center py-12 text-zinc-400 space-y-3">
              <svg class="w-7 h-7 animate-spin text-blue-500" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
              </svg>
              <span class="text-sm">Đang tải danh sách đề thi của bạn...</span>
            </div>

            <div v-else-if="filteredPickerExams.length === 0" class="text-center py-12">
              <div class="w-12 h-12 rounded-2xl bg-zinc-800 flex items-center justify-center text-zinc-500 mx-auto mb-3">
                <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
              </div>
              <p class="text-zinc-300 font-semibold text-sm">Không tìm thấy ca thi phù hợp</p>
              <p class="text-zinc-500 text-xs mt-1">Hãy tạo một đề thi mới để bắt đầu theo dõi.</p>
              <router-link 
                to="/teacher/create-exam" 
                @click="showExamPickerModal = false"
                class="inline-flex items-center gap-2 mt-4 px-4 py-2 bg-blue-600 hover:bg-blue-500 text-white text-xs font-bold rounded-xl transition-colors"
              >
                + Tạo đề thi mới
              </router-link>
            </div>

            <!-- Exam Item Cards -->
            <div 
              v-else 
              v-for="exam in filteredPickerExams" 
              :key="exam.id"
              @click="navigateFromPicker(exam.id)"
              class="group p-4 bg-zinc-800/40 hover:bg-zinc-800 border border-zinc-700/60 hover:border-zinc-600 rounded-xl cursor-pointer transition-all flex items-center justify-between gap-4"
            >
              <div class="min-w-0 flex-1">
                <div class="flex items-center gap-2 flex-wrap mb-1">
                  <!-- Live Indicator badge if active sessions exist -->
                  <span 
                    v-if="(exam.activeSessionsCount || 0) > 0"
                    class="inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full text-[10px] font-bold bg-emerald-500/20 text-emerald-400 border border-emerald-500/30"
                  >
                    <span class="w-1.5 h-1.5 rounded-full bg-emerald-400 animate-ping"></span>
                    Đang thi: {{ exam.activeSessionsCount }} thí sinh
                  </span>

                  <!-- PIN Code -->
                  <span class="font-mono text-xs font-bold text-zinc-300 bg-zinc-800 px-2 py-0.5 rounded border border-zinc-700">
                    PIN: {{ exam.accessCode }}
                  </span>

                  <!-- Duration -->
                  <span class="text-xs text-zinc-400">
                    {{ exam.durationMinutes }} phút
                  </span>
                </div>

                <h4 class="text-sm font-bold text-white group-hover:text-blue-400 transition-colors truncate">
                  {{ exam.title }}
                </h4>
                <p class="text-xs text-zinc-400 line-clamp-1 mt-0.5">
                  {{ exam.description || 'Không có mô tả bổ sung' }}
                </p>
              </div>

              <!-- Action button -->
              <button 
                class="shrink-0 px-3.5 py-1.5 rounded-lg text-xs font-bold flex items-center gap-1.5 transition-colors"
                :class="pickerTarget === 'live' ? 'bg-emerald-600/20 text-emerald-400 border border-emerald-500/30 group-hover:bg-emerald-600 group-hover:text-white' : 'bg-blue-600/20 text-blue-400 border border-blue-500/30 group-hover:bg-blue-600 group-hover:text-white'"
              >
                <span>{{ pickerTarget === 'live' ? 'Vào giám sát' : 'Xem phổ điểm' }}</span>
                <svg class="w-3.5 h-3.5 group-hover:translate-x-0.5 transition-transform" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
                </svg>
              </button>
            </div>
          </div>

          <!-- Modal Footer -->
          <div class="p-4 bg-zinc-900/60 border-t border-zinc-800 flex items-center justify-between text-xs text-zinc-400">
            <span>Tổng cộng {{ examsList.length }} đề thi</span>
            <button 
              @click="showExamPickerModal = false" 
              class="px-4 py-1.5 rounded-lg text-zinc-300 hover:text-white hover:bg-zinc-800 transition-colors"
            >
              Đóng
            </button>
          </div>
        </div>
      </div>
    </Teleport>

    <!-- ==================== AI PROCTORING GUIDELINES MODAL (TELEPORT) ==================== -->
    <Teleport to="body">
      <div 
        v-if="showGuidelinesModal" 
        class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-zinc-950/80 backdrop-blur-sm transition-opacity"
        @click.self="showGuidelinesModal = false"
      >
        <div class="bg-zinc-900 border border-zinc-800 rounded-2xl w-full max-w-3xl max-h-[90vh] flex flex-col shadow-2xl overflow-hidden animate-in fade-in zoom-in-95 duration-150 text-zinc-200">
          <!-- Modal Header -->
          <div class="p-5 border-b border-zinc-800 flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div class="w-10 h-10 rounded-xl bg-blue-600/20 text-blue-400 border border-blue-500/30 flex items-center justify-center">
                <!-- BookOpen Icon -->
                <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"/>
                  <path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"/>
                </svg>
              </div>
              <div>
                <h3 class="text-lg font-bold text-white">Quy chế phòng thi AI & Tiêu chuẩn EduGuard</h3>
                <p class="text-xs text-zinc-400 mt-0.5">Hướng dẫn dành cho Cán bộ coi thi và Thí sinh tham gia kỳ thi trực tuyến</p>
              </div>
            </div>

            <button 
              @click="showGuidelinesModal = false" 
              class="w-8 h-8 rounded-lg flex items-center justify-center text-zinc-400 hover:text-white hover:bg-zinc-800 transition-colors"
            >
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>

          <!-- Guidelines Content (Scrollable) -->
          <div class="flex-1 overflow-y-auto p-6 space-y-6 custom-scrollbar text-sm leading-relaxed">
            
            <!-- Section 1: Nhận diện khuôn mặt & Camera -->
            <div class="bg-zinc-800/40 p-4 rounded-xl border border-zinc-800">
              <h4 class="text-base font-bold text-white flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-blue-500/20 text-blue-400 flex items-center justify-center text-xs font-mono font-bold">1</span>
                Khuôn mặt & Góc đặt Camera
              </h4>
              <ul class="list-disc list-inside text-zinc-300 space-y-1.5 text-xs sm:text-sm pl-1">
                <li>Thí sinh phải ngồi thẳng, giữ khuôn mặt ở chính giữa khung hình webcam suốt quá trình làm bài.</li>
                <li>Không đeo kính đen, khẩu trang, nón hoặc che khuất các điểm đặc trưng mắt, mũi, miệng.</li>
                <li>Hệ thống áp dụng mạng nơ-ron <strong>SSD Mobilenet V1 (Face-API)</strong> đối chiếu vector đặc trưng với ảnh thẻ gốc (dung sai Euclidean &lt; 0.50).</li>
                <li>Đảm bảo đủ ánh sáng, tránh ngược sáng hoặc nguồn sáng chói sau lưng gây tối khuôn mặt.</li>
              </ul>
            </div>

            <!-- Section 2: Hành vi bất thường bị AI cảnh báo -->
            <div class="bg-zinc-800/40 p-4 rounded-xl border border-zinc-800">
              <h4 class="text-base font-bold text-white flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-rose-500/20 text-rose-400 flex items-center justify-center text-xs font-mono font-bold">2</span>
                Hành vi gian lận bị AI ghi nhận tự động
              </h4>
              <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs mt-3">
                <div class="p-3 bg-zinc-900/80 rounded-lg border border-zinc-800/80">
                  <p class="font-bold text-rose-400 mb-1">Quay mặt đi hướng khác</p>
                  <p class="text-zinc-400">Ngoảnh mặt sang trái/phải hoặc cúi xuống quá 3 giây liên tục sẽ bị tính 1 lần cảnh báo.</p>
                </div>
                <div class="p-3 bg-zinc-900/80 rounded-lg border border-zinc-800/80">
                  <p class="font-bold text-rose-400 mb-1">Rời khỏi khung hình</p>
                  <p class="text-zinc-400">Không phát hiện khuôn mặt trong camera quá 2 giây sẽ kích hoạt chụp bằng chứng tự động.</p>
                </div>
                <div class="p-3 bg-zinc-900/80 rounded-lg border border-zinc-800/80">
                  <p class="font-bold text-rose-400 mb-1">Nhiều người trong phòng</p>
                  <p class="text-zinc-400">Phát hiện từ 2 khuôn mặt trở lên trong cùng khung hình lập tức báo cờ đỏ lên Giám thị.</p>
                </div>
                <div class="p-3 bg-zinc-900/80 rounded-lg border border-zinc-800/80">
                  <p class="font-bold text-rose-400 mb-1">Thiết bị lạ & Điện thoại</p>
                  <p class="text-zinc-400">Phát hiện hành vi sử dụng điện thoại di động, tài liệu ghi chép hoặc tai nghe không phép.</p>
                </div>
              </div>
            </div>

            <!-- Section 3: Giám sát trình duyệt & Màn hình -->
            <div class="bg-zinc-800/40 p-4 rounded-xl border border-zinc-800">
              <h4 class="text-base font-bold text-white flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-amber-500/20 text-amber-400 flex items-center justify-center text-xs font-mono font-bold">3</span>
                Giám sát môi trường trình duyệt (Full-screen Guard)
              </h4>
              <ul class="list-disc list-inside text-zinc-300 space-y-1.5 text-xs sm:text-sm pl-1">
                <li>Bắt buộc duy trì chế độ <strong>Toàn màn hình (Full-screen)</strong>. Khi bấm Esc hoặc thoát ra sẽ bị ghi nhật ký vi phạm.</li>
                <li>Nghiêm cấm chuyển tab, chuyển cửa sổ hoặc mở phần mềm khác (Page Visibility API theo dõi liên tục).</li>
                <li>Vô hiệu hóa thao tác sao chép, dán (Copy / Paste) và mở Developer Tools (F12).</li>
              </ul>
            </div>

            <!-- Section 4: Đo lường tâm trắc học CTT -->
            <div class="bg-zinc-800/40 p-4 rounded-xl border border-zinc-800">
              <h4 class="text-base font-bold text-white flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-emerald-500/20 text-emerald-400 flex items-center justify-center text-xs font-mono font-bold">4</span>
                Hệ thống Đo lường CTT (Classical Test Theory)
              </h4>
              <p class="text-xs sm:text-sm text-zinc-300 mb-2">
                Sau khi kết thúc ca thi, hệ thống tự động phân tích độ giá trị của đề thi theo chuẩn đo lường khảo thí:
              </p>
              <div class="grid grid-cols-1 sm:grid-cols-3 gap-2.5 text-xs">
                <div class="p-2.5 bg-zinc-900/80 rounded-lg border border-zinc-800">
                  <span class="font-mono font-bold text-emerald-400">Độ khó (p-value)</span>
                  <p class="text-zinc-400 text-[11px] mt-0.5">Tỷ lệ thí sinh trả lời đúng: [0.25 - 0.75] là câu hỏi đạt chuẩn phân hóa.</p>
                </div>
                <div class="p-2.5 bg-zinc-900/80 rounded-lg border border-zinc-800">
                  <span class="font-mono font-bold text-blue-400">Độ phân biệt (D-index)</span>
                  <p class="text-zinc-400 text-[11px] mt-0.5">D ≥ 0.40: Rất tốt; D &lt; 0.20: Cần chỉnh sửa hoặc loại bỏ câu hỏi.</p>
                </div>
                <div class="p-2.5 bg-zinc-900/80 rounded-lg border border-zinc-800">
                  <span class="font-mono font-bold text-purple-400">Tương quan (r-pbis)</span>
                  <p class="text-zinc-400 text-[11px] mt-0.5">Đo lường mức độ câu hỏi đóng góp vào tổng điểm toàn bài thi.</p>
                </div>
              </div>
            </div>

          </div>

          <!-- Modal Footer -->
          <div class="p-4 bg-zinc-900/80 border-t border-zinc-800 flex items-center justify-end">
            <button 
              @click="showGuidelinesModal = false" 
              class="px-5 py-2 bg-blue-600 hover:bg-blue-500 text-white text-xs font-bold rounded-xl transition-colors cursor-pointer"
            >
              Tôi đã hiểu quy chế
            </button>
          </div>
        </div>
      </div>
    </Teleport>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import api from '../api/axios'

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
const toast = useToast()

// Sidebar State: Mobile open + Desktop collapse
const isMobileMenuOpen = ref(false)
const isCollapsed = ref(localStorage.getItem('edu_sidebar_collapsed') === 'true')

const toggleCollapse = () => {
  isCollapsed.value = !isCollapsed.value
  localStorage.setItem('edu_sidebar_collapsed', isCollapsed.value ? 'true' : 'false')
}

// Global Keyboard Shortcut: Ctrl + B or Cmd + B to toggle sidebar
const handleGlobalKeydown = (e: KeyboardEvent) => {
  if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'b') {
    e.preventDefault()
    toggleCollapse()
  }
}

// Check active routes for dynamic sub-links
const isLiveRoute = computed(() => {
  return route.path.includes('/teacher/exam/') && route.path.includes('/live')
})

const isLeaderboardRoute = computed(() => {
  return route.path.includes('/teacher/exam/') && route.path.includes('/leaderboard')
})

// Violation Badges Counter (Auto sync every 30s)
const violationCount = ref<number>(0)
let violationTimer: any = null

const fetchViolationCount = async () => {
  if (auth.role !== 'Teacher') return
  try {
    const res = await api.get('/Public/stats')
    const count = res.data?.totalCheating ?? res.data?.TotalCheating ?? 0
    violationCount.value = Number(count) || 0
  } catch {
    // Silently continue
  }
}

// Quick Exam Picker Modal (for Live Proctoring & CTT Reports)
const showExamPickerModal = ref(false)
const pickerTarget = ref<'live' | 'leaderboard'>('live')
const examsList = ref<any[]>([])
const isLoadingExams = ref(false)
const examSearchQuery = ref('')

const openExamPicker = async (target: 'live' | 'leaderboard') => {
  pickerTarget.value = target
  examSearchQuery.value = ''
  showExamPickerModal.value = true
  isLoadingExams.value = true

  try {
    const res = await api.get('/Exam')
    examsList.value = res.data || []
    
    // Nếu chỉ có duy nhất 1 đề thi và không cần lựa chọn, nhảy thẳng vào
    if (examsList.value.length === 1) {
      const examId = examsList.value[0].id
      showExamPickerModal.value = false
      if (target === 'live') {
        router.push(`/teacher/exam/${examId}/live`)
      } else {
        router.push(`/teacher/exam/${examId}/leaderboard`)
      }
    }
  } catch (err) {
    console.error('Không thể tải danh sách đề thi:', err)
  } finally {
    isLoadingExams.value = false
  }
}

const filteredPickerExams = computed(() => {
  if (!examSearchQuery.value.trim()) return examsList.value
  const q = examSearchQuery.value.toLowerCase().trim()
  return examsList.value.filter(e => 
    (e.title && e.title.toLowerCase().includes(q)) || 
    (e.accessCode && e.accessCode.toLowerCase().includes(q))
  )
})

const navigateFromPicker = (examId: number) => {
  showExamPickerModal.value = false
  if (pickerTarget.value === 'live') {
    router.push(`/teacher/exam/${examId}/live`)
  } else {
    router.push(`/teacher/exam/${examId}/leaderboard`)
  }
}

// AI Guidelines Modal State
const showGuidelinesModal = ref(false)

// Close mobile menu on route change
watch(() => route.path, () => {
  isMobileMenuOpen.value = false
})

onMounted(() => {
  window.addEventListener('keydown', handleGlobalKeydown)
  fetchViolationCount()
  violationTimer = setInterval(fetchViolationCount, 30000)
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleGlobalKeydown)
  if (violationTimer) clearInterval(violationTimer)
})

const logout = () => {
  auth.logout()
  toast.info('Đã đăng xuất thành công.')
  router.push('/login')
}
</script>

<style scoped>
.custom-scrollbar::-webkit-scrollbar { width: 5px; height: 5px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background-color: #27272a; border-radius: 10px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background-color: #3f3f46; }
</style>
