<template>
  <a-layout class="min-h-screen !bg-[#f5f5f5] text-slate-900 overflow-x-clip">

    <!-- 1. Ant Design Dark Enterprise Navigation + Hairline Scroll Progress -->
    <a-layout-header
      class="sticky top-0 z-40 !h-auto !p-0 !leading-normal !bg-[#001529]/95 backdrop-blur-md !text-white border-b border-white/10 transition-shadow duration-200"
      :class="isScrolled ? 'shadow-md shadow-black/25' : ''"
    >
      <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between gap-4">
        <!-- Brand Wordmark -->
        <button
          @click="switchMainTab('hub')"
          type="button"
          class="flex items-center gap-2.5 shrink-0 cursor-pointer text-left bg-transparent border-0 p-0 focus-visible:outline-white"
        >
          <BrandMark :size="34" class="shrink-0 shadow-sm shadow-black/25 rounded-[9px]" />
          <span class="font-semibold text-[17px] tracking-tight text-white whitespace-nowrap">EduGuard</span>
        </button>

        <!-- Primary Navigation Links -->
        <nav class="hidden md:flex items-center h-full gap-6" aria-label="Điều hướng chính">
          <button
            @click="switchMainTab('hub')"
            type="button"
            class="h-full text-sm font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap bg-transparent border-0 border-b-2 px-1"
            :class="activeTab === 'hub' ? 'border-[#1677ff] !text-white' : 'border-transparent !text-slate-300 hover:!text-white'"
          >
            Tổng quan
          </button>
          <button
            @click="switchMainTab('guide')"
            type="button"
            class="h-full text-sm font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap bg-transparent border-0 border-b-2 px-1"
            :class="activeTab === 'guide' ? 'border-[#1677ff] !text-white' : 'border-transparent !text-slate-300 hover:!text-white'"
          >
            Quy chế và CTT
          </button>
        </nav>

        <!-- Auth Actions -->
        <div class="flex items-center gap-2.5 shrink-0">
          <template v-if="auth.token">
            <a-button type="primary" @click="router.push(dashboardRoute)">
              {{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}
            </a-button>
          </template>

          <template v-else>
            <a-button
              type="text"
              class="!hidden sm:!inline-flex !text-slate-200 hover:!text-white hover:!bg-white/10"
              @click="router.push('/login')"
            >
              Đăng nhập
            </a-button>
            <a-button type="primary" @click="router.push('/register')">
              Tạo tài khoản
            </a-button>
          </template>

          <a-button
            type="text"
            class="md:!hidden !text-slate-200 hover:!text-white hover:!bg-white/10"
            aria-label="Mở trình đơn điều hướng"
            @click="isMobileMenuOpen = !isMobileMenuOpen"
          >
            <template #icon>
              <MenuOutlined v-if="!isMobileMenuOpen" />
              <CloseOutlined v-else />
            </template>
          </a-button>
        </div>
      </div>

      <!-- Hairline Scroll Progress Bar -->
      <div class="h-[2px] w-full bg-white/10 overflow-hidden" aria-hidden="true">
        <div
          ref="scrollProgressRef"
          class="h-full w-full origin-left bg-[#1677ff] will-change-transform"
          style="transform: scaleX(0);"
        ></div>
      </div>

      <!-- Mobile Menu -->
      <div v-if="isMobileMenuOpen" class="md:hidden bg-[#001529] border-t border-white/10 px-4 py-3 space-y-1">
        <button
          @click="switchMainTab('hub'); isMobileMenuOpen = false"
          type="button"
          class="w-full text-left px-3 py-2 text-sm font-medium !text-white hover:bg-white/10 rounded-md cursor-pointer bg-transparent border-0"
        >
          Tổng quan
        </button>
        <button
          @click="switchMainTab('guide'); isMobileMenuOpen = false"
          type="button"
          class="w-full text-left px-3 py-2 text-sm font-medium !text-white hover:bg-white/10 rounded-md cursor-pointer bg-transparent border-0"
        >
          Quy chế và CTT
        </button>
        <router-link
          v-if="!auth.token"
          to="/login"
          @click="isMobileMenuOpen = false"
          class="block px-3 py-2 text-sm font-medium !text-slate-300 hover:!text-white border-t border-white/10 mt-2 pt-3"
        >
          Đăng nhập
        </router-link>
      </div>
    </a-layout-header>

    <!-- MAIN CONTENT -->
    <a-layout-content class="w-full flex-1">

      <!-- ======================================================== -->
      <!-- TAB 1: LANDING HUB                                       -->
      <!-- ======================================================== -->
      <div v-if="activeTab === 'hub'">

        <!-- SECTION 1: HERO BANNER WITH REAL EDITORIAL PHOTO -->
        <section class="relative overflow-hidden bg-[#001529]">
          <img
            :src="heroExamHall"
            alt="Sinh viên đại học làm bài thi trực tuyến tập trung trên máy tính tại thư viện hiện đại"
            fetchpriority="high"
            class="absolute inset-0 w-full h-full object-cover object-[68%_center] select-none pointer-events-none"
          />
          <div
            aria-hidden="true"
            class="absolute inset-0 bg-gradient-to-r from-[#001529]/88 via-[#001529]/68 via-48% to-[#001529]/18 pointer-events-none"
          ></div>
          <div
            aria-hidden="true"
            class="absolute inset-x-0 bottom-0 h-24 bg-gradient-to-t from-[#001529]/50 to-transparent pointer-events-none"
          ></div>

          <div class="relative z-10 max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-14 sm:py-20 lg:py-24">
            <div class="max-w-[590px] space-y-6">
              <a-tag color="blue" class="!px-3 !py-1 !text-xs !font-medium !bg-[#1677ff]/20 !border-[#1677ff]/40 !text-blue-100">
                <template #icon><SafetyCertificateOutlined /></template>
                Nền tảng khảo thí &amp; giám sát trực tuyến
              </a-tag>

              <h1 class="landing-display text-3xl sm:text-5xl font-semibold text-white leading-[1.14] tracking-[-0.02em] m-0">
                Thi trực tuyến chuẩn khảo thí đại học
              </h1>

              <p class="hero-in-1 text-base sm:text-[17px] text-slate-100/90 leading-relaxed max-w-[50ch] m-0">
                Tổ chức phòng thi theo lớp học phần, sinh đề từ ngân hàng câu hỏi theo ma trận, giám sát đa kênh ngay trên trình duyệt và phân tích chất lượng đề thi chuẩn Kelley 27%.
              </p>

              <div class="hero-in-2 pt-1">
                <a-space :size="12" wrap>
                  <a-button
                    type="primary"
                    size="large"
                    data-primary-action
                    @click="router.push(auth.token ? dashboardRoute : '/register')"
                  >
                    {{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
                    <template #icon><ArrowRightOutlined /></template>
                  </a-button>

                  <a-button
                    ghost
                    size="large"
                    class="!text-white !border-white/40 hover:!border-white hover:!text-white"
                    @click="switchMainTab('guide')"
                  >
                    <template #icon><ReadOutlined /></template>
                    Xem quy chế và CTT
                  </a-button>
                </a-space>
              </div>

              <!-- 3-Column Metrics Strip using Ant Statistic -->
              <div class="hero-in-3 pt-6 border-t border-white/20 max-w-[460px]">
                <a-row :gutter="[24, 16]">
                  <a-col :span="8">
                    <a-statistic
                      title="Phân quyền"
                      value="3 vai trò"
                      :value-style="{ color: '#ffffff', fontSize: '20px', fontWeight: 600 }"
                      class="hero-stat"
                    />
                    <span class="text-xs text-slate-300 block mt-0.5">Quản trị · GV · SV</span>
                  </a-col>
                  <a-col :span="8">
                    <a-statistic
                      title="Giám sát"
                      value="3 kênh"
                      :value-style="{ color: '#ffffff', fontSize: '20px', fontWeight: 600 }"
                      class="hero-stat"
                    />
                    <span class="text-xs text-slate-300 block mt-0.5">Khuôn mặt · Màn hình · Mic</span>
                  </a-col>
                  <a-col :span="8">
                    <a-statistic
                      title="Triển khai"
                      value="0 cài đặt"
                      :value-style="{ color: '#ffffff', fontSize: '20px', fontWeight: 600 }"
                      class="hero-stat"
                    />
                    <span class="text-xs text-slate-300 block mt-0.5">Chạy trình duyệt</span>
                  </a-col>
                </a-row>
              </div>
            </div>
          </div>
        </section>

        <!-- SECTION 2: INTERACTIVE PRODUCT PREVIEW WITH ANT TABS -->
        <section class="bg-[#f5f5f5] border-t border-slate-200">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-12 lg:py-16 space-y-6">
            <div class="flex flex-col md:flex-row md:items-end justify-between gap-3">
              <div class="space-y-1.5">
                <a-tag color="blue">Trải nghiệm trực tiếp</a-tag>
                <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em] m-0">
                  Không gian khảo thí thực tế trên trình duyệt
                </h2>
              </div>
              <p class="text-sm text-slate-500 m-0">
                Chọn từng màn hình bên dưới để thao tác thử như trong ca thi thật.
              </p>
            </div>

            <a-card
              data-thesis
              class="shadow-sm overflow-hidden"
              :bordered="true"
              :body-style="{ padding: 0 }"
            >
              <!-- Product Bar Header -->
              <div class="px-4 sm:px-6 pt-3 bg-white border-b border-slate-200 flex flex-col lg:flex-row lg:items-center justify-between gap-3">
                <div class="flex items-center gap-2.5 pb-1 lg:pb-3">
                  <BrandMark :size="24" class="shrink-0" />
                  <span class="text-sm font-semibold text-slate-800">Không gian khảo thí EduGuard</span>
                  <a-divider type="vertical" class="hidden sm:inline-block" />
                  <span class="hidden sm:inline text-xs text-slate-500">Chuyển thẻ để xem từng phân hệ</span>
                </div>

                <a-tabs
                  v-model:activeKey="activePreview"
                  class="landing-preview-tabs"
                >
                  <a-tab-pane key="exam">
                    <template #tab>
                      <span class="inline-flex items-center gap-1.5">
                        <LaptopOutlined />
                        <span>Phòng thi sinh viên</span>
                      </span>
                    </template>
                  </a-tab-pane>
                  <a-tab-pane key="proctor">
                    <template #tab>
                      <span class="inline-flex items-center gap-1.5">
                        <VideoCameraOutlined />
                        <span>Tường máy ảnh giám thị</span>
                      </span>
                    </template>
                  </a-tab-pane>
                  <a-tab-pane key="ctt">
                    <template #tab>
                      <span class="inline-flex items-center gap-1.5">
                        <BarChartOutlined />
                        <span>Phân tích đề CTT</span>
                      </span>
                    </template>
                  </a-tab-pane>
                </a-tabs>
              </div>

              <!-- Interactive Preview Body -->
              <Transition name="view-fade" mode="out-in">

                <!-- VIEW 1: REAL EXAM TAKING ROOM WITH REAL PHOTO WEBCAM -->
                <div v-if="activePreview === 'exam'" key="exam">
                  <a-row :gutter="0">
                    <!-- Left: Clickable Real Exam Question -->
                    <a-col :xs="24" :lg="16" class="p-6 sm:p-8 bg-white lg:border-r border-slate-200 space-y-6">
                      <div class="flex flex-wrap items-center justify-between gap-3 pb-4 border-b border-slate-100">
                        <div>
                          <span class="text-xs font-medium text-slate-500 block">Giữa kỳ Kiến trúc máy tính · Lớp CNTT 17-07</span>
                          <h3 class="text-base font-semibold text-slate-900 mt-0.5 mb-0">Câu 14 trên 40</h3>
                        </div>
                        <a-space :size="8" wrap>
                          <a-tag color="success" class="!m-0">
                            <template #icon><CheckCircleOutlined /></template>
                            {{ selectedAnswer ? 'Đã tự động lưu đáp án ' + selectedAnswer : 'Tự động lưu đang bật' }}
                          </a-tag>
                          <a-tag color="blue" class="!m-0 num !font-semibold !text-sm !px-3 !py-0.5">
                            <template #icon><ClockCircleOutlined /></template>
                            {{ formattedTimeLeft }}
                          </a-tag>
                        </a-space>
                      </div>

                      <div class="space-y-4">
                        <p class="text-[15px] font-medium text-slate-900 leading-relaxed m-0">
                          Trong bộ nhớ đệm của bộ xử lý, kỹ thuật ánh xạ nào cho phép một khối từ bộ nhớ chính có thể nạp vào bất kỳ dòng nào trong một tập hợp dòng xác định?
                        </p>

                        <a-row :gutter="[12, 12]">
                          <a-col
                            v-for="opt in sampleQuestionOptions"
                            :key="opt.key"
                            :xs="24"
                            :sm="12"
                          >
                            <button
                              @click="selectedAnswer = opt.key"
                              type="button"
                              class="w-full text-left p-3.5 rounded-lg border transition-colors duration-150 cursor-pointer flex items-start gap-3"
                              :class="selectedAnswer === opt.key
                                ? 'border-[#1677ff] bg-[#e6f4ff]/70'
                                : 'border-slate-200 bg-white hover:border-[#1677ff]/50 hover:bg-slate-50'"
                            >
                              <span
                                class="w-6 h-6 rounded text-xs font-semibold flex items-center justify-center shrink-0 transition-colors duration-150"
                                :class="selectedAnswer === opt.key ? 'bg-[#1677ff] text-white' : 'bg-slate-100 text-slate-700'"
                              >
                                {{ opt.key }}
                              </span>
                              <span class="text-sm text-slate-800 leading-snug">{{ opt.text }}</span>
                            </button>
                          </a-col>
                        </a-row>
                      </div>

                      <div class="pt-2 flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500">
                        <span>Thử bấm chọn phương án A, B, C hoặc D ở trên</span>
                        <span class="num font-medium text-slate-700">Đã trả lời: 14 / 40 câu</span>
                      </div>
                    </a-col>

                    <!-- Right: Real Photographic Webcam Monitoring Sidebar -->
                    <a-col :xs="24" :lg="8" class="p-6 bg-[#fafafa] flex flex-col justify-between gap-5 border-t lg:border-t-0 border-slate-200">
                      <div class="space-y-3">
                        <div class="flex items-center justify-between text-xs">
                          <span class="font-semibold text-slate-800">Máy ảnh giám sát trực tiếp</span>
                          <a-badge status="processing" text="Đang xác thực" />
                        </div>

                        <!-- Real Student Webcam Photograph -->
                        <div class="relative rounded-lg overflow-hidden border border-slate-200 bg-slate-900 aspect-[4/3]">
                          <img
                            :src="studentWebcam"
                            alt="Hình ảnh máy ảnh trực tiếp của thí sinh ngồi ngay ngắn làm bài thi"
                            class="w-full h-full object-cover object-center"
                          />
                          <div class="absolute inset-0 flex items-center justify-center -translate-y-3 pointer-events-none" aria-hidden="true">
                            <div class="w-28 h-32 relative">
                              <span class="absolute top-0 left-0 w-3.5 h-3.5 border-t-2 border-l-2 border-white/90 rounded-tl-sm"></span>
                              <span class="absolute top-0 right-0 w-3.5 h-3.5 border-t-2 border-r-2 border-white/90 rounded-tr-sm"></span>
                              <span class="absolute bottom-0 left-0 w-3.5 h-3.5 border-b-2 border-l-2 border-white/90 rounded-bl-sm"></span>
                              <span class="absolute bottom-0 right-0 w-3.5 h-3.5 border-b-2 border-r-2 border-white/90 rounded-br-sm"></span>
                            </div>
                          </div>
                          <div class="absolute bottom-2 inset-x-2 px-2.5 py-1.5 rounded-md bg-slate-950/75 backdrop-blur-sm text-[11px] text-white flex items-center justify-between">
                            <span>Khớp ảnh hồ sơ gốc</span>
                            <span class="num font-medium text-emerald-300">d = 0,24</span>
                          </div>
                        </div>
                      </div>

                      <!-- Telemetry Rows -->
                      <div class="divide-y divide-slate-200 border-t border-slate-200 text-xs">
                        <div class="py-2.5 flex items-center justify-between">
                          <span class="text-slate-500">Nhận diện khuôn mặt</span>
                          <span class="font-medium text-slate-900">1 khuôn mặt hợp lệ</span>
                        </div>
                        <div class="py-2.5 flex items-center justify-between">
                          <span class="text-slate-500">Chia sẻ toàn màn hình</span>
                          <a-badge status="success" text="Đang kích hoạt" />
                        </div>
                        <div class="py-2.5 flex items-center justify-between">
                          <span class="text-slate-500">Âm thanh môi trường</span>
                          <span class="font-medium text-slate-900">Ổn định</span>
                        </div>
                      </div>
                    </a-col>
                  </a-row>
                </div>

                <!-- VIEW 2: PROCTOR LIVE WALL + INTERACTIVE TIME EXTENSION -->
                <div v-else-if="activePreview === 'proctor'" key="proctor" class="p-6 sm:p-8 bg-white space-y-6">
                  <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-4 border-b border-slate-100">
                    <div>
                      <span class="text-xs font-medium text-slate-500 block">Tường máy ảnh trực tiếp · Cập nhật ảnh thu nhỏ mỗi 15 giây</span>
                      <h3 class="text-base font-semibold text-slate-900 mt-0.5 mb-0">Ca thi Giữa kỳ Kiến trúc máy tính (36 thí sinh)</h3>
                    </div>
                    <a-space :size="8" wrap>
                      <a-tag color="default" class="!m-0 num">Đang thi: 34</a-tag>
                      <a-tag color="warning" class="!m-0 num">Cần lưu ý: 1</a-tag>
                    </a-space>
                  </div>

                  <a-row :gutter="[16, 16]">
                    <!-- Card 1: Real webcam thumbnail + Interactive +10p extend button -->
                    <a-col :xs="24" :md="8">
                      <a-card size="small" class="h-full bg-[#fafafa]" :bordered="true">
                        <div class="space-y-3">
                          <div class="flex items-center justify-between gap-2">
                            <div>
                              <div class="text-sm font-semibold text-slate-900">Nguyễn Mạnh Điềm</div>
                              <div class="text-xs text-slate-500 num">1771020152</div>
                            </div>
                            <a-tag color="success" class="!m-0">Ổn định</a-tag>
                          </div>
                          <div class="aspect-[16/10] rounded-md overflow-hidden border border-slate-200 bg-slate-900">
                            <img :src="studentWebcam" alt="Ảnh giám sát trực tiếp của thí sinh" class="w-full h-full object-cover" />
                          </div>
                          <div class="flex items-center justify-between gap-2 text-xs pt-1">
                            <span class="text-slate-600 num">Tiến độ: 32/40 · Còn {{ 24 + demoExtraMinutes }}p</span>
                            <a-button type="primary" size="small" @click="demoExtraMinutes += 10">
                              <template #icon><PlusOutlined /></template>
                              10 phút
                            </a-button>
                          </div>
                        </div>
                      </a-card>
                    </a-col>

                    <!-- Card 2: Flagged warning student -->
                    <a-col :xs="24" :md="8">
                      <a-card size="small" class="h-full !border-amber-300 !bg-amber-50/30" :bordered="true">
                        <div class="flex flex-col justify-between h-full space-y-3">
                          <div class="flex items-center justify-between gap-2">
                            <div>
                              <div class="text-sm font-semibold text-slate-900">Trần Quốc Bảo</div>
                              <div class="text-xs text-slate-500 num">1771020118</div>
                            </div>
                            <a-tag color="warning" class="!m-0">1 cảnh báo</a-tag>
                          </div>
                          <div class="rounded-md border border-amber-200 bg-white p-3 space-y-2 text-xs">
                            <div class="flex items-center justify-between">
                              <span class="font-medium text-slate-800">Rời cửa sổ làm bài</span>
                              <span class="num text-slate-500">08:18:10</span>
                            </div>
                            <p class="text-slate-600 leading-relaxed m-0">
                              Đã chụp ảnh màn hình lưu lên kho S3. Chờ giảng viên hậu kiểm hoặc gửi nhắc nhở.
                            </p>
                          </div>
                          <div class="flex items-center justify-between text-xs pt-1">
                            <span class="text-slate-600 num">Tiến độ: 26/40 · CRI 15%</span>
                            <span class="font-medium text-[#1677ff]">Đã gửi nhắc nhở</span>
                          </div>
                        </div>
                      </a-card>
                    </a-col>

                    <!-- Card 3: Extended time student with real female student webcam -->
                    <a-col :xs="24" :md="8">
                      <a-card size="small" class="h-full bg-[#fafafa]" :bordered="true">
                        <div class="space-y-3">
                          <div class="flex items-center justify-between gap-2">
                            <div>
                              <div class="text-sm font-semibold text-slate-900">Lê Thị Thu Hà</div>
                              <div class="text-xs text-slate-500 num">1771020145</div>
                            </div>
                            <a-tag color="blue" class="!m-0">+15p gia hạn</a-tag>
                          </div>
                          <div class="aspect-[16/10] rounded-md overflow-hidden border border-slate-200 bg-slate-900">
                            <img :src="studentWebcamFemale" alt="Ảnh giám sát trực tiếp của thí sinh Lê Thị Thu Hà" class="w-full h-full object-cover object-top" />
                          </div>
                          <div class="flex items-center justify-between text-xs pt-1">
                            <span class="text-slate-600 num">Tiến độ: 29/40 · Khôi phục bài</span>
                            <a-badge status="success" text="Đang làm bài" />
                          </div>
                        </div>
                      </a-card>
                    </a-col>
                  </a-row>
                </div>

                <!-- VIEW 3: CTT ITEM ANALYSIS PANEL WITH ANT STATISTIC & TABLE -->
                <div v-else key="ctt" class="p-6 sm:p-8 bg-white space-y-6">
                  <a-row :gutter="[16, 16]" class="pb-5 border-b border-slate-100">
                    <a-col :xs="12" :sm="6">
                      <a-statistic title="Điểm trung bình" value="7,42" />
                    </a-col>
                    <a-col :xs="12" :sm="6">
                      <a-statistic title="Trung vị" value="7,50" />
                    </a-col>
                    <a-col :xs="12" :sm="6">
                      <a-statistic title="Độ lệch chuẩn" value="1,18" />
                    </a-col>
                    <a-col :xs="12" :sm="6">
                      <a-statistic
                        title="Tỷ lệ đạt (≥ 4,0)"
                        value="88,9%"
                        :value-style="{ color: '#1677ff' }"
                      />
                    </a-col>
                  </a-row>

                  <a-row :gutter="[24, 24]" align="bottom">
                    <!-- Score Distribution Chart -->
                    <a-col :xs="24" :lg="10">
                      <div class="space-y-3">
                        <div class="flex items-center justify-between text-xs">
                          <span class="font-semibold text-slate-800">Phổ điểm chữ lớp học phần</span>
                          <span class="text-slate-500">36 bài nộp</span>
                        </div>
                        <div class="h-36 pt-4 px-3 pb-2 rounded-lg border border-slate-200 bg-[#fafafa] flex items-end justify-between gap-3">
                          <div
                            v-for="bar in scoreDistBars"
                            :key="bar.grade"
                            class="flex-1 flex flex-col items-center gap-1.5 h-full justify-end"
                          >
                            <span class="num text-[11px] font-medium text-slate-600">{{ bar.count }}</span>
                            <div
                              class="w-full rounded-t transition-colors duration-150"
                              :class="bar.highlight ? 'bg-[#1677ff]' : 'bg-slate-300'"
                              :style="{ height: bar.height }"
                            ></div>
                            <span class="text-xs font-semibold text-slate-700">{{ bar.grade }}</span>
                          </div>
                        </div>
                      </div>
                    </a-col>

                    <!-- Item Analysis Ant Table (Kelley 27%) -->
                    <a-col :xs="24" :lg="14">
                      <a-table
                        :columns="cttColumns"
                        :data-source="cttRows"
                        :pagination="false"
                        size="small"
                        bordered
                        row-key="key"
                      >
                        <template #bodyCell="{ column, record }">
                          <template v-if="column.key === 'p'">
                            <span class="num text-slate-700">{{ record.p }}</span>
                          </template>
                          <template v-else-if="column.key === 'd'">
                            <span
                              class="num font-semibold"
                              :class="record.status === 'success' ? 'text-emerald-600' : (record.status === 'error' ? 'text-rose-600' : 'text-slate-800')"
                            >
                              {{ record.d }}
                            </span>
                          </template>
                          <template v-else-if="column.key === 'recommendation'">
                            <a-tag
                              :color="record.status === 'success' ? 'success' : (record.status === 'error' ? 'error' : 'default')"
                              class="!m-0"
                            >
                              {{ record.recommendation }}
                            </a-tag>
                          </template>
                        </template>
                      </a-table>
                    </a-col>
                  </a-row>
                </div>

              </Transition>
            </a-card>
          </div>
        </section>

        <!-- SECTION 3: EDITORIAL FEATURE SPLIT #1 — GIÁM SÁT ĐA KÊNH & HẬU KIỂM MINH BẠCH -->
        <section class="bg-white border-t border-slate-200">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-24">
            <a-row :gutter="[48, 32]" align="middle">
              <!-- Copy -->
              <a-col :xs="24" :lg="10">
                <div v-reveal class="reveal-item space-y-5">
                  <a-tag color="blue">Giám sát đa kênh và hậu kiểm</a-tag>
                  <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em] leading-snug m-0">
                    Cảnh báo rõ bằng chứng, giảng viên toàn quyền kết luận
                  </h2>
                  <p class="text-[15px] text-slate-600 leading-relaxed m-0">
                    Thay vì tự động hủy bài gây phạt nhầm khi ánh sáng thay đổi, EduGuard phân tách vi phạm thành hai cấp độ, lưu ảnh và đoạn ghi âm ngắn lên kho đối tượng chuẩn S3 để giảng viên rà soát trên dòng thời gian.
                  </p>

                  <a-divider class="!my-4" />

                  <ul class="space-y-3 list-none p-0 m-0">
                    <li class="flex items-start gap-2.5 text-sm text-slate-700">
                      <CheckCircleFilled class="text-[#1677ff] mt-1 shrink-0" />
                      <span><strong>Nhận diện khuôn mặt 128 chiều trên trình duyệt:</strong> Đối chiếu ảnh hồ sơ gốc theo ngưỡng Euclid nhỏ hơn 0,50, phát hiện mất mặt hoặc có người thứ hai.</span>
                    </li>
                    <li class="flex items-start gap-2.5 text-sm text-slate-700">
                      <CheckCircleFilled class="text-[#1677ff] mt-1 shrink-0" />
                      <span><strong>Chụp màn hình rời thẻ và bộ đệm âm thanh vòng:</strong> Chỉ ghi nhận khi phát sinh bất thường, minh bạch quyền riêng tư trước khi vào phòng thi.</span>
                    </li>
                    <li class="flex items-start gap-2.5 text-sm text-slate-700">
                      <CheckCircleFilled class="text-[#1677ff] mt-1 shrink-0" />
                      <span><strong>Hậu kiểm linh hoạt:</strong> Miễn trừ cảnh báo nhầm, áp dụng trừ 0%, 25% hoặc 50% trên điểm thô gốc và xuất biên bản sự vụ mẫu A4.</span>
                    </li>
                  </ul>
                </div>
              </a-col>

              <!-- Real Photo + CRI Timeline Card -->
              <a-col :xs="24" :lg="14">
                <div v-reveal="{ delay: 90 }" class="reveal-item">
                  <a-card class="shadow-sm overflow-hidden" :bordered="true" :body-style="{ padding: 0 }">
                    <a-row :gutter="0">
                      <a-col :xs="24" :sm="10" class="relative overflow-hidden bg-slate-100 min-h-[240px]">
                        <img
                          :src="studentWebcamFemale"
                          alt="Ảnh điểm danh khuôn mặt thực tế của thí sinh trong hồ sơ hậu kiểm"
                          class="photo-settle w-full h-full object-cover object-top"
                        />
                        <div class="absolute bottom-3 left-3 right-3 px-3 py-2 rounded-md bg-slate-950/75 backdrop-blur-sm text-white text-xs">
                          <div class="font-medium">Ảnh điểm danh đầu giờ</div>
                          <div class="text-[11px] text-slate-300 num mt-0.5">08:00:12 · Lưu trữ chuẩn S3</div>
                        </div>
                      </a-col>

                      <a-col :xs="24" :sm="14" class="p-5 sm:p-6 flex flex-col justify-between gap-5">
                        <div class="flex items-start justify-between gap-3">
                          <div class="min-w-0">
                            <div class="text-xs text-slate-500">Hồ sơ hậu kiểm phiên thi</div>
                            <div class="text-base font-semibold text-slate-900 mt-0.5 truncate">Trần Thị Minh Thư</div>
                            <div class="text-xs text-slate-500 num">MSSV: 1771020134</div>
                          </div>
                          <div class="text-right shrink-0">
                            <div class="text-[11px] text-slate-500 mb-1">Chỉ số CRI</div>
                            <a-tag color="warning" class="!m-0 num !font-semibold">25% · Trung bình</a-tag>
                          </div>
                        </div>

                        <!-- 12-Segment Heatmap Bar -->
                        <div class="space-y-1.5">
                          <div class="flex items-center justify-between text-[11px] text-slate-500">
                            <span>Mật độ sự kiện theo 12 phân đoạn thời gian</span>
                            <span class="num">45 phút</span>
                          </div>
                          <div class="grid grid-cols-12 gap-1 h-2.5" aria-hidden="true">
                            <span
                              v-for="(lvl, i) in heatmapSegments"
                              :key="i"
                              class="rounded-sm"
                              :class="lvl === 2 ? 'bg-amber-500' : (lvl === 1 ? 'bg-amber-200' : 'bg-slate-200')"
                            ></span>
                          </div>
                        </div>

                        <!-- Evidence Events -->
                        <div class="divide-y divide-slate-100 border-t border-slate-100 text-xs">
                          <div class="py-2.5 flex items-center justify-between gap-2">
                            <div>
                              <div class="font-medium text-slate-900">Chuyển thẻ trình duyệt</div>
                              <div class="text-slate-500">Ảnh màn hình S3 · Mức nghiêm trọng</div>
                            </div>
                            <span class="num text-slate-500 shrink-0">08:14:22</span>
                          </div>
                          <div class="py-2.5 flex items-center justify-between gap-2">
                            <div>
                              <div class="font-medium text-slate-900">Cảnh báo quay đầu ngắn</div>
                              <div class="text-slate-500">Lưu ý nhẹ · Đã miễn trừ lỗi nhầm</div>
                            </div>
                            <a-tag color="success" class="!m-0 shrink-0">Miễn trừ</a-tag>
                          </div>
                        </div>

                        <div class="pt-2 border-t border-slate-100 flex items-center justify-between gap-3 text-xs">
                          <span class="text-slate-500 truncate">Kết luận: <strong class="text-slate-800 font-medium">Giữ nguyên điểm gốc</strong></span>
                          <span class="font-medium text-[#1677ff] whitespace-nowrap shrink-0">Xuất biên bản A4</span>
                        </div>
                      </a-col>
                    </a-row>
                  </a-card>
                </div>
              </a-col>
            </a-row>
          </div>
        </section>

        <!-- SECTION 4: EDITORIAL FEATURE SPLIT #2 — NGÂN HÀNG CÂU HỎI & PHÂN TÍCH CTT -->
        <section class="bg-[#f5f5f5] border-t border-slate-200">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-24">
            <a-row :gutter="[48, 32]" align="middle">
              <!-- Real Lecturer Office Photo + Clean Matrix Strip -->
              <a-col :xs="24" :lg="14" class="order-2 lg:order-1">
                <div v-reveal class="reveal-item space-y-4">
                  <div class="rounded-lg overflow-hidden border border-slate-200 shadow-sm aspect-[16/10] bg-slate-100">
                    <img
                      :src="teacherAnalytics"
                      alt="Giảng viên đại học phân tích kết quả bài thi và chỉ số độ khó câu hỏi trong văn phòng"
                      class="photo-settle w-full h-full object-cover object-center"
                    />
                  </div>

                  <a-card size="small" class="shadow-sm" :bordered="true">
                    <a-row :gutter="[16, 16]">
                      <a-col
                        v-for="(tier, idx) in matrixTiers"
                        :key="tier.label"
                        :xs="24"
                        :sm="8"
                      >
                        <div class="space-y-2">
                          <div class="flex items-center justify-between text-xs">
                            <span class="font-medium text-slate-700">{{ tier.label }}</span>
                            <span class="num font-semibold text-slate-900">{{ tier.count }}</span>
                          </div>
                          <div class="h-1.5 w-full rounded-full bg-slate-200 overflow-hidden">
                            <div
                              class="matrix-bar h-full rounded-full origin-left"
                              :class="idx === 1 ? 'bg-[#1677ff]' : 'bg-slate-600'"
                              :style="{ width: tier.pct, '--bar-delay': `${idx * 100}ms` }"
                            ></div>
                          </div>
                        </div>
                      </a-col>
                    </a-row>
                  </a-card>
                </div>
              </a-col>

              <!-- Copy -->
              <a-col :xs="24" :lg="10" class="order-1 lg:order-2">
                <div v-reveal="{ delay: 90 }" class="reveal-item space-y-5">
                  <a-tag color="blue">Ngân hàng câu hỏi và khảo thí cổ điển</a-tag>
                  <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em] leading-snug m-0">
                    Sinh đề theo ma trận và đo lường chất lượng từng câu hỏi
                  </h2>
                  <p class="text-[15px] text-slate-600 leading-relaxed m-0">
                    Nhập hàng loạt câu hỏi từ tệp văn bản hoặc bảng tính vào ngân hàng dùng chung theo môn học, rút ngẫu nhiên bộ đề không trùng lặp theo ma trận ba mức độ và tự động đánh giá câu hỏi ngay sau khi thí sinh nộp bài.
                  </p>

                  <a-divider class="!my-4" />

                  <ul class="space-y-3 list-none p-0 m-0">
                    <li class="flex items-start gap-2.5 text-sm text-slate-700">
                      <CheckCircleFilled class="text-[#1677ff] mt-1 shrink-0" />
                      <span><strong>Ma trận độ khó Dễ – Trung bình – Khó:</strong> Tự kiểm tra quỹ câu hỏi hiện có và cảnh báo chi tiết nếu thiếu số lượng từng mức.</span>
                    </li>
                    <li class="flex items-start gap-2.5 text-sm text-slate-700">
                      <CheckCircleFilled class="text-[#1677ff] mt-1 shrink-0" />
                      <span><strong>Phương pháp Kelley 27% trên điểm thô gốc:</strong> Tự động tính độ khó P (chuẩn 0,40 ≤ P &lt; 0,85), độ phân cách D (tốt ≥ 0,30) và phát hiện câu đảo chiều (D &lt; 0).</span>
                    </li>
                    <li class="flex items-start gap-2.5 text-sm text-slate-700">
                      <CheckCircleFilled class="text-[#1677ff] mt-1 shrink-0" />
                      <span><strong>Phân tích phương án nhiễu:</strong> Thống kê tỷ lệ chọn từng phương án A, B, C, D để phát hiện đáp án nhiễu vô hiệu (0% người chọn).</span>
                    </li>
                  </ul>
                </div>
              </a-col>
            </a-row>
          </div>
        </section>

        <!-- SECTION 5: 3-ROLE INSTITUTIONAL WORKSPACE WITH ANT SEGMENTED & TABLE -->
        <section class="bg-white border-t border-slate-200">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-20 space-y-8">
            <div v-reveal class="reveal-item flex flex-col md:flex-row md:items-end justify-between gap-4">
              <div class="space-y-1.5">
                <a-tag color="blue">Phân quyền hai lớp bảo mật</a-tag>
                <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em] m-0">
                  Phân tách rõ vai trò trong quy trình đào tạo
                </h2>
                <p class="text-sm text-slate-600 max-w-[58ch] m-0">
                  Cô lập dữ liệu theo giảng viên và lớp học phần, kiểm tra chữ ký xác thực và quyền sở hữu tại máy chủ trên mọi yêu cầu.
                </p>
              </div>

              <a-segmented
                v-model:value="activeRole"
                :options="roleSegmentedOptions"
                size="large"
                class="self-start"
              />
            </div>

            <div v-reveal="{ delay: 80 }" class="reveal-item">
              <a-card class="shadow-sm overflow-hidden" :bordered="true" :body-style="{ padding: 0 }">
                <Transition name="view-fade" mode="out-in">
                  <div :key="activeRole">
                    <a-row :gutter="0">
                      <a-col :xs="24" :lg="10" class="p-6 sm:p-7 space-y-5 bg-white lg:border-r border-slate-200">
                        <div class="space-y-1.5">
                          <h3 class="text-lg font-semibold text-slate-900 m-0">{{ currentRoleData.heading }}</h3>
                          <p class="text-sm text-slate-600 leading-relaxed m-0">{{ currentRoleData.summary }}</p>
                        </div>

                        <ul class="divide-y divide-slate-100 border-t border-slate-100 list-none p-0 m-0">
                          <li
                            v-for="(feat, fIdx) in currentRoleData.points"
                            :key="fIdx"
                            class="py-3 flex items-start gap-2.5 text-sm text-slate-700"
                          >
                            <CheckOutlined class="text-[#1677ff] shrink-0 mt-1" />
                            <span>{{ feat }}</span>
                          </li>
                        </ul>
                      </a-col>

                      <a-col :xs="24" :lg="14" class="p-6 sm:p-7 bg-[#fafafa] flex flex-col justify-between gap-4 border-t lg:border-t-0 border-slate-200">
                        <div class="flex flex-wrap items-center justify-between gap-2">
                          <span class="text-xs font-semibold text-slate-800">{{ currentRoleData.tableTitle }}</span>
                          <a-tag color="default" class="!m-0 num">{{ currentRoleData.tableTag }}</a-tag>
                        </div>

                        <a-table
                          :columns="currentRoleColumns"
                          :data-source="currentRoleData.rows"
                          :pagination="false"
                          size="small"
                          bordered
                          row-key="key"
                        >
                          <template #bodyCell="{ column, record }">
                            <template v-if="column.key === 'col2'">
                              <span class="num text-slate-600">{{ record.col2 }}</span>
                            </template>
                            <template v-else-if="column.key === 'col3'">
                              <a-tag :color="record.ok ? 'success' : 'blue'" class="!m-0">
                                {{ record.col3 }}
                              </a-tag>
                            </template>
                          </template>
                        </a-table>

                        <div class="flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500">
                          <span>{{ currentRoleData.footerNote }}</span>
                          <router-link :to="auth.token ? dashboardRoute : '/register'" class="font-medium text-[#1677ff] hover:underline">
                            Trải nghiệm ngay
                          </router-link>
                        </div>
                      </a-col>
                    </a-row>
                  </div>
                </Transition>
              </a-card>
            </div>
          </div>
        </section>

        <!-- SECTION 6: 4-STEP WORKFLOW WITH ANT STEPS -->
        <section class="bg-[#f5f5f5] border-t border-slate-200">
          <div class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-20 space-y-8">
            <div v-reveal class="reveal-item space-y-1.5">
              <a-tag color="blue">Quy trình vận hành</a-tag>
              <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em] m-0">
                Bốn bước khép kín từ tạo lớp đến đánh giá đề thi
              </h2>
            </div>

            <div v-reveal="{ delay: 80 }" class="reveal-item">
              <a-card class="shadow-sm" :bordered="true">
                <a-steps
                  :current="3"
                  responsive
                  :items="workflowStepItems"
                />
              </a-card>
            </div>
          </div>
        </section>

        <!-- SECTION 7: CLOSING CAMPUS ARCHITECTURE BAND -->
        <section v-reveal class="reveal-item relative overflow-hidden bg-[#001529] text-white">
          <img
            :src="campusBg"
            alt="Khuôn viên tòa nhà trường đại học hiện đại vào buổi chiều tối"
            class="absolute inset-0 w-full h-full object-cover object-center opacity-35 select-none pointer-events-none"
          />
          <div
            aria-hidden="true"
            class="absolute inset-0 bg-gradient-to-r from-[#001529]/92 via-[#001529]/78 to-[#001529]/55 pointer-events-none"
          ></div>

          <div class="relative z-10 max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-16 flex flex-col sm:flex-row sm:items-center justify-between gap-6">
            <div class="space-y-2 max-w-[540px]">
              <h2 class="text-2xl sm:text-3xl font-semibold text-white tracking-[-0.02em] m-0">
                Sẵn sàng tổ chức kỳ thi trên EduGuard
              </h2>
              <p class="text-sm sm:text-base text-slate-200/90 leading-relaxed m-0">
                Vận hành trực tiếp trên các trình duyệt phổ biến — không cần cài đặt phần mềm khóa máy, đảm bảo minh bạch quyền riêng tư cho sinh viên.
              </p>
            </div>

            <a-button
              type="primary"
              size="large"
              class="shrink-0 self-start sm:self-center"
              @click="router.push(auth.token ? dashboardRoute : '/register')"
            >
              {{ auth.token ? 'Mở bảng điều khiển' : 'Tạo tài khoản miễn phí' }}
              <template #icon><ArrowRightOutlined /></template>
            </a-button>
          </div>
        </section>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 2: REGULATIONS & CTT (Consolidated Guide)            -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'guide'" class="max-w-[1280px] mx-auto px-4 sm:px-6 lg:px-8 py-10 space-y-6">
        <a-button @click="switchMainTab('hub')">
          <template #icon><ArrowLeftOutlined /></template>
          Về trang tổng quan
        </a-button>

        <!-- CTT Summary Card -->
        <div v-reveal="{ immediate: true }" class="reveal-item">
          <a-card class="shadow-sm" :bordered="true">
            <div class="mb-5">
              <h2 class="text-xl font-semibold text-slate-900 m-0">Đo lường chất lượng đề thi CTT (Kelley 27%)</h2>
              <p class="text-sm text-slate-500 mt-1 mb-0">
                Tự động phân tích sau khi kết thúc ca thi dựa trên điểm thô gốc và quy đổi phổ điểm thang 10 sang thang điểm 4.
              </p>
            </div>

            <a-divider class="!my-5" />

            <a-row :gutter="[24, 24]">
              <a-col :xs="24" :md="8">
                <a-statistic
                  title="Độ khó chuẩn (chỉ số P)"
                  value="0,40 ≤ P < 0,85"
                  :value-style="{ color: '#1677ff', fontWeight: 600, fontSize: '20px' }"
                />
                <p class="text-xs text-slate-600 leading-relaxed mt-2 mb-0">
                  Tỷ lệ thí sinh trả lời đúng đạt tiêu chuẩn đánh giá bậc đại học.
                </p>
              </a-col>
              <a-col :xs="24" :md="8">
                <a-statistic
                  title="Độ phân cách tốt (chỉ số D)"
                  value="D ≥ 0,30"
                  :value-style="{ color: '#389e0d', fontWeight: 600, fontSize: '20px' }"
                />
                <p class="text-xs text-slate-600 leading-relaxed mt-2 mb-0">
                  Khả năng phân biệt rõ thí sinh nhóm điểm cao 27% và nhóm thấp 27%.
                </p>
              </a-col>
              <a-col :xs="24" :md="8">
                <a-statistic
                  title="Câu hỏi đảo chiều"
                  value="D < 0"
                  :value-style="{ color: '#cf1322', fontWeight: 600, fontSize: '20px' }"
                />
                <p class="text-xs text-slate-600 leading-relaxed mt-2 mb-0">
                  Cảnh báo cần rà soát lại đáp án chuẩn hoặc câu dẫn gây hiểu nhầm.
                </p>
              </a-col>
            </a-row>
          </a-card>
        </div>

        <!-- FAQ Collapse -->
        <div v-reveal="{ delay: 80 }" class="reveal-item">
          <a-card title="Quy chế và câu hỏi thường gặp" class="shadow-sm" :bordered="true">
            <a-collapse v-model:activeKey="openFaqKey" accordion ghost>
              <a-collapse-panel
                v-for="(item, idx) in faqItems"
                :key="String(idx)"
                :header="item.q"
              >
                <p class="text-sm text-slate-600 leading-relaxed max-w-3xl m-0">
                  {{ item.a }}
                </p>
              </a-collapse-panel>
            </a-collapse>
          </a-card>
        </div>
      </div>

    </a-layout-content>

    <!-- FOOTER -->
    <a-layout-footer class="!bg-white border-t border-slate-200 !py-6 !px-4 sm:!px-6 lg:!px-8 text-slate-500">
      <div class="max-w-[1280px] mx-auto flex flex-col sm:flex-row items-center justify-between gap-3 text-xs">
        <a-space :size="8" wrap>
          <span class="font-semibold text-sm text-slate-900">EduGuard</span>
          <a-divider type="vertical" />
          <span>Hệ thống Khảo thí và Giám sát trực tuyến</span>
        </a-space>

        <a-space :size="16">
          <a-button type="link" size="small" class="!p-0 !text-slate-600 hover:!text-[#1677ff]" @click="switchMainTab('guide')">
            Quy chế và CTT
          </a-button>
          <router-link to="/login" class="text-slate-600 hover:text-[#1677ff] transition-colors">
            Đăng nhập
          </router-link>
        </a-space>
      </div>
    </a-layout-footer>

  </a-layout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, type Directive } from 'vue'
