<template>
  <div class="min-h-screen bg-[var(--color-paper)] flex font-sans selection:bg-[var(--color-accent-soft)] text-[var(--color-ink)] w-full max-w-full overflow-x-clip">
    
    <!-- Sidebar -->
    <aside 
      class="sidebar-shell print:hidden bg-[var(--color-graphite)] text-[var(--color-graphite-muted)] fixed inset-y-0 left-0 z-40 border-r border-[var(--color-graphite-border)] select-none w-72"
      :class="[
        isMobileMenuOpen ? 'translate-x-0' : '-translate-x-full md:translate-x-0',
        isCollapsed ? 'sidebar-collapsed md:w-[72px]' : 'md:w-[272px]'
      ]"
    >
      <!-- Clipped Inner Column so text never overflows during smooth width glide -->
      <div class="flex flex-col h-full w-full overflow-x-clip">
      <!-- Top Header: Fixed-Rail Brand Logo + Inline Collapse Button -->
      <div class="h-16 flex items-center justify-between pl-[18px] pr-3 border-b border-[var(--color-graphite-border)] shrink-0">
        <button
          @click="handleBrandClick"
          type="button"
          class="text-[var(--color-graphite-ink)] font-bold text-lg tracking-tight flex items-center group min-w-0 cursor-pointer text-left"
          :title="isCollapsed ? 'Mở rộng thanh điều hướng (Ctrl+B)' : (isStaff ? 'Về Bảng điều khiển Giám thị' : (auth.role === 'Student' ? 'Về Kỳ thi của tôi' : 'EduGuard AI Proctoring'))"
          :aria-label="isCollapsed ? 'Mở rộng thanh điều hướng' : 'Về trang chính EduGuard'"
        >
          <div class="relative w-9 h-9 rounded-lg bg-[var(--color-accent)] flex items-center justify-center text-[var(--color-accent-ink)] shrink-0 group-hover:bg-[var(--color-accent-hover)] transition-colors duration-150">
            <!-- ShieldCheck Icon -->
            <svg aria-hidden="true" class="w-5 h-5 text-[var(--color-accent-ink)] sidebar-logo-shield" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
            <!-- Expand Chevron Icon (hover-only when collapsed) -->
            <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-accent-ink)] absolute inset-0 m-auto sidebar-logo-expand" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <polyline points="13 17 18 12 13 7"></polyline>
              <polyline points="6 17 11 12 6 7"></polyline>
            </svg>
          </div>
          <div class="sidebar-label flex flex-col min-w-0 ml-2.5">
            <span class="group-hover:text-[var(--color-accent-border)] transition-colors duration-150 font-semibold text-base leading-none text-[var(--color-graphite-ink)]">EduGuard</span>
            <span class="text-[11px] text-[var(--color-graphite-muted)] font-normal mt-1">AI Proctoring</span>
          </div>
        </button>

        <!-- Inline Desktop Collapse Button (smoothly fades & collapses away when sidebar is hidden) -->
        <button
          @click="toggleCollapse"
          type="button"
          class="sidebar-collapse-btn hidden md:flex items-center justify-center w-7 h-7 rounded-lg text-[var(--color-graphite-muted)] hover:text-white hover:bg-[var(--color-graphite-2)] active:scale-95 cursor-pointer shrink-0"
          title="Thu gọn thanh điều hướng (Ctrl+B)"
          aria-label="Thu gọn thanh điều hướng"
          :tabindex="isCollapsed ? -1 : 0"
        >
          <svg aria-hidden="true" class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <polyline points="11 17 6 12 11 7"></polyline>
            <polyline points="18 17 13 12 18 7"></polyline>
          </svg>
        </button>

        <!-- Mobile Close Button (shown on mobile drawer only) -->
        <button 
          @click="isMobileMenuOpen = false" 
          type="button"
          class="md:hidden p-1.5 rounded-lg text-[var(--color-graphite-muted)] hover:text-white hover:bg-[var(--color-graphite-2)] transition-colors duration-150 cursor-pointer shrink-0"
          aria-label="Đóng thanh điều hướng"
        >
          <svg aria-hidden="true" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </div>

      <!-- Navigation Links (Fixed-rail icon column: zero horizontal jitter) -->
      <nav class="flex-1 overflow-y-auto overflow-x-clip py-2.5 px-3 space-y-0.5 sidebar-nav-scroll">
        
        <!-- TEACHER / ADMIN MENU -->
        <template v-if="isStaff">
          <!-- Section 1: Tổng quan -->
          <div class="h-6 relative flex items-center mb-1">
            <p class="sidebar-section-title px-2 text-xs font-semibold text-[var(--color-graphite-muted)] whitespace-nowrap">Tổng quan</p>
            <div class="sidebar-section-rule absolute inset-x-2 h-px bg-[var(--color-graphite-border)]"></div>
          </div>

          <!-- 1. Bảng điều khiển -->
          <router-link 
            to="/teacher" 
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm"
            :class="route.path === '/teacher' 
              ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
            title="Bảng điều khiển"
          >
            <!-- LayoutDashboard Icon -->
            <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <rect width="7" height="9" x="3" y="3" rx="1"/>
              <rect width="7" height="5" x="14" y="3" rx="1"/>
              <rect width="7" height="9" x="14" y="12" rx="1"/>
              <rect width="7" height="5" x="3" y="16" rx="1"/>
            </svg>
            <span class="sidebar-label ml-3 truncate">Bảng điều khiển</span>
          </router-link>

          <!-- 2. Giám sát trực tiếp (Live Proctoring Hub) -->
          <button 
            @click="openExamPicker('live')"
            type="button"
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm text-left cursor-pointer"
            :class="isLiveRoute 
              ? 'bg-[var(--color-graphite-2)] text-[var(--color-graphite-ink)] font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-[var(--color-graphite-ink)] active:bg-[var(--color-graphite-border)] border border-transparent'"
            title="Giám sát trực tiếp (Live)"
          >
            <div class="relative shrink-0 flex items-center justify-center">
              <!-- Video Camera Icon -->
              <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="m22 8-6 4 6 4V8Z"/>
                <rect width="14" height="12" x="2" y="6" rx="2" ry="2"/>
              </svg>
              <!-- Collapsed Live indicator dot (fades in smoothly) -->
              <span class="sidebar-collapsed-badge absolute -top-1 -right-1 w-2.5 h-2.5 rounded-full bg-[var(--color-ok)] ring-2 ring-[var(--color-graphite)]"></span>
            </div>

            <span class="sidebar-label ml-3 truncate flex-1">Giám sát trực tiếp</span>
            
            <!-- Live badge when expanded -->
            <span class="sidebar-label ml-auto inline-flex items-center gap-1.5 px-2 py-0.5 rounded-md text-xs font-medium bg-[var(--color-graphite-2)] text-[var(--color-ok-border)] border border-[var(--color-graphite-border)] shrink-0">
              <span class="w-1.5 h-1.5 rounded-full bg-[var(--color-ok)]"></span>
              Live
            </span>
          </button>

          <!-- 3. Nhật ký vi phạm -->
          <router-link 
            to="/teacher/logs" 
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm"
            :class="route.path === '/teacher/logs' 
              ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
            :title="violationCount > 0 ? `Nhật ký vi phạm (${violationCount} sự vụ)` : 'Nhật ký vi phạm'"
          >
            <div class="relative shrink-0 flex items-center justify-center">
              <!-- ShieldAlert Icon -->
              <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
                <line x1="12" x2="12" y1="8" y2="12"/>
                <line x1="12" x2="12.01" y1="16" y2="16"/>
              </svg>
              <!-- Mini badge when collapsed -->
              <span 
                v-if="violationCount > 0" 
                class="sidebar-collapsed-badge absolute -top-1.5 -right-1.5 min-w-[16px] h-4 px-1 rounded-full bg-[var(--color-bad)] text-white text-[10px] font-bold flex items-center justify-center ring-2 ring-[var(--color-graphite)] num"
              >
                {{ violationCount > 99 ? '99+' : violationCount }}
              </span>
            </div>

            <span class="sidebar-label ml-3 truncate flex-1">Nhật ký vi phạm</span>

            <!-- Counter badge when expanded -->
            <span 
              v-if="violationCount > 0" 
              class="sidebar-label ml-auto inline-flex items-center px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--color-bad-soft)] text-[var(--color-bad)] border border-[var(--color-bad-border)] shrink-0 num"
              title="Tổng số sự vụ vi phạm được AI ghi nhận"
            >
              {{ violationCount > 99 ? '99+' : violationCount }}
            </span>
          </router-link>

          <!-- Section 2: Quản lý thi cử -->
          <div class="h-6 relative flex items-center mt-3 mb-1">
            <p class="sidebar-section-title px-2 text-xs font-semibold text-[var(--color-graphite-muted)] whitespace-nowrap">Quản lý thi cử</p>
            <div class="sidebar-section-rule absolute inset-x-2 h-px bg-[var(--color-graphite-border)]"></div>
          </div>

          <!-- 3.5 Lớp học phần -->
          <router-link 
            to="/teacher/classes" 
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm"
            :class="route.path === '/teacher/classes' 
              ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
            title="Lớp học phần"
          >
            <!-- GraduationCap / BookOpen Icon -->
            <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M22 10v6M2 10l10-5 10 5-10 5z"/>
              <path d="M6 12v5c3 3 9 3 12 0v-5"/>
            </svg>
            <span class="sidebar-label ml-3 truncate">Lớp học phần</span>
          </router-link>

          <!-- 3.6 Ngân hàng câu hỏi -->
          <router-link 
            to="/teacher/question-bank" 
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm"
            :class="route.path === '/teacher/question-bank' 
              ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
            title="Ngân hàng câu hỏi"
          >
            <!-- Database / Library Icon -->
            <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <ellipse cx="12" cy="5" rx="9" ry="3"/>
              <path d="M3 5v14a9 3 0 0 0 18 0V5"/>
              <path d="M3 12a9 3 0 0 0 18 0"/>
            </svg>
            <span class="sidebar-label ml-3 truncate">Ngân hàng câu hỏi</span>
          </router-link>

          <!-- 4. Tạo đề thi mới -->
          <router-link 
            to="/teacher/create-exam" 
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm"
            :class="route.path === '/teacher/create-exam' 
              ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
            title="Tạo đề thi mới"
          >
            <!-- PlusCircle Icon -->
            <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <circle cx="12" cy="12" r="10"/>
              <line x1="12" x2="12" y1="8" y2="16"/>
              <line x1="8" x2="16" y1="12" y2="12"/>
            </svg>
            <span class="sidebar-label ml-3 truncate">Tạo đề thi mới</span>
          </router-link>

          <!-- 5. Phổ điểm & Đo lường CTT -->
          <button 
            @click="openExamPicker('leaderboard')"
            type="button"
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm text-left cursor-pointer"
            :class="isLeaderboardRoute 
              ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
            title="Báo cáo & Phổ điểm CTT"
          >
            <!-- BarChart3 Icon -->
            <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M3 3v18h18"/>
              <path d="M18 17V9"/>
              <path d="M13 17V5"/>
              <path d="M8 17v-3"/>
            </svg>
            <span class="sidebar-label ml-3 truncate flex-1">Báo cáo & Đo lường CTT</span>
          </button>
        </template>

        <!-- STUDENT MENU -->
        <template v-if="auth.role === 'Student'">
          <div class="h-6 relative flex items-center mb-1">
            <p class="sidebar-section-title px-2 text-xs font-semibold text-[var(--color-graphite-muted)] whitespace-nowrap">Học tập</p>
            <div class="sidebar-section-rule absolute inset-x-2 h-px bg-[var(--color-graphite-border)]"></div>
          </div>

          <router-link 
            to="/student" 
            class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm"
            :class="route.path === '/student' 
              ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]' 
              : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
            title="Kỳ thi của tôi"
          >
            <!-- BookOpen Icon -->
            <svg aria-hidden="true" class="w-5 h-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253" />
            </svg>
            <span class="sidebar-label ml-3 truncate">Kỳ thi của tôi</span>
          </router-link>
        </template>

        <!-- SYSTEM & GUIDELINES -->
        <div class="h-6 relative flex items-center mt-3 mb-1">
          <p class="sidebar-section-title px-2 text-xs font-semibold text-[var(--color-graphite-muted)] whitespace-nowrap">Hệ thống</p>
          <div class="sidebar-section-rule absolute inset-x-2 h-px bg-[var(--color-graphite-border)]"></div>
        </div>

        <!-- Quản trị tài khoản (Admin only) -->
        <router-link
          v-if="isAdmin"
          to="/admin/users"
          class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm"
          :class="route.path === '/admin/users'
            ? 'bg-[var(--color-graphite-2)] text-white font-semibold border border-[var(--color-graphite-border)]'
            : 'text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent'"
          title="Quản trị tài khoản"
        >
          <!-- Users Icon -->
          <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/>
            <circle cx="9" cy="7" r="4"/>
            <path d="M22 21v-2a4 4 0 0 0-3-3.87"/>
            <path d="M16 3.13a4 4 0 0 1 0 7.75"/>
          </svg>
          <span class="sidebar-label ml-3 truncate">Quản trị tài khoản</span>
        </router-link>

        <!-- Cổng thông tin (Landing) -->
        <router-link 
          to="/" 
          class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent"
          title="Cổng thông tin & Trang chủ"
        >
          <!-- Globe Icon -->
          <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <circle cx="12" cy="12" r="10"/>
            <line x1="2" x2="22" y1="12" y2="12"/>
            <path d="M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"/>
          </svg>
          <span class="sidebar-label ml-3 truncate flex-1">Cổng thông tin</span>
          <span class="sidebar-label ml-auto text-xs text-[var(--color-graphite-muted)] shrink-0">Hub</span>
        </router-link>

        <!-- Quy chế & Hướng dẫn AI Proctoring -->
        <button 
          @click="showGuidelinesModal = true"
          type="button"
          class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-xl transition-colors duration-150 font-medium text-sm text-left text-[var(--color-graphite-muted)] hover:bg-[var(--color-graphite-2)] hover:text-white active:bg-[var(--color-graphite-border)] border border-transparent cursor-pointer"
          title="Quy chế & Hướng dẫn AI"
        >
          <!-- Info Icon -->
          <svg aria-hidden="true" class="w-5 h-5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <circle cx="12" cy="12" r="10"/>
            <path d="M12 16v-4"/>
            <path d="M12 8h.01"/>
          </svg>
          <span class="sidebar-label ml-3 truncate flex-1">Quy chế & Hướng dẫn AI</span>
        </button>

      </nav>

      <!-- User Profile & Logout (Fixed-rail alignment) -->
      <div class="border-t border-[var(--color-graphite-border)] shrink-0 bg-[var(--color-graphite)] px-3 py-3 space-y-1.5">
        <!-- Profile Link -->
        <router-link 
          to="/profile" 
          class="flex items-center h-12 w-full pl-[6px] pr-2 rounded-xl hover:bg-[var(--color-graphite-2)] cursor-pointer transition-colors duration-150 group"
          :title="`${auth.fullName} (${isStaff ? 'Giám thị' : 'Thí sinh'})`"
        >
          <!-- User Avatar with Online Indicator (36px: 12+6 = 18px centered in 72px) -->
          <div class="relative shrink-0">
            <div 
              v-if="auth.avatarUrl"
              class="w-9 h-9 rounded-xl overflow-hidden border border-[var(--color-graphite-border)] group-hover:border-[var(--color-accent)] transition-colors duration-150"
            >
              <img :src="resolveMediaUrl(auth.avatarUrl)" :alt="auth.fullName" class="w-full h-full object-cover" />
            </div>
            <div 
              v-else 
              class="w-9 h-9 rounded-xl bg-[var(--color-graphite-2)] border border-[var(--color-graphite-border)] flex items-center justify-center text-white font-bold text-sm group-hover:bg-[var(--color-accent)] transition-colors duration-150"
            >
              {{ auth.fullName?.charAt(0) || 'U' }}
            </div>
            <!-- Online status dot -->
            <span class="absolute bottom-0 right-0 w-2.5 h-2.5 rounded-full bg-[var(--color-ok)] ring-2 ring-[var(--color-graphite)]"></span>
          </div>

          <!-- Profile Details -->
          <div class="sidebar-label flex-1 min-w-0 ml-2.5">
            <p class="text-sm font-semibold text-[var(--color-graphite-ink)] truncate leading-snug">
              {{ auth.fullName }}
            </p>
            <div class="flex items-center gap-1.5 mt-0.5">
              <span class="text-xs font-medium text-[var(--color-graphite-muted)]">
                {{ auth.role === 'Admin' ? 'Quản trị viên' : (auth.role === 'Teacher' ? 'Giám thị' : 'Thí sinh') }}
              </span>
            </div>
          </div>

          <!-- Chevron when expanded -->
          <svg aria-hidden="true" class="sidebar-label w-4 h-4 text-[var(--color-graphite-muted)] group-hover:text-white transition-colors duration-150 shrink-0 ml-1" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
          </svg>
        </router-link>

        <!-- Logout Button -->
        <button 
          @click="logout" 
          type="button"
          class="flex items-center h-10 w-full pl-[14px] pr-3 rounded-lg hover:bg-[var(--color-graphite-2)] hover:text-[var(--color-bad-border)] active:bg-[var(--color-graphite-border)] transition-colors duration-150 text-[var(--color-graphite-muted)] text-xs font-medium cursor-pointer group"
          title="Đăng xuất khỏi hệ thống"
        >
          <!-- LogOut Icon -->
          <svg aria-hidden="true" class="w-5 h-5 shrink-0 group-hover:text-[var(--color-bad-border)] transition-colors duration-150" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" />
          </svg>
          <span class="sidebar-label ml-3 truncate group-hover:text-[var(--color-bad-border)] transition-colors duration-150">Đăng xuất</span>
        </button>
      </div>
      </div>
    </aside>

    <!-- Overlay for Mobile Sidebar -->
    <div 
      v-if="isMobileMenuOpen" 
      @click="isMobileMenuOpen = false" 
      class="md:hidden fixed inset-0 bg-black/60 z-30 transition-opacity duration-150"
    ></div>

    <!-- Main Content Area (Lockstep margin-left transition matching sidebar width) -->
    <main 
      class="sidebar-main print:ml-0 flex-1 flex flex-col min-h-screen min-w-0 max-w-full w-full overflow-x-clip"
      :class="isCollapsed ? 'md:ml-[72px]' : 'md:ml-[272px]'"
    >
      <!-- Mobile Header -->
      <header class="print:hidden md:hidden h-16 bg-[var(--color-paper-card)] border-b border-[var(--color-rule)] flex items-center justify-between px-4 sticky top-0 z-20">
        <router-link 
          :to="dashboardRoute" 
          class="flex items-center gap-2.5 font-bold text-[var(--color-ink)]"
          :title="isStaff ? 'Về Bảng điều khiển Giám thị' : (auth.role === 'Student' ? 'Về Kỳ thi của tôi' : 'EduGuard AI Proctoring')"
        >
          <div class="w-8 h-8 rounded-lg bg-[var(--color-accent)] flex items-center justify-center text-white">
            <svg aria-hidden="true" class="w-4 h-4 text-white" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span class="font-bold text-base">EduGuard</span>
        </router-link>

        <button 
          @click="isMobileMenuOpen = !isMobileMenuOpen" 
          type="button"
          class="p-2 rounded-xl text-[var(--color-ink)] hover:bg-[var(--color-paper-2)] active:scale-95 transition-colors duration-150 cursor-pointer"
          aria-label="Chuyển đổi thanh điều hướng"
        >
          <svg aria-hidden="true" class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path v-if="!isMobileMenuOpen" stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
            <path v-else stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </header>

      <!-- Page Content Slot -->
      <div class="flex-1 p-3 sm:p-5 md:p-6 lg:p-8 overflow-x-clip w-full max-w-full min-w-0">
        <div class="max-w-7xl mx-auto space-y-6 sm:space-y-8 w-full min-w-0">
          <slot><router-view /></slot>
        </div>
      </div>
    </main>

    <!-- QUICK EXAM SELECTOR MODAL (TELEPORT) -->
    <Teleport to="body">
      <div 
        v-if="showExamPickerModal" 
        class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/60 transition-opacity duration-150"
        @click.self="showExamPickerModal = false"
      >
        <div class="bg-[var(--color-paper-card)] border border-[var(--color-rule)] rounded-2xl w-full max-w-2xl max-h-[85vh] flex flex-col overflow-hidden text-[var(--color-ink)]">
          <!-- Modal Header -->
          <div class="p-5 border-b border-[var(--color-rule)] flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div 
                class="w-10 h-10 rounded-lg flex items-center justify-center"
                :class="pickerTarget === 'live' ? 'bg-[var(--color-ok-soft)] text-[var(--color-ok)] border border-[var(--color-ok-border)]' : 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]'"
              >
                <svg aria-hidden="true" v-if="pickerTarget === 'live'" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="m22 8-6 4 6 4V8Z"/>
                  <rect width="14" height="12" x="2" y="6" rx="2" ry="2"/>
                </svg>
                <svg aria-hidden="true" v-else class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M3 3v18h18"/>
                  <path d="M18 17V9"/>
                  <path d="M13 17V5"/>
                  <path d="M8 17v-3"/>
                </svg>
              </div>
              <div>
                <h3 class="text-base font-bold text-[var(--color-ink)]">
                  {{ pickerTarget === 'live' ? 'Chọn phòng thi giám sát trực tiếp' : 'Chọn đề thi xem báo cáo & phổ điểm' }}
                </h3>
                <p class="text-xs text-[var(--color-muted)] mt-0.5">
                  {{ pickerTarget === 'live' ? 'Theo dõi camera, màn hình và cảnh báo AI theo thời gian thực' : 'Xem bảng điểm, phổ điểm chuẩn và phân tích câu hỏi CTT' }}
                </p>
              </div>
            </div>

            <button 
              @click="showExamPickerModal = false" 
              class="w-8 h-8 rounded-lg flex items-center justify-center text-[var(--color-muted)] hover:text-[var(--color-ink)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer"
              aria-label="Đóng bảng chọn ca thi"
            >
              <svg aria-hidden="true" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>

          <!-- Search & Quick Filter Bar in Modal -->
          <div class="px-5 pt-3.5 pb-3 border-b border-zinc-100 bg-white space-y-2.5">
            <div class="relative">
              <svg aria-hidden="true" class="w-4 h-4 text-zinc-400 absolute left-3.5 top-1/2 -translate-y-1/2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
              </svg>
              <input 
                v-model="examSearchQuery" 
                type="text" 
                placeholder="Tìm theo tên đề thi, mã lớp hoặc mã PIN…" 
                class="w-full bg-zinc-50 border border-zinc-200 text-sm text-[var(--color-ink)] placeholder-zinc-400 rounded-xl pl-10 pr-9 py-2.5 focus:outline-none focus:bg-white focus:border-[var(--color-focus)] focus:ring-2 focus:ring-[var(--color-accent-soft)] transition-all duration-150"
              />
              <button
                v-if="examSearchQuery"
                @click="examSearchQuery = ''"
                type="button"
                aria-label="Xóa từ khóa"
                class="absolute right-2.5 top-1/2 -translate-y-1/2 w-5 h-5 rounded-full text-zinc-400 hover:text-zinc-700 hover:bg-zinc-100 flex items-center justify-center text-xs cursor-pointer"
              >
                ×
              </button>
            </div>

            <div class="flex flex-wrap items-center gap-1.5">
              <button
                type="button"
                @click="pickerStatusFilter = 'all'"
                class="px-3 py-1 rounded-lg text-xs font-semibold transition-colors cursor-pointer"
                :class="pickerStatusFilter === 'all' ? 'bg-zinc-900 text-white' : 'bg-zinc-100 text-zinc-600 hover:bg-zinc-200'"
              >
                Tất cả ({{ examsList.length }})
              </button>
              <button
                type="button"
                @click="pickerStatusFilter = 'open'"
                class="px-3 py-1 rounded-lg text-xs font-semibold transition-colors cursor-pointer"
                :class="pickerStatusFilter === 'open' ? 'bg-emerald-600 text-white' : 'bg-zinc-100 text-zinc-600 hover:bg-zinc-200'"
              >
                Đang mở ({{ openPickerExamsCount }})
              </button>
              <button
                v-if="livePickerExamsCount > 0"
                type="button"
                @click="pickerStatusFilter = 'active'"
                class="px-3 py-1 rounded-lg text-xs font-semibold transition-colors inline-flex items-center gap-1.5 cursor-pointer"
                :class="pickerStatusFilter === 'active' ? 'bg-emerald-600 text-white' : 'bg-emerald-50 text-emerald-700 hover:bg-emerald-100'"
              >
                <span class="w-1.5 h-1.5 rounded-full" :class="pickerStatusFilter === 'active' ? 'bg-white' : 'bg-emerald-500 animate-pulse'"></span>
                Có SV đang thi ({{ livePickerExamsCount }})
              </button>
            </div>
          </div>

          <!-- Exam List Body -->
          <div class="flex-1 overflow-y-auto px-5 py-4 bg-zinc-50/70 custom-scrollbar min-h-[260px]">
            <div v-if="isLoadingExams" class="flex flex-col items-center justify-center py-12 text-[var(--color-muted)] space-y-3">
              <svg aria-hidden="true" class="w-7 h-7 animate-spin text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
              </svg>
              <span class="text-sm">Đang tải danh sách đề thi của bạn…</span>
            </div>

            <div v-else-if="filteredPickerExams.length === 0" class="text-center py-12 bg-white border border-zinc-200 rounded-2xl">
              <div class="w-12 h-12 rounded-2xl bg-[var(--color-paper-2)] flex items-center justify-center text-[var(--color-muted)] mx-auto mb-3">
                <svg aria-hidden="true" class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
              </div>
              <p class="text-[var(--color-ink)] font-semibold text-sm">Không tìm thấy ca thi phù hợp</p>
              <p class="text-[var(--color-muted)] text-xs mt-1">Thử đổi bộ lọc hoặc tạo một đề thi mới.</p>
              <router-link 
                to="/teacher/create-exam" 
                @click="showExamPickerModal = false"
                class="inline-flex items-center gap-2 mt-4 px-4 py-2 bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] active:scale-95 text-white text-xs font-semibold rounded-xl transition-colors duration-150 cursor-pointer"
              >
                + Tạo đề thi mới
              </router-link>
            </div>

            <!-- Elevated White Exam Cards -->
            <div v-else class="space-y-2.5">
              <div
                v-for="exam in filteredPickerExams"
                :key="exam.id"
                @click="navigateFromPicker(exam.id)"
                class="group bg-white border border-zinc-200/90 hover:border-[var(--color-accent)] hover:shadow-md rounded-2xl p-3.5 cursor-pointer transition-all duration-150 flex items-center justify-between gap-3.5"
              >
                <div class="flex items-center gap-3.5 min-w-0 flex-1">
                  <!-- Left Visual Anchor Tile -->
                  <div
                    class="w-11 h-11 rounded-xl shrink-0 flex flex-col items-center justify-center border transition-colors"
                    :class="
                      (exam.activeSessionsCount || 0) > 0
                        ? 'bg-emerald-50 border-emerald-200 text-emerald-700'
                        : pickerTarget === 'live'
                          ? 'bg-zinc-100 border-zinc-200 text-zinc-600 group-hover:bg-emerald-50 group-hover:border-emerald-200 group-hover:text-emerald-700'
                          : 'bg-[var(--color-accent-soft)] border-[var(--color-accent-border)] text-[var(--color-accent)]'
                    "
                  >
                    <template v-if="(exam.activeSessionsCount || 0) > 0">
                      <span class="w-2 h-2 rounded-full bg-emerald-500 animate-pulse"></span>
                      <span class="text-[9px] font-black uppercase tracking-wider mt-0.5">LIVE</span>
                    </template>
                    <svg v-else-if="pickerTarget === 'live'" aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                      <path d="m22 8-6 4 6 4V8Z"/>
                      <rect width="14" height="12" x="2" y="6" rx="2" ry="2"/>
                    </svg>
                    <svg v-else aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                      <path d="M3 3v18h18"/>
                      <path d="M18 17V9"/>
                      <path d="M13 17V5"/>
                      <path d="M8 17v-3"/>
                    </svg>
                  </div>

                  <div class="min-w-0 flex-1">
                    <div class="flex items-center gap-2 flex-wrap">
                      <h4 class="text-[15px] font-bold text-zinc-900 group-hover:text-[var(--color-accent)] transition-colors truncate">
                        {{ exam.title }}
                      </h4>
                      <span
                        class="px-2 py-0.5 rounded-full text-[11px] font-semibold border shrink-0"
                        :class="getExamTimeStatus(exam).badgeClass"
                      >
                        {{ getExamTimeStatus(exam).label }}
                      </span>
                      <span
                        v-if="exam.courseClassCode"
                        class="px-2 py-0.5 rounded-md text-[11px] font-semibold bg-zinc-100 text-zinc-700 shrink-0"
                      >
                        {{ exam.courseClassCode }}
                      </span>
                    </div>

                    <div class="flex items-center gap-2 flex-wrap mt-1.5 text-xs text-zinc-500">
                      <span class="font-mono text-[11px] font-bold text-zinc-800 bg-zinc-100 px-2 py-0.5 rounded-md">
                        PIN: {{ exam.accessCode }}
                      </span>
                      <span class="text-zinc-300">•</span>
                      <span class="num font-medium">{{ exam.durationMinutes }} phút</span>
                      <span class="text-zinc-300">•</span>
                      <span class="num font-medium">{{ exam.questions?.length ?? 0 }} câu hỏi</span>
                      <span class="text-zinc-300">•</span>
                      <span
                        v-if="(exam.activeSessionsCount || 0) > 0"
                        class="font-semibold text-emerald-700 num"
                      >
                        {{ exam.activeSessionsCount }} SV đang thi
                      </span>
                      <span v-else class="num">
                        {{ exam.sessionsCount ?? 0 }} lượt thi
                      </span>
                    </div>
                  </div>
                </div>

                <!-- Prominent Action Button -->
                <span
                  class="shrink-0 px-3.5 py-2 rounded-xl text-xs font-bold inline-flex items-center gap-1.5 transition-all duration-150 whitespace-nowrap shadow-2xs"
                  :class="
                    pickerTarget === 'live'
                      ? 'bg-emerald-600 text-white group-hover:bg-emerald-700'
                      : 'bg-zinc-900 text-white group-hover:bg-[var(--color-accent)]'
                  "
                >
                  <span>{{ pickerTarget === 'live' ? 'Giám sát' : 'Mở báo cáo' }}</span>
                  <svg aria-hidden="true" class="w-3.5 h-3.5 group-hover:translate-x-0.5 transition-transform duration-150" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
                  </svg>
                </span>
              </div>
            </div>
          </div>

          <!-- Modal Footer -->
          <div class="px-5 py-3.5 bg-zinc-50/80 border-t border-zinc-100 flex items-center justify-between text-xs text-zinc-500">
            <span>
              Hiển thị <strong class="text-zinc-800 num">{{ filteredPickerExams.length }}</strong> / <span class="num">{{ examsList.length }}</span> đề thi
            </span>
            <div class="flex items-center gap-2">
              <router-link
                to="/teacher/create-exam"
                @click="showExamPickerModal = false"
                class="px-3 py-1.5 rounded-lg text-zinc-600 hover:text-zinc-900 hover:bg-zinc-200/60 font-medium transition-colors"
              >
                + Tạo đề mới
              </router-link>
              <button 
                @click="showExamPickerModal = false" 
                class="px-3.5 py-1.5 rounded-lg bg-white border border-zinc-200 text-zinc-700 hover:bg-zinc-100 font-semibold transition-colors cursor-pointer"
              >
                Đóng
              </button>
            </div>
          </div>
        </div>
      </div>
    </Teleport>

    <!-- AI PROCTORING GUIDELINES MODAL (TELEPORT) -->
    <Teleport to="body">
      <div 
        v-if="showGuidelinesModal" 
        class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/60 transition-opacity duration-150"
        @click.self="showGuidelinesModal = false"
      >
        <div class="bg-[var(--color-paper-card)] border border-[var(--color-rule)] rounded-2xl w-full max-w-3xl max-h-[90vh] flex flex-col overflow-hidden text-[var(--color-ink)]">
          <!-- Modal Header -->
          <div class="p-5 border-b border-[var(--color-rule)] flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div class="w-10 h-10 rounded-xl bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] flex items-center justify-center">
                <!-- BookOpen Icon -->
                <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"/>
                  <path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"/>
                </svg>
              </div>
              <div>
                <h3 class="text-base font-bold text-[var(--color-ink)]">Quy chế phòng thi AI & Tiêu chuẩn EduGuard</h3>
                <p class="text-xs text-[var(--color-muted)] mt-0.5">Hướng dẫn dành cho Cán bộ coi thi và Thí sinh tham gia kỳ thi trực tuyến</p>
              </div>
            </div>

            <button 
              @click="showGuidelinesModal = false" 
              class="w-8 h-8 rounded-lg flex items-center justify-center text-[var(--color-muted)] hover:text-[var(--color-ink)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer"
              aria-label="Đóng quy chế phòng thi"
            >
              <svg aria-hidden="true" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>

          <!-- Guidelines Content (Scrollable) -->
          <div class="flex-1 overflow-y-auto p-6 space-y-6 custom-scrollbar text-sm leading-relaxed">
            
            <!-- Section 1: Nhận diện khuôn mặt & Camera -->
            <div class="bg-[var(--color-paper-2)] p-4 rounded-xl border border-[var(--color-rule)]">
              <h4 class="text-sm font-bold text-[var(--color-ink)] flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-[var(--color-accent-soft)] text-[var(--color-accent)] flex items-center justify-center text-xs font-bold num">1</span>
                Khuôn mặt & Góc đặt Camera
              </h4>
              <ul class="list-disc list-inside text-[var(--color-ink-2)] space-y-1.5 text-xs sm:text-sm pl-1">
                <li>Thí sinh phải ngồi thẳng, giữ khuôn mặt ở chính giữa khung hình webcam suốt quá trình làm bài.</li>
                <li>Không đeo kính đen, khẩu trang, nón hoặc che khuất các điểm đặc trưng mắt, mũi, miệng.</li>
                <li>Hệ thống áp dụng mạng nơ-ron <strong>SSD Mobilenet V1 (Face-API)</strong> đối chiếu vector đặc trưng với ảnh thẻ gốc (dung sai Euclidean &lt; 0.50).</li>
                <li>Đảm bảo đủ ánh sáng, tránh ngược sáng hoặc nguồn sáng chói sau lưng gây tối khuôn mặt.</li>
              </ul>
            </div>

            <!-- Section 2: Hành vi bất thường bị AI cảnh báo -->
            <div class="bg-[var(--color-paper-2)] p-4 rounded-xl border border-[var(--color-rule)]">
              <h4 class="text-sm font-bold text-[var(--color-ink)] flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-[var(--color-bad-soft)] text-[var(--color-bad)] flex items-center justify-center text-xs font-bold num">2</span>
                Hành vi gian lận bị AI ghi nhận tự động
              </h4>
              <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs mt-3">
                <div class="p-3 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)]">
                  <p class="font-bold text-[var(--color-bad)] mb-1">Quay mặt đi hướng khác</p>
                  <p class="text-[var(--color-muted)]">Ngoảnh mặt sang trái/phải hoặc cúi xuống quá 3 giây liên tục sẽ bị tính 1 lần cảnh báo.</p>
                </div>
                <div class="p-3 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)]">
                  <p class="font-bold text-[var(--color-bad)] mb-1">Rời khỏi khung hình</p>
                  <p class="text-[var(--color-muted)]">Không phát hiện khuôn mặt trong camera quá 2 giây sẽ kích hoạt chụp bằng chứng tự động.</p>
                </div>
                <div class="p-3 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)]">
                  <p class="font-bold text-[var(--color-bad)] mb-1">Nhiều người trong phòng</p>
                  <p class="text-[var(--color-muted)]">Phát hiện từ 2 khuôn mặt trở lên trong cùng khung hình lập tức báo cờ đỏ lên Giám thị.</p>
                </div>
                <div class="p-3 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)]">
                  <p class="font-bold text-[var(--color-bad)] mb-1">Thiết bị lạ & Điện thoại</p>
                  <p class="text-[var(--color-muted)]">Phát hiện hành vi sử dụng điện thoại di động, tài liệu ghi chép hoặc tai nghe không phép.</p>
                </div>
              </div>
            </div>

            <!-- Section 3: Giám sát trình duyệt & Màn hình -->
            <div class="bg-[var(--color-paper-2)] p-4 rounded-xl border border-[var(--color-rule)]">
              <h4 class="text-sm font-bold text-[var(--color-ink)] flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-[var(--color-warn-soft)] text-[var(--color-warn)] flex items-center justify-center text-xs font-bold num">3</span>
                Giám sát môi trường trình duyệt (Full-screen Guard)
              </h4>
              <ul class="list-disc list-inside text-[var(--color-ink-2)] space-y-1.5 text-xs sm:text-sm pl-1">
                <li>Bắt buộc duy trì chế độ <strong>Toàn màn hình (Full-screen)</strong>. Khi bấm Esc hoặc thoát ra sẽ bị ghi nhật ký vi phạm.</li>
                <li>Nghiêm cấm chuyển tab, chuyển cửa sổ hoặc mở phần mềm khác (Page Visibility API theo dõi liên tục).</li>
                <li>Vô hiệu hóa thao tác sao chép, dán (Copy / Paste) và mở Developer Tools (F12).</li>
              </ul>
            </div>

            <!-- Section 4: Đo lường tâm trắc học CTT -->
            <div class="bg-[var(--color-paper-2)] p-4 rounded-xl border border-[var(--color-rule)]">
              <h4 class="text-sm font-bold text-[var(--color-ink)] flex items-center gap-2 mb-2">
                <span class="w-6 h-6 rounded-lg bg-[var(--color-ok-soft)] text-[var(--color-ok)] flex items-center justify-center text-xs font-bold num">4</span>
                Hệ thống Đo lường CTT (Classical Test Theory)
              </h4>
              <p class="text-xs sm:text-sm text-[var(--color-ink-2)] mb-2">
                Sau khi kết thúc ca thi, hệ thống tự động phân tích độ giá trị của đề thi theo chuẩn đo lường khảo thí:
              </p>
              <div class="grid grid-cols-1 sm:grid-cols-3 gap-2.5 text-xs">
                <div class="p-2.5 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)]">
                  <span class="font-semibold text-[var(--color-ok)]">Độ khó (p-value)</span>
                  <p class="text-[var(--color-muted)] text-[11px] mt-0.5">Tỷ lệ thí sinh trả lời đúng: [0.25 - 0.75] là câu hỏi đạt chuẩn phân hóa.</p>
                </div>
                <div class="p-2.5 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)]">
                  <span class="font-semibold text-[var(--color-accent)]">Độ phân biệt (D-index)</span>
                  <p class="text-[var(--color-muted)] text-[11px] mt-0.5">D &ge; 0.40: Rất tốt; D &lt; 0.20: Cần chỉnh sửa hoặc loại bỏ câu hỏi.</p>
                </div>
                <div class="p-2.5 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)]">
                  <span class="font-semibold text-[var(--color-ink)]">Tương quan (r-pbis)</span>
                  <p class="text-[var(--color-muted)] text-[11px] mt-0.5">Đo lường mức độ câu hỏi đóng góp vào tổng điểm toàn bài thi.</p>
                </div>
              </div>
            </div>

          </div>

          <!-- Modal Footer -->
          <div class="p-4 bg-[var(--color-paper-2)] border-t border-[var(--color-rule)] flex items-center justify-end">
            <button 
              @click="showGuidelinesModal = false" 
              class="px-5 py-2 bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] active:scale-95 text-white text-xs font-semibold rounded-xl transition-colors duration-150 cursor-pointer"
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
import api, { resolveMediaUrl } from '../api/axios'

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
const toast = useToast()

