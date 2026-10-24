<template>
  <div class="min-h-screen bg-[#090b11] font-sans selection:bg-blue-600 selection:text-white text-zinc-100 flex flex-col overflow-x-hidden relative">
    
    <!-- Ambient Background Lighting -->
    <div class="fixed inset-0 pointer-events-none z-0">
      <div class="absolute -top-32 -left-32 w-96 h-96 bg-blue-600/10 rounded-full blur-3xl"></div>
      <div class="absolute top-1/4 -right-32 w-96 h-96 bg-indigo-600/10 rounded-full blur-3xl"></div>
      <div class="absolute -bottom-32 left-1/3 w-96 h-96 bg-amber-500/5 rounded-full blur-3xl"></div>
    </div>

    <!-- 1. Top Navigation Bar (VGSZone Hub Style - Balanced & Crisp) -->
    <header class="sticky top-0 z-50 bg-[#0d0f18]/90 backdrop-blur-md border-b border-zinc-800/80 transition-all">
      <div class="max-w-[1400px] mx-auto px-4 sm:px-6 lg:px-8 h-16 sm:h-[72px] flex items-center justify-between gap-4 relative z-10">
        
        <!-- Logo & Branding -->
        <div class="flex items-center gap-3 shrink-0 cursor-pointer" @click="activeTab = 'hub'">
          <div class="w-10 h-10 rounded-xl bg-gradient-to-tr from-blue-700 to-indigo-500 flex items-center justify-center text-white shadow-lg shadow-blue-600/30">
            <!-- Shield with AI Chip Icon -->
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <div>
            <div class="flex items-center gap-2">
              <span class="font-black text-xl tracking-tight text-white">EduGuard</span>
              <span class="hidden sm:inline-flex text-[10px] font-extrabold uppercase tracking-wider px-2 py-0.5 rounded bg-blue-500/20 text-blue-400 border border-blue-500/30">
                AI Proctoring
              </span>
            </div>
            <p class="text-[10px] font-medium text-zinc-400 hidden xl:block -mt-0.5 uppercase tracking-wider">Hệ thống khảo thí &amp; giám sát trực tuyến</p>
          </div>
        </div>

        <!-- Center Pill Navigation Bar (NO PAGE SCROLLING - Switches Views Instantly) -->
        <nav class="hidden lg:flex items-center gap-1 bg-[#141724] p-1.5 rounded-full border border-zinc-800/80 shadow-inner">
          <button 
            @click="activeTab = 'hub'" 
            class="px-4 py-1.5 text-xs xl:text-sm font-semibold rounded-full transition-all cursor-pointer whitespace-nowrap"
            :class="activeTab === 'hub' ? 'bg-[#22283a] text-white shadow-xs font-bold' : 'text-zinc-400 hover:text-white hover:bg-zinc-800/50'"
          >
            Tổng quan
          </button>

          <button 
            @click="activeTab = 'exam'" 
            class="px-4 py-1.5 text-xs xl:text-sm font-semibold rounded-full transition-all cursor-pointer whitespace-nowrap flex items-center gap-1.5"
            :class="activeTab === 'exam' ? 'bg-[#22283a] text-blue-400 shadow-xs font-bold' : 'text-zinc-400 hover:text-white hover:bg-zinc-800/50'"
          >
            <span class="w-2 h-2 rounded-full bg-emerald-500 animate-pulse"></span>
            <span>Phòng thi AI</span>
          </button>

          <button 
            @click="activeTab = 'ctt'" 
            class="px-4 py-1.5 text-xs xl:text-sm font-semibold rounded-full transition-all cursor-pointer whitespace-nowrap"
            :class="activeTab === 'ctt' ? 'bg-[#22283a] text-white shadow-xs font-bold' : 'text-zinc-400 hover:text-white hover:bg-zinc-800/50'"
          >
            Đo lường CTT
          </button>

          <button 
            @click="activeTab = 'leaderboard'" 
            class="px-4 py-1.5 text-xs xl:text-sm font-semibold rounded-full transition-all cursor-pointer whitespace-nowrap"
            :class="activeTab === 'leaderboard' ? 'bg-[#22283a] text-amber-400 shadow-xs font-bold' : 'text-zinc-400 hover:text-white hover:bg-zinc-800/50'"
          >
            Bảng vàng
          </button>

          <button 
            @click="activeTab = 'logs'" 
            class="px-4 py-1.5 text-xs xl:text-sm font-semibold rounded-full transition-all cursor-pointer whitespace-nowrap"
            :class="activeTab === 'logs' ? 'bg-[#22283a] text-rose-400 shadow-xs font-bold' : 'text-zinc-400 hover:text-white hover:bg-zinc-800/50'"
          >
            Nhật ký vi phạm
          </button>

          <button 
            @click="activeTab = 'faq'" 
            class="px-4 py-1.5 text-xs xl:text-sm font-semibold rounded-full transition-all cursor-pointer whitespace-nowrap"
            :class="activeTab === 'faq' ? 'bg-[#22283a] text-white shadow-xs font-bold' : 'text-zinc-400 hover:text-white hover:bg-zinc-800/50'"
          >
            Quy chế &amp; FAQ
          </button>
        </nav>

        <!-- Right Action Buttons -->
        <div class="flex items-center gap-3 shrink-0">
          <!-- Search Button -->
          <button 
            @click="isSearchOpen = !isSearchOpen"
            class="w-9 h-9 rounded-full bg-[#161a29] border border-zinc-800 flex items-center justify-center text-zinc-400 hover:text-white hover:border-zinc-700 transition-colors cursor-pointer"
            title="Tìm kiếm ca thi / môn học"
          >
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
            </svg>
          </button>

          <!-- Authenticated State -->
          <template v-if="auth.token">
            <div class="hidden sm:flex items-center gap-2 pl-2">
              <span class="text-xs font-bold text-zinc-300 bg-[#161a29] px-3 py-1.5 rounded-full border border-zinc-800 inline-flex items-center gap-1.5">
                <span class="w-2 h-2 rounded-full bg-emerald-500"></span>
                <span>{{ auth.fullName || (auth.role === 'Teacher' ? 'Giám thị' : 'Thí sinh') }}</span>
              </span>
            </div>

            <router-link 
              :to="auth.role === 'Teacher' || auth.role === 'Admin' ? '/teacher' : '/student'" 
              class="inline-flex items-center justify-center px-4 py-2 text-xs sm:text-sm font-bold rounded-full text-white bg-blue-600 hover:bg-blue-500 shadow-md shadow-blue-600/30 transition-all cursor-pointer gap-1.5 whitespace-nowrap"
            >
              <span>{{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}</span>
              <svg class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M5 12h14"/>
                <path d="m12 5 7 7-7 7"/>
              </svg>
            </router-link>
          </template>

          <!-- Guest State -->
          <template v-else>
            <router-link 
              to="/login" 
              class="text-xs sm:text-sm font-semibold text-zinc-300 hover:text-white px-3 py-1.5 rounded-full hover:bg-zinc-800/60 transition-colors cursor-pointer whitespace-nowrap"
            >
              Đăng nhập
            </router-link>
            
            <router-link 
              to="/register" 
              class="inline-flex items-center justify-center px-4 sm:px-5 py-2 text-xs sm:text-sm font-bold rounded-full text-white bg-blue-600 hover:bg-blue-500 shadow-md shadow-blue-600/30 active:scale-95 transition-all cursor-pointer gap-1.5 whitespace-nowrap group"
            >
              <span>Tạo tài khoản</span>
              <svg class="w-4 h-4 group-hover:translate-x-0.5 transition-transform" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M14 5l7 7m0 0l-7 7m7-7H3" />
              </svg>
            </router-link>
          </template>

          <!-- Mobile Hamburger -->
          <button 
            @click="isMobileMenuOpen = !isMobileMenuOpen"
            class="lg:hidden p-2 rounded-xl bg-[#161a29] text-zinc-400 hover:text-white border border-zinc-800 transition-colors"
          >
            <svg v-if="!isMobileMenuOpen" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
            </svg>
            <svg v-else class="w-5 h-5 text-blue-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>
      </div>

      <!-- Search Bar Dropdown -->
      <div v-if="isSearchOpen" class="bg-[#121522] border-b border-zinc-800 px-4 py-3 animate-fadeIn">
        <div class="max-w-2xl mx-auto flex items-center gap-2">
          <input 
            v-model="searchQuery" 
            type="text" 
            placeholder="Tìm kiếm môn thi, mã ca thi, MSSV hoặc quy chế..." 
            class="w-full bg-[#181c2e] border border-zinc-700 rounded-full px-4 py-2 text-sm text-white placeholder-zinc-500 focus:outline-hidden focus:border-blue-500"
          />
          <button 
            @click="activeTab = 'exam'; isSearchOpen = false"
            class="px-4 py-2 bg-blue-600 hover:bg-blue-500 text-white rounded-full text-xs font-bold shrink-0 cursor-pointer"
          >
            Tìm phòng thi
          </button>
        </div>
      </div>

      <!-- Mobile Dropdown Navigation -->
      <div v-if="isMobileMenuOpen" class="lg:hidden bg-[#0d0f18] border-b border-zinc-800 px-6 py-4 space-y-2">
        <button @click="activeTab = 'hub'; isMobileMenuOpen = false" class="w-full text-left py-2 text-sm font-semibold text-zinc-300 hover:text-blue-400">✨ Tổng quan</button>
        <button @click="activeTab = 'exam'; isMobileMenuOpen = false" class="w-full text-left py-2 text-sm font-semibold text-zinc-300 hover:text-blue-400">🎥 Phòng thi AI Live</button>
        <button @click="activeTab = 'ctt'; isMobileMenuOpen = false" class="w-full text-left py-2 text-sm font-semibold text-zinc-300 hover:text-blue-400">📊 Đo lường CTT</button>
        <button @click="activeTab = 'leaderboard'; isMobileMenuOpen = false" class="w-full text-left py-2 text-sm font-semibold text-zinc-300 hover:text-blue-400">🏆 Bảng vàng điểm thi</button>
        <button @click="activeTab = 'logs'; isMobileMenuOpen = false" class="w-full text-left py-2 text-sm font-semibold text-zinc-300 hover:text-blue-400">📋 Nhật ký vi phạm</button>
        <button @click="activeTab = 'faq'; isMobileMenuOpen = false" class="w-full text-left py-2 text-sm font-semibold text-zinc-300 hover:text-blue-400">❓ Quy chế &amp; FAQ</button>
      </div>
    </header>

    <!-- MAIN PORTAL CONTENT AREA -->
    <main class="max-w-[1400px] mx-auto px-4 sm:px-6 lg:px-8 py-7 w-full flex-1 relative z-10">

      <!-- ======================================================== -->
      <!-- TAB 1: HUB VIEW (Balanced, Clean, VGSZone Proportions) -->
      <!-- ======================================================== -->
      <div v-if="activeTab === 'hub'" class="space-y-6 animate-fadeIn">
        
        <!-- UPPER ROW: Left Intro & Right Featured Showcase Banner -->
        <div class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
          
          <!-- LEFT COLUMN (Span 5): Greeting + Main Card + 2 Mini Widgets -->
          <div class="lg:col-span-5 space-y-5">
            
            <!-- Greeting Headline (Balanced Size) -->
            <div class="space-y-1">
              <h1 class="text-3xl sm:text-4xl font-black text-white tracking-tight leading-tight">
                Xin chào,
              </h1>
              <p class="text-3xl sm:text-4xl font-black text-zinc-400 tracking-tight leading-tight">
                hôm nay thi môn gì?
              </p>
            </div>

            <!-- MAIN INTRO CARD: "EduGuard có gì?" (With Animated Moving Golden Border on Hover) -->
            <div class="golden-frame group cursor-default">
              <div class="golden-beam"></div>
              <div class="frame-content p-6 sm:p-7 space-y-5">
                
                <!-- Pill Badge -->
                <div class="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-gradient-to-r from-blue-600/20 to-purple-600/20 border border-blue-500/30 text-blue-300 text-xs font-bold">
                  <span class="w-2 h-2 rounded-full bg-blue-400 animate-pulse"></span>
                  <span>Khảo thí Đại học &bull; 100% Web AI Proctoring</span>
                </div>

                <!-- Card Heading -->
                <h2 class="text-2xl sm:text-3xl font-black text-white tracking-tight">
                  EduGuard có gì?
                </h2>

                <!-- 4 Bullet items (Balanced 14px-15px font for crisp readability) -->
                <div class="space-y-3.5 text-sm text-zinc-200 leading-relaxed">
                  <div class="flex items-start gap-3">
                    <span class="text-xl shrink-0 mt-0.5">🏆</span>
                    <span><strong class="text-white font-bold">Giám sát AI Webcam Live:</strong> Nhận diện 2 người, chuyển tab, mất mặt theo thời gian thực</span>
                  </div>
                  <div class="flex items-start gap-3">
                    <span class="text-xl shrink-0 mt-0.5">💻</span>
                    <span><strong class="text-white font-bold">Khóa Toàn Màn Hình:</strong> Chặn F12, chống copy đề thi, tự nộp bài sau 3 lần thoát</span>
                  </div>
                  <div class="flex items-start gap-3">
                    <span class="text-xl shrink-0 mt-0.5">📊</span>
                    <span><strong class="text-white font-bold">Đo lường Sư phạm CTT:</strong> Phân tích độ khó P, độ phân cách D theo chuẩn 27% Kelley</span>
                  </div>
                  <div class="flex items-start gap-3">
                    <span class="text-xl shrink-0 mt-0.5">📝</span>
                    <span><strong class="text-white font-bold">Biên bản Vi phạm A4:</strong> Đối chiếu ảnh thẻ sinh viên với ảnh AI chụp khoảnh khắc vi phạm</span>
                  </div>
                </div>

                <!-- Action Buttons -->
                <div class="pt-2 flex flex-wrap items-center gap-3">
                  <router-link 
                    to="/register" 
                    class="px-5 py-2.5 bg-blue-600 hover:bg-blue-500 text-white font-bold text-xs sm:text-sm rounded-full shadow-lg shadow-blue-600/30 active:scale-95 transition-all cursor-pointer"
                  >
                    Tạo tài khoản miễn phí
                  </router-link>

                  <router-link 
                    to="/login" 
                    class="px-5 py-2.5 bg-[#181c2e] hover:bg-[#20253d] text-zinc-200 font-bold text-xs sm:text-sm rounded-full border border-zinc-700/80 transition-all cursor-pointer"
                  >
                    Đăng nhập
                  </router-link>
                </div>

              </div>
            </div>

            <!-- TWO MINI WIDGETS BELOW -->
            <div class="grid grid-cols-2 gap-4">
              
              <!-- Mini Widget 1: Ca thi sắp tới -->
              <div class="golden-frame group cursor-pointer" @click="activeTab = 'exam'">
                <div class="golden-beam"></div>
                <div class="frame-content p-5 flex flex-col justify-between h-full min-h-[140px]">
                  <div>
                    <span class="text-[11px] font-extrabold uppercase tracking-wider text-zinc-400 block mb-1">
                      CA THI SẮP TỚI &bull; CÒN
                    </span>
                    <span class="text-2xl sm:text-3xl font-black text-amber-400 font-mono tracking-tight block">
                      {{ formattedTimeLeft }}
                    </span>
                  </div>
                  <div class="mt-3 pt-2 border-t border-zinc-800/80 text-xs text-zinc-300 font-semibold flex items-center justify-between">
                    <span class="truncate">Phòng #08: Kiến Trúc MT</span>
                    <span class="text-amber-400 font-bold shrink-0">&rarr;</span>
                  </div>
                </div>
              </div>

              <!-- Mini Widget 2: Bảng xếp hạng -->
              <div class="golden-frame group cursor-pointer" @click="activeTab = 'leaderboard'">
                <div class="golden-beam"></div>
                <div class="frame-content p-5 flex flex-col justify-between h-full min-h-[140px]">
                  <div>
                    <span class="text-[11px] font-extrabold uppercase tracking-wider text-zinc-400 block mb-1">
                      BẢNG VÀNG THI
                    </span>
                    <div class="flex items-center gap-2 mt-0.5">
                      <span class="text-2xl">🏆</span>
                      <span class="text-sm font-bold text-white">Top 1 Điểm cao</span>
                    </div>
                  </div>
                  <div class="mt-3 pt-2 border-t border-zinc-800/80 text-xs text-zinc-300 flex items-center justify-between">
                    <span class="truncate text-amber-300 font-semibold">Hoàng Ninh &bull; 9.8 GPA 4.0</span>
                    <span class="text-amber-400 font-bold shrink-0">&rarr;</span>
                  </div>
                </div>
              </div>

            </div>

          </div>

          <!-- RIGHT COLUMN (Span 7): Large Featured Showcase Banner -->
          <div class="lg:col-span-7">
            <div class="golden-frame group">
              <div class="golden-beam"></div>
              <div class="frame-content overflow-hidden relative flex flex-col justify-between min-h-[480px] sm:min-h-[520px]">
                
                <!-- Background Gradient / Atmosphere -->
                <div class="absolute inset-0 bg-gradient-to-t from-[#0e101a] via-[#121626]/90 to-[#181d33]/70 z-0"></div>
                <div class="absolute right-0 top-0 w-3/4 h-3/4 bg-radial from-blue-600/15 via-indigo-600/5 to-transparent pointer-events-none"></div>

                <!-- Top Header Inside Banner -->
                <div class="relative z-10 p-6 sm:p-7 flex items-center justify-between">
                  <span class="px-3 py-1 rounded-full bg-rose-500/20 border border-rose-500/40 text-rose-400 text-xs font-black uppercase tracking-wider flex items-center gap-1.5">
                    <span class="w-2 h-2 rounded-full bg-rose-500 animate-ping"></span>
                    <span>MÔ PHỎNG LIVE &bull; 30 FPS AI CLIENT</span>
                  </span>

                  <!-- Live Switcher for quick test -->
                  <div class="flex items-center gap-1 bg-[#101320] p-1 rounded-full border border-zinc-800 text-xs font-semibold">
                    <button 
                      @click="demoScenario = 'normal'"
                      class="px-3 py-1 rounded-full transition-all cursor-pointer"
                      :class="demoScenario === 'normal' ? 'bg-emerald-600 text-white shadow-xs' : 'text-zinc-400 hover:text-white'"
                    >
                      1 Người
                    </button>
                    <button 
                      @click="demoScenario = 'two_faces'"
                      class="px-3 py-1 rounded-full transition-all cursor-pointer"
                      :class="demoScenario === 'two_faces' ? 'bg-rose-600 text-white shadow-xs' : 'text-zinc-400 hover:text-white'"
                    >
                      2 Người (Vi phạm)
                    </button>
                    <button 
                      @click="demoScenario = 'tab_escape'"
                      class="px-3 py-1 rounded-full transition-all cursor-pointer"
                      :class="demoScenario === 'tab_escape' ? 'bg-amber-600 text-white shadow-xs' : 'text-zinc-400 hover:text-white'"
                    >
                      Thoát Tab
                    </button>
                  </div>
                </div>

                <!-- Center Banner Content: Simulated Webcam AI Live Cockpit -->
                <div class="relative z-10 px-6 sm:px-7 py-4 space-y-4">
                  
                  <div class="flex flex-col sm:flex-row items-center gap-6">
                    <!-- Webcam Screen -->
                    <div class="w-full sm:w-52 h-38 sm:h-40 rounded-xl bg-zinc-950 border border-zinc-800 relative overflow-hidden flex items-center justify-center shrink-0 shadow-lg">
                      <div class="scanline-beam"></div>

                      <div v-if="demoScenario === 'normal'" class="flex flex-col items-center">
                        <div class="w-16 h-16 rounded-full border-2 border-dashed border-emerald-400 flex items-center justify-center text-emerald-400">
                          <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                          </svg>
                        </div>
                        <span class="text-[10px] font-mono text-emerald-400 mt-1 font-bold">1 Face &bull; OK</span>
                      </div>

                      <div v-else-if="demoScenario === 'two_faces'" class="flex items-center gap-2">
                        <div class="w-12 h-12 rounded-full border border-rose-500 bg-rose-500/20 flex items-center justify-center text-rose-400">
                          <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" /></svg>
                        </div>
                        <div class="w-12 h-12 rounded-full border border-dashed border-rose-400 bg-rose-500/30 flex items-center justify-center text-rose-300 animate-pulse">
                          <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z" /></svg>
                        </div>
                      </div>

                      <div v-else class="text-center p-2">
                        <div class="w-9 h-9 rounded bg-amber-500/20 text-amber-400 flex items-center justify-center mx-auto mb-1">
                          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" /></svg>
                        </div>
                        <span class="text-[10px] font-mono text-amber-400 font-bold uppercase block">Rời màn hình</span>
                      </div>

                      <!-- Mini Status Pill inside Camera -->
                      <div class="absolute bottom-1.5 left-1.5 right-1.5 px-2 py-0.5 rounded text-[9px] font-mono flex items-center justify-between backdrop-blur-md"
                           :class="demoScenario === 'normal' ? 'bg-emerald-950/80 text-emerald-300' : (demoScenario === 'two_faces' ? 'bg-rose-950/90 text-rose-300' : 'bg-amber-950/90 text-amber-300')">
                        <span>{{ demoScenario === 'normal' ? 'AI: HỢP LỆ' : (demoScenario === 'two_faces' ? 'CẢNH BÁO: 2 NGƯỜI' : 'MẤT TIÊU ĐIỂM TAB') }}</span>
                        <span class="font-bold">{{ demoScenario === 'normal' ? 'SAFE' : 'VIOLATION' }}</span>
                      </div>
                    </div>

                    <!-- Banner Headlines -->
                    <div class="space-y-2 flex-1 text-left">
                      <h3 class="text-xl sm:text-2xl font-black text-white tracking-tight leading-snug">
                        Phòng Thi Khảo Thí AI &amp; Giám Sát Chống Gian Lận Trực Tiếp
                      </h3>
                      <p class="text-xs sm:text-sm text-zinc-300 leading-relaxed">
                        Thuật toán AI phát hiện chuyển tab, rời khỏi Fullscreen và tự động chụp lại ảnh bằng chứng để trích xuất biên bản kỷ luật theo quy chế Bộ GD&amp;ĐT.
                      </p>
                      
                      <button 
                        @click="activeTab = 'exam'" 
                        class="mt-2 inline-flex items-center gap-2 px-5 py-2.5 rounded-full bg-white text-zinc-950 font-bold text-xs sm:text-sm hover:bg-zinc-200 transition-all cursor-pointer shadow-lg"
                      >
                        <span>Trải nghiệm phòng thi ngay</span>
                        <span class="text-base">&rarr;</span>
                      </button>
                    </div>
                  </div>

                </div>

                <!-- Bottom Mini-Thumbnails Strip -->
                <div class="relative z-10 p-3 sm:p-4 bg-[#0a0c14]/90 border-t border-zinc-800/80 grid grid-cols-2 sm:grid-cols-4 gap-2 text-left">
                  
                  <!-- Thumbnail 1 -->
                  <button 
                    @click="activeTab = 'exam'" 
                    class="p-2.5 rounded-xl bg-[#141724] hover:bg-[#1c2133] transition-colors flex items-center gap-2.5 cursor-pointer text-left group"
                  >
                    <div class="w-8 h-8 rounded-lg bg-blue-600/20 text-blue-400 flex items-center justify-center shrink-0">
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 10l4.553-2.276A1 1 0 0121 8.618v6.764a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z" /></svg>
                    </div>
                    <div class="overflow-hidden">
                      <span class="text-[9px] uppercase font-bold text-zinc-400 block truncate">CAMERA AI</span>
                      <span class="text-xs font-bold text-zinc-200 group-hover:text-blue-400 transition-colors block truncate">30 FPS Live</span>
                    </div>
                  </button>

                  <!-- Thumbnail 2 -->
                  <button 
                    @click="activeTab = 'exam'" 
                    class="p-2.5 rounded-xl bg-[#141724] hover:bg-[#1c2133] transition-colors flex items-center gap-2.5 cursor-pointer text-left group"
                  >
                    <div class="w-8 h-8 rounded-lg bg-amber-600/20 text-amber-400 flex items-center justify-center shrink-0">
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" /></svg>
                    </div>
                    <div class="overflow-hidden">
                      <span class="text-[9px] uppercase font-bold text-zinc-400 block truncate">ANTI-CHEAT</span>
                      <span class="text-xs font-bold text-zinc-200 group-hover:text-amber-400 transition-colors block truncate">Khóa Fullscreen</span>
                    </div>
                  </button>

                  <!-- Thumbnail 3 -->
                  <button 
                    @click="activeTab = 'ctt'" 
                    class="p-2.5 rounded-xl bg-[#141724] hover:bg-[#1c2133] transition-colors flex items-center gap-2.5 cursor-pointer text-left group"
                  >
                    <div class="w-8 h-8 rounded-lg bg-indigo-600/20 text-indigo-400 flex items-center justify-center shrink-0">
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" /></svg>
                    </div>
                    <div class="overflow-hidden">
                      <span class="text-[9px] uppercase font-bold text-zinc-400 block truncate">ĐO LƯỜNG</span>
                      <span class="text-xs font-bold text-zinc-200 group-hover:text-indigo-400 transition-colors block truncate">Chuẩn CTT</span>
                    </div>
                  </button>

                  <!-- Thumbnail 4 -->
                  <button 
                    @click="activeTab = 'logs'" 
                    class="p-2.5 rounded-xl bg-[#141724] hover:bg-[#1c2133] transition-colors flex items-center gap-2.5 cursor-pointer text-left group"
                  >
                    <div class="w-8 h-8 rounded-lg bg-rose-600/20 text-rose-400 flex items-center justify-center shrink-0">
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" /></svg>
                    </div>
                    <div class="overflow-hidden">
                      <span class="text-[9px] uppercase font-bold text-zinc-400 block truncate">BIÊN BẢN</span>
                      <span class="text-xs font-bold text-zinc-200 group-hover:text-rose-400 transition-colors block truncate">Mẫu A4 GD&amp;ĐT</span>
                    </div>
                  </button>

                </div>

              </div>
            </div>
          </div>

        </div>

        <!-- LOWER ROW: 4 Attractive Module Cards (Balanced Size) -->
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5 pt-3">
          
          <!-- Card 1: Phòng thi AI Live -->
          <div class="golden-frame group cursor-pointer" @click="activeTab = 'exam'">
            <div class="golden-beam"></div>
            <div class="frame-content p-5 sm:p-6 flex flex-col justify-between min-h-[210px]">
              <div class="space-y-3">
                <div class="flex items-center justify-between">
                  <div class="w-10 h-10 rounded-xl bg-blue-600/20 text-blue-400 flex items-center justify-center text-xl">
                    🎮
                  </div>
                  <span class="text-[10px] font-black uppercase tracking-wider px-2 py-0.5 rounded bg-blue-500/20 text-blue-300">
                    Live Demo
                  </span>
                </div>
                <div>
                  <h3 class="font-bold text-base sm:text-lg text-white group-hover:text-blue-400 transition-colors">
                    Phòng Thi Trắc Nghiệm
                  </h3>
                  <p class="text-xs sm:text-sm text-zinc-400 mt-1 line-clamp-2 leading-relaxed">
                    Làm bài thi thực tế với 20 câu hỏi kiến trúc máy tính, đồng hồ đếm lùi và nộp bài tự động.
                  </p>
                </div>
              </div>
              <div class="text-xs sm:text-sm font-bold text-blue-400 flex items-center justify-between pt-2 border-t border-zinc-800/80">
                <span>Vào thi thử nghiệm</span>
                <span class="group-hover:translate-x-1 transition-transform">&rarr;</span>
              </div>
            </div>
          </div>

          <!-- Card 2: Bảng vàng Thí sinh -->
          <div class="golden-frame group cursor-pointer" @click="activeTab = 'leaderboard'">
            <div class="golden-beam"></div>
            <div class="frame-content p-5 sm:p-6 flex flex-col justify-between min-h-[210px]">
              <div class="space-y-3">
                <div class="flex items-center justify-between">
                  <div class="w-10 h-10 rounded-xl bg-amber-600/20 text-amber-400 flex items-center justify-center text-xl">
                    🏆
                  </div>
                  <span class="text-[10px] font-black uppercase tracking-wider px-2 py-0.5 rounded bg-amber-500/20 text-amber-300">
                    Xếp hạng
                  </span>
                </div>
                <div>
                  <h3 class="font-bold text-base sm:text-lg text-white group-hover:text-amber-400 transition-colors">
                    Bảng Vàng Điểm Thi
                  </h3>
                  <p class="text-xs sm:text-sm text-zinc-400 mt-1 line-clamp-2 leading-relaxed">
                    Vinh danh sinh viên điểm cao nhất, thống kê GPA 4.0 và thời gian hoàn thành bài thi nhanh nhất.
                  </p>
                </div>
              </div>
              <div class="text-xs sm:text-sm font-bold text-amber-400 flex items-center justify-between pt-2 border-t border-zinc-800/80">
                <span>Xem xếp hạng lớp</span>
                <span class="group-hover:translate-x-1 transition-transform">&rarr;</span>
              </div>
            </div>
          </div>

          <!-- Card 3: Phân tích CTT Sư phạm -->
          <div class="golden-frame group cursor-pointer" @click="activeTab = 'ctt'">
            <div class="golden-beam"></div>
            <div class="frame-content p-5 sm:p-6 flex flex-col justify-between min-h-[210px]">
              <div class="space-y-3">
                <div class="flex items-center justify-between">
                  <div class="w-10 h-10 rounded-xl bg-emerald-600/20 text-emerald-400 flex items-center justify-center text-xl">
                    ⚡
                  </div>
                  <span class="text-[10px] font-black uppercase tracking-wider px-2 py-0.5 rounded bg-emerald-500/20 text-emerald-300">
                    Khảo thí CTT
                  </span>
                </div>
                <div>
                  <h3 class="font-bold text-base sm:text-lg text-white group-hover:text-emerald-400 transition-colors">
                    Đo Lường Độ Phân Cách
                  </h3>
                  <p class="text-xs sm:text-sm text-zinc-400 mt-1 line-clamp-2 leading-relaxed">
                    Ứng dụng phương pháp 27% Kelley đánh giá độ khó P và phát hiện câu hỏi đảo chiều D &lt; 0.
                  </p>
                </div>
              </div>
              <div class="text-xs sm:text-sm font-bold text-emerald-400 flex items-center justify-between pt-2 border-t border-zinc-800/80">
                <span>Xem phân tích đề</span>
                <span class="group-hover:translate-x-1 transition-transform">&rarr;</span>
              </div>
            </div>
          </div>

          <!-- Card 4: Quy chế & Hỏi đáp -->
          <div class="golden-frame group cursor-pointer" @click="activeTab = 'faq'">
            <div class="golden-beam"></div>
            <div class="frame-content p-5 sm:p-6 flex flex-col justify-between min-h-[210px]">
              <div class="space-y-3">
                <div class="flex items-center justify-between">
                  <div class="w-10 h-10 rounded-xl bg-purple-600/20 text-purple-400 flex items-center justify-center text-xl">
                    🧠
                  </div>
                  <span class="text-[10px] font-black uppercase tracking-wider px-2 py-0.5 rounded bg-purple-500/20 text-purple-300">
                    Trợ lý AI
                  </span>
                </div>
                <div>
                  <h3 class="font-bold text-base sm:text-lg text-white group-hover:text-purple-400 transition-colors">
                    Quy Chế &amp; Hỏi Đáp
                  </h3>
                  <p class="text-xs sm:text-sm text-zinc-400 mt-1 line-clamp-2 leading-relaxed">
                    Hướng dẫn quyền truy cập Webcam, xử lý sự cố rớt mạng và quy trình lập biên bản xử lý vi phạm.
                  </p>
                </div>
              </div>
              <div class="text-xs sm:text-sm font-bold text-purple-400 flex items-center justify-between pt-2 border-t border-zinc-800/80">
                <span>Đọc hướng dẫn thi</span>
                <span class="group-hover:translate-x-1 transition-transform">&rarr;</span>
              </div>
            </div>
          </div>

        </div>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 2: EXAM SIMULATION (Direct In-Place View) -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'exam'" class="space-y-6 animate-fadeIn">
        
        <!-- Header Bar with Back Button -->
        <div class="flex items-center justify-between">
          <button 
            @click="activeTab = 'hub'" 
            class="inline-flex items-center gap-2 px-4 py-2 rounded-full bg-[#161a29] hover:bg-[#20253d] text-zinc-300 font-bold text-xs transition-colors cursor-pointer"
          >
            <span>&larr;</span>
            <span>Trở về Tổng quan Hub</span>
          </button>

          <div class="flex items-center gap-2">
            <span class="text-xs font-bold text-zinc-400">Chọn kịch bản AI:</span>
            <div class="flex items-center gap-1 bg-[#121522] p-1 rounded-full border border-zinc-800">
              <button 
                @click="demoScenario = 'normal'"
                class="px-3 py-1 rounded-full text-xs font-bold transition-all cursor-pointer"
                :class="demoScenario === 'normal' ? 'bg-emerald-600 text-white shadow-xs' : 'text-zinc-400 hover:text-white'"
              >
                1 Người
              </button>
              <button 
                @click="demoScenario = 'two_faces'"
                class="px-3 py-1 rounded-full text-xs font-bold transition-all cursor-pointer"
                :class="demoScenario === 'two_faces' ? 'bg-rose-600 text-white shadow-xs' : 'text-zinc-400 hover:text-white'"
              >
                2 Người (Vi phạm)
              </button>
              <button 
                @click="demoScenario = 'tab_escape'"
                class="px-3 py-1 rounded-full text-xs font-bold transition-all cursor-pointer"
                :class="demoScenario === 'tab_escape' ? 'bg-amber-600 text-white shadow-xs' : 'text-zinc-400 hover:text-white'"
              >
                Thoát Tab (Fullscreen)
              </button>
            </div>
          </div>
        </div>

        <!-- Full Exam Cockpit -->
        <div class="golden-frame">
          <div class="golden-beam"></div>
          <div class="frame-content p-6 space-y-6">
            
            <!-- Exam Title & Live Countdown -->
            <div class="bg-[#181c2e] p-4 rounded-xl flex flex-col sm:flex-row sm:items-center justify-between gap-4 border border-zinc-800">
              <div>
                <h3 class="font-bold text-lg text-white">Kiến Trúc Máy Tính &amp; Mạng - Học Kỳ 2</h3>
                <p class="text-xs text-zinc-400 mt-0.5">
                  Thí sinh: <span class="font-semibold text-zinc-200">Nguyễn Văn Mạnh (MSSV: B21DCCN045)</span> &bull; Phòng #08
                </p>
              </div>

              <div class="flex items-center gap-4">
                <div class="text-right bg-[#101320] px-4 py-1.5 rounded-lg border border-zinc-800">
                  <span class="text-[10px] font-bold text-zinc-500 uppercase block tracking-wider">Thời gian còn lại</span>
                  <span class="text-xl font-black text-rose-500 font-mono tracking-tight flex items-center justify-end gap-1">
                    {{ formattedTimeLeft }}
                  </span>
                </div>
                <button 
                  @click="alertSubmitExam"
                  class="px-4 py-2 bg-blue-600 hover:bg-blue-500 text-white rounded-lg text-xs font-bold cursor-pointer"
                >
                  Nộp bài thi
                </button>
              </div>
            </div>

            <!-- Question and Proctor Column -->
            <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
              
              <!-- Left: Questions -->
              <div class="lg:col-span-2 bg-[#141724] p-6 rounded-xl border border-zinc-800 space-y-5">
                <div class="flex items-center justify-between pb-3 border-b border-zinc-800">
                  <span class="text-xs font-bold text-blue-400 bg-blue-500/10 px-3 py-1 rounded-md">
                    Câu hỏi số 0{{ activeQuestionIndex + 1 }} / 05
                  </span>
                  <span class="text-xs text-zinc-400">Trắc nghiệm một lựa chọn &bull; 0.5 điểm</span>
                </div>

                <div class="text-base font-semibold text-white leading-relaxed min-h-[50px]">
                  {{ currentQuestion.question }}
                </div>

                <div class="space-y-2.5 pt-2">
                  <label 
                    v-for="opt in currentQuestion.options" 
                    :key="opt.key"
                    @click="userAnswers[activeQuestionIndex] = opt.key"
                    class="flex items-center gap-3 p-3.5 rounded-xl cursor-pointer transition-all duration-200 select-none text-sm"
                    :class="userAnswers[activeQuestionIndex] === opt.key 
                      ? 'bg-blue-600/20 border border-blue-500 text-white' 
                      : 'bg-[#181c2e] hover:bg-[#1e2338] text-zinc-300 border border-zinc-800'"
                  >
                    <div 
                      class="w-5 h-5 rounded-full flex items-center justify-center transition-all shrink-0 text-xs font-bold"
                      :class="userAnswers[activeQuestionIndex] === opt.key 
                        ? 'bg-blue-500 text-white' 
                        : 'bg-zinc-800 text-zinc-400'"
                    >
                      <span>{{ opt.key }}</span>
                    </div>
                    <span>
                      <strong class="text-white">{{ opt.key }}.</strong> {{ opt.text }}
                    </span>
                  </label>
                </div>

                <!-- Navigation -->
                <div class="pt-4 border-t border-zinc-800 flex items-center justify-between flex-wrap gap-2">
                  <div class="flex items-center gap-1.5 flex-wrap">
                    <span class="text-xs text-zinc-500 mr-1 font-semibold">Chọn câu:</span>
                    <button 
                      v-for="(_, idx) in demoQuestions" 
                      :key="idx"
                      @click="activeQuestionIndex = idx"
                      class="w-8 h-8 rounded-lg text-xs font-bold flex items-center justify-center transition-all cursor-pointer relative"
                      :class="[
                        activeQuestionIndex === idx ? 'ring-2 ring-blue-500 font-black' : '',
                        userAnswers[idx] ? 'bg-blue-600 text-white' : 'bg-zinc-800 text-zinc-400 hover:bg-zinc-700'
                      ]"
                    >
                      {{ idx + 1 }}
                    </button>
                  </div>

                  <button 
                    @click="activeQuestionIndex = (activeQuestionIndex + 1) % demoQuestions.length"
                    class="text-xs font-bold text-blue-400 hover:text-blue-300 flex items-center gap-1 cursor-pointer"
                  >
                    <span>Câu kế tiếp &rarr;</span>
                  </button>
                </div>
              </div>

              <!-- Right: AI Webcam Proctor -->
              <div class="bg-[#141724] p-5 rounded-xl border border-zinc-800 space-y-4">
                <div class="flex items-center justify-between">
                  <span class="text-xs font-bold text-white flex items-center gap-1.5">
                    <span class="w-2.5 h-2.5 rounded-full"
                          :class="demoScenario === 'normal' ? 'bg-emerald-500 animate-pulse' : (demoScenario === 'two_faces' ? 'bg-rose-500 animate-ping' : 'bg-amber-500')"></span>
                    <span>AI Webcam Proctor</span>
                  </span>
                  <span class="text-[10px] font-mono text-zinc-400 bg-zinc-800 px-2 py-0.5 rounded">30 FPS Client</span>
                </div>

                <div class="relative h-44 rounded-lg bg-zinc-950 border border-zinc-800 overflow-hidden flex items-center justify-center">
                  <div class="scanline-beam"></div>

                  <div v-if="demoScenario === 'normal'" class="flex flex-col items-center">
                    <div class="w-16 h-16 rounded-full border-2 border-dashed border-emerald-400 flex items-center justify-center text-emerald-400">
                      <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" /></svg>
                    </div>
                    <span class="text-[10px] font-mono text-emerald-400 mt-2 font-bold">Landmarks 68 points: OK</span>
                  </div>

                  <div v-else-if="demoScenario === 'two_faces'" class="flex items-center gap-3">
                    <div class="w-14 h-14 rounded-full border border-rose-500 bg-rose-500/20 flex items-center justify-center text-rose-400">
                      <svg class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" /></svg>
                    </div>
                    <div class="w-14 h-14 rounded-full border border-dashed border-rose-400 bg-rose-500/30 flex items-center justify-center text-rose-300 animate-pulse">
                      <svg class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z" /></svg>
                    </div>
                  </div>

                  <div v-else class="text-center p-2">
                    <div class="w-10 h-10 rounded bg-amber-500/20 text-amber-400 flex items-center justify-center mx-auto mb-1">
                      <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" /></svg>
                    </div>
                    <span class="text-xs font-black text-amber-400 uppercase block">Thí sinh chuyển tab</span>
                  </div>
                </div>

                <div class="space-y-2 text-xs">
                  <div class="flex items-center justify-between p-2.5 rounded bg-[#181c2e]">
                    <span class="text-zinc-400">Trạng thái Fullscreen:</span>
                    <span class="font-bold" :class="demoScenario === 'tab_escape' ? 'text-amber-400' : 'text-emerald-400'">
                      {{ demoScenario === 'tab_escape' ? 'Bị gián đoạn' : 'Đã khóa' }}
                    </span>
                  </div>
                  <div class="flex items-center justify-between p-2.5 rounded bg-[#181c2e]">
                    <span class="text-zinc-400">Số lần vi phạm:</span>
                    <span class="font-bold font-mono" :class="demoScenario === 'tab_escape' ? 'text-amber-400' : 'text-zinc-200'">
                      {{ demoScenario === 'tab_escape' ? '1 / 3 lần' : '0 / 3 lần' }}
                    </span>
                  </div>
                </div>

              </div>

            </div>

          </div>
        </div>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 3: PSYCHOMETRICS CTT (Direct In-Place View) -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'ctt'" class="space-y-6 animate-fadeIn">
        <div class="flex items-center justify-between">
          <button 
            @click="activeTab = 'hub'" 
            class="inline-flex items-center gap-2 px-4 py-2 rounded-full bg-[#161a29] hover:bg-[#20253d] text-zinc-300 font-bold text-xs transition-colors cursor-pointer"
          >
            <span>&larr;</span>
            <span>Trở về Tổng quan Hub</span>
          </button>
          <span class="text-xs font-bold text-indigo-400 bg-indigo-500/20 px-3 py-1 rounded-full border border-indigo-500/30">
            Lý thuyết Khảo thí Cổ điển CTT
          </span>
        </div>

        <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <!-- Grade Spectrum -->
          <div class="golden-frame">
            <div class="golden-beam"></div>
            <div class="frame-content p-6 space-y-4">
              <div>
                <h3 class="font-bold text-lg text-white">Phổ Điểm Thang 10 &amp; GPA 4.0</h3>
                <p class="text-xs text-zinc-400 mt-0.5">Quy đổi tự động sang thang chữ theo quy chế tín chỉ</p>
              </div>

              <div class="space-y-2.5 pt-2">
                <div class="flex items-center justify-between p-3 rounded-xl bg-[#181c2e]">
                  <div class="flex items-center gap-3">
                    <span class="w-8 h-8 rounded bg-emerald-500/20 text-emerald-400 font-bold flex items-center justify-center">A</span>
                    <span class="text-sm font-semibold text-white">Điểm A (8.5 - 10.0) &bull; Giỏi</span>
                  </div>
                  <span class="text-xs font-bold font-mono text-emerald-400">GPA 3.7 - 4.0</span>
                </div>
                <div class="flex items-center justify-between p-3 rounded-xl bg-[#181c2e]">
                  <div class="flex items-center gap-3">
                    <span class="w-8 h-8 rounded bg-blue-500/20 text-blue-400 font-bold flex items-center justify-center">B</span>
                    <span class="text-sm font-semibold text-white">Điểm B (7.0 - 8.4) &bull; Khá</span>
                  </div>
                  <span class="text-xs font-bold font-mono text-blue-400">GPA 3.0 - 3.5</span>
                </div>
                <div class="flex items-center justify-between p-3 rounded-xl bg-[#181c2e]">
                  <div class="flex items-center gap-3">
                    <span class="w-8 h-8 rounded bg-indigo-500/20 text-indigo-400 font-bold flex items-center justify-center">C</span>
                    <span class="text-sm font-semibold text-white">Điểm C (5.5 - 6.9) &bull; Trung bình</span>
                  </div>
                  <span class="text-xs font-bold font-mono text-indigo-400">GPA 2.0 - 2.5</span>
                </div>
                <div class="flex items-center justify-between p-3 rounded-xl bg-[#181c2e]">
                  <div class="flex items-center gap-3">
                    <span class="w-8 h-8 rounded bg-rose-500/20 text-rose-400 font-bold flex items-center justify-center">F</span>
                    <span class="text-sm font-semibold text-white">Điểm F (&lt; 4.0) &bull; Không đạt</span>
                  </div>
                  <span class="text-xs font-bold font-mono text-rose-400">GPA 0.0</span>
                </div>
              </div>
            </div>
          </div>

          <!-- Kelley 27% Item Analysis -->
          <div class="golden-frame">
            <div class="golden-beam"></div>
            <div class="frame-content p-6 space-y-4">
              <div>
                <h3 class="font-bold text-lg text-white">Độ Khó P &amp; Độ Phân Cách D (Kelley 27%)</h3>
                <p class="text-xs text-zinc-400 mt-0.5">Đánh giá chất lượng từng câu hỏi sau khi kết thúc ca thi</p>
              </div>

              <div class="space-y-3 pt-2 text-xs">
                <div class="p-4 rounded-xl bg-[#181c2e] flex items-center justify-between">
                  <div>
                    <strong class="text-white text-sm">Độ khó (P-value):</strong>
                    <span class="text-zinc-400 block mt-0.5">Tỷ lệ thí sinh trả lời đúng trên tổng số</span>
                  </div>
                  <span class="font-mono font-bold text-blue-400 bg-blue-500/20 px-2.5 py-1 rounded">0.25 &le; P &le; 0.75</span>
                </div>

                <div class="p-4 rounded-xl bg-[#181c2e] flex items-center justify-between">
                  <div>
                    <strong class="text-white text-sm">Độ phân cách (D-index):</strong>
                    <span class="text-zinc-400 block mt-0.5">Khả năng phân biệt sinh viên giỏi và yếu</span>
                  </div>
                  <span class="font-mono font-bold text-emerald-400 bg-emerald-500/20 px-2.5 py-1 rounded">D &ge; 0.30</span>
                </div>

                <div class="p-4 rounded-xl bg-rose-950/40 border border-rose-500/30 flex items-center justify-between text-rose-200">
                  <div>
                    <strong class="text-sm">Cảnh báo câu hỏi đảo chiều (D &lt; 0):</strong>
                    <span class="text-rose-400 block text-[11px] mt-0.5">Nhóm yếu lại làm đúng nhiều hơn nhóm giỏi</span>
                  </div>
                  <span class="font-bold text-rose-400 text-xs px-2 py-1 bg-rose-500/20 rounded">Cần sửa đáp án</span>
                </div>
              </div>
            </div>
          </div>
        </div>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 4: LEADERBOARD (Direct In-Place View) -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'leaderboard'" class="space-y-6 animate-fadeIn">
        <div class="flex items-center justify-between">
          <button 
            @click="activeTab = 'hub'" 
            class="inline-flex items-center gap-2 px-4 py-2 rounded-full bg-[#161a29] hover:bg-[#20253d] text-zinc-300 font-bold text-xs transition-colors cursor-pointer"
          >
            <span>&larr;</span>
            <span>Trở về Tổng quan Hub</span>
          </button>
          <span class="text-xs font-bold text-amber-400 bg-amber-500/20 px-3 py-1 rounded-full border border-amber-500/30">
            Bảng Vàng Ca Thi #08
          </span>
        </div>

        <div class="golden-frame">
          <div class="golden-beam"></div>
          <div class="frame-content p-6 space-y-4">
            <div>
              <h3 class="font-bold text-lg text-white">Xếp Hạng Thí Sinh Điểm Cao Nhất</h3>
              <p class="text-xs text-zinc-400 mt-0.5">Cập nhật tức thời khi thí sinh nộp bài thi thành công</p>
            </div>

            <div class="space-y-3 pt-2">
              <div class="p-3.5 rounded-xl bg-[#181c2e] flex items-center justify-between border border-amber-500/30">
                <div class="flex items-center gap-3">
                  <span class="w-8 h-8 rounded-full bg-amber-500/30 text-amber-400 font-black flex items-center justify-center text-sm">🥇</span>
                  <div>
                    <span class="text-sm font-bold text-white">Hoàng Ninh</span>
                    <span class="text-xs text-zinc-400 block">MSSV: B21DCCN045 &bull; Thời gian: 24m 12s</span>
                  </div>
                </div>
                <div class="text-right">
                  <span class="text-base font-black text-amber-400 font-mono">9.8 Điểm</span>
                  <span class="text-[10px] font-bold text-emerald-400 block">GPA 4.0 (Giỏi)</span>
                </div>
              </div>

              <div class="p-3.5 rounded-xl bg-[#181c2e] flex items-center justify-between border border-zinc-700/60">
                <div class="flex items-center gap-3">
                  <span class="w-8 h-8 rounded-full bg-zinc-400/20 text-zinc-300 font-black flex items-center justify-center text-sm">🥈</span>
                  <div>
                    <span class="text-sm font-bold text-white">Nguyễn Văn Mạnh</span>
                    <span class="text-xs text-zinc-400 block">MSSV: B21DCCN102 &bull; Thời gian: 28m 45s</span>
                  </div>
                </div>
                <div class="text-right">
                  <span class="text-base font-black text-white font-mono">9.2 Điểm</span>
                  <span class="text-[10px] font-bold text-emerald-400 block">GPA 3.8 (Giỏi)</span>
                </div>
              </div>

              <div class="p-3.5 rounded-xl bg-[#181c2e] flex items-center justify-between border border-zinc-700/60">
                <div class="flex items-center gap-3">
                  <span class="w-8 h-8 rounded-full bg-amber-700/20 text-amber-600 font-black flex items-center justify-center text-sm">🥉</span>
                  <div>
                    <span class="text-sm font-bold text-white">Trần Thị Thu Hà</span>
                    <span class="text-xs text-zinc-400 block">MSSV: B21DCCN089 &bull; Thời gian: 31m 10s</span>
                  </div>
                </div>
                <div class="text-right">
                  <span class="text-base font-black text-zinc-200 font-mono">8.6 Điểm</span>
                  <span class="text-[10px] font-bold text-blue-400 block">GPA 3.7 (Giỏi)</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- ======================================================== -->
      <!-- TAB 5: INCIDENT LOGS (Direct In-Place View) -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'logs'" class="space-y-6 animate-fadeIn">
        <div class="flex items-center justify-between">
          <button 
            @click="activeTab = 'hub'" 
            class="inline-flex items-center gap-2 px-4 py-2 rounded-full bg-[#161a29] hover:bg-[#20253d] text-zinc-300 font-bold text-xs transition-colors cursor-pointer"
          >
            <span>&larr;</span>
            <span>Trở về Tổng quan Hub</span>
          </button>
          <span class="text-xs font-bold text-rose-400 bg-rose-500/20 px-3 py-1 rounded-full border border-rose-500/30">
            Chứng cứ Nhật ký Gian lận
          </span>
        </div>

        <div class="golden-frame">
          <div class="golden-beam"></div>
          <div class="frame-content p-6 space-y-4">
            <div>
              <h3 class="font-bold text-lg text-white">Ảnh Bằng Chứng Vi Phạm AI Tự Động Ghi Nhận</h3>
              <p class="text-xs text-zinc-400 mt-0.5">Hình ảnh webcam chụp thời gian thực khi có người lạ hoặc chuyển tab</p>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4 pt-2">
              <div class="p-4 rounded-xl bg-[#181c2e] border border-rose-500/30 space-y-3">
                <div class="flex items-center justify-between">
                  <span class="text-xs font-bold text-rose-400">Sự vụ #01 &bull; 10:24:15</span>
                  <span class="text-[10px] bg-rose-500/20 text-rose-300 px-2 py-0.5 rounded font-bold">2 KHUÔN MẶT</span>
                </div>
                <div class="h-40 rounded-lg bg-zinc-950 flex items-center justify-center border border-zinc-800 text-zinc-500 text-xs font-mono">
                  [ẢNH WEBCAM ĐÃ LƯU TRÊN SERVER]
                </div>
                <p class="text-xs text-zinc-300">Phát hiện người thứ hai xuất hiện trong khung hình thí sinh B21DCCN045.</p>
              </div>

              <div class="p-4 rounded-xl bg-[#181c2e] border border-amber-500/30 space-y-3">
                <div class="flex items-center justify-between">
                  <span class="text-xs font-bold text-amber-400">Sự vụ #02 &bull; 10:31:02</span>
                  <span class="text-[10px] bg-amber-500/20 text-amber-300 px-2 py-0.5 rounded font-bold">THOÁT TOÀN MÀN HÌNH</span>
                </div>
                <div class="h-40 rounded-lg bg-zinc-950 flex items-center justify-center border border-zinc-800 text-zinc-500 text-xs font-mono">
                  [LOG HỆ THỐNG: WINDOW BLUR EVENT]
                </div>
                <p class="text-xs text-zinc-300">Thí sinh thoát fullscreen hoặc mở cửa sổ ứng dụng khác lần 1/3.</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- ======================================================== -->
      <!-- TAB 6: FAQ & REGULATIONS (Direct In-Place View) -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'faq'" class="space-y-6 animate-fadeIn">
        <div class="flex items-center justify-between">
          <button 
            @click="activeTab = 'hub'" 
            class="inline-flex items-center gap-2 px-4 py-2 rounded-full bg-[#161a29] hover:bg-[#20253d] text-zinc-300 font-bold text-xs transition-colors cursor-pointer"
          >
            <span>&larr;</span>
            <span>Trở về Tổng quan Hub</span>
          </button>
          <span class="text-xs font-bold text-purple-400 bg-purple-500/20 px-3 py-1 rounded-full border border-purple-500/30">
            Hỏi Đáp &amp; Quy Chế
          </span>
        </div>

        <div class="golden-frame">
          <div class="golden-beam"></div>
          <div class="frame-content p-6 space-y-4">
            <h3 class="font-bold text-lg text-white">Câu Hỏi Thường Gặp Về Hệ Thống EduGuard</h3>
            
            <div class="divide-y divide-zinc-800 pt-2">
              <div v-for="(item, idx) in faqItems" :key="idx" class="py-4">
                <button 
                  @click="toggleFaq(idx)" 
                  class="w-full text-left flex items-center justify-between gap-4 text-sm font-bold text-white hover:text-blue-400 transition-colors cursor-pointer"
                >
                  <span>{{ item.q }}</span>
                  <span class="text-zinc-500">&darr;</span>
                </button>
                <div v-if="openFaq === idx" class="pt-3 text-xs sm:text-sm text-zinc-400 leading-relaxed">
                  {{ item.a }}
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

    </main>

    <!-- FLOATING AI ASSISTANT WIDGET (Like "Hỏi Rosie - Trợ lý VGS" in user's image) -->
    <div class="fixed bottom-6 right-6 z-50">
      <button 
        @click="isAssistantOpen = !isAssistantOpen"
        class="flex items-center gap-3 px-4 py-2.5 rounded-full bg-[#161928] hover:bg-[#1e2338] border border-blue-500/40 text-white shadow-2xl shadow-blue-600/30 transition-all cursor-pointer group"
      >
        <div class="relative w-8 h-8 rounded-full bg-gradient-to-tr from-blue-600 to-indigo-500 flex items-center justify-center text-xs font-bold text-white">
          <span>AI</span>
          <span class="absolute bottom-0 right-0 w-2.5 h-2.5 rounded-full bg-emerald-500 border-2 border-[#161928]"></span>
        </div>
        <div class="text-left text-xs">
          <span class="font-bold block text-white group-hover:text-blue-400 transition-colors">Hỏi EduAI</span>
          <span class="text-[10px] text-zinc-400 block -mt-0.5">Trợ lý Khảo thí</span>
        </div>
      </button>

      <!-- Assistant Popup Drawer -->
      <div v-if="isAssistantOpen" class="absolute bottom-16 right-0 w-80 sm:w-96 rounded-2xl bg-[#111420] border border-blue-500/30 shadow-2xl p-4 space-y-4 animate-fadeIn z-50">
        <div class="flex items-center justify-between pb-3 border-b border-zinc-800">
          <div class="flex items-center gap-2">
            <span class="w-2 h-2 rounded-full bg-emerald-500"></span>
            <span class="text-xs font-bold text-white">EduAI Trợ lý Khảo thí Trực tuyến</span>
          </div>
          <button @click="isAssistantOpen = false" class="text-zinc-500 hover:text-white text-xs cursor-pointer">&times;</button>
        </div>

        <div class="space-y-2 text-xs text-zinc-300 max-h-60 overflow-y-auto">
          <div class="p-2.5 rounded-lg bg-[#181c2e]">
            👋 Xin chào! Tôi có thể giải đáp nhanh về quy chế thi, cách cấp quyền Webcam hoặc cách tính điểm CTT. Bạn muốn hỏi gì?
          </div>
        </div>

        <div class="space-y-1.5 pt-2 border-t border-zinc-800">
          <span class="text-[10px] font-bold text-zinc-500 uppercase">Gợi ý nhanh:</span>
          <button @click="activeTab = 'faq'; isAssistantOpen = false" class="w-full text-left p-2 rounded bg-[#181c2e] hover:bg-[#20253d] text-xs text-blue-300 transition-colors block">
            ❓ Thí sinh bị rớt mạng xử lý thế nào?
          </button>
          <button @click="activeTab = 'ctt'; isAssistantOpen = false" class="w-full text-left p-2 rounded bg-[#181c2e] hover:bg-[#20253d] text-xs text-blue-300 transition-colors block">
            📊 Cách tính độ phân cách đề thi Kelley 27%?
          </button>
        </div>
      </div>
    </div>

    <!-- Minimal Dark Footer -->
    <footer class="border-t border-zinc-800/80 bg-[#07090e] text-zinc-500 py-6 text-xs text-center relative z-10">
      <div class="max-w-[1400px] mx-auto px-4 flex flex-col sm:flex-row items-center justify-between gap-3">
        <p>© 2026-2027 EduGuard AI Proctoring &bull; Đồ án Tốt nghiệp Kỹ thuật Phần mềm</p>
        <p>Phát triển trên nền tảng .NET 9 Web API &amp; Vue 3</p>
      </div>
    </footer>

  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, onUnmounted } from 'vue'