import { useRouter } from 'vue-router'
import {
  MenuOutlined,
  CloseOutlined,
  ArrowRightOutlined,
  ArrowLeftOutlined,
  ReadOutlined,
  SafetyCertificateOutlined,
  LaptopOutlined,
  VideoCameraOutlined,
  BarChartOutlined,
  CheckCircleOutlined,
  CheckCircleFilled,
  CheckOutlined,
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

const activeTab = ref<'hub' | 'guide'>('hub')
const isMobileMenuOpen = ref(false)
const isScrolled = ref(false)
const scrollProgressRef = ref<HTMLElement | null>(null)

const switchMainTab = (tab: 'hub' | 'guide') => {
  activeTab.value = tab
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

// =========================================================================
// BI-DIRECTIONAL SCROLL REVEAL
// =========================================================================
let scrollDir: 'down' | 'up' = 'down'
let lastScrollY = 0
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
            el.dataset.dir = scrollDir === 'down' ? 'from-top' : 'from-bottom'
            el.dataset.inview = 'false'
          }
        }
      },
      { threshold: [0, 0.1], rootMargin: '0px 0px -32px 0px' }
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
    el.dataset.inview = binding.value?.immediate ? 'true' : 'false'

    const onFocusIn = () => {
      el.dataset.inview = 'true'
    }
    el.addEventListener('focusin', onFocusIn)
    ;(el as HTMLElement & { _cleanupFocus?: () => void })._cleanupFocus = () =>
      el.removeEventListener('focusin', onFocusIn)

    const obs = getObserver()
    if (obs) {
      obs.observe(el)
    } else {
      el.dataset.inview = 'true'
    }
  },
  unmounted(el) {
    ;(el as HTMLElement & { _cleanupFocus?: () => void })._cleanupFocus?.()
    revealObserver?.unobserve(el)
  }
}

