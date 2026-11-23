<template>
  <div class="min-h-screen bg-[var(--color-paper)] font-sans text-[var(--color-ink)] flex flex-col overflow-x-clip">

    <!-- 1. Official Prussian Indigo Masthead -->
    <header class="sticky top-0 z-40 bg-[var(--color-board)] text-[var(--color-board-type)] border-b border-[var(--color-graphite-border)]">
      <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between gap-4">

        <!-- Brand Seal -->
        <button
          @click="activeTab = 'hub'"
          type="button"
          class="flex items-center gap-2.5 shrink-0 cursor-pointer text-left focus-visible:outline-white"
        >
          <div class="w-8 h-8 rounded-sm border-2 border-[var(--color-board-type)] flex items-center justify-center text-[var(--color-board-type)]">
            <svg class="w-4 h-4" aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span class="font-editorial font-bold text-lg tracking-tight text-[var(--color-board-type)] whitespace-nowrap">EduGuard</span>
        </button>

        <!-- 2 Focused Navigation Tabs -->
        <nav class="hidden md:flex items-center h-full gap-2" aria-label="Điều hướng chính">
          <button
            @click="activeTab = 'hub'"
            type="button"
            class="h-full px-3 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-b-2"
            :class="activeTab === 'hub' ? 'border-[var(--color-board-type)] text-[var(--color-board-type)] font-semibold' : 'border-transparent text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)]'"
          >
            Tổng quan
          </button>

          <button
            @click="activeTab = 'guide'"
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
              class="inline-flex items-center justify-center px-3.5 py-2 text-xs sm:text-sm font-semibold rounded-sm bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer whitespace-nowrap"
            >
              {{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}
            </router-link>
          </template>

          <template v-else>
            <router-link
              to="/login"
              class="hidden sm:inline-flex text-xs sm:text-sm font-medium text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)] px-3 py-2 rounded-sm transition-colors duration-150 cursor-pointer whitespace-nowrap"
            >
              Đăng nhập
            </router-link>

            <router-link
              to="/register"
              class="inline-flex items-center justify-center px-3.5 py-2 text-xs sm:text-sm font-semibold rounded-sm bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer whitespace-nowrap"
            >
              Tạo tài khoản
            </router-link>
          </template>

          <button
            @click="isMobileMenuOpen = !isMobileMenuOpen"
            type="button"
            aria-label="Mở menu điều hướng"
            class="md:hidden p-2 rounded-sm bg-[var(--color-graphite-2)] text-[var(--color-board-type)] border border-[var(--color-graphite-border)] transition-colors duration-150 cursor-pointer"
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

      <!-- Mobile Menu -->
      <div v-if="isMobileMenuOpen" class="md:hidden bg-[var(--color-board)] border-t border-[var(--color-graphite-border)] px-4 py-3 space-y-1">
        <button @click="activeTab = 'hub'; isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-[var(--color-board-type)] hover:bg-[var(--color-graphite-2)] transition-colors duration-150 cursor-pointer">Tổng quan</button>
        <button @click="activeTab = 'guide'; isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-[var(--color-board-type)] hover:bg-[var(--color-graphite-2)] transition-colors duration-150 cursor-pointer">Quy chế và CTT</button>
        <router-link v-if="!auth.token" to="/login" @click="isMobileMenuOpen = false" class="block px-3 py-2 text-sm font-medium text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)] border-t border-[var(--color-graphite-border)] mt-2 pt-3">Đăng nhập</router-link>
      </div>
    </header>

    <!-- MAIN CONTENT -->
    <main class="w-full flex-1">

      <!-- ======================================================== -->
      <!-- TAB 1: LANDING HUB                                       -->
      <!-- ======================================================== -->
      <div v-if="activeTab === 'hub'">

        <!-- SECTION 1: FULL-BLEED DARK PRUSSIAN NAVY HERO -->
        <section class="bg-[var(--color-board)] text-[var(--color-board-type)] border-b border-[var(--color-graphite-border)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-12 lg:py-16">
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-10 items-center">

              <!-- Left: Editorial Headline, Value Proposition, CTAs & Capability Strip -->
              <div class="lg:col-span-5 space-y-6">
                <div class="space-y-4">
                  <h1 class="landing-display font-editorial text-3xl sm:text-4xl lg:text-[42px] font-bold text-[var(--color-board-type)] leading-[1.1]">
                    Thi trực tuyến chuẩn khảo thí đại học.
                  </h1>
                  <p class="text-sm sm:text-base text-[var(--color-graphite-muted)] leading-relaxed max-w-[46ch]">
                    Tổ chức phòng thi theo lớp học phần, giám sát AI 3 lớp trực tiếp trên trình duyệt, xuất biên bản mẫu A4 và phân tích đề thi chuẩn CTT.
                  </p>
                </div>

                <div class="flex flex-wrap items-center gap-3">
                  <router-link
                    :to="auth.token ? dashboardRoute : '/register'"
                    data-primary-action
                    class="inline-flex items-center gap-2 px-5 py-2.5 rounded-sm text-sm font-semibold bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer whitespace-nowrap"
                  >
                    <span>{{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}</span>
                    <svg class="w-4 h-4" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M13.5 4.5 21 12m0 0-7.5 7.5M21 12H3" />
                    </svg>
                  </router-link>

                  <button
                    @click="activeTab = 'guide'"
                    type="button"
                    class="px-5 py-2.5 rounded-sm text-sm font-medium bg-[var(--color-graphite-2)] text-[var(--color-board-type)] border border-[var(--color-graphite-border)] hover:bg-[var(--color-board-hover)] transition-colors duration-150 cursor-pointer whitespace-nowrap"
                  >
                    Xem quy chế &amp; CTT
                  </button>
                </div>

                <!-- Concise Capability Metrics -->
                <div class="border-t border-[var(--color-graphite-border)] pt-5 grid grid-cols-3 gap-4">
                  <div>
                    <span class="num text-lg sm:text-xl font-bold text-[var(--color-board-type)] block">3 vai trò</span>
                    <span class="text-xs text-[var(--color-graphite-muted)] mt-0.5 block">Admin · GV · SV</span>
                  </div>
                  <div>
                    <span class="num text-lg sm:text-xl font-bold text-[var(--color-board-type)] block">3 lớp AI</span>
                    <span class="text-xs text-[var(--color-graphite-muted)] mt-0.5 block">Mặt · Tab · Mic</span>
                  </div>
                  <div>
                    <span class="num text-lg sm:text-xl font-bold text-[var(--color-board-type)] block">0 cài đặt</span>
                    <span class="text-xs text-[var(--color-graphite-muted)] mt-0.5 block">Chạy trình duyệt</span>
                  </div>
                </div>
              </div>

              <!-- Right: Interactive AI Proctoring Station -->
              <div class="lg:col-span-7">
                <div data-thesis class="bg-[var(--color-paper-card)] text-[var(--color-ink)] border-2 border-[var(--color-rule-heavy)] rounded-sm overflow-hidden">

                  <!-- Station Header & 3-Scenario Tabs -->
                  <div class="px-4 sm:px-5 py-3 bg-[var(--color-paper-2)] border-b border-[var(--color-rule-heavy)] flex flex-col sm:flex-row sm:items-center justify-between gap-2.5">
                    <span class="font-semibold text-xs sm:text-sm text-[var(--color-ink)]">
                      Hồ sơ giám sát #08 · Kiến trúc máy tính
                    </span>

                    <div class="inline-flex border border-[var(--color-rule-heavy)] rounded-sm overflow-hidden self-start sm:self-auto" role="tablist" aria-label="Chọn kịch bản giám sát AI">
                      <button
                        @click="demoScenario = 'normal'"
                        type="button"
                        role="tab"
                        :aria-selected="demoScenario === 'normal'"
                        class="px-2.5 sm:px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-r border-[var(--color-rule-heavy)]"
                        :class="demoScenario === 'normal' ? 'bg-[var(--color-board)] text-[var(--color-board-type)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
                      >
                        1 người hợp lệ
                      </button>
                      <button
                        @click="demoScenario = 'two_faces'"
                        type="button"
                        role="tab"
                        :aria-selected="demoScenario === 'two_faces'"
                        class="px-2.5 sm:px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-r border-[var(--color-rule-heavy)]"
                        :class="demoScenario === 'two_faces' ? 'bg-[var(--color-bad)] text-[var(--color-accent-ink)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
                      >
                        2 người (vi phạm)
                      </button>
                      <button
                        @click="demoScenario = 'tab_escape'"
                        type="button"
                        role="tab"
                        :aria-selected="demoScenario === 'tab_escape'"
                        class="px-2.5 sm:px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
                        :class="demoScenario === 'tab_escape' ? 'bg-[var(--color-warn)] text-[var(--color-accent-ink)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
                      >
                        Thoát tab
                      </button>
                    </div>
                  </div>

                  <!-- Station Split Spread -->
                  <div class="grid grid-cols-1 sm:grid-cols-12 divide-y sm:divide-y-0 sm:divide-x divide-[var(--color-rule)]">

                    <!-- Left: Dark Live Sensor Viewport -->
                    <div class="sm:col-span-6 p-4 bg-[var(--color-paper)]">
                      <div class="h-60 rounded-sm bg-[var(--color-board)] border border-[var(--color-rule-heavy)] p-3.5 flex flex-col justify-between text-[var(--color-board-type)]">

                        <!-- Telemetry Header -->
                        <div class="flex items-center justify-between text-[11px]">
                          <span class="inline-flex items-center gap-1.5 font-medium">
                            <span
                              class="w-2 h-2 rounded-full"
                              :class="demoScenario === 'normal' ? 'bg-[var(--color-ok-border)]' : (demoScenario === 'two_faces' ? 'bg-[var(--color-bad-border)]' : 'bg-[var(--color-warn-border)]')"
                            ></span>
                            <span>{{ demoScenario === 'normal' ? 'CAM-01 · 68 điểm' : (demoScenario === 'two_faces' ? 'CAM-01 · 2 khuôn mặt' : 'SCREEN · Rời tab') }}</span>
                          </span>
                          <span class="num text-[var(--color-graphite-muted)]">{{ formattedTimeLeft }}</span>
                        </div>

                        <!-- Center Biometric / Capture Reticle SVG -->
                        <div class="flex-1 flex flex-col items-center justify-center py-2">
                          <!-- Scenario 1: Single Compliant Face Mesh -->
                          <div v-if="demoScenario === 'normal'" class="flex flex-col items-center text-center">
                            <svg class="w-28 h-24 text-[var(--color-ok-border)]" aria-hidden="true" viewBox="0 0 120 100" fill="none">
                              <path d="M16 24V12h12M104 24V12H92M16 76v12h12M104 76v12H92" stroke="currentColor" stroke-width="2" stroke-linecap="round"/>
                              <ellipse cx="60" cy="48" rx="22" ry="26" stroke="currentColor" stroke-width="1.5" stroke-dasharray="3 3"/>
                              <circle cx="51" cy="43" r="1.8" fill="currentColor"/>
                              <circle cx="69" cy="43" r="1.8" fill="currentColor"/>
                              <path d="M60 44v9M53 60c2.5 2 11.5 2 14 0" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"/>
                              <circle cx="60" cy="24" r="1.3" fill="currentColor"/>
                              <circle cx="43" cy="54" r="1.3" fill="currentColor"/>
                              <circle cx="77" cy="54" r="1.3" fill="currentColor"/>
                            </svg>
                            <span class="text-xs font-medium text-[var(--color-board-type)]">1 khuôn mặt khớp ảnh thẻ</span>
                          </div>

                          <!-- Scenario 2: Dual Face Alert -->
                          <div v-else-if="demoScenario === 'two_faces'" class="flex flex-col items-center text-center">
                            <svg class="w-32 h-24 text-[var(--color-bad-border)]" aria-hidden="true" viewBox="0 0 140 100" fill="none">
                              <rect x="12" y="16" width="52" height="68" rx="2" stroke="currentColor" stroke-width="1.8"/>
                              <circle cx="38" cy="40" r="10" stroke="currentColor" stroke-width="1.6"/>
                              <path d="M23 70c2.5-8 27.5-8 30 0" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/>
                              <rect x="76" y="16" width="52" height="68" rx="2" stroke="currentColor" stroke-width="1.8" stroke-dasharray="4 3"/>
                              <circle cx="102" cy="40" r="10" stroke="currentColor" stroke-width="1.6"/>
                              <path d="M87 70c2.5-8 27.5-8 30 0" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/>
                            </svg>
                            <span class="text-xs font-medium text-[var(--color-bad-border)]">Phát hiện 2 người trong khung hình</span>
                          </div>

                          <!-- Scenario 3: Tab Escape Screen Capture -->
                          <div v-else class="flex flex-col items-center text-center">
                            <svg class="w-32 h-24 text-[var(--color-warn-border)]" aria-hidden="true" viewBox="0 0 140 100" fill="none">
                              <rect x="16" y="14" width="108" height="72" rx="2" stroke="currentColor" stroke-width="1.8"/>
                              <path d="M16 30h108" stroke="currentColor" stroke-width="1.5"/>
                              <circle cx="25" cy="22" r="2" fill="currentColor"/>
                              <circle cx="33" cy="22" r="2" fill="currentColor"/>
                              <path d="M56 44l14 14m0-14L56 58" stroke="currentColor" stroke-width="2" stroke-linecap="round"/>
                              <rect x="78" y="42" width="32" height="22" rx="1" stroke="currentColor" stroke-width="1.4" stroke-dasharray="3 2"/>
                            </svg>
                            <span class="text-xs font-medium text-[var(--color-warn-border)]">Chụp ảnh màn hình rời tab</span>
                          </div>
                        </div>

                        <!-- Bottom Sensor Strip -->
                        <div class="grid grid-cols-3 gap-2 pt-2.5 border-t border-[var(--color-graphite-border)] text-[11px] text-center">
                          <div>
                            <span class="text-[var(--color-graphite-muted)] block">Webcam</span>
                            <span class="font-semibold" :class="demoScenario === 'two_faces' ? 'text-[var(--color-bad-border)]' : 'text-[var(--color-ok-border)]'">
                              {{ demoScenario === 'two_faces' ? '2 mặt' : 'Ổn định' }}
                            </span>
                          </div>
                          <div>
                            <span class="text-[var(--color-graphite-muted)] block">Toàn màn</span>
                            <span class="font-semibold" :class="demoScenario === 'tab_escape' ? 'text-[var(--color-warn-border)]' : 'text-[var(--color-ok-border)]'">
                              {{ demoScenario === 'tab_escape' ? 'Rời tab' : 'Đang khóa' }}
                            </span>
                          </div>
                          <div>
                            <span class="text-[var(--color-graphite-muted)] block">Âm thanh</span>
                            <span class="font-semibold" :class="demoScenario === 'two_faces' ? 'text-[var(--color-bad-border)]' : 'text-[var(--color-ok-border)]'">
                              {{ demoScenario === 'two_faces' ? 'Đang ghi' : 'Yên tĩnh' }}
                            </span>
                          </div>
                        </div>
                      </div>
                    </div>

                    <!-- Right: Verdict, Stamp & Live Event Ledger -->
                    <div class="sm:col-span-6 p-4 sm:p-5 flex flex-col justify-between gap-4">
                      <div class="space-y-2.5">
                        <div class="flex items-start justify-between gap-3">
                          <h2 class="font-editorial text-lg font-bold text-[var(--color-ink)] leading-snug">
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
                          <span class="text-[var(--color-ink)] font-medium truncate">{{ ev.label }}</span>
                          <span class="num text-[var(--color-muted)] shrink-0">{{ ev.time }}</span>
                        </div>
                      </div>

                      <!-- Summary Strip -->
                      <div class="border-t border-[var(--color-rule)] pt-3 flex items-center justify-between text-xs">
                        <div>
                          <span class="text-[var(--color-muted)]">Cảnh báo: </span>
                          <span class="num font-semibold" :class="demoScenario === 'normal' ? 'text-[var(--color-ink)]' : 'text-[var(--color-bad)]'">
                            {{ demoScenario === 'normal' ? '0 / 3 lần' : '1 / 3 lần' }}
                          </span>
                        </div>
                        <span class="font-semibold text-[var(--color-accent)]">
                          {{ demoScenario === 'normal' ? 'Khớp ảnh thẻ' : 'Lưu vào biên bản A4' }}
                        </span>
                      </div>
                    </div>

                  </div>
                </div>
              </div>

            </div>
          </div>
        </section>

        <!-- SECTION 2: 3-ROLE INSTITUTIONAL WORKSPACE (ADMIN · TEACHER · STUDENT) -->
        <section class="bg-[var(--color-paper)] border-b border-[var(--color-rule)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 space-y-6">

            <div class="flex flex-col md:flex-row md:items-end justify-between gap-4">
              <div class="space-y-1.5">
                <h2 class="landing-section font-editorial text-2xl sm:text-3xl font-bold text-[var(--color-ink)]">
                  Phân quyền rạch ròi theo mô hình đào tạo đại học.
                </h2>
                <p class="text-sm text-[var(--color-ink-2)] max-w-[60ch]">
                  Cô lập dữ liệu theo giảng viên và lớp học phần, đảm bảo đúng người đúng lớp từ lúc tạo đề đến khi xuất bảng điểm.
                </p>
              </div>

              <!-- Role Switcher Tabs -->
              <div class="inline-flex border border-[var(--color-rule-heavy)] rounded-sm overflow-hidden bg-[var(--color-paper-card)] self-start" role="tablist" aria-label="Chọn vai trò hệ thống">
                <button
                  v-for="(roleItem, rIdx) in roleTabs"
                  :key="roleItem.key"
                  @click="activeRole = roleItem.key"
                  type="button"
                  role="tab"
                  :aria-selected="activeRole === roleItem.key"
                  class="px-3.5 py-2 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
                  :class="[
                    rIdx < roleTabs.length - 1 ? 'border-r border-[var(--color-rule-heavy)]' : '',
                    activeRole === roleItem.key
                      ? 'bg-[var(--color-board)] text-[var(--color-board-type)] font-semibold'
                      : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'
                  ]"
                >
                  {{ roleItem.label }}
                </button>
              </div>
            </div>

            <!-- Ruled Role Detail Sheet -->
            <div class="bg-[var(--color-paper-card)] border-2 border-[var(--color-rule-heavy)] rounded-sm grid grid-cols-1 lg:grid-cols-12 divide-y lg:divide-y-0 lg:divide-x divide-[var(--color-rule)]">

              <!-- Left: Capabilities List -->
              <div class="lg:col-span-5 p-6 space-y-5">
                <div class="space-y-1.5">
                  <h3 class="font-editorial text-xl font-bold text-[var(--color-ink)]">
                    {{ currentRoleData.heading }}
                  </h3>
                  <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                    {{ currentRoleData.summary }}
                  </p>
                </div>

                <ul class="divide-y divide-[var(--color-rule)] border-t border-[var(--color-rule)]">
                  <li v-for="(feat, fIdx) in currentRoleData.points" :key="fIdx" class="py-3 flex items-start gap-3 text-sm text-[var(--color-ink-2)]">
                    <svg class="w-4 h-4 text-[var(--color-accent)] shrink-0 mt-0.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                      <path stroke-linecap="round" stroke-linejoin="round" d="m4.5 12.75 6 6 9-13.5" />
                    </svg>
                    <span>{{ feat }}</span>
                  </li>
                </ul>
              </div>

              <!-- Right: Clean Registry Table Preview -->
              <div class="lg:col-span-7 p-6 bg-[var(--color-paper)] flex flex-col justify-between gap-4">
                <div class="flex items-center justify-between">
                  <span class="text-xs font-semibold text-[var(--color-ink)]">{{ currentRoleData.tableTitle }}</span>
                  <span class="num text-xs text-[var(--color-muted)]">{{ currentRoleData.tableTag }}</span>
                </div>

                <div class="border border-[var(--color-rule-2)] bg-[var(--color-paper-card)] rounded-sm overflow-x-auto">
                  <table class="w-full text-left border-collapse text-xs">
                    <thead>
                      <tr class="bg-[var(--color-paper-2)] border-b border-[var(--color-rule)] text-[var(--color-muted)] font-semibold">
                        <th class="py-2.5 px-3.5">{{ currentRoleData.columns[0] }}</th>
                        <th class="py-2.5 px-3.5">{{ currentRoleData.columns[1] }}</th>
                        <th class="py-2.5 px-3.5 text-right">{{ currentRoleData.columns[2] }}</th>
                      </tr>
                    </thead>
                    <tbody class="divide-y divide-[var(--color-rule)]">
                      <tr v-for="(row, rowIdx) in currentRoleData.rows" :key="rowIdx">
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
                  <router-link :to="auth.token ? dashboardRoute : '/register'" class="font-semibold text-[var(--color-accent)] hover:underline">
                    Trải nghiệm ngay
                  </router-link>
                </div>
              </div>

            </div>
          </div>
        </section>

        <!-- SECTION 3: 4-STEP END-TO-END WORKFLOW -->
        <section class="bg-[var(--color-paper-card)] border-b border-[var(--color-rule)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 space-y-6">
            <div class="space-y-1.5">
              <h2 class="landing-section font-editorial text-2xl sm:text-3xl font-bold text-[var(--color-ink)]">
                Quy trình tổ chức kỳ thi khép kín trong bốn bước.
              </h2>
              <p class="text-sm text-[var(--color-ink-2)] max-w-[60ch]">
                Từ khâu nhập danh sách sinh viên đầu học kỳ đến khi hậu kiểm và phân tích chất lượng câu hỏi.
              </p>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 border-t-2 border-b border-[var(--color-rule-heavy)] divide-y sm:divide-y-0 sm:divide-x divide-[var(--color-rule)]">
              <div v-for="(step, sIdx) in workflowSteps" :key="sIdx" class="py-5 sm:px-5 first:sm:pl-0 last:sm:pr-0 space-y-2">
                <div class="flex items-center justify-between">
                  <span class="num text-xs font-semibold text-[var(--color-accent)]">{{ step.label }}</span>
                  <svg class="w-4 h-4 text-[var(--color-muted)]" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8">
                    <path stroke-linecap="round" stroke-linejoin="round" :d="step.iconPath" />
                  </svg>
                </div>
                <h3 class="text-sm font-semibold text-[var(--color-ink)]">{{ step.title }}</h3>
                <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">{{ step.desc }}</p>
              </div>
            </div>
          </div>
        </section>

        <!-- SECTION 4: 3-CHANNEL EVIDENCE & CTT SCHEMATIC STRIP -->
        <section class="bg-[var(--color-paper)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 space-y-6">
            <h2 class="landing-section font-editorial text-2xl sm:text-3xl font-bold text-[var(--color-ink)]">
              Ba kênh bằng chứng tách biệt, không báo lỗi oan.
            </h2>

            <div class="grid grid-cols-1 lg:grid-cols-3 border-t-2 border-b border-[var(--color-rule-heavy)] divide-y lg:divide-y-0 lg:divide-x divide-[var(--color-rule)]">

              <!-- Channel 1 -->
              <div class="py-6 lg:pr-7 flex flex-col justify-between gap-4">
                <div class="space-y-1.5">
                  <h3 class="text-sm font-semibold text-[var(--color-ink)]">Chuyển tab hoặc thoát toàn màn hình</h3>
                  <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                    Chụp ngay ảnh màn hình thực tế khi rời tab và miễn trừ hộp thoại cấp quyền camera, micro lần đầu.
                  </p>
                </div>
                <div class="border border-[var(--color-rule)] bg-[var(--color-paper-card)] px-3 py-2.5 rounded-sm flex items-center justify-between text-xs">
                  <span class="text-[var(--color-muted)]">Cơ chế chống báo oan</span>
                  <span class="font-semibold text-[var(--color-ok)]">Miễn trừ lần cấp quyền đầu</span>
                </div>
              </div>

              <!-- Channel 2 -->
              <div class="py-6 lg:px-7 flex flex-col justify-between gap-4">
                <div class="space-y-1.5">
                  <h3 class="text-sm font-semibold text-[var(--color-ink)]">Mất khuôn mặt hoặc nhiều người hỗ trợ</h3>
                  <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                    AI sinh trắc chạy trực tiếp trên trình duyệt, tự động lưu ảnh webcam đối chiếu ảnh thẻ sinh viên.
                  </p>
                </div>
                <div class="border border-[var(--color-rule)] bg-[var(--color-paper-card)] px-3 py-2.5 rounded-sm flex items-center justify-between text-xs">
                  <span class="text-[var(--color-muted)]">Xác thực sinh trắc</span>
                  <span class="num font-semibold text-[var(--color-accent)]">Ảnh thẻ ↔ Webcam 68 điểm</span>
                </div>
              </div>

              <!-- Channel 3 -->
              <div class="py-6 lg:pl-7 flex flex-col justify-between gap-4">
                <div class="space-y-1.5">
                  <h3 class="text-sm font-semibold text-[var(--color-ink)]">Thu âm nhắc bài và đo lường CTT</h3>
                  <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                    Ghi âm đoạn thoại bất thường gửi vào biên bản A4, đồng thời tính độ khó P và độ phân cách D sau ca thi.
                  </p>
                </div>
                <div class="border border-[var(--color-rule)] bg-[var(--color-paper-card)] px-3 py-2.5 rounded-sm flex items-center justify-between text-xs">
                  <span class="text-[var(--color-muted)]">Ngưỡng chuẩn Kelley 27%</span>
                  <span class="num font-semibold text-[var(--color-ink)]">0.25 ≤ P ≤ 0.75 · D ≥ 0.30</span>
                </div>
              </div>

            </div>
          </div>
        </section>

        <!-- SECTION 5: COMPACT PRUSSIAN INDIGO CLOSING BAND -->
        <section class="bg-[var(--color-board)] text-[var(--color-board-type)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-10 flex flex-col sm:flex-row sm:items-center justify-between gap-5">
            <div class="space-y-1">
              <h2 class="font-editorial text-xl sm:text-2xl font-bold text-[var(--color-board-type)]">
                Sẵn sàng tổ chức kỳ thi trên EduGuard?
              </h2>
              <p class="text-sm text-[var(--color-graphite-muted)]">
                Vận hành trực tiếp trên Chrome, Edge và Brave, không cần cài phần mềm khóa máy.
              </p>
            </div>

            <router-link
              :to="auth.token ? dashboardRoute : '/register'"
              class="inline-flex items-center justify-center px-5 py-2.5 text-sm font-semibold rounded-sm bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer whitespace-nowrap shrink-0 self-start sm:self-center"
            >
              {{ auth.token ? 'Mở bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
            </router-link>
          </div>
        </section>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 2: REGULATIONS & CTT (Consolidated Guide)            -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'guide'" class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-8">
        <button
          @click="activeTab = 'hub'"
          type="button"
          class="dossier-btn-secondary inline-flex items-center gap-2 px-3.5 py-2 rounded-sm text-xs font-medium cursor-pointer whitespace-nowrap"
        >
          <svg class="w-3.5 h-3.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
          </svg>
          <span>Về trang tổng quan</span>
        </button>

        <!-- CTT Summary -->
        <div class="bg-[var(--color-paper-card)] border-2 border-[var(--color-rule-heavy)] rounded-sm p-6 space-y-4">
          <div>
            <h2 class="font-editorial text-xl font-bold text-[var(--color-ink)]">Đo lường chất lượng đề thi CTT (Kelley 27%)</h2>
            <p class="text-xs text-[var(--color-muted)] mt-1">Tự động phân tích sau khi kết thúc ca thi và quy đổi phổ điểm thang 10 sang GPA 4.0.</p>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-3 border-t border-b border-[var(--color-rule)] divide-y md:divide-y-0 md:divide-x divide-[var(--color-rule)] text-xs">
            <div class="py-4 md:pr-5 space-y-1">
              <span class="font-semibold text-[var(--color-ink)] text-sm block">Độ khó (P-value)</span>
              <span class="num font-semibold text-[var(--color-accent)] block">0.25 &le; P &le; 0.75</span>
              <p class="text-[var(--color-muted)]">Tỷ lệ thí sinh trả lời đúng đạt chuẩn phân hóa.</p>
            </div>
            <div class="py-4 md:px-5 space-y-1">
              <span class="font-semibold text-[var(--color-ink)] text-sm block">Độ phân cách (D-index)</span>
              <span class="num font-semibold text-[var(--color-ok)] block">D &ge; 0.30</span>
              <p class="text-[var(--color-muted)]">Khả năng phân biệt thí sinh nhóm cao và nhóm thấp.</p>
            </div>
            <div class="py-4 md:pl-5 space-y-1">
              <span class="font-semibold text-[var(--color-bad)] text-sm block">Câu hỏi đảo chiều</span>
              <span class="num font-semibold text-[var(--color-bad)] block">D &lt; 0</span>
              <p class="text-[var(--color-muted)]">Cảnh báo cần rà soát lại đáp án hoặc câu dẫn.</p>
            </div>
          </div>
        </div>

        <!-- FAQ Accordion -->
        <div class="bg-[var(--color-paper-card)] border-2 border-[var(--color-rule-heavy)] rounded-sm p-6 space-y-4">
          <h2 class="font-editorial text-xl font-bold text-[var(--color-ink)]">Quy chế và câu hỏi thường gặp</h2>

          <div class="divide-y divide-[var(--color-rule)] border-t border-[var(--color-rule)]">
            <div v-for="(item, idx) in faqItems" :key="idx" class="py-4">
              <button
                @click="toggleFaq(idx)"
                type="button"
                class="w-full text-left flex items-center justify-between gap-4 text-sm font-semibold text-[var(--color-ink)] hover:text-[var(--color-accent)] transition-colors duration-150 cursor-pointer"
              >
                <span>{{ item.q }}</span>
                <svg
                  class="w-4 h-4 text-[var(--color-muted)] shrink-0 transition-transform motion-reduce:transition-none duration-150"
                  :class="openFaq === idx ? 'rotate-180' : ''"
                  aria-hidden="true"
                  fill="none"
                  viewBox="0 0 24 24"
                  stroke="currentColor"
                >
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
                </svg>
              </button>
              <div v-if="openFaq === idx" class="pt-3 text-sm text-[var(--color-ink-2)] leading-relaxed max-w-3xl">
                {{ item.a }}
              </div>
            </div>
          </div>
        </div>
      </div>

    </main>

    <!-- MINIMAL ARCHIVAL FOOTER -->
    <footer class="border-t border-[var(--color-rule)] bg-[var(--color-paper-card)] text-[var(--color-muted)]">
      <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-6 flex flex-col sm:flex-row items-center justify-between gap-3 text-xs">
        <div class="flex items-center gap-3">
          <span class="font-editorial font-bold text-sm text-[var(--color-ink)]">EduGuard</span>
          <span class="h-3.5 w-px bg-[var(--color-rule-2)]" aria-hidden="true"></span>
          <span>Hệ thống Khảo thí và Giám sát AI</span>
        </div>

        <div class="flex items-center gap-5">
          <button @click="activeTab = 'guide'" type="button" class="hover:text-[var(--color-ink)] cursor-pointer">Quy chế và CTT</button>
          <router-link to="/login" class="hover:text-[var(--color-ink)]">Đăng nhập</router-link>
        </div>
      </div>
    </footer>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useAuthStore } from '../stores/auth'

const auth = useAuthStore()

const dashboardRoute = computed(() =>
  auth.role === 'Teacher' || auth.role === 'Admin' ? '/teacher' : '/student'
)

const activeTab = ref<'hub' | 'guide'>('hub')
const isMobileMenuOpen = ref(false)

// Interactive Simulation Scenario (AI Station on Hero)
type DemoScenario = 'normal' | 'two_faces' | 'tab_escape'
const demoScenario = ref<DemoScenario>('normal')

const scenarioDetails: Record<
  DemoScenario,
  { title: string; description: string; events: { label: string; time: string }[] }
> = {
  normal: {
    title: 'Phiên thi tuân thủ quy chế',
    description: 'Khuôn mặt ổn định trước camera, cửa sổ toàn màn hình được khóa và không ghi nhận tiếng nhắc bài.',
    events: [
      { label: 'Xác thực ảnh thẻ sinh trắc đạt ngưỡng', time: '08:00:12' },
      { label: 'Khóa chế độ toàn màn hình ổn định', time: '08:14:05' }
    ]
  },
  two_faces: {
    title: 'Phát hiện 2 người trong phòng thi',
    description: 'Tự động lưu ảnh webcam đối chiếu ảnh thẻ kèm đoạn ghi âm môi trường vào hồ sơ biên bản A4.',
    events: [
      { label: 'AI phát hiện thêm khuôn mặt thứ 2', time: '08:16:40' },
      { label: 'Lưu ảnh webcam & đoạn thu âm bằng chứng', time: '08:16:42' }
    ]
  },
  tab_escape: {
    title: 'Phát hiện rời khỏi cửa sổ làm bài',
    description: 'Tự động chụp toàn bộ màn hình tại thời điểm chuyển tab làm bằng chứng và cảnh báo thí sinh quay lại.',
    events: [
      { label: 'Thoát khỏi cửa sổ toàn màn hình', time: '08:18:09' },
      { label: 'Chụp ảnh màn hình bằng chứng tự động', time: '08:18:10' }
    ]
  }
}

const currentScenario = computed(() => scenarioDetails[demoScenario.value])

// Interactive 3-Role Switcher
type SystemRole = 'admin' | 'teacher' | 'student'
const activeRole = ref<SystemRole>('teacher')

const roleTabs: { key: SystemRole; label: string }[] = [
  { key: 'admin', label: 'Quản trị viên' },
  { key: 'teacher', label: 'Giảng viên' },
  { key: 'student', label: 'Sinh viên' }
]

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
    summary: 'Kiểm soát toàn bộ tài khoản giảng viên, sinh viên và điều phối phân công lớp học phần toàn trường.',
    points: [
      'Cấp quyền, khóa/mở khóa hoặc đặt lại mật khẩu tài khoản trong hệ thống.',
      'Xem tất cả lớp học phần và phân công giảng viên phụ trách từng lớp.',
      'Quản lý mã mời Giảng viên để ngăn sinh viên tự đăng ký vượt quyền.'
    ],
    tableTitle: 'Danh sách điều phối tài khoản & lớp',
    tableTag: 'Admin Console',
    columns: ['Họ và tên', 'Phân quyền', 'Trạng thái'],
    rows: [
      { col1: 'TS. Nguyễn Văn An', col2: 'Teacher · 3 lớp', col3: 'Đang hoạt động', ok: true },
      { col1: 'ThS. Trần Thị Bình', col2: 'Teacher · 2 lớp', col3: 'Đang hoạt động', ok: true },
      { col1: 'B21DCCN015 · Lê Minh', col2: 'Student · 4 lớp', col3: 'Đã xác thực', ok: true }
    ],
    footerNote: 'Tách biệt hoàn toàn quyền quản trị với quyền giảng dạy.'
  },
  teacher: {
    heading: 'Giảng viên (Cán bộ coi thi)',
    summary: 'Quản lý danh sách lớp học phần cả học kỳ, soạn đề kèm hình ảnh và giám sát trực tiếp phòng thi.',
    points: [
      'Tạo lớp học phần với mã tham gia riêng hoặc dán hàng loạt MSSV từ Excel.',
      'Cấu hình bật/tắt AI Proctoring, ngưỡng vi phạm (0–20) và ảnh minh họa từng câu.',
      'Giám sát sĩ số cả lớp (kể cả SV chưa vào thi) và xuất bảng điểm, biên bản A4.'
    ],
    tableTitle: 'Sổ lớp học phần · INT1306-01 (Mạng máy tính)',
    tableTag: 'Mã lớp: K7M9QP',
    columns: ['Mã SV', 'Họ tên sinh viên', 'Liên kết TK'],
    rows: [
      { col1: 'Nguyễn Văn An', col2: 'B21DCCN001', col3: 'Đã liên kết TK', ok: true },
      { col1: 'Trần Thị Bình', col2: 'B21DCCN002', col3: 'Đã liên kết TK', ok: true },
      { col1: 'Phạm Hoàng Nam', col2: 'B21DCCN003', col3: 'Chờ ĐK khớp MSSV', ok: false }
    ],
    footerNote: 'Giảng viên chỉ thấy và chấm các lớp, đề thi do mình phụ trách.'
  },
  student: {
    heading: 'Sinh viên (Thí sinh)',
    summary: 'Tự động nhận đề thi theo lớp học phần mà không cần nhập mã PIN rời rạc hay cài thêm phần mềm.',
    points: [
      'Đề thi của lớp đang theo học tự động hiển thị trên Bảng điều khiển.',
      'Có thể tự tham gia thêm lớp học phần mới bằng mã 6 ký tự từ giảng viên.',
      'Kiểm tra camera, micro rõ ràng trước giờ thi; tự động đồng bộ bài làm khi mạng chập chờn.'
    ],
    tableTitle: 'Phòng thi được gán tự động theo lớp',
    tableTag: 'Trình duyệt Web',
    columns: ['Bài thi', 'Lớp học phần', 'Quyền vào thi'],
    rows: [
      { col1: 'Giữa kỳ Kiến trúc máy tính', col2: 'INT1306-01', col3: 'Mở qua lớp (không cần PIN)', ok: true },
      { col1: 'Kiểm tra Hệ điều hành', col2: 'INT1319-02', col3: 'Mở qua lớp (không cần PIN)', ok: true },
      { col1: 'Kỳ thi Olympic Tin học', col2: 'Tự do · PIN', col3: 'Nhập mã PIN 6 số', ok: false }
    ],
    footerNote: 'Khóa truy cập chéo 3 lớp đối với sinh viên không thuộc danh sách lớp.'
  }
}