import api from '../api/axios'
import { useAuthStore } from '../stores/auth'

const auth = useAuthStore()

// ACTIVE TAB (Zero page scrolling - instant in-place switching)
const activeTab = ref<'hub' | 'exam' | 'ctt' | 'leaderboard' | 'logs' | 'faq'>('hub')

// UI States
const isMobileMenuOpen = ref(false)
const isSearchOpen = ref(false)
const searchQuery = ref('')
const isAssistantOpen = ref(false)

// 1. Database Real Stats
interface SystemStats {
  totalTeachers: number
  totalStudents: number
  totalExams: number
  totalSessions: number
  totalCheating: number
}

const stats = ref<SystemStats>({
  totalTeachers: 0,
  totalStudents: 0,
  totalExams: 0,
  totalSessions: 0,
  totalCheating: 0
})

// 2. Interactive Simulation Scenario (Normal vs Two Faces vs Tab Escape)
const demoScenario = ref<'normal' | 'two_faces' | 'tab_escape'>('normal')

// 3. Countdown timer for simulated exam
const timerSeconds = ref(38 * 60 + 24)
let timerInterval: any = null

const formattedTimeLeft = computed(() => {
  const mins = Math.floor(timerSeconds.value / 60)
  const secs = timerSeconds.value % 60
  return `${mins.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`
})