let rafId: number | null = null
const updateScrollEffects = () => {
  rafId = null
  const y = window.scrollY || 0
  if (Math.abs(y - lastScrollY) > 2) {
    scrollDir = y >= lastScrollY ? 'down' : 'up'
    lastScrollY = y
  }
  if (isScrolled.value !== (y > 12)) {
    isScrolled.value = y > 12
  }
  if (scrollProgressRef.value) {
    const maxScroll = Math.max(1, document.documentElement.scrollHeight - window.innerHeight)
    const ratio = Math.min(1, Math.max(0, y / maxScroll))
    scrollProgressRef.value.style.transform = `scaleX(${ratio})`
  }
}

const onScroll = () => {
  if (rafId === null) {
    rafId = window.requestAnimationFrame(updateScrollEffects)
  }
}

// =========================================================================
// INTERACTIVE PRODUCT PREVIEW DATA
// =========================================================================
type PreviewTab = 'exam' | 'proctor' | 'ctt'
const activePreview = ref<PreviewTab>('exam')

const selectedAnswer = ref<string>('C')
const sampleQuestionOptions = [
  { key: 'A', text: 'Ánh xạ trực tiếp' },
  { key: 'B', text: 'Ánh xạ liên kết hoàn toàn' },
  { key: 'C', text: 'Ánh xạ liên kết tập hợp' },
  { key: 'D', text: 'Ánh xạ phân trang ảo' }
]