// Điều hướng thông minh về Bảng điều khiển chính theo Role
const isStaff = computed(() => auth.role === 'Teacher' || auth.role === 'Admin')
const isAdmin = computed(() => auth.role === 'Admin')

const dashboardRoute = computed(() => {
  if (isStaff.value) return '/teacher'
  if (auth.role === 'Student') return '/student'
  return '/'
})

// Sidebar State: Mobile open + Desktop collapse
const isMobileMenuOpen = ref(false)
const isCollapsed = ref(localStorage.getItem('edu_sidebar_collapsed') === 'true')

const toggleCollapse = () => {
  isCollapsed.value = !isCollapsed.value
  localStorage.setItem('edu_sidebar_collapsed', isCollapsed.value ? 'true' : 'false')
}

const handleBrandClick = () => {
  if (isCollapsed.value && window.innerWidth >= 768) {
    toggleCollapse()
    return
  }
  router.push(dashboardRoute.value)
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
  if (!isStaff.value) return
  try {
    const res = await api.get('/CheatingLog/count')
    const count = res.data?.totalCheating ?? res.data?.TotalCheating ?? 0
    violationCount.value = Number(count) || 0
  } catch {
    try {
      const fallback = await api.get('/CheatingLog')
      violationCount.value = Array.isArray(fallback.data) ? fallback.data.length : 0
    } catch {
      // Silently continue
    }
  }
}

