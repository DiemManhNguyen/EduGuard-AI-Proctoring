<template>
  <div
    class="min-h-screen bg-[var(--color-paper)] font-sans text-[var(--color-ink)] flex flex-col overflow-x-clip"
    :class="{ 'is-tab-hidden': isTabHidden }"
  >

    <!-- 1. Sticky Navy Masthead + Scroll Progress Bar -->
    <header
      class="sticky top-0 z-40 bg-[var(--color-board)]/95 backdrop-blur-md text-[var(--color-board-type)] border-b border-[var(--color-graphite-border)] transition-shadow duration-200"
      :class="isScrolled ? 'shadow-lg shadow-[#041022]/25' : ''"
    >
      <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between gap-4">

        <!-- Brand Seal -->
        <button
          @click="switchMainTab('hub')"
          type="button"
          class="flex items-center gap-2.5 shrink-0 cursor-pointer text-left focus-visible:outline-white active:scale-[0.97] transition-transform duration-150"
        >
          <div class="w-8 h-8 rounded-lg bg-[var(--color-accent)] flex items-center justify-center text-[var(--color-accent-ink)]">
            <svg class="w-4 h-4" aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span class="font-bold text-lg tracking-tight text-[var(--color-board-type)] whitespace-nowrap">EduGuard</span>
        </button>

        <!-- 2 Focused Navigation Tabs -->
        <nav class="hidden md:flex items-center h-full gap-2" aria-label="Điều hướng chính">
          <button
            @click="switchMainTab('hub')"
            type="button"
            class="h-full px-3 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-b-2"
            :class="activeTab === 'hub' ? 'border-[var(--color-board-type)] text-[var(--color-board-type)] font-semibold' : 'border-transparent text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)]'"
          >
            Tổng quan
          </button>

          <button
            @click="switchMainTab('guide')"
            type="button"
            class="h-full px-3 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-b-2"
            :class="activeTab === 'guide' ? 'border-[var(--color-board-type)] text-[var(--color-board-type)] font-semibold' : 'border-transparent text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)]'"
          >
            Quy chế và CTT
          </button>
        </nav>

        <!-- Auth Actions -->
        <div class="flex items-center gap-2 shrink-0">
          <template v-if="auth.token">
            <router-link
              :to="dashboardRoute"
              class="inline-flex items-center justify-center px-3.5 py-2 text-xs sm:text-sm font-semibold rounded-lg bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
            >
              {{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}
            </router-link>
          </template>

          <template v-else>
            <router-link
              to="/login"
              class="hidden sm:inline-flex text-xs sm:text-sm font-medium text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)] px-3 py-2 rounded-lg transition-colors duration-150 cursor-pointer whitespace-nowrap"
            >
              Đăng nhập
            </router-link>

            <router-link
              to="/register"
              class="inline-flex items-center justify-center px-3.5 py-2 text-xs sm:text-sm font-semibold rounded-lg bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
            >
              Tạo tài khoản
            </router-link>
          </template>

          <button
            @click="isMobileMenuOpen = !isMobileMenuOpen"
            type="button"
            aria-label="Mở menu điều hướng"
            class="md:hidden p-2 rounded-lg bg-[var(--color-graphite-2)] text-[var(--color-board-type)] border border-[var(--color-graphite-border)] transition-colors duration-150 cursor-pointer"
          >
            <svg v-if="!isMobileMenuOpen" class="w-5 h-5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
            </svg>
            <svg v-else class="w-5 h-5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>
      </div>

      <!-- Scroll-linked Progress Bar (updated via rAF transform, zero Vue re-render) -->
      <div class="h-[2px] w-full bg-white/10 overflow-hidden" aria-hidden="true">
        <div
          ref="scrollProgressRef"
          class="h-full w-full origin-left bg-gradient-to-r from-sky-400 via-blue-500 to-emerald-400 will-change-transform"
          style="transform: scaleX(0);"
        ></div>
      </div>

      <!-- Mobile Menu -->
      <div v-if="isMobileMenuOpen" class="md:hidden bg-[var(--color-board)] border-t border-[var(--color-graphite-border)] px-4 py-3 space-y-1">
        <button @click="switchMainTab('hub'); isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-[var(--color-board-type)] hover:bg-[var(--color-graphite-2)] rounded-md transition-colors duration-150 cursor-pointer">Tổng quan</button>
        <button @click="switchMainTab('guide'); isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-[var(--color-board-type)] hover:bg-[var(--color-graphite-2)] rounded-md transition-colors duration-150 cursor-pointer">Quy chế và CTT</button>
        <router-link v-if="!auth.token" to="/login" @click="isMobileMenuOpen = false" class="block px-3 py-2 text-sm font-medium text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)] border-t border-[var(--color-graphite-border)] mt-2 pt-3">Đăng nhập</router-link>
      </div>
    </header>

    <!-- MAIN CONTENT -->
    <main class="w-full flex-1">

      <!-- ======================================================== -->
      <!-- TAB 1: LANDING HUB                                       -->
      <!-- ======================================================== -->
      <div v-if="activeTab === 'hub'">

        <!-- SECTION 1: FULL-BLEED NAVY HERO WITH PARALLAX CAMPUS BACKDROP & LIVE AI STATION -->
        <section
          ref="heroSectionRef"
          v-reveal="{ immediate: true }"
          class="relative overflow-hidden bg-[var(--color-board)] text-[var(--color-board-type)] border-b border-[var(--color-graphite-border)]"
        >
          <!-- Subtle Parallax University Campus Backdrop -->
          <img
            ref="heroBgRef"
            :src="campusBg"
            alt=""
            aria-hidden="true"
            class="absolute inset-0 w-full h-[115%] -top-[7%] object-cover object-center opacity-25 select-none pointer-events-none will-change-transform"
          />
          <div
            aria-hidden="true"
            class="absolute inset-0 bg-gradient-to-br from-[#071A33]/94 via-[#071A33]/82 to-[#041022]/94 pointer-events-none"
          ></div>
          <div
            aria-hidden="true"
            class="hero-dot-grid absolute inset-0 pointer-events-none opacity-40"
          ></div>

          <div class="relative z-10 max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-12 lg:py-16">
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-10 items-center">

              <!-- Left: Headline (instant first-paint), Staggered Subcopy, CTAs & Capability Metrics -->
              <div class="lg:col-span-5 space-y-6">
                <div class="space-y-4">
                  <div class="hero-stagger-1 inline-flex items-center gap-2 px-3 py-1 rounded-full bg-white/10 backdrop-blur-sm border border-white/15 text-xs font-medium text-sky-200">
                    <span class="relative flex h-2 w-2">
                      <span class="status-ping absolute inline-flex h-full w-full rounded-full bg-emerald-400 opacity-75"></span>
                      <span class="relative inline-flex rounded-full h-2 w-2 bg-emerald-400"></span>
                    </span>
                    <span>Giám sát khảo thí AI đa kênh trên trình duyệt</span>
                  </div>

                  <h1 class="landing-display text-3xl sm:text-4xl lg:text-[42px] font-bold text-[var(--color-board-type)] leading-[1.12] tracking-tight">
                    Thi trực tuyến chuẩn khảo thí đại học.
                  </h1>

                  <p class="hero-stagger-2 text-sm sm:text-base text-slate-200/90 leading-relaxed max-w-[46ch]">
                    Tổ chức phòng thi theo lớp học phần, sinh đề từ ngân hàng câu hỏi theo ma trận, giám sát AI 3 lớp trực tiếp trên trình duyệt và phân tích đề thi chuẩn CTT.
                  </p>
                </div>

                <div class="hero-stagger-3 flex flex-wrap items-center gap-3">
                  <router-link
                    :to="auth.token ? dashboardRoute : '/register'"
                    data-primary-action
                    class="group inline-flex items-center gap-2 px-5 py-2.5 rounded-lg text-sm font-semibold bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap shadow-sm"
                  >
                    <span>{{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}</span>
                    <svg class="w-4 h-4 transition-transform duration-200 group-hover:translate-x-0.5 motion-reduce:transform-none" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M13.5 4.5 21 12m0 0-7.5 7.5M21 12H3" />
                    </svg>
                  </router-link>

                  <button
                    @click="switchMainTab('guide')"
                    type="button"
                    class="px-5 py-2.5 rounded-lg text-sm font-medium bg-white/10 text-[var(--color-board-type)] border border-white/20 hover:bg-white/15 active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
                  >
                    Xem quy chế &amp; CTT
                  </button>
                </div>

                <!-- Concise Capability Metrics -->
                <div class="hero-stagger-4 border-t border-white/15 pt-5 grid grid-cols-3 gap-4">
                  <div>
                    <span class="num text-lg sm:text-xl font-bold text-[var(--color-board-type)] block">3 vai trò</span>
                    <span class="text-xs text-slate-300/80 mt-0.5 block">Admin · GV · SV</span>
                  </div>
                  <div>
                    <span class="num text-lg sm:text-xl font-bold text-[var(--color-board-type)] block">3 lớp AI</span>
                    <span class="text-xs text-slate-300/80 mt-0.5 block">Mặt · Màn hình · Mic</span>
                  </div>
                  <div>
                    <span class="num text-lg sm:text-xl font-bold text-[var(--color-board-type)] block">0 cài đặt</span>
                    <span class="text-xs text-slate-300/80 mt-0.5 block">Chạy WebGL trực tiếp</span>
                  </div>
                </div>
              </div>

              <!-- Right: Live Animated Interactive AI Proctoring Station -->
              <div class="lg:col-span-7 hero-stagger-card">
                <div
                  data-thesis
                  @mouseenter="isDemoPaused = true"
                  @mouseleave="isDemoPaused = false"
                  class="bg-[var(--color-paper-card)] text-[var(--color-ink)] border border-white/20 rounded-xl overflow-hidden shadow-2xl shadow-[#030B17]/50"
                >

                  <!-- Station Header & 3-Scenario Interactive Tabs -->
                  <div class="px-4 sm:px-5 py-3 bg-[var(--color-paper-2)] border-b border-[var(--color-rule-2)] flex flex-col sm:flex-row sm:items-center justify-between gap-2.5">
                    <div class="flex items-center gap-2">
                      <span class="w-2 h-2 rounded-full bg-emerald-500 animate-dot"></span>
                      <span class="font-semibold text-xs sm:text-sm text-[var(--color-ink)]">
                        Hồ sơ giám sát #08 · Kiến trúc máy tính
                      </span>
                    </div>

                    <div class="inline-flex border border-[var(--color-rule-2)] rounded-lg overflow-hidden bg-[var(--color-paper-card)] self-start sm:self-auto" role="tablist" aria-label="Chọn kịch bản giám sát AI">
                      <button
                        v-for="(tab, tIdx) in demoTabs"
                        :key="tab.key"
                        @click="selectDemoScenario(tab.key)"
                        type="button"
                        role="tab"
                        :aria-selected="demoScenario === tab.key"
                        class="relative px-2.5 sm:px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
                        :class="[
                          tIdx < demoTabs.length - 1 ? 'border-r border-[var(--color-rule-2)]' : '',
                          demoScenario === tab.key ? tab.activeClass : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'
                        ]"
                      >
                        {{ tab.label }}
                        <!-- Auto-cycle progress underline -->
                        <span
                          v-if="demoScenario === tab.key && !isDemoPaused && !isTabHidden"
                          :key="demoCycleKey"
                          class="demo-progress-bar absolute bottom-0 left-0 right-0 h-[2px] bg-white/80 origin-left"
                        ></span>
                      </button>
                    </div>
                  </div>

                  <!-- Station Split Spread -->
                  <div class="grid grid-cols-1 sm:grid-cols-12 divide-y sm:divide-y-0 sm:divide-x divide-[var(--color-rule)]">

                    <!-- Left: Animated Live Sensor Viewport -->
                    <div class="sm:col-span-6 p-4 bg-[var(--color-paper)]">
                      <div class="relative h-64 rounded-lg bg-[#061529] border border-slate-700/80 p-3.5 flex flex-col justify-between text-[var(--color-board-type)] overflow-hidden">

                        <!-- Subtle Camera Grid Background -->
                        <div class="cam-grid absolute inset-0 opacity-20 pointer-events-none" aria-hidden="true"></div>

                        <!-- Telemetry Header -->
                        <div class="relative z-10 flex items-center justify-between text-[11px]">
                          <span class="inline-flex items-center gap-1.5 font-medium">
                            <span
                              class="w-2 h-2 rounded-full animate-dot"
                              :class="demoScenario === 'normal' ? 'bg-emerald-400' : (demoScenario === 'two_faces' ? 'bg-rose-400' : 'bg-amber-400')"
                            ></span>
                            <span>{{ demoScenario === 'normal' ? 'CAM-01 · 68 điểm mốc' : (demoScenario === 'two_faces' ? 'CAM-01 · 2 khuôn mặt' : 'SCREEN · Chuyển tab') }}</span>
                          </span>
                          <span class="num text-slate-300 bg-white/10 px-1.5 py-0.5 rounded">{{ formattedTimeLeft }}</span>
                        </div>

                        <!-- Center Animated Visual Stage -->
                        <Transition name="panel-swap" mode="out-in">
                          <!-- Scenario 1: Biometric Laser Scan Sweep -->
                          <div v-if="demoScenario === 'normal'" key="normal" class="relative z-10 flex-1 flex flex-col items-center justify-center py-2">
                            <div class="relative w-32 h-28 flex items-center justify-center">
                              <!-- Animated vertical scan beam -->
                              <div class="scan-laser absolute inset-x-3 h-[2px] bg-gradient-to-r from-transparent via-emerald-400 to-transparent shadow-[0_0_12px_#34d399]" aria-hidden="true"></div>
                              <svg class="w-28 h-24 text-emerald-400" aria-hidden="true" viewBox="0 0 120 100" fill="none">
                                <path d="M14 24V12h12M106 24V12H94M14 76v12h12M106 76v12H94" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"/>
                                <ellipse cx="60" cy="48" rx="22" ry="26" stroke="currentColor" stroke-width="1.5" stroke-dasharray="4 3" class="mesh-orbit"/>
                                <circle cx="51" cy="43" r="2" fill="currentColor" class="landmark-pulse"/>
                                <circle cx="69" cy="43" r="2" fill="currentColor" class="landmark-pulse"/>
                                <path d="M60 44v9M53 60c2.5 2 11.5 2 14 0" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/>
                                <circle cx="60" cy="24" r="1.5" fill="currentColor" class="landmark-pulse"/>
                                <circle cx="43" cy="54" r="1.5" fill="currentColor" class="landmark-pulse"/>
                                <circle cx="77" cy="54" r="1.5" fill="currentColor" class="landmark-pulse"/>
                              </svg>
                            </div>
                            <span class="text-xs font-medium text-emerald-300">Khớp ảnh thẻ · Euclid d = 0,24 &lt; 0,50</span>
                          </div>

                          <!-- Scenario 2: Dual Face Lock-on + Live Audio Waveform -->
                          <div v-else-if="demoScenario === 'two_faces'" key="two_faces" class="relative z-10 flex-1 flex flex-col items-center justify-center py-2 gap-1.5">
                            <svg class="w-36 h-24 text-rose-400" aria-hidden="true" viewBox="0 0 150 100" fill="none">
                              <rect x="10" y="14" width="54" height="68" rx="4" stroke="currentColor" stroke-width="1.8"/>
                              <circle cx="37" cy="39" r="10" stroke="currentColor" stroke-width="1.6"/>
                              <path d="M22 69c2.5-8 27.5-8 30 0" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/>
                              <g class="alert-box-pulse">
                                <rect x="82" y="14" width="54" height="68" rx="4" stroke="currentColor" stroke-width="2" stroke-dasharray="5 3"/>
                                <circle cx="109" cy="39" r="10" stroke="currentColor" stroke-width="1.6"/>
                                <path d="M94 69c2.5-8 27.5-8 30 0" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/>
                              </g>
                            </svg>
                            <!-- Mini live voice spike bars -->
                            <div class="flex items-end gap-1 h-4" aria-hidden="true">
                              <span v-for="b in 9" :key="b" class="eq-bar w-1 rounded-full bg-rose-400" :style="{ '--bar-delay': `${b * 90}ms` }"></span>
                            </div>
                            <span class="text-xs font-medium text-rose-300">Phát hiện 2 khuôn mặt &amp; âm thanh nhắc bài</span>
                          </div>

                          <!-- Scenario 3: Tab Escape + Shutter Capture Flash -->
                          <div v-else key="tab_escape" class="relative z-10 flex-1 flex flex-col items-center justify-center py-2 gap-1.5">
                            <div class="relative w-36 h-24 flex items-center justify-center">
                              <div class="shutter-flash absolute inset-2 rounded bg-amber-300/20 pointer-events-none" aria-hidden="true"></div>
                              <svg class="w-36 h-24 text-amber-400" aria-hidden="true" viewBox="0 0 150 100" fill="none">
                                <rect x="14" y="14" width="122" height="72" rx="4" stroke="currentColor" stroke-width="1.8"/>
                                <path d="M14 31h122" stroke="currentColor" stroke-width="1.4"/>
                                <circle cx="24" cy="22.5" r="2.2" fill="currentColor"/>
                                <circle cx="33" cy="22.5" r="2.2" fill="currentColor"/>
                                <rect x="44" y="18" width="38" height="9" rx="2" fill="currentColor" fill-opacity="0.25"/>
                                <rect x="86" y="18" width="38" height="9" rx="2" stroke="currentColor" stroke-width="1.3" class="tab-escape-slide"/>
                                <path d="M52 46l16 16m0-16L52 62" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"/>
                                <rect x="80" y="44" width="42" height="26" rx="2" stroke="currentColor" stroke-width="1.4" stroke-dasharray="3 2" class="alert-box-pulse"/>
                              </svg>
                            </div>
                            <span class="text-xs font-medium text-amber-300">Tự động chụp toàn màn hình lưu S3</span>
                          </div>
                        </Transition>

                        <!-- Bottom Sensor Strip -->
                        <div class="relative z-10 grid grid-cols-3 gap-2 pt-2.5 border-t border-white/15 text-[11px] text-center">
                          <div>
                            <span class="text-slate-400 block">Webcam</span>
                            <span class="font-semibold transition-colors duration-200" :class="demoScenario === 'two_faces' ? 'text-rose-400' : 'text-emerald-400'">
                              {{ demoScenario === 'two_faces' ? '2 khuôn mặt' : 'Ổn định' }}
                            </span>
                          </div>
                          <div>
                            <span class="text-slate-400 block">Toàn màn</span>
                            <span class="font-semibold transition-colors duration-200" :class="demoScenario === 'tab_escape' ? 'text-amber-400' : 'text-emerald-400'">
                              {{ demoScenario === 'tab_escape' ? 'Rời tab' : 'Đang khóa' }}
                            </span>
                          </div>
                          <div>
                            <span class="text-slate-400 block">Âm thanh</span>
                            <span class="font-semibold transition-colors duration-200" :class="demoScenario === 'two_faces' ? 'text-rose-400' : 'text-emerald-400'">
                              {{ demoScenario === 'two_faces' ? 'Đang ghi âm' : 'Yên tĩnh' }}
                            </span>
                          </div>
                        </div>
                      </div>
                    </div>

                    <!-- Right: Verdict, Stamp & Live Event Ledger -->
                    <div class="sm:col-span-6 p-4 sm:p-5 flex flex-col justify-between gap-4">
                      <Transition name="panel-swap" mode="out-in">
                        <div :key="demoScenario" class="flex-1 flex flex-col justify-between gap-4">
                          <div class="space-y-2.5">
                            <div class="flex items-start justify-between gap-3">
                              <h2 class="text-lg font-bold text-[var(--color-ink)] leading-snug">
                                {{ currentScenario.title }}
                              </h2>
                              <span
                                class="registry-stamp shrink-0 whitespace-nowrap"
                                :class="demoScenario === 'normal'
                                  ? 'text-[var(--color-ok)] border-[var(--color-ok)] bg-[var(--color-ok-soft)]'
                                  : 'text-[var(--color-bad)] border-[var(--color-bad)] bg-[var(--color-bad-soft)]'"
                              >
                                {{ demoScenario === 'normal' ? 'ĐẠT QUY CHẾ' : 'LẬP BIÊN BẢN' }}
                              </span>
                            </div>
                            <p class="text-xs sm:text-sm text-[var(--color-ink-2)] leading-relaxed">
                              {{ currentScenario.description }}
                            </p>
                          </div>

                          <!-- Timestamped Event Ledger -->
                          <div class="border-t border-[var(--color-rule)] pt-3 space-y-2 text-xs">
                            <div v-for="(ev, idx) in currentScenario.events" :key="idx" class="flex items-center justify-between gap-2">
                              <span class="inline-flex items-center gap-1.5 text-[var(--color-ink)] font-medium truncate">
                                <span
                                  class="w-1.5 h-1.5 rounded-full shrink-0"
                                  :class="demoScenario === 'normal' ? 'bg-emerald-500' : (demoScenario === 'two_faces' ? 'bg-rose-500' : 'bg-amber-500')"
                                ></span>
                                <span class="truncate">{{ ev.label }}</span>
                              </span>
                              <span class="num text-[var(--color-muted)] shrink-0">{{ ev.time }}</span>
                            </div>
                          </div>

                          <!-- Summary Strip -->
                          <div class="border-t border-[var(--color-rule)] pt-3 flex items-center justify-between text-xs">
                            <div>
                              <span class="text-[var(--color-muted)]">Chỉ số rủi ro CRI: </span>
                              <span class="num font-semibold" :class="demoScenario === 'normal' ? 'text-[var(--color-ok)]' : 'text-[var(--color-bad)]'">
                                {{ demoScenario === 'normal' ? '0% · Thấp' : (demoScenario === 'two_faces' ? '45% · Trung bình' : '25% · Lưu ý') }}
                              </span>
                            </div>
                            <span class="font-semibold text-[var(--color-accent)]">
                              {{ demoScenario === 'normal' ? 'Khớp ảnh thẻ' : 'Lưu bằng chứng S3' }}
                            </span>
                          </div>
                        </div>
                      </Transition>
                    </div>

                  </div>
                </div>
              </div>

            </div>
          </div>
        </section>

        <!-- SECTION 2: 3-ROLE INSTITUTIONAL WORKSPACE (ADMIN · TEACHER · STUDENT) -->
        <section class="bg-[var(--color-paper)] border-b border-[var(--color-rule)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 lg:py-16 space-y-6">

            <div v-reveal class="reveal-item flex flex-col md:flex-row md:items-end justify-between gap-4">
              <div class="space-y-1.5">
                <span class="text-xs font-semibold uppercase tracking-wider text-[var(--color-accent)] block">Phân quyền hai lớp JWT</span>
                <h2 class="landing-section text-2xl sm:text-3xl font-bold text-[var(--color-ink)] tracking-tight">
                  Phân quyền rạch ròi theo mô hình đào tạo đại học.
                </h2>
                <p class="text-sm text-[var(--color-ink-2)] max-w-[60ch]">
                  Cô lập dữ liệu theo giảng viên và lớp học phần, đảm bảo đúng người đúng lớp từ lúc tạo đề đến khi hậu kiểm và xuất bảng điểm.
                </p>
              </div>

              <!-- Role Switcher Tabs with Animated Gliding Indicator -->
              <div class="relative inline-grid grid-cols-3 p-1 border border-[var(--color-rule-2)] rounded-lg bg-[var(--color-paper-2)] self-start" role="tablist" aria-label="Chọn vai trò hệ thống">
                <span
                  aria-hidden="true"
                  class="absolute top-1 bottom-1 left-1 w-[calc((100%-8px)/3)] rounded-md bg-[var(--color-board)] shadow-sm transition-transform duration-250 ease-out motion-reduce:transition-none"
                  :style="{ transform: `translateX(${activeRoleIndex * 100}%)` }"
                ></span>
                <button
                  v-for="roleItem in roleTabs"
                  :key="roleItem.key"
                  @click="activeRole = roleItem.key"
                  type="button"
                  role="tab"
                  :aria-selected="activeRole === roleItem.key"
                  class="relative z-10 px-3.5 py-2 text-xs font-semibold transition-colors duration-200 cursor-pointer whitespace-nowrap text-center rounded-md"
                  :class="activeRole === roleItem.key ? 'text-[var(--color-board-type)]' : 'text-[var(--color-ink-2)] hover:text-[var(--color-ink)]'"
                >
                  {{ roleItem.label }}
                </button>
              </div>
            </div>

            <!-- Ruled Role Detail Sheet -->
            <div v-reveal="{ delay: 90 }" class="reveal-item bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] rounded-xl shadow-sm overflow-hidden">
              <Transition name="panel-swap" mode="out-in">
                <div :key="activeRole" class="grid grid-cols-1 lg:grid-cols-12 divide-y lg:divide-y-0 lg:divide-x divide-[var(--color-rule)]">

                  <!-- Left: Capabilities List -->
                  <div class="lg:col-span-5 p-6 space-y-5">
                    <div class="space-y-1.5">
                      <h3 class="text-xl font-bold text-[var(--color-ink)]">
                        {{ currentRoleData.heading }}
                      </h3>
                      <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                        {{ currentRoleData.summary }}
                      </p>
                    </div>

                    <ul class="divide-y divide-[var(--color-rule)] border-t border-[var(--color-rule)]">
                      <li v-for="(feat, fIdx) in currentRoleData.points" :key="fIdx" class="py-3 flex items-start gap-3 text-sm text-[var(--color-ink-2)]">
                        <span class="w-5 h-5 rounded-full bg-[var(--color-accent-soft)] text-[var(--color-accent)] flex items-center justify-center shrink-0 mt-0.5">
                          <svg class="w-3.5 h-3.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.4">
                            <path stroke-linecap="round" stroke-linejoin="round" d="m4.5 12.75 6 6 9-13.5" />
                          </svg>
                        </span>
                        <span>{{ feat }}</span>
                      </li>
                    </ul>
                  </div>

                  <!-- Right: Clean Registry Table Preview -->
                  <div class="lg:col-span-7 p-6 bg-[var(--color-paper)] flex flex-col justify-between gap-4">
                    <div class="flex items-center justify-between">
                      <span class="text-xs font-semibold text-[var(--color-ink)]">{{ currentRoleData.tableTitle }}</span>
                      <span class="num text-xs font-medium text-[var(--color-accent)] bg-[var(--color-accent-soft)] px-2.5 py-1 rounded-md">{{ currentRoleData.tableTag }}</span>
                    </div>

                    <div class="border border-[var(--color-rule-2)] bg-[var(--color-paper-card)] rounded-lg overflow-x-auto">
                      <table class="w-full text-left border-collapse text-xs">
                        <thead>
                          <tr class="bg-[var(--color-paper-2)] border-b border-[var(--color-rule)] text-[var(--color-muted)] font-semibold">
                            <th class="py-2.5 px-3.5">{{ currentRoleData.columns[0] }}</th>
                            <th class="py-2.5 px-3.5">{{ currentRoleData.columns[1] }}</th>
                            <th class="py-2.5 px-3.5 text-right">{{ currentRoleData.columns[2] }}</th>
                          </tr>
                        </thead>
                        <tbody class="divide-y divide-[var(--color-rule)]">
                          <tr v-for="(row, rowIdx) in currentRoleData.rows" :key="rowIdx" class="hover:bg-[var(--color-paper)]/70 transition-colors duration-150">
                            <td class="py-2.5 px-3.5 font-medium text-[var(--color-ink)]">{{ row.col1 }}</td>
                            <td class="py-2.5 px-3.5 text-[var(--color-ink-2)] num">{{ row.col2 }}</td>
                            <td class="py-2.5 px-3.5 text-right font-semibold" :class="row.ok ? 'text-[var(--color-ok)]' : 'text-[var(--color-accent)]'">
                              {{ row.col3 }}
                            </td>
                          </tr>
                        </tbody>
                      </table>
                    </div>

                    <div class="flex items-center justify-between text-xs text-[var(--color-muted)]">
                      <span>{{ currentRoleData.footerNote }}</span>
                      <router-link :to="auth.token ? dashboardRoute : '/register'" class="inline-flex items-center gap-1 font-semibold text-[var(--color-accent)] hover:underline">
                        <span>Trải nghiệm ngay</span>
                        <svg class="w-3.5 h-3.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                          <path stroke-linecap="round" stroke-linejoin="round" d="M13.5 4.5 21 12m0 0-7.5 7.5M21 12H3" />
                        </svg>
                      </router-link>
                    </div>
                  </div>

                </div>
              </Transition>
            </div>
          </div>
        </section>

        <!-- SECTION 3: 3-CHANNEL ANIMATED VISUAL FEATURE SHOWCASE -->
        <section class="bg-[var(--color-paper-card)] border-b border-[var(--color-rule)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 lg:py-16 space-y-8">

            <div v-reveal class="reveal-item space-y-1.5">
              <span class="text-xs font-semibold uppercase tracking-wider text-[var(--color-accent)] block">Công nghệ giám sát &amp; khảo thí trực quan</span>
              <h2 class="landing-section text-2xl sm:text-3xl font-bold text-[var(--color-ink)] tracking-tight">
                Ba kênh bằng chứng tách biệt, không báo lỗi oan.
              </h2>
              <p class="text-sm text-[var(--color-ink-2)] max-w-[64ch]">
                Xử lý trực tiếp trên trình duyệt thí sinh theo nguyên tắc “AI cảnh báo đa kênh – Giảng viên hậu kiểm và kết luận”.
              </p>
            </div>

            <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">

              <!-- Feature Visual Card 1: Animated Screen & Tab Guard -->
              <article v-reveal="{ delay: 0 }" class="reveal-item feature-card bg-[var(--color-paper)] border border-[var(--color-rule-2)] rounded-xl overflow-hidden flex flex-col justify-between shadow-sm">
                <!-- Animated Mini Stage -->
                <div class="h-48 bg-[#071A33] p-4 relative overflow-hidden flex flex-col justify-between">
                  <div class="cam-grid absolute inset-0 opacity-20 pointer-events-none" aria-hidden="true"></div>
                  <div class="relative z-10 flex items-center justify-between text-[11px] text-slate-300">
                    <span class="font-semibold text-amber-300">Kênh 1 · Giám sát màn hình</span>
                    <span class="px-1.5 py-0.5 rounded bg-amber-500/20 text-amber-300 font-medium">Chụp tự động</span>
                  </div>

                  <!-- Animated Mini Browser Window -->
                  <div class="relative z-10 my-auto mx-auto w-full max-w-[260px] rounded-lg border border-slate-600/80 bg-[#0d2444] overflow-hidden shadow-lg">
                    <div class="flex items-center gap-1.5 px-2.5 py-1.5 bg-[#0a1c36] border-b border-slate-700/80">
                      <span class="w-2 h-2 rounded-full bg-rose-400/80"></span>
                      <span class="w-2 h-2 rounded-full bg-amber-400/80"></span>
                      <span class="w-2 h-2 rounded-full bg-emerald-400/80"></span>
                      <span class="ml-2 px-2 py-0.5 rounded bg-sky-500/20 text-[10px] text-sky-200 font-medium">Phòng thi #08</span>
                      <span class="tab-rogue px-2 py-0.5 rounded bg-amber-500/25 border border-amber-400/50 text-[10px] text-amber-200 font-medium">Tra cứu...</span>
                    </div>
                    <div class="relative p-3 space-y-2">
                      <div class="shutter-flash absolute inset-0 bg-amber-300/15 pointer-events-none"></div>
                      <div class="h-2 w-3/4 rounded bg-slate-600/60"></div>
                      <div class="h-2 w-1/2 rounded bg-slate-600/40"></div>
                      <div class="flex items-center justify-between pt-1">
                        <span class="text-[10px] text-amber-300 font-semibold">Phát hiện rời toàn màn hình</span>
                        <span class="capture-pill text-[10px] px-1.5 py-0.5 rounded bg-emerald-500/20 text-emerald-300 font-medium">Lưu S3 ✓</span>
                      </div>
                    </div>
                  </div>
                </div>

                <div class="p-5 flex-1 flex flex-col justify-between gap-4">
                  <div class="space-y-1.5">
                    <h3 class="text-base font-bold text-[var(--color-ink)]">Chuyển tab hoặc thoát toàn màn hình</h3>
                    <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                      Chụp ngay ảnh màn hình thực tế khi rời tab lưu lên kho đối tượng S3 và tự động miễn trừ hộp thoại cấp quyền camera, micro lần đầu.
                    </p>
                  </div>
                  <div class="border border-[var(--color-rule)] bg-[var(--color-paper-card)] px-3 py-2 rounded-lg flex items-center justify-between text-xs">
                    <span class="text-[var(--color-muted)]">Chống báo oan</span>
                    <span class="font-semibold text-[var(--color-ok)]">Miễn trừ cấp quyền đầu</span>
                  </div>
                </div>
              </article>

              <!-- Feature Visual Card 2: Animated Biometric Face WebGL -->
              <article v-reveal="{ delay: 100 }" class="reveal-item feature-card bg-[var(--color-paper)] border border-[var(--color-rule-2)] rounded-xl overflow-hidden flex flex-col justify-between shadow-sm">
                <!-- Animated Mini Stage -->
                <div class="h-48 bg-[#071A33] p-4 relative overflow-hidden flex flex-col justify-between">
                  <div class="cam-grid absolute inset-0 opacity-20 pointer-events-none" aria-hidden="true"></div>
                  <div class="relative z-10 flex items-center justify-between text-[11px] text-slate-300">
                    <span class="font-semibold text-sky-300">Kênh 2 · Nhận diện WebGL</span>
                    <span class="px-1.5 py-0.5 rounded bg-emerald-500/20 text-emerald-300 font-medium">128D Vector</span>
                  </div>

                  <!-- Animated Biometric Face Radar -->
                  <div class="relative z-10 my-auto flex items-center justify-center gap-4">
                    <div class="relative w-24 h-24 rounded-lg border border-sky-400/40 bg-[#0a1f3d] flex items-center justify-center overflow-hidden">
                      <div class="scan-laser absolute inset-x-1 h-[2px] bg-gradient-to-r from-transparent via-sky-400 to-transparent shadow-[0_0_10px_#38bdf8]"></div>
                      <svg class="w-16 h-16 text-sky-300" aria-hidden="true" viewBox="0 0 80 80" fill="none">
                        <path d="M10 20V10h10M70 20V10H60M10 60v10h10M70 60v10H60" stroke="currentColor" stroke-width="2" stroke-linecap="round"/>
                        <ellipse cx="40" cy="40" rx="16" ry="20" stroke="currentColor" stroke-width="1.5" stroke-dasharray="3 3"/>
                        <circle cx="34" cy="36" r="1.8" fill="#34d399" class="landmark-pulse"/>
                        <circle cx="46" cy="36" r="1.8" fill="#34d399" class="landmark-pulse"/>
                        <path d="M40 37v7M35 48c2 1.8 8 1.8 10 0" stroke="#34d399" stroke-width="1.5" stroke-linecap="round"/>
                      </svg>
                    </div>
                    <div class="space-y-2 text-left">
                      <div class="text-[11px] text-slate-300 font-medium">Khoảng cách Euclid</div>
                      <div class="w-28 h-2 rounded-full bg-white/10 overflow-hidden">
                        <div class="euclid-bar h-full w-3/4 rounded-full bg-gradient-to-r from-emerald-400 to-sky-400 origin-left"></div>
                      </div>
                      <div class="text-[11px] font-semibold text-emerald-300 num">d = 0,26 &lt; 0,50 ✓</div>
                      <div class="text-[10px] text-slate-400">68 điểm mốc · 1 người</div>
                    </div>
                  </div>
                </div>

                <div class="p-5 flex-1 flex flex-col justify-between gap-4">
                  <div class="space-y-1.5">
                    <h3 class="text-base font-bold text-[var(--color-ink)]">Điểm danh khuôn mặt &amp; phát hiện nhiều người</h3>
                    <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                      Mô hình thị giác chạy trực tiếp trên trình duyệt giúp không tốn GPU máy chủ; phát hiện rời ghế, che camera hoặc có người hỗ trợ.
                    </p>
                  </div>
                  <div class="border border-[var(--color-rule)] bg-[var(--color-paper-card)] px-3 py-2 rounded-lg flex items-center justify-between text-xs">
                    <span class="text-[var(--color-muted)]">Xác thực sinh trắc</span>
                    <span class="num font-semibold text-[var(--color-accent)]">Ảnh hồ sơ ↔ Webcam 68 điểm</span>
                  </div>
                </div>
              </article>

              <!-- Feature Visual Card 3: Animated Audio Ring Buffer + CTT Chart -->
              <article v-reveal="{ delay: 200 }" class="reveal-item feature-card bg-[var(--color-paper)] border border-[var(--color-rule-2)] rounded-xl overflow-hidden flex flex-col justify-between shadow-sm">
                <!-- Animated Mini Stage -->
                <div class="h-48 bg-[#071A33] p-4 relative overflow-hidden flex flex-col justify-between">
                  <div class="cam-grid absolute inset-0 opacity-20 pointer-events-none" aria-hidden="true"></div>
                  <div class="relative z-10 flex items-center justify-between text-[11px] text-slate-300">
                    <span class="font-semibold text-emerald-300">Kênh 3 · Âm thanh &amp; CTT</span>
                    <span class="px-1.5 py-0.5 rounded bg-sky-500/20 text-sky-300 font-medium">Kelley 27%</span>
                  </div>

                  <!-- Split Mini Stage: Audio Ring Buffer + Rising CTT Score Bars -->
                  <div class="relative z-10 my-auto grid grid-cols-2 gap-3 items-end">
                    <!-- Left: Audio Equalizer -->
                    <div class="rounded-lg bg-[#0a1f3d] border border-slate-700/80 p-2.5 space-y-2">
                      <span class="text-[10px] text-slate-300 block">Bộ đệm âm thanh</span>
                      <div class="relative h-12 flex items-end justify-between gap-1 px-0.5">
                        <div class="absolute inset-x-0 top-3 border-t border-dashed border-rose-400/60" aria-hidden="true"></div>
                        <span v-for="n in 8" :key="n" class="eq-bar-calm w-1.5 rounded-t bg-sky-400" :style="{ '--bar-delay': `${n * 110}ms` }"></span>
                      </div>
                      <span class="text-[10px] text-sky-300 font-medium block">Chỉ lưu khi vượt ngưỡng</span>
                    </div>

                    <!-- Right: Animated CTT Rising Bars (translateY inside clipped track per Rule B9) -->
                    <div class="rounded-lg bg-[#0a1f3d] border border-slate-700/80 p-2.5 space-y-2">
                      <span class="text-[10px] text-slate-300 block">Phổ điểm &amp; Chỉ số P/D</span>
                      <div class="h-12 flex items-end justify-between gap-1.5 px-1">
                        <div v-for="(bar, bIdx) in cttMiniBars" :key="bIdx" class="flex-1 h-full flex items-end overflow-hidden">
                          <div
                            class="ctt-bar w-full rounded-t"
                            :class="bar.color"
                            :style="{ height: bar.h, '--ctt-delay': `${bIdx * 80}ms` }"
                          ></div>
                        </div>
                      </div>
                      <span class="text-[10px] text-emerald-300 font-medium block num">P = 0,62 · D = 0,44</span>
                    </div>
                  </div>
                </div>

                <div class="p-5 flex-1 flex flex-col justify-between gap-4">
                  <div class="space-y-1.5">
                    <h3 class="text-base font-bold text-[var(--color-ink)]">Thu âm bộ đệm vòng &amp; đo lường CTT</h3>
                    <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                      Chỉ đóng gói đoạn ghi âm ngắn khi âm lượng vượt ngưỡng nhằm bảo vệ quyền riêng tư; tự động tính độ khó P, độ phân cách D và phương án nhiễu.
                    </p>
                  </div>
                  <div class="border border-[var(--color-rule)] bg-[var(--color-paper-card)] px-3 py-2 rounded-lg flex items-center justify-between text-xs">
                    <span class="text-[var(--color-muted)]">Ngưỡng chuẩn Kelley 27%</span>
                    <span class="num font-semibold text-[var(--color-ink)]">0,40 ≤ P &lt; 0,85 · D ≥ 0,30</span>
                  </div>
                </div>
              </article>

            </div>
          </div>
        </section>

        <!-- SECTION 4: ANIMATED WORKFLOW PIPELINE (4 STEPS) -->
        <section class="bg-[var(--color-paper)] border-b border-[var(--color-rule)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 lg:py-16 space-y-8">
            <div v-reveal class="reveal-item space-y-1.5">
              <span class="text-xs font-semibold uppercase tracking-wider text-[var(--color-accent)] block">Quy trình khảo thí khép kín</span>
              <h2 class="landing-section text-2xl sm:text-3xl font-bold text-[var(--color-ink)] tracking-tight">
                Tổ chức kỳ thi chuyên nghiệp trong bốn bước.
              </h2>
              <p class="text-sm text-[var(--color-ink-2)] max-w-[60ch]">
                Từ khâu nhập danh sách sinh viên đầu học kỳ, sinh đề ma trận cho đến giám sát trực tiếp, hậu kiểm nhân văn và phân tích chất lượng câu hỏi.
              </p>
            </div>

            <div v-reveal class="reveal-item relative">
              <!-- Animated Horizontal Connector Line (desktop) -->
              <div class="hidden lg:block absolute top-7 left-10 right-10 h-[2px] bg-[var(--color-rule)] overflow-hidden" aria-hidden="true">
                <div class="workflow-line h-full w-full bg-gradient-to-r from-[#071A33] via-blue-600 to-emerald-500 origin-left"></div>
              </div>

              <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
                <div
                  v-for="(step, sIdx) in workflowSteps"
                  :key="sIdx"
                  v-reveal="{ delay: sIdx * 90 }"
                  class="reveal-item feature-card relative bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] rounded-xl p-5 space-y-3 shadow-sm"
                >
                  <div class="flex items-center justify-between">
                    <span class="inline-flex items-center justify-center w-9 h-9 rounded-lg bg-[var(--color-board)] text-[var(--color-board-type)] font-bold text-xs num shadow-sm">
                      0{{ sIdx + 1 }}
                    </span>
                    <span class="text-[11px] font-medium px-2 py-0.5 rounded-md bg-[var(--color-paper-2)] text-[var(--color-muted)]">
                      {{ step.tag }}
                    </span>
                  </div>
                  <div class="space-y-1.5">
                    <h3 class="text-sm font-bold text-[var(--color-ink)]">{{ step.title }}</h3>
                    <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">{{ step.desc }}</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </section>

        <!-- SECTION 5: INTERACTIVE VISUAL HIGHLIGHT — QUESTION BANK MATRIX & LIVE CAMERA WALL -->
        <section class="bg-[var(--color-paper-card)] border-b border-[var(--color-rule)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 lg:py-16 space-y-8">

            <div v-reveal class="reveal-item space-y-1.5">
              <span class="text-xs font-semibold uppercase tracking-wider text-[var(--color-accent)] block">Điểm nổi bật dành cho giảng viên</span>
              <h2 class="landing-section text-2xl sm:text-3xl font-bold text-[var(--color-ink)] tracking-tight">
                Sinh đề theo ma trận &amp; Tường Camera gia hạn giờ trực tiếp.
              </h2>
            </div>

            <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">

              <!-- Highlight 1: Matrix Exam Generator Visual -->
              <div v-reveal="{ delay: 0 }" class="reveal-item feature-card bg-[var(--color-paper)] border border-[var(--color-rule-2)] rounded-xl p-6 space-y-5 shadow-sm">
                <div class="flex items-start justify-between gap-3">
                  <div>
                    <h3 class="text-lg font-bold text-[var(--color-ink)]">Ngân hàng câu hỏi &amp; sinh đề ma trận</h3>
                    <p class="text-sm text-[var(--color-ink-2)] mt-1">
                      Nhập hàng loạt từ Word/Excel, phân loại Dễ – Trung bình – Khó và rút ngẫu nhiên không trùng lặp cho từng ca thi.
                    </p>
                  </div>
                  <span class="shrink-0 text-xs font-semibold px-2.5 py-1 rounded-md bg-[var(--color-accent-soft)] text-[var(--color-accent)]">
                    Tự động hóa
                  </span>
                </div>

                <!-- Animated Matrix Bars -->
                <div class="bg-[var(--color-paper-card)] border border-[var(--color-rule)] rounded-lg p-4 space-y-3">
                  <div class="flex items-center justify-between text-xs font-semibold text-[var(--color-ink)]">
                    <span>Cấu trúc ma trận đề mẫu (40 câu)</span>
                    <span class="num text-[var(--color-ok)]">Đủ quỹ câu hỏi ✓</span>
                  </div>
                  <div class="space-y-2.5">
                    <div v-for="(tier, idx) in matrixTiers" :key="tier.label" class="space-y-1">
                      <div class="flex items-center justify-between text-xs">
                        <span class="font-medium text-[var(--color-ink-2)]">{{ tier.label }}</span>
                        <span class="num font-semibold text-[var(--color-ink)]">{{ tier.count }}</span>
                      </div>
                      <div class="h-2 w-full rounded-full bg-[var(--color-paper-2)] overflow-hidden">
                        <div
                          class="matrix-fill h-full rounded-full origin-left"
                          :class="tier.barClass"
                          :style="{ width: tier.pct, '--fill-delay': `${idx * 140}ms` }"
                        ></div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              <!-- Highlight 2: Live Camera Wall & Time Extension Visual -->
              <div v-reveal="{ delay: 110 }" class="reveal-item feature-card bg-[var(--color-paper)] border border-[var(--color-rule-2)] rounded-xl p-6 space-y-5 shadow-sm">
                <div class="flex items-start justify-between gap-3">
                  <div>
                    <h3 class="text-lg font-bold text-[var(--color-ink)]">Tường Camera trực tiếp &amp; gia hạn giờ (+1–120p)</h3>
                    <p class="text-sm text-[var(--color-ink-2)] mt-1">
                      Theo dõi ảnh thu nhỏ cập nhật mỗi 15 giây, ưu tiên thí sinh có cảnh báo lên đầu và bù giờ tức thời khi gặp sự cố mạng.
                    </p>
                  </div>
                  <span class="shrink-0 text-xs font-semibold px-2.5 py-1 rounded-md bg-[var(--color-ok-soft)] text-[var(--color-ok)]">
                    Thời gian thực
                  </span>
                </div>

                <!-- Animated 2x2 Mini Live Camera Grid -->
                <div class="grid grid-cols-2 gap-3">
                  <div
                    v-for="cam in liveWallTiles"
                    :key="cam.code"
                    class="rounded-lg border p-3 bg-[#071A33] text-white space-y-2 relative overflow-hidden"
                    :class="cam.warn ? 'border-amber-400/70' : 'border-slate-700'"
                  >
                    <div class="flex items-center justify-between text-[11px]">
                      <span class="font-semibold truncate">{{ cam.name }}</span>
                      <span class="w-2 h-2 rounded-full animate-dot shrink-0" :class="cam.dotClass"></span>
                    </div>
                    <div class="flex items-center justify-between text-[10px] text-slate-300">
                      <span class="num">{{ cam.progress }}</span>
                      <span class="px-1.5 py-0.5 rounded font-medium" :class="cam.badgeClass">{{ cam.status }}</span>
                    </div>
                  </div>
                </div>
              </div>

            </div>
          </div>
        </section>

        <!-- SECTION 6: CLOSING BAND WITH SUBTLE CAMPUS BACKDROP -->
        <section v-reveal class="reveal-item relative overflow-hidden bg-[var(--color-board)] text-[var(--color-board-type)]">
          <img
            :src="campusBg"
            alt=""
            aria-hidden="true"
            class="absolute inset-0 w-full h-full object-cover object-center opacity-20 select-none pointer-events-none"
          />
          <div aria-hidden="true" class="absolute inset-0 bg-gradient-to-r from-[#071A33]/95 via-[#071A33]/85 to-[#041022]/92 pointer-events-none"></div>

          <div class="relative z-10 max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-12 flex flex-col sm:flex-row sm:items-center justify-between gap-5">
            <div class="space-y-1.5">
              <h2 class="text-xl sm:text-2xl font-bold text-[var(--color-board-type)] tracking-tight">
                Sẵn sàng tổ chức kỳ thi trên EduGuard?
              </h2>
              <p class="text-sm text-slate-200/85">
                Vận hành trực tiếp trên Chrome, Edge và Brave — không cần cài phần mềm khóa máy, bảo vệ quyền riêng tư minh bạch.
              </p>
            </div>

            <router-link
              :to="auth.token ? dashboardRoute : '/register'"
              class="inline-flex items-center justify-center gap-2 px-5 py-2.5 text-sm font-semibold rounded-lg bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap shrink-0 self-start sm:self-center shadow-sm"
            >
              <span>{{ auth.token ? 'Mở bảng điều khiển' : 'Tạo tài khoản miễn phí' }}</span>
              <svg class="w-4 h-4" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path stroke-linecap="round" stroke-linejoin="round" d="M13.5 4.5 21 12m0 0-7.5 7.5M21 12H3" />
              </svg>
            </router-link>
          </div>
        </section>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 2: REGULATIONS & CTT (Consolidated Guide)            -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'guide'" class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-8">
        <button
          @click="switchMainTab('hub')"
          type="button"
          class="dossier-btn-secondary inline-flex items-center gap-2 px-3.5 py-2 rounded-lg text-xs font-medium active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
        >
          <svg class="w-3.5 h-3.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
          </svg>
          <span>Về trang tổng quan</span>
        </button>

        <!-- CTT Summary -->
        <div v-reveal="{ immediate: true }" class="reveal-item bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] rounded-xl p-6 space-y-4 shadow-sm">
          <div>
            <h2 class="text-xl font-bold text-[var(--color-ink)]">Đo lường chất lượng đề thi CTT (Kelley 27%)</h2>
            <p class="text-xs text-[var(--color-muted)] mt-1">Tự động phân tích sau khi kết thúc ca thi dựa trên điểm thô gốc và quy đổi phổ điểm thang 10 sang GPA 4.0.</p>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-3 border-t border-b border-[var(--color-rule)] divide-y md:divide-y-0 md:divide-x divide-[var(--color-rule)] text-xs">
            <div class="py-4 md:pr-5 space-y-1">
              <span class="font-semibold text-[var(--color-ink)] text-sm block">Độ khó chuẩn (P-value)</span>
              <span class="num font-semibold text-[var(--color-accent)] block">0,40 &le; P &lt; 0,85</span>
              <p class="text-[var(--color-muted)]">Tỷ lệ thí sinh trả lời đúng phù hợp tiêu chuẩn đánh giá đại học.</p>
            </div>
            <div class="py-4 md:px-5 space-y-1">
              <span class="font-semibold text-[var(--color-ink)] text-sm block">Độ phân cách tốt (D-index)</span>
              <span class="num font-semibold text-[var(--color-ok)] block">D &ge; 0,30</span>
              <p class="text-[var(--color-muted)]">Khả năng phân biệt rõ thí sinh nhóm cao 27% và nhóm thấp 27%.</p>
            </div>
            <div class="py-4 md:pl-5 space-y-1">
              <span class="font-semibold text-[var(--color-bad)] text-sm block">Câu hỏi đảo chiều</span>
              <span class="num font-semibold text-[var(--color-bad)] block">D &lt; 0</span>
              <p class="text-[var(--color-muted)]">Cảnh báo cần rà soát lại đáp án chuẩn hoặc câu dẫn gây hiểu nhầm.</p>
            </div>
          </div>
        </div>

        <!-- FAQ Accordion with Smooth CSS Grid Disclosure -->
        <div v-reveal="{ delay: 80 }" class="reveal-item bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] rounded-xl p-6 space-y-4 shadow-sm">
          <h2 class="text-xl font-bold text-[var(--color-ink)]">Quy chế và câu hỏi thường gặp</h2>

          <div class="divide-y divide-[var(--color-rule)] border-t border-[var(--color-rule)]">
            <div v-for="(item, idx) in faqItems" :key="idx" class="py-4">
              <button
                @click="toggleFaq(idx)"
                type="button"
                :aria-expanded="openFaq === idx"
                class="w-full text-left flex items-center justify-between gap-4 text-sm font-semibold text-[var(--color-ink)] hover:text-[var(--color-accent)] transition-colors duration-150 cursor-pointer"
              >
                <span>{{ item.q }}</span>
                <svg
                  class="w-4 h-4 text-[var(--color-muted)] shrink-0 transition-transform duration-300 ease-out motion-reduce:transition-none"
                  :class="openFaq === idx ? 'rotate-180 text-[var(--color-accent)]' : ''"
                  aria-hidden="true"
                  fill="none"
                  viewBox="0 0 24 24"
                  stroke="currentColor"
                >
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
                </svg>
              </button>
              <div class="accordion-panel" :data-open="openFaq === idx ? 'true' : 'false'">
                <div class="overflow-hidden">
                  <p class="accordion-body pt-3 text-sm text-[var(--color-ink-2)] leading-relaxed max-w-3xl">
                    {{ item.a }}
                  </p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

    </main>

    <!-- MINIMAL FOOTER -->
    <footer class="border-t border-[var(--color-rule)] bg-[var(--color-paper-card)] text-[var(--color-muted)]">
      <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-6 flex flex-col sm:flex-row items-center justify-between gap-3 text-xs">
        <div class="flex items-center gap-3">
          <span class="font-bold text-sm text-[var(--color-ink)]">EduGuard</span>
          <span class="h-3.5 w-px bg-[var(--color-rule-2)]" aria-hidden="true"></span>
          <span>Hệ thống Khảo thí và Giám sát AI</span>
        </div>

        <div class="flex items-center gap-5">
          <button @click="switchMainTab('guide')" type="button" class="hover:text-[var(--color-ink)] transition-colors duration-150 cursor-pointer">Quy chế và CTT</button>
          <router-link to="/login" class="hover:text-[var(--color-ink)] transition-colors duration-150">Đăng nhập</router-link>
        </div>
      </div>
    </footer>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, type Directive } from 'vue'