const demoExtraMinutes = ref(0)

const scoreDistBars = [
  { grade: 'F', count: 4, height: '24%', highlight: false },
  { grade: 'D', count: 5, height: '32%', highlight: false },
  { grade: 'C', count: 9, height: '58%', highlight: false },
  { grade: 'B', count: 12, height: '82%', highlight: true },
  { grade: 'A', count: 6, height: '42%', highlight: false }
]

const cttColumns = [
  { title: 'Câu hỏi', dataIndex: 'question', key: 'question' },
  { title: 'Độ khó (P)', dataIndex: 'p', key: 'p', align: 'right' as const },
  { title: 'Phân cách (D)', dataIndex: 'd', key: 'd', align: 'right' as const },
  { title: 'Khuyến nghị', dataIndex: 'recommendation', key: 'recommendation', align: 'right' as const }
]

const cttRows = [
  {
    key: '1',
    question: 'Câu 08 · Ánh xạ bộ nhớ đệm',
    p: '0,64',
    d: '0,48',
    recommendation: 'Xuất sắc · Lưu ngân hàng',
    status: 'success'
  },
  {
    key: '2',
    question: 'Câu 14 · Đường ống lệnh xử lý',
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
    recommendation: 'Đảo chiều · Kiểm tra đáp án',
    status: 'error'
  }
]