// Quick Exam Picker Modal (for Live Proctoring & CTT Reports)
const showExamPickerModal = ref(false)
const pickerTarget = ref<'live' | 'leaderboard'>('live')
const examsList = ref<any[]>([])
const isLoadingExams = ref(false)
const examSearchQuery = ref('')
const pickerStatusFilter = ref<'all' | 'open' | 'active'>('all')

const getExamTimeStatus = (exam: any) => {
  const now = Date.now()
  const start = exam.startTime ? new Date(exam.startTime).getTime() : 0
  const end = exam.endTime ? new Date(exam.endTime).getTime() : 0
  if (start && now < start) {
    return { key: 'upcoming', label: 'Sắp mở', badgeClass: 'bg-amber-50 text-amber-700 border-amber-200' }
  }
  if (end && now > end) {
    return { key: 'closed', label: 'Đã đóng', badgeClass: 'bg-zinc-100 text-zinc-600 border-zinc-200' }
  }
  return { key: 'open', label: 'Đang mở', badgeClass: 'bg-emerald-50 text-emerald-700 border-emerald-200' }
}

const openPickerExamsCount = computed(() =>
  examsList.value.filter(e => getExamTimeStatus(e).key === 'open').length
)

const livePickerExamsCount = computed(() =>
  examsList.value.filter(e => (e.activeSessionsCount || 0) > 0).length
)