import { useAuthStore } from '../stores/auth'
import campusBg from '../assets/campus-bg.webp'

const auth = useAuthStore()

const dashboardRoute = computed(() =>
  auth.role === 'Teacher' || auth.role === 'Admin' ? '/teacher' : '/student'
)

const activeTab = ref<'hub' | 'guide'>('hub')
const isMobileMenuOpen = ref(false)
const isScrolled = ref(false)
const isTabHidden = ref(false)

const scrollProgressRef = ref<HTMLElement | null>(null)
const heroBgRef = ref<HTMLElement | null>(null)
const heroSectionRef = ref<HTMLElement | null>(null)

const switchMainTab = (tab: 'hub' | 'guide') => {
  activeTab.value = tab
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

// =========================================================================
// BI-DIRECTIONAL SCROLL REVEAL DIRECTIVE (vuốt xuống & vuốt lên mượt mà)
// =========================================================================
let scrollDir: 'down' | 'up' = 'down'
let lastScrollY = 0
const observedEls = new Set<HTMLElement>()
let revealObserver: IntersectionObserver | null = null

const getObserver = (): IntersectionObserver | null => {
  if (typeof window === 'undefined' || !('IntersectionObserver' in window)) return null
  if (!revealObserver) {
    revealObserver = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          const el = entry.target as HTMLElement
          if (entry.isIntersecting) {
            el.dataset.inview = 'true'
          } else if (entry.intersectionRatio === 0) {
            // Reset cleanly ONLY when completely outside viewport so scrolling back up re-triggers smoothly
            el.dataset.dir = scrollDir === 'down' ? 'from-top' : 'from-bottom'
            el.dataset.inview = 'false'
          }
        }
      },
      { threshold: [0, 0.12], rootMargin: '0px 0px -36px 0px' }
    )
  }
  return revealObserver
}