const currentRoleData = computed(() => roleDetails[activeRole.value])

const workflowSteps = [
  {
    label: 'Bước 1',
    title: 'Quản lý lớp học phần',
    desc: 'Tạo lớp theo học kỳ, sinh mã tham gia 6 ký tự hoặc dán hàng loạt MSSV từ Excel để tự khớp tài khoản.',
    iconPath: 'M18 18.72a9.094 9.094 0 0 0 3.741-.479 3 3 0 0 0-4.682-2.72m.94 3.198.001.031c0 .225-.012.447-.037.666A11.944 11.944 0 0 1 12 21c-2.17 0-4.207-.576-5.963-1.584A6.062 6.062 0 0 1 6 18.719m12 0a5.971 5.971 0 0 0-.941-3.197m0 0A5.995 5.995 0 0 0 12 12.75a5.995 5.995 0 0 0-5.058 2.772m0 0a3 3 0 0 0-4.681 2.72 8.986 8.986 0 0 0 3.74.477m.94-3.197a5.971 5.971 0 0 0-.94 3.197M15 6.75a3 3 0 1 1-6 0 3 3 0 0 1 6 0Zm6 3a2.25 2.25 0 1 1-4.5 0 2.25 2.25 0 0 1 4.5 0Zm-13.5 0a2.25 2.25 0 1 1-4.5 0 2.25 2.25 0 0 1 4.5 0Z'
  },
  {
    label: 'Bước 2',
    title: 'Soạn đề & cấu hình AI',
    desc: 'Soạn câu hỏi kèm hình ảnh minh họa, bật trộn câu/đáp án, tùy chỉnh ngưỡng vi phạm và AI giám sát từng đề.',
    iconPath: 'M16.862 4.487 18.55 2.8a1.875 1.875 0 1 1 2.652 2.652L10.582 16.07a4.5 4.5 0 0 1-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 0 1 1.13-1.897l8.932-8.931Zm0 0L19.5 7.125M18 14v4.75A2.25 2.25 0 0 1 15.75 21H5.25A2.25 2.25 0 0 1 3 18.75V8.25A2.25 2.25 0 0 1 5.25 6H10'
  },
  {
    label: 'Bước 3',
    title: 'Giám sát trực tiếp đa kênh',
    desc: 'Theo dõi đầy đủ sĩ số lớp theo thời gian thực; ghi nhận bằng chứng khuôn mặt, âm thanh và chụp màn hình rời tab.',
    iconPath: 'M2.036 12.322a1.012 1.012 0 0 1 0-.639C3.423 7.51 7.36 4.5 12 4.5c4.638 0 8.573 3.007 9.963 7.178.07.207.07.431 0 .639C20.577 16.49 16.64 19.5 12 19.5c-4.638 0-8.573-3.007-9.963-7.178Z M15 12a3 3 0 1 1-6 0 3 3 0 0 1 6 0Z'
  },
  {
    label: 'Bước 4',
    title: 'Bảng điểm, biên bản & CTT',
    desc: 'Tự động thu bài khi quá ngưỡng hoặc cho thi lại hợp lệ; xuất bảng điểm Excel, biên bản A4 và phân tích đề CTT.',
    iconPath: 'M3 13.125C3 12.504 3.504 12 4.125 12h2.25c.621 0 1.125.504 1.125 1.125v6.75C7.5 20.496 6.996 21 6.375 21h-2.25A1.125 1.125 0 0 1 3 19.875v-6.75ZM9.75 8.625c0-.621.504-1.125 1.125-1.125h2.25c.621 0 1.125.504 1.125 1.125v11.25c0 .621-.504 1.125-1.125 1.125h-2.25a1.125 1.125 0 0 1-1.125-1.125V8.625ZM16.5 4.125c0-.621.504-1.125 1.125-1.125h2.25C20.496 3 21 3.504 21 4.125v15.75c0 .621-.504 1.125-1.125 1.125h-2.25a1.125 1.125 0 0 1-1.125-1.125V4.125Z'
  }
]