const heatmapSegments = [0, 0, 1, 0, 2, 0, 0, 0, 1, 0, 0, 0]

const matrixTiers = [
  { label: 'Mức Dễ', count: '16 câu (40%)', pct: '40%' },
  { label: 'Mức Trung bình', count: '16 câu (40%)', pct: '40%' },
  { label: 'Mức Khó', count: '8 câu (20%)', pct: '20%' }
]

// =========================================================================
// 3-ROLE WORKSPACE SWITCHER
// =========================================================================
type SystemRole = 'admin' | 'teacher' | 'student'
const activeRole = ref<SystemRole>('teacher')

const roleSegmentedOptions = [
  { value: 'admin', label: 'Quản trị viên' },
  { value: 'teacher', label: 'Giảng viên' },
  { value: 'student', label: 'Sinh viên' }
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
    rows: { key: string; col1: string; col2: string; col3: string; ok: boolean }[]
    footerNote: string
  }
> = {
  admin: {
    heading: 'Quản trị viên hệ thống',
    summary: 'Quản lý tập trung tài khoản, phân quyền truy cập và vòng đời tệp bằng chứng lưu trữ trên kho đối tượng S3.',
    points: [
      'Tạo, phân quyền, khóa/mở khóa và đặt lại mật khẩu an toàn (luôn bảo vệ tối thiểu 1 Quản trị viên).',
      'Kiểm soát mã mời đăng ký Giảng viên, ngăn chặn tuyệt đối sinh viên tự nâng quyền.',
      'Thống kê và dọn dữ liệu ảnh, âm thanh quá hạn theo chu kỳ 24 giờ trong khi vẫn bảo toàn bảng điểm.'
    ],
    tableTitle: 'Quản trị tài khoản và phân quyền',
    tableTag: 'Bảng điều khiển quản trị',
    columns: ['Họ và tên', 'Vai trò', 'Trạng thái'],
    rows: [
      { key: 'a1', col1: 'TS. Nguyễn Văn An', col2: 'Giảng viên · 3 lớp', col3: 'Đang hoạt động', ok: true },
      { key: 'a2', col1: 'ThS. Trần Thị Bình', col2: 'Giảng viên · 2 lớp', col3: 'Đang hoạt động', ok: true },
      { key: 'a3', col1: 'Nguyễn Mạnh Điềm', col2: 'Sinh viên · 1771020152', col3: 'Đã xác thực', ok: true }
    ],
    footerNote: 'Tách biệt hoàn toàn quyền quản trị hệ thống với quyền tổ chức coi thi.'
  },
  teacher: {
    heading: 'Giảng viên và Cán bộ coi thi',
    summary: 'Xây dựng ngân hàng câu hỏi, tổ chức ca thi theo lớp học phần, giám sát trực tiếp và hậu kiểm kết quả.',
    points: [
      'Nhập danh sách sinh viên theo MSSV, tạo ngân hàng câu hỏi 3 mức độ và sinh đề theo ma trận.',
      'Theo dõi Tường máy ảnh cập nhật 15 giây, gửi nhắc nhở và gia hạn thời gian trực tiếp (+1 đến 120 phút).',
      'Hậu kiểm dòng thời gian CRI, miễn trừ cảnh báo nhầm, trừ 0/25/50%, xuất biên bản A4 và báo cáo CTT.'
    ],
    tableTitle: 'Lớp học phần CNTT 17-07 · Kiến trúc máy tính',
    tableTag: 'Mã lớp: K7M9QP',
    columns: ['Họ tên sinh viên', 'MSSV', 'Liên kết tài khoản'],
    rows: [
      { key: 't1', col1: 'Nguyễn Văn An', col2: '1771020101', col3: 'Đã liên kết', ok: true },
      { key: 't2', col1: 'Trần Thị Bình', col2: '1771020102', col3: 'Đã liên kết', ok: true },
      { key: 't3', col1: 'Phạm Hoàng Nam', col2: '1771020103', col3: 'Chờ đăng ký khớp MSSV', ok: false }
    ],
    footerNote: 'Giảng viên chỉ thao tác trên lớp học phần, ngân hàng đề và ca thi do mình phụ trách.'
  },
  student: {
    heading: 'Sinh viên dự thi',
    summary: 'Xác nhận nội quy và quyền riêng tư rõ ràng, điểm danh khuôn mặt nhanh chóng và tự động lưu bài liên tục.',
    points: [
      'Nhận danh sách ca thi tự động theo lớp học phần đang theo học hoặc tham gia bằng mã phòng 6 chữ số.',
      'Đọc và xác nhận đồng ý phạm vi thu thập dữ liệu trước khi kích hoạt máy ảnh, micro và chia sẻ màn hình.',
      'Tự động lưu đáp án chống rớt mạng, đồng bộ giờ gia hạn từ giám thị và niêm phong đáp án đến khi đóng ca.'
    ],
    tableTitle: 'Phòng thi gán tự động theo lớp học phần',
    tableTag: 'Trình duyệt trực tuyến',
    columns: ['Kỳ thi', 'Lớp học phần', 'Trạng thái'],
    rows: [
      { key: 's1', col1: 'Giữa kỳ Kiến trúc máy tính', col2: 'CNTT 17-07', col3: 'Mở qua lớp học phần', ok: true },
      { key: 's2', col1: 'Kiểm tra Hệ điều hành', col2: 'CNTT 17-07', col3: 'Mở qua lớp học phần', ok: true },
      { key: 's3', col1: 'Kỳ thi Olympic Tin học', col2: 'Phòng mở', col3: 'Vào bằng mã 6 chữ số', ok: false }
    ],
    footerNote: 'Đáp án chuẩn được bảo vệ hoàn toàn tại máy chủ trong suốt thời gian làm bài.'
  }
}