interface RevealBinding {
  delay?: number
  immediate?: boolean
}

const vReveal: Directive<HTMLElement, RevealBinding | undefined> = {
  mounted(el, binding) {
    const delay = binding.value?.delay ?? 0
    el.style.setProperty('--reveal-delay', `${delay}ms`)
    el.dataset.dir = 'from-bottom'

    if (binding.value?.immediate) {
      el.dataset.inview = 'true'
    } else {
      el.dataset.inview = 'false'
    }

    // Rule A17: immediately reveal if keyboard focus lands inside
    const onFocusIn = () => {
      el.dataset.inview = 'true'
    }
    el.addEventListener('focusin', onFocusIn)
    ;(el as HTMLElement & { _cleanupFocus?: () => void })._cleanupFocus = () =>
      el.removeEventListener('focusin', onFocusIn)

    const obs = getObserver()
    if (obs) {
      obs.observe(el)
      observedEls.add(el)
    } else {
      el.dataset.inview = 'true'
    }
  },
  unmounted(el) {
    ;(el as HTMLElement & { _cleanupFocus?: () => void })._cleanupFocus?.()
    revealObserver?.unobserve(el)
    observedEls.delete(el)
  }
}

// =========================================================================
// SCROLL-LINKED PROGRESS BAR & HERO PARALLAX (rAF directly on DOM — Rule A10)
// =========================================================================
let rafId: number | null = null
const prefersReducedMotion = () =>
  typeof window !== 'undefined' && window.matchMedia('(prefers-reduced-motion: reduce)').matches

