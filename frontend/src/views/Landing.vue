<template>
  <div class="min-h-screen bg-[var(--color-paper)] font-sans text-[var(--color-ink)] flex flex-col overflow-x-clip">

    <!-- 1. Official Prussian Indigo Masthead (Distilled: Brand + 3 Core Tabs + Auth) -->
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

        <!-- 3 Focused Navigation Tabs -->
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
            @click="activeTab = 'exam'"
            type="button"
            class="h-full px-3 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-b-2"
            :class="activeTab === 'exam' ? 'border-[var(--color-board-type)] text-[var(--color-board-type)] font-semibold' : 'border-transparent text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)]'"
          >
            Phòng thi thử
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
              :to="auth.role === 'Teacher' || auth.role === 'Admin' ? '/teacher' : '/student'"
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
        <button @click="activeTab = 'hub'; isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-[var(--color-board-type)] hover:bg-[var(--color-graphite-2)] transition-colors duration-150">Tổng quan</button>
        <button @click="activeTab = 'exam'; isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-[var(--color-board-type)] hover:bg-[var(--color-graphite-2)] transition-colors duration-150">Phòng thi thử</button>
        <button @click="activeTab = 'guide'; isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-[var(--color-board-type)] hover:bg-[var(--color-graphite-2)] transition-colors duration-150">Quy chế và CTT</button>
        <router-link v-if="!auth.token" to="/login" @click="isMobileMenuOpen = false" class="block px-3 py-2 text-sm font-medium text-[var(--color-graphite-muted)] hover:text-[var(--color-board-type)] border-t border-[var(--color-graphite-border)] mt-2 pt-3">Đăng nhập</router-link>
      </div>
    </header>

    <!-- MAIN CONTENT -->
    <main class="w-full flex-1">

      <!-- ======================================================== -->
      <!-- TAB 1: DISTILLED LANDING PAGE (CLEAN, AIRY, ZERO REPETITION) -->
      <!-- ======================================================== -->
      <div v-if="activeTab === 'hub'">

        <!-- 1. FIRST VIEWPORT: Focused Headline + Interactive Sealed Dossier -->
        <section class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 pt-10 pb-14 lg:pt-12 lg:pb-16 space-y-8">

          <!-- Clean Editorial Opening (Generous Whitespace, Zero Redundant Spec Table) -->
          <div class="max-w-2xl space-y-4">
            <h1 class="landing-display font-editorial text-3xl sm:text-4xl lg:text-[44px] font-bold text-[var(--color-ink)] leading-[1.08]">
              Thi trực tuyến chuẩn khảo thí đại học.
            </h1>
            <p class="text-base text-[var(--color-ink-2)] leading-relaxed max-w-[52ch]">
              Giám sát khuôn mặt, chụp màn hình khi rời tab, thu âm nhắc bài và xuất biên bản mẫu A4 ngay trên trình duyệt.
            </p>

            <div class="flex flex-wrap items-center gap-3 pt-1">
              <router-link
                :to="auth.token ? (auth.role === 'Teacher' || auth.role === 'Admin' ? '/teacher' : '/student') : '/register'"
                data-primary-action
                class="dossier-btn-primary px-5 py-2.5 rounded-sm text-sm font-medium cursor-pointer whitespace-nowrap"
              >
                {{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
              </router-link>

              <button
                @click="activeTab = 'exam'"
                type="button"
                class="dossier-btn-secondary px-5 py-2.5 rounded-sm text-sm font-medium cursor-pointer active:translate-y-px disabled:opacity-50 disabled:cursor-not-allowed whitespace-nowrap"
              >
                Thử phòng thi mô phỏng
              </button>
            </div>
          </div>

          <!-- Interactive Sealed Examination Dossier -->
          <div data-thesis class="bg-[var(--color-paper-card)] border-2 border-[var(--color-rule-heavy)] rounded-sm overflow-hidden">

            <!-- Dossier Header -->
            <div class="px-5 py-3 bg-[var(--color-paper-2)] border-b border-[var(--color-rule-heavy)] flex flex-col sm:flex-row sm:items-center justify-between gap-3">
              <span class="font-semibold text-sm text-[var(--color-ink)]">
                Hồ sơ giám sát mẫu #08, môn Kiến trúc máy tính
              </span>

              <!-- 3-Stop Scenario Switcher -->
              <div class="inline-flex border border-[var(--color-rule-heavy)] rounded-sm overflow-hidden self-start sm:self-auto" role="tablist" aria-label="Chọn kịch bản giám sát AI">
                <button
                  @click="demoScenario = 'normal'"
                  type="button"
                  role="tab"
                  :aria-selected="demoScenario === 'normal'"
                  class="px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-r border-[var(--color-rule-heavy)]"
                  :class="demoScenario === 'normal' ? 'bg-[var(--color-board)] text-[var(--color-board-type)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
                >
                  1 người hợp lệ
                </button>
                <button
                  @click="demoScenario = 'two_faces'"
                  type="button"
                  role="tab"
                  :aria-selected="demoScenario === 'two_faces'"
                  class="px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-r border-[var(--color-rule-heavy)]"
                  :class="demoScenario === 'two_faces' ? 'bg-[var(--color-bad)] text-[var(--color-accent-ink)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
                >
                  2 người (vi phạm)
                </button>
                <button
                  @click="demoScenario = 'tab_escape'"
                  type="button"
                  role="tab"
                  :aria-selected="demoScenario === 'tab_escape'"
                  class="px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
                  :class="demoScenario === 'tab_escape' ? 'bg-[var(--color-warn)] text-[var(--color-accent-ink)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
                >
                  Thoát tab
                </button>
              </div>
            </div>

            <!-- Dossier Content Spread -->
            <div class="grid grid-cols-1 lg:grid-cols-12 divide-y lg:divide-y-0 lg:divide-x divide-[var(--color-rule)]">

              <!-- Left: Live Inspection Viewport -->
              <div class="lg:col-span-5 p-5 bg-[var(--color-paper)] flex flex-col justify-between gap-3">
                <div class="h-44 rounded-sm bg-[var(--color-board)] border border-[var(--color-rule-heavy)] relative flex flex-col items-center justify-center p-4 pb-10">
                  <div v-if="demoScenario === 'normal'" class="flex flex-col items-center text-center">
                    <div class="w-14 h-14 rounded-full border-2 border-dashed border-[var(--color-ok-border)] flex items-center justify-center text-[var(--color-ok-border)]">
                      <svg class="w-7 h-7" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                      </svg>
                    </div>
                    <span class="text-xs text-[var(--color-board-type)] font-medium mt-2">1 khuôn mặt khớp ảnh thẻ</span>
                  </div>

                  <div v-else-if="demoScenario === 'two_faces'" class="flex flex-col items-center text-center">
                    <div class="flex items-center gap-3">
                      <div class="w-12 h-12 rounded-full border border-[var(--color-bad-border)] bg-[var(--color-graphite-2)] flex items-center justify-center text-[var(--color-bad-border)]">
                        <svg class="w-6 h-6" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                        </svg>
                      </div>
                      <div class="w-12 h-12 rounded-full border-2 border-dashed border-[var(--color-bad-border)] bg-[var(--color-graphite-2)] flex items-center justify-center text-[var(--color-bad-border)]">
                        <svg class="w-6 h-6" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z" />
                        </svg>
                      </div>
                    </div>
                    <span class="text-xs text-[var(--color-bad-border)] font-medium mt-2">Phát hiện 2 người trong khung hình</span>
                  </div>

                  <div v-else class="flex flex-col items-center text-center">
                    <div class="w-12 h-12 rounded-sm bg-[var(--color-graphite-2)] border border-[var(--color-warn-border)] text-[var(--color-warn-border)] flex items-center justify-center">
                      <svg class="w-6 h-6" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <rect width="20" height="14" x="2" y="3" rx="2"/>
                        <path d="M8 21h8m-4-4v4"/>
                      </svg>
                    </div>
                    <span class="text-xs text-[var(--color-warn-border)] font-medium mt-2">Chụp ảnh màn hình rời tab</span>
                  </div>

                  <div class="absolute bottom-2 left-2 right-2 px-2.5 py-1 bg-[var(--color-graphite-2)] border border-[var(--color-graphite-border)] flex items-center justify-between text-[11px] text-[var(--color-board-type)]">
                    <span>{{ demoScenario === 'normal' ? 'Webcam 68 điểm' : (demoScenario === 'two_faces' ? 'Webcam + Ghi âm' : 'Screen Capture') }}</span>
                    <span class="num text-[var(--color-graphite-muted)]">{{ formattedTimeLeft }}</span>
                  </div>
                </div>
              </div>

              <!-- Right: Live Minute Verdict & Tilted Rubber Stamp -->
              <div class="lg:col-span-7 p-6 flex flex-col justify-between gap-5">
                <div class="flex items-start justify-between gap-4">
                  <div class="space-y-1.5">
                    <h2 class="font-editorial text-xl font-bold text-[var(--color-ink)] leading-snug">
                      {{ demoScenario === 'normal' ? 'Phiên thi tuân thủ quy chế' : (demoScenario === 'two_faces' ? 'Phát hiện 2 người trong phòng thi' : 'Phát hiện rời khỏi cửa sổ làm bài') }}
                    </h2>
                    <p class="text-sm text-[var(--color-ink-2)] leading-relaxed max-w-[48ch]">
                      {{ demoScenario === 'normal'
                        ? 'Khuôn mặt ổn định trước camera, cửa sổ toàn màn hình được khóa và không ghi nhận tiếng nhắc bài.'
                        : (demoScenario === 'two_faces'
                          ? 'Tự động lưu ảnh webcam đối chiếu ảnh thẻ kèm đoạn ghi âm môi trường vào hồ sơ biên bản A4.'
                          : 'Tự động chụp toàn bộ màn hình tại thời điểm chuyển tab làm bằng chứng, đồng thời cảnh báo thí sinh quay lại.') }}
                    </p>
                  </div>

                  <span
                    class="registry-stamp shrink-0 whitespace-nowrap"
                    :class="demoScenario === 'normal'
                      ? 'text-[var(--color-ok)] border-[var(--color-ok)] bg-[var(--color-ok-soft)]'
                      : 'text-[var(--color-bad)] border-[var(--color-bad)] bg-[var(--color-bad-soft)]'"
                  >
                    {{ demoScenario === 'normal' ? 'ĐẠT QUY CHẾ' : 'LẬP BIÊN BẢN' }}
                  </span>
                </div>

                <div class="border-t border-[var(--color-rule)] pt-4 grid grid-cols-3 gap-4 text-xs">
                  <div>
                    <span class="text-[var(--color-muted)] block">Bằng chứng</span>
                    <span class="font-semibold text-[var(--color-ink)] mt-0.5 block">
                      {{ demoScenario === 'normal' ? 'Chưa phát sinh' : (demoScenario === 'two_faces' ? 'Webcam + âm thanh' : 'Ảnh màn hình') }}
                    </span>
                  </div>
                  <div>
                    <span class="text-[var(--color-muted)] block">Toàn màn hình</span>
                    <span class="font-semibold mt-0.5 block" :class="demoScenario === 'tab_escape' ? 'text-[var(--color-warn)]' : 'text-[var(--color-ok)]'">
                      {{ demoScenario === 'tab_escape' ? 'Bị gián đoạn' : 'Đang khóa' }}
                    </span>
                  </div>
                  <div>
                    <span class="text-[var(--color-muted)] block">Cảnh báo</span>
                    <span class="num font-semibold mt-0.5 block" :class="demoScenario === 'normal' ? 'text-[var(--color-ink)]' : 'text-[var(--color-bad)]'">
                      {{ demoScenario === 'normal' ? '0 / 3 lần' : '1 / 3 lần' }}
                    </span>
                  </div>
                </div>
              </div>

            </div>
          </div>
        </section>

        <!-- 2. CONCISE 3-CHANNEL EVIDENCE STRIP -->
        <section class="border-t border-[var(--color-rule)] bg-[var(--color-paper-card)]">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 space-y-6">
            <h2 class="landing-section font-editorial text-2xl font-bold text-[var(--color-ink)]">
              Ba kênh bằng chứng tách biệt, không báo lỗi oan.
            </h2>

            <div class="grid grid-cols-1 lg:grid-cols-3 border-t-2 border-b border-[var(--color-rule-heavy)] divide-y lg:divide-y-0 lg:divide-x divide-[var(--color-rule)]">
              <div class="py-5 lg:pr-7 space-y-1.5">
                <h3 class="text-sm font-semibold text-[var(--color-ink)]">Chuyển tab hoặc thoát toàn màn hình</h3>
                <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                  Chụp ngay ảnh màn hình thực tế khi rời tab và miễn trừ hộp thoại cấp quyền camera, micro lần đầu.
                </p>
              </div>

              <div class="py-5 lg:px-7 space-y-1.5">
                <h3 class="text-sm font-semibold text-[var(--color-ink)]">Mất khuôn mặt hoặc nhiều người hỗ trợ</h3>
                <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                  AI sinh trắc chạy trực tiếp trên trình duyệt, tự động lưu ảnh webcam đối chiếu ảnh thẻ sinh viên.
                </p>
              </div>

              <div class="py-5 lg:pl-7 space-y-1.5">
                <h3 class="text-sm font-semibold text-[var(--color-ink)]">Thu âm nhắc bài và đo lường CTT</h3>
                <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
                  Ghi âm đoạn thoại bất thường gửi vào biên bản A4, đồng thời tính độ khó P và độ phân cách D sau ca thi.
                </p>
              </div>
            </div>
          </div>
        </section>

        <!-- 3. COMPACT 1-ROW PRUSSIAN INDIGO CLOSING BAND -->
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
              :to="auth.token ? (auth.role === 'Teacher' || auth.role === 'Admin' ? '/teacher' : '/student') : '/register'"
              class="inline-flex items-center justify-center px-5 py-2.5 text-sm font-semibold rounded-sm bg-[var(--color-paper-card)] text-[var(--color-board)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer whitespace-nowrap shrink-0 self-start sm:self-center"
            >
              {{ auth.token ? 'Mở bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
            </router-link>
          </div>
        </section>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 2: EXAM SIMULATION (Phòng thi thử) -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'exam'" class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-6">
        <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
          <button
            @click="activeTab = 'hub'"
            type="button"
            class="dossier-btn-secondary inline-flex items-center gap-2 px-3.5 py-2 rounded-sm text-xs font-medium cursor-pointer whitespace-nowrap self-start"
          >
            <svg class="w-3.5 h-3.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
            </svg>
            <span>Về trang tổng quan</span>
          </button>

          <div class="inline-flex border border-[var(--color-rule-heavy)] rounded-sm overflow-hidden self-start sm:self-auto">
            <button
              @click="demoScenario = 'normal'"
              type="button"
              class="px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-r border-[var(--color-rule-heavy)]"
              :class="demoScenario === 'normal' ? 'bg-[var(--color-board)] text-[var(--color-board-type)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
            >
              1 người
            </button>
            <button
              @click="demoScenario = 'two_faces'"
              type="button"
              class="px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-r border-[var(--color-rule-heavy)]"
              :class="demoScenario === 'two_faces' ? 'bg-[var(--color-bad)] text-[var(--color-accent-ink)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
            >
              2 người (vi phạm)
            </button>
            <button
              @click="demoScenario = 'tab_escape'"
              type="button"
              class="px-3 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              :class="demoScenario === 'tab_escape' ? 'bg-[var(--color-warn)] text-[var(--color-accent-ink)] font-semibold' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'"
            >
              Thoát tab
            </button>
          </div>
        </div>

        <div class="bg-[var(--color-paper-card)] border-2 border-[var(--color-rule-heavy)] rounded-sm overflow-hidden">
          <div class="px-6 py-4 bg-[var(--color-paper-2)] border-b border-[var(--color-rule-heavy)] flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <div>
              <h2 class="font-editorial text-xl font-bold text-[var(--color-ink)]">Kiến trúc máy tính và Mạng, Học kỳ 2</h2>
              <p class="text-xs text-[var(--color-muted)] mt-0.5">
                Thí sinh: <span class="font-semibold text-[var(--color-ink)]">Nguyễn Văn Mạnh (<span class="num">B21DCCN045</span>)</span>, Phòng #08
              </p>
            </div>

            <div class="flex items-center gap-3">
              <div class="text-right bg-[var(--color-paper-card)] px-3.5 py-1.5 rounded-sm border border-[var(--color-rule-2)]">
                <span class="text-[11px] text-[var(--color-muted)] block">Thời gian còn lại</span>
                <span class="text-lg font-semibold text-[var(--color-bad)] num block">{{ formattedTimeLeft }}</span>
              </div>
              <button
                @click="alertSubmitExam"
                type="button"
                class="dossier-btn-primary px-4 py-2.5 rounded-sm text-xs font-medium cursor-pointer whitespace-nowrap"
              >
                Nộp bài thi
              </button>
            </div>
          </div>

          <div class="grid grid-cols-1 lg:grid-cols-12 divide-y lg:divide-y-0 lg:divide-x divide-[var(--color-rule)]">
            <div class="lg:col-span-8 p-6 space-y-5">
              <div class="flex items-center justify-between pb-3 border-b border-[var(--color-rule)] text-xs">
                <span class="font-semibold text-[var(--color-accent)] bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] px-2.5 py-1 rounded-sm">
                  Câu <span class="num">0{{ activeQuestionIndex + 1 }}</span> / <span class="num">05</span>
                </span>
                <span class="text-[var(--color-muted)]">Trắc nghiệm một lựa chọn</span>
              </div>

              <div class="text-base font-semibold text-[var(--color-ink)] leading-relaxed min-h-[48px]">
                {{ currentQuestion.question }}
              </div>

              <div class="space-y-2.5">
                <label
                  v-for="opt in currentQuestion.options"
                  :key="opt.key"
                  @click="userAnswers[activeQuestionIndex] = opt.key"
                  class="flex items-center gap-3 p-3.5 rounded-sm cursor-pointer transition-colors duration-150 select-none text-sm border"
                  :class="userAnswers[activeQuestionIndex] === opt.key
                    ? 'bg-[var(--color-accent-soft)] border-[var(--color-accent)] text-[var(--color-ink)] font-medium'
                    : 'bg-[var(--color-paper)] hover:bg-[var(--color-paper-2)] text-[var(--color-ink-2)] border-[var(--color-rule)]'"
                >
                  <div
                    class="w-6 h-6 rounded-sm flex items-center justify-center shrink-0 text-xs font-semibold"
                    :class="userAnswers[activeQuestionIndex] === opt.key
                      ? 'bg-[var(--color-accent)] text-[var(--color-accent-ink)]'
                      : 'bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] text-[var(--color-ink)]'"
                  >
                    {{ opt.key }}
                  </div>
                  <span>{{ opt.text }}</span>
                </label>
              </div>

              <div class="pt-4 border-t border-[var(--color-rule)] flex items-center justify-between flex-wrap gap-2">
                <div class="flex items-center gap-1.5 flex-wrap">
                  <button
                    v-for="(_, idx) in demoQuestions"
                    :key="idx"
                    @click="activeQuestionIndex = idx"
                    type="button"
                    class="w-8 h-8 rounded-sm text-xs font-semibold num flex items-center justify-center transition-colors duration-150 cursor-pointer border"
                    :class="[
                      activeQuestionIndex === idx ? 'border-[var(--color-accent)] ring-1 ring-[var(--color-accent)]' : 'border-[var(--color-rule-2)]',
                      userAnswers[idx] ? 'bg-[var(--color-board)] text-[var(--color-board-type)]' : 'bg-[var(--color-paper-card)] text-[var(--color-ink)] hover:bg-[var(--color-paper-2)]'
                    ]"
                  >
                    {{ idx + 1 }}
                  </button>
                </div>

                <button
                  @click="activeQuestionIndex = (activeQuestionIndex + 1) % demoQuestions.length"
                  type="button"
                  class="text-xs font-semibold text-[var(--color-accent)] hover:underline cursor-pointer whitespace-nowrap"
                >
                  Câu kế tiếp
                </button>
              </div>
            </div>

            <div class="lg:col-span-4 p-6 bg-[var(--color-paper)] space-y-4">
              <span class="text-xs font-semibold text-[var(--color-ink)] block">Giám sát Webcam AI</span>

              <div class="h-44 rounded-sm bg-[var(--color-board)] border border-[var(--color-rule-heavy)] flex items-center justify-center p-4">
                <div v-if="demoScenario === 'normal'" class="flex flex-col items-center text-center">
                  <div class="w-14 h-14 rounded-full border-2 border-dashed border-[var(--color-ok-border)] flex items-center justify-center text-[var(--color-ok-border)]">
                    <svg class="w-7 h-7" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                    </svg>
                  </div>
                  <span class="text-xs text-[var(--color-board-type)] mt-2.5">68 điểm đặc trưng: Đạt</span>
                </div>

                <div v-else-if="demoScenario === 'two_faces'" class="flex flex-col items-center text-center">
                  <div class="flex items-center gap-3">
                    <div class="w-12 h-12 rounded-full border border-[var(--color-bad-border)] bg-[var(--color-graphite-2)] flex items-center justify-center text-[var(--color-bad-border)]">
                      <svg class="w-6 h-6" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                      </svg>
                    </div>
                    <div class="w-12 h-12 rounded-full border-2 border-dashed border-[var(--color-bad-border)] bg-[var(--color-graphite-2)] flex items-center justify-center text-[var(--color-bad-border)]">
                      <svg class="w-6 h-6" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z" />
                      </svg>
                    </div>
                  </div>
                  <span class="text-xs text-[var(--color-bad-border)] mt-2.5">Cảnh báo: 2 khuôn mặt</span>
                </div>

                <div v-else class="flex flex-col items-center text-center">
                  <div class="w-10 h-10 rounded-sm bg-[var(--color-graphite-2)] border border-[var(--color-warn-border)] text-[var(--color-warn-border)] flex items-center justify-center mb-2">
                    <svg class="w-5 h-5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                    </svg>
                  </div>
                  <span class="text-xs font-medium text-[var(--color-warn-border)]">Thí sinh vừa chuyển tab</span>
                </div>
              </div>

              <dl class="divide-y divide-[var(--color-rule)] border-t border-b border-[var(--color-rule)] text-xs">
                <div class="py-2.5 flex items-center justify-between">
                  <dt class="text-[var(--color-muted)]">Toàn màn hình</dt>
                  <dd class="font-semibold" :class="demoScenario === 'tab_escape' ? 'text-[var(--color-warn)]' : 'text-[var(--color-ok)]'">
                    {{ demoScenario === 'tab_escape' ? 'Bị gián đoạn' : 'Đã khóa' }}
                  </dd>
                </div>
                <div class="py-2.5 flex items-center justify-between">
                  <dt class="text-[var(--color-muted)]">Vi phạm</dt>
                  <dd class="font-semibold num" :class="demoScenario === 'normal' ? 'text-[var(--color-ink)]' : 'text-[var(--color-bad)]'">
                    {{ demoScenario === 'normal' ? '0 / 3 lần' : '1 / 3 lần' }}
                  </dd>
                </div>
              </dl>
            </div>
          </div>
        </div>
      </div>

      <!-- ======================================================== -->
      <!-- TAB 3: REGULATIONS & CTT (Consolidated Guide) -->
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
          <button @click="activeTab = 'exam'" type="button" class="hover:text-[var(--color-ink)] cursor-pointer">Phòng thi thử</button>
          <button @click="activeTab = 'guide'" type="button" class="hover:text-[var(--color-ink)] cursor-pointer">Quy chế và CTT</button>
          <router-link to="/login" class="hover:text-[var(--color-ink)]">Đăng nhập</router-link>
        </div>
      </div>
    </footer>

  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, onUnmounted } from 'vue'
import api from '../api/axios'
import { useAuthStore } from '../stores/auth'

const auth = useAuthStore()

// 3 focused tabs: hub, exam, guide
const activeTab = ref<'hub' | 'exam' | 'guide'>('hub')
const isMobileMenuOpen = ref(false)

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

// 2. Interactive Simulation Scenario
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
const activeQuestionIndex = ref(0)
const userAnswers = reactive<{ [key: number]: string }>({
  0: 'A',
  1: 'B',
  2: 'B',
  3: 'B',
  4: 'B'
})

const demoQuestions = [
  {
    question: 'Kiến trúc máy tính Von Neumann bao gồm những thành phần cơ bản nào?',
    options: [
      { key: 'A', text: 'CPU (ALU & Control Unit), Bộ nhớ chính, Hệ thống Vào/Ra (I/O) và Bus kết nối' },
      { key: 'B', text: 'GPU, Ổ cứng SSD, Màn hình hiển thị và Bàn phím' },
      { key: 'C', text: 'Khối ALU, Thanh ghi tập lệnh, BIOS và ROM' },
      { key: 'D', text: 'Bộ nhớ RAM, Bộ xử lý CPU, Bộ nhớ đệm Cache L1 và Mainboard' }
    ]
  },
  {
    question: 'Thanh ghi Program Counter (PC) trong CPU có chức năng chính nào?',
    options: [
      { key: 'A', text: 'Lưu trữ kết quả tạm thời của các phép toán số học và logic' },
      { key: 'B', text: 'Chứa địa chỉ ô nhớ của lệnh kế tiếp sẽ được nạp vào để thực thi' },
      { key: 'C', text: 'Đếm số chu kỳ xung nhịp (Clock Cycles) đã trôi qua của hệ thống' },
      { key: 'D', text: 'Điều khiển và phân luồng dữ liệu truyền trên thanh ghi hệ thống' }
    ]
  },
  {
    question: 'Giao thức nào hoạt động ở tầng Giao vận (Transport Layer) đảm bảo truyền dữ liệu tin cậy (Reliable)?',
    options: [
      { key: 'A', text: 'UDP (User Datagram Protocol)' },
      { key: 'B', text: 'TCP (Transmission Control Protocol) có cơ chế bắt tay 3 bước' },
      { key: 'C', text: 'IP (Internet Protocol)' },
      { key: 'D', text: 'ICMP (Internet Control Message Protocol)' }
    ]
  },
  {
    question: 'Bộ nhớ đệm (Cache Memory L1/L2/L3) trong máy tính được thiết kế nhằm mục đích chính gì?',
    options: [
      { key: 'A', text: 'Tăng dung lượng lưu trữ dữ liệu vĩnh viễn cho hệ điều hành' },
      { key: 'B', text: 'Thu hẹp khoảng cách chênh lệch tốc độ giữa CPU siêu nhanh và RAM chính' },
      { key: 'C', text: 'Thay thế hoàn toàn bộ nhớ RAM vật lý để tiết kiệm điện năng' },
      { key: 'D', text: 'Bảo vệ máy tính chống lại mã độc tấn công qua bộ nhớ' }
    ]
  },
  {
    question: 'Trong mô hình OSI (Open Systems Interconnection), tầng nào chịu trách nhiệm định tuyến các gói tin (Packet Routing) giữa các mạng khác nhau?',
    options: [
      { key: 'A', text: 'Tầng Liên kết dữ liệu (Data Link Layer)' },
      { key: 'B', text: 'Tầng Mạng (Network Layer) sử dụng địa chỉ logic IP' },
      { key: 'C', text: 'Tầng Giao vận (Transport Layer)' },
      { key: 'D', text: 'Tầng Ứng dụng (Application Layer)' }
    ]
  }
]

const currentQuestion = computed(() => demoQuestions[activeQuestionIndex.value])

const alertSubmitExam = () => {
  alert('Đây là giao diện mô phỏng phòng thi của EduGuard! Khi bạn đăng ký và tạo ca thi thật, hệ thống sẽ tự động chấm điểm và ghi nhận nhật ký vi phạm.')
}

// 5. FAQ Accordion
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
    q: 'Chức năng Whitelist khóa phòng theo MSSV hoạt động ra sao?',
    a: 'Giảng viên nhập danh sách Mã số sinh viên (MSSV) của lớp học phần vào cấu hình đề thi. Khi kích hoạt, chỉ những thí sinh có MSSV hợp lệ trong danh sách mới có thể nhập mã phòng để vào thi.'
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
    console.error('Failed to load real stats', error)
  }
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