const currentRoleData = computed(() => roleDetails[activeRole.value])

const currentRoleColumns = computed(() => [
  { title: currentRoleData.value.columns[0], dataIndex: 'col1', key: 'col1' },
  { title: currentRoleData.value.columns[1], dataIndex: 'col2', key: 'col2' },
  { title: currentRoleData.value.columns[2], dataIndex: 'col3', key: 'col3', align: 'right' as const }
])

const workflowStepItems = [
  {
    title: 'Quản lý lớp học phần',
    description: 'Tạo lớp theo học kỳ, sinh mã tham gia 6 ký tự hoặc nhập hàng loạt danh sách MSSV từ tệp bảng tính.'
  },
  {
    title: 'Ngân hàng câu hỏi và ma trận',
    description: 'Lưu trữ câu hỏi theo môn học, 3 mức độ nhận thức và rút ngẫu nhiên bộ đề không trùng lặp.'
  },
  {
    title: 'Giám sát trực tiếp đa kênh',
    description: 'Theo dõi Tường máy ảnh định kỳ 15 giây, đồng bộ tín hiệu 6 giây và gia hạn thời gian khi thí sinh gặp sự cố.'
  },
  {
    title: 'Hậu kiểm, biên bản và CTT',
    description: 'Rà soát dòng thời gian CRI, xuất biên bản sự vụ mẫu A4 và phân tích độ khó, độ phân cách theo Kelley 27%.'
  }
]