const updateScrollEffects = () => {
  rafId = null
  const y = window.scrollY || 0
  if (Math.abs(y - lastScrollY) > 2) {
    scrollDir = y >= lastScrollY ? 'down' : 'up'
    lastScrollY = y
  }

  const nextScrolled = y > 12
  if (isScrolled.value !== nextScrolled) {
    isScrolled.value = nextScrolled
  }

  // Top progress bar
  if (scrollProgressRef.value) {
    const maxScroll = Math.max(1, document.documentElement.scrollHeight - window.innerHeight)
    const ratio = Math.min(1, Math.max(0, y / maxScroll))
    scrollProgressRef.value.style.transform = `scaleX(${ratio})`
  }

  // Subtle Hero background parallax (disabled under reduced motion)
  if (heroBgRef.value && !prefersReducedMotion()) {
    const shift = Math.min(48, y * 0.14)
    heroBgRef.value.style.transform = `translate3d(0, ${shift.toFixed(1)}px, 0)`
  }
}

const onScroll = () => {
  if (rafId === null) {
    rafId = window.requestAnimationFrame(updateScrollEffects)
  }
}

const onVisibilityChange = () => {
  isTabHidden.value = document.hidden
}

// =========================================================================
// INTERACTIVE AI PROCTORING STATION (AUTO-CYCLES + PAUSES ON INTERACTION)
// =========================================================================
type DemoScenario = 'normal' | 'two_faces' | 'tab_escape'
const demoScenario = ref<DemoScenario>('normal')
const isDemoPaused = ref(false)
const demoCycleKey = ref(0)