// 4. Interactive Questions Strip
const activeQuestionIndex = ref(4)
const userAnswers = reactive<{ [key: number]: string }>({
  0: 'A',
  1: 'B',
  2: 'B',
  3: 'B',
  4: 'B'
})

const demoQuestions = [
  {
    question: "Kiến trúc máy tính Von Neumann bao gồm những thành phần cơ bản nào?",
    options: [
      { key: "A", text: "CPU (ALU & Control Unit), Bộ nhớ chính, Hệ thống Vào/Ra (I/O) và Bus kết nối" },
      { key: "B", text: "GPU, Ổ cứng SSD, Màn hình hiển thị và Bàn phím" },
      { key: "C", text: "Khối ALU, Thanh ghi tập lệnh, BIOS và ROM" },
      { key: "D", text: "Bộ nhớ RAM, Bộ xử lý CPU, Bộ nhớ đệm Cache L1 và Mainboard" }
    ]
  },
  {
    question: "Thanh ghi Program Counter (PC) trong CPU có chức năng chính nào?",
    options: [
      { key: "A", text: "Lưu trữ kết quả tạm thời của các phép toán số học và logic" },
      { key: "B", text: "Chứa địa chỉ ô nhớ của lệnh kế tiếp sẽ được nạp vào để thực thi" },
      { key: "C", text: "Đếm số chu kỳ xung nhịp (Clock Cycles) đã trôi qua của hệ thống" },
      { key: "D", text: "Điều khiển và phân luồng dữ liệu truyền trên thanh ghi hệ thống" }
    ]
  },
  {
    question: "Giao thức nào hoạt động ở tầng Giao vận (Transport Layer) đảm bảo truyền dữ liệu tin cậy (Reliable)?",
    options: [
      { key: "A", text: "UDP (User Datagram Protocol)" },
      { key: "B", text: "TCP (Transmission Control Protocol) có cơ chế bắt tay 3 bước" },
      { key: "C", text: "IP (Internet Protocol)" },
      { key: "D", text: "ICMP (Internet Control Message Protocol)" }
    ]
  },
  {
    question: "Bộ nhớ đệm (Cache Memory L1/L2/L3) trong máy tính được thiết kế nhằm mục đích chính gì?",
    options: [
      { key: "A", text: "Tăng dung lượng lưu trữ dữ liệu vĩnh viễn cho hệ điều hành" },
      { key: "B", text: "Thu hẹp khoảng cách chênh lệch tốc độ giữa CPU siêu nhanh và RAM chính" },
      { key: "C", text: "Thay thế hoàn toàn bộ nhớ RAM vật lý để tiết kiệm điện năng" },
      { key: "D", text: "Bảo vệ máy tính chống lại mã độc tấn công qua bộ nhớ" }
    ]
  },
  {
    question: "Trong mô hình OSI (Open Systems Interconnection), tầng nào chịu trách nhiệm định tuyến các gói tin (Packet Routing) giữa các mạng khác nhau?",
    options: [
      { key: "A", text: "Tầng Liên kết dữ liệu (Data Link Layer)" },
      { key: "B", text: "Tầng Mạng (Network Layer) sử dụng địa chỉ logic IP" },
      { key: "C", text: "Tầng Giao vận (Transport Layer)" },
      { key: "D", text: "Tầng Ứng dụng (Application Layer)" }
    ]
  }
]

