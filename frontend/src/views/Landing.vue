<template>
  <div class="min-h-screen bg-[#FAF9F6] font-sans text-slate-900 flex flex-col overflow-x-clip">

    <!-- 1. Quiet Translucent Navigation + Hairline Scroll Progress -->
    <header
      class="sticky top-0 z-40 bg-[#0B172A]/92 backdrop-blur-md text-white border-b border-white/10 transition-shadow duration-200"
      :class="isScrolled ? 'shadow-md shadow-black/20' : ''"
    >
      <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between gap-4">

        <!-- Flat Brand Wordmark -->
        <button
          @click="switchMainTab('hub')"
          type="button"
          class="flex items-center gap-2.5 shrink-0 cursor-pointer text-left focus-visible:outline-white active:scale-[0.98] transition-transform duration-150"
        >
          <div class="w-8 h-8 rounded-lg bg-[#1E40AF] flex items-center justify-center text-white">
            <svg class="w-4 h-4" aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
              <path d="m9 12 2 2 4-4"/>
            </svg>
          </div>
          <span class="font-semibold text-[17px] tracking-tight text-white whitespace-nowrap">EduGuard</span>
        </button>

        <!-- Quiet Navigation Links -->
        <nav class="hidden md:flex items-center h-full gap-6" aria-label="Điều hướng chính">
          <button
            @click="switchMainTab('hub')"
            type="button"
            class="h-full text-sm font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-b-2"
            :class="activeTab === 'hub' ? 'border-white text-white' : 'border-transparent text-slate-300 hover:text-white'"
          >
            Tổng quan
          </button>
          <button
            @click="switchMainTab('guide')"
            type="button"
            class="h-full text-sm font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap border-b-2"
            :class="activeTab === 'guide' ? 'border-white text-white' : 'border-transparent text-slate-300 hover:text-white'"
          >
            Quy chế và CTT
          </button>
        </nav>

        <!-- Quiet Auth Actions -->
        <div class="flex items-center gap-3 shrink-0">
          <template v-if="auth.token">
            <router-link
              :to="dashboardRoute"
              class="inline-flex items-center justify-center px-4 py-2 text-sm font-medium rounded-lg bg-white text-[#0B172A] hover:bg-slate-100 active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
            >
              {{ auth.role === 'Teacher' || auth.role === 'Admin' ? 'Bảng điều khiển' : 'Phòng thi của tôi' }}
            </router-link>
          </template>

          <template v-else>
            <router-link
              to="/login"
              class="hidden sm:inline-flex text-sm font-medium text-slate-300 hover:text-white px-2.5 py-2 transition-colors duration-150 cursor-pointer whitespace-nowrap"
            >
              Đăng nhập
            </router-link>

            <router-link
              to="/register"
              class="inline-flex items-center justify-center px-4 py-2 text-sm font-medium rounded-lg bg-white text-[#0B172A] hover:bg-slate-100 active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
            >
              Tạo tài khoản
            </router-link>
          </template>

          <button
            @click="isMobileMenuOpen = !isMobileMenuOpen"
            type="button"
            aria-label="Mở menu điều hướng"
            class="md:hidden p-2 rounded-lg text-slate-200 hover:bg-white/10 transition-colors duration-150 cursor-pointer"
          >
            <svg v-if="!isMobileMenuOpen" class="w-5 h-5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8">
              <path stroke-linecap="round" stroke-linejoin="round" d="M4 6h16M4 12h16M4 18h16" />
            </svg>
            <svg v-else class="w-5 h-5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8">
              <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>
      </div>

      <!-- Single-accent hairline scroll progress bar -->
      <div class="h-[2px] w-full bg-white/5 overflow-hidden" aria-hidden="true">
        <div
          ref="scrollProgressRef"
          class="h-full w-full origin-left bg-[#3B82F6] will-change-transform"
          style="transform: scaleX(0);"
        ></div>
      </div>

      <!-- Mobile Menu -->
      <div v-if="isMobileMenuOpen" class="md:hidden bg-[#0B172A] border-t border-white/10 px-4 py-3 space-y-1">
        <button @click="switchMainTab('hub'); isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-white hover:bg-white/10 rounded-lg cursor-pointer">Tổng quan</button>
        <button @click="switchMainTab('guide'); isMobileMenuOpen = false" type="button" class="w-full text-left px-3 py-2 text-sm font-medium text-white hover:bg-white/10 rounded-lg cursor-pointer">Quy chế và CTT</button>
        <router-link v-if="!auth.token" to="/login" @click="isMobileMenuOpen = false" class="block px-3 py-2 text-sm font-medium text-slate-300 hover:text-white border-t border-white/10 mt-2 pt-3">Đăng nhập</router-link>
      </div>
    </header>

    <!-- MAIN CONTENT -->
    <main class="w-full flex-1">

      <!-- ======================================================== -->
      <!-- TAB 1: LANDING HUB                                       -->
      <!-- ======================================================== -->
      <div v-if="activeTab === 'hub'">

        <!-- SECTION 1: EDITORIAL FULL-BLEED PHOTO SCENE HERO + REAL PRODUCT WINDOW -->
        <section class="relative bg-[#0B172A]">

          <!-- Full-Bleed University Library Editorial Photograph -->
          <div class="relative overflow-hidden">
            <img
              :src="heroExamHall"
              alt="Sinh viên đại học làm bài thi trực tuyến tập trung trên laptop tại thư viện đại học hiện đại"
              fetchpriority="high"
              class="absolute inset-0 w-full h-full object-cover object-[72%_center] select-none pointer-events-none"
            />
            <!-- Calm left scrim for crisp headline legibility while keeping the sunlit student & library bright on the right -->
            <div
              aria-hidden="true"
              class="absolute inset-0 bg-gradient-to-r from-[#0B172A] via-[#0B172A]/76 via-44% to-transparent pointer-events-none"
            ></div>
            <div
              aria-hidden="true"
              class="absolute inset-x-0 bottom-0 h-32 bg-gradient-to-t from-[#0B172A] via-[#0B172A]/50 to-transparent pointer-events-none"
            ></div>

            <div class="relative z-10 max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 pt-16 pb-28 sm:pt-20 sm:pb-36 lg:pt-24 lg:pb-44">
              <div class="max-w-[560px] space-y-6">
                <h1 class="landing-display text-3xl sm:text-5xl font-semibold text-white leading-[1.12] tracking-[-0.025em]">
                  Thi trực tuyến chuẩn khảo thí đại học
                </h1>

                <p class="hero-in-1 text-base sm:text-[17px] text-slate-200/90 leading-relaxed max-w-[48ch]">
                  Tổ chức phòng thi theo lớp học phần, sinh đề từ ngân hàng câu hỏi theo ma trận, giám sát đa kênh ngay trên trình duyệt và phân tích chất lượng đề thi chuẩn Kelley 27%.
                </p>

                <div class="hero-in-2 flex flex-wrap items-center gap-3 pt-1">
                  <router-link
                    :to="auth.token ? dashboardRoute : '/register'"
                    data-primary-action
                    class="inline-flex items-center gap-2 px-5 py-2.5 rounded-lg text-sm font-medium bg-white text-[#0B172A] hover:bg-slate-100 active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
                  >
                    <span>{{ auth.token ? 'Vào bảng điều khiển' : 'Tạo tài khoản miễn phí' }}</span>
                    <svg class="w-4 h-4" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M13.5 4.5 21 12m0 0-7.5 7.5M21 12H3" />
                    </svg>
                  </router-link>

                  <button
                    @click="switchMainTab('guide')"
                    type="button"
                    class="px-5 py-2.5 rounded-lg text-sm font-medium bg-white/10 text-white border border-white/20 hover:bg-white/15 active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
                  >
                    Xem quy chế và CTT
                  </button>
                </div>

                <!-- Quiet 3-column metrics strip -->
                <div class="hero-in-3 pt-6 border-t border-white/15 grid grid-cols-3 gap-6 max-w-[440px]">
                  <div>
                    <span class="num text-lg font-semibold text-white block">3 vai trò</span>
                    <span class="text-xs text-slate-300 mt-0.5 block">Quản trị · GV · SV</span>
                  </div>
                  <div>
                    <span class="num text-lg font-semibold text-white block">3 kênh</span>
                    <span class="text-xs text-slate-300 mt-0.5 block">Khuôn mặt · Tab · Mic</span>
                  </div>
                  <div>
                    <span class="num text-lg font-semibold text-white block">0 cài đặt</span>
                    <span class="text-xs text-slate-300 mt-0.5 block">Chạy trình duyệt</span>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Real Interactive EduGuard Product Window Rising from the Scene -->
          <div class="relative z-20 bg-gradient-to-b from-[#0B172A] via-[#0B172A] via-42% to-[#FAF9F6] to-42% pb-16">
            <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 -mt-20 sm:-mt-28">
              <div
                v-reveal="{ immediate: true }"
                data-thesis
                class="reveal-item bg-white rounded-2xl border border-slate-200/90 shadow-2xl shadow-slate-900/15 overflow-hidden"
              >
                <!-- Authentic Product Header Bar -->
                <div class="px-4 sm:px-6 py-3 bg-[#F8FAFC] border-b border-slate-200 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                  <div class="flex items-center gap-2.5">
                    <div class="w-6 h-6 rounded-md bg-[#0B172A] flex items-center justify-center text-white shrink-0" aria-hidden="true">
                      <svg class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
                        <path d="m9 12 2 2 4-4"/>
                      </svg>
                    </div>
                    <span class="text-xs font-semibold text-slate-800">Không gian khảo thí EduGuard</span>
                    <span class="hidden sm:inline text-xs text-slate-400">·</span>
                    <span class="hidden sm:inline text-xs text-slate-500">Bấm chuyển tab để xem từng màn hình</span>
                  </div>

                  <!-- Interactive Product View Switcher -->
                  <div class="inline-flex p-1 rounded-lg bg-slate-200/70 self-start sm:self-auto" role="tablist" aria-label="Chọn màn hình sản phẩm">
                    <button
                      v-for="tab in previewTabs"
                      :key="tab.key"
                      @click="activePreview = tab.key"
                      type="button"
                      role="tab"
                      :aria-selected="activePreview === tab.key"
                      class="px-3 py-1.5 text-xs font-medium rounded-md transition-[background-color,color,box-shadow] duration-150 cursor-pointer whitespace-nowrap"
                      :class="activePreview === tab.key ? 'bg-white text-slate-900 shadow-sm' : 'text-slate-600 hover:text-slate-900'"
                    >
                      {{ tab.label }}
                    </button>
                  </div>
                </div>

                <!-- Interactive Preview Body -->
                <Transition name="view-fade" mode="out-in">

                  <!-- VIEW 1: REAL EXAM TAKING ROOM WITH REAL PHOTO WEBCAM -->
                  <div v-if="activePreview === 'exam'" key="exam" class="grid grid-cols-1 lg:grid-cols-12 divide-y lg:divide-y-0 lg:divide-x divide-slate-200">

                    <!-- Left: Clickable Real Exam Question -->
                    <div class="lg:col-span-8 p-6 sm:p-8 space-y-6 bg-white">
                      <div class="flex flex-wrap items-center justify-between gap-3 pb-4 border-b border-slate-100">
                        <div>
                          <span class="text-xs font-medium text-slate-500">Giữa kỳ Kiến trúc máy tính · Lớp CNTT 17-07</span>
                          <h2 class="text-base font-semibold text-slate-900 mt-0.5">Câu 14 trên 40</h2>
                        </div>
                        <div class="flex items-center gap-3">
                          <span class="text-xs font-medium text-emerald-700 bg-emerald-50 border border-emerald-200/80 px-2.5 py-1 rounded-md">
                            {{ selectedAnswer ? 'Đã tự động lưu đáp án ' + selectedAnswer : 'Tự động lưu đang bật' }}
                          </span>
                          <span class="num text-sm font-semibold text-slate-900 bg-slate-100 px-3 py-1 rounded-md">
                            {{ formattedTimeLeft }}
                          </span>
                        </div>
                      </div>

                      <div class="space-y-4">
                        <p class="text-[15px] font-medium text-slate-900 leading-relaxed">
                          Trong bộ nhớ đệm của bộ xử lý, kỹ thuật ánh xạ nào cho phép một khối từ bộ nhớ chính có thể nạp vào bất kỳ dòng nào trong một tập hợp dòng xác định?
                        </p>

                        <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
                          <button
                            v-for="opt in sampleQuestionOptions"
                            :key="opt.key"
                            @click="selectedAnswer = opt.key"
                            type="button"
                            class="text-left p-3.5 rounded-xl border transition-[border-color,background-color] duration-150 cursor-pointer flex items-start gap-3 active:scale-[0.99]"
                            :class="selectedAnswer === opt.key
                              ? 'border-[#1E40AF] bg-[#EFF6FF]/70'
                              : 'border-slate-200 bg-white hover:border-slate-300 hover:bg-slate-50'"
                          >
                            <span
                              class="w-6 h-6 rounded-md text-xs font-semibold flex items-center justify-center shrink-0 transition-colors duration-150"
                              :class="selectedAnswer === opt.key ? 'bg-[#1E40AF] text-white' : 'bg-slate-100 text-slate-700'"
                            >
                              {{ opt.key }}
                            </span>
                            <span class="text-sm text-slate-800 leading-snug">{{ opt.text }}</span>
                          </button>
                        </div>
                      </div>

                      <div class="pt-2 flex items-center justify-between text-xs text-slate-500">
                        <span>Thử bấm chọn phương án A, B, C hoặc D ở trên</span>
                        <span class="num font-medium text-slate-700">Đã trả lời: 14 / 40 câu</span>
                      </div>
                    </div>

                    <!-- Right: Real Photographic Webcam Monitoring Sidebar -->
                    <div class="lg:col-span-4 p-6 bg-[#FAF9F6] flex flex-col justify-between gap-5">
                      <div class="space-y-3">
                        <div class="flex items-center justify-between text-xs">
                          <span class="font-semibold text-slate-800">Camera giám sát trực tiếp</span>
                          <span class="inline-flex items-center gap-1.5 font-medium text-emerald-700">
                            <span class="w-1.5 h-1.5 rounded-full bg-emerald-600"></span>
                            Đang xác thực
                          </span>
                        </div>

                        <!-- Real Student Webcam Photograph -->
                        <div class="relative rounded-xl overflow-hidden border border-slate-200 bg-slate-900 aspect-[4/3]">
                          <img
                            :src="studentWebcam"
                            alt="Hình ảnh webcam trực tiếp của thí sinh ngồi ngay ngắn làm bài thi"
                            class="w-full h-full object-cover object-center"
                          />
                          <!-- Subtle crisp face verification corner brackets (no neon glow) -->
                          <div class="absolute inset-0 flex items-center justify-center -translate-y-3 pointer-events-none" aria-hidden="true">
                            <div class="w-28 h-32 relative">
                              <span class="absolute top-0 left-0 w-3.5 h-3.5 border-t-2 border-l-2 border-white/90 rounded-tl-sm"></span>
                              <span class="absolute top-0 right-0 w-3.5 h-3.5 border-t-2 border-r-2 border-white/90 rounded-tr-sm"></span>
                              <span class="absolute bottom-0 left-0 w-3.5 h-3.5 border-b-2 border-l-2 border-white/90 rounded-bl-sm"></span>
                              <span class="absolute bottom-0 right-0 w-3.5 h-3.5 border-b-2 border-r-2 border-white/90 rounded-br-sm"></span>
                            </div>
                          </div>
                          <div class="absolute bottom-2 inset-x-2 px-2.5 py-1.5 rounded-lg bg-slate-950/70 backdrop-blur-sm text-[11px] text-white flex items-center justify-between">
                            <span>Khớp ảnh hồ sơ gốc</span>
                            <span class="num font-medium text-emerald-300">d = 0,24</span>
                          </div>
                        </div>
                      </div>

                      <!-- Clean Telemetry Rows -->
                      <div class="divide-y divide-slate-200/80 border-t border-slate-200/80 text-xs">
                        <div class="py-2.5 flex items-center justify-between">
                          <span class="text-slate-500">Nhận diện khuôn mặt</span>
                          <span class="font-medium text-slate-900">1 khuôn mặt hợp lệ</span>
                        </div>
                        <div class="py-2.5 flex items-center justify-between">
                          <span class="text-slate-500">Chia sẻ toàn màn hình</span>
                          <span class="font-medium text-emerald-700">Đang kích hoạt</span>
                        </div>
                        <div class="py-2.5 flex items-center justify-between">
                          <span class="text-slate-500">Âm thanh môi trường</span>
                          <span class="font-medium text-slate-900">Ổn định</span>
                        </div>
                      </div>
                    </div>

                  </div>

                  <!-- VIEW 2: REAL PROCTOR LIVE WALL + INTERACTIVE TIME EXTENSION -->
                  <div v-else-if="activePreview === 'proctor'" key="proctor" class="p-6 sm:p-8 bg-white space-y-6">
                    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-4 border-b border-slate-100">
                      <div>
                        <span class="text-xs font-medium text-slate-500">Tường Camera trực tiếp · Cập nhật ảnh thu nhỏ mỗi 15 giây</span>
                        <h2 class="text-base font-semibold text-slate-900 mt-0.5">Ca thi Giữa kỳ Kiến trúc máy tính (36 thí sinh)</h2>
                      </div>
                      <div class="flex items-center gap-2 text-xs">
                        <span class="px-2.5 py-1 rounded-md bg-slate-100 text-slate-700 font-medium num">Đang thi: 34</span>
                        <span class="px-2.5 py-1 rounded-md bg-amber-50 text-amber-800 border border-amber-200 font-medium num">Cần lưu ý: 1</span>
                      </div>
                    </div>

                    <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                      <!-- Card 1: Real webcam thumbnail + Interactive +10p extend button -->
                      <div class="rounded-xl border border-slate-200 bg-[#FAF9F6] p-4 space-y-3">
                        <div class="flex items-center justify-between">
                          <div>
                            <div class="text-sm font-semibold text-slate-900">Nguyễn Mạnh Điềm</div>
                            <div class="text-xs text-slate-500 num">1771020152</div>
                          </div>
                          <span class="text-[11px] font-medium px-2 py-0.5 rounded bg-emerald-50 text-emerald-700 border border-emerald-200">Ổn định</span>
                        </div>
                        <div class="aspect-[16/10] rounded-lg overflow-hidden border border-slate-200 bg-slate-900">
                          <img :src="studentWebcam" alt="Ảnh giám sát trực tiếp của thí sinh" class="w-full h-full object-cover" />
                        </div>
                        <div class="flex items-center justify-between text-xs pt-1">
                          <span class="text-slate-600 num">Tiến độ: 32/40 câu · Còn {{ 24 + demoExtraMinutes }}p</span>
                          <button
                            @click="demoExtraMinutes += 10"
                            type="button"
                            class="px-2.5 py-1 rounded-md bg-[#1E40AF] text-white font-medium hover:bg-[#1D4ED8] active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer"
                          >
                            +10 phút
                          </button>
                        </div>
                      </div>

                      <!-- Card 2: Flagged warning student -->
                      <div class="rounded-xl border border-amber-300/90 bg-amber-50/30 p-4 flex flex-col justify-between space-y-3">
                        <div class="flex items-center justify-between">
                          <div>
                            <div class="text-sm font-semibold text-slate-900">Trần Quốc Bảo</div>
                            <div class="text-xs text-slate-500 num">1771020118</div>
                          </div>
                          <span class="text-[11px] font-medium px-2 py-0.5 rounded bg-amber-100 text-amber-800">1 cảnh báo</span>
                        </div>
                        <div class="rounded-lg border border-amber-200/80 bg-white p-3 space-y-2 text-xs">
                          <div class="flex items-center justify-between">
                            <span class="font-medium text-slate-800">Rời cửa sổ làm bài</span>
                            <span class="num text-slate-500">08:18:10</span>
                          </div>
                          <p class="text-slate-600 leading-relaxed">
                            Đã chụp ảnh màn hình lưu lên kho S3. Chờ giảng viên hậu kiểm hoặc gửi nhắc nhở.
                          </p>
                        </div>
                        <div class="flex items-center justify-between text-xs pt-1">
                          <span class="text-slate-600 num">Tiến độ: 26/40 câu · CRI 15%</span>
                          <span class="font-medium text-[#1E40AF]">Đã gửi nhắc nhở</span>
                        </div>
                      </div>

                      <!-- Card 3: Extended time student with real female student webcam -->
                      <div class="rounded-xl border border-slate-200 bg-[#FAF9F6] p-4 space-y-3">
                        <div class="flex items-center justify-between">
                          <div>
                            <div class="text-sm font-semibold text-slate-900">Lê Thị Thu Hà</div>
                            <div class="text-xs text-slate-500 num">1771020145</div>
                          </div>
                          <span class="text-[11px] font-medium px-2 py-0.5 rounded bg-blue-50 text-[#1E40AF] border border-blue-200">+15p gia hạn</span>
                        </div>
                        <div class="aspect-[16/10] rounded-lg overflow-hidden border border-slate-200 bg-slate-900">
                          <img :src="studentWebcamFemale" alt="Ảnh giám sát trực tiếp của thí sinh Lê Thị Thu Hà" class="w-full h-full object-cover object-top" />
                        </div>
                        <div class="flex items-center justify-between text-xs pt-1">
                          <span class="text-slate-600 num">Tiến độ: 29/40 câu · Khôi phục bài</span>
                          <span class="font-medium text-emerald-700">Đang làm bài</span>
                        </div>
                      </div>
                    </div>
                  </div>

                  <!-- VIEW 3: REAL CTT ITEM ANALYSIS PANEL (SINGLE-ACCENT CHART) -->
                  <div v-else key="ctt" class="p-6 sm:p-8 bg-white space-y-6">
                    <div class="grid grid-cols-2 sm:grid-cols-4 gap-4 pb-5 border-b border-slate-100">
                      <div>
                        <span class="text-xs text-slate-500 block">Điểm trung bình</span>
                        <span class="num text-2xl font-semibold text-slate-900 mt-0.5 block">7,42</span>
                      </div>
                      <div>
                        <span class="text-xs text-slate-500 block">Trung vị</span>
                        <span class="num text-2xl font-semibold text-slate-900 mt-0.5 block">7,50</span>
                      </div>
                      <div>
                        <span class="text-xs text-slate-500 block">Độ lệch chuẩn</span>
                        <span class="num text-2xl font-semibold text-slate-900 mt-0.5 block">1,18</span>
                      </div>
                      <div>
                        <span class="text-xs text-slate-500 block">Tỷ lệ đạt (≥ 4,0)</span>
                        <span class="num text-2xl font-semibold text-[#1E40AF] mt-0.5 block">88,9%</span>
                      </div>
                    </div>

                    <div class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-end">
                      <!-- Monochrome Single-Accent Score Distribution Chart -->
                      <div class="lg:col-span-5 space-y-3">
                        <div class="flex items-center justify-between text-xs">
                          <span class="font-semibold text-slate-800">Phổ điểm chữ lớp học phần</span>
                          <span class="text-slate-500">36 bài nộp</span>
                        </div>
                        <div class="h-36 pt-4 px-3 pb-2 rounded-xl border border-slate-200 bg-[#FAF9F6] flex items-end justify-between gap-3">
                          <div v-for="bar in scoreDistBars" :key="bar.grade" class="flex-1 flex flex-col items-center gap-1.5 h-full justify-end">
                            <span class="num text-[11px] font-medium text-slate-600">{{ bar.count }}</span>
                            <div class="w-full rounded-t-md transition-[background-color] duration-150" :class="bar.highlight ? 'bg-[#1E40AF]' : 'bg-slate-300'" :style="{ height: bar.height }"></div>
                            <span class="text-xs font-semibold text-slate-700">{{ bar.grade }}</span>
                          </div>
                        </div>
                      </div>

                      <!-- Item Analysis Table (Kelley 27%) -->
                      <div class="lg:col-span-7 border border-slate-200 rounded-xl overflow-hidden">
                        <table class="w-full text-left border-collapse text-xs">
                          <thead>
                            <tr class="bg-slate-50 border-b border-slate-200 text-slate-500 font-medium">
                              <th class="py-2.5 px-3.5">Câu hỏi</th>
                              <th class="py-2.5 px-3.5 text-right">Độ khó (P)</th>
                              <th class="py-2.5 px-3.5 text-right">Phân cách (D)</th>
                              <th class="py-2.5 px-3.5 text-right">Khuyến nghị</th>
                            </tr>
                          </thead>
                          <tbody class="divide-y divide-slate-100">
                            <tr>
                              <td class="py-2.5 px-3.5 font-medium text-slate-900">Câu 08 · Ánh xạ bộ nhớ đệm</td>
                              <td class="py-2.5 px-3.5 text-right num text-slate-700">0,64</td>
                              <td class="py-2.5 px-3.5 text-right num font-semibold text-emerald-700">0,48</td>
                              <td class="py-2.5 px-3.5 text-right font-medium text-emerald-700">Xuất sắc · Lưu ngân hàng</td>
                            </tr>
                            <tr>
                              <td class="py-2.5 px-3.5 font-medium text-slate-900">Câu 14 · Đường ống lệnh CPU</td>
                              <td class="py-2.5 px-3.5 text-right num text-slate-700">0,52</td>
                              <td class="py-2.5 px-3.5 text-right num font-semibold text-slate-900">0,35</td>
                              <td class="py-2.5 px-3.5 text-right font-medium text-slate-700">Đạt chuẩn đại học</td>
                            </tr>
                            <tr class="bg-rose-50/40">
                              <td class="py-2.5 px-3.5 font-medium text-slate-900">Câu 29 · Bù hai nhị phân</td>
                              <td class="py-2.5 px-3.5 text-right num text-slate-700">0,22</td>
                              <td class="py-2.5 px-3.5 text-right num font-semibold text-rose-700">-0,12</td>
                              <td class="py-2.5 px-3.5 text-right font-medium text-rose-700">Đảo chiều · Kiểm tra đáp án</td>
                            </tr>
                          </tbody>
                        </table>
                      </div>
                    </div>
                  </div>

                </Transition>
              </div>
            </div>
          </div>
        </section>

        <!-- SECTION 2: EDITORIAL FEATURE SPLIT #1 — GIÁM SÁT ĐA KÊNH & HẬU KIỂM MINH BẠCH -->
        <section class="bg-[#FAF9F6] border-t border-slate-200/80">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-24">
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-14 items-center">

              <!-- Copy -->
              <div v-reveal class="reveal-item lg:col-span-5 space-y-5">
                <span class="text-sm font-medium text-[#1E40AF] block">Giám sát đa kênh và hậu kiểm</span>
                <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em] leading-snug">
                  Cảnh báo rõ bằng chứng, giảng viên toàn quyền kết luận
                </h2>
                <p class="text-[15px] text-slate-600 leading-relaxed">
                  Thay vì tự động hủy bài gây phạt nhầm khi ánh sáng thay đổi, EduGuard phân tách vi phạm thành hai cấp độ, lưu ảnh và đoạn ghi âm ngắn lên kho đối tượng chuẩn S3 để giảng viên rà soát trên dòng thời gian.
                </p>

                <ul class="space-y-3 pt-2 border-t border-slate-200">
                  <li class="flex items-start gap-3 text-sm text-slate-700">
                    <span class="w-1.5 h-1.5 rounded-full bg-[#1E40AF] mt-2 shrink-0"></span>
                    <span><strong>Nhận diện khuôn mặt 128D trên trình duyệt:</strong> Đối chiếu ảnh hồ sơ gốc theo ngưỡng Euclid nhỏ hơn 0,50, phát hiện mất mặt hoặc có người thứ hai.</span>
                  </li>
                  <li class="flex items-start gap-3 text-sm text-slate-700">
                    <span class="w-1.5 h-1.5 rounded-full bg-[#1E40AF] mt-2 shrink-0"></span>
                    <span><strong>Chụp màn hình rời tab và bộ đệm âm thanh vòng:</strong> Chỉ ghi nhận khi phát sinh bất thường, minh bạch quyền riêng tư trước khi vào phòng thi.</span>
                  </li>
                  <li class="flex items-start gap-3 text-sm text-slate-700">
                    <span class="w-1.5 h-1.5 rounded-full bg-[#1E40AF] mt-2 shrink-0"></span>
                    <span><strong>Hậu kiểm linh hoạt:</strong> Miễn trừ cảnh báo nhầm, áp dụng trừ 0%, 25% hoặc 50% trên điểm thô gốc và xuất biên bản sự vụ mẫu A4.</span>
                  </li>
                </ul>
              </div>

              <!-- Real Photo + Authentic CRI Timeline Card -->
              <div v-reveal="{ delay: 90 }" class="reveal-item lg:col-span-7">
                <div class="bg-white rounded-2xl border border-slate-200/90 shadow-sm overflow-hidden">
                  <div class="grid grid-cols-1 sm:grid-cols-12">
                    <!-- Real Webcam Photo Column -->
                    <div class="sm:col-span-5 relative overflow-hidden bg-slate-100 min-h-[240px]">
                      <img
                        :src="studentWebcamFemale"
                        alt="Ảnh điểm danh khuôn mặt thực tế của thí sinh trong hồ sơ hậu kiểm"
                        class="photo-settle w-full h-full object-cover object-top"
                      />
                      <div class="absolute bottom-3 left-3 right-3 px-3 py-2 rounded-lg bg-slate-950/75 backdrop-blur-sm text-white text-xs">
                        <div class="font-medium">Ảnh điểm danh đầu giờ</div>
                        <div class="text-[11px] text-slate-300 num mt-0.5">08:00:12 · Lưu trữ chuẩn S3</div>
                      </div>
                    </div>

                    <!-- CRI Timeline & Review Ledger -->
                    <div class="sm:col-span-7 p-5 sm:p-6 flex flex-col justify-between gap-5">
                      <div class="flex items-start justify-between gap-3">
                        <div class="min-w-0">
                          <div class="text-xs text-slate-500">Hồ sơ hậu kiểm phiên thi</div>
                          <div class="text-base font-semibold text-slate-900 mt-0.5 truncate">Trần Thị Minh Thư</div>
                          <div class="text-xs text-slate-500 num">MSSV: 1771020134</div>
                        </div>
                        <div class="text-right shrink-0">
                          <div class="text-[11px] text-slate-500">Chỉ số CRI</div>
                          <div class="num text-sm font-semibold text-amber-700 whitespace-nowrap mt-0.5">25% · Trung bình</div>
                        </div>
                      </div>

                      <!-- 12-Segment Quiet Heatmap Bar -->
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
                          <span class="num text-emerald-700 font-medium shrink-0">Miễn trừ</span>
                        </div>
                      </div>

                      <div class="pt-2 border-t border-slate-100 flex items-center justify-between gap-3 text-xs">
                        <span class="text-slate-500 truncate">Kết luận: <strong class="text-slate-800 font-medium">Giữ nguyên điểm gốc</strong></span>
                        <span class="font-medium text-[#1E40AF] whitespace-nowrap shrink-0">Xuất biên bản A4</span>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

            </div>
          </div>
        </section>

        <!-- SECTION 3: EDITORIAL FEATURE SPLIT #2 — NGÂN HÀNG CÂU HỎI & PHÂN TÍCH CTT (REVERSED) -->
        <section class="bg-white border-t border-slate-200/80">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-24">
            <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-14 items-center">

              <!-- Real Lecturer Office Photo + Clean Matrix Strip -->
              <div v-reveal class="reveal-item lg:col-span-7 order-2 lg:order-1 space-y-4">
                <div class="rounded-2xl overflow-hidden border border-slate-200/90 shadow-sm aspect-[16/10] bg-slate-100">
                  <img
                    :src="teacherAnalytics"
                    alt="Giảng viên đại học phân tích kết quả bài thi và chỉ số độ khó câu hỏi trong văn phòng"
                    class="photo-settle w-full h-full object-cover object-center"
                  />
                </div>

                <!-- Real Matrix Quota Bar Card (Single-hue neutral + 1 accent) -->
                <div class="bg-[#FAF9F6] rounded-xl border border-slate-200/90 p-5 grid grid-cols-1 sm:grid-cols-3 gap-4">
                  <div v-for="(tier, idx) in matrixTiers" :key="tier.label" class="space-y-2">
                    <div class="flex items-center justify-between text-xs">
                      <span class="font-medium text-slate-700">{{ tier.label }}</span>
                      <span class="num font-semibold text-slate-900">{{ tier.count }}</span>
                    </div>
                    <div class="h-1.5 w-full rounded-full bg-slate-200 overflow-hidden">
                      <div
                        class="matrix-bar h-full rounded-full origin-left"
                        :class="idx === 1 ? 'bg-[#1E40AF]' : 'bg-slate-600'"
                        :style="{ width: tier.pct, '--bar-delay': `${idx * 100}ms` }"
                      ></div>
                    </div>
                  </div>
                </div>
              </div>

              <!-- Copy -->
              <div v-reveal="{ delay: 90 }" class="reveal-item lg:col-span-5 order-1 lg:order-2 space-y-5">
                <span class="text-sm font-medium text-[#1E40AF] block">Ngân hàng câu hỏi và khảo thí cổ điển</span>
                <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em] leading-snug">
                  Sinh đề theo ma trận và đo lường chất lượng từng câu hỏi
                </h2>
                <p class="text-[15px] text-slate-600 leading-relaxed">
                  Nhập hàng loạt câu hỏi từ tệp Word hoặc Excel vào ngân hàng dùng chung theo môn học, rút ngẫu nhiên bộ đề không trùng lặp theo ma trận ba mức độ và tự động đánh giá câu hỏi ngay sau khi thí sinh nộp bài.
                </p>

                <ul class="space-y-3 pt-2 border-t border-slate-200">
                  <li class="flex items-start gap-3 text-sm text-slate-700">
                    <span class="w-1.5 h-1.5 rounded-full bg-[#1E40AF] mt-2 shrink-0"></span>
                    <span><strong>Ma trận độ khó Dễ – Trung bình – Khó:</strong> Tự kiểm tra quỹ câu hỏi hiện có và cảnh báo chi tiết nếu thiếu số lượng từng mức.</span>
                  </li>
                  <li class="flex items-start gap-3 text-sm text-slate-700">
                    <span class="w-1.5 h-1.5 rounded-full bg-[#1E40AF] mt-2 shrink-0"></span>
                    <span><strong>Phương pháp Kelley 27% trên điểm thô gốc:</strong> Tự động tính độ khó P (chuẩn 0,40 ≤ P &lt; 0,85), độ phân cách D (tốt ≥ 0,30) và phát hiện câu đảo chiều (D &lt; 0).</span>
                  </li>
                  <li class="flex items-start gap-3 text-sm text-slate-700">
                    <span class="w-1.5 h-1.5 rounded-full bg-[#1E40AF] mt-2 shrink-0"></span>
                    <span><strong>Phân tích phương án nhiễu:</strong> Thống kê tỷ lệ chọn từng phương án A, B, C, D để phát hiện đáp án nhiễu vô hiệu (0% người chọn).</span>
                  </li>
                </ul>
              </div>

            </div>
          </div>
        </section>

        <!-- SECTION 4: 3-ROLE INSTITUTIONAL WORKSPACE -->
        <section class="bg-[#FAF9F6] border-t border-slate-200/80">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-20 space-y-8">

            <div v-reveal class="reveal-item flex flex-col md:flex-row md:items-end justify-between gap-4">
              <div class="space-y-1.5">
                <span class="text-sm font-medium text-[#1E40AF] block">Phân quyền hai lớp JWT</span>
                <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em]">
                  Phân tách rõ vai trò trong quy trình đào tạo
                </h2>
                <p class="text-sm text-slate-600 max-w-[58ch]">
                  Cô lập dữ liệu theo giảng viên và lớp học phần, kiểm tra chữ ký JWT và quyền sở hữu tại máy chủ trên mọi yêu cầu.
                </p>
              </div>

              <!-- Clean Segmented Control with Gliding Pill -->
              <div class="relative inline-grid grid-cols-3 p-1 rounded-lg bg-slate-200/75 self-start" role="tablist" aria-label="Chọn vai trò hệ thống">
                <span
                  aria-hidden="true"
                  class="absolute top-1 bottom-1 left-1 w-[calc((100%-8px)/3)] rounded-md bg-white shadow-sm transition-transform duration-200 ease-out motion-reduce:transition-none"
                  :style="{ transform: `translateX(${activeRoleIndex * 100}%)` }"
                ></span>
                <button
                  v-for="roleItem in roleTabs"
                  :key="roleItem.key"
                  @click="activeRole = roleItem.key"
                  type="button"
                  role="tab"
                  :aria-selected="activeRole === roleItem.key"
                  class="relative z-10 px-4 py-1.5 text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap text-center rounded-md"
                  :class="activeRole === roleItem.key ? 'text-slate-900' : 'text-slate-600 hover:text-slate-900'"
                >
                  {{ roleItem.label }}
                </button>
              </div>
            </div>

            <div v-reveal="{ delay: 80 }" class="reveal-item bg-white border border-slate-200/90 rounded-2xl shadow-sm overflow-hidden">
              <Transition name="view-fade" mode="out-in">
                <div :key="activeRole" class="grid grid-cols-1 lg:grid-cols-12 divide-y lg:divide-y-0 lg:divide-x divide-slate-200">

                  <div class="lg:col-span-5 p-6 sm:p-7 space-y-5">
                    <div class="space-y-1.5">
                      <h3 class="text-lg font-semibold text-slate-900">{{ currentRoleData.heading }}</h3>
                      <p class="text-sm text-slate-600 leading-relaxed">{{ currentRoleData.summary }}</p>
                    </div>

                    <ul class="divide-y divide-slate-100 border-t border-slate-100">
                      <li v-for="(feat, fIdx) in currentRoleData.points" :key="fIdx" class="py-3 flex items-start gap-2.5 text-sm text-slate-700">
                        <svg class="w-4 h-4 text-[#1E40AF] shrink-0 mt-0.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                          <path stroke-linecap="round" stroke-linejoin="round" d="m4.5 12.75 6 6 9-13.5" />
                        </svg>
                        <span>{{ feat }}</span>
                      </li>
                    </ul>
                  </div>

                  <div class="lg:col-span-7 p-6 sm:p-7 bg-[#FAF9F6] flex flex-col justify-between gap-4">
                    <div class="flex items-center justify-between">
                      <span class="text-xs font-semibold text-slate-800">{{ currentRoleData.tableTitle }}</span>
                      <span class="num text-xs text-slate-500">{{ currentRoleData.tableTag }}</span>
                    </div>

                    <div class="border border-slate-200 bg-white rounded-xl overflow-x-auto">
                      <table class="w-full text-left border-collapse text-xs">
                        <thead>
                          <tr class="bg-slate-50 border-b border-slate-200 text-slate-500 font-medium">
                            <th class="py-2.5 px-4">{{ currentRoleData.columns[0] }}</th>
                            <th class="py-2.5 px-4">{{ currentRoleData.columns[1] }}</th>
                            <th class="py-2.5 px-4 text-right">{{ currentRoleData.columns[2] }}</th>
                          </tr>
                        </thead>
                        <tbody class="divide-y divide-slate-100">
                          <tr v-for="(row, rowIdx) in currentRoleData.rows" :key="rowIdx" class="hover:bg-slate-50/80 transition-colors duration-150">
                            <td class="py-3 px-4 font-medium text-slate-900">{{ row.col1 }}</td>
                            <td class="py-3 px-4 text-slate-600 num">{{ row.col2 }}</td>
                            <td class="py-3 px-4 text-right font-medium" :class="row.ok ? 'text-emerald-700' : 'text-[#1E40AF]'">
                              {{ row.col3 }}
                            </td>
                          </tr>
                        </tbody>
                      </table>
                    </div>

                    <div class="flex items-center justify-between text-xs text-slate-500">
                      <span>{{ currentRoleData.footerNote }}</span>
                      <router-link :to="auth.token ? dashboardRoute : '/register'" class="font-medium text-[#1E40AF] hover:underline">
                        Trải nghiệm ngay
                      </router-link>
                    </div>
                  </div>

                </div>
              </Transition>
            </div>
          </div>
        </section>

        <!-- SECTION 5: QUIET 4-STEP EDITORIAL WORKFLOW -->
        <section class="bg-white border-t border-slate-200/80">
          <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-16 lg:py-20 space-y-10">
            <div v-reveal class="reveal-item space-y-1.5">
              <span class="text-sm font-medium text-[#1E40AF] block">Quy trình vận hành</span>
              <h2 class="landing-section text-2xl sm:text-3xl font-semibold text-slate-900 tracking-[-0.02em]">
                Bốn bước khép kín từ tạo lớp đến đánh giá đề thi
              </h2>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-8 border-t border-slate-200 pt-8">
              <div
                v-for="(step, sIdx) in workflowSteps"
                :key="sIdx"
                v-reveal="{ delay: sIdx * 80 }"
                class="reveal-item space-y-2.5"
              >
                <span class="num text-xs font-semibold text-[#1E40AF] block">0{{ sIdx + 1 }}</span>
                <h3 class="text-[15px] font-semibold text-slate-900">{{ step.title }}</h3>
                <p class="text-sm text-slate-600 leading-relaxed">{{ step.desc }}</p>
              </div>
            </div>
          </div>
        </section>

        <!-- SECTION 6: CLOSING CAMPUS ARCHITECTURE BAND -->
        <section v-reveal class="reveal-item relative overflow-hidden bg-[#0B172A] text-white">
          <img
            :src="campusBg"
            alt="Khuôn viên tòa nhà trường đại học hiện đại vào buổi chiều tối"
            class="absolute inset-0 w-full h-full object-cover object-center opacity-35 select-none pointer-events-none"
          />
          <div aria-hidden="true" class="absolute inset-0 bg-gradient-to-r from-[#0B172A]/92 via-[#0B172A]/78 to-[#0B172A]/55 pointer-events-none"></div>

          <div class="relative z-10 max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-16 flex flex-col sm:flex-row sm:items-center justify-between gap-6">
            <div class="space-y-2 max-w-[520px]">
              <h2 class="text-2xl sm:text-3xl font-semibold text-white tracking-[-0.02em]">
                Sẵn sàng tổ chức kỳ thi trên EduGuard
              </h2>
              <p class="text-sm sm:text-base text-slate-200/90 leading-relaxed">
                Vận hành trực tiếp trên trình duyệt Chrome, Edge và Brave — không cần cài đặt phần mềm khóa máy, đảm bảo minh bạch quyền riêng tư cho sinh viên.
              </p>
            </div>

            <router-link
              :to="auth.token ? dashboardRoute : '/register'"
              class="inline-flex items-center justify-center gap-2 px-5 py-2.5 text-sm font-medium rounded-lg bg-white text-[#0B172A] hover:bg-slate-100 active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap shrink-0 self-start sm:self-center"
            >
              <span>{{ auth.token ? 'Mở bảng điều khiển' : 'Tạo tài khoản miễn phí' }}</span>
              <svg class="w-4 h-4" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8">
                <path stroke-linecap="round" stroke-linejoin="round" d="M13.5 4.5 21 12m0 0-7.5 7.5M21 12H3" />
              </svg>
            </router-link>
          </div>
        </section>

      </div>

      <!-- ======================================================== -->
      <!-- TAB 2: REGULATIONS & CTT (Consolidated Guide)            -->
      <!-- ======================================================== -->
      <div v-else-if="activeTab === 'guide'" class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-10 space-y-8">
        <button
          @click="switchMainTab('hub')"
          type="button"
          class="inline-flex items-center gap-2 px-3.5 py-2 rounded-lg text-xs font-medium bg-white border border-slate-200 text-slate-700 hover:bg-slate-50 active:scale-[0.97] transition-[background-color,transform] duration-150 cursor-pointer whitespace-nowrap"
        >
          <svg class="w-3.5 h-3.5" aria-hidden="true" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8">
            <path stroke-linecap="round" stroke-linejoin="round" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
          </svg>
          <span>Về trang tổng quan</span>
        </button>

        <!-- CTT Summary -->
        <div v-reveal="{ immediate: true }" class="reveal-item bg-white border border-slate-200 rounded-2xl p-6 sm:p-8 space-y-5 shadow-sm">
          <div>
            <h2 class="text-xl font-semibold text-slate-900">Đo lường chất lượng đề thi CTT (Kelley 27%)</h2>
            <p class="text-sm text-slate-500 mt-1">Tự động phân tích sau khi kết thúc ca thi dựa trên điểm thô gốc và quy đổi phổ điểm thang 10 sang GPA 4.0.</p>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-3 border-t border-slate-200 divide-y md:divide-y-0 md:divide-x divide-slate-200 text-sm">
            <div class="py-5 md:pr-6 space-y-1.5">
              <span class="font-medium text-slate-500 text-xs block">Độ khó chuẩn (chỉ số P)</span>
              <span class="num font-semibold text-xl text-[#1E40AF] block">0,40 &le; P &lt; 0,85</span>
              <p class="text-xs text-slate-600 leading-relaxed">Tỷ lệ thí sinh trả lời đúng đạt tiêu chuẩn đánh giá bậc đại học.</p>
            </div>
            <div class="py-5 md:px-6 space-y-1.5">
              <span class="font-medium text-slate-500 text-xs block">Độ phân cách tốt (chỉ số D)</span>
              <span class="num font-semibold text-xl text-emerald-700 block">D &ge; 0,30</span>
              <p class="text-xs text-slate-600 leading-relaxed">Khả năng phân biệt rõ thí sinh nhóm điểm cao 27% và nhóm thấp 27%.</p>
            </div>
            <div class="py-5 md:pl-6 space-y-1.5">
              <span class="font-medium text-slate-500 text-xs block">Câu hỏi đảo chiều</span>
              <span class="num font-semibold text-xl text-rose-700 block">D &lt; 0</span>
              <p class="text-xs text-slate-600 leading-relaxed">Cảnh báo cần rà soát lại đáp án chuẩn hoặc câu dẫn gây hiểu nhầm.</p>
            </div>
          </div>
        </div>

        <!-- FAQ Accordion -->
        <div v-reveal="{ delay: 80 }" class="reveal-item bg-white border border-slate-200 rounded-2xl p-6 sm:p-8 space-y-4 shadow-sm">
          <h2 class="text-xl font-semibold text-slate-900">Quy chế và câu hỏi thường gặp</h2>

          <div class="divide-y divide-slate-200 border-t border-slate-200">
            <div v-for="(item, idx) in faqItems" :key="idx" class="py-4">
              <button
                @click="toggleFaq(idx)"
                type="button"
                :aria-expanded="openFaq === idx"
                class="w-full text-left flex items-center justify-between gap-4 text-sm font-medium text-slate-900 hover:text-[#1E40AF] transition-colors duration-150 cursor-pointer"
              >
                <span>{{ item.q }}</span>
                <svg
                  class="w-4 h-4 text-slate-400 shrink-0 transition-transform duration-300 ease-out motion-reduce:transition-none"
                  :class="openFaq === idx ? 'rotate-180 text-[#1E40AF]' : ''"
                  aria-hidden="true"
                  fill="none"
                  viewBox="0 0 24 24"
                  stroke="currentColor"
                  stroke-width="1.8"
                >
                  <path stroke-linecap="round" stroke-linejoin="round" d="M19 9l-7 7-7-7" />
                </svg>
              </button>
              <div class="accordion-panel" :data-open="openFaq === idx ? 'true' : 'false'">
                <div class="overflow-hidden">
                  <p class="pt-3 text-sm text-slate-600 leading-relaxed max-w-3xl">
                    {{ item.a }}
                  </p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

    </main>

    <!-- QUIET FOOTER -->
    <footer class="border-t border-slate-200 bg-white text-slate-500">
      <div class="max-w-[1200px] mx-auto px-4 sm:px-6 lg:px-8 py-6 flex flex-col sm:flex-row items-center justify-between gap-3 text-xs">
        <div class="flex items-center gap-3">
          <span class="font-semibold text-sm text-slate-900">EduGuard</span>
          <span class="h-3.5 w-px bg-slate-200" aria-hidden="true"></span>
          <span>Hệ thống Khảo thí và Giám sát trực tuyến</span>
        </div>

        <div class="flex items-center gap-5">
          <button @click="switchMainTab('guide')" type="button" class="hover:text-slate-900 transition-colors duration-150 cursor-pointer">Quy chế và CTT</button>
          <router-link to="/login" class="hover:text-slate-900 transition-colors duration-150">Đăng nhập</router-link>
        </div>
      </div>
    </footer>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, type Directive } from 'vue'