const demoTabs: { key: DemoScenario; label: string; activeClass: string }[] = [
  { key: 'normal', label: '1 người hợp lệ', activeClass: 'bg-[var(--color-board)] text-[var(--color-board-type)] font-semibold' },
  { key: 'two_faces', label: '2 người (vi phạm)', activeClass: 'bg-[var(--color-bad)] text-[var(--color-accent-ink)] font-semibold' },
  { key: 'tab_escape', label: 'Thoát tab', activeClass: 'bg-[var(--color-warn)] text-[var(--color-accent-ink)] font-semibold' }
]

const selectDemoScenario = (key: DemoScenario) => {
  demoScenario.value = key
  demoCycleKey.value++
}

const scenarioDetails: Record<
  DemoScenario,
  { title: string; description: string; events: { label: string; time: string }[] }
> = {
  normal: {
    title: 'Phiên thi tuân thủ quy chế',
    description: 'Khuôn mặt ổn định trước camera, cửa sổ toàn màn hình được khóa và không ghi nhận tiếng nhắc bài.',
    events: [
      { label: 'Xác thực khuôn mặt 128D đạt ngưỡng', time: '08:00:12' },
      { label: 'Khóa chế độ toàn màn hình ổn định', time: '08:14:05' }
    ]
  },
  two_faces: {
    title: 'Phát hiện 2 người trong phòng thi',
    description: 'Tự động lưu ảnh webcam đối chiếu ảnh thẻ kèm đoạn ghi âm môi trường vào hồ sơ hậu kiểm và biên bản A4.',
    events: [
      { label: 'AI phát hiện thêm khuôn mặt thứ 2', time: '08:16:40' },
      { label: 'Lưu ảnh webcam & đoạn thu âm lên S3', time: '08:16:42' }
    ]
  },
  tab_escape: {
    title: 'Phát hiện rời khỏi cửa sổ làm bài',
    description: 'Tự động chụp toàn bộ màn hình tại thời điểm chuyển tab làm bằng chứng và gửi cảnh báo cho giám thị.',
    events: [
      { label: 'Thoát khỏi cửa sổ toàn màn hình', time: '08:18:09' },
      { label: 'Chụp ảnh màn hình bằng chứng tự động', time: '08:18:10' }
    ]
  }
}