// Countdown timer for exam preview
const timerSeconds = ref(38 * 60 + 14)
let timerInterval: ReturnType<typeof setInterval> | null = null

const formattedTimeLeft = computed(() => {
  const mins = Math.floor(timerSeconds.value / 60)
  const secs = timerSeconds.value % 60
  return `${mins.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`
})

// FAQ Collapse
const openFaqKey = ref<string>('0')

const faqItems = [
  {
    q: 'Hệ thống có yêu cầu sinh viên phải cài đặt thêm phần mềm nào không?',
    a: 'Không. Toàn bộ hệ thống EduGuard hoạt động trực tiếp trên trình duyệt hiện đại. Nhận diện khuôn mặt, thu âm bộ đệm vòng và giám sát chuyển thẻ chạy trực tiếp phía trình duyệt thí sinh.'
  },
  {
    q: 'Hệ thống xử lý thế nào khi thí sinh bị rớt mạng hoặc gặp sự cố trong lúc thi?',
    a: 'Mọi lựa chọn đáp án được tự động lưu liên tục về máy chủ. Khi kết nối phục hồi, hệ thống khôi phục nguyên vẹn bài làm cùng thời gian còn lại chuẩn theo đồng hồ máy chủ; giám thị có thể cấp thêm 1 đến 120 phút gia hạn trực tiếp.'
  },
  {
    q: 'Giảng viên xem lại bằng chứng vi phạm và hậu kiểm như thế nào?',
    a: 'Tại phân hệ Nhật ký vi phạm, giảng viên xem dòng thời gian CRI (0–100%), bản đồ nhiệt 12 phân đoạn, ảnh chụp màn hình/máy ảnh và đoạn ghi âm từ kho S3; có quyền miễn trừ cảnh báo nhầm, trừ 0/25/50% trên điểm thô gốc và xuất biên bản mẫu A4.'
  },
  {
    q: 'Dữ liệu hình ảnh và âm thanh giám sát của sinh viên được lưu giữ bao lâu?',
    a: 'Trước khi vào thi, sinh viên đọc rõ mục đích thu thập và xác nhận đồng ý quyền riêng tư. Tệp ảnh điểm danh, ảnh vi phạm và âm thanh lưu trên kho đối tượng chuẩn S3 sẽ được tiến trình tự động dọn dẹp sau thời hạn cấu hình (mặc định 90 ngày) nhưng vẫn bảo toàn bảng điểm và lịch sử học vụ.'
  }
]