import { useAuthStore } from '../stores/auth'
import heroExamHall from '../assets/hero-exam-hall.webp'
import studentWebcam from '../assets/student-webcam.webp'
import studentWebcamFemale from '../assets/student-webcam-female.webp'
import teacherAnalytics from '../assets/teacher-analytics.webp'
import campusBg from '../assets/campus-bg.webp'

const auth = useAuthStore()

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
// BI-DIRECTIONAL EDITORIAL SCROLL REVEAL (vuốt xuống & vuốt lên mượt mà)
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
// REAL INTERACTIVE PRODUCT PREVIEW DATA
// =========================================================================
type PreviewTab = 'exam' | 'proctor' | 'ctt'
const activePreview = ref<PreviewTab>('exam')
const previewTabs: { key: PreviewTab; label: string }[] = [
  { key: 'exam', label: 'Phòng thi sinh viên' },
  { key: 'proctor', label: 'Tường Camera giám thị' },
  { key: 'ctt', label: 'Phân tích đề CTT' }
]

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
      { col1: 'TS. Nguyễn Văn An', col2: 'Giảng viên · 3 lớp', col3: 'Đang hoạt động', ok: true },
      { col1: 'ThS. Trần Thị Bình', col2: 'Giảng viên · 2 lớp', col3: 'Đang hoạt động', ok: true },
      { col1: 'Nguyễn Mạnh Điềm', col2: 'Sinh viên · 1771020152', col3: 'Đã xác thực', ok: true }
    ],
    footerNote: 'Tách biệt hoàn toàn quyền quản trị hệ thống với quyền tổ chức coi thi.'
  },
  teacher: {
    heading: 'Giảng viên và Cán bộ coi thi',
    summary: 'Xây dựng ngân hàng câu hỏi, tổ chức ca thi theo lớp học phần, giám sát trực tiếp và hậu kiểm kết quả.',
    points: [
      'Nhập danh sách sinh viên theo MSSV, tạo ngân hàng câu hỏi 3 mức độ và sinh đề theo ma trận.',
      'Theo dõi Tường Camera cập nhật 15 giây, gửi nhắc nhở và gia hạn thời gian trực tiếp (+1 đến 120 phút).',
      'Hậu kiểm dòng thời gian CRI, miễn trừ cảnh báo nhầm, trừ 0/25/50%, xuất biên bản A4 và báo cáo CTT.'
    ],
    tableTitle: 'Lớp học phần CNTT 17-07 · Kiến trúc máy tính',
    tableTag: 'Mã lớp: K7M9QP',
    columns: ['Họ tên sinh viên', 'MSSV', 'Liên kết tài khoản'],
    rows: [
      { col1: 'Nguyễn Văn An', col2: '1771020101', col3: 'Đã liên kết', ok: true },
      { col1: 'Trần Thị Bình', col2: '1771020102', col3: 'Đã liên kết', ok: true },
      { col1: 'Phạm Hoàng Nam', col2: '1771020103', col3: 'Chờ đăng ký khớp MSSV', ok: false }
    ],
    footerNote: 'Giảng viên chỉ thao tác trên lớp học phần, ngân hàng đề và ca thi do mình phụ trách.'
  },
  student: {
    heading: 'Sinh viên dự thi',
    summary: 'Xác nhận nội quy và quyền riêng tư rõ ràng, điểm danh khuôn mặt nhanh chóng và tự động lưu bài liên tục.',
    points: [
      'Nhận danh sách ca thi tự động theo lớp học phần đang theo học hoặc tham gia bằng mã phòng 6 chữ số.',
      'Đọc và xác nhận đồng ý phạm vi thu thập dữ liệu trước khi kích hoạt webcam, micro và chia sẻ màn hình.',
      'Tự động lưu đáp án chống rớt mạng, đồng bộ giờ gia hạn từ giám thị và niêm phong đáp án đến khi đóng ca.'
    ],
    tableTitle: 'Phòng thi gán tự động theo lớp học phần',
    tableTag: 'Trình duyệt Web',
    columns: ['Kỳ thi', 'Lớp học phần', 'Trạng thái'],
    rows: [
      { col1: 'Giữa kỳ Kiến trúc máy tính', col2: 'CNTT 17-07', col3: 'Mở qua lớp học phần', ok: true },
      { col1: 'Kiểm tra Hệ điều hành', col2: 'CNTT 17-07', col3: 'Mở qua lớp học phần', ok: true },
      { col1: 'Kỳ thi Olympic Tin học', col2: 'Phòng mở', col3: 'Vào bằng mã 6 chữ số', ok: false }
    ],
    footerNote: 'Đáp án chuẩn được bảo vệ hoàn toàn tại máy chủ trong suốt thời gian làm bài.'
  }
}