const currentScenario = computed(() => scenarioDetails[demoScenario.value])

// =========================================================================
// INTERACTIVE 3-ROLE SWITCHER
// =========================================================================
type SystemRole = 'admin' | 'teacher' | 'student'
const activeRole = ref<SystemRole>('teacher')

const roleTabs: { key: SystemRole; label: string }[] = [
  { key: 'admin', label: 'Quản trị viên' },
  { key: 'teacher', label: 'Giảng viên' },
  { key: 'student', label: 'Sinh viên' }
]

const activeRoleIndex = computed(() => roleTabs.findIndex((r) => r.key === activeRole.value))

const roleDetails: Record<
  SystemRole,
  {
    heading: string
    summary: string
    points: string[]
    tableTitle: string
    tableTag: string
    columns: [string, string, string]
    rows: { col1: string; col2: string; col3: string; ok: boolean }[]
    footerNote: string
  }
> = {
  admin: {
    heading: 'Quản trị viên (Phòng Khảo thí)',
    summary: 'Kiểm soát toàn bộ tài khoản, phân quyền truy cập và quản trị vòng đời dữ liệu bằng chứng đám mây.',
    points: [
      'Cấp quyền, khóa/mở khóa hoặc đặt lại mật khẩu có ràng buộc bảo vệ tối thiểu 1 Quản trị viên.',
      'Quản lý mã mời Giảng viên để chặn hoàn toàn việc tự đăng ký vượt quyền.',
      'Thống kê và dọn tệp ảnh/âm thanh quá hạn trên S3 định kỳ 24h nhưng vẫn bảo toàn điểm số.'
    ],
    tableTitle: 'Điều phối tài khoản & quản trị lưu trữ S3',
    tableTag: 'Quản trị hệ thống',
    columns: ['Họ và tên', 'Phân quyền', 'Trạng thái'],
    rows: [
      { col1: 'TS. Nguyễn Văn An', col2: 'Giảng viên · 3 lớp', col3: 'Đang hoạt động', ok: true },
      { col1: 'ThS. Trần Thị Bình', col2: 'Giảng viên · 2 lớp', col3: 'Đang hoạt động', ok: true },
      { col1: '1771020152 · Lê Minh', col2: 'Sinh viên · 4 lớp', col3: 'Đã xác thực', ok: true }
    ],
    footerNote: 'Tách biệt hoàn toàn quyền quản trị hệ thống với quyền coi thi.'
  },
  teacher: {
    heading: 'Giảng viên (Cán bộ coi thi)',
    summary: 'Quản lý lớp học phần, ngân hàng câu hỏi sinh đề ma trận, giám sát trực tiếp và hậu kiểm minh bạch.',
    points: [
      'Xây dựng ngân hàng câu hỏi (Dễ / Trung bình / Khó), nhập từ Word/Excel và sinh đề theo ma trận.',
      'Theo dõi Tường Camera 15 giây, gửi nhắc nhở và gia hạn thời gian trực tiếp (+1–120 phút).',
      'Hậu kiểm CRI, miễn trừ cảnh báo nhầm, áp dụng trừ 0/25/50%, xuất biên bản A4 & báo cáo CTT.'
    ],
    tableTitle: 'Sổ lớp học phần · INT1306-01 (Mạng máy tính)',
    tableTag: 'Mã lớp: K7M9QP',
    columns: ['Họ tên sinh viên', 'Mã SV', 'Liên kết TK'],
    rows: [
      { col1: 'Nguyễn Văn An', col2: '1771020101', col3: 'Đã liên kết TK', ok: true },
      { col1: 'Trần Thị Bình', col2: '1771020102', col3: 'Đã liên kết TK', ok: true },
      { col1: 'Phạm Hoàng Nam', col2: '1771020103', col3: 'Chờ ĐK khớp MSSV', ok: false }
    ],
    footerNote: 'Giảng viên chỉ thấy và chấm các lớp, ngân hàng câu hỏi và ca thi mình phụ trách.'
  },
  student: {
    heading: 'Sinh viên (Thí sinh)',
    summary: 'Xác nhận quyền riêng tư minh bạch, điểm danh khuôn mặt nhanh chóng và tự động lưu bài chống mất kết nối.',
    points: [
      'Đề thi của lớp đang theo học tự động hiển thị trên bảng điều khiển hoặc vào qua mã 6 số.',
      'Đọc và xác nhận đồng ý quyền riêng tư trước khi kích hoạt Webcam, Micro và chia sẻ màn hình.',
      'Tự động lưu đáp án theo thời gian thực, đồng bộ giờ gia hạn từ giám thị và niêm phong đáp án đến khi đóng ca.'
    ],
    tableTitle: 'Phòng thi được gán tự động theo lớp',
    tableTag: 'Trình duyệt Web',
    columns: ['Bài thi', 'Lớp học phần', 'Quyền vào thi'],
    rows: [
      { col1: 'Giữa kỳ Kiến trúc máy tính', col2: 'INT1306-01', col3: 'Mở qua lớp (không cần PIN)', ok: true },
      { col1: 'Kiểm tra Hệ điều hành', col2: 'INT1319-02', col3: 'Mở qua lớp (không cần PIN)', ok: true },
      { col1: 'Kỳ thi Olympic Tin học', col2: 'Tự do · PIN', col3: 'Nhập mã phòng 6 số', ok: false }
    ],
    footerNote: 'Bảo vệ đáp án chuẩn hoàn toàn tại máy chủ trước khi đóng ca thi.'
  }
}

