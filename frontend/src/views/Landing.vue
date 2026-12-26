<template>
  <div class="landing-root min-h-screen bg-white text-[#0f172a]">
    <!-- 1. STICKY FROSTED WHITE ENTERPRISE NAVBAR -->
    <header
      class="sticky top-0 z-40 h-16 bg-white/92 backdrop-blur-md border-b border-[#f0f0f0] transition-shadow duration-200"
      :class="isScrolled ? 'shadow-xs' : ''"
    >
      <div class="max-w-[1200px] mx-auto h-full px-4 sm:px-6 lg:px-8 flex items-center justify-between gap-4">
        <!-- Brand -->
        <button
          type="button"
          class="flex items-center gap-2.5 bg-transparent border-0 p-0 cursor-pointer shrink-0 focus-visible:outline-2 focus-visible:outline-[#1677ff] rounded-md"
          @click="scrollToTop"
        >
          <BrandMark :size="30" class="shrink-0" />
          <span class="text-[17px] font-bold tracking-tight text-[#0f172a] whitespace-nowrap">
            EduGuard
          </span>
        </button>

        <!-- Desktop Anchor Links -->
        <nav class="hidden md:flex items-center gap-7" aria-label="Điều hướng trang chủ">
          <a
            v-for="item in navLinks"
            :key="item.href"
            :href="item.href"
            class="text-sm font-medium text-[#475569] hover:text-[#1677ff] transition-colors duration-150 whitespace-nowrap"
            @click.prevent="scrollToSection(item.href)"
          >
            {{ item.label }}
          </a>
        </nav>

        <!-- Right CTA -->
        <div class="flex items-center gap-2.5 shrink-0">
          <template v-if="auth.token">
            <a-button type="primary" @click="router.push(dashboardRoute)">
              {{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}
              <template #icon><ArrowRightOutlined /></template>
            </a-button>
          </template>

          <template v-else>
            <a-button
              type="text"
              class="!hidden sm:!inline-flex !font-medium !text-[#334155] hover:!text-[#1677ff]"
              @click="router.push('/login')"
            >
              Đăng nhập
            </a-button>
            <a-button type="primary" @click="router.push('/register')">
              Bắt đầu ngay
            </a-button>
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
      :width="280"
      title="EduGuard"
    >
      <div class="flex flex-col gap-1">
        <a
          v-for="item in navLinks"
          :key="item.href"
          :href="item.href"
          class="px-3 py-2.5 rounded-lg text-sm font-medium text-[#334155] hover:bg-[#f5f8ff] hover:text-[#1677ff] transition-colors"
          @click.prevent="isMobileDrawerOpen = false; scrollToSection(item.href)"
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
      <!-- 2. HERO SECTION (Crisp Light-First Editorial Split — Fits 1280x800 Above the Fold) -->
      <section class="relative overflow-hidden bg-white hero-surface border-b border-[#f0f0f0]">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-12 sm:py-16 lg:py-20">
          <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-12 items-center">
            <!-- Left Value Proposition (6 cols) -->
            <div class="lg:col-span-6 flex flex-col gap-6 min-w-0">
              <div class="inline-flex items-center gap-2 w-fit px-3 py-1 rounded-full bg-[#e6f4ff] border border-[#91caff] text-[#0958d9] text-xs font-medium">
                <SafetyCertificateOutlined />
                <span>Hệ thống khảo thí và giám sát trực tuyến chuẩn đại học</span>
              </div>

              <h1 class="text-3xl sm:text-4xl lg:text-[46px] font-bold text-[#0f172a] leading-[1.15] tracking-[-0.025em] m-0 break-words">
                Thi trực tuyến minh bạch với giám sát AI đa kênh
              </h1>

              <p class="text-base sm:text-[17px] text-[#475569] leading-relaxed m-0 max-w-[52ch]">
                Quản lý lớp học phần, sinh đề từ ngân hàng câu hỏi theo ma trận, phát hiện gian lận ngay trên trình duyệt và tự động phân tích độ tin cậy đề thi theo phương pháp Kelley 27%.
              </p>

              <div class="flex flex-wrap items-center gap-3 pt-1">
                <a-button
                  type="primary"
                  size="large"
                  class="!h-11 !px-6 !font-medium"
                  @click="router.push(auth.token ? dashboardRoute : '/register')"
                >
                  {{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
                  <template #icon><ArrowRightOutlined /></template>
                </a-button>

                <a-button
                  size="large"
                  class="!h-11 !px-5 !font-medium !text-[#1f2937]"
                  @click="scrollToSection('#mo-phong')"
                >
                  <template #icon><PlayCircleOutlined /></template>
                  Xem mô phỏng thực tế
                </a-button>
              </div>

              <!-- 3 Factual Engineering Pillars -->
              <div class="grid grid-cols-3 gap-4 pt-6 border-t border-[#f0f0f0]">
                <div class="flex flex-col gap-1">
                  <span class="text-lg sm:text-xl font-bold text-[#0f172a] num">0 cài đặt</span>
                  <span class="text-xs text-[#64748b] leading-snug">Chạy trực tiếp trên trình duyệt</span>
                </div>
                <div class="flex flex-col gap-1">
                  <span class="text-lg sm:text-xl font-bold text-[#1677ff] num">3 kênh AI</span>
                  <span class="text-xs text-[#64748b] leading-snug">Khuôn mặt, ánh nhìn &amp; âm thanh</span>
                </div>
                <div class="flex flex-col gap-1">
                  <span class="text-lg sm:text-xl font-bold text-[#0f172a] num">Kelley 27%</span>
                  <span class="text-xs text-[#64748b] leading-snug">Tự động đo độ khó &amp; phân cách</span>
                </div>
              </div>
            </div>

            <!-- Right Editorial Product Visual Stage (6 cols) -->
            <div class="lg:col-span-6 min-w-0">
              <div class="relative">
                <!-- Main Framed Editorial Photograph -->
                <div class="rounded-2xl overflow-hidden border border-[#e2e8f0] bg-[#0f172a] shadow-lg shadow-slate-900/8 aspect-[16/11]">
                  <img
                    :src="heroExamHall"
                    alt="Sinh viên đại học tập trung làm bài thi trực tuyến trên hệ thống EduGuard"
                    fetchpriority="high"
                    class="w-full h-full object-cover object-center block"
                  />
                </div>

                <!-- Floating Telemetry Card: Biometric Verification -->
                <div class="hidden sm:flex items-center gap-3 bg-white/95 backdrop-blur-md border border-[#e5e7eb] rounded-xl px-3.5 py-2.5 shadow-md shadow-slate-900/8 absolute -bottom-5 left-4 max-w-[270px]">
                  <div class="w-10 h-10 rounded-lg overflow-hidden border border-[#e5e7eb] shrink-0 bg-[#0f172a]">
                    <img
                      :src="studentWebcam"
                      alt="Khung xác thực sinh trắc thí sinh"
                      class="w-full h-full object-cover object-top block"
                    />
                  </div>
                  <div class="min-w-0">
                    <div class="text-xs font-semibold text-[#0f172a] flex items-center gap-1.5">
                      <CheckCircleFilled style="color: #52c41a" />
                      <span class="truncate">Đã xác thực danh tính</span>
                    </div>
                    <div class="text-[11px] text-[#64748b] mt-0.5 truncate">
                      Face-API 128D · Khớp ảnh thẻ gốc
                    </div>
                  </div>
                </div>

                <!-- Floating Telemetry Pill: Top-Right Multi-Channel Guard -->
                <div class="hidden sm:flex items-center gap-2.5 bg-[#001529]/92 backdrop-blur-md text-white border border-white/15 rounded-xl px-3.5 py-2 shadow-md absolute top-4 right-4">
                  <div
                    class="w-7 h-7 rounded-lg flex items-center justify-center shrink-0 text-sm"
                    style="background-color: rgba(22, 119, 255, 0.25); color: #69b1ff"
                  >
                    <AudioOutlined />
                  </div>
                  <div class="leading-tight">
                    <div class="text-xs font-semibold text-white">Bộ lọc thoại VAD 120–3400 Hz</div>
                    <div class="text-[11px] text-slate-300 mt-0.5">Loại tạp âm bàn phím &amp; chuột</div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- 3. INTERACTIVE PRODUCT SHOWCASE (#mo-phong) -->
      <section id="mo-phong" class="bg-[#f7f9fc] border-b border-[#f0f0f0] py-16 lg:py-22">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-8">
          <div class="flex flex-col md:flex-row md:items-end justify-between gap-4">
            <div class="flex flex-col gap-2 max-w-2xl">
              <span class="text-sm font-semibold text-[#1677ff]">Trải nghiệm trực tiếp</span>
              <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                Ba không gian vận hành cốt lõi trên cùng một nền tảng
              </h2>
              <p class="text-sm sm:text-[15px] text-[#64748b] m-0">
                Chuyển đổi giữa từng phân hệ bên dưới để tương tác trực tiếp với giao diện thi, tường camera giám thị và báo cáo phân tích câu hỏi.
              </p>
            </div>

            <div class="overflow-x-auto shrink-0">
              <a-segmented
                v-model:value="activePreview"
                :options="previewSegmentOptions"
                size="large"
              />
            </div>
          </div>

          <!-- Unified Clean Showcase Container (Zero Nested Card Clutter) -->
          <div class="bg-white rounded-2xl border border-[#e5e7eb] shadow-xs overflow-hidden">
            <Transition name="landing-fade" mode="out-in">
              <!-- TAB 1: STUDENT EXAM TAKING -->
              <div v-if="activePreview === 'exam'" key="exam" class="grid grid-cols-1 lg:grid-cols-12">
                <!-- Left Question Area -->
                <div class="lg:col-span-8 p-6 sm:p-8 flex flex-col justify-between gap-6 lg:border-r border-[#f0f0f0] min-w-0">
                  <div class="flex flex-col gap-5">
                    <div class="flex flex-wrap items-center justify-between gap-3 pb-4 border-b border-[#f0f0f0]">
                      <div>
                        <div class="text-xs text-[#64748b]">Học phần Kiến trúc máy tính · Ca thi mẫu</div>
                        <h3 class="text-base font-semibold text-[#0f172a] mt-0.5 mb-0">Câu hỏi 14 / 40</h3>
                      </div>

                      <div class="flex items-center gap-2 flex-wrap">
                        <a-tag color="success" class="!m-0">
                          <template #icon><CheckCircleOutlined /></template>
                          {{ selectedAnswer ? `Đã tự động lưu đáp án ${selectedAnswer}` : 'Tự động lưu đang bật' }}
                        </a-tag>
                        <a-tag color="blue" class="!m-0 num !font-semibold !px-2.5">
                          <template #icon><ClockCircleOutlined /></template>
                          {{ formattedTimeLeft }}
                        </a-tag>
                      </div>
                    </div>

                    <p class="text-[15px] font-medium text-[#0f172a] leading-relaxed m-0">
                      Trong bộ nhớ đệm của bộ xử lý, kỹ thuật ánh xạ nào cho phép một khối từ bộ nhớ chính nạp vào bất kỳ dòng nào trong một tập hợp dòng xác định?
                    </p>

                    <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
                      <button
                        v-for="opt in sampleQuestionOptions"
                        :key="opt.key"
                        type="button"
                        class="w-full text-left p-3.5 rounded-xl border transition-colors duration-150 cursor-pointer flex items-start gap-3 focus-visible:outline-2 focus-visible:outline-[#1677ff]"
                        :class="selectedAnswer === opt.key
                          ? 'border-[#1677ff] bg-[#e6f4ff]/65'
                          : 'border-[#e5e7eb] bg-white hover:border-[#91caff] hover:bg-[#fafcff]'"
                        @click="selectedAnswer = opt.key"
                      >
                        <span
                          class="w-6 h-6 rounded-md text-xs font-semibold flex items-center justify-center shrink-0 transition-colors duration-150"
                          :class="selectedAnswer === opt.key ? 'bg-[#1677ff] text-white' : 'bg-[#f1f5f9] text-[#334155]'"
                        >
                          {{ opt.key }}
                        </span>
                        <span class="text-sm text-[#1e293b] leading-snug">{{ opt.text }}</span>
                      </button>
                    </div>
                  </div>

                  <div class="pt-4 border-t border-[#f0f0f0] flex flex-wrap items-center justify-between gap-2 text-xs text-[#64748b]">
                    <span>Nhấn chọn phương án A, B, C hoặc D để thử cơ chế tự động lưu bài</span>
                    <span class="num font-medium text-[#0f172a]">Chế độ toàn màn hình · Vô hiệu hóa chuột phải</span>
                  </div>
                </div>

                <!-- Right Live AI Proctoring Panel -->
                <div class="lg:col-span-4 p-6 bg-[#fafafa] flex flex-col justify-between gap-5 border-t lg:border-t-0 border-[#f0f0f0] min-w-0">
                  <div class="flex flex-col gap-3">
                    <div class="flex items-center justify-between text-xs">
                      <span class="font-semibold text-[#0f172a]">Khung giám sát sinh trắc</span>
                      <a-badge status="success" text="Đang hoạt động" />
                    </div>

                    <div class="relative rounded-xl overflow-hidden border border-[#e5e7eb] bg-[#0f172a] aspect-[4/3]">
                      <img
                        :src="studentWebcam"
                        alt="Hình ảnh camera giám sát thí sinh trong phòng thi"
                        class="w-full h-full object-cover object-top block"
                      />
                      <div class="absolute bottom-2 inset-x-2 px-2.5 py-1.5 rounded-lg bg-[#001529]/80 backdrop-blur-xs text-[11px] text-white flex items-center justify-between">
                        <span>Đối chiếu ảnh thẻ gốc</span>
                        <span class="num font-semibold text-[#95de64]">Hợp lệ</span>
                      </div>
                    </div>
                  </div>

                  <div class="divide-y divide-[#eceef2] border-t border-[#eceef2] text-xs">
                    <div class="py-2.5 flex items-center justify-between gap-2">
                      <span class="text-[#64748b]">Nhận diện khuôn mặt</span>
                      <span class="font-medium text-[#0f172a]">1 khuôn mặt chính chủ</span>
                    </div>
                    <div class="py-2.5 flex items-center justify-between gap-2">
                      <span class="text-[#64748b]">Hướng nhìn (MediaPipe)</span>
                      <span class="font-medium text-[#0f172a]">Tập trung màn hình</span>
                    </div>
                    <div class="py-2.5 flex items-center justify-between gap-2">
                      <span class="text-[#64748b]">Âm thanh (VAD 120–3400Hz)</span>
                      <a-badge status="success" text="Yên tĩnh" />
                    </div>
                  </div>
                </div>
              </div>

              <!-- TAB 2: PROCTOR LIVE WALL -->
              <div v-else-if="activePreview === 'proctor'" key="proctor" class="p-6 sm:p-8 flex flex-col gap-6">
                <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-4 border-b border-[#f0f0f0]">
                  <div>
                    <div class="text-xs text-[#64748b]">Tường máy ảnh trực tiếp · Cập nhật trạng thái định kỳ</div>
                    <h3 class="text-base font-semibold text-[#0f172a] mt-0.5 mb-0">Phòng giám sát ca thi trực tuyến</h3>
                  </div>
                  <div class="flex items-center gap-2 flex-wrap">
                    <a-tag color="blue" class="!m-0">Tự động làm mới: Bật</a-tag>
                    <a-tag color="warning" class="!m-0">Hỗ trợ gia hạn &amp; nhắc nhở tức thì</a-tag>
                  </div>
                </div>

                <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                  <!-- Live Slot 1 (Interactive Extend Time) -->
                  <div class="rounded-xl border border-[#e5e7eb] bg-[#fafafa] p-4 flex flex-col gap-3">
                    <div class="flex items-center justify-between gap-2">
                      <div class="min-w-0">
                        <div class="text-sm font-semibold text-[#0f172a] truncate">Thí sinh mẫu 01</div>
                        <div class="text-xs text-[#64748b] num">Tiến độ: 32 / 40 câu</div>
                      </div>
                      <a-tag color="success" class="!m-0 shrink-0">Ổn định</a-tag>
                    </div>
                    <div class="aspect-[16/10] rounded-lg overflow-hidden border border-[#e5e7eb] bg-[#0f172a]">
                      <img :src="studentWebcam" alt="Ảnh thu nhỏ giám sát thí sinh 01" class="w-full h-full object-cover object-top block" />
                    </div>
                    <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                      <span class="text-[#475569] num">Còn lại: <strong>{{ 24 + demoExtraMinutes }} phút</strong></span>
                      <a-button type="primary" size="small" @click="demoExtraMinutes += 10">
                        <template #icon><PlusOutlined /></template>
                        Gia hạn +10p
                      </a-button>
                    </div>
                  </div>

                  <!-- Live Slot 2 (Interactive Warning Dispatch) -->
                  <div class="rounded-xl border border-[#ffe58f] bg-[#fffbe6]/60 p-4 flex flex-col justify-between gap-3">
                    <div class="flex items-center justify-between gap-2">
                      <div class="min-w-0">
                        <div class="text-sm font-semibold text-[#0f172a] truncate">Thí sinh mẫu 02</div>
                        <div class="text-xs text-[#64748b] num">Tiến độ: 26 / 40 câu</div>
                      </div>
                      <a-tag color="warning" class="!m-0 shrink-0">1 cảnh báo</a-tag>
                    </div>

                    <div class="rounded-lg border border-[#ffe58f] bg-white p-3 flex flex-col gap-1.5 text-xs">
                      <div class="flex items-center justify-between font-medium text-[#0f172a]">
                        <span>Phát hiện rời thẻ trình duyệt</span>
                        <span class="num text-[#64748b]">08:18</span>
                      </div>
                      <p class="text-[#64748b] leading-relaxed m-0">
                        Ảnh chụp màn hình đã lưu tự động về hồ sơ hậu kiểm. Giám thị có thể nhắc nhở trực tiếp mà không làm gián đoạn bài làm.
                      </p>
                    </div>

                    <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                      <span class="text-[#64748b]">{{ demoWarningSent ? 'Đã gửi thông báo nhắc nhở' : 'Chờ giám thị xử lý' }}</span>
                      <a-button
                        size="small"
                        :type="demoWarningSent ? 'default' : 'primary'"
                        :ghost="!demoWarningSent"
                        @click="demoWarningSent = !demoWarningSent"
                      >
                        {{ demoWarningSent ? 'Đã nhắc nhở' : 'Gửi nhắc nhở' }}
                      </a-button>
                    </div>
                  </div>

                  <!-- Live Slot 3 -->
                  <div class="rounded-xl border border-[#e5e7eb] bg-[#fafafa] p-4 flex flex-col gap-3">
                    <div class="flex items-center justify-between gap-2">
                      <div class="min-w-0">
                        <div class="text-sm font-semibold text-[#0f172a] truncate">Thí sinh mẫu 03</div>
                        <div class="text-xs text-[#64748b] num">Tiến độ: 29 / 40 câu</div>
                      </div>
                      <a-tag color="blue" class="!m-0 shrink-0">Khôi phục phiên</a-tag>
                    </div>
                    <div class="aspect-[16/10] rounded-lg overflow-hidden border border-[#e5e7eb] bg-[#0f172a]">
                      <img :src="studentWebcamFemale" alt="Ảnh thu nhỏ giám sát thí sinh 03" class="w-full h-full object-cover object-top block" />
                    </div>
                    <div class="flex items-center justify-between gap-2 pt-1 text-xs">
                      <span class="text-[#475569]">Đáp án tự động đồng bộ</span>
                      <a-badge status="processing" text="Đang làm bài" />
                    </div>
                  </div>
                </div>
              </div>

              <!-- TAB 3: CTT PSYCHOMETRICS -->
              <div v-else key="ctt" class="p-6 sm:p-8 flex flex-col gap-6">
                <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-2 pb-4 border-b border-[#f0f0f0]">
                  <div>
                    <div class="text-xs text-[#64748b]">Phân tích câu hỏi chuẩn lý thuyết khảo thí cổ điển (CTT)</div>
                    <h3 class="text-base font-semibold text-[#0f172a] mt-0.5 mb-0">Báo cáo độ khó (P), độ phân cách (D) và phổ điểm lớp</h3>
                  </div>
                  <a-tag color="blue" class="!m-0 w-fit">Tính theo điểm thô gốc Kelley 27%</a-tag>
                </div>

                <div class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-end">
                  <!-- Bar Chart -->
                  <div class="lg:col-span-5 flex flex-col gap-3 min-w-0">
                    <div class="flex items-center justify-between text-xs">
                      <span class="font-semibold text-[#0f172a]">Phổ điểm chữ minh họa (Thang điểm 4)</span>
                      <span class="text-[#64748b]">Quy đổi A – F</span>
                    </div>
                    <div class="h-44 pt-5 px-4 pb-3 rounded-xl border border-[#e5e7eb] bg-[#fafafa] flex items-end justify-between gap-3">
                      <div
                        v-for="bar in scoreDistBars"
                        :key="bar.grade"
                        class="flex-1 flex flex-col items-center gap-1.5 h-full justify-end"
                      >
                        <span class="num text-[11px] font-medium text-[#475569]">{{ bar.ratio }}</span>
                        <div
                          class="w-full max-w-[38px] rounded-t-md transition-colors duration-150"
                          :style="{
                            height: bar.height,
                            backgroundColor: bar.highlight ? '#1677ff' : '#cbd5e1'
                          }"
                        />
                        <span class="text-xs font-semibold text-[#0f172a]">{{ bar.grade }}</span>
                      </div>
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
                          <span class="num text-[#334155]">{{ record.p }}</span>
                        </template>
                        <template v-else-if="column.key === 'd'">
                          <span
                            class="num font-semibold"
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
              </div>
            </Transition>
          </div>
        </div>
      </section>

      <!-- 4. CORE CAPABILITIES 3x2 ARCHITECTURAL GRID (#tinh-nang) -->
      <section id="tinh-nang" class="bg-white border-b border-[#f0f0f0] py-16 lg:py-22">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-10">
          <div class="flex flex-col gap-2 max-w-2xl">
            <span class="text-sm font-semibold text-[#1677ff]">Năng lực hệ thống</span>
            <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
              Thiết kế khép kín cho quy trình khảo thí hiện đại
            </h2>
            <p class="text-sm sm:text-[15px] text-[#64748b] m-0">
              Từ chuẩn bị ngân hàng đề, giám sát thời gian thực cho đến hậu kiểm minh bạch và xuất biên bản chuẩn quy chế.
            </p>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
            <div
              v-for="feature in coreFeatures"
              :key="feature.title"
              class="rounded-xl border border-[#eaeef4] bg-white p-6 flex flex-col gap-3.5 hover:border-[#91caff] hover:shadow-sm transition-[border-color,box-shadow] duration-200"
            >
              <div
                class="w-11 h-11 rounded-xl flex items-center justify-center text-xl shrink-0"
                :style="{ backgroundColor: feature.bg, color: feature.color }"
              >
                <component :is="feature.icon" />
              </div>
              <h3 class="text-base font-semibold text-[#0f172a] m-0">
                {{ feature.title }}
              </h3>
              <p class="text-sm text-[#475569] leading-relaxed m-0">
                {{ feature.description }}
              </p>
            </div>
          </div>
        </div>
      </section>

      <!-- 5. WORKFLOW & EDITORIAL SPLIT (#quy-trinh) -->
      <section id="quy-trinh" class="bg-[#f7f9fc] border-b border-[#f0f0f0] py-16 lg:py-22">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8">
          <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-12 items-center">
            <!-- Left Editorial Image (5 cols) -->
            <div class="lg:col-span-5 min-w-0 flex flex-col gap-4">
              <div class="rounded-2xl overflow-hidden border border-[#e2e8f0] bg-[#0f172a] shadow-sm aspect-[4/3]">
                <img
                  :src="teacherAnalytics"
                  alt="Giảng viên phân tích dữ liệu phổ điểm và hậu kiểm bằng chứng trên EduGuard"
                  class="w-full h-full object-cover object-center block"
                />
              </div>

              <div class="rounded-xl border border-[#e5e7eb] bg-white px-4 py-3.5 flex items-center justify-between gap-3">
                <div class="flex items-center gap-3 min-w-0">
                  <div
                    class="w-9 h-9 rounded-lg flex items-center justify-center shrink-0 text-base"
                    style="background-color: #e6f4ff; color: #1677ff"
                  >
                    <FileProtectOutlined />
                  </div>
                  <div class="min-w-0">
                    <div class="text-sm font-semibold text-[#0f172a] truncate">Hậu kiểm trước khi kết luận</div>
                    <div class="text-xs text-[#64748b] truncate">Miễn trừ cảnh báo nhầm · Xuất biên bản A4</div>
                  </div>
                </div>
                <a-tag color="blue" class="!m-0 shrink-0">Minh bạch</a-tag>
              </div>
            </div>

            <!-- Right 4-Step Operational Timeline (7 cols) -->
            <div class="lg:col-span-7 min-w-0 flex flex-col gap-6">
              <div class="flex flex-col gap-2">
                <span class="text-sm font-semibold text-[#1677ff]">Quy trình 4 bước</span>
                <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                  Vận hành gọn gàng từ lúc tạo lớp tới khi chốt điểm
                </h2>
              </div>

              <div class="flex flex-col gap-4">
                <div
                  v-for="(step, idx) in workflowSteps"
                  :key="step.title"
                  class="rounded-xl border border-[#eaeef4] bg-white p-4 sm:p-5 flex items-start gap-4"
                >
                  <div
                    class="w-9 h-9 rounded-lg flex items-center justify-center font-bold text-sm shrink-0 num"
                    style="background-color: #e6f4ff; color: #1677ff"
                  >
                    0{{ idx + 1 }}
                  </div>
                  <div class="min-w-0">
                    <h3 class="text-[15px] font-semibold text-[#0f172a] m-0">{{ step.title }}</h3>
                    <p class="text-sm text-[#475569] leading-relaxed mt-1 mb-0">{{ step.description }}</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- 6. 3-ROLE INSTITUTIONAL WORKSPACE (#phan-quyen) -->
      <section id="phan-quyen" class="bg-white border-b border-[#f0f0f0] py-16 lg:py-22">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 flex flex-col gap-8">
          <div class="flex flex-col md:flex-row md:items-end justify-between gap-4">
            <div class="flex flex-col gap-2 max-w-2xl">
              <span class="text-sm font-semibold text-[#1677ff]">Phân quyền RBAC chặt chẽ</span>
              <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                Phân tách rõ vai trò quản trị, giảng dạy và dự thi
              </h2>
              <p class="text-sm sm:text-[15px] text-[#64748b] m-0">
                Xác thực JWT và kiểm tra quyền sở hữu dữ liệu tại máy chủ trên mọi yêu cầu API, ngăn chặn tuyệt đối việc truy cập chéo.
              </p>
            </div>

            <a-segmented
              v-model:value="activeRole"
              :options="roleSegmentedOptions"
              size="large"
              class="self-start shrink-0"
            />
          </div>

          <div class="rounded-2xl border border-[#e5e7eb] bg-white overflow-hidden shadow-xs">
            <Transition name="landing-fade" mode="out-in">
              <div :key="activeRole" class="grid grid-cols-1 lg:grid-cols-12">
                <!-- Left Role Capabilities -->
                <div class="lg:col-span-5 p-6 sm:p-8 flex flex-col gap-5 lg:border-r border-[#f0f0f0] min-w-0">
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

                <!-- Right Structured Role Permissions Table -->
                <div class="lg:col-span-7 p-6 sm:p-8 bg-[#fafafa] flex flex-col justify-between gap-4 border-t lg:border-t-0 border-[#f0f0f0] min-w-0">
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
              </div>
            </Transition>
          </div>
        </div>
      </section>

      <!-- 7. REGULATIONS, CTT STANDARDS & FAQ (#quy-che) -->
      <section id="quy-che" class="bg-[#f7f9fc] border-b border-[#f0f0f0] py-16 lg:py-22">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8">
          <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 items-start">
            <!-- Left CTT Standards & Privacy Commitment (5 cols) -->
            <div class="lg:col-span-5 flex flex-col gap-5 min-w-0">
              <div class="flex flex-col gap-2">
                <span class="text-sm font-semibold text-[#1677ff]">Quy chế &amp; chuẩn khảo thí</span>
                <h2 class="text-2xl sm:text-3xl font-bold text-[#0f172a] tracking-[-0.02em] m-0">
                  Minh bạch tiêu chuẩn đánh giá và quyền riêng tư
                </h2>
                <p class="text-sm text-[#64748b] leading-relaxed m-0">
                  Thí sinh xác nhận đồng thuận trước khi bật máy ảnh/micro. Hệ thống chỉ ghi nhận sự vụ khi phát sinh bất thường và tự động tính chỉ số CTT sau ca thi.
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
            </div>

            <!-- Right FAQ Accordion (7 cols) -->
            <div class="lg:col-span-7 min-w-0">
              <div class="rounded-2xl border border-[#e5e7eb] bg-white p-4 sm:p-6 shadow-xs">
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
            </div>
          </div>
        </div>
      </section>

      <!-- 8. CLOSING DARK NAVY CTA BANNER -->
      <section class="bg-white py-14 lg:py-20">
        <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8">
          <div class="relative overflow-hidden rounded-2xl bg-[#001529] text-white px-6 sm:px-10 lg:px-14 py-12 sm:py-14">
            <img
              :src="campusBg"
              alt=""
              aria-hidden="true"
              class="absolute inset-0 w-full h-full object-cover object-center opacity-25 select-none pointer-events-none"
            />
            <div
              aria-hidden="true"
              class="absolute inset-0 bg-gradient-to-r from-[#001529]/95 via-[#001529]/82 to-[#001529]/65 pointer-events-none"
            />

            <div class="relative z-10 flex flex-col lg:flex-row lg:items-center justify-between gap-6">
              <div class="flex flex-col gap-2.5 max-w-xl">
                <h2 class="text-2xl sm:text-3xl font-bold text-white tracking-[-0.02em] m-0">
                  Sẵn sàng tổ chức kỳ thi trực tuyến trên EduGuard?
                </h2>
                <p class="text-sm sm:text-base text-slate-200/90 leading-relaxed m-0">
                  Khởi tạo tài khoản trong vài giây, tạo lớp học phần và trải nghiệm toàn bộ quy trình giám sát AI ngay trên trình duyệt.
                </p>
              </div>

              <div class="flex flex-wrap items-center gap-3 shrink-0">
                <a-button
                  type="primary"
                  size="large"
                  class="!h-11 !px-6 !font-medium"
                  @click="router.push(auth.token ? dashboardRoute : '/register')"
                >
                  {{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
                  <template #icon><ArrowRightOutlined /></template>
                </a-button>

                <a-button
                  v-if="!auth.token"
                  ghost
                  size="large"
                  class="!h-11 !px-5 !text-white !border-white/35 hover:!border-white hover:!text-white"
                  @click="router.push('/login')"
                >
                  Đăng nhập
                </a-button>
              </div>
            </div>
          </div>
        </div>
      </section>
    </main>

    <!-- 9. CLEAN ENTERPRISE FOOTER -->
    <footer class="bg-[#fafafa] border-t border-[#f0f0f0]">
      <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-8 flex flex-col sm:flex-row items-center justify-between gap-4 text-xs text-[#64748b]">
        <div class="flex items-center gap-2.5">
          <BrandMark :size="24" class="shrink-0" />
          <span class="font-semibold text-sm text-[#0f172a]">EduGuard</span>
          <span class="text-[#cbd5e1]">|</span>
          <span>Hệ thống Khảo thí &amp; Giám sát trực tuyến tích hợp AI</span>
        </div>

        <div class="flex items-center gap-5 flex-wrap justify-center">
          <a href="#tinh-nang" class="text-[#475569] hover:text-[#1677ff] transition-colors" @click.prevent="scrollToSection('#tinh-nang')">
            Tính năng
          </a>
          <a href="#phan-quyen" class="text-[#475569] hover:text-[#1677ff] transition-colors" @click.prevent="scrollToSection('#phan-quyen')">
            Phân quyền
          </a>
          <a href="#quy-che" class="text-[#475569] hover:text-[#1677ff] transition-colors" @click.prevent="scrollToSection('#quy-che')">
            Quy chế &amp; CTT
          </a>
          <router-link to="/login" class="text-[#475569] hover:text-[#1677ff] transition-colors">
            Đăng nhập
          </router-link>
        </div>
      </div>
    </footer>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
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
  PlusOutlined
} from '@ant-design/icons-vue'
import { useAuthStore } from '../stores/auth'
import BrandMark from '../components/BrandMark.vue'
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

const navLinks = [
  { label: 'Mô phỏng', href: '#mo-phong' },
  { label: 'Tính năng', href: '#tinh-nang' },
  { label: 'Quy trình', href: '#quy-trinh' },
  { label: 'Phân quyền', href: '#phan-quyen' },
  { label: 'Quy chế & CTT', href: '#quy-che' }
]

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

const onScroll = () => {
  isScrolled.value = window.scrollY > 10
}

// =========================================================================
// INTERACTIVE SHOWCASE STATE
// =========================================================================
type PreviewTab = 'exam' | 'proctor' | 'ctt'
const activePreview = ref<PreviewTab>('exam')

const previewSegmentOptions = [
  { value: 'exam', label: 'Phòng thi thí sinh' },
  { value: 'proctor', label: 'Giám sát trực tiếp' },
  { value: 'ctt', label: 'Phân tích đề CTT' }
]

const selectedAnswer = ref<string>('C')
const sampleQuestionOptions = [
  { key: 'A', text: 'Ánh xạ trực tiếp' },
  { key: 'B', text: 'Ánh xạ liên kết hoàn toàn' },
  { key: 'C', text: 'Ánh xạ liên kết tập hợp' },
  { key: 'D', text: 'Ánh xạ phân trang ảo' }
]

const demoExtraMinutes = ref(0)
const demoWarningSent = ref(false)

// Live countdown ticker for realistic exam room preview
const secondsLeft = ref(24 * 60 + 18)
let countdownTimer: ReturnType<typeof setInterval> | null = null

const formattedTimeLeft = computed(() => {
  const m = Math.floor(secondsLeft.value / 60)
  const s = secondsLeft.value % 60
  return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`
})

onMounted(() => {
  window.addEventListener('scroll', onScroll, { passive: true })
  countdownTimer = setInterval(() => {
    secondsLeft.value = secondsLeft.value > 60 ? secondsLeft.value - 1 : 24 * 60 + 18
  }, 1000)
})

onUnmounted(() => {
  window.removeEventListener('scroll', onScroll)
  if (countdownTimer) clearInterval(countdownTimer)
})

const scoreDistBars = [
  { grade: 'F', ratio: '10%', height: '22%', highlight: false },
  { grade: 'D', ratio: '14%', height: '34%', highlight: false },
  { grade: 'C', ratio: '24%', height: '58%', highlight: false },
  { grade: 'B', ratio: '34%', height: '84%', highlight: true },
  { grade: 'A', ratio: '18%', height: '46%', highlight: false }
]

const cttColumns = [
  { title: 'Câu hỏi mẫu', dataIndex: 'question', key: 'question' },
  { title: 'Độ khó (P)', dataIndex: 'p', key: 'p', align: 'right' as const, width: 100 },
  { title: 'Phân cách (D)', dataIndex: 'd', key: 'd', align: 'right' as const, width: 115 },
  { title: 'Đánh giá sư phạm', dataIndex: 'recommendation', key: 'recommendation', align: 'left' as const, width: 185 }
]

const cttRows = [
  {
    key: '1',
    question: 'Câu 08 · Ánh xạ bộ nhớ đệm',
    p: '0,64',
    d: '0,48',
    recommendation: 'Xuất sắc · Phân hóa cao',
    status: 'success'
  },
  {
    key: '2',
    question: 'Câu 14 · Đường ống lệnh CPU',
    p: '0,52',
    d: '0,35',
    recommendation: 'Đạt chuẩn đại học',
    status: 'default'
  },
  {
    key: '3',
    question: 'Câu 29 · Bù hai nhị phân',
    p: '0,22',
    d: '-0,12',
    recommendation: 'Đảo chiều · Cần kiểm tra',
    status: 'error'
  }
]

// =========================================================================
// 6 CORE FEATURES
// =========================================================================
const coreFeatures = [
  {
    title: 'Xác thực khuôn mặt 128D',
    description: 'Đối chiếu khuôn mặt thí sinh với ảnh thẻ hồ sơ bằng Face-API.js ngay trên trình duyệt, cảnh báo khi vắng mặt hoặc có nhiều người trong khung hình.',
    icon: SafetyCertificateOutlined,
    bg: '#e6f4ff',
    color: '#1677ff'
  },
  {
    title: 'Theo dõi ánh nhìn & khóa màn hình',
    description: 'MediaPipe phát hiện quay đầu và liếc mắt kéo dài; duy trì toàn màn hình, vô hiệu hóa chuột phải và chụp bằng chứng khi chuyển thẻ.',
    icon: EyeOutlined,
    bg: '#e6fffb',
    color: '#08979c'
  },
  {
    title: 'Nhận diện giọng nói thông minh VAD',
    description: 'Bộ lọc dải tần thoại 120–3400 Hz loại bỏ tiếng gõ phím, nhấp chuột và tự động lưu đoạn ghi âm vòng bằng chứng khi phát hiện trao đổi.',
    icon: AudioOutlined,
    bg: '#fff7e6',
    color: '#d46b08'
  },
  {
    title: 'Ngân hàng câu hỏi & sinh đề ma trận',
    description: 'Nhập nhanh hàng loạt câu hỏi từ Excel hoặc Word, phân loại theo môn học, chủ đề và rút ngẫu nhiên bộ đề không trùng lặp theo 3 mức độ.',
    icon: DatabaseOutlined,
    bg: '#f6ffed',
    color: '#389e0d'
  },
  {
    title: 'Hậu kiểm dòng thời gian & biên bản A4',
    description: 'Phân tách cảnh báo mềm và vi phạm nghiêm trọng theo chỉ số CRI, cho phép miễn trừ lỗi nhầm, trừ 0/25/50% và in biên bản chuẩn A4.',
    icon: FileProtectOutlined,
    bg: '#fff1f0',
    color: '#cf1322'
  },
  {
    title: 'Phân tích chất lượng đề thi CTT',
    description: 'Tự động tính độ khó P, độ phân cách D theo nhóm 27% Kelley trên điểm thô gốc và nhận diện phương án nhiễu vô hiệu sau ca thi.',
    icon: BarChartOutlined,
    bg: '#f0f5ff',
    color: '#2f54eb'
  }
]

// =========================================================================
// 4-STEP WORKFLOW
// =========================================================================
const workflowSteps = [
  {
    title: 'Khởi tạo lớp học phần và danh sách sinh viên',
    description: 'Nhập danh sách MSSV từ bảng tính hoặc chia sẻ mã tham gia lớp 6 ký tự. Tự động liên kết tài khoản khi sinh viên đăng ký.'
  },
  {
    title: 'Xây dựng đề thi & cấu hình quy chế phòng thi',
    description: 'Nhập câu hỏi từ Excel/Word hoặc sinh đề theo ma trận từ ngân hàng. Thiết lập giờ mở đề, đảo câu, đảo đáp án và ngưỡng cảnh báo.'
  },
  {
    title: 'Tổ chức thi và giám sát trực tiếp đa kênh',
    description: 'Thí sinh kiểm tra camera, micro và điểm danh khuôn mặt trước khi vào bài. Giám thị theo dõi tường camera, nhắc nhở hoặc gia hạn tức thì.'
  },
  {
    title: 'Hậu kiểm minh bạch, xuất biên bản & báo cáo CTT',
    description: 'Rà soát ảnh và âm thanh bằng chứng trên dòng thời gian, chốt điểm cuối cùng, xuất bảng điểm Excel và đánh giá chất lượng từng câu hỏi.'
  }
]

// =========================================================================
// 3-ROLE RBAC SWITCHER
// =========================================================================
type SystemRole = 'admin' | 'teacher' | 'student'
const activeRole = ref<SystemRole>('teacher')

const roleSegmentedOptions = [
  { value: 'admin', label: 'Quản trị viên' },
  { value: 'teacher', label: 'Giảng viên' },
  { value: 'student', label: 'Sinh viên' }
]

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
      'Tạo, phân quyền, khóa/mở khóa và đặt lại mật khẩu đạt chuẩn bảo mật cho mọi tài khoản.',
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
.hero-surface {
  background-image:
    radial-gradient(circle at 82% 18%, rgba(22, 119, 255, 0.08) 0%, rgba(22, 119, 255, 0) 46%),
    radial-gradient(#e2e8f0 1px, transparent 1px);
  background-size: 100% 100%, 28px 28px;
}

.landing-fade-enter-active,
.landing-fade-leave-active {
  transition: opacity 0.18s ease, transform 0.18s ease;
}

.landing-fade-enter-from {
  opacity: 0;
  transform: translateY(6px);
}

.landing-fade-leave-to {
  opacity: 0;
  transform: translateY(-4px);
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
  .landing-fade-enter-active,
  .landing-fade-leave-active {
    transition: none;
  }
}
</style>
