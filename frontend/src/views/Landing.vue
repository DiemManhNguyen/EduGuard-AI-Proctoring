<template>
  <MotionConfig reduced-motion="user" :in-view-options="IN_VIEW_ONCE">
    <div class="landing-root min-h-screen bg-white text-[#0f172a]">
      <!-- 1. STICKY FROSTED GLASS ENTERPRISE NAVBAR WITH GLIDING SCROLL-SPY PILL -->
      <header
        class="sticky top-0 z-40 h-16 bg-white/88 backdrop-blur-lg border-b transition-[border-color,box-shadow,background-color] duration-200"
        :class="isScrolled ? 'border-[#e5e7eb] shadow-sm shadow-slate-900/5 bg-white/95' : 'border-[#f0f0f0]'"
      >
        <div class="max-w-[1200px] mx-auto h-full px-4 sm:px-6 lg:px-8 flex items-center justify-between gap-4">
          <!-- Brand Wordmark -->
          <motion.button
            type="button"
            :while-press="{ scale: 0.97 }"
            :transition="SPRING_PRESS"
            class="flex items-center gap-2.5 bg-transparent border-0 p-0 cursor-pointer shrink-0 rounded-md focus-visible:outline-2 focus-visible:outline-[#1677ff]"
            @click="scrollToTop"
          >
            <BrandMark :size="30" class="shrink-0" />
            <div class="flex flex-col text-left leading-none">
              <span class="text-[17px] font-bold tracking-tight text-[#0f172a] whitespace-nowrap">EduGuard</span>
              <span class="text-[10px] font-medium text-[#64748b] mt-0.5 hidden sm:block">Khảo thí AI</span>
            </div>
          </motion.button>

          <!-- Desktop Navigation with Gliding Spring Pill -->
          <nav class="hidden md:flex items-center gap-1" aria-label="Điều hướng trang chủ">
            <a
              v-for="item in navLinks"
              :key="item.id"
              :href="`#${item.id}`"
              class="relative px-3.5 py-2 rounded-lg text-sm font-medium transition-colors duration-150 whitespace-nowrap"
              :class="activeSection === item.id ? 'text-[#1677ff]' : 'text-[#475569] hover:text-[#0f172a]'"
              @click.prevent="scrollToSection(`#${item.id}`)"
            >
              <motion.span
                v-if="activeSection === item.id"
                layout-id="landing-nav-pill"
                :transition="SPRING_SELECTION"
                class="absolute inset-0 rounded-lg bg-[#e6f4ff]/75 -z-10"
              />
              <span class="relative z-10">{{ item.label }}</span>
            </a>
          </nav>

          <!-- Right Auth Actions -->
          <div class="flex items-center gap-2.5 shrink-0">
            <template v-if="auth.token">
              <motion.div :while-press="{ scale: 0.97 }" :transition="SPRING_PRESS">
                <a-button type="primary" class="!font-medium" @click="router.push(dashboardRoute)">
                  {{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}
                  <template #icon><ArrowRightOutlined /></template>
                </a-button>
              </motion.div>
            </template>

            <template v-else>
              <a-button
                type="text"
                class="!hidden sm:!inline-flex !font-medium !text-[#334155] hover:!text-[#1677ff]"
                @click="router.push('/login')"
              >
                Đăng nhập
              </a-button>
              <motion.div :while-press="{ scale: 0.97 }" :transition="SPRING_PRESS">
                <a-button type="primary" class="!font-medium shadow-xs" @click="router.push('/register')">
                  Bắt đầu ngay
                </a-button>
              </motion.div>
            </template>

            <a-button
              type="text"
              class="md:!hidden !text-[#334155]"
              aria-label="Mở trình đơn điều hướng"
              @click="isMobileDrawerOpen = true"
            >
              <template #icon><MenuOutlined /></template>
            </a-button>
          </div>
        </div>
      </header>

      <!-- Mobile Navigation Drawer -->
      <a-drawer
        v-model:open="isMobileDrawerOpen"
        placement="right"
        :width="290"
        title="EduGuard"
      >
        <div class="flex flex-col gap-1">
          <a
            v-for="item in navLinks"
            :key="item.id"
            :href="`#${item.id}`"
            class="px-3.5 py-2.5 rounded-lg text-sm font-medium transition-colors"
            :class="activeSection === item.id ? 'bg-[#e6f4ff] text-[#1677ff]' : 'text-[#334155] hover:bg-[#f8fafc]'"
            @click.prevent="isMobileDrawerOpen = false; scrollToSection(`#${item.id}`)"
          >
            {{ item.label }}
          </a>

          <a-divider class="!my-3" />

          <div class="flex flex-col gap-2.5">
            <template v-if="auth.token">
              <a-button type="primary" block size="large" @click="isMobileDrawerOpen = false; router.push(dashboardRoute)">
                {{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Vào bảng điều khiển' : 'Vào phòng thi' }}
              </a-button>
            </template>
            <template v-else>
              <a-button type="primary" block size="large" @click="isMobileDrawerOpen = false; router.push('/register')">
                Tạo tài khoản miễn phí
              </a-button>
              <a-button block size="large" @click="isMobileDrawerOpen = false; router.push('/login')">
                Đăng nhập
              </a-button>
            </template>
          </div>
        </div>
      </a-drawer>

      <main>
        <!-- 2. FLAGSHIP HERO SECTION WITH SPRING STAGGER & DEPTH PARALLAX -->
        <section class="relative overflow-hidden bg-white hero-canvas border-b border-[#eef2f6]">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 pt-10 pb-14 sm:pt-14 sm:pb-18 lg:pt-18 lg:pb-22">
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-12 items-center">
              <!-- Left Hero Copy (6 cols) -->
              <div class="lg:col-span-6 flex flex-col gap-6 min-w-0">
                <motion.div
                  :initial="{ opacity: 0, y: 12 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.03 }"
                  class="inline-flex items-center gap-2 w-fit px-3.5 py-1.5 rounded-full bg-[#f0f7ff] border border-[#bae0ff] text-[#0958d9] text-xs font-semibold"
                >
                  <SafetyCertificateOutlined />
                  <span>Nền tảng khảo thí &amp; giám sát AI chuẩn đại học</span>
                </motion.div>

                <motion.h1
                  :initial="{ opacity: 0, y: 16 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.09 }"
                  class="text-3xl sm:text-4xl lg:text-[46px] font-bold text-[#0f172a] leading-[1.13] tracking-[-0.03em] m-0 break-words"
                >
                  Thi trực tuyến minh bạch với
                  <span class="hero-accent-text">giám sát AI đa kênh</span>
                </motion.h1>

                <motion.p
                  :initial="{ opacity: 0, y: 14 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.15 }"
                  class="text-base sm:text-[17px] text-[#475569] leading-relaxed m-0 max-w-[52ch]"
                >
                  Tổ chức phòng thi theo lớp học phần, chống gian lận thời gian thực ngay trên trình duyệt và tự động đo lường chất lượng từng câu hỏi theo chuẩn Kelley 27%.
                </motion.p>

                <motion.div
                  :initial="{ opacity: 0, y: 14 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.21 }"
                  class="flex flex-wrap items-center gap-3 pt-1"
                >
                  <motion.div :while-press="{ scale: 0.97 }" :transition="SPRING_PRESS">
                    <a-button
                      type="primary"
                      size="large"
                      class="!h-12 !px-6 !text-[15px] !font-semibold !rounded-xl shadow-sm"
                      @click="router.push(auth.token ? dashboardRoute : '/register')"
                    >
                      {{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
                      <template #icon><ArrowRightOutlined /></template>
                    </a-button>
                  </motion.div>

                  <motion.div :while-press="{ scale: 0.97 }" :transition="SPRING_PRESS">
                    <a-button
                      size="large"
                      class="!h-12 !px-5 !text-[15px] !font-medium !rounded-xl !text-[#1e293b] hover:!border-[#1677ff] hover:!text-[#1677ff]"
                      @click="scrollToSection('#mo-phong')"
                    >
                      <template #icon><PlayCircleOutlined /></template>
                      Thử mô phỏng phòng thi
                    </a-button>
                  </motion.div>
                </motion.div>

                <!-- 3 Architectural Capability Pillars -->
                <motion.div
                  :initial="{ opacity: 0, y: 12 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.27 }"
                  class="grid grid-cols-3 gap-4 pt-6 border-t border-[#eef2f6]"
                >
                  <div class="flex flex-col gap-1">
                    <div class="text-lg sm:text-xl font-bold text-[#0f172a] num">0 cài đặt</div>
                    <div class="text-xs text-[#64748b] leading-snug">Chạy thuần trên Chrome &amp; Edge</div>
                  </div>
                  <div class="flex flex-col gap-1">
                    <div class="text-lg sm:text-xl font-bold text-[#1677ff] num">3 kênh AI</div>
                    <div class="text-xs text-[#64748b] leading-snug">Khuôn mặt, ánh nhìn &amp; giọng nói</div>
                  </div>
                  <div class="flex flex-col gap-1">
                    <div class="text-lg sm:text-xl font-bold text-[#0f172a] num">Kelley 27%</div>
                    <div class="text-xs text-[#64748b] leading-snug">Tự động tính chỉ số P &amp; D</div>
                  </div>
                </motion.div>
              </div>

              <!-- Right Documentary Exam Hall Stage with Pointer Depth Drift (6 cols) -->
              <motion.div
                :initial="{ opacity: 0, y: 20, scale: 0.97 }"
                :animate="{ opacity: 1, y: 0, scale: 1 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.12 }"
                class="lg:col-span-6 min-w-0"
                @mousemove="onHeroMouseMove"
                @mouseleave="onHeroMouseLeave"
              >
                <div class="relative pb-6 sm:pb-8">
                  <div
                    aria-hidden="true"
                    class="hidden sm:block absolute -inset-2 rounded-[22px] bg-gradient-to-br from-[#e6f4ff]/70 via-transparent to-[#f1f5f9]/80 border border-[#e6eef8] pointer-events-none"
                  />

                  <!-- Real Documentary University Computer Lab Exam Photograph -->
                  <div class="relative rounded-2xl overflow-hidden border border-[#dbe4ef] bg-[#0f172a] shadow-xl shadow-slate-900/12 aspect-[16/10]">
                    <img
                      :src="heroExamHall"
                      alt="Sinh viên đại học làm bài thi trực tuyến tập trung trong phòng máy có cán bộ coi thi"
                      fetchpriority="high"
                      class="w-full h-full object-cover object-center block"
                    />
                    <div
                      aria-hidden="true"
                      class="absolute inset-0 bg-gradient-to-t from-[#001529]/50 via-transparent to-[#001529]/12 pointer-events-none"
                    />

                    <!-- Top-Right Live Multi-Channel Audio VAD Capsule -->
                    <motion.div
                      :initial="{ opacity: 0, y: -10, scale: 0.94 }"
                      :animate="{ opacity: 1, y: heroParallax.y * -0.7, x: heroParallax.x * -0.7, scale: 1 }"
                      :transition="SPRING_POP"
                      class="hidden sm:flex items-center gap-3 bg-[#001529]/88 backdrop-blur-md text-white border border-white/15 rounded-xl px-3.5 py-2.5 shadow-lg absolute top-3.5 right-3.5"
                    >
                      <div class="flex items-end gap-[3px] h-5" aria-hidden="true">
                        <span class="vad-eq-bar h-2 bg-[#69b1ff]" style="animation-delay: 0ms" />
                        <span class="vad-eq-bar h-4 bg-[#1677ff]" style="animation-delay: 140ms" />
                        <span class="vad-eq-bar h-3 bg-[#69b1ff]" style="animation-delay: 280ms" />
                        <span class="vad-eq-bar h-5 bg-[#52c41a]" style="animation-delay: 90ms" />
                        <span class="vad-eq-bar h-2.5 bg-[#69b1ff]" style="animation-delay: 210ms" />
                      </div>
                      <div class="leading-tight">
                        <div class="text-xs font-semibold text-white">Adaptive VAD · 120–3400 Hz</div>
                        <div class="text-[11px] text-slate-300 mt-0.5">Lọc tiếng gõ phím &amp; nhấp chuột</div>
                      </div>
                    </motion.div>

                    <!-- Bottom-Right Compact Security Channels Strip -->
                    <div class="hidden sm:flex items-center gap-2 absolute bottom-3.5 right-3.5 bg-white/95 backdrop-blur-md border border-[#e5e7eb] rounded-lg px-3 py-1.5 text-[11px] font-semibold text-[#0f172a] shadow-md">
                      <EyeOutlined style="color: #1677ff" />
                      <span>MediaPipe Eye Gaze</span>
                      <span class="text-[#cbd5e1]">|</span>
                      <LockOutlined style="color: #52c41a" />
                      <span>Toàn màn hình</span>
                    </div>
                  </div>

                  <!-- Floating Biometric Verification Card (Bottom-Left Overlap with Spring Parallax) -->
                  <motion.div
                    :initial="{ opacity: 0, y: 16, scale: 0.94 }"
                    :animate="{ opacity: 1, y: heroParallax.y, x: heroParallax.x, scale: 1 }"
                    :transition="{ ...SPRING_POP, delay: 0.24 }"
                    class="relative sm:absolute sm:-bottom-1 sm:left-4 mt-3 sm:mt-0 bg-white/98 backdrop-blur-md border border-[#e2e8f0] rounded-2xl p-3 shadow-lg shadow-slate-900/12 flex items-center gap-3.5 sm:max-w-[300px]"
                  >
                    <div class="relative w-12 h-12 rounded-xl overflow-hidden border border-[#dbe4ef] shrink-0 bg-[#0f172a]">
                      <img
                        :src="studentWebcam"
                        alt="Ảnh xác thực sinh trắc thí sinh"
                        class="w-full h-full object-cover object-top block"
                      />
                      <span class="bio-scan-line" aria-hidden="true" />
                    </div>
                    <div class="min-w-0 flex-1">
                      <div class="text-xs font-bold text-[#0f172a] flex items-center gap-1.5">
                        <CheckCircleFilled style="color: #52c41a" />
                        <span class="truncate">Khớp khuôn mặt chính chủ</span>
                      </div>
                      <div class="text-[11px] text-[#64748b] mt-0.5 truncate">
                        Face-API 128D · Khoảng cách d &lt; 0,50
                      </div>
                      <div class="mt-1.5 h-1.5 w-full rounded-full bg-[#eef2f6] overflow-hidden">
                        <motion.div
                          :initial="{ scaleX: 0 }"
                          :animate="{ scaleX: 0.88 }"
                          :transition="{ ...SPRING_BAR, delay: 0.4 }"
                          class="h-full w-full origin-left rounded-full bg-[#52c41a]"
                        />
                      </div>
                    </div>
                  </motion.div>
                </div>
              </motion.div>
            </div>
          </div>

          <!-- Architectural Engineering Standards Strip -->
          <div class="border-t border-[#eef2f6] bg-[#fafcff]">
            <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-4 flex flex-wrap items-center justify-between gap-x-6 gap-y-2.5 text-xs font-medium text-[#475569]">
              <span v-for="spec in engineeringSpecs" :key="spec.label" class="inline-flex items-center gap-2">
                <component :is="spec.icon" class="text-sm" :style="{ color: spec.color }" />
                <span>{{ spec.label }}</span>
              </span>
            </div>
          </div>
        </section>

        <!-- 3. INTERACTIVE PRODUCT COMMAND STUDIO (#mo-phong) -->
        <section id="mo-phong" class="bg-[#f6f8fb] border-b border-[#eef2f6] py-16 lg:py-24">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-8">
            <motion.div
              :initial="{ opacity: 0, y: 18 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="flex flex-col md:flex-row md:items-end justify-between gap-4"
            >
              <div class="flex flex-col gap-2 max-w-2xl">
                <span class="text-sm font-semibold text-[#1677ff]">Trải nghiệm tương tác trực tiếp</span>
                <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                  Chạm thử toàn bộ hệ thống ngay trên trang chủ
                </h2>
                <p class="text-sm sm:text-[15px] text-[#64748b] m-0">
                  Chọn câu trả lời, giả lập tình huống cảnh báo AI, gia hạn thời gian cho thí sinh hoặc tra cứu chỉ số CTT thực tế.
                </p>
              </div>

              <!-- Custom Gliding Spring Tab Switcher -->
              <div class="inline-flex items-center p-1 rounded-xl bg-[#e9eef5] border border-[#dce4ef] self-start shrink-0 overflow-x-auto max-w-full">
                <button
                  v-for="tab in previewTabs"
                  :key="tab.value"
                  type="button"
                  class="relative px-3.5 py-2 rounded-lg text-xs sm:text-sm font-semibold cursor-pointer bg-transparent border-0 transition-colors duration-150 inline-flex items-center gap-1.5 whitespace-nowrap focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                  :class="activePreview === tab.value ? 'text-[#1677ff]' : 'text-[#475569] hover:text-[#0f172a]'"
                  @click="switchPreviewTab(tab.value)"
                >
                  <motion.span
                    v-if="activePreview === tab.value"
                    layout-id="studio-tab-pill"
                    :transition="SPRING_SELECTION"
                    class="absolute inset-0 rounded-lg bg-white shadow-xs"
                  />
                  <component :is="tab.icon" class="relative z-10 text-sm" />
                  <span class="relative z-10">{{ tab.label }}</span>
                </button>
              </div>
            </motion.div>

            <!-- Elevated Product Studio Frame -->
            <motion.div
              :initial="{ opacity: 0, y: 20 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="{ ...SPRING_ENTRANCE, delay: 0.06 }"
              class="rounded-2xl border border-[#dce4ef] bg-white shadow-md shadow-slate-900/5 overflow-hidden"
            >
              <!-- Sleek Studio Status Bar -->
              <div class="px-5 py-3 bg-[#001529] text-white flex flex-wrap items-center justify-between gap-3">
                <div class="flex items-center gap-2.5 min-w-0">
                  <BrandMark :size="20" class="shrink-0" />
                  <span class="text-xs font-semibold text-white truncate">
                    {{ activeStudioTitle }}
                  </span>
                </div>
                <div class="flex items-center gap-2 text-[11px] text-slate-300">
                  <span class="w-2 h-2 rounded-full bg-[#52c41a]" />
                  <span>Chế độ mô phỏng tương tác trực tiếp</span>
                </div>
              </div>

              <AnimatePresence mode="wait">
                <!-- TAB 1: PLAYABLE STUDENT EXAM + AI SCENARIO SIMULATOR -->
                <motion.div
                  v-if="activePreview === 'exam'"
                  key="exam"
                  :initial="{ opacity: 0, x: previewDirection * 12, filter: 'blur(4px)' }"
                  :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                  :exit="{ opacity: 0, x: previewDirection * -12, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                  class="grid grid-cols-1 lg:grid-cols-12"
                >
                  <!-- Left Interactive Exam Paper (7 cols) -->
                  <div class="lg:col-span-7 p-6 sm:p-8 flex flex-col justify-between gap-6 lg:border-r border-[#eef2f6] min-w-0">
                    <div class="flex flex-col gap-5">
                      <div class="flex flex-wrap items-center justify-between gap-3 pb-4 border-b border-[#f0f0f0]">
                        <div>
                          <div class="text-xs text-[#64748b]">Học phần Kiến trúc máy tính · Phòng thi mô phỏng</div>
                          <h3 class="text-base font-bold text-[#0f172a] mt-0.5 mb-0">
                            Câu {{ activeQuestionIndex + 1 }} / {{ sampleQuestions.length }}
                          </h3>
                        </div>

                        <div class="flex items-center gap-2 flex-wrap">
                          <a-tag color="success" class="!m-0">
                            <template #icon><CheckCircleOutlined /></template>
                            {{ currentSelectedAnswer ? `Đã lưu đáp án ${currentSelectedAnswer}` : 'Chưa chọn đáp án' }}
                          </a-tag>
                          <a-tag color="blue" class="!m-0 num !font-semibold !px-2.5">
                            <template #icon><ClockCircleOutlined /></template>
                            {{ formattedTimeLeft }}
                          </a-tag>
                        </div>
                      </div>

                      <!-- Question Palette Pills -->
                      <div class="flex items-center justify-between gap-2 flex-wrap">
                        <div class="flex items-center gap-1.5">
                          <motion.button
                            v-for="(q, idx) in sampleQuestions"
                            :key="q.id"
                            type="button"
                            :while-press="{ scale: 0.96 }"
                            :transition="SPRING_PRESS"
                            class="h-8 px-3 rounded-lg text-xs font-semibold border cursor-pointer transition-colors duration-150 num"
                            :class="activeQuestionIndex === idx
                              ? 'bg-[#1677ff] text-white border-[#1677ff]'
                              : (demoAnswers[q.id]
                                ? 'bg-[#f6ffed] text-[#389e0d] border-[#b7eb8f] hover:border-[#52c41a]'
                                : 'bg-white text-[#475569] border-[#e2e8f0] hover:border-[#91caff]')"
                            @click="goToQuestion(idx)"
                          >
                            Câu {{ idx + 1 }}
                          </motion.button>
                        </div>
                        <span class="text-xs text-[#64748b] num">
                          Đã làm: <strong class="text-[#0f172a]">{{ answeredDemoCount }}/{{ sampleQuestions.length }}</strong>
                        </span>
                      </div>

                      <!-- Directional Question Swap -->
                      <AnimatePresence mode="wait">
                        <motion.div
                          :key="currentSampleQuestion.id"
                          :initial="{ opacity: 0, x: questionDirection * 18, filter: 'blur(3px)' }"
                          :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                          :exit="{ opacity: 0, x: questionDirection * -18, filter: 'blur(3px)', transition: PANEL_EXIT_TRANSITION }"
                          class="flex flex-col gap-4"
                        >
                          <p class="text-[15px] font-semibold text-[#0f172a] leading-relaxed m-0">
                            {{ currentSampleQuestion.prompt }}
                          </p>

                          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
                            <motion.button
                              v-for="opt in currentSampleQuestion.options"
                              :key="opt.key"
                              type="button"
                              :while-press="{ scale: 0.985 }"
                              :transition="SPRING_CHOICE"
                              class="w-full text-left p-3.5 rounded-xl border transition-colors duration-150 cursor-pointer flex items-start gap-3 focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                              :class="currentSelectedAnswer === opt.key
                                ? 'border-[#1677ff] bg-[#e6f4ff]/70 shadow-2xs'
                                : 'border-[#e5e7eb] bg-white hover:border-[#91caff] hover:bg-[#fafcff]'"
                              @click="selectDemoAnswer(opt.key)"
                            >
                              <span
                                class="w-6 h-6 rounded-md text-xs font-bold flex items-center justify-center shrink-0 transition-colors duration-150"
                                :class="currentSelectedAnswer === opt.key ? 'bg-[#1677ff] text-white' : 'bg-[#f1f5f9] text-[#334155]'"
                              >
                                {{ opt.key }}
                              </span>
                              <span class="text-sm text-[#1e293b] leading-snug">{{ opt.text }}</span>
                            </motion.button>
                          </div>
                        </motion.div>
                      </AnimatePresence>
                    </div>

                    <div class="pt-4 border-t border-[#f0f0f0] flex flex-wrap items-center justify-between gap-3 text-xs">
                      <span class="text-[#64748b]">Khóa toàn màn hình · Vô hiệu hóa chuột phải · Tự động đồng bộ tiến độ</span>
                      <div class="flex items-center gap-2">
                        <a-button size="small" :disabled="activeQuestionIndex === 0" @click="goToQuestion(activeQuestionIndex - 1)">
                          Câu trước
                        </a-button>
                        <a-button
                          type="primary"
                          size="small"
                          :disabled="activeQuestionIndex === sampleQuestions.length - 1"
                          @click="goToQuestion(activeQuestionIndex + 1)"
                        >
                          Câu tiếp theo
                        </a-button>
                      </div>
                    </div>
                  </div>

                  <!-- Right Live AI Proctoring + Interactive Scenario Simulator (5 cols) -->
                  <div class="lg:col-span-5 p-6 bg-[#fafbfd] flex flex-col justify-between gap-4 border-t lg:border-t-0 border-[#eef2f6] min-w-0">
                    <div class="flex flex-col gap-3">
                      <div class="flex items-center justify-between gap-2 text-xs">
                        <span class="font-bold text-[#0f172a]">Bảng điều khiển AI trực tiếp</span>
                        <a-tag :color="activeScenarioData.tagColor" class="!m-0 font-medium">
                          {{ activeScenarioData.statusLabel }}
                        </a-tag>
                      </div>

                      <!-- Authentic Webcam Viewport -->
                      <div
                        class="relative rounded-xl overflow-hidden border-2 bg-[#0f172a] aspect-[16/10] transition-colors duration-200"
                        :style="{ borderColor: activeScenarioData.borderColor }"
                      >
                        <img
                          :src="studentWebcam"
                          alt="Khung máy ảnh giám sát trực tiếp của thí sinh"
                          class="w-full h-full object-cover object-top block"
                        />

                        <!-- Live Spring VAD Visualizer -->
                        <div class="absolute top-2.5 right-2.5 px-2.5 py-1.5 rounded-lg bg-[#001529]/84 backdrop-blur-xs text-white flex items-center gap-2">
                          <AudioOutlined :style="{ color: activeAiScenario === 'speech' ? '#faad14' : '#69b1ff' }" class="text-xs" />
                          <div class="flex items-end gap-[2.5px] h-4" aria-hidden="true">
                            <motion.span
                              v-for="(h, i) in activeScenarioData.waveBars"
                              :key="i"
                              :animate="{ scaleY: h / 16 }"
                              :transition="{ ...SPRING_BAR, delay: i * 0.025 }"
                              class="w-[3px] h-4 origin-bottom rounded-full block"
                              :style="{ backgroundColor: activeAiScenario === 'speech' ? '#faad14' : '#52c41a' }"
                            />
                          </div>
                        </div>

                        <!-- Bottom Live Status Banner inside Camera -->
                        <div class="absolute bottom-2 inset-x-2 px-3 py-1.5 rounded-lg bg-[#001529]/85 backdrop-blur-xs text-[11px] text-white flex items-center justify-between gap-2">
                          <span class="truncate">{{ activeScenarioData.cameraCaption }}</span>
                          <span class="num font-semibold shrink-0" :style="{ color: activeScenarioData.badgeHex }">
                            {{ activeScenarioData.severityText }}
                          </span>
                        </div>
                      </div>

                      <!-- Gliding AI Scenario Trigger Rail -->
                      <div class="flex flex-col gap-2 pt-1">
                        <div class="text-[11px] font-semibold text-[#64748b]">
                          Thử kích hoạt tình huống giám sát AI:
                        </div>
                        <div class="flex flex-wrap gap-1.5">
                          <button
                            v-for="sc in aiScenarios"
                            :key="sc.key"
                            type="button"
                            class="relative px-2.5 py-1.5 rounded-lg text-xs font-medium border cursor-pointer transition-colors duration-150 bg-transparent"
                            :class="activeAiScenario === sc.key
                              ? 'text-white border-[#001529]'
                              : 'text-[#334155] border-[#dce4ef] hover:border-[#1677ff] hover:text-[#1677ff] bg-white'"
                            @click="activeAiScenario = sc.key"
                          >
                            <motion.span
                              v-if="activeAiScenario === sc.key"
                              layout-id="ai-scenario-pill"
                              :transition="SPRING_SELECTION"
                              class="absolute inset-0 rounded-[7px] bg-[#001529]"
                            />
                            <span class="relative z-10">{{ sc.label }}</span>
                          </button>
                        </div>
                      </div>
                    </div>

                    <!-- Live Event Interpretation Box -->
                    <AnimatePresence mode="wait">
                      <motion.div
                        :key="activeAiScenario"
                        :initial="{ opacity: 0, y: 6 }"
                        :animate="{ opacity: 1, y: 0, transition: PANEL_ENTER_TRANSITION }"
                        :exit="{ opacity: 0, y: -4, transition: PANEL_EXIT_TRANSITION }"
                        class="rounded-xl border p-3.5 text-xs leading-relaxed"
                        :style="{
                          backgroundColor: activeScenarioData.boxBg,
                          borderColor: activeScenarioData.boxBorder
                        }"
                      >
                        <div class="font-semibold text-[#0f172a] flex items-center justify-between gap-2">
                          <span>{{ activeScenarioData.logTitle }}</span>
                          <span class="text-[11px] font-medium text-[#64748b]">{{ activeScenarioData.channel }}</span>
                        </div>
                        <p class="text-[#475569] mt-1 mb-0">
                          {{ activeScenarioData.logDetail }}
                        </p>
                      </motion.div>
                    </AnimatePresence>
                  </div>
                </motion.div>

                <!-- TAB 2: LIVE PROCTOR WALL + CRI HEATMAP -->
                <motion.div
                  v-else-if="activePreview === 'proctor'"
                  key="proctor"
                  :initial="{ opacity: 0, x: previewDirection * 12, filter: 'blur(4px)' }"
                  :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                  :exit="{ opacity: 0, x: previewDirection * -12, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                  class="p-6 sm:p-8 flex flex-col gap-6"
                >
                  <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-4 border-b border-[#f0f0f0]">
                    <div>
                      <div class="text-xs text-[#64748b]">Phòng giám sát thời gian thực · Tự động đồng bộ mỗi 4 giây</div>
                      <h3 class="text-base font-bold text-[#0f172a] mt-0.5 mb-0">Tường máy ảnh &amp; điều hành ca thi trực tiếp</h3>
                    </div>

                    <a-segmented
                      v-model:value="proctorDemoFilter"
                      :options="[
                        { value: 'all', label: 'Tất cả (3)' },
                        { value: 'flagged', label: 'Có cảnh báo (1)' }
                      ]"
                    />
                  </div>

                  <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <!-- Card 1: Male Student Authentic Webcam -->
                    <motion.div
                      v-if="proctorDemoFilter === 'all'"
                      layout
                      :transition="SPRING_SELECTION"
                      class="rounded-xl border border-[#e5e7eb] bg-[#fafafa] p-4 flex flex-col justify-between gap-3"
                    >
                      <div class="flex items-center justify-between gap-2">
                        <div>
                          <div class="text-sm font-semibold text-[#0f172a]">Thí sinh mẫu 01</div>
                          <div class="text-xs text-[#64748b] num">Tiến độ: 32 / 40 câu</div>
                        </div>
                        <a-tag color="success" class="!m-0">Ổn định</a-tag>
                      </div>
                      <div class="aspect-[4/3] rounded-lg overflow-hidden border border-[#e5e7eb] bg-[#0f172a]">
                        <img :src="studentWebcam" alt="Ảnh giám sát trực tiếp thí sinh 01" class="w-full h-full object-cover object-top block" />
                      </div>
                      <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                        <span class="text-[#475569] num">Còn lại: <strong>{{ 24 + demoExtraMinutes }} phút</strong></span>
                        <motion.div :while-press="{ scale: 0.95 }" :transition="SPRING_PRESS">
                          <a-button type="primary" size="small" @click="demoExtraMinutes += 10">
                            <template #icon><PlusOutlined /></template>
                            Gia hạn +10p
                          </a-button>
                        </motion.div>
                      </div>
                    </motion.div>

                    <!-- Card 2: Flagged Student + 12-Segment CRI Heatmap -->
                    <motion.div
                      layout
                      :transition="SPRING_SELECTION"
                      class="rounded-xl border border-[#ffe58f] bg-[#fffbe6]/55 p-4 flex flex-col justify-between gap-3"
                      :class="proctorDemoFilter === 'flagged' ? 'md:col-span-3 lg:col-span-2' : ''"
                    >
                      <div class="flex items-center justify-between gap-2">
                        <div>
                          <div class="text-sm font-semibold text-[#0f172a]">Thí sinh mẫu 02</div>
                          <div class="text-xs text-[#64748b] num">Tiến độ: 26 / 40 câu · Chỉ số rủi ro CRI: 25%</div>
                        </div>
                        <a-tag color="warning" class="!m-0">1 cảnh báo</a-tag>
                      </div>

                      <div class="rounded-lg border border-[#ffe58f] bg-white p-3.5 flex flex-col gap-2.5 text-xs">
                        <div class="flex items-center justify-between font-semibold text-[#0f172a]">
                          <span>Rời cửa sổ làm bài (chụp màn hình S3)</span>
                          <span class="num text-[#64748b]">08:18:10</span>
                        </div>

                        <div class="flex flex-col gap-1.5">
                          <span class="text-[11px] text-[#64748b]">Bản đồ nhiệt 12 phân đoạn ca thi:</span>
                          <div class="grid grid-cols-12 gap-1 h-2.5" aria-hidden="true">
                            <span
                              v-for="(lvl, i) in heatmapSegments"
                              :key="i"
                              class="rounded-xs"
                              :style="{
                                backgroundColor: lvl === 2 ? '#fa8c16' : (lvl === 1 ? '#ffd591' : '#e2e8f0')
                              }"
                            />
                          </div>
                        </div>
                      </div>

                      <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                        <span class="text-[#64748b]">
                          {{ demoWarningSent ? 'Đã gửi thông điệp nhắc nhở tới thí sinh' : 'Giám thị chủ động nhắc nhở tức thì' }}
                        </span>
                        <motion.div :while-press="{ scale: 0.95 }" :transition="SPRING_PRESS">
                          <a-button
                            size="small"
                            :type="demoWarningSent ? 'default' : 'primary'"
                            :ghost="!demoWarningSent"
                            @click="demoWarningSent = !demoWarningSent"
                          >
                            {{ demoWarningSent ? 'Đã gửi nhắc nhở' : 'Gửi nhắc nhở' }}
                          </a-button>
                        </motion.div>
                      </div>
                    </motion.div>

                    <!-- Card 3: Completely Distinct Female Student Webcam Room -->
                    <motion.div
                      v-if="proctorDemoFilter === 'all'"
                      layout
                      :transition="SPRING_SELECTION"
                      class="rounded-xl border border-[#e5e7eb] bg-[#fafafa] p-4 flex flex-col justify-between gap-3"
                    >
                      <div class="flex items-center justify-between gap-2">
                        <div>
                          <div class="text-sm font-semibold text-[#0f172a]">Thí sinh mẫu 03</div>
                          <div class="text-xs text-[#64748b] num">Tiến độ: 29 / 40 câu</div>
                        </div>
                        <a-tag color="blue" class="!m-0">Tự động lưu</a-tag>
                      </div>
                      <div class="aspect-[4/3] rounded-lg overflow-hidden border border-[#e5e7eb] bg-[#0f172a]">
                        <img :src="studentWebcamFemale" alt="Ảnh giám sát trực tiếp thí sinh 03 tại phòng riêng" class="w-full h-full object-cover object-top block" />
                      </div>
                      <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                        <span class="text-[#475569]">Phiên thi ổn định</span>
                        <a-badge status="processing" text="Đang làm bài" />
                      </div>
                    </motion.div>
                  </div>
                </motion.div>

                <!-- TAB 3: CTT PSYCHOMETRICS DASHBOARD -->
                <motion.div
                  v-else
                  key="ctt"
                  :initial="{ opacity: 0, x: previewDirection * 12, filter: 'blur(4px)' }"
                  :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                  :exit="{ opacity: 0, x: previewDirection * -12, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                  class="p-6 sm:p-8 flex flex-col gap-6"
                >
                  <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-2 pb-4 border-b border-[#f0f0f0]">
                    <div>
                      <div class="text-xs text-[#64748b]">Lý thuyết khảo thí cổ điển (Classical Test Theory · Kelley 27%)</div>
                      <h3 class="text-base font-bold text-[#0f172a] mt-0.5 mb-0">Phổ điểm chữ &amp; chẩn đoán chất lượng từng câu hỏi</h3>
                    </div>
                    <a-tag color="blue" class="!m-0 w-fit">Tính trên điểm thô gốc</a-tag>
                  </div>

                  <div class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-end">
                    <!-- Animated Spring Grade Bar Chart -->
                    <div class="lg:col-span-5 flex flex-col gap-3 min-w-0">
                      <div class="flex items-center justify-between text-xs">
                        <span class="font-semibold text-[#0f172a]">Phổ điểm minh họa (Thang 4 · A – F)</span>
                        <span class="text-[#1677ff] font-medium">Mức {{ selectedGradeBar.grade }} · {{ selectedGradeBar.desc }}</span>
                      </div>
                      <div class="h-44 pt-5 px-4 pb-3 rounded-xl border border-[#e5e7eb] bg-[#fafafa] flex items-end justify-between gap-3">
                        <button
                          v-for="(bar, idx) in scoreDistBars"
                          :key="bar.grade"
                          type="button"
                          class="flex-1 flex flex-col items-center gap-1.5 h-full justify-end bg-transparent border-0 p-0 cursor-pointer"
                          @click="selectedGradeKey = bar.grade"
                          @mouseenter="selectedGradeKey = bar.grade"
                        >
                          <span class="num text-[11px] font-semibold" :style="{ color: selectedGradeKey === bar.grade ? '#1677ff' : '#64748b' }">
                            {{ bar.ratio }}
                          </span>
                          <motion.div
                            :initial="{ scaleY: 0 }"
                            :animate="{ scaleY: 1 }"
                            :transition="{ ...SPRING_BAR, delay: idx * 0.055 }"
                            class="w-full max-w-[40px] rounded-t-md origin-bottom transition-colors duration-150"
                            :style="{
                              height: bar.height,
                              backgroundColor: selectedGradeKey === bar.grade ? '#1677ff' : '#cbd5e1'
                            }"
                          />
                          <span class="text-xs font-bold" :style="{ color: selectedGradeKey === bar.grade ? '#1677ff' : '#334155' }">
                            {{ bar.grade }}
                          </span>
                        </button>
                      </div>
                    </div>

                    <!-- CTT Psychometric Analysis Table -->
                    <div class="lg:col-span-7 min-w-0">
                      <a-table
                        :columns="cttColumns"
                        :data-source="cttRows"
                        :pagination="false"
                        size="small"
                        bordered
                        row-key="key"
                        :scroll="{ x: 520 }"
                      >
                        <template #bodyCell="{ column, record }">
                          <template v-if="column.key === 'p'">
                            <div class="flex items-center justify-end gap-2">
                              <div class="w-12 h-1.5 rounded-full bg-[#eef2f6] overflow-hidden hidden sm:block">
                                <div class="h-full rounded-full bg-[#1677ff]" :style="{ width: `${record.pPct}%` }" />
                              </div>
                              <span class="num text-[#334155] font-medium">{{ record.p }}</span>
                            </div>
                          </template>
                          <template v-else-if="column.key === 'd'">
                            <span
                              class="num font-bold"
                              :style="{
                                color: record.status === 'success' ? '#389e0d' : (record.status === 'error' ? '#cf1322' : '#0f172a')
                              }"
                            >
                              {{ record.d }}
                            </span>
                          </template>
                          <template v-else-if="column.key === 'recommendation'">
                            <a-tag
                              :color="record.status === 'success' ? 'success' : (record.status === 'error' ? 'error' : 'blue')"
                              class="!m-0"
                            >
                              {{ record.recommendation }}
                            </a-tag>
                          </template>
                        </template>
                      </a-table>
                    </div>
                  </div>
                </motion.div>
              </AnimatePresence>
            </motion.div>
          </div>
        </section>

        <!-- 4. ARCHITECTURAL BENTO GRID — AI & ASSESSMENT CORE (#tinh-nang) -->
        <section id="tinh-nang" class="bg-white border-b border-[#eef2f6] py-16 lg:py-24">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-10">
            <motion.div
              :initial="{ opacity: 0, y: 16 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="flex flex-col gap-2 max-w-2xl"
            >
              <span class="text-sm font-semibold text-[#1677ff]">Kiến trúc lõi EduGuard</span>
              <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                Công nghệ giám sát thông minh kết hợp quy chuẩn khảo thí
              </h2>
              <p class="text-sm sm:text-[15px] text-[#64748b] m-0">
                Mỗi phân hệ được tối ưu để giảm tối đa cảnh báo giả, bảo vệ quyền riêng tư thí sinh và cung cấp bằng chứng xác thực cho giám thị.
              </p>
            </motion.div>

            <!-- 12-Column Asymmetric Bento Grid with Staggered Spring Scroll Entrances -->
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-5">
              <!-- BENTO 1 (Wide Dark Navy Flagship Tile — 7 cols): 5-Layer Speech-Band VAD -->
              <motion.div
                :initial="{ opacity: 0, y: 20 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="SPRING_ENTRANCE"
                class="lg:col-span-7 rounded-2xl bg-[#001529] text-white p-6 sm:p-8 flex flex-col justify-between gap-6 border border-[#0b2a4a] overflow-hidden relative"
              >
                <div class="flex flex-col gap-3 max-w-xl relative z-10">
                  <div class="inline-flex items-center gap-2 w-fit px-2.5 py-1 rounded-md bg-[#1677ff]/20 border border-[#1677ff]/40 text-[#91caff] text-xs font-semibold">
                    <AudioOutlined />
                    <span>Xử lý tín hiệu thoại 5 tầng</span>
                  </div>
                  <h3 class="text-xl sm:text-2xl font-bold text-white m-0 leading-snug">
                    Phát hiện giọng nói Adaptive VAD (120–3400 Hz)
                  </h3>
                  <p class="text-sm text-slate-300 leading-relaxed m-0">
                    Khác với các hệ thống đo âm lượng thông thường hay báo nhầm khi gõ phím hay nhấp chuột, EduGuard phân tích năng lượng trong đúng dải tần giọng nói con người và lưu đoạn âm thanh vòng PCM để giảng viên kiểm chứng.
                  </p>
                </div>

                <!-- Animated Spring Spectrum Bars -->
                <div class="rounded-xl bg-white/6 border border-white/10 p-4 flex flex-col gap-3 relative z-10">
                  <div class="flex items-center justify-between text-[11px] text-slate-300 flex-wrap gap-2">
                    <span>Phổ tần số lọc nhiễu môi trường</span>
                    <span class="text-[#69b1ff] font-semibold num">Dải thoại: 120 – 3400 Hz · Độ trễ ~0,4s</span>
                  </div>
                  <div class="grid grid-cols-[repeat(16,minmax(0,1fr))] gap-1.5 items-end h-14" aria-hidden="true">
                    <motion.span
                      v-for="(bar, idx) in vadSpectrumBars"
                      :key="idx"
                      :initial="{ scaleY: 0 }"
                      :while-in-view="{ scaleY: 1 }"
                      :transition="{ ...SPRING_BAR, delay: idx * 0.025 }"
                      class="rounded-t-xs origin-bottom block"
                      :style="{
                        height: `${bar.h}%`,
                        backgroundColor: bar.inBand ? '#1677ff' : 'rgba(148, 163, 184, 0.35)'
                      }"
                    />
                  </div>
                  <div class="flex items-center justify-between text-[11px] text-slate-400 gap-2">
                    <span>Ồn nền (&lt;120Hz) · Đã lọc</span>
                    <span class="text-[#91caff]">Tiếng nói trao đổi · Ghi nhận</span>
                    <span>Phím/Chuột (&gt;3.4kHz) · Đã lọc</span>
                  </div>
                </div>
              </motion.div>

              <!-- BENTO 2 (5 cols): Biometric Face-API + MediaPipe Eye Gaze -->
              <motion.div
                :initial="{ opacity: 0, y: 20 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.08 }"
                class="lg:col-span-5 rounded-2xl border border-[#e5e7eb] bg-[#fafcff] p-6 sm:p-7 flex flex-col justify-between gap-5 hover:border-[#91caff] hover:shadow-sm transition-[border-color,box-shadow] duration-200"
              >
                <div class="flex flex-col gap-3">
                  <div
                    class="w-11 h-11 rounded-xl flex items-center justify-center text-xl shrink-0"
                    style="background-color: #e6f4ff; color: #1677ff"
                  >
                    <SafetyCertificateOutlined />
                  </div>
                  <h3 class="text-lg font-bold text-[#0f172a] m-0">
                    Xác thực khuôn mặt 128D &amp; theo dõi ánh nhìn
                  </h3>
                  <p class="text-sm text-[#475569] leading-relaxed m-0">
                    Đối chiếu liên tục đặc trưng khuôn mặt Face-API với ảnh thẻ gốc và theo dõi góc quay đầu/liếc mắt MediaPipe ngay trên máy thí sinh.
                  </p>
                </div>

                <div class="rounded-xl border border-[#e2e8f0] bg-white p-3.5 flex items-center gap-3.5">
                  <div class="w-16 h-16 rounded-xl overflow-hidden border border-[#dbe4ef] shrink-0 bg-[#0f172a]">
                    <img :src="studentWebcamFemale" alt="Đối chiếu ảnh thẻ sinh viên" class="w-full h-full object-cover object-top block" />
                  </div>
                  <div class="flex flex-col gap-1.5 min-w-0 flex-1 text-xs">
                    <div class="flex items-center justify-between">
                      <span class="font-semibold text-[#0f172a]">Đối chiếu ảnh thẻ</span>
                      <a-tag color="success" class="!m-0">Khớp</a-tag>
                    </div>
                    <div class="text-[#64748b] truncate">Vắng mặt · Nhiều người · Liếc mắt</div>
                  </div>
                </div>
              </motion.div>

              <!-- BENTO 3 (4 cols): Question Bank & Matrix Generator -->
              <motion.div
                :initial="{ opacity: 0, y: 20 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.06 }"
                class="lg:col-span-4 rounded-2xl border border-[#e5e7eb] bg-white p-6 flex flex-col justify-between gap-5 hover:border-[#91caff] hover:shadow-sm transition-[border-color,box-shadow] duration-200"
              >
                <div class="flex flex-col gap-3">
                  <div
                    class="w-11 h-11 rounded-xl flex items-center justify-center text-xl shrink-0"
                    style="background-color: #f6ffed; color: #389e0d"
                  >
                    <DatabaseOutlined />
                  </div>
                  <h3 class="text-base font-bold text-[#0f172a] m-0">
                    Ngân hàng câu hỏi &amp; sinh đề ma trận
                  </h3>
                  <p class="text-sm text-[#475569] leading-relaxed m-0">
                    Nhập nhanh từ tệp Excel hoặc Word, tổ chức theo môn học và tự rút đề ngẫu nhiên không trùng theo 3 mức độ.
                  </p>
                </div>

                <div class="flex flex-col gap-2 pt-3 border-t border-[#f0f0f0]">
                  <div class="flex items-center justify-between text-xs text-[#64748b]">
                    <span>Phân bổ ma trận mẫu</span>
                    <span class="font-semibold text-[#0f172a] num">40 / 40 / 20%</span>
                  </div>
                  <div class="h-2 w-full rounded-full overflow-hidden flex gap-0.5">
                    <span class="h-full bg-[#52c41a]" style="width: 40%" />
                    <span class="h-full bg-[#1677ff]" style="width: 40%" />
                    <span class="h-full bg-[#fa8c16]" style="width: 20%" />
                  </div>
                </div>
              </motion.div>

              <!-- BENTO 4 (4 cols): Transparent Review & A4 Incident Report -->
              <motion.div
                :initial="{ opacity: 0, y: 20 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.12 }"
                class="lg:col-span-4 rounded-2xl border border-[#e5e7eb] bg-white p-6 flex flex-col justify-between gap-5 hover:border-[#91caff] hover:shadow-sm transition-[border-color,box-shadow] duration-200"
              >
                <div class="flex flex-col gap-3">
                  <div
                    class="w-11 h-11 rounded-xl flex items-center justify-center text-xl shrink-0"
                    style="background-color: #fff1f0; color: #cf1322"
                  >
                    <FileProtectOutlined />
                  </div>
                  <h3 class="text-base font-bold text-[#0f172a] m-0">
                    Hậu kiểm dòng thời gian &amp; biên bản A4
                  </h3>
                  <p class="text-sm text-[#475569] leading-relaxed m-0">
                    Tách biệt cảnh báo mềm và vi phạm cứng theo chỉ số CRI; cho phép miễn trừ nhầm, trừ 0/25/50% và in biên bản chuẩn A4.
                  </p>
                </div>

                <div class="flex items-center justify-between gap-2 pt-3 border-t border-[#f0f0f0] text-xs">
                  <span class="text-[#64748b]">Mức kỷ luật quy chế:</span>
                  <div class="flex items-center gap-1.5">
                    <a-tag color="default" class="!m-0 num">0%</a-tag>
                    <a-tag color="warning" class="!m-0 num">-25%</a-tag>
                    <a-tag color="error" class="!m-0 num">-50%</a-tag>
                  </div>
                </div>
              </motion.div>

              <!-- BENTO 5 (4 cols): Kelley 27% Psychometrics -->
              <motion.div
                :initial="{ opacity: 0, y: 20 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.18 }"
                class="lg:col-span-4 rounded-2xl border border-[#e5e7eb] bg-white p-6 flex flex-col justify-between gap-5 hover:border-[#91caff] hover:shadow-sm transition-[border-color,box-shadow] duration-200"
              >
                <div class="flex flex-col gap-3">
                  <div
                    class="w-11 h-11 rounded-xl flex items-center justify-center text-xl shrink-0"
                    style="background-color: #f0f5ff; color: #2f54eb"
                  >
                    <BarChartOutlined />
                  </div>
                  <h3 class="text-base font-bold text-[#0f172a] m-0">
                    Đo lường chất lượng đề thi CTT
                  </h3>
                  <p class="text-sm text-[#475569] leading-relaxed m-0">
                    Tự động phân tích độ khó P, độ phân cách D theo nhóm 27% Kelley trên điểm thô gốc và nhận diện phương án nhiễu vô hiệu.
                  </p>
                </div>

                <div class="flex items-center justify-between gap-2 pt-3 border-t border-[#f0f0f0] text-xs">
                  <span class="text-[#64748b]">Ngưỡng câu hỏi tốt:</span>
                  <span class="font-semibold text-[#1677ff] num">0,40 ≤ P &lt; 0,85 · D ≥ 0,30</span>
                </div>
              </motion.div>
            </div>
          </div>
        </section>

        <!-- 5. INTERACTIVE 4-STEP OPERATIONAL FLOW (#quy-trinh) -->
        <section id="quy-trinh" class="bg-[#f6f8fb] border-b border-[#eef2f6] py-16 lg:py-24">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-10">
            <motion.div
              :initial="{ opacity: 0, y: 16 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="flex flex-col gap-2 max-w-2xl"
            >
              <span class="text-sm font-semibold text-[#1677ff]">Quy trình khép kín</span>
              <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                Bốn bước vận hành tinh gọn cho mỗi học phần
              </h2>
            </motion.div>

            <div class="grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-10 items-start">
              <!-- Left Interactive Step Selector with Gliding Active Bar (6 cols) -->
              <div class="lg:col-span-6 flex flex-col gap-3 min-w-0">
                <motion.button
                  v-for="(step, idx) in workflowSteps"
                  :key="step.title"
                  type="button"
                  :while-press="{ scale: 0.99 }"
                  :transition="SPRING_CHOICE"
                  class="relative w-full text-left rounded-2xl border p-5 cursor-pointer transition-[border-color,background-color,box-shadow] duration-200 flex items-start gap-4 overflow-hidden focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                  :class="activeWorkflowIndex === idx
                    ? 'bg-white border-[#1677ff] shadow-sm'
                    : 'bg-white/75 border-[#e5e7eb] hover:bg-white hover:border-[#bae0ff]'"
                  @click="activeWorkflowIndex = idx"
                >
                  <motion.span
                    v-if="activeWorkflowIndex === idx"
                    layout-id="workflow-active-bar"
                    :transition="SPRING_SELECTION"
                    class="absolute left-0 top-3 bottom-3 w-1 rounded-r-full bg-[#1677ff]"
                  />
                  <div
                    class="w-10 h-10 rounded-xl flex items-center justify-center font-bold text-sm shrink-0 num transition-colors duration-200"
                    :style="activeWorkflowIndex === idx
                      ? { backgroundColor: '#1677ff', color: '#ffffff' }
                      : { backgroundColor: '#e6f4ff', color: '#1677ff' }"
                  >
                    0{{ idx + 1 }}
                  </div>
                  <div class="min-w-0">
                    <div class="text-[15px] font-bold text-[#0f172a]">{{ step.title }}</div>
                    <p class="text-sm text-[#475569] leading-relaxed mt-1 mb-0">
                      {{ step.description }}
                    </p>
                  </div>
                </motion.button>
              </div>

              <!-- Right Dynamic Documentary Photo & Deliverables Panel (6 cols) -->
              <div class="lg:col-span-6 min-w-0 lg:sticky lg:top-24">
                <div class="rounded-2xl border border-[#dce4ef] bg-white overflow-hidden shadow-sm">
                  <AnimatePresence mode="wait">
                    <motion.div
                      :key="activeWorkflowIndex"
                      :initial="{ opacity: 0, y: 8, filter: 'blur(4px)' }"
                      :animate="{ opacity: 1, y: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                      :exit="{ opacity: 0, y: -6, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                    >
                      <div class="relative aspect-[16/10] bg-[#001529] overflow-hidden">
                        <motion.img
                          :src="activeWorkflowStep.image"
                          :alt="activeWorkflowStep.title"
                          :initial="{ scale: 1.04 }"
                          :animate="{ scale: 1 }"
                          :transition="{ duration: 0.45, ease: EASE_OUT }"
                          class="w-full h-full object-cover object-center block"
                        />
                        <div
                          aria-hidden="true"
                          class="absolute inset-0 bg-gradient-to-t from-[#001529]/78 via-[#001529]/15 to-transparent pointer-events-none"
                        />
                        <div class="absolute bottom-4 left-4 right-4 text-white flex items-end justify-between gap-3">
                          <div>
                            <span class="text-xs font-semibold text-[#91caff]">Bước 0{{ activeWorkflowIndex + 1 }} / 04</span>
                            <div class="text-base font-bold text-white mt-0.5">{{ activeWorkflowStep.visualTitle }}</div>
                          </div>
                          <a-tag color="blue" class="!m-0 shrink-0">{{ activeWorkflowStep.badge }}</a-tag>
                        </div>
                      </div>

                      <div class="p-5 sm:p-6 flex flex-col gap-3">
                        <div class="text-xs font-semibold text-[#64748b]">Kết quả đầu ra của bước này:</div>
                        <div class="flex flex-col gap-2.5">
                          <div
                            v-for="item in activeWorkflowStep.deliverables"
                            :key="item"
                            class="flex items-center gap-2.5 text-sm text-[#1e293b]"
                          >
                            <CheckCircleFilled style="color: #52c41a" class="shrink-0" />
                            <span>{{ item }}</span>
                          </div>
                        </div>
                      </div>
                    </motion.div>
                  </AnimatePresence>
                </div>
              </div>
            </div>
          </div>
        </section>

        <!-- 6. 3-ROLE INSTITUTIONAL WORKSPACE (#phan-quyen) -->
        <section id="phan-quyen" class="bg-white border-b border-[#eef2f6] py-16 lg:py-24">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-8">
            <motion.div
              :initial="{ opacity: 0, y: 16 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="flex flex-col md:flex-row md:items-end justify-between gap-4"
            >
              <div class="flex flex-col gap-2 max-w-2xl">
                <span class="text-sm font-semibold text-[#1677ff]">Phân quyền RBAC chặt chẽ</span>
                <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                  Phân tách rõ vai trò quản trị, giảng dạy và dự thi
                </h2>
                <p class="text-sm sm:text-[15px] text-[#64748b] m-0">
                  Xác thực JWT hai lớp, kiểm soát quyền sở hữu theo lớp học phần và bảo vệ mật khẩu mạnh toàn hệ thống.
                </p>
              </div>

              <!-- Gliding Spring Role Switcher -->
              <div class="inline-flex items-center p-1 rounded-xl bg-[#eef2f7] border border-[#dce4ef] self-start shrink-0">
                <button
                  v-for="opt in roleSegmentedOptions"
                  :key="opt.value"
                  type="button"
                  class="relative px-4 py-2 rounded-lg text-xs sm:text-sm font-semibold cursor-pointer bg-transparent border-0 transition-colors duration-150 whitespace-nowrap focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                  :class="activeRole === opt.value ? 'text-[#1677ff]' : 'text-[#475569] hover:text-[#0f172a]'"
                  @click="switchRole(opt.value)"
                >
                  <motion.span
                    v-if="activeRole === opt.value"
                    layout-id="rbac-role-pill"
                    :transition="SPRING_SELECTION"
                    class="absolute inset-0 rounded-lg bg-white shadow-xs"
                  />
                  <span class="relative z-10">{{ opt.label }}</span>
                </button>
              </div>
            </motion.div>

            <motion.div
              :initial="{ opacity: 0, y: 18 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="{ ...SPRING_ENTRANCE, delay: 0.06 }"
              class="rounded-2xl border border-[#dce4ef] bg-white overflow-hidden shadow-xs"
            >
              <AnimatePresence mode="wait">
                <motion.div
                  :key="activeRole"
                  :initial="{ opacity: 0, x: roleDirection * 12, filter: 'blur(4px)' }"
                  :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                  :exit="{ opacity: 0, x: roleDirection * -12, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                  class="grid grid-cols-1 lg:grid-cols-12"
                >
                  <div class="lg:col-span-5 p-6 sm:p-8 flex flex-col gap-5 lg:border-r border-[#eef2f6] min-w-0">
                    <div class="flex flex-col gap-1.5">
                      <a-tag :color="currentRoleData.tagColor" class="!m-0 w-fit">
                        {{ currentRoleData.badge }}
                      </a-tag>
                      <h3 class="text-lg font-bold text-[#0f172a] mt-1 mb-0">
                        {{ currentRoleData.heading }}
                      </h3>
                      <p class="text-sm text-[#475569] leading-relaxed m-0">
                        {{ currentRoleData.summary }}
                      </p>
                    </div>

                    <ul class="list-none p-0 m-0 flex flex-col gap-3 border-t border-[#f0f0f0] pt-4">
                      <li
                        v-for="(point, pIdx) in currentRoleData.points"
                        :key="pIdx"
                        class="flex items-start gap-2.5 text-sm text-[#334155]"
                      >
                        <CheckCircleFilled class="mt-1 shrink-0" style="color: #1677ff" />
                        <span>{{ point }}</span>
                      </li>
                    </ul>
                  </div>

                  <div class="lg:col-span-7 p-6 sm:p-8 bg-[#fafbfd] flex flex-col justify-between gap-4 border-t lg:border-t-0 border-[#eef2f6] min-w-0">
                    <div class="flex flex-wrap items-center justify-between gap-2">
                      <span class="text-sm font-semibold text-[#0f172a]">{{ currentRoleData.tableTitle }}</span>
                      <span class="text-xs text-[#64748b]">{{ currentRoleData.scopeLabel }}</span>
                    </div>

                    <a-table
                      :columns="roleTableColumns"
                      :data-source="currentRoleData.rows"
                      :pagination="false"
                      size="small"
                      bordered
                      row-key="key"
                    >
                      <template #bodyCell="{ column, record }">
                        <template v-if="column.key === 'status'">
                          <a-tag :color="record.tagColor" class="!m-0">
                            {{ record.status }}
                          </a-tag>
                        </template>
                      </template>
                    </a-table>

                    <div class="flex flex-wrap items-center justify-between gap-2 text-xs text-[#64748b] pt-1">
                      <span>{{ currentRoleData.footerNote }}</span>
                      <router-link
                        :to="auth.token ? dashboardRoute : '/register'"
                        class="font-semibold text-[#1677ff] hover:underline"
                      >
                        {{ auth.token ? 'Mở không gian làm việc' : 'Đăng ký trải nghiệm' }}
                      </router-link>
                    </div>
                  </div>
                </motion.div>
              </AnimatePresence>
            </motion.div>
          </div>
        </section>

        <!-- 7. REGULATIONS, CTT THRESHOLDS & FAQ (#quy-che) -->
        <section id="quy-che" class="bg-[#f6f8fb] border-b border-[#eef2f6] py-16 lg:py-24">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8">
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 items-start">
              <!-- Left CTT Standards (5 cols) -->
              <motion.div
                :initial="{ opacity: 0, y: 18 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="SPRING_ENTRANCE"
                class="lg:col-span-5 flex flex-col gap-5 min-w-0"
              >
                <div class="flex flex-col gap-2">
                  <span class="text-sm font-semibold text-[#1677ff]">Quy chế &amp; chuẩn khảo thí</span>
                  <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                    Minh bạch tiêu chuẩn đánh giá và quyền riêng tư
                  </h2>
                  <p class="text-sm text-[#64748b] leading-relaxed m-0">
                    Thí sinh xác nhận đồng thuận trước khi bật máy ảnh/micro. Hệ thống chỉ ghi bằng chứng khi phát sinh bất thường và tự động tính chỉ số CTT sau ca thi.
                  </p>
                </div>

                <div class="flex flex-col gap-3">
                  <div class="rounded-xl border border-[#e5e7eb] bg-white px-4 py-3.5 flex items-center justify-between gap-3">
                    <div>
                      <div class="text-xs text-[#64748b]">Độ khó đạt chuẩn (chỉ số P)</div>
                      <div class="text-base font-bold text-[#1677ff] num mt-0.5">0,40 ≤ P &lt; 0,85</div>
                    </div>
                    <a-tag color="blue" class="!m-0">Chuẩn đại học</a-tag>
                  </div>

                  <div class="rounded-xl border border-[#e5e7eb] bg-white px-4 py-3.5 flex items-center justify-between gap-3">
                    <div>
                      <div class="text-xs text-[#64748b]">Độ phân cách tốt (chỉ số D)</div>
                      <div class="text-base font-bold num mt-0.5" style="color: #389e0d">D ≥ 0,30</div>
                    </div>
                    <a-tag color="success" class="!m-0">Phân hóa tốt</a-tag>
                  </div>

                  <div class="rounded-xl border border-[#e5e7eb] bg-white px-4 py-3.5 flex items-center justify-between gap-3">
                    <div>
                      <div class="text-xs text-[#64748b]">Cảnh báo câu hỏi đảo chiều</div>
                      <div class="text-base font-bold num mt-0.5" style="color: #cf1322">D &lt; 0</div>
                    </div>
                    <a-tag color="error" class="!m-0">Cần rà soát đề</a-tag>
                  </div>
                </div>
              </motion.div>

              <!-- Right FAQ Accordion (7 cols) -->
              <motion.div
                :initial="{ opacity: 0, y: 18 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.08 }"
                class="lg:col-span-7 min-w-0"
              >
                <div class="rounded-2xl border border-[#dce4ef] bg-white p-4 sm:p-6 shadow-xs">
                  <h3 class="text-base font-bold text-[#0f172a] px-2 mb-3 mt-0">Câu hỏi thường gặp</h3>
                  <a-collapse v-model:activeKey="openFaqKey" accordion ghost>
                    <a-collapse-panel
                      v-for="(item, idx) in faqItems"
                      :key="String(idx)"
                      :header="item.q"
                      class="landing-faq-panel"
                    >
                      <p class="text-sm text-[#475569] leading-relaxed m-0">
                        {{ item.a }}
                      </p>
                    </a-collapse-panel>
                  </a-collapse>
                </div>
              </motion.div>
            </div>
          </div>
        </section>

        <!-- 8. CLOSING ARCHITECTURAL CTA BANNER -->
        <section class="bg-white py-16 lg:py-22">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8">
            <motion.div
              :initial="{ opacity: 0, y: 20 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="relative overflow-hidden rounded-2xl bg-[#001529] text-white px-6 sm:px-10 lg:px-14 py-12 sm:py-14 border border-[#0b2a4a]"
            >
              <img
                :src="campusBg"
                alt=""
                aria-hidden="true"
                class="absolute inset-0 w-full h-full object-cover object-center opacity-25 select-none pointer-events-none"
              />
              <div
                aria-hidden="true"
                class="absolute inset-0 bg-gradient-to-r from-[#001529]/95 via-[#001529]/82 to-[#001529]/62 pointer-events-none"
              />

              <div class="relative z-10 flex flex-col lg:flex-row lg:items-center justify-between gap-6">
                <div class="flex flex-col gap-2.5 max-w-xl">
                  <h2 class="text-2xl sm:text-3xl font-bold text-white tracking-[-0.02em] m-0">
                    Sẵn sàng tổ chức kỳ thi trực tuyến trên EduGuard?
                  </h2>
                  <p class="text-sm sm:text-base text-slate-200/90 leading-relaxed m-0">
                    Khởi tạo tài khoản trong vài giây, tạo lớp học phần và trải nghiệm đầy đủ quy trình giám sát AI ngay trên trình duyệt.
                  </p>
                </div>

                <div class="flex flex-wrap items-center gap-3 shrink-0">
                  <motion.div :while-press="{ scale: 0.97 }" :transition="SPRING_PRESS">
                    <a-button
                      type="primary"
                      size="large"
                      class="!h-11 !px-6 !font-semibold !rounded-xl"
                      @click="router.push(auth.token ? dashboardRoute : '/register')"
                    >
                      {{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
                      <template #icon><ArrowRightOutlined /></template>
                    </a-button>
                  </motion.div>

                  <motion.div v-if="!auth.token" :while-press="{ scale: 0.97 }" :transition="SPRING_PRESS">
                    <a-button
                      ghost
                      size="large"
                      class="!h-11 !px-5 !rounded-xl !text-white !border-white/35 hover:!border-white hover:!text-white"
                      @click="router.push('/login')"
                    >
                      Đăng nhập
                    </a-button>
                  </motion.div>
                </div>
              </div>
            </motion.div>
          </div>
        </section>
      </main>

      <!-- 9. ENTERPRISE MULTI-COLUMN FOOTER -->
      <footer class="bg-[#fafafa] border-t border-[#eef2f6]">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-12">
          <div class="grid grid-cols-1 md:grid-cols-12 gap-8 pb-8 border-b border-[#eef2f6]">
            <div class="md:col-span-5 flex flex-col gap-3">
              <div class="flex items-center gap-2.5">
                <BrandMark :size="28" class="shrink-0" />
                <span class="font-bold text-base text-[#0f172a]">EduGuard</span>
              </div>
              <p class="text-xs text-[#64748b] leading-relaxed max-w-sm m-0">
                Hệ thống thi trực tuyến tích hợp giám sát và phát hiện hành vi gian lận tự động, hỗ trợ đánh giá chất lượng đề thi chuẩn đại học.
              </p>
            </div>

            <div class="md:col-span-3 flex flex-col gap-2.5 text-xs">
              <div class="font-semibold text-[#0f172a] text-sm">Khám phá</div>
              <a href="#mo-phong" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit" @click.prevent="scrollToSection('#mo-phong')">Mô phỏng phòng thi</a>
              <a href="#tinh-nang" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit" @click.prevent="scrollToSection('#tinh-nang')">Kiến trúc AI lõi</a>
              <a href="#quy-trinh" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit" @click.prevent="scrollToSection('#quy-trinh')">Quy trình 4 bước</a>
            </div>

            <div class="md:col-span-2 flex flex-col gap-2.5 text-xs">
              <div class="font-semibold text-[#0f172a] text-sm">Quy chuẩn</div>
              <a href="#phan-quyen" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit" @click.prevent="scrollToSection('#phan-quyen')">Phân quyền RBAC</a>
              <a href="#quy-che" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit" @click.prevent="scrollToSection('#quy-che')">Chuẩn CTT Kelley</a>
              <a href="#quy-che" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit" @click.prevent="scrollToSection('#quy-che')">Câu hỏi thường gặp</a>
            </div>

            <div class="md:col-span-2 flex flex-col gap-2.5 text-xs">
              <div class="font-semibold text-[#0f172a] text-sm">Tài khoản</div>
              <router-link to="/login" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit">Đăng nhập</router-link>
              <router-link to="/register" class="text-[#475569] hover:text-[#1677ff] transition-colors w-fit">Tạo tài khoản</router-link>
            </div>
          </div>

          <div class="pt-6 flex flex-col sm:flex-row items-center justify-between gap-2 text-xs text-[#64748b]">
            <span>© 2026 EduGuard · Hệ thống Khảo thí &amp; Giám sát trực tuyến.</span>
            <span>Vận hành thuần trình duyệt · Bảo mật phân quyền JWT</span>
          </div>
        </div>
      </footer>
    </div>
  </MotionConfig>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { motion, AnimatePresence, MotionConfig } from 'motion-v'
import {
  MenuOutlined,
  ArrowRightOutlined,
  PlayCircleOutlined,
  SafetyCertificateOutlined,
  EyeOutlined,
  AudioOutlined,
  DatabaseOutlined,
  FileProtectOutlined,
  BarChartOutlined,
  CheckCircleOutlined,
  CheckCircleFilled,
  ClockCircleOutlined,
  PlusOutlined,
  LockOutlined,
  LaptopOutlined,
  VideoCameraOutlined
} from '@ant-design/icons-vue'
import { useAuthStore } from '../stores/auth'
import BrandMark from '../components/BrandMark.vue'
import {
  EASE_OUT,
  SPRING_PRESS,
  SPRING_CHOICE,
  SPRING_SELECTION,
  SPRING_POP,
  SPRING_ENTRANCE,
  SPRING_BAR,
  PANEL_ENTER_TRANSITION,
  PANEL_EXIT_TRANSITION,
  IN_VIEW_ONCE
} from '../utils/motionTokens'
import heroExamHall from '../assets/hero-exam-hall.webp'
import studentWebcam from '../assets/student-webcam.webp'
import studentWebcamFemale from '../assets/student-webcam-female.webp'
import teacherAnalytics from '../assets/teacher-analytics.webp'
import campusBg from '../assets/campus-bg.webp'

const auth = useAuthStore()
const router = useRouter()

const dashboardRoute = computed(() =>
  auth.role === 'Teacher' || auth.role === 'Admin' ? '/teacher' : '/student'
)

const isMobileDrawerOpen = ref(false)
const isScrolled = ref(false)
const activeSection = ref<string>('mo-phong')

const navLinks = [
  { id: 'mo-phong', label: 'Mô phỏng' },
  { id: 'tinh-nang', label: 'Công nghệ AI' },
  { id: 'quy-trinh', label: 'Quy trình' },
  { id: 'phan-quyen', label: 'Phân quyền' },
  { id: 'quy-che', label: 'Quy chế & CTT' }
]

const engineeringSpecs = [
  { label: 'Face-API.js 128D', icon: SafetyCertificateOutlined, color: '#1677ff' },
  { label: 'MediaPipe Eye Gaze', icon: EyeOutlined, color: '#08979c' },
  { label: 'Adaptive VAD 120–3400 Hz', icon: AudioOutlined, color: '#d46b08' },
  { label: 'Sinh đề ma trận 3 mức độ', icon: DatabaseOutlined, color: '#389e0d' },
  { label: 'Phân tích CTT Kelley 27%', icon: BarChartOutlined, color: '#2f54eb' },
  { label: 'Biên bản A4 & JWT RBAC', icon: FileProtectOutlined, color: '#cf1322' }
]

// Subtle pointer depth parallax on Hero right stage (desktop fine pointer only)
const heroParallax = reactive({ x: 0, y: 0 })

const onHeroMouseMove = (e: MouseEvent) => {
  const el = e.currentTarget as HTMLElement | null
  if (!el) return
  const rect = el.getBoundingClientRect()
  const normX = ((e.clientX - rect.left) / rect.width - 0.5) * 2
  const normY = ((e.clientY - rect.top) / rect.height - 0.5) * 2
  heroParallax.x = Math.round(normX * 6 * 10) / 10
  heroParallax.y = Math.round(normY * 5 * 10) / 10
}

const onHeroMouseLeave = () => {
  heroParallax.x = 0
  heroParallax.y = 0
}

const scrollToTop = () => {
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

const scrollToSection = (selector: string) => {
  const target = document.querySelector(selector)
  if (!target) return
  const headerOffset = 72
  const top = target.getBoundingClientRect().top + window.scrollY - headerOffset
  window.scrollTo({ top: Math.max(0, top), behavior: 'smooth' })
}

const updateScrollSpy = () => {
  const y = window.scrollY || 0
  isScrolled.value = y > 10

  const probe = y + 180
  for (let i = navLinks.length - 1; i >= 0; i--) {
    const item = navLinks[i]
    const el = document.getElementById(item.id)
    if (el && el.offsetTop <= probe) {
      activeSection.value = item.id
      return
    }
  }
  activeSection.value = navLinks[0].id
}

// =========================================================================
// INTERACTIVE STUDIO SHOWCASE
// =========================================================================
type PreviewTab = 'exam' | 'proctor' | 'ctt'
const previewTabs: { value: PreviewTab; label: string; icon: any }[] = [
  { value: 'exam', label: 'Phòng thi & AI', icon: LaptopOutlined },
  { value: 'proctor', label: 'Giám sát trực tiếp', icon: VideoCameraOutlined },
  { value: 'ctt', label: 'Phân tích CTT', icon: BarChartOutlined }
]

const activePreview = ref<PreviewTab>('exam')
const previewDirection = ref(1)

const switchPreviewTab = (next: PreviewTab) => {
  const curIdx = previewTabs.findIndex(t => t.value === activePreview.value)
  const nextIdx = previewTabs.findIndex(t => t.value === next)
  previewDirection.value = nextIdx >= curIdx ? 1 : -1
  activePreview.value = next
}

const activeStudioTitle = computed(() => {
  if (activePreview.value === 'exam') return 'EduGuard Exam Room · Trải nghiệm thí sinh & mô phỏng cảm biến AI'
  if (activePreview.value === 'proctor') return 'EduGuard Proctor Wall · Phòng giám sát trực tiếp theo thời gian thực'
  return 'EduGuard Assessment Analytics · Báo cáo phổ điểm & chỉ số sư phạm CTT'
})

// Playable 3-Question Mini Exam with directional slide
const sampleQuestions = [
  {
    id: 1,
    prompt: 'Trong bộ nhớ đệm (Cache) của bộ xử lý, kỹ thuật ánh xạ nào cho phép một khối từ bộ nhớ chính nạp vào bất kỳ dòng nào thuộc một tập hợp dòng xác định?',
    options: [
      { key: 'A', text: 'Ánh xạ trực tiếp (Direct Mapping)' },
      { key: 'B', text: 'Ánh xạ liên kết hoàn toàn' },
      { key: 'C', text: 'Ánh xạ liên kết tập hợp (Set-Associative)' },
      { key: 'D', text: 'Ánh xạ phân trang bộ nhớ ảo' }
    ]
  },
  {
    id: 2,
    prompt: 'Trong mô hình OSI 7 tầng, giao thức TCP và UDP hoạt động chủ yếu ở tầng chức năng nào?',
    options: [
      { key: 'A', text: 'Tầng Mạng (Network Layer)' },
      { key: 'B', text: 'Tầng Giao vận (Transport Layer)' },
      { key: 'C', text: 'Tầng Phiên (Session Layer)' },
      { key: 'D', text: 'Tầng Liên kết dữ liệu (Data Link)' }
    ]
  },
  {
    id: 3,
    prompt: 'Trong phân tích câu hỏi trắc nghiệm theo lý thuyết khảo thí cổ điển (CTT), chỉ số phân cách D âm (D < 0) biểu thị điều gì?',
    options: [
      { key: 'A', text: 'Câu hỏi có độ phân hóa xuất sắc' },
      { key: 'B', text: 'Mọi thí sinh đều trả lời đúng' },
      { key: 'C', text: 'Nhóm điểm thấp làm đúng nhiều hơn nhóm điểm cao' },
      { key: 'D', text: 'Đề thi thiếu thời gian làm bài' }
    ]
  }
]

const activeQuestionIndex = ref(0)
const questionDirection = ref(1)
const demoAnswers = reactive<Record<number, string>>({ 1: 'C' })

const goToQuestion = (idx: number) => {
  if (idx < 0 || idx >= sampleQuestions.length || idx === activeQuestionIndex.value) return
  questionDirection.value = idx > activeQuestionIndex.value ? 1 : -1
  activeQuestionIndex.value = idx
}

const currentSampleQuestion = computed(() => sampleQuestions[activeQuestionIndex.value])
const currentSelectedAnswer = computed(() => demoAnswers[currentSampleQuestion.value.id] || '')
const answeredDemoCount = computed(() => Object.keys(demoAnswers).length)

const selectDemoAnswer = (optKey: string) => {
  demoAnswers[currentSampleQuestion.value.id] = optKey
}

// Interactive AI Scenario Simulator
type AiScenarioKey = 'normal' | 'gaze' | 'speech' | 'tab'
const activeAiScenario = ref<AiScenarioKey>('normal')

const aiScenarios: { key: AiScenarioKey; label: string }[] = [
  { key: 'normal', label: 'Bình thường' },
  { key: 'gaze', label: 'Liếc mắt / quay đầu' },
  { key: 'speech', label: 'Phát hiện tiếng nói' },
  { key: 'tab', label: 'Chuyển thẻ trình duyệt' }
]

const aiScenarioMap: Record<
  AiScenarioKey,
  {
    statusLabel: string
    tagColor: string
    borderColor: string
    badgeHex: string
    severityText: string
    cameraCaption: string
    waveBars: number[]
    logTitle: string
    channel: string
    logDetail: string
    boxBg: string
    boxBorder: string
  }
> = {
  normal: {
    statusLabel: 'Tất cả ổn định',
    tagColor: 'success',
    borderColor: '#52c41a',
    badgeHex: '#95de64',
    severityText: 'Hợp lệ',
    cameraCaption: 'Face-API 128D · 1 khuôn mặt chính chủ',
    waveBars: [4, 5, 4, 6, 4, 5, 4],
    logTitle: 'Phiên thi tuân thủ quy chế',
    channel: '3 kênh hoạt động',
    logDetail: 'Khuôn mặt ổn định trước màn hình, tiếng gõ phím/chuột được bộ lọc 120–3400 Hz bỏ qua hoàn toàn.',
    boxBg: '#f6ffed',
    boxBorder: '#b7eb8f'
  },
  gaze: {
    statusLabel: 'Lưu ý mềm',
    tagColor: 'warning',
    borderColor: '#faad14',
    badgeHex: '#ffd666',
    severityText: 'Cảnh báo mềm',
    cameraCaption: 'MediaPipe · Phát hiện quay đầu khỏi màn hình',
    waveBars: [4, 5, 4, 5, 4, 4, 5],
    logTitle: 'Ghi nhận lưu ý hướng nhìn (Soft Warning)',
    channel: 'Kênh Ánh nhìn',
    logDetail: 'Chỉ hiển thị nhắc nhở nhẹ trên màn hình thí sinh và ghi dấu trên dòng thời gian để giám thị hậu kiểm, không tự động hủy bài.',
    boxBg: '#fffbe6',
    boxBorder: '#ffe58f'
  },
  speech: {
    statusLabel: 'Phát hiện giọng nói',
    tagColor: 'warning',
    borderColor: '#fa8c16',
    badgeHex: '#ffc069',
    severityText: 'Đã ghi âm vòng',
    cameraCaption: 'Adaptive VAD · Phát hiện năng lượng dải 120–3400 Hz',
    waveBars: [8, 14, 12, 16, 13, 10, 15],
    logTitle: 'Lưu đoạn âm thanh bằng chứng PCM (.wav)',
    channel: 'Kênh Âm thanh VAD',
    logDetail: 'Kích hoạt trong ~0,4 giây khi phát hiện tiếng nói trao đổi kéo dài, trích xuất đoạn đệm âm thanh vòng gửi về hồ sơ hậu kiểm.',
    boxBg: '#fff7e6',
    boxBorder: '#ffd591'
  },
  tab: {
    statusLabel: 'Vi phạm nghiêm trọng',
    tagColor: 'error',
    borderColor: '#ff4d4f',
    badgeHex: '#ff7875',
    severityText: 'Vi phạm cứng',
    cameraCaption: 'Browser Guard · Thí sinh vừa rời cửa sổ làm bài',
    waveBars: [4, 5, 4, 5, 4, 5, 4],
    logTitle: 'Chụp ảnh bằng chứng & cập nhật chỉ số CRI',
    channel: 'Kênh Màn hình',
    logDetail: 'Lập tức ghi nhận sự vụ mức nghiêm trọng, đồng bộ cảnh báo lên Tường máy ảnh giám thị trong vòng 4 giây.',
    boxBg: '#fff2f0',
    boxBorder: '#ffccc7'
  }
}

const activeScenarioData = computed(() => aiScenarioMap[activeAiScenario.value])

// Proctor Demo State
const proctorDemoFilter = ref<'all' | 'flagged'>('all')
const demoExtraMinutes = ref(0)
const demoWarningSent = ref(false)
const heatmapSegments = [0, 0, 1, 0, 2, 0, 0, 0, 1, 0, 0, 0]

// Live Countdown
const secondsLeft = ref(24 * 60 + 18)
let countdownTimer: ReturnType<typeof setInterval> | null = null

const formattedTimeLeft = computed(() => {
  const m = Math.floor(secondsLeft.value / 60)
  const s = secondsLeft.value % 60
  return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`
})

onMounted(() => {
  window.addEventListener('scroll', updateScrollSpy, { passive: true })
  updateScrollSpy()
  countdownTimer = setInterval(() => {
    secondsLeft.value = secondsLeft.value > 60 ? secondsLeft.value - 1 : 24 * 60 + 18
  }, 1000)
})

onUnmounted(() => {
  window.removeEventListener('scroll', updateScrollSpy)
  if (countdownTimer) clearInterval(countdownTimer)
})

// CTT Chart & Table
const selectedGradeKey = ref('B')
const scoreDistBars = [
  { grade: 'F', ratio: '10%', height: '22%', desc: 'Dưới 4,0 · Cần cải thiện' },
  { grade: 'D', ratio: '14%', height: '34%', desc: '4,0 – 5,4 · Trung bình yếu' },
  { grade: 'C', ratio: '24%', height: '58%', desc: '5,5 – 6,9 · Trung bình' },
  { grade: 'B', ratio: '34%', height: '84%', desc: '7,0 – 8,4 · Khá (Đỉnh phổ)' },
  { grade: 'A', ratio: '18%', height: '46%', desc: '8,5 – 10 · Giỏi / Xuất sắc' }
]
const selectedGradeBar = computed(
  () => scoreDistBars.find(b => b.grade === selectedGradeKey.value) || scoreDistBars[3]
)

const cttColumns = [
  { title: 'Câu hỏi mẫu', dataIndex: 'question', key: 'question' },
  { title: 'Độ khó (P)', dataIndex: 'p', key: 'p', align: 'right' as const, width: 120 },
  { title: 'Phân cách (D)', dataIndex: 'd', key: 'd', align: 'right' as const, width: 110 },
  { title: 'Đánh giá sư phạm', dataIndex: 'recommendation', key: 'recommendation', align: 'left' as const, width: 185 }
]

const cttRows = [
  {
    key: '1',
    question: 'Câu 08 · Ánh xạ bộ nhớ đệm',
    p: '0,64',
    pPct: 64,
    d: '0,48',
    recommendation: 'Xuất sắc · Phân hóa cao',
    status: 'success'
  },
  {
    key: '2',
    question: 'Câu 14 · Đường ống lệnh CPU',
    p: '0,52',
    pPct: 52,
    d: '0,35',
    recommendation: 'Đạt chuẩn đại học',
    status: 'default'
  },
  {
    key: '3',
    question: 'Câu 29 · Bù hai nhị phân',
    p: '0,22',
    pPct: 22,
    d: '-0,12',
    recommendation: 'Đảo chiều · Cần kiểm tra',
    status: 'error'
  }
]

// VAD Spectrum Visual Bars
const vadSpectrumBars = [
  { h: 24, inBand: false },
  { h: 20, inBand: false },
  { h: 32, inBand: false },
  { h: 54, inBand: true },
  { h: 78, inBand: true },
  { h: 92, inBand: true },
  { h: 68, inBand: true },
  { h: 86, inBand: true },
  { h: 96, inBand: true },
  { h: 74, inBand: true },
  { h: 62, inBand: true },
  { h: 48, inBand: true },
  { h: 28, inBand: false },
  { h: 22, inBand: false },
  { h: 30, inBand: false },
  { h: 18, inBand: false }
]

// =========================================================================
// INTERACTIVE 4-STEP WORKFLOW
// =========================================================================
const activeWorkflowIndex = ref(0)
const workflowSteps = [
  {
    title: 'Khởi tạo lớp học phần và danh sách sinh viên',
    description: 'Nhập danh sách MSSV từ Excel hoặc chia sẻ mã tham gia lớp 6 ký tự; tự động liên kết tài khoản sinh viên.',
    image: campusBg,
    visualTitle: 'Quản lý lớp học phần tập trung',
    badge: 'Đồng bộ theo MSSV',
    deliverables: [
      'Mã tham gia lớp 6 ký tự duy nhất cho từng học phần',
      'Tự động đồng bộ quyền coi thi khi Admin phân công giảng viên',
      'Tùy chọn khóa phòng thi theo đúng danh sách lớp tín chỉ'
    ]
  },
  {
    title: 'Soạn đề thi hoặc sinh đề theo ma trận từ ngân hàng',
    description: 'Nhập hàng loạt từ Excel/Word, phân loại Dễ – Trung bình – Khó và rút ngẫu nhiên bộ đề không trùng lặp.',
    image: teacherAnalytics,
    visualTitle: 'Ngân hàng câu hỏi & sinh đề ma trận',
    badge: 'Excel · Word · Ma trận',
    deliverables: [
      'Trộn thứ tự câu hỏi và hoán vị đáp án A/B/C/D cho từng thí sinh',
      'Đính kèm hình ảnh minh họa trực tiếp vào từng câu hỏi',
      'Cấu hình linh hoạt thời gian trễ tối đa và ngưỡng cảnh báo AI'
    ]
  },
  {
    title: 'Tổ chức thi và giám sát trực tiếp đa kênh',
    description: 'Thí sinh kiểm tra camera, micro và điểm danh khuôn mặt trước khi làm bài; giám thị theo dõi tường máy ảnh trực tiếp.',
    image: heroExamHall,
    visualTitle: 'Phòng thi trực tuyến & tường máy ảnh',
    badge: 'Face-API · Gaze · VAD',
    deliverables: [
      'Tự động lưu đáp án liên tục và khôi phục phiên khi mất kết nối',
      'Gửi nhắc nhở trực tiếp hoặc gia hạn thêm thời gian (+1 đến 120 phút)',
      'Đình chỉ thi tức thì với các trường hợp vi phạm nghiêm trọng'
    ]
  },
  {
    title: 'Hậu kiểm minh bạch, xuất biên bản A4 & báo cáo CTT',
    description: 'Xem lại ảnh và âm thanh bằng chứng trên dòng thời gian CRI, chốt điểm cuối và phân tích chất lượng đề thi.',
    image: teacherAnalytics,
    visualTitle: 'Hậu kiểm CRI & phân tích Kelley 27%',
    badge: 'Biên bản A4 · CTT',
    deliverables: [
      'Miễn trừ cảnh báo nhầm hoặc áp dụng mức trừ 0%, 25%, 50%',
      'In trực tiếp Biên bản sự vụ vi phạm quy chế theo mẫu khổ A4',
      'Xuất bảng điểm chữ A–F, GPA thang 4 và báo cáo độ khó/phân cách'
    ]
  }
]

const activeWorkflowStep = computed(() => workflowSteps[activeWorkflowIndex.value])

// =========================================================================
// 3-ROLE RBAC SWITCHER
// =========================================================================
type SystemRole = 'admin' | 'teacher' | 'student'
const roleSegmentedOptions: { value: SystemRole; label: string }[] = [
  { value: 'admin', label: 'Quản trị viên' },
  { value: 'teacher', label: 'Giảng viên' },
  { value: 'student', label: 'Sinh viên' }
]

const activeRole = ref<SystemRole>('teacher')
const roleDirection = ref(1)

const switchRole = (next: SystemRole) => {
  const curIdx = roleSegmentedOptions.findIndex(r => r.value === activeRole.value)
  const nextIdx = roleSegmentedOptions.findIndex(r => r.value === next)
  roleDirection.value = nextIdx >= curIdx ? 1 : -1
  activeRole.value = next
}

const roleTableColumns = [
  { title: 'Phân hệ chức năng', dataIndex: 'module', key: 'module' },
  { title: 'Phạm vi dữ liệu', dataIndex: 'scope', key: 'scope' },
  { title: 'Quyền hạn', dataIndex: 'status', key: 'status', width: 150 }
]

const roleDetails: Record<
  SystemRole,
  {
    badge: string
    tagColor: string
    heading: string
    summary: string
    points: string[]
    tableTitle: string
    scopeLabel: string
    rows: { key: string; module: string; scope: string; status: string; tagColor: string }[]
    footerNote: string
  }
> = {
  admin: {
    badge: 'Toàn hệ thống',
    tagColor: 'blue',
    heading: 'Quản trị viên hệ thống',
    summary: 'Quản trị tài khoản, phân công lớp học phần cho giảng viên và kiểm soát vòng đời tệp bằng chứng đa phương tiện.',
    points: [
      'Tạo, phân quyền, khóa/mở khóa và đặt lại mật khẩu đạt chuẩn bảo mật mạnh cho mọi tài khoản.',
      'Phân công giảng viên phụ trách lớp học phần và giám sát toàn bộ đề thi, nhật ký vi phạm hệ thống.',
      'Thống kê và dọn dẹp ảnh, âm thanh bằng chứng quá hạn trên lưu trữ đám mây mà vẫn bảo toàn điểm số.'
    ],
    tableTitle: 'Ma trận phân quyền Quản trị viên',
    scopeLabel: 'Cấp quyền cao nhất',
    rows: [
      { key: 'a1', module: 'Quản trị tài khoản & vai trò', scope: 'Toàn hệ thống', status: 'Toàn quyền', tagColor: 'blue' },
      { key: 'a2', module: 'Lớp học phần, đề thi & giám sát', scope: 'Tất cả giảng viên', status: 'Toàn quyền', tagColor: 'blue' },
      { key: 'a3', module: 'Dọn dẹp tệp bằng chứng quá hạn', scope: 'Kho lưu trữ media', status: 'Chủ động / Tự động', tagColor: 'success' }
    ],
    footerNote: 'Tài khoản quản trị không thể tự đăng ký công khai và luôn được bảo vệ khỏi việc tự hạ quyền.'
  },
  teacher: {
    badge: 'Giảng dạy & Coi thi',
    tagColor: 'green',
    heading: 'Giảng viên và Cán bộ coi thi',
    summary: 'Chủ động tổ chức lớp học phần, biên soạn ngân hàng câu hỏi, coi thi trực tiếp và hậu kiểm kết quả thi.',
    points: [
      'Quản lý lớp học phần, ngân hàng câu hỏi 3 mức độ và sinh đề theo ma trận không trùng lặp.',
      'Giám sát phòng thi trực tiếp, gửi cảnh báo nhắc nhở, gia hạn thời gian hoặc đình chỉ vi phạm.',
      'Hậu kiểm hồ sơ CRI, miễn trừ cảnh báo nhầm, in biên bản A4 và xem phân tích chất lượng đề CTT.'
    ],
    tableTitle: 'Ma trận phân quyền Giảng viên',
    scopeLabel: 'Cô lập theo lớp & đề phụ trách',
    rows: [
      { key: 't1', module: 'Lớp học phần & danh sách MSSV', scope: 'Lớp được phân công', status: 'Toàn quyền', tagColor: 'success' },
      { key: 't2', module: 'Ngân hàng câu hỏi & đề thi', scope: 'Đề tạo hoặc thuộc lớp', status: 'Toàn quyền', tagColor: 'success' },
      { key: 't3', module: 'Giám sát trực tiếp, hậu kiểm & CTT', scope: 'Ca thi phụ trách', status: 'Toàn quyền', tagColor: 'success' }
    ],
    footerNote: 'Đăng ký mới vai trò Giảng viên bắt buộc xác thực bằng mã mời do Phòng Khảo thí cấp.'
  },
  student: {
    badge: 'Thí sinh dự thi',
    tagColor: 'cyan',
    heading: 'Sinh viên tham gia dự thi',
    summary: 'Tham gia lớp học phần nhanh bằng mã lớp, xác thực ảnh chân dung minh bạch và yên tâm làm bài với cơ chế tự động lưu.',
    points: [
      'Tự động hiển thị các ca thi được giao theo lớp học phần hoặc vào phòng nhanh bằng mã PIN 6 chữ số.',
      'Kiểm tra sẵn sàng camera, micro và xác nhận đồng thuận quyền riêng tư trước khi bắt đầu tính giờ.',
      'Tự động lưu đáp án liên tục lên máy chủ, khôi phục bài khi rớt mạng và xem đáp án sau khi mở niêm phong.'
    ],
    tableTitle: 'Ma trận phân quyền Sinh viên',
    scopeLabel: 'Chỉ dữ liệu cá nhân',
    rows: [
      { key: 's1', module: 'Tham gia lớp học phần & ca thi', scope: 'Lớp ghi danh / mã PIN', status: 'Được phép', tagColor: 'cyan' },
      { key: 's2', module: 'Cập nhật ảnh thẻ định danh', scope: 'Kiểm tra 1 khuôn mặt hợp lệ', status: 'Bắt buộc trước thi', tagColor: 'blue' },
      { key: 's3', module: 'Xem kết quả & đáp án chi tiết', scope: 'Sau giờ mở niêm phong', status: 'Chỉ bài của mình', tagColor: 'success' }
    ],
    footerNote: 'Hệ thống ẩn hoàn toàn đáp án đúng trong suốt thời gian ca thi đang diễn ra để đảm bảo công bằng.'
  }
}

const currentRoleData = computed(() => roleDetails[activeRole.value])

// =========================================================================
// FAQ
// =========================================================================
const openFaqKey = ref<string>('0')
const faqItems = [
  {
    q: 'Sinh viên có cần cài đặt phần mềm riêng để dự thi không?',
    a: 'Không. Toàn bộ quy trình làm bài, xác thực khuôn mặt Face-API, theo dõi ánh nhìn MediaPipe và phân tích giọng nói VAD chạy trực tiếp trên các trình duyệt phổ biến như Chrome hoặc Edge.'
  },
  {
    q: 'Tiếng gõ bàn phím hoặc nhấp chuột có bị báo nhầm là gian lận không?',
    a: 'Hệ thống sử dụng bộ lọc dải tần giọng nói 120–3400 Hz kết hợp ngưỡng thích nghi theo tiếng ồn nền, giúp loại bỏ tiếng gõ phím, nhấp chuột và chỉ ghi nhận khi phát hiện tiếng nói rõ ràng kèm đoạn âm thanh để giảng viên kiểm chứng.'
  },
  {
    q: 'Mạng chập chờn hoặc tải lại trình duyệt giữa giờ có bị mất bài làm không?',
    a: 'Không. Mọi lựa chọn đáp án được tự động đồng bộ về máy chủ trong suốt quá trình làm bài. Khi kết nối lại, thí sinh tiếp tục đúng vị trí và thời gian còn lại (giảng viên cũng có thể gia hạn thêm thời gian nếu gặp sự cố khách quan).'
  },
  {
    q: 'Hệ thống có tự động đánh trượt thí sinh khi có cảnh báo AI không?',
    a: 'EduGuard phân tách rõ cảnh báo mềm (lưu ý) và vi phạm nghiêm trọng, lưu ảnh/âm thanh vào dòng thời gian hậu kiểm. Giảng viên luôn có quyền rà soát, miễn trừ cảnh báo nhầm hoặc quyết định mức xử lý phù hợp quy chế.'
  },
  {
    q: 'Chỉ số độ khó P và độ phân cách D trong báo cáo CTT dùng để làm gì?',
    a: 'Chỉ số P cho biết tỷ lệ thí sinh trả lời đúng của từng câu hỏi, còn chỉ số D (theo nhóm 27% cao/thấp của Kelley) đo khả năng phân loại học lực giữa sinh viên giỏi và yếu, giúp giảng viên phát hiện sớm câu hỏi quá dễ, quá khó hoặc sai đáp án.'
  }
]
</script>

<style scoped>
.hero-canvas {
  background-image:
    radial-gradient(circle at 80% 16%, rgba(22, 119, 255, 0.08) 0%, rgba(22, 119, 255, 0) 44%),
    linear-gradient(to right, rgba(226, 232, 240, 0.42) 1px, transparent 1px),
    linear-gradient(to bottom, rgba(226, 232, 240, 0.42) 1px, transparent 1px);
  background-size: 100% 100%, 48px 48px, 48px 48px;
}

.hero-accent-text {
  color: #1677ff;
  background-image: linear-gradient(transparent 78%, rgba(22, 119, 255, 0.16) 78%);
  padding-inline: 2px;
}

.vad-eq-bar {
  width: 3px;
  border-radius: 9999px;
  animation: vadPulse 1.35s ease-in-out infinite alternate;
  transform-origin: bottom;
}

@keyframes vadPulse {
  0% {
    transform: scaleY(0.45);
    opacity: 0.72;
  }
  100% {
    transform: scaleY(1.1);
    opacity: 1;
  }
}

.bio-scan-line {
  position: absolute;
  left: 0;
  right: 0;
  height: 2px;
  background: linear-gradient(90deg, transparent, #69b1ff, transparent);
  animation: bioScan 2.6s ease-in-out infinite;
  pointer-events: none;
}

@keyframes bioScan {
  0% {
    transform: translateY(4px);
    opacity: 0;
  }
  15%, 85% {
    opacity: 0.95;
  }
  100% {
    transform: translateY(44px);
    opacity: 0;
  }
}

.landing-faq-panel :deep(.ant-collapse-header) {
  font-weight: 600;
  color: #0f172a;
  font-size: 14px;
  padding: 14px 8px !important;
}

.landing-faq-panel :deep(.ant-collapse-content-box) {
  padding: 0 8px 16px 32px !important;
}

@media (prefers-reduced-motion: reduce) {
  .vad-eq-bar,
  .bio-scan-line {
    animation: none;
  }
}
</style>