const currentRoleData = computed(() => roleDetails[activeRole.value])

// =========================================================================
// ANIMATED DATA FOR SHOWCASE CARDS & WORKFLOW
// =========================================================================
const cttMiniBars = [
  { h: '28%', color: 'bg-rose-400' },
  { h: '48%', color: 'bg-amber-400' },
  { h: '88%', color: 'bg-emerald-400' },
  { h: '76%', color: 'bg-sky-400' },
  { h: '40%', color: 'bg-indigo-400' }
]

const workflowSteps = [
  {
    tag: 'Mã lớp 6 ký tự',
    title: 'Quản lý lớp học phần',
    desc: 'Tạo lớp theo học kỳ, sinh mã tham gia 6 ký tự hoặc nhập hàng loạt MSSV từ Excel để tự liên kết tài khoản.'
  },
  {
    tag: 'Ma trận độ khó',
    title: 'Ngân hàng câu hỏi & tạo đề',
    desc: 'Nhập câu hỏi hàng loạt kèm hình ảnh, sinh đề ngẫu nhiên theo ma trận Dễ – Trung bình – Khó và bật cấu hình AI.'
  },
  {
    tag: 'Tường Camera 15s',
    title: 'Giám sát trực tiếp đa kênh',
    desc: 'Theo dõi sĩ số thực, ảnh trực tiếp, ghi nhận bằng chứng khuôn mặt/màn hình/âm thanh và gia hạn giờ khi có sự cố.'
  },
  {
    tag: 'CRI & Kelley 27%',
    title: 'Hậu kiểm, biên bản & CTT',
    desc: 'Rà soát dòng thời gian CRI, miễn trừ lỗi nhầm hoặc trừ 0/25/50%, xuất biên bản A4 và phân tích chất lượng đề CTT.'
  }
]

const matrixTiers = [
  { label: 'Mức Dễ (Nhận biết & Thông hiểu)', count: '16 câu · 40%', pct: '40%', barClass: 'bg-emerald-500' },
  { label: 'Mức Trung bình (Vận dụng)', count: '16 câu · 40%', pct: '40%', barClass: 'bg-sky-500' },
  { label: 'Mức Khó (Vận dụng cao)', count: '8 câu · 20%', pct: '20%', barClass: 'bg-amber-500' }
]

const liveWallTiles = [
  { code: 'SV1', name: 'Nguyễn Minh Anh', progress: '32/40 câu · 08:21', status: 'Ổn định', warn: false, dotClass: 'bg-emerald-400', badgeClass: 'bg-emerald-500/20 text-emerald-300' },
  { code: 'SV2', name: 'Trần Quốc Bảo', progress: '28/40 câu · 08:21', status: '1 cảnh báo', warn: true, dotClass: 'bg-amber-400', badgeClass: 'bg-amber-500/20 text-amber-300' },
  { code: 'SV3', name: 'Lê Thu Hà', progress: '25/40 câu · 08:21', status: '+10p gia hạn', warn: false, dotClass: 'bg-sky-400', badgeClass: 'bg-sky-500/20 text-sky-300' },
  { code: 'SV4', name: 'Phạm Đức Huy', progress: '36/40 câu · 08:21', status: 'Ổn định', warn: false, dotClass: 'bg-emerald-400', badgeClass: 'bg-emerald-500/20 text-emerald-300' }
]

// Countdown timer & auto-cycling demo scenario
const timerSeconds = ref(38 * 60 + 24)
let timerInterval: ReturnType<typeof setInterval> | null = null
let demoInterval: ReturnType<typeof setInterval> | null = null

const formattedTimeLeft = computed(() => {
  const mins = Math.floor(timerSeconds.value / 60)
  const secs = timerSeconds.value % 60
  return `${mins.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`
})

// FAQ Accordion
const openFaq = ref<number | null>(0)
const toggleFaq = (idx: number) => {
  openFaq.value = openFaq.value === idx ? null : idx
}

const faqItems = [
  {
    q: 'Hệ thống có yêu cầu sinh viên phải cài đặt thêm phần mềm nào không?',
    a: 'Không. Toàn bộ hệ thống EduGuard hoạt động 100% trên trình duyệt web (Chrome, Edge, Brave). AI nhận diện khuôn mặt, thu âm bộ đệm vòng và phát hiện chuyển tab chạy trực tiếp trên trình duyệt của thí sinh.'
  },
  {
    q: 'Hệ thống xử lý thế nào khi thí sinh bị rớt mạng hoặc gặp sự cố trong lúc thi?',
    a: 'Các câu trả lời được tự động lưu liên tục về máy chủ. Khi kết nối phục hồi, hệ thống khôi phục nguyên vẹn bài làm và thời gian còn lại chuẩn theo máy chủ; đồng thời giám thị có thể cấp thêm 1–120 phút gia hạn trực tiếp.'
  },
  {
    q: 'Giảng viên có thể xem lại các bằng chứng vi phạm và hậu kiểm như thế nào?',
    a: 'Tại mục Nhật ký vi phạm, giảng viên xem dòng thời gian CRI (0–100%), bản đồ nhiệt 12 phân đoạn, ảnh chụp màn hình/webcam và đoạn ghi âm từ S3; có quyền miễn trừ cảnh báo nhầm, áp dụng trừ 0/25/50% trên điểm thô gốc và xuất biên bản mẫu A4.'
  },
  {
    q: 'Cơ chế Lớp học phần, Ngân hàng câu hỏi và Whitelist khóa phòng hoạt động ra sao?',
    a: 'Giảng viên xây dựng ngân hàng câu hỏi theo môn học và 3 mức độ (Dễ, Trung bình, Khó) để sinh đề ngẫu nhiên theo ma trận; nhập danh sách MSSV một lần cho cả Lớp học phần hoặc bật Whitelist riêng cho từng ca thi.'
  }
]

onMounted(() => {
  window.addEventListener('scroll', onScroll, { passive: true })
  document.addEventListener('visibilitychange', onVisibilityChange)
  updateScrollEffects()

  timerInterval = setInterval(() => {
    if (document.hidden) return
    if (timerSeconds.value > 0) {
      timerSeconds.value--
    } else {
      timerSeconds.value = 38 * 60 + 24
    }
  }, 1000)

  const order: DemoScenario[] = ['normal', 'two_faces', 'tab_escape']
  demoInterval = setInterval(() => {
    if (isDemoPaused.value || document.hidden || prefersReducedMotion()) return
    const heroEl = heroSectionRef.value
    if (heroEl && heroEl.dataset.inview === 'false') return
    const nextIdx = (order.indexOf(demoScenario.value) + 1) % order.length
    demoScenario.value = order[nextIdx]
    demoCycleKey.value++
  }, 6000)
})