const openExamPicker = async (target: 'live' | 'leaderboard') => {
  pickerTarget.value = target
  examSearchQuery.value = ''
  pickerStatusFilter.value = 'all'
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
  let list = examsList.value
  if (pickerStatusFilter.value === 'open') {
    list = list.filter(e => getExamTimeStatus(e).key === 'open')
  } else if (pickerStatusFilter.value === 'active') {
    list = list.filter(e => (e.activeSessionsCount || 0) > 0)
  }
  if (!examSearchQuery.value.trim()) return list
  const q = examSearchQuery.value.toLowerCase().trim()
  return list.filter(e => 
    (e.title && e.title.toLowerCase().includes(q)) || 
    (e.accessCode && String(e.accessCode).toLowerCase().includes(q)) ||
    (e.courseClassCode && e.courseClassCode.toLowerCase().includes(q))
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
/* Synchronized Butter-Smooth Sidebar Collapse / Expand System */
.sidebar-shell {
  transition:
    width 300ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 300ms cubic-bezier(0.22, 1, 0.36, 1);
  will-change: width, transform;
}

.sidebar-main {
  transition: margin-left 300ms cubic-bezier(0.22, 1, 0.36, 1);
  will-change: margin-left;
}

.sidebar-collapse-btn {
  opacity: 1;
  transform: scale(1);
  overflow: hidden;
  transition:
    opacity 180ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 220ms cubic-bezier(0.22, 1, 0.36, 1),
    width 260ms cubic-bezier(0.22, 1, 0.36, 1),
    background-color 150ms ease,
    color 150ms ease;
}

.sidebar-logo-shield,
.sidebar-logo-expand {
  transition:
    opacity 180ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 200ms cubic-bezier(0.22, 1, 0.36, 1);
}

.sidebar-logo-expand {
  opacity: 0;
  transform: scale(0.75);
}

.sidebar-label {
  white-space: nowrap;
  overflow: hidden;
  max-width: 190px;
  opacity: 1;
  transform: translateX(0);
  transition:
    opacity 180ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 260ms cubic-bezier(0.22, 1, 0.36, 1),
    max-width 280ms cubic-bezier(0.22, 1, 0.36, 1),
    margin-left 280ms cubic-bezier(0.22, 1, 0.36, 1);
}

.sidebar-section-title {
  opacity: 1;
  transform: translateX(0);
  transition:
    opacity 180ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 240ms cubic-bezier(0.22, 1, 0.36, 1);
}

.sidebar-section-rule {
  opacity: 0;
  transform: scaleX(0.4);
  transition:
    opacity 220ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 260ms cubic-bezier(0.22, 1, 0.36, 1);
}

.sidebar-collapsed-badge {
  opacity: 0;
  transform: scale(0.6);
  pointer-events: none;
  transition:
    opacity 180ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 220ms cubic-bezier(0.22, 1, 0.36, 1);
}

/* Collapse visuals apply ONLY on desktop (>=768px); mobile drawer always stays expanded */
@media (min-width: 768px) {
  .sidebar-collapsed .sidebar-label {
    opacity: 0;
    transform: translateX(-6px);
    max-width: 0;
    margin-left: 0;
    padding-left: 0;
    padding-right: 0;
    border-width: 0;
    pointer-events: none;
  }

  .sidebar-collapsed .sidebar-collapse-btn {
    opacity: 0;
    width: 0;
    min-width: 0;
    padding: 0;
    margin: 0;
    transform: scale(0.75);
    pointer-events: none;
  }

  .sidebar-collapsed .group:hover .sidebar-logo-shield {
    opacity: 0;
    transform: scale(0.8);
  }

  .sidebar-collapsed .group:hover .sidebar-logo-expand {
    opacity: 1;
    transform: scale(1);
  }

  .sidebar-collapsed .sidebar-section-title {
    opacity: 0;
    transform: translateX(-6px);
    pointer-events: none;
  }

  .sidebar-collapsed .sidebar-section-rule {
    opacity: 1;
    transform: scaleX(1);
  }

  .sidebar-collapsed .sidebar-collapsed-badge {
    opacity: 1;
    transform: scale(1);
  }
}

@media (prefers-reduced-motion: reduce) {
  .sidebar-shell,
  .sidebar-main,
  .sidebar-collapse-btn,
  .sidebar-logo-shield,
  .sidebar-logo-expand,
  .sidebar-label,
  .sidebar-section-title,
  .sidebar-section-rule,
  .sidebar-collapsed-badge {
    transition: none !important;
  }
}

.sidebar-nav-scroll {
  scrollbar-width: none;
  -ms-overflow-style: none;
}
.sidebar-nav-scroll::-webkit-scrollbar {
  display: none;
  width: 0;
  height: 0;
}

.custom-scrollbar {
  scrollbar-width: thin;
  scrollbar-color: var(--color-graphite-border) transparent;
}
.custom-scrollbar::-webkit-scrollbar { width: 5px; height: 0px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background-color: var(--color-graphite-border); border-radius: 10px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background-color: var(--color-graphite-2); }
</style>