// Countdown timer for AI station preview
const timerSeconds = ref(38 * 60 + 24)
let timerInterval: any = null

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
    a: 'Không. Toàn bộ hệ thống EduGuard hoạt động 100% trên trình duyệt web (Chrome, Edge, Brave). AI nhận diện khuôn mặt, thu âm nhắc bài và phát hiện chuyển tab chạy trực tiếp trên trình duyệt của thí sinh.'
  },
  {
    q: 'Hệ thống xử lý thế nào khi thí sinh bị rớt mạng trong lúc thi?',
    a: 'Các câu trả lời được lưu tạm thời trên trình duyệt. Khi kết nối phục hồi, hệ thống tự động đồng bộ câu trả lời về máy chủ và giữ đúng thời gian đóng ca thi đã cấu hình.'
  },
  {
    q: 'Giảng viên có thể xem lại các bằng chứng vi phạm như thế nào?',
    a: 'Tại mục Nhật ký vi phạm trong Bảng điều khiển, giảng viên xem toàn bộ sự vụ kèm ảnh chụp màn hình rời tab, ảnh webcam khi phát hiện nhiều người hoặc mất mặt và đoạn âm thanh ghi nhận, sau đó xuất biên bản kỷ luật mẫu A4.'
  },
  {
    q: 'Cơ chế Lớp học phần và Whitelist khóa phòng theo MSSV hoạt động ra sao?',
    a: 'Giảng viên nhập danh sách MSSV một lần cho cả Lớp học phần để gắn nhiều đề thi trong học kỳ (sinh viên tự thấy đề mà không cần nhập PIN), hoặc bật Whitelist riêng khi cần giới hạn thêm cho từng ca thi cụ thể.'
  }
]

onMounted(() => {
  timerInterval = setInterval(() => {
    if (timerSeconds.value > 0) {
      timerSeconds.value--
    } else {
      timerSeconds.value = 38 * 60 + 24
    }
  }, 1000)
})

onUnmounted(() => {
  if (timerInterval) clearInterval(timerInterval)
})
</script>

<style scoped>
.landing-display,
.landing-section {
  overflow-wrap: break-word;
  min-width: 0;
  text-wrap: balance;
}

@media (prefers-reduced-motion: reduce) {
  * {
    transition-duration: 0.01ms !important;
    animation-duration: 0.01ms !important;
  }
}
</style>