const currentQuestion = computed(() => demoQuestions[activeQuestionIndex.value])

const alertSubmitExam = () => {
  alert("Đây là giao diện mô phỏng phòng thi thật của EduGuard! Khi bạn đăng ký và tạo ca thi thật, hệ thống sẽ tự động chấm điểm và ghi lại toàn bộ nhật ký vi phạm.")
}

// 5. FAQ Accordion
const openFaq = ref<number | null>(0)
const toggleFaq = (idx: number) => {
  openFaq.value = openFaq.value === idx ? null : idx
}

const faqItems = [
  {
    q: "Hệ thống có yêu cầu sinh viên phải cài đặt thêm phần mềm nào không?",
    a: "Không. Toàn bộ hệ thống EduGuard hoạt động 100% trên nền tảng trình duyệt web (Google Chrome, Microsoft Edge, Cốc Cốc...). Mô hình AI xử lý nhận diện khuôn mặt và thuật toán phát hiện chuyển tab thực thi trực tiếp bằng JavaScript trên trình duyệt của sinh viên."
  },
  {
    q: "Hệ thống xử lý thế nào khi thí sinh bị rớt mạng trong lúc thi?",
    a: "Các câu trả lời của thí sinh được lưu tạm thời trên trình duyệt. Khi kết nối mạng phục hồi, hệ thống sẽ tự động đồng bộ câu trả lời về máy chủ. Đồng thời, thời gian làm bài vẫn được đếm chính xác theo thời gian đóng ca thi đã cấu hình."
  },
  {
    q: "Giảng viên có thể xem lại các bằng chứng vi phạm như thế nào?",
    a: "Tại mục 'Nhật ký vi phạm', giảng viên có thể xem danh sách toàn bộ các sự vụ vi phạm trong ca thi kèm ảnh webcam chụp khoảnh khắc vi phạm (ví dụ: phát hiện 2 người, mất mặt, chuyển tab). Giảng viên có thể lập biên bản kỷ luật mẫu A4 có ảnh đối chiếu để gửi Hội đồng khảo thí."
  },
  {
    q: "Chức năng Whitelist khóa phòng theo MSSV hoạt động ra sao?",
    a: "Giảng viên dán danh sách Mã số sinh viên (MSSV) của lớp học phần vào cấu hình đề thi. Khi kích hoạt chế độ này, chỉ những thí sinh có MSSV trong danh sách mới có thể nhập mã PIN vào thi. Tài khoản ngoài danh sách sẽ bị từ chối truy cập."
  }
]