onMounted(() => {
  window.addEventListener('scroll', onScroll, { passive: true })
  updateScrollEffects()

  timerInterval = setInterval(() => {
    if (document.hidden) return
    if (timerSeconds.value > 0) {
      timerSeconds.value--
    } else {
      timerSeconds.value = 38 * 60 + 14
    }
  }, 1000)
})

onUnmounted(() => {
  window.removeEventListener('scroll', onScroll)
  if (rafId !== null) cancelAnimationFrame(rafId)
  if (timerInterval) clearInterval(timerInterval)
  revealObserver?.disconnect()
  revealObserver = null
})
</script>

<style scoped>
.landing-display,
.landing-section {
  overflow-wrap: break-word;
  min-width: 0;
  text-wrap: balance;
}

.hero-stat :deep(.ant-statistic-title) {
  color: rgba(226, 232, 240, 0.78);
  font-size: 12px;
  margin-bottom: 2px;
}

.landing-preview-tabs :deep(.ant-tabs-nav) {
  margin-bottom: 0;
}

.landing-preview-tabs :deep(.ant-tabs-nav::before) {
  border-bottom: none;
}

/* Subtle Hero load entrance */
.hero-in-1 { animation: softRise 0.45s cubic-bezier(0.23, 1, 0.32, 1) 80ms both; }
.hero-in-2 { animation: softRise 0.45s cubic-bezier(0.23, 1, 0.32, 1) 150ms both; }
.hero-in-3 { animation: softRise 0.45s cubic-bezier(0.23, 1, 0.32, 1) 220ms both; }

@keyframes softRise {
  from {
    opacity: 0;
    transform: translate3d(0, 12px, 0);
  }
  to {
    opacity: 1;
    transform: translate3d(0, 0, 0);
  }
}

/* Bi-directional scroll reveal */
.reveal-item {
  transition-property: opacity, transform;
  transition-duration: 0.55s;
  transition-timing-function: cubic-bezier(0.23, 1, 0.32, 1);
  transition-delay: var(--reveal-delay, 0ms);
}

.reveal-item[data-inview="false"] {
  opacity: 0;
  transform: translate3d(0, 16px, 0);
  transition-duration: 0.22s;
  transition-delay: 0ms;
}

.reveal-item[data-inview="false"][data-dir="from-top"] {
  transform: translate3d(0, -14px, 0);
}

.reveal-item[data-inview="true"] {
  opacity: 1;
  transform: translate3d(0, 0, 0);
}

/* Photo settle on scroll into view */
.photo-settle {
  transform: scale(1.04);
  transition: transform 0.85s cubic-bezier(0.23, 1, 0.32, 1);
}
[data-inview="true"] .photo-settle {
  transform: scale(1);
}

/* Matrix bars smooth grow on scroll into view */
.matrix-bar {
  transform: scaleX(0);
  transition: transform 0.65s cubic-bezier(0.23, 1, 0.32, 1) var(--bar-delay, 0ms);
}
[data-inview="true"] .matrix-bar {
  transform: scaleX(1);
}

/* Clean view fade swap */
.view-fade-enter-active {
  transition: opacity 0.24s cubic-bezier(0.23, 1, 0.32, 1), transform 0.24s cubic-bezier(0.23, 1, 0.32, 1);
}
.view-fade-leave-active {
  transition: opacity 0.14s cubic-bezier(0, 0, 0.58, 1);
}
.view-fade-enter-from {
  opacity: 0;
  transform: translate3d(0, 6px, 0);
}
.view-fade-leave-to {
  opacity: 0;
}

/* Full reduced motion support */
@media (prefers-reduced-motion: reduce) {
  .hero-in-1,
  .hero-in-2,
  .hero-in-3 {
    animation: none !important;
  }
  .reveal-item,
  .reveal-item[data-inview="false"],
  .reveal-item[data-inview="false"][data-dir="from-top"],
  .photo-settle,
  .matrix-bar {
    transform: none !important;
    transition-duration: 0.15s !important;
  }
}
</style>
