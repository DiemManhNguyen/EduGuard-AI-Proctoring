<template>
  <MotionConfig reduced-motion="user" :in-view-options="IN_VIEW_ONCE">
    <div class="landing-root min-h-screen bg-white text-[#0f172a]">
      <!-- 1. QUIET PRECISION NAVIGATION (blends cleanly over deep proctor navy hero, stays crisp on scroll) -->
      <header
        class="sticky top-0 z-40 h-16 transition-[background-color,border-color,backdrop-filter] duration-200 border-b"
        :class="isOverLightSection
          ? 'bg-white/92 backdrop-blur-md border-[#e6eaf0] text-[#0f172a]'
          : 'bg-[#060e1a]/88 backdrop-blur-md border-white/10 text-white'"
      >
        <div class="max-w-[1200px] mx-auto h-full px-4 sm:px-6 lg:px-8 flex items-center justify-between gap-6">
          <!-- Brand Wordmark -->
          <motion.button
            type="button"
            :while-press="{ scale: 0.97 }"
            :transition="SPRING_PRESS"
            class="flex items-center gap-2.5 bg-transparent border-0 p-0 cursor-pointer shrink-0 rounded-md focus-visible:outline-2 focus-visible:outline-[#1677ff]"
            @click="scrollToTop"
          >
            <BrandMark :size="28" class="shrink-0" />
            <span
              class="text-[16px] font-semibold tracking-[-0.01em] whitespace-nowrap transition-colors duration-150"
              :class="isOverLightSection ? 'text-[#0f172a]' : 'text-white'"
            >
              EduGuard
            </span>
          </motion.button>

          <!-- Quiet Navigation Links with Gliding Spring Indicator -->
          <nav class="hidden md:flex items-center gap-1" aria-label="Điều hướng trang chủ">
            <a
              v-for="item in navLinks"
              :key="item.id"
              :href="`#${item.id}`"
              class="relative px-3.5 py-2 rounded-lg text-sm font-medium transition-colors duration-150 whitespace-nowrap"
              :class="activeSection === item.id
                ? (isOverLightSection ? 'text-[#0f172a]' : 'text-white')
                : (isOverLightSection ? 'text-[#64748b] hover:text-[#0f172a]' : 'text-slate-400 hover:text-white')"
              @click.prevent="scrollToSection(`#${item.id}`)"
            >
              <motion.span
                v-if="activeSection === item.id"
                layout-id="landing-nav-pill"
                :transition="SPRING_SELECTION"
                class="absolute inset-0 rounded-lg -z-10"
                :class="isOverLightSection ? 'bg-[#f1f5f9]' : 'bg-white/10'"
              />
              <span class="relative z-10">{{ item.label }}</span>
            </a>
          </nav>

          <!-- Right Actions: Quiet Login Link + One Crisp Primary Button -->
          <div class="flex items-center gap-4 shrink-0">
            <template v-if="auth.token">
              <motion.button
                type="button"
                :while-press="{ scale: 0.97 }"
                :transition="SPRING_PRESS"
                class="h-9 px-4 rounded-lg text-sm font-medium cursor-pointer border-0 inline-flex items-center gap-1.5 transition-colors duration-150"
                :class="isOverLightSection
                  ? 'bg-[#0f172a] text-white hover:bg-[#1e293b]'
                  : 'bg-white text-[#060e1a] hover:bg-slate-100'"
                @click="router.push(dashboardRoute)"
              >
                <span>{{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}</span>
                <ArrowRightOutlined class="text-xs" />
              </motion.button>
            </template>

            <template v-else>
              <router-link
                to="/login"
                class="hidden sm:inline-block text-sm font-medium transition-colors duration-150"
                :class="isOverLightSection ? 'text-[#475569] hover:text-[#0f172a]' : 'text-slate-300 hover:text-white'"
              >
                Đăng nhập
              </router-link>
              <motion.button
                type="button"
                :while-press="{ scale: 0.97 }"
                :transition="SPRING_PRESS"
                class="h-9 px-4 rounded-lg text-sm font-medium cursor-pointer border-0 transition-colors duration-150"
                :class="isOverLightSection
                  ? 'bg-[#1677ff] text-white hover:bg-[#0958d9]'
                  : 'bg-white text-[#060e1a] hover:bg-slate-100'"
                @click="router.push('/register')"
              >
                Tạo tài khoản
              </motion.button>
            </template>

            <button
              type="button"
              class="md:hidden w-9 h-9 rounded-lg inline-flex items-center justify-center bg-transparent border-0 cursor-pointer transition-colors"
              :class="isOverLightSection ? 'text-[#0f172a] hover:bg-[#f1f5f9]' : 'text-white hover:bg-white/10'"
              aria-label="Mở trình đơn điều hướng"
              @click="isMobileDrawerOpen = true"
            >
              <MenuOutlined />
            </button>
          </div>
        </div>
      </header>

      <!-- Mobile Navigation Drawer -->
      <a-drawer
        v-model:open="isMobileDrawerOpen"
        placement="right"
        :width="280"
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
        <!-- 2. FULL-BLEED DOCUMENTARY SCENE HERO + RISING LIVE PRODUCT CONSOLE -->
        <section class="relative bg-[#060e1a] text-white overflow-x-clip">
          <!-- Edge-Faded Documentary Exam Hall Scene (Right-weighted, fades seamlessly into #060e1a on left & bottom) -->
          <div class="relative min-h-[470px] sm:min-h-[520px] lg:min-h-[560px] flex items-center">
            <div class="absolute inset-0 overflow-hidden pointer-events-none select-none" aria-hidden="true">
              <img
                :src="heroExamHall"
                alt="Sinh viên đại học tập trung làm bài thi trực tuyến trong phòng máy"
                fetchpriority="high"
                class="hero-scene-photo w-full h-full object-cover object-[72%_28%] lg:object-[80%_25%] opacity-78"
              />
              <!-- Smooth multi-stop fade so the headline sits on calm solid #060e1a with zero hard rectangle seam -->
              <div
                class="absolute inset-0"
                style="background: linear-gradient(90deg, #060e1a 0%, #060e1a 34%, rgba(6, 14, 26, 0.86) 52%, rgba(6, 14, 26, 0.28) 76%, rgba(6, 14, 26, 0.14) 100%);"
              />
              <div
                class="absolute inset-x-0 bottom-0 h-44"
                style="background: linear-gradient(180deg, rgba(6, 14, 26, 0) 0%, rgba(6, 14, 26, 0.85) 68%, #060e1a 100%);"
              />
            </div>

            <!-- Hero Copy sitting cleanly on the calm left space (Optical upper-center, zero badges/pills/stat clutter) -->
            <div class="relative z-10 max-w-[1200px] w-full mx-auto px-4 sm:px-6 lg:px-8 pt-12 pb-20 sm:pt-16 sm:pb-24">
              <div class="max-w-[540px] flex flex-col gap-6">
                <motion.h1
                  :initial="{ opacity: 0, y: 16 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.04 }"
                  class="text-4xl sm:text-5xl lg:text-[56px] font-semibold text-white leading-[1.08] tracking-[-0.03em] m-0 break-words"
                >
                  Thi trực tuyến chuẩn mực, giám sát AI minh bạch
                </motion.h1>

                <motion.p
                  :initial="{ opacity: 0, y: 14 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.12 }"
                  class="text-base sm:text-[17px] text-slate-300 leading-relaxed m-0 max-w-[46ch] font-normal"
                >
                  Tổ chức thi theo lớp học phần, phát hiện gian lận đa kênh ngay trên trình duyệt và tự động phân tích đề thi theo Kelley 27%.
                </motion.p>

                <motion.div
                  :initial="{ opacity: 0, y: 12 }"
                  :animate="{ opacity: 1, y: 0 }"
                  :transition="{ ...SPRING_ENTRANCE, delay: 0.19 }"
                  class="flex flex-wrap items-center gap-3 pt-1"
                >
                  <motion.button
                    type="button"
                    :while-press="{ scale: 0.97 }"
                    :transition="SPRING_PRESS"
                    class="h-11 px-6 rounded-lg bg-white text-[#060e1a] hover:bg-slate-100 text-sm font-semibold border-0 cursor-pointer inline-flex items-center gap-2 transition-colors duration-150 focus-visible:outline-2 focus-visible:outline-white"
                    @click="router.push(auth.token ? dashboardRoute : '/register')"
                  >
                    <span>{{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}</span>
                    <ArrowRightOutlined class="text-xs" />
                  </motion.button>

                  <motion.button
                    type="button"
                    :while-press="{ scale: 0.97 }"
                    :transition="SPRING_PRESS"
                    class="h-11 px-5 rounded-lg bg-white/8 hover:bg-white/14 text-white text-sm font-medium border border-white/16 cursor-pointer inline-flex items-center gap-2 transition-colors duration-150 focus-visible:outline-2 focus-visible:outline-white"
                    @click="scrollToSection('#san-pham')"
                  >
                    <span>Trải nghiệm phòng thi</span>
                  </motion.button>
                </motion.div>
              </div>
            </div>
          </div>

          <!-- RISING INTERACTIVE PRODUCT WORKSPACE (Peeks right at the bottom of the first viewport & transitions seamlessly into white page) -->
          <div id="san-pham" class="relative z-20 -mt-12 sm:-mt-16 pb-16 lg:pb-24">
            <!-- Smooth horizon backdrop split: dark #060e1a top half → clean white bottom half -->
            <div
              aria-hidden="true"
              class="absolute inset-x-0 bottom-0 top-36 sm:top-44 bg-white border-t border-[#e6eaf0] pointer-events-none"
            />

            <div class="relative z-10 max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8">
              <motion.div
                :initial="{ opacity: 0, y: 26 }"
                :animate="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.24 }"
                class="rounded-2xl border border-[#1e293b]/15 bg-white shadow-2xl shadow-[#060e1a]/18 overflow-hidden"
              >
                <!-- Authentic App Console Header (Quiet Chrome + Gliding Spring View Switcher) -->
                <div class="px-4 sm:px-6 py-3.5 bg-[#0b1526] text-white border-b border-white/10 flex flex-col md:flex-row md:items-center justify-between gap-3">
                  <div class="flex items-center gap-3 min-w-0">
                    <div class="flex items-center gap-2 shrink-0">
                      <span class="w-2 h-2 rounded-full bg-[#52c41a]" />
                      <span class="text-xs font-medium text-white">EduGuard Console</span>
                    </div>
                    <span class="text-white/20 hidden sm:inline">/</span>
                    <span class="text-xs text-slate-400 truncate hidden sm:inline">{{ activeStudioSubtitle }}</span>
                  </div>

                  <!-- Gliding Spring Switcher -->
                  <div class="inline-flex items-center p-1 rounded-lg bg-white/8 border border-white/10 self-start md:self-auto overflow-x-auto max-w-full">
                    <button
                      v-for="tab in previewTabs"
                      :key="tab.value"
                      type="button"
                      class="relative px-3.5 py-1.5 rounded-md text-xs font-medium cursor-pointer bg-transparent border-0 transition-colors duration-150 inline-flex items-center gap-1.5 whitespace-nowrap focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                      :class="activePreview === tab.value ? 'text-[#060e1a]' : 'text-slate-300 hover:text-white'"
                      @click="switchPreviewTab(tab.value)"
                    >
                      <motion.span
                        v-if="activePreview === tab.value"
                        layout-id="studio-tab-pill"
                        :transition="SPRING_SELECTION"
                        class="absolute inset-0 rounded-md bg-white"
                      />
                      <component :is="tab.icon" class="relative z-10 text-xs" />
                      <span class="relative z-10">{{ tab.label }}</span>
                    </button>
                  </div>
                </div>

                <!-- Interactive Product Body -->
                <AnimatePresence mode="wait">
                  <!-- VIEW 1: PLAYABLE EXAM ROOM + LIVE AI SCENARIO TESTER -->
                  <motion.div
                    v-if="activePreview === 'exam'"
                    key="exam"
                    :initial="{ opacity: 0, x: previewDirection * 12, filter: 'blur(4px)' }"
                    :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                    :exit="{ opacity: 0, x: previewDirection * -12, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                    class="grid grid-cols-1 lg:grid-cols-12 bg-white"
                  >
                    <!-- Left: Exam Sheet (7 cols) -->
                    <div class="lg:col-span-7 p-6 sm:p-8 flex flex-col justify-between gap-6 lg:border-r border-[#eef2f6] min-w-0">
                      <div class="flex flex-col gap-5">
                        <div class="flex flex-wrap items-center justify-between gap-3 pb-4 border-b border-[#eef2f6]">
                          <div>
                            <div class="text-xs text-[#64748b]">Kiến trúc máy tính · Phòng thi CNTT 17-07</div>
                            <div class="text-base font-semibold text-[#0f172a] mt-0.5 num">
                              Câu {{ activeQuestionIndex + 1 }} trên {{ sampleQuestions.length }}
                            </div>
                          </div>

                          <div class="flex items-center gap-3 text-xs">
                            <span class="inline-flex items-center gap-1.5 text-[#389e0d] font-medium">
                              <CheckCircleOutlined />
                              <span>{{ currentSelectedAnswer ? `Đã lưu đáp án ${currentSelectedAnswer}` : 'Sẵn sàng lưu tự động' }}</span>
                            </span>
                            <span class="px-2.5 py-1 rounded-md bg-[#f1f5f9] text-[#0f172a] font-semibold num inline-flex items-center gap-1.5">
                              <ClockCircleOutlined class="text-[#1677ff]" />
                              <span>{{ formattedTimeLeft }}</span>
                            </span>
                          </div>
                        </div>

                        <!-- Question Switcher -->
                        <div class="flex items-center justify-between gap-2 flex-wrap">
                          <div class="flex items-center gap-1.5">
                            <motion.button
                              v-for="(q, idx) in sampleQuestions"
                              :key="q.id"
                              type="button"
                              :while-press="{ scale: 0.96 }"
                              :transition="SPRING_PRESS"
                              class="h-8 px-3 rounded-md text-xs font-medium border cursor-pointer transition-colors duration-150 num"
                              :class="activeQuestionIndex === idx
                                ? 'bg-[#0f172a] text-white border-[#0f172a]'
                                : (demoAnswers[q.id]
                                  ? 'bg-[#f6ffed] text-[#389e0d] border-[#b7eb8f]'
                                  : 'bg-white text-[#475569] border-[#e2e8f0] hover:border-[#94a3b8]')"
                              @click="goToQuestion(idx)"
                            >
                              Câu {{ idx + 1 }}
                            </motion.button>
                          </div>
                          <span class="text-xs text-[#64748b] num">
                            Tiến độ {{ answeredDemoCount }}/{{ sampleQuestions.length }}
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
                            <p class="text-[15px] font-medium text-[#0f172a] leading-relaxed m-0">
                              {{ currentSampleQuestion.prompt }}
                            </p>

                            <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
                              <motion.button
                                v-for="opt in currentSampleQuestion.options"
                                :key="opt.key"
                                type="button"
                                :while-press="{ scale: 0.985 }"
                                :transition="SPRING_CHOICE"
                                class="w-full text-left p-3.5 rounded-lg border transition-colors duration-150 cursor-pointer flex items-start gap-3 focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                                :class="currentSelectedAnswer === opt.key
                                  ? 'border-[#1677ff] bg-[#f0f7ff]'
                                  : 'border-[#e6eaf0] bg-white hover:border-[#cbd5e1] hover:bg-[#fafbfd]'"
                                @click="selectDemoAnswer(opt.key)"
                              >
                                <span
                                  class="w-6 h-6 rounded text-xs font-semibold flex items-center justify-center shrink-0 transition-colors duration-150"
                                  :class="currentSelectedAnswer === opt.key ? 'bg-[#1677ff] text-white' : 'bg-[#f1f5f9] text-[#475569]'"
                                >
                                  {{ opt.key }}
                                </span>
                                <span class="text-sm text-[#1e293b] leading-snug">{{ opt.text }}</span>
                              </motion.button>
                            </div>
                          </motion.div>
                        </AnimatePresence>
                      </div>

                      <div class="pt-4 border-t border-[#eef2f6] flex flex-wrap items-center justify-between gap-3 text-xs text-[#64748b]">
                        <span>Toàn màn hình đang khóa, chuột phải bị vô hiệu hóa</span>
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

                    <!-- Right: Real Student Webcam + Interactive AI Scenario Tester (5 cols) -->
                    <div class="lg:col-span-5 p-6 bg-[#fafbfd] flex flex-col justify-between gap-4 border-t lg:border-t-0 border-[#eef2f6] min-w-0">
                      <div class="flex flex-col gap-3">
                        <div class="flex items-center justify-between gap-2 text-xs">
                          <span class="font-semibold text-[#0f172a]">Giám sát sinh trắc thí sinh</span>
                          <span
                            class="inline-flex items-center gap-1.5 font-medium"
                            :style="{ color: activeScenarioData.statusHex }"
                          >
                            <span class="w-1.5 h-1.5 rounded-full" :style="{ backgroundColor: activeScenarioData.statusHex }" />
                            <span>{{ activeScenarioData.statusLabel }}</span>
                          </span>
                        </div>

                        <!-- Real Student Webcam Frame -->
                        <div
                          class="relative rounded-xl overflow-hidden border bg-[#0f172a] aspect-[16/10] transition-colors duration-200"
                          :style="{ borderColor: activeScenarioData.borderColor }"
                        >
                          <img
                            :src="studentWebcam"
                            alt="Khung máy ảnh giám sát trực tiếp của thí sinh"
                            class="w-full h-full object-cover object-top block"
                          />

                          <!-- Live Speech-Band VAD Visualizer -->
                          <div class="absolute top-2.5 right-2.5 px-2.5 py-1.5 rounded-md bg-[#060e1a]/82 backdrop-blur-xs text-white flex items-center gap-2">
                            <AudioOutlined :style="{ color: activeAiScenario === 'speech' ? '#faad14' : '#91caff' }" class="text-xs" />
                            <div class="flex items-end gap-[2.5px] h-3.5" aria-hidden="true">
                              <motion.span
                                v-for="(h, i) in activeScenarioData.waveBars"
                                :key="i"
                                :animate="{ scaleY: h / 16 }"
                                :transition="{ ...SPRING_BAR, delay: i * 0.025 }"
                                class="w-[2.5px] h-3.5 origin-bottom rounded-full block"
                                :style="{ backgroundColor: activeAiScenario === 'speech' ? '#faad14' : '#52c41a' }"
                              />
                            </div>
                          </div>

                          <div class="absolute bottom-2 inset-x-2 px-3 py-1.5 rounded-md bg-[#060e1a]/82 backdrop-blur-xs text-[11px] text-white flex items-center justify-between gap-2">
                            <span class="truncate">{{ activeScenarioData.cameraCaption }}</span>
                            <span class="num font-medium shrink-0" :style="{ color: activeScenarioData.badgeHex }">
                              {{ activeScenarioData.severityText }}
                            </span>
                          </div>
                        </div>

                        <!-- Interactive AI Scenario Switcher -->
                        <div class="flex flex-col gap-2 pt-1">
                          <span class="text-xs text-[#64748b]">Kiểm thử phản hồi của hệ thống theo tình huống:</span>
                          <div class="flex flex-wrap gap-1.5">
                            <button
                              v-for="sc in aiScenarios"
                              :key="sc.key"
                              type="button"
                              class="relative px-2.5 py-1.5 rounded-md text-xs font-medium border cursor-pointer transition-colors duration-150 bg-transparent"
                              :class="activeAiScenario === sc.key
                                ? 'text-white border-[#0f172a]'
                                : 'text-[#334155] border-[#dde3ec] hover:border-[#94a3b8] bg-white'"
                              @click="activeAiScenario = sc.key"
                            >
                              <motion.span
                                v-if="activeAiScenario === sc.key"
                                layout-id="ai-scenario-pill"
                                :transition="SPRING_SELECTION"
                                class="absolute inset-0 rounded-[5px] bg-[#0f172a]"
                              />
                              <span class="relative z-10">{{ sc.label }}</span>
                            </button>
                          </div>
                        </div>
                      </div>

                      <!-- Live Event Output -->
                      <AnimatePresence mode="wait">
                        <motion.div
                          :key="activeAiScenario"
                          :initial="{ opacity: 0, y: 6 }"
                          :animate="{ opacity: 1, y: 0, transition: PANEL_ENTER_TRANSITION }"
                          :exit="{ opacity: 0, y: -4, transition: PANEL_EXIT_TRANSITION }"
                          class="rounded-lg border p-3.5 text-xs leading-relaxed bg-white"
                          :style="{ borderColor: activeScenarioData.boxBorder }"
                        >
                          <div class="font-semibold text-[#0f172a] flex items-center justify-between gap-2">
                            <span>{{ activeScenarioData.logTitle }}</span>
                            <span class="text-[11px] font-normal text-[#64748b]">{{ activeScenarioData.channel }}</span>
                          </div>
                          <p class="text-[#475569] mt-1 mb-0">
                            {{ activeScenarioData.logDetail }}
                          </p>
                        </motion.div>
                      </AnimatePresence>
                    </div>
                  </motion.div>

                  <!-- VIEW 2: LIVE PROCTOR WALL -->
                  <motion.div
                    v-else-if="activePreview === 'proctor'"
                    key="proctor"
                    :initial="{ opacity: 0, x: previewDirection * 12, filter: 'blur(4px)' }"
                    :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                    :exit="{ opacity: 0, x: previewDirection * -12, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                    class="p-6 sm:p-8 flex flex-col gap-6 bg-white"
                  >
                    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-4 border-b border-[#eef2f6]">
                      <div>
                        <div class="text-xs text-[#64748b]">Đồng bộ trạng thái tự động mỗi 4 giây</div>
                        <div class="text-base font-semibold text-[#0f172a] mt-0.5">Tường máy ảnh phòng giám sát trực tiếp</div>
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
                      <motion.div
                        v-if="proctorDemoFilter === 'all'"
                        layout
                        :transition="SPRING_SELECTION"
                        class="rounded-xl border border-[#e6eaf0] bg-[#fafbfd] p-4 flex flex-col justify-between gap-3"
                      >
                        <div class="flex items-center justify-between gap-2">
                          <div>
                            <div class="text-sm font-semibold text-[#0f172a]">Nguyễn Đức Minh</div>
                            <div class="text-xs text-[#64748b] num">1771020114 · 32/40 câu</div>
                          </div>
                          <span class="text-xs font-medium text-[#389e0d]">Ổn định</span>
                        </div>
                        <div class="aspect-[4/3] rounded-lg overflow-hidden border border-[#e6eaf0] bg-[#0f172a]">
                          <img :src="studentWebcam" alt="Webcam thí sinh Nguyễn Đức Minh" class="w-full h-full object-cover object-top block" />
                        </div>
                        <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                          <span class="text-[#475569] num">Còn {{ 24 + demoExtraMinutes }} phút</span>
                          <motion.div :while-press="{ scale: 0.96 }" :transition="SPRING_PRESS">
                            <a-button type="primary" size="small" @click="demoExtraMinutes += 10">
                              <template #icon><PlusOutlined /></template>
                              Gia hạn +10p
                            </a-button>
                          </motion.div>
                        </div>
                      </motion.div>

                      <motion.div
                        layout
                        :transition="SPRING_SELECTION"
                        class="rounded-xl border border-[#ffd591] bg-[#fffcf5] p-4 flex flex-col justify-between gap-3"
                        :class="proctorDemoFilter === 'flagged' ? 'md:col-span-3 lg:col-span-2' : ''"
                      >
                        <div class="flex items-center justify-between gap-2">
                          <div>
                            <div class="text-sm font-semibold text-[#0f172a]">Trần Quang Huy</div>
                            <div class="text-xs text-[#64748b] num">1771020129 · CRI 25%</div>
                          </div>
                          <span class="text-xs font-medium text-[#d46b08]">1 cảnh báo</span>
                        </div>

                        <div class="rounded-lg border border-[#ffe7ba] bg-white p-3.5 flex flex-col gap-2.5 text-xs">
                          <div class="flex items-center justify-between font-medium text-[#0f172a]">
                            <span>Rời cửa sổ làm bài</span>
                            <span class="num text-[#64748b]">08:18:10</span>
                          </div>
                          <div class="flex flex-col gap-1.5">
                            <span class="text-[11px] text-[#64748b]">Mật độ sự kiện theo 12 phân đoạn ca thi</span>
                            <div class="grid grid-cols-12 gap-1 h-2" aria-hidden="true">
                              <span
                                v-for="(lvl, i) in heatmapSegments"
                                :key="i"
                                class="rounded-xs"
                                :style="{ backgroundColor: lvl === 2 ? '#fa8c16' : (lvl === 1 ? '#ffd591' : '#e2e8f0') }"
                              />
                            </div>
                          </div>
                        </div>

                        <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                          <span class="text-[#64748b]">
                            {{ demoWarningSent ? 'Đã gửi nhắc nhở tới màn hình thí sinh' : 'Giám thị chủ động nhắc nhở' }}
                          </span>
                          <motion.div :while-press="{ scale: 0.96 }" :transition="SPRING_PRESS">
                            <a-button
                              size="small"
                              :type="demoWarningSent ? 'default' : 'primary'"
                              :ghost="!demoWarningSent"
                              @click="demoWarningSent = !demoWarningSent"
                            >
                              {{ demoWarningSent ? 'Đã nhắc nhở' : 'Gửi nhắc nhở' }}
                            </a-button>
                          </motion.div>
                        </div>
                      </motion.div>

                      <motion.div
                        v-if="proctorDemoFilter === 'all'"
                        layout
                        :transition="SPRING_SELECTION"
                        class="rounded-xl border border-[#e6eaf0] bg-[#fafbfd] p-4 flex flex-col justify-between gap-3"
                      >
                        <div class="flex items-center justify-between gap-2">
                          <div>
                            <div class="text-sm font-semibold text-[#0f172a]">Lê Phương Anh</div>
                            <div class="text-xs text-[#64748b] num">1771020142 · 29/40 câu</div>
                          </div>
                          <span class="text-xs font-medium text-[#1677ff]">Đang làm bài</span>
                        </div>
                        <div class="aspect-[4/3] rounded-lg overflow-hidden border border-[#e6eaf0] bg-[#0f172a]">
                          <img :src="studentWebcamFemale" alt="Webcam thí sinh Lê Phương Anh" class="w-full h-full object-cover object-top block" />
                        </div>
                        <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                          <span class="text-[#475569]">Đã đồng bộ bài làm</span>
                          <span class="text-[#389e0d] font-medium">Kết nối ổn định</span>
                        </div>
                      </motion.div>
                    </div>
                  </motion.div>

                  <!-- VIEW 3: CTT ITEM ANALYSIS -->
                  <motion.div
                    v-else
                    key="ctt"
                    :initial="{ opacity: 0, x: previewDirection * 12, filter: 'blur(4px)' }"
                    :animate="{ opacity: 1, x: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                    :exit="{ opacity: 0, x: previewDirection * -12, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                    class="p-6 sm:p-8 flex flex-col gap-6 bg-white"
                  >
                    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-2 pb-4 border-b border-[#eef2f6]">
                      <div>
                        <div class="text-xs text-[#64748b]">Lý thuyết khảo thí cổ điển (Kelley 27% tính theo điểm thô gốc)</div>
                        <div class="text-base font-semibold text-[#0f172a] mt-0.5">Phổ điểm chữ thang 4 và chỉ số câu hỏi</div>
                      </div>
                      <span class="text-xs font-medium text-[#1677ff] num">Mức {{ selectedGradeBar.grade }} · {{ selectedGradeBar.desc }}</span>
                    </div>

                    <div class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-end">
                      <!-- Quiet Single-Accent Grade Bar Chart -->
                      <div class="lg:col-span-5 flex flex-col gap-2 min-w-0">
                        <div class="h-44 pt-5 px-4 pb-3 rounded-xl border border-[#e6eaf0] bg-[#fafbfd] flex items-end justify-between gap-3">
                          <button
                            v-for="(bar, idx) in scoreDistBars"
                            :key="bar.grade"
                            type="button"
                            class="flex-1 flex flex-col items-center gap-1.5 h-full justify-end bg-transparent border-0 p-0 cursor-pointer"
                            @click="selectedGradeKey = bar.grade"
                            @mouseenter="selectedGradeKey = bar.grade"
                          >
                            <span class="num text-[11px] font-medium" :style="{ color: selectedGradeKey === bar.grade ? '#1677ff' : '#64748b' }">
                              {{ bar.ratio }}
                            </span>
                            <motion.div
                              :initial="{ scaleY: 0 }"
                              :animate="{ scaleY: 1 }"
                              :transition="{ ...SPRING_BAR, delay: idx * 0.05 }"
                              class="w-full max-w-[38px] rounded-t origin-bottom transition-colors duration-150"
                              :style="{
                                height: bar.height,
                                backgroundColor: selectedGradeKey === bar.grade ? '#1677ff' : '#cbd5e1'
                              }"
                            />
                            <span class="text-xs font-semibold" :style="{ color: selectedGradeKey === bar.grade ? '#1677ff' : '#334155' }">
                              {{ bar.grade }}
                            </span>
                          </button>
                        </div>
                      </div>

                      <!-- CTT Table -->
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
                              <span class="num text-[#334155] font-medium">{{ record.p }}</span>
                            </template>
                            <template v-else-if="column.key === 'd'">
                              <span
                                class="num font-semibold"
                                :style="{ color: record.status === 'success' ? '#389e0d' : (record.status === 'error' ? '#cf1322' : '#0f172a') }"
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
          </div>
        </section>

        <!-- 3. EDITORIAL AI ARCHITECTURE SECTION (#cong-nghe) — HAIRLINE STRUCTURAL GRID, ZERO ICON-BOX SLOP -->
        <section id="cong-nghe" class="bg-white border-t border-[#e6eaf0] py-20 lg:py-28">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-14">
            <!-- Editorial Split Header (Left large title, Right concise engineering explanation — no eyebrow cliché) -->
            <motion.div
              :initial="{ opacity: 0, y: 16 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-end"
            >
              <h2 class="lg:col-span-6 text-3xl sm:text-4xl font-semibold text-[#0f172a] leading-[1.16] tracking-[-0.025em] m-0">
                Giám sát ba kênh chính xác, không gây nhiễu cho người thi
              </h2>
              <p class="lg:col-span-5 lg:col-start-8 text-[15px] text-[#475569] leading-relaxed m-0">
                Mọi mô hình AI đều chạy trực tiếp trên trình duyệt thí sinh với cơ chế lọc nhiễu môi trường, tách biệt cảnh báo mềm và vi phạm nghiêm trọng để giảng viên toàn quyền hậu kiểm.
              </p>
            </motion.div>

            <!-- Hairline 3-Column Architectural Specification Strip -->
            <div class="grid grid-cols-1 md:grid-cols-3 border-t border-b border-[#e6eaf0] divide-y md:divide-y-0 md:divide-x divide-[#e6eaf0]">
              <motion.div
                v-for="(pillar, idx) in aiPillars"
                :key="pillar.num"
                :initial="{ opacity: 0, y: 16 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: idx * 0.07 }"
                class="py-8 md:px-8 first:md:pl-0 last:md:pr-0 flex flex-col gap-3"
              >
                <div class="flex items-center justify-between text-xs text-[#64748b] num">
                  <span>{{ pillar.num }}</span>
                  <span class="font-medium text-[#1677ff]">{{ pillar.spec }}</span>
                </div>
                <h3 class="text-lg font-semibold text-[#0f172a] m-0">
                  {{ pillar.title }}
                </h3>
                <p class="text-sm text-[#475569] leading-relaxed m-0">
                  {{ pillar.description }}
                </p>
              </motion.div>
            </div>

            <!-- Signature Technical Deep-Dive: 5-Layer Speech-Band VAD Spectrum -->
            <motion.div
              :initial="{ opacity: 0, y: 18 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="rounded-2xl bg-[#060e1a] text-white p-6 sm:p-10 grid grid-cols-1 lg:grid-cols-12 gap-8 items-center"
            >
              <div class="lg:col-span-5 flex flex-col gap-4">
                <h3 class="text-xl sm:text-2xl font-semibold text-white leading-snug tracking-[-0.02em] m-0">
                  Bộ lọc dải tần thoại 120–3400 Hz loại bỏ tiếng gõ phím và nhấp chuột
                </h3>
                <p class="text-sm text-slate-400 leading-relaxed m-0">
                  Thuật toán Adaptive VAD tự động đo mức ồn nền từng phòng thi, chỉ ghi nhận khi phát hiện tiếng nói trao đổi thực sự trong ~0,4 giây và cắt đoạn ghi âm vòng PCM để giảng viên đối chứng.
                </p>
                <div class="flex flex-wrap gap-x-6 gap-y-2 pt-2 text-xs text-slate-300 num border-t border-white/10">
                  <span>Dải thoại: <strong class="text-white font-medium">120 – 3400 Hz</strong></span>
                  <span>Phản hồi: <strong class="text-white font-medium">~0,4 giây</strong></span>
                  <span>Bộ đệm: <strong class="text-white font-medium">PCM .wav</strong></span>
                </div>
              </div>

              <!-- Clean Precision Spectrum Chart -->
              <div class="lg:col-span-7 flex flex-col gap-3">
                <div class="rounded-xl bg-white/[0.04] border border-white/10 p-5 flex flex-col gap-3">
                  <div class="flex items-center justify-between text-[11px] text-slate-400 num">
                    <span>Phân bổ năng lượng tín hiệu micro</span>
                    <span class="text-[#69b1ff]">Vùng kích hoạt giọng nói</span>
                  </div>
                  <div class="grid grid-cols-[repeat(18,minmax(0,1fr))] gap-1.5 items-end h-24" aria-hidden="true">
                    <motion.span
                      v-for="(bar, idx) in vadSpectrumBars"
                      :key="idx"
                      :initial="{ scaleY: 0 }"
                      :while-in-view="{ scaleY: 1 }"
                      :transition="{ ...SPRING_BAR, delay: idx * 0.022 }"
                      class="rounded-t-xs origin-bottom block"
                      :style="{
                        height: `${bar.h}%`,
                        backgroundColor: bar.inBand ? '#1677ff' : 'rgba(148, 163, 184, 0.25)'
                      }"
                    />
                  </div>
                  <div class="flex items-center justify-between text-[11px] text-slate-400 pt-1 border-t border-white/10">
                    <span>Ồn quạt, điều hòa (&lt;120Hz)</span>
                    <span class="text-white font-medium">Tiếng nói trao đổi (120–3400Hz)</span>
                    <span>Phím, chuột (&gt;3.4kHz)</span>
                  </div>
                </div>
              </div>
            </motion.div>
          </div>
        </section>

        <!-- 4. INTERACTIVE OPERATIONAL WORKFLOW WITH REAL LECTURER DOCUMENTARY PHOTO (#quy-trinh) -->
        <section id="quy-trinh" class="bg-[#f8fafc] border-t border-[#e6eaf0] py-20 lg:py-28">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-12">
            <motion.div
              :initial="{ opacity: 0, y: 16 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="max-w-xl flex flex-col gap-3"
            >
              <h2 class="text-3xl sm:text-4xl font-semibold text-[#0f172a] leading-[1.16] tracking-[-0.025em] m-0">
                Khép kín từ tạo lớp đến chốt điểm và biên bản A4
              </h2>
              <p class="text-[15px] text-[#475569] leading-relaxed m-0">
                Chọn từng giai đoạn để xem đầu ra thực tế mà hệ thống chuẩn hóa cho giảng viên và phòng khảo thí.
              </p>
            </motion.div>

            <div class="grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-12 items-start">
              <!-- Left Interactive Editorial Step List (5 cols) -->
              <div class="lg:col-span-5 flex flex-col border-t border-[#e2e8f0] divide-y divide-[#e2e8f0] min-w-0">
                <button
                  v-for="(step, idx) in workflowSteps"
                  :key="step.title"
                  type="button"
                  class="relative w-full text-left py-5 pl-5 pr-3 bg-transparent border-0 cursor-pointer transition-colors duration-150 flex items-start gap-4 focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                  :class="activeWorkflowIndex === idx ? 'text-[#0f172a]' : 'text-[#64748b] hover:text-[#0f172a]'"
                  @click="activeWorkflowIndex = idx"
                >
                  <motion.span
                    v-if="activeWorkflowIndex === idx"
                    layout-id="workflow-active-bar"
                    :transition="SPRING_SELECTION"
                    class="absolute left-0 top-4 bottom-4 w-[3px] rounded-full bg-[#1677ff]"
                  />
                  <span
                    class="text-xs font-semibold num pt-1 shrink-0 transition-colors"
                    :class="activeWorkflowIndex === idx ? 'text-[#1677ff]' : 'text-[#94a3b8]'"
                  >
                    0{{ idx + 1 }}
                  </span>
                  <div class="min-w-0">
                    <div class="text-[15px] font-semibold leading-snug">{{ step.title }}</div>
                    <p
                      class="text-sm leading-relaxed mt-1.5 mb-0 transition-colors"
                      :class="activeWorkflowIndex === idx ? 'text-[#475569]' : 'text-[#94a3b8]'"
                    >
                      {{ step.description }}
                    </p>
                  </div>
                </button>
              </div>

              <!-- Right Documentary Visual & Structured Deliverables (7 cols) -->
              <div class="lg:col-span-7 min-w-0 lg:sticky lg:top-24">
                <div class="rounded-2xl border border-[#e2e8f0] bg-white overflow-hidden shadow-xs">
                  <AnimatePresence mode="wait">
                    <motion.div
                      :key="activeWorkflowIndex"
                      :initial="{ opacity: 0, y: 8, filter: 'blur(4px)' }"
                      :animate="{ opacity: 1, y: 0, filter: 'blur(0px)', transition: PANEL_ENTER_TRANSITION }"
                      :exit="{ opacity: 0, y: -6, filter: 'blur(4px)', transition: PANEL_EXIT_TRANSITION }"
                    >
                      <div class="relative aspect-[16/10] bg-[#0f172a] overflow-hidden">
                        <motion.img
                          :src="activeWorkflowStep.image"
                          :alt="activeWorkflowStep.title"
                          :initial="{ scale: 1.03 }"
                          :animate="{ scale: 1 }"
                          :transition="{ duration: 0.45, ease: EASE_OUT }"
                          class="w-full h-full object-cover object-center block"
                        />
                      </div>

                      <div class="p-6 sm:p-7 flex flex-col gap-4">
                        <div class="flex items-center justify-between gap-3">
                          <h3 class="text-base font-semibold text-[#0f172a] m-0">{{ activeWorkflowStep.visualTitle }}</h3>
                          <span class="text-xs font-medium text-[#1677ff] num shrink-0">Giai đoạn 0{{ activeWorkflowIndex + 1 }}</span>
                        </div>

                        <div class="grid grid-cols-1 sm:grid-cols-3 gap-4 pt-3 border-t border-[#eef2f6]">
                          <div
                            v-for="item in activeWorkflowStep.deliverables"
                            :key="item"
                            class="text-xs text-[#475569] leading-relaxed"
                          >
                            {{ item }}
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

        <!-- 5. 3-ROLE RBAC & CTT STANDARDS (#quy-che) -->
        <section id="quy-che" class="bg-white border-t border-[#e6eaf0] py-20 lg:py-28">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-20">
            <!-- Part A: 3-Role Permission Matrix -->
            <div class="flex flex-col gap-8">
              <motion.div
                :initial="{ opacity: 0, y: 16 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="SPRING_ENTRANCE"
                class="flex flex-col md:flex-row md:items-end justify-between gap-6"
              >
                <div class="max-w-xl flex flex-col gap-2.5">
                  <h2 class="text-3xl sm:text-4xl font-semibold text-[#0f172a] leading-[1.16] tracking-[-0.025em] m-0">
                    Phân quyền chặt chẽ cho ba vai trò đào tạo
                  </h2>
                  <p class="text-[15px] text-[#475569] leading-relaxed m-0">
                    Xác thực JWT và kiểm tra quyền sở hữu dữ liệu theo lớp học phần ngay tại máy chủ trên mọi yêu cầu.
                  </p>
                </div>

                <!-- Gliding Spring Switcher -->
                <div class="inline-flex items-center p-1 rounded-lg bg-[#f1f5f9] border border-[#e2e8f0] self-start shrink-0">
                  <button
                    v-for="opt in roleSegmentedOptions"
                    :key="opt.value"
                    type="button"
                    class="relative px-4 py-2 rounded-md text-xs sm:text-sm font-medium cursor-pointer bg-transparent border-0 transition-colors duration-150 whitespace-nowrap focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                    :class="activeRole === opt.value ? 'text-[#0f172a]' : 'text-[#64748b] hover:text-[#0f172a]'"
                    @click="switchRole(opt.value)"
                  >
                    <motion.span
                      v-if="activeRole === opt.value"
                      layout-id="rbac-role-pill"
                      :transition="SPRING_SELECTION"
                      class="absolute inset-0 rounded-md bg-white shadow-2xs"
                    />
                    <span class="relative z-10">{{ opt.label }}</span>
                  </button>
                </div>
              </motion.div>

              <div class="rounded-xl border border-[#e6eaf0] bg-white overflow-hidden">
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
                        <h3 class="text-lg font-semibold text-[#0f172a] m-0">{{ currentRoleData.heading }}</h3>
                        <p class="text-sm text-[#475569] leading-relaxed m-0">{{ currentRoleData.summary }}</p>
                      </div>

                      <ul class="list-none p-0 m-0 flex flex-col gap-3 border-t border-[#eef2f6] pt-4">
                        <li
                          v-for="(point, pIdx) in currentRoleData.points"
                          :key="pIdx"
                          class="flex items-start gap-2.5 text-sm text-[#334155]"
                        >
                          <CheckCircleFilled class="mt-1 shrink-0 text-xs" style="color: #1677ff" />
                          <span>{{ point }}</span>
                        </li>
                      </ul>
                    </div>

                    <div class="lg:col-span-7 p-6 sm:p-8 bg-[#fafbfd] flex flex-col justify-between gap-4 border-t lg:border-t-0 border-[#eef2f6] min-w-0">
                      <div class="flex flex-wrap items-center justify-between gap-2 text-xs">
                        <span class="font-semibold text-[#0f172a]">{{ currentRoleData.tableTitle }}</span>
                        <span class="text-[#64748b]">{{ currentRoleData.scopeLabel }}</span>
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

                      <div class="text-xs text-[#64748b]">
                        {{ currentRoleData.footerNote }}
                      </div>
                    </div>
                  </motion.div>
                </AnimatePresence>
              </div>
            </div>

            <!-- Part B: Clean CTT Metrics & FAQ Split -->
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-12 items-start pt-14 border-t border-[#e6eaf0]">
              <motion.div
                :initial="{ opacity: 0, y: 16 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="SPRING_ENTRANCE"
                class="lg:col-span-5 flex flex-col gap-6 min-w-0"
              >
                <div class="flex flex-col gap-2.5">
                  <h2 class="text-2xl sm:text-3xl font-semibold text-[#0f172a] leading-snug tracking-[-0.02em] m-0">
                    Chuẩn đo lường CTT và quy chế minh bạch
                  </h2>
                  <p class="text-sm text-[#475569] leading-relaxed m-0">
                    Mọi bài nộp sau ca thi được tự động quy đổi phổ điểm chữ A–F và đánh giá chất lượng câu hỏi theo phương pháp nhóm 27% của Kelley.
                  </p>
                </div>

                <!-- Clean Number Rows (No decorative boxes/icons) -->
                <div class="divide-y divide-[#eef2f6] border-t border-b border-[#eef2f6]">
                  <div class="py-4 flex items-baseline justify-between gap-4">
                    <span class="text-sm text-[#475569]">Độ khó đạt chuẩn (P)</span>
                    <span class="text-lg font-semibold text-[#1677ff] num">0,40 ≤ P &lt; 0,85</span>
                  </div>
                  <div class="py-4 flex items-baseline justify-between gap-4">
                    <span class="text-sm text-[#475569]">Độ phân cách tốt (D)</span>
                    <span class="text-lg font-semibold text-[#0f172a] num">D ≥ 0,30</span>
                  </div>
                  <div class="py-4 flex items-baseline justify-between gap-4">
                    <span class="text-sm text-[#475569]">Cảnh báo câu hỏi đảo chiều</span>
                    <span class="text-lg font-semibold num" style="color: #cf1322">D &lt; 0</span>
                  </div>
                </div>
              </motion.div>

              <motion.div
                :initial="{ opacity: 0, y: 16 }"
                :while-in-view="{ opacity: 1, y: 0 }"
                :transition="{ ...SPRING_ENTRANCE, delay: 0.08 }"
                class="lg:col-span-7 min-w-0"
              >
                <a-collapse v-model:activeKey="openFaqKey" accordion ghost class="landing-faq-collapse">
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
              </motion.div>
            </div>
          </div>
        </section>

        <!-- 6. CLOSING ARCHITECTURAL SCENE + UNIFIED DARK FOOTER (Symmetrical bookend to the Dark Hero) -->
        <section class="relative bg-[#060e1a] text-white overflow-hidden">
          <div class="absolute inset-0 pointer-events-none select-none" aria-hidden="true">
            <img
              :src="campusBg"
              alt=""
              class="w-full h-full object-cover object-right opacity-24"
            />
            <div
              class="absolute inset-0"
              style="background: linear-gradient(90deg, #060e1a 0%, #060e1a 42%, rgba(6, 14, 26, 0.72) 78%, rgba(6, 14, 26, 0.55) 100%);"
            />
          </div>

          <div class="relative z-10 max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 pt-20 pb-16">
            <motion.div
              :initial="{ opacity: 0, y: 18 }"
              :while-in-view="{ opacity: 1, y: 0 }"
              :transition="SPRING_ENTRANCE"
              class="max-w-xl flex flex-col gap-5"
            >
              <h2 class="text-3xl sm:text-4xl font-semibold text-white leading-[1.14] tracking-[-0.025em] m-0">
                Bắt đầu tổ chức kỳ thi trực tuyến trên EduGuard
              </h2>
              <p class="text-base text-slate-300 leading-relaxed m-0">
                Khởi tạo lớp học phần, nhập ngân hàng câu hỏi và giám sát phòng thi trực tiếp ngay trên trình duyệt.
              </p>
              <div class="flex flex-wrap items-center gap-4 pt-2">
                <motion.button
                  type="button"
                  :while-press="{ scale: 0.97 }"
                  :transition="SPRING_PRESS"
                  class="h-11 px-6 rounded-lg bg-white text-[#060e1a] hover:bg-slate-100 text-sm font-semibold border-0 cursor-pointer inline-flex items-center gap-2 transition-colors duration-150"
                  @click="router.push(auth.token ? dashboardRoute : '/register')"
                >
                  <span>{{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}</span>
                  <ArrowRightOutlined class="text-xs" />
                </motion.button>

                <router-link
                  v-if="!auth.token"
                  to="/login"
                  class="text-sm font-medium text-slate-300 hover:text-white transition-colors"
                >
                  Đã có tài khoản? Đăng nhập
                </router-link>
              </div>
            </motion.div>

            <!-- Quiet Unified Footer Bar -->
            <footer class="mt-20 pt-8 border-t border-white/10 flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 text-xs text-slate-400">
              <div class="flex items-center gap-3">
                <BrandMark :size="22" class="shrink-0" />
                <span class="font-semibold text-white text-sm">EduGuard</span>
                <span class="text-white/20">|</span>
                <span>Hệ thống Khảo thí &amp; Giám sát trực tuyến tích hợp AI</span>
              </div>

              <div class="flex items-center gap-5 flex-wrap">
                <a href="#san-pham" class="text-slate-400 hover:text-white transition-colors" @click.prevent="scrollToSection('#san-pham')">Sản phẩm</a>
                <a href="#cong-nghe" class="text-slate-400 hover:text-white transition-colors" @click.prevent="scrollToSection('#cong-nghe')">Công nghệ</a>
                <a href="#quy-trinh" class="text-slate-400 hover:text-white transition-colors" @click.prevent="scrollToSection('#quy-trinh')">Quy trình</a>
                <a href="#quy-che" class="text-slate-400 hover:text-white transition-colors" @click.prevent="scrollToSection('#quy-che')">Quy chế &amp; CTT</a>
              </div>
            </footer>
          </div>
        </section>
      </main>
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
  AudioOutlined,
  BarChartOutlined,
  CheckCircleOutlined,
  CheckCircleFilled,
  ClockCircleOutlined,
  PlusOutlined,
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
const isOverLightSection = ref(false)
const activeSection = ref<string>('san-pham')

const navLinks = [
  { id: 'san-pham', label: 'Sản phẩm' },
  { id: 'cong-nghe', label: 'Công nghệ' },
  { id: 'quy-trinh', label: 'Quy trình' },
  { id: 'quy-che', label: 'Quy chế & CTT' }
]

const scrollToTop = () => {
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

const scrollToSection = (selector: string) => {
  const target = document.querySelector(selector)
  if (!target) return
  const headerOffset = 76
  const top = target.getBoundingClientRect().top + window.scrollY - headerOffset
  window.scrollTo({ top: Math.max(0, top), behavior: 'smooth' })
}

const updateScrollSpy = () => {
  const y = window.scrollY || 0
  const techSection = document.getElementById('cong-nghe')
  // Transition navbar from dark translucent to clean white once user scrolls past dark hero horizon
  const switchPoint = techSection ? Math.max(520, techSection.offsetTop - 280) : 560
  isOverLightSection.value = y >= switchPoint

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
// INTERACTIVE PRODUCT CONSOLE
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

const activeStudioSubtitle = computed(() => {
  if (activePreview.value === 'exam') return 'Phòng thi thí sinh · Kiểm thử cảm biến AI trực tiếp'
  if (activePreview.value === 'proctor') return 'Tường máy ảnh giám thị · Điều hành ca thi trực tuyến'
  return 'Thống kê phổ điểm thang 4 · Chẩn đoán câu hỏi Kelley 27%'
})

// Playable 3-Question Mini Exam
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

// Interactive AI Scenario Tester
type AiScenarioKey = 'normal' | 'gaze' | 'speech' | 'tab'
const activeAiScenario = ref<AiScenarioKey>('normal')

const aiScenarios: { key: AiScenarioKey; label: string }[] = [
  { key: 'normal', label: 'Bình thường' },
  { key: 'gaze', label: 'Quay đầu / liếc mắt' },
  { key: 'speech', label: 'Phát hiện tiếng nói' },
  { key: 'tab', label: 'Chuyển thẻ' }
]

const aiScenarioMap: Record<
  AiScenarioKey,
  {
    statusLabel: string
    statusHex: string
    borderColor: string
    badgeHex: string
    severityText: string
    cameraCaption: string
    waveBars: number[]
    logTitle: string
    channel: string
    logDetail: string
    boxBorder: string
  }
> = {
  normal: {
    statusLabel: 'Ổn định',
    statusHex: '#389e0d',
    borderColor: '#dce4ef',
    badgeHex: '#95de64',
    severityText: 'Hợp lệ',
    cameraCaption: 'Face-API 128D · 1 khuôn mặt chính chủ',
    waveBars: [4, 5, 4, 6, 4, 5, 4],
    logTitle: 'Phiên thi tuân thủ quy chế',
    channel: '3 kênh hoạt động',
    logDetail: 'Khuôn mặt ổn định trước màn hình, tiếng gõ phím và nhấp chuột được bộ lọc 120–3400 Hz bỏ qua hoàn toàn.',
    boxBorder: '#d9f7be'
  },
  gaze: {
    statusLabel: 'Lưu ý mềm',
    statusHex: '#d46b08',
    borderColor: '#faad14',
    badgeHex: '#ffd666',
    severityText: 'Cảnh báo mềm',
    cameraCaption: 'MediaPipe · Phát hiện quay đầu khỏi màn hình',
    waveBars: [4, 5, 4, 5, 4, 4, 5],
    logTitle: 'Ghi nhận lưu ý hướng nhìn',
    channel: 'Kênh Ánh nhìn',
    logDetail: 'Hiển thị nhắc nhở nhẹ trên màn hình thí sinh và đánh dấu lên dòng thời gian để giám thị hậu kiểm, không tự động hủy bài.',
    boxBorder: '#ffe58f'
  },
  speech: {
    statusLabel: 'Phát hiện tiếng nói',
    statusHex: '#d46b08',
    borderColor: '#fa8c16',
    badgeHex: '#ffc069',
    severityText: 'Ghi âm vòng',
    cameraCaption: 'Adaptive VAD · Phát hiện năng lượng dải 120–3400 Hz',
    waveBars: [8, 14, 12, 16, 13, 10, 15],
    logTitle: 'Lưu đoạn âm thanh bằng chứng PCM (.wav)',
    channel: 'Kênh Âm thanh VAD',
    logDetail: 'Kích hoạt trong ~0,4 giây khi phát hiện tiếng nói trao đổi kéo dài, cắt đoạn đệm âm thanh vòng gửi về hồ sơ hậu kiểm.',
    boxBorder: '#ffd591'
  },
  tab: {
    statusLabel: 'Vi phạm nghiêm trọng',
    statusHex: '#cf1322',
    borderColor: '#ff4d4f',
    badgeHex: '#ff7875',
    severityText: 'Vi phạm cứng',
    cameraCaption: 'Browser Guard · Thí sinh vừa rời cửa sổ làm bài',
    waveBars: [4, 5, 4, 5, 4, 5, 4],
    logTitle: 'Chụp ảnh bằng chứng & cập nhật CRI',
    channel: 'Kênh Màn hình',
    logDetail: 'Lập tức ghi nhận sự vụ mức nghiêm trọng và đồng bộ cảnh báo lên Tường máy ảnh giám thị trong vòng 4 giây.',
    boxBorder: '#ffccc7'
  }
}

const activeScenarioData = computed(() => aiScenarioMap[activeAiScenario.value])

// Proctor Demo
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
  { grade: 'F', ratio: '10%', height: '22%', desc: 'Dưới 4,0' },
  { grade: 'D', ratio: '14%', height: '34%', desc: '4,0 – 5,4' },
  { grade: 'C', ratio: '24%', height: '58%', desc: '5,5 – 6,9' },
  { grade: 'B', ratio: '34%', height: '84%', desc: '7,0 – 8,4' },
  { grade: 'A', ratio: '18%', height: '46%', desc: '8,5 – 10' }
]
const selectedGradeBar = computed(
  () => scoreDistBars.find(b => b.grade === selectedGradeKey.value) || scoreDistBars[3]
)

const cttColumns = [
  { title: 'Câu hỏi mẫu', dataIndex: 'question', key: 'question' },
  { title: 'Độ khó (P)', dataIndex: 'p', key: 'p', align: 'right' as const, width: 100 },
  { title: 'Phân cách (D)', dataIndex: 'd', key: 'd', align: 'right' as const, width: 110 },
  { title: 'Đánh giá sư phạm', dataIndex: 'recommendation', key: 'recommendation', align: 'left' as const, width: 185 }
]

const cttRows = [
  { key: '1', question: 'Câu 08 · Ánh xạ bộ nhớ đệm', p: '0,64', d: '0,48', recommendation: 'Xuất sắc · Phân hóa cao', status: 'success' },
  { key: '2', question: 'Câu 14 · Đường ống lệnh CPU', p: '0,52', d: '0,35', recommendation: 'Đạt chuẩn đại học', status: 'default' },
  { key: '3', question: 'Câu 29 · Bù hai nhị phân', p: '0,22', d: '-0,12', recommendation: 'Đảo chiều · Cần kiểm tra', status: 'error' }
]

// =========================================================================
// EDITORIAL AI PILLARS & SPECTRUM
// =========================================================================
const aiPillars = [
  {
    num: '01',
    spec: 'Face-API 128D',
    title: 'Xác thực danh tính liên tục',
    description: 'Đối chiếu đặc trưng khuôn mặt 128 chiều với ảnh thẻ hồ sơ gốc ngay trên trình duyệt, cảnh báo tức thì khi vắng mặt hoặc có người thứ hai.'
  },
  {
    num: '02',
    spec: 'MediaPipe & Browser Guard',
    title: 'Ánh nhìn & khóa môi trường thi',
    description: 'Theo dõi hướng nhìn và góc quay đầu kéo dài, duy trì chế độ toàn màn hình, vô hiệu hóa chuột phải và chụp bằng chứng khi rời thẻ.'
  },
  {
    num: '03',
    spec: 'CRI & Biên bản A4',
    title: 'Hậu kiểm trước khi kết luận',
    description: 'Tổng hợp toàn bộ sự vụ theo chỉ số rủi ro CRI để giảng viên xem lại bằng chứng, miễn trừ cảnh báo nhầm, trừ 0/25/50% hoặc in biên bản A4.'
  }
]

const vadSpectrumBars = [
  { h: 22, inBand: false },
  { h: 18, inBand: false },
  { h: 28, inBand: false },
  { h: 48, inBand: true },
  { h: 72, inBand: true },
  { h: 90, inBand: true },
  { h: 66, inBand: true },
  { h: 84, inBand: true },
  { h: 96, inBand: true },
  { h: 76, inBand: true },
  { h: 88, inBand: true },
  { h: 64, inBand: true },
  { h: 52, inBand: true },
  { h: 38, inBand: true },
  { h: 24, inBand: false },
  { h: 20, inBand: false },
  { h: 26, inBand: false },
  { h: 16, inBand: false }
]

// =========================================================================
// INTERACTIVE 4-STEP WORKFLOW
// =========================================================================
const activeWorkflowIndex = ref(0)
const workflowSteps = [
  {
    title: 'Tổ chức lớp học phần & danh sách MSSV',
    description: 'Nhập danh sách sinh viên từ Excel hoặc chia sẻ mã lớp 6 ký tự; tự động liên kết tài khoản khớp MSSV.',
    image: teacherAnalytics,
    visualTitle: 'Quản lý lớp tín chỉ và phân công giảng viên',
    deliverables: [
      'Mã tham gia lớp 6 ký tự duy nhất cho từng học phần.',
      'Tự động đồng bộ đề thi và giám sát khi phân công giảng viên phụ trách.',
      'Tùy chọn khóa phòng thi theo đúng danh sách lớp tín chỉ.'
    ]
  },
  {
    title: 'Nhập đề Excel/Word hoặc sinh theo ma trận',
    description: 'Lưu câu hỏi vào ngân hàng theo môn học, rút ngẫu nhiên bộ đề không trùng lặp theo 3 mức độ.',
    image: teacherAnalytics,
    visualTitle: 'Ngân hàng câu hỏi và ma trận độ khó 3 mức',
    deliverables: [
      'Xáo trộn thứ tự câu hỏi và hoán vị phương án A, B, C, D cho từng thí sinh.',
      'Đính kèm hình ảnh minh họa trực tiếp ngay trong từng câu hỏi.',
      'Thiết lập giờ mở đề, thời gian trễ tối đa và ngưỡng cảnh báo AI.'
    ]
  },
  {
    title: 'Tổ chức thi & giám sát đa kênh trực tiếp',
    description: 'Thí sinh kiểm tra camera, micro và điểm danh trước khi vào bài; giám thị điều hành trên tường máy ảnh.',
    image: heroExamHall,
    visualTitle: 'Phòng thi trực tuyến và tường máy ảnh thời gian thực',
    deliverables: [
      'Tự động lưu bài liên tục và khôi phục nguyên trạng khi rớt mạng.',
      'Gửi nhắc nhở trực tiếp hoặc gia hạn thêm thời gian (+1 đến 120 phút).',
      'Đình chỉ thi tức thì với các trường hợp vi phạm quy chế nghiêm trọng.'
    ]
  },
  {
    title: 'Hậu kiểm minh bạch, in biên bản A4 & báo cáo CTT',
    description: 'Đối soát ảnh và âm thanh bằng chứng trên dòng thời gian CRI, chốt điểm cuối và đo lường chất lượng đề.',
    image: teacherAnalytics,
    visualTitle: 'Hậu kiểm dòng thời gian CRI & phân tích Kelley 27%',
    deliverables: [
      'Miễn trừ cảnh báo nhầm hoặc áp dụng mức trừ 0%, 25%, 50% theo quy chế.',
      'In trực tiếp Biên bản sự vụ vi phạm chuẩn khổ giấy A4.',
      'Xuất bảng điểm thang 10, điểm chữ A–F, GPA thang 4 và báo cáo CTT.'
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
    heading: 'Quản trị viên hệ thống',
    summary: 'Quản trị tài khoản, phân công lớp học phần cho giảng viên và kiểm soát vòng đời tệp bằng chứng đa phương tiện.',
    points: [
      'Tạo, phân quyền, khóa/mở khóa và đặt lại mật khẩu đạt chuẩn bảo mật mạnh cho mọi tài khoản.',
      'Phân công giảng viên phụ trách lớp học phần và giám sát toàn bộ đề thi, nhật ký vi phạm hệ thống.',
      'Thống kê và dọn dẹp ảnh, âm thanh bằng chứng quá hạn trên lưu trữ đám mây mà vẫn bảo toàn điểm số.'
    ],
    tableTitle: 'Ma trận phân quyền Quản trị viên',
    scopeLabel: 'Phạm vi toàn hệ thống',
    rows: [
      { key: 'a1', module: 'Quản trị tài khoản & vai trò', scope: 'Toàn hệ thống', status: 'Toàn quyền', tagColor: 'blue' },
      { key: 'a2', module: 'Lớp học phần, đề thi & giám sát', scope: 'Tất cả giảng viên', status: 'Toàn quyền', tagColor: 'blue' },
      { key: 'a3', module: 'Dọn dẹp tệp bằng chứng quá hạn', scope: 'Kho lưu trữ media', status: 'Chủ động / Tự động', tagColor: 'success' }
    ],
    footerNote: 'Tài khoản quản trị không thể tự đăng ký công khai và luôn được bảo vệ khỏi việc tự hạ quyền.'
  },
  teacher: {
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
.landing-faq-collapse :deep(.ant-collapse-item) {
  border-bottom: 1px solid #eef2f6 !important;
}

.landing-faq-panel :deep(.ant-collapse-header) {
  font-weight: 600;
  color: #0f172a;
  font-size: 14px;
  padding: 16px 4px !important;
}

.landing-faq-panel :deep(.ant-collapse-content-box) {
  padding: 0 4px 18px 28px !important;
}
</style>