onMounted(async () => {
  timerInterval = setInterval(() => {
    if (timerSeconds.value > 0) {
      timerSeconds.value--
    } else {
      timerSeconds.value = 38 * 60 + 24
    }
  }, 1000)

  try {
    const res = await api.get('/Public/stats')
    stats.value = res.data
  } catch (error) {
    console.error("Failed to load real stats", error)
  }
})

onUnmounted(() => {
  if (timerInterval) clearInterval(timerInterval)
})
</script>

<style scoped>
/* ========================================================= */
/* ANIMATED MOVING GOLDEN BORDER (Viền chuyển động khung vàng khi hover) */
/* ========================================================= */
@keyframes border-spin {
  0% {
    transform: rotate(0deg);
  }
  100% {
    transform: rotate(360deg);
  }
}

.golden-frame {
  position: relative;
  border-radius: 1.25rem;
  padding: 1.5px;
  overflow: hidden;
  background: rgba(39, 39, 42, 0.4);
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
}

.golden-frame:hover {
  background: rgba(245, 158, 11, 0.4);
  box-shadow: 0 0 28px -5px rgba(245, 158, 11, 0.28);
  transform: translateY(-2px);
}

.golden-frame .golden-beam {
  position: absolute;
  inset: -150%;
  background: conic-gradient(
    from 0deg,
    transparent 0deg,
    transparent 270deg,
    rgba(245, 158, 11, 0.2) 295deg,
    #f59e0b 320deg,
    #fef08a 345deg,
    #f59e0b 358deg,
    transparent 360deg
  );
  opacity: 0;
  transition: opacity 0.3s ease;
  animation: border-spin 3s linear infinite;
  pointer-events: none;
  z-index: 1;
}

.golden-frame:hover .golden-beam {
  opacity: 1;
}

.golden-frame .frame-content {
  position: relative;
  z-index: 2;
  border-radius: calc(1.25rem - 1.5px);
  background: #111420;
  height: 100%;
  width: 100%;
}

/* Scanline Beam for Webcam Feed */
.scanline-beam {
  position: absolute;
  left: 0;
  right: 0;
  height: 2px;
  background: linear-gradient(90deg, transparent, rgba(52, 211, 153, 0.8), transparent);
  box-shadow: 0 0 10px rgba(52, 211, 153, 0.7);
  animation: scanline 2.8s ease-in-out infinite alternate;
  pointer-events: none;
  z-index: 10;
}

@keyframes scanline {
  0% { top: 5%; opacity: 0.2; }
  50% { opacity: 0.9; }
  100% { top: 92%; opacity: 0.2; }
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(6px); }
  to { opacity: 1; transform: translateY(0); }
}

.animate-fadeIn {
  animation: fadeIn 0.25s cubic-bezier(0.16, 1, 0.3, 1) forwards;
}
</style>