onUnmounted(() => {
  window.removeEventListener('scroll', onScroll)
  document.removeEventListener('visibilitychange', onVisibilityChange)
  if (rafId !== null) cancelAnimationFrame(rafId)
  if (timerInterval) clearInterval(timerInterval)
  if (demoInterval) clearInterval(demoInterval)
  revealObserver?.disconnect()
  revealObserver = null
})
</script>

<style scoped>
/* Animate UI exact curves: ease.out = cubic-bezier(0.23, 1, 0.32, 1), ease.soft = cubic-bezier(0.215, 0.61, 0.355, 1) */
.landing-display,
.landing-section {
  overflow-wrap: break-word;
  min-width: 0;
  text-wrap: balance;
}

.hero-dot-grid {
  background-image: radial-gradient(rgba(255, 255, 255, 0.16) 1px, transparent 1px);
  background-size: 24px 24px;
}

.cam-grid {
  background-image:
    linear-gradient(to right, rgba(148, 163, 184, 0.25) 1px, transparent 1px),
    linear-gradient(to bottom, rgba(148, 163, 184, 0.25) 1px, transparent 1px);
  background-size: 22px 22px;
}

/* First-paint Hero stagger (main H1 stays instant per page.md recipe) */
.hero-stagger-1 { animation: heroRise 0.45s cubic-bezier(0.23, 1, 0.32, 1) 40ms both; }
.hero-stagger-2 { animation: heroRise 0.48s cubic-bezier(0.23, 1, 0.32, 1) 110ms both; }
.hero-stagger-3 { animation: heroRise 0.48s cubic-bezier(0.23, 1, 0.32, 1) 180ms both; }
.hero-stagger-4 { animation: heroRise 0.48s cubic-bezier(0.23, 1, 0.32, 1) 250ms both; }
.hero-stagger-card { animation: heroCardIn 0.56s cubic-bezier(0.23, 1, 0.32, 1) 140ms both; }

@keyframes heroRise {
  from {
    opacity: 0;
    transform: translate3d(0, 12px, 0);
    filter: blur(2px);
  }
  to {
    opacity: 1;
    transform: translate3d(0, 0, 0);
    filter: blur(0px);
  }
}

@keyframes heroCardIn {
  from {
    opacity: 0;
    transform: translate3d(0, 16px, 0) scale(0.985);
    filter: blur(4px);
  }
  to {
    opacity: 1;
    transform: translate3d(0, 0, 0) scale(1);
    filter: blur(0px);
  }
}

/* Bi-directional Scroll Reveal (scroll down = rise up; scroll back up = glide down) */
.reveal-item {
  transition-property: opacity, transform, filter;
  transition-duration: 0.55s;
  transition-timing-function: cubic-bezier(0.23, 1, 0.32, 1);
  transition-delay: var(--reveal-delay, 0ms);
  will-change: opacity, transform;
}

.reveal-item[data-inview="false"] {
  opacity: 0;
  filter: blur(3px);
  transform: translate3d(0, 18px, 0);
  transition-duration: 0.25s;
  transition-delay: 0ms;
}

.reveal-item[data-inview="false"][data-dir="from-top"] {
  transform: translate3d(0, -14px, 0);
}

.reveal-item[data-inview="true"] {
  opacity: 1;
  filter: blur(0px);
  transform: translate3d(0, 0, 0);
}

/* Card hover lift gated strictly to hover-capable fine pointers (Rule A3 & B4) */
.feature-card {
  transition-property: transform, box-shadow, border-color;
  transition-duration: 0.25s;
  transition-timing-function: cubic-bezier(0.23, 1, 0.32, 1);
}

@media (hover: hover) and (pointer: fine) {
  .feature-card:hover {
    transform: translate3d(0, -3px, 0);
    box-shadow: 0 12px 28px -12px rgba(7, 26, 51, 0.16);
    border-color: var(--color-accent-border);
  }
}

/* Panel swap transition with light blur (Rule B6) */
.panel-swap-enter-active {
  transition: opacity 0.26s cubic-bezier(0.23, 1, 0.32, 1), transform 0.26s cubic-bezier(0.23, 1, 0.32, 1), filter 0.26s cubic-bezier(0.23, 1, 0.32, 1);
}
.panel-swap-leave-active {
  transition: opacity 0.14s cubic-bezier(0, 0, 0.58, 1), transform 0.14s cubic-bezier(0, 0, 0.58, 1), filter 0.14s cubic-bezier(0, 0, 0.58, 1);
}
.panel-swap-enter-from {
  opacity: 0;
  transform: translate3d(0, 8px, 0);
  filter: blur(4px);
}
.panel-swap-leave-to {
  opacity: 0;
  transform: translate3d(0, -6px, 0);
  filter: blur(4px);
}

/* Smooth FAQ Accordion disclosure (Rule B2: 350ms ease.soft) */
.accordion-panel {
  display: grid;
  grid-template-rows: 0fr;
  opacity: 0;
  transition: grid-template-rows 0.35s cubic-bezier(0.215, 0.61, 0.355, 1), opacity 0.28s cubic-bezier(0.215, 0.61, 0.355, 1);
}
.accordion-panel[data-open="true"] {
  grid-template-rows: 1fr;
  opacity: 1;
}
.accordion-body {
  filter: blur(2px);
  transition: filter 0.28s cubic-bezier(0.215, 0.61, 0.355, 1);
}
.accordion-panel[data-open="true"] .accordion-body {
  filter: blur(0px);
}

/* ========================================================================= */
/* BESPOKE FEATURE ANIMATIONS (Paused automatically off-screen / hidden tab) */
/* ========================================================================= */
.status-ping {
  animation: statusPing 2.2s cubic-bezier(0, 0, 0.2, 1) infinite;
}
@keyframes statusPing {
  0% { transform: scale(1); opacity: 0.75; }
  75%, 100% { transform: scale(2.1); opacity: 0; }
}

.animate-dot {
  animation: dotPulse 2s ease-in-out infinite;
}
@keyframes dotPulse {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.45; }
}

.demo-progress-bar {
  animation: progressSweep 6s linear forwards;
}
@keyframes progressSweep {
  from { transform: scaleX(0); }
  to { transform: scaleX(1); }
}

.scan-laser {
  animation: laserSweep 2.6s ease-in-out infinite;
}
@keyframes laserSweep {
  0%, 100% { transform: translateY(-38px); opacity: 0.3; }
  50% { transform: translateY(38px); opacity: 1; }
}

.landmark-pulse {
  animation: landmarkBlink 2.2s ease-in-out infinite;
}
@keyframes landmarkBlink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.35; }
}

.alert-box-pulse {
  animation: alertBlink 1.5s ease-in-out infinite;
}
@keyframes alertBlink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.45; }
}

.shutter-flash {
  animation: shutterPulse 3.2s ease-in-out infinite;
}
@keyframes shutterPulse {
  0%, 62%, 100% { opacity: 0; }
  70% { opacity: 0.85; }
  80% { opacity: 0; }
}

.tab-escape-slide {
  animation: tabSlide 3.2s ease-in-out infinite;
}
@keyframes tabSlide {
  0%, 40%, 100% { transform: translateX(0); opacity: 0.6; }
  58%, 78% { transform: translateX(4px); opacity: 1; }
}

.tab-rogue {
  animation: roguePop 3.2s ease-in-out infinite;
}
@keyframes roguePop {
  0%, 25%, 100% { opacity: 0.45; transform: translateY(0); }
  45%, 80% { opacity: 1; transform: translateY(-1px); }
}

.capture-pill {
  animation: captureBadge 3.2s ease-in-out infinite;
}
@keyframes captureBadge {
  0%, 58% { opacity: 0.35; }
  72%, 92% { opacity: 1; }
  100% { opacity: 0.35; }
}

.eq-bar {
  height: 16px;
  animation: eqBounce 1.05s ease-in-out var(--bar-delay, 0ms) infinite;
}
@keyframes eqBounce {
  0%, 100% { transform: scaleY(0.28); }
  50% { transform: scaleY(1); }
}

.eq-bar-calm {
  height: 40px;
  transform-origin: bottom;
  animation: eqWave 1.6s ease-in-out var(--bar-delay, 0ms) infinite;
}
@keyframes eqWave {
  0%, 100% { transform: scaleY(0.22); }
  45% { transform: scaleY(0.85); }
  70% { transform: scaleY(0.42); }
}

.euclid-bar {
  animation: euclidPulse 2.8s ease-in-out infinite;
}
@keyframes euclidPulse {
  0%, 100% { transform: scaleX(0.92); }
  50% { transform: scaleX(1); }
}

/* Rising CTT bars (translateY inside clipped track per Rule B9 — triggered on scroll into view) */
.ctt-bar {
  transform: translateY(100%);
  transition: transform 0.65s cubic-bezier(0.23, 1, 0.32, 1) var(--ctt-delay, 0ms);
}
[data-inview="true"] .ctt-bar {
  transform: translateY(0);
}

/* Workflow horizontal progress line on scroll */
.workflow-line {
  transform: scaleX(0);
  transition: transform 0.9s cubic-bezier(0.23, 1, 0.32, 1) 120ms;
}
[data-inview="true"] .workflow-line {
  transform: scaleX(1);
}

/* Matrix difficulty distribution fill on scroll */
.matrix-fill {
  transform: scaleX(0);
  transition: transform 0.7s cubic-bezier(0.23, 1, 0.32, 1) var(--fill-delay, 0ms);
}
[data-inview="true"] .matrix-fill {
  transform: scaleX(1);
}

/* Rule A4: Pause all decorative CSS loops when off-screen or tab is hidden */
[data-inview="false"] *,
.is-tab-hidden * {
  animation-play-state: paused !important;
}

/* Rule A1: Full reduced motion support (keep fades, zero travel & pause loops) */
@media (prefers-reduced-motion: reduce) {
  .hero-stagger-1,
  .hero-stagger-2,
  .hero-stagger-3,
  .hero-stagger-4,
  .hero-stagger-card {
    animation: none !important;
  }
  .reveal-item,
  .reveal-item[data-inview="false"],
  .reveal-item[data-inview="false"][data-dir="from-top"] {
    transform: none !important;
    transition-duration: 0.15s !important;
  }
  .ctt-bar,
  .workflow-line,
  .matrix-fill {
    transform: none !important;
    transition: none !important;
  }
  .status-ping,
  .animate-dot,
  .scan-laser,
  .landmark-pulse,
  .alert-box-pulse,
  .shutter-flash,
  .tab-escape-slide,
  .tab-rogue,
  .capture-pill,
  .eq-bar,
  .eq-bar-calm,
  .euclid-bar,
  .demo-progress-bar {
    animation: none !important;
  }
}
</style>