const currentRoleData = computed(() => roleDetails[activeRole.value])

const workflowSteps = [
  {
    title: 'Quản lý lớp học phần',
    desc: 'Tạo lớp theo học kỳ, sinh mã tham gia 6 ký tự hoặc nhập hàng loạt danh sách MSSV từ tệp bảng tính.'
  },
  {
    title: 'Ngân hàng câu hỏi và ma trận',
    desc: 'Lưu trữ câu hỏi theo môn học, 3 mức độ nhận thức và rút ngẫu nhiên bộ đề không trùng lặp.'
  },
  {
    title: 'Giám sát trực tiếp đa kênh',
    desc: 'Theo dõi Tường Camera định kỳ 15 giây, đồng bộ nhịp tim 6 giây và gia hạn thời gian khi thí sinh gặp sự cố.'
  },
  {
    title: 'Hậu kiểm, biên bản và CTT',
    desc: 'Rà soát dòng thời gian CRI, xuất biên bản sự vụ mẫu A4 và phân tích độ khó, độ phân cách theo Kelley 27%.'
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

// FAQ Accordion
const openFaq = ref<number | null>(0)
const toggleFaq = (idx: number) => {
  openFaq.value = openFaq.value === idx ? null : idx
}

const faqItems = [
  {
    q: 'Hệ thống có yêu cầu sinh viên phải cài đặt thêm phần mềm nào không?',
    a: 'Không. Toàn bộ hệ thống EduGuard hoạt động trực tiếp trên trình duyệt web (Chrome, Edge, Brave). Nhận diện khuôn mặt, thu âm bộ đệm vòng và giám sát chuyển tab chạy trực tiếp phía trình duyệt thí sinh.'
  },
  {
    q: 'Hệ thống xử lý thế nào khi thí sinh bị rớt mạng hoặc gặp sự cố trong lúc thi?',
    a: 'Mọi lựa chọn đáp án được tự động lưu liên tục về máy chủ. Khi kết nối phục hồi, hệ thống khôi phục nguyên vẹn bài làm cùng thời gian còn lại chuẩn theo đồng hồ máy chủ; giám thị có thể cấp thêm 1 đến 120 phút gia hạn trực tiếp.'
  },
  {
    q: 'Giảng viên xem lại bằng chứng vi phạm và hậu kiểm như thế nào?',
    a: 'Tại phân hệ Nhật ký vi phạm, giảng viên xem dòng thời gian CRI (0–100%), bản đồ nhiệt 12 phân đoạn, ảnh chụp màn hình/webcam và đoạn ghi âm từ kho S3; có quyền miễn trừ cảnh báo nhầm, trừ 0/25/50% trên điểm thô gốc và xuất biên bản mẫu A4.'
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

/* Subtle Hero load entrance (H1 instant, secondary items gently rise) */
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

/* Bi-directional scroll reveal (scroll down = rise gently; scroll up = glide down gently) */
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

/* Editorial photo scale-settle on scroll into view (Apple / Linear feel) */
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

/* Smooth FAQ Accordion disclosure */
.accordion-panel {
  display: grid;
  grid-template-rows: 0fr;
  opacity: 0;
  transition: grid-template-rows 0.32s cubic-bezier(0.215, 0.61, 0.355, 1), opacity 0.26s cubic-bezier(0.215, 0.61, 0.355, 1);
}
.accordion-panel[data-open="true"] {
  grid-template-rows: 1fr;
  opacity: 1;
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
