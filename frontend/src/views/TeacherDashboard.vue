<template>
  <MainLayout>
    <div class="max-w-7xl mx-auto space-y-6">
      <!-- 1. Page Header -->
      <div class="flex flex-col md:flex-row justify-between items-start md:items-end gap-4 pb-3 border-b border-[var(--color-rule)]">
        <div class="min-w-0">
          <h1 class="text-2xl font-semibold text-[var(--color-ink)] tracking-tight leading-tight">
            Tổng quan hệ thống
          </h1>
          <p class="text-sm text-[var(--color-muted)] mt-1">
            Xin chào <span class="font-medium text-[var(--color-ink)]">{{ auth.fullName || 'Giám thị' }}</span>, theo dõi danh sách ca thi và tình trạng an ninh khảo thí AI.
          </p>
        </div>

        <div class="flex items-center gap-2.5 shrink-0 flex-wrap">
          <button
            @click="exportCSV"
            type="button"
            class="dossier-btn-secondary inline-flex items-center gap-2 px-3.5 py-2 rounded-lg text-sm font-medium cursor-pointer whitespace-nowrap active:translate-y-px disabled:opacity-50 disabled:cursor-not-allowed"
          >
            <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
              <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/>
              <polyline points="7 10 12 15 17 10"/>
              <line x1="12" x2="12" y1="15" y2="3"/>
            </svg>
            <span>Xuất báo cáo CSV</span>
          </button>

          <router-link
            to="/teacher/create-exam"
            class="dossier-btn-primary inline-flex items-center gap-2 px-4 py-2 rounded-lg text-sm font-medium cursor-pointer whitespace-nowrap"
          >
            <svg aria-hidden="true" class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <line x1="12" x2="12" y1="5" y2="19"/>
              <line x1="5" x2="19" y1="12" y2="12"/>
            </svg>
            <span>Tạo đề thi</span>
          </router-link>
        </div>
      </div>

      <!-- 2. Key Metrics Strip -->
      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
          <div class="flex items-center justify-between">
            <span class="text-xs font-medium text-[var(--color-muted)]">Tổng đề thi</span>
            <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
              <path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"/>
              <path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"/>
            </svg>
          </div>
          <p class="text-2xl font-semibold text-[var(--color-ink)] num">{{ exams.length }}</p>
        </div>

        <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
          <div class="flex items-center justify-between">
            <span class="text-xs font-medium text-[var(--color-muted)]">Lượt làm bài</span>
            <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
              <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/>
              <circle cx="9" cy="7" r="4"/>
              <path d="M22 21v-2a4 4 0 0 0-3-3.87"/>
              <path d="M16 3.13a4 4 0 0 1 0 7.75"/>
            </svg>
          </div>
          <p class="text-2xl font-semibold text-[var(--color-ink)] num">{{ totalSessionsCount }}</p>
        </div>

        <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
          <div class="flex items-center justify-between">
            <span class="text-xs font-medium text-[var(--color-muted)]">Cảnh báo AI</span>
            <svg aria-hidden="true" class="w-4 h-4" :class="logs.length > 0 ? 'text-[var(--color-bad)]' : 'text-[var(--color-muted)]'" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
              <line x1="12" x2="12" y1="8" y2="12"/>
              <line x1="12" x2="12.01" y1="16" y2="16"/>
            </svg>
          </div>
          <p class="text-2xl font-semibold num" :class="logs.length > 0 ? 'text-[var(--color-bad)]' : 'text-[var(--color-ink)]'">{{ logs.length }}</p>
        </div>

        <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
          <div class="flex items-center justify-between">
            <span class="text-xs font-medium text-[var(--color-muted)]">Tỷ lệ vi phạm</span>
            <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
              <polyline points="22 7 13.5 15.5 8.5 10.5 2 17"/>
              <polyline points="16 7 22 7 22 13"/>
            </svg>
          </div>
          <p class="text-2xl font-semibold text-[var(--color-ink)] num">{{ safeViolationRate }}</p>
        </div>
      </div>

      <!-- 3. Horizontal System Analytics & Security Strip (Compact 3-Column Band) -->
      <section class="dossier-sheet rounded-xl overflow-hidden" aria-label="Phân tích hệ thống và an ninh AI">
        <!-- Strip Header -->
        <div class="px-5 py-3.5 bg-[var(--color-paper)] border-b border-[var(--color-rule)] flex flex-col sm:flex-row sm:items-center justify-between gap-2">
          <div class="flex items-center gap-2.5 min-w-0">
            <h2 class="text-base font-semibold text-[var(--color-ink)]">Phân tích hệ thống và an ninh AI</h2>
            <span class="text-xs font-medium px-2 py-0.5 rounded-md bg-[var(--color-ok-soft)] text-[var(--color-ok)] border border-[var(--color-ok-border)] inline-flex items-center gap-1 shrink-0 whitespace-nowrap">
              <svg aria-hidden="true" class="w-3 h-3" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
                <path d="m9 12 2 2 4-4"/>
              </svg>
              <span>AI Shield 4/4 sẵn sàng</span>
            </span>
          </div>

          <router-link
            to="/teacher/logs"
            class="text-xs font-semibold text-[var(--color-accent)] hover:underline inline-flex items-center gap-1 cursor-pointer whitespace-nowrap shrink-0"
          >
            <span>Mở nhật ký vi phạm và bản đồ nhiệt CRI</span>
            <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <line x1="5" x2="19" y1="12" y2="12"/>
              <polyline points="12 5 19 12 12 19"/>
            </svg>
          </router-link>
        </div>

        <!-- 3 Balanced Horizontal Columns -->
        <div class="grid grid-cols-1 lg:grid-cols-12 divide-y lg:divide-y-0 lg:divide-x divide-[var(--color-rule)] bg-[var(--color-paper-card)]">

          <!-- Column 1 (4 cols): Compact Compliance Doughnut + Summary -->
          <div class="lg:col-span-4 p-5 flex items-center gap-5">
            <div class="w-28 h-28 shrink-0 relative">
              <Doughnut v-if="chartData.datasets[0].data.length" :data="chartData" :options="chartOptions" />
              <div class="absolute inset-0 flex flex-col items-center justify-center pointer-events-none">
                <span class="text-lg font-semibold text-[var(--color-ink)] num leading-none">{{ safeComplianceRate }}</span>
                <span class="text-[11px] text-[var(--color-muted)] mt-1">{{ totalSessionsCount > 0 ? 'Tuân thủ' : 'Chưa có ca' }}</span>
              </div>
            </div>

            <div class="flex-1 min-w-0 space-y-2.5 text-xs">
              <div class="flex items-center justify-between gap-2 pb-2 border-b border-[var(--color-rule)]">
                <span class="font-medium text-[var(--color-ok)] flex items-center gap-1.5">
                  <span class="w-2 h-2 rounded-full bg-[var(--color-ok)] shrink-0"></span>
                  <span>Phiên hợp lệ</span>
                </span>
                <span class="text-[var(--color-ink)] font-semibold">
                  <span class="num">{{ cleanSessionsCount }}</span> ca
                </span>
              </div>
              <div class="flex items-center justify-between gap-2">
                <span class="font-medium text-[var(--color-bad)] flex items-center gap-1.5">
                  <span class="w-2 h-2 rounded-full bg-[var(--color-bad)] shrink-0"></span>
                  <span>Phiên có cảnh báo</span>
                </span>
                <span class="text-[var(--color-ink)] font-semibold">
                  <span class="num">{{ flaggedSessionsCount }}</span> ca
                </span>
              </div>
            </div>
          </div>

          <!-- Column 2 (4 cols): 3 Violation Category Bars -->
          <div class="lg:col-span-4 p-5 flex flex-col justify-center space-y-3 text-xs">
            <div class="flex items-center justify-between">
              <span class="font-semibold text-[var(--color-ink)]">Phân loại sự vụ AI ghi nhận</span>
              <span class="text-[var(--color-muted)]"><span class="num">{{ logs.length }}</span> sự vụ</span>
            </div>

            <div class="space-y-2.5">
              <div>
                <div class="flex items-center justify-between mb-1">
                  <span class="text-[var(--color-ink-2)]">Khuôn mặt sinh trắc</span>
                  <span class="text-[var(--color-ink)] font-medium"><span class="num">{{ faceLogsCount }}</span> vụ (<span class="num">{{ facePercent }}%</span>)</span>
                </div>
                <div class="h-1.5 bg-[var(--color-paper-2)] rounded-full overflow-hidden">
                  <div class="h-full bg-[var(--color-bad)] rounded-full" :style="{ width: `${facePercent}%` }"></div>
                </div>
              </div>

              <div>
                <div class="flex items-center justify-between mb-1">
                  <span class="text-[var(--color-ink-2)]">Rời màn hình / chuyển tab</span>
                  <span class="text-[var(--color-ink)] font-medium"><span class="num">{{ tabLogsCount }}</span> vụ (<span class="num">{{ tabPercent }}%</span>)</span>
                </div>
                <div class="h-1.5 bg-[var(--color-paper-2)] rounded-full overflow-hidden">
                  <div class="h-full bg-[var(--color-warn)] rounded-full" :style="{ width: `${tabPercent}%` }"></div>
                </div>
              </div>

              <div>
                <div class="flex items-center justify-between mb-1">
                  <span class="text-[var(--color-ink-2)]">Âm thanh môi trường</span>
                  <span class="text-[var(--color-ink)] font-medium"><span class="num">{{ audioLogsCount }}</span> vụ (<span class="num">{{ audioPercent }}%</span>)</span>
                </div>
                <div class="h-1.5 bg-[var(--color-paper-2)] rounded-full overflow-hidden">
                  <div class="h-full bg-[var(--color-accent)] rounded-full" :style="{ width: `${audioPercent}%` }"></div>
                </div>
              </div>
            </div>
          </div>

          <!-- Column 3 (4 cols): Compact Security Modules Checklist -->
          <div class="lg:col-span-4 p-5 flex flex-col justify-center space-y-2.5 text-xs">
            <span class="font-semibold text-[var(--color-ink)]">Mô-đun bảo vệ phòng thi</span>
            <div class="grid grid-cols-2 gap-x-4 gap-y-2">
              <div class="flex items-center justify-between gap-2 py-1 border-b border-[var(--color-rule)]">
                <span class="text-[var(--color-ink-2)] font-medium">Face AI</span>
                <span class="text-[11px] font-medium text-[var(--color-ok)]">Sẵn sàng</span>
              </div>
              <div class="flex items-center justify-between gap-2 py-1 border-b border-[var(--color-rule)]">
                <span class="text-[var(--color-ink-2)] font-medium">Tab Lock</span>
                <span class="text-[11px] font-medium text-[var(--color-ok)]">Kích hoạt</span>
              </div>
              <div class="flex items-center justify-between gap-2 py-1">
                <span class="text-[var(--color-ink-2)] font-medium">Web Audio</span>
                <span class="text-[11px] font-medium text-[var(--color-ok)]">Hoạt động</span>
              </div>
              <div class="flex items-center justify-between gap-2 py-1">
                <span class="text-[var(--color-ink-2)] font-medium">CRI Engine</span>
                <span class="text-[11px] font-medium text-[var(--color-ok)]">Chuẩn hóa</span>
              </div>
            </div>
            <p class="text-[11px] text-[var(--color-muted)] pt-0.5">
              Tự động lưu ảnh màn hình, ảnh webcam và tệp ghi âm nhắc bài khi phát sinh bất thường.
            </p>
          </div>

        </div>
      </section>

      <!-- 4. Full-Width Exam Ledger Table (100% Width, Ruled Rows, Zero Card-in-Card) -->
      <section class="dossier-sheet rounded-xl flex flex-col overflow-hidden" aria-label="Danh sách đề thi">

        <!-- Table Header & Controls -->
        <div class="p-5 border-b border-[var(--color-rule)] bg-[var(--color-paper)] space-y-4">
          <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div class="min-w-0">
              <div class="flex items-center gap-2.5">
                <h2 class="text-lg font-semibold text-[var(--color-ink)]">Danh sách đề thi</h2>
                <span class="text-xs font-medium px-2 py-0.5 rounded-md bg-[var(--color-paper-2)] text-[var(--color-ink-2)] border border-[var(--color-rule)]">
                  <span class="num">{{ filteredExams.length }}</span> đề
                </span>
              </div>
              <p class="text-xs text-[var(--color-muted)] mt-0.5">
                Quản lý kỳ thi khảo thí, mã phòng và truy cập phòng giám sát trực tuyến
              </p>
            </div>

            <div class="flex flex-col sm:flex-row items-stretch sm:items-center gap-2.5">
              <!-- Search Box -->
              <div class="relative min-w-[240px]">
                <svg aria-hidden="true" class="w-3.5 h-3.5 text-[var(--color-muted)] absolute left-3 top-1/2 -translate-y-1/2" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <circle cx="11" cy="11" r="8"/>
                  <line x1="21" x2="16.65" y1="21" y2="16.65"/>
                </svg>
                <input
                  v-model="examSearchQuery"
                  type="text"
                  placeholder="Tìm theo tên đề, mã phòng…"
                  aria-label="Tìm kiếm đề thi theo tên hoặc mã phòng"
                  class="w-full pl-8 pr-3 py-1.5 bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] rounded-lg text-xs text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] transition-colors duration-150"
                />
              </div>

              <router-link
                to="/teacher/create-exam"
                class="inline-flex items-center justify-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium text-[var(--color-ink)] bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer shrink-0 whitespace-nowrap"
              >
                <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <line x1="12" x2="12" y1="5" y2="19"/>
                  <line x1="5" x2="19" y1="12" y2="12"/>
                </svg>
                <span>Thêm đề thi</span>
              </router-link>
            </div>
          </div>

          <!-- Recessed Coral Groove Filter Strip -->
          <div class="dossier-groove p-1 rounded-lg inline-flex items-center gap-1 flex-wrap" role="tablist" aria-label="Bộ lọc trạng thái đề thi">
            <button
              @click="examFilterStatus = 'all'"
              type="button"
              role="tab"
              :aria-selected="examFilterStatus === 'all'"
              class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              :class="examFilterStatus === 'all' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
            >
              Tất cả (<span class="num">{{ activeExamsCount }}</span>)
            </button>
            <button
              @click="examFilterStatus = 'active'"
              type="button"
              role="tab"
              :aria-selected="examFilterStatus === 'active'"
              class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              :class="examFilterStatus === 'active' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
            >
              Đang mở thi
            </button>
            <button
              @click="examFilterStatus = 'completed'"
              type="button"
              role="tab"
              :aria-selected="examFilterStatus === 'completed'"
              class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              :class="examFilterStatus === 'completed' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
            >
              Đã kết thúc
            </button>
            <button
              @click="examFilterStatus = 'whitelist'"
              type="button"
              role="tab"
              :aria-selected="examFilterStatus === 'whitelist'"
              class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              :class="examFilterStatus === 'whitelist' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
            >
              Khóa Whitelist
            </button>
            <button
              @click="examFilterStatus = 'archived'"
              type="button"
              role="tab"
              :aria-selected="examFilterStatus === 'archived'"
              class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              :class="examFilterStatus === 'archived' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
              title="Xem các ca thi đã đóng và lưu trữ hồ sơ thanh tra"
            >
              Lưu trữ (<span class="num">{{ archivedExamsCount }}</span>)
            </button>
          </div>
        </div>

        <!-- Empty State -->
        <div v-if="filteredExams.length === 0" class="flex flex-col items-center justify-center text-[var(--color-muted)] py-16 px-4 bg-[var(--color-paper-card)]">
          <div class="w-11 h-11 rounded-xl bg-[var(--color-paper-2)] border border-[var(--color-rule)] flex items-center justify-center mb-3 text-[var(--color-muted)]">
            <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round">
              <path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"/>
              <polyline points="14 2 14 8 20 8"/>
              <circle cx="12" cy="17" r="1"/>
              <path d="M9.1 11a3 3 0 0 1 5.8 1c0 2-3 3-3 3"/>
            </svg>
          </div>
          <p class="font-semibold text-sm text-[var(--color-ink)]">Không tìm thấy đề thi phù hợp</p>
          <p class="text-xs text-[var(--color-muted)] mt-1">Thử đổi từ khóa tìm kiếm hoặc chọn bộ lọc “Tất cả”.</p>
        </div>

        <!-- Full-Width Data Table -->
        <div v-else class="overflow-x-auto bg-[var(--color-paper-card)]">
          <table class="w-full text-left border-collapse">
            <thead>
              <tr class="border-b border-[var(--color-rule)] bg-[var(--color-paper)] text-xs font-medium text-[var(--color-muted)]">
                <th scope="col" class="py-3 pl-5 pr-3 font-medium">Đề thi</th>
                <th scope="col" class="py-3 px-3 font-medium whitespace-nowrap">Trạng thái</th>
                <th scope="col" class="py-3 px-3 font-medium whitespace-nowrap">Thông số</th>
                <th scope="col" class="py-3 px-3 font-medium whitespace-nowrap">Mã phòng</th>
                <th scope="col" class="py-3 pl-3 pr-5 font-medium text-right whitespace-nowrap">Thao tác</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-[var(--color-rule)] text-sm">
              <tr
                v-for="exam in filteredExams"
                :key="exam.id"
                class="hover:bg-[var(--color-paper)] transition-colors duration-150"
              >
                <!-- Col 1: Exam Title & Secondary Flags -->
                <td class="py-4 pl-5 pr-3 align-middle min-w-[260px]">
                  <div class="flex items-center gap-3">
                    <div
                      class="w-9 h-9 rounded-lg flex items-center justify-center shrink-0 border"
                      :class="[
                        exam.activeSessionsCount > 0
                          ? 'bg-[var(--color-ok-soft)] text-[var(--color-ok)] border-[var(--color-ok-border)]'
                          : 'bg-[var(--color-paper)] text-[var(--color-ink-2)] border-[var(--color-rule)]'
                      ]"
                    >
                      <svg aria-hidden="true" v-if="exam.activeSessionsCount > 0" class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M4.9 19.1C1 15.2 1 8.8 4.9 4.9"/>
                        <path d="M7.8 16.2c-2.3-2.3-2.3-6.1 0-8.5"/>
                        <circle cx="12" cy="12" r="2"/>
                        <path d="M16.2 7.8c2.3 2.3 2.3 6.1 0 8.5"/>
                        <path d="M19.1 4.9C23 8.8 23 15.1 19.1 19"/>
                      </svg>
                      <svg aria-hidden="true" v-else-if="exam.requireWhitelist" class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                        <rect width="18" height="11" x="3" y="11" rx="2" ry="2"/>
                        <path d="M7 11V7a5 5 0 0 1 10 0v4"/>
                      </svg>
                      <svg aria-hidden="true" v-else class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M22 10v6M2 10l10-5 10 5-10 5z"/>
                        <path d="M6 12v5c3 3 9 3 12 0v-5"/>
                      </svg>
                    </div>

                    <div class="min-w-0">
                      <div class="flex items-center gap-2 flex-wrap">
                        <span class="font-semibold text-[var(--color-ink)] leading-snug" :title="exam.title">
                          {{ exam.title }}
                        </span>
                        <span v-if="exam.requireWhitelist" class="text-[11px] font-medium px-1.5 py-0.5 rounded bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)] whitespace-nowrap">
                          Whitelist
                        </span>
                        <span v-if="exam.activeSessionsCount > 0" class="text-[11px] font-medium px-1.5 py-0.5 rounded bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] whitespace-nowrap">
                          <span class="num">{{ exam.activeSessionsCount }}</span> đang thi
                        </span>
                      </div>
                      <p v-if="exam.description" class="text-xs text-[var(--color-muted)] truncate max-w-md mt-0.5">
                        {{ exam.description }}
                      </p>
                    </div>
                  </div>
                </td>

                <!-- Col 2: Status -->
                <td class="py-4 px-3 align-middle whitespace-nowrap">
                  <span
                    class="text-xs font-medium px-2.5 py-1 rounded-md border inline-flex items-center gap-1.5"
                    :class="getExamStatus(exam).class"
                  >
                    <span class="w-1.5 h-1.5 rounded-full" :class="getExamStatus(exam).dotClass"></span>
                    <span>{{ getExamStatus(exam).text }}</span>
                  </span>
                </td>

                <!-- Col 3: Structured Specs -->
                <td class="py-4 px-3 align-middle whitespace-nowrap text-xs text-[var(--color-muted)]">
                  <div class="flex items-center gap-2.5">
                    <span><span class="num text-[var(--color-ink)] font-medium">{{ exam.durationMinutes }}</span> phút</span>
                    <span class="h-3 w-px bg-[var(--color-rule-2)]" aria-hidden="true"></span>
                    <span><span class="num text-[var(--color-ink)] font-medium">{{ exam.questions?.length || 0 }}</span> câu</span>
                    <span class="h-3 w-px bg-[var(--color-rule-2)]" aria-hidden="true"></span>
                    <span><span class="num text-[var(--color-ink)] font-semibold">{{ exam.sessionsCount || 0 }}</span> lượt thi</span>
                  </div>
                </td>

                <!-- Col 4: Copyable PIN -->
                <td class="py-4 px-3 align-middle whitespace-nowrap">
                  <button
                    @click="copyPin(exam.accessCode)"
                    type="button"
                    class="inline-flex items-center gap-1.5 bg-[var(--color-paper)] hover:bg-[var(--color-paper-2)] border border-[var(--color-rule)] hover:border-[var(--color-rule-2)] px-2.5 py-1 rounded-md cursor-pointer transition-colors duration-150"
                    title="Nhấn để sao chép mã phòng"
                  >
                    <span class="num font-semibold text-[var(--color-ink)] text-xs">{{ exam.accessCode }}</span>
                    <svg aria-hidden="true" class="w-3.5 h-3.5 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                      <rect width="14" height="14" x="8" y="8" rx="2" ry="2"/>
                      <path d="M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2"/>
                    </svg>
                  </button>
                </td>

                <!-- Col 5: Clean Single-Row Action Bar -->
                <td class="py-4 pl-3 pr-5 align-middle whitespace-nowrap text-right">
                  <div class="inline-flex items-center justify-end gap-1.5">
                    <button
                      @click="openExamPreview(exam.id)"
                      type="button"
                      class="px-2.5 py-1.5 bg-[var(--color-paper-card)] hover:bg-[var(--color-paper-2)] text-[var(--color-ink-2)] hover:text-[var(--color-ink)] border border-[var(--color-rule)] rounded-lg transition-colors duration-150 inline-flex items-center gap-1.5 font-medium text-xs cursor-pointer whitespace-nowrap"
                      title="Xem trước nội dung đề thi và đáp án"
                    >
                      <svg aria-hidden="true" class="w-3.5 h-3.5 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7Z"/>
                        <circle cx="12" cy="12" r="3"/>
                      </svg>
                      <span>Xem trước</span>
                    </button>

                    <router-link
                      :to="'/teacher/create-exam?edit=' + exam.id"
                      class="px-2.5 py-1.5 bg-[var(--color-paper-card)] hover:bg-[var(--color-paper-2)] text-[var(--color-ink-2)] hover:text-[var(--color-ink)] border border-[var(--color-rule)] rounded-lg transition-colors duration-150 inline-flex items-center gap-1.5 font-medium text-xs cursor-pointer whitespace-nowrap"
                      title="Chỉnh sửa cấu hình ca thi và câu hỏi"
                    >
                      <svg aria-hidden="true" class="w-3.5 h-3.5 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M12 20h9"/>
                        <path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"/>
                      </svg>
                      <span>Sửa</span>
                    </router-link>

                    <router-link
                      :to="'/teacher/exam/' + exam.id + '/live'"
                      class="px-2.5 py-1.5 bg-[var(--color-accent-soft)] hover:bg-[var(--color-accent)] text-[var(--color-accent)] hover:text-[var(--color-accent-ink)] border border-[var(--color-accent-border)] rounded-lg transition-colors duration-150 inline-flex items-center gap-1.5 font-medium text-xs cursor-pointer whitespace-nowrap"
                      title="Vào phòng giám sát trực tiếp thí sinh qua AI Camera"
                    >
                      <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                        <polygon points="23 7 16 12 23 17 23 7"/>
                        <rect width="15" height="14" x="1" y="5" rx="2" ry="2"/>
                      </svg>
                      <span>Giám sát</span>
                    </router-link>

                    <router-link
                      :to="'/teacher/exam/' + exam.id + '/leaderboard'"
                      class="px-2.5 py-1.5 bg-[var(--color-board)] hover:bg-[var(--color-board-hover)] text-[var(--color-board-type)] border border-[var(--color-board)] rounded-lg transition-colors duration-150 inline-flex items-center gap-1.5 font-medium text-xs cursor-pointer whitespace-nowrap"
                      title="Xem bảng điểm, phân tích độ khó câu hỏi và Whitelist"
                    >
                      <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                        <line x1="18" x2="18" y1="20" y2="10"/>
                        <line x1="12" x2="12" y1="20" y2="4"/>
                        <line x1="6" x2="6" y1="20" y2="14"/>
                      </svg>
                      <span>Bảng điểm</span>
                    </router-link>

                    <button
                      v-if="exam.isArchived"
                      @click="handleToggleArchive(exam)"
                      type="button"
                      class="px-2.5 py-1.5 bg-[var(--color-warn-soft)] hover:bg-[var(--color-warn)] text-[var(--color-warn)] hover:text-[var(--color-accent-ink)] border border-[var(--color-warn-border)] rounded-lg transition-colors duration-150 inline-flex items-center gap-1.5 font-medium text-xs cursor-pointer whitespace-nowrap"
                      title="Khôi phục ca thi về danh sách hoạt động"
                    >
                      <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8"/>
                        <path d="M3 3v5h5"/>
                      </svg>
                      <span>Khôi phục</span>
                    </button>

                    <button
                      v-else-if="exam.sessionsCount > 0"
                      @click="confirmArchiveExam(exam)"
                      type="button"
                      class="p-1.5 bg-[var(--color-paper-card)] hover:bg-[var(--color-warn-soft)] text-[var(--color-muted)] hover:text-[var(--color-warn)] border border-[var(--color-rule)] hover:border-[var(--color-warn-border)] rounded-lg transition-colors duration-150 inline-flex items-center justify-center cursor-pointer"
                      :title="`Lưu trữ ca thi (${exam.sessionsCount} lượt thi, bảo tồn bằng chứng AI)`"
                      aria-label="Lưu trữ ca thi"
                    >
                      <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                        <rect width="20" height="5" x="2" y="3" rx="1"/>
                        <path d="M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8"/>
                        <path d="M10 12h4"/>
                      </svg>
                    </button>

                    <button
                      v-else
                      @click="confirmDeleteExam(exam)"
                      type="button"
                      class="p-1.5 bg-[var(--color-paper-card)] hover:bg-[var(--color-bad-soft)] text-[var(--color-muted)] hover:text-[var(--color-bad)] border border-[var(--color-rule)] hover:border-[var(--color-bad-border)] rounded-lg transition-colors duration-150 inline-flex items-center justify-center cursor-pointer"
                      title="Xóa vĩnh viễn đề thi nháp (chưa có thí sinh dự thi)"
                      aria-label="Xóa đề thi nháp"
                    >
                      <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M3 6h18"/>
                        <path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/>
                        <path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/>
                        <line x1="10" x2="10" y1="11" y2="17"/>
                        <line x1="14" x2="14" y1="11" y2="17"/>
                      </svg>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Table Footer -->
        <div class="px-5 py-3 bg-[var(--color-paper)] border-t border-[var(--color-rule)] flex items-center justify-between text-xs text-[var(--color-muted)]">
          <span>Hiển thị <strong class="num text-[var(--color-ink)]">{{ filteredExams.length }}</strong> trên tổng số <strong class="num text-[var(--color-ink)]">{{ exams.length }}</strong> đề thi</span>
          <span>Khảo thí AI EduGuard</span>
        </div>
      </section>

      <!-- EXAM PREVIEW MODAL -->
      <Teleport to="body">
        <div
          v-if="showPreviewModal"
          class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/55 transition-opacity duration-150"
          @click.self="showPreviewModal = false"
        >
          <div class="bg-[var(--color-paper-card)] rounded-xl w-full max-w-3xl max-h-[90vh] flex flex-col overflow-hidden border border-[var(--color-rule-2)] text-[var(--color-ink)]">
            <div class="p-5 border-b border-[var(--color-rule)] bg-[var(--color-paper)] flex items-start justify-between gap-4">
              <div class="min-w-0">
                <div class="flex items-center gap-2 mb-2 flex-wrap">
                  <span class="text-xs font-medium text-[var(--color-ink)] bg-[var(--color-paper-card)] px-2.5 py-0.5 rounded-md border border-[var(--color-rule)]">
                    Mã phòng: <span class="num font-semibold">{{ previewExamData?.accessCode }}</span>
                  </span>
                  <span class="text-xs font-medium text-[var(--color-ink-2)] bg-[var(--color-paper-2)] px-2.5 py-0.5 rounded-md border border-[var(--color-rule)]">
                    <span class="num">{{ previewExamData?.durationMinutes }}</span> phút
                  </span>
                  <span v-if="previewExamData?.shuffleQuestions" class="text-xs font-medium text-[var(--color-ink-2)] bg-[var(--color-paper-card)] px-2 py-0.5 rounded-md border border-[var(--color-rule)]">
                    Xáo trộn câu hỏi
                  </span>
                  <span v-if="previewExamData?.requireWhitelist" class="text-xs font-medium text-[var(--color-warn)] bg-[var(--color-warn-soft)] px-2 py-0.5 rounded-md border border-[var(--color-warn-border)]">
                    Khóa Whitelist
                  </span>
                </div>
                <h2 class="exam-preview-title text-lg font-semibold text-[var(--color-ink)] break-words min-w-0">
                  {{ previewExamData?.title }}
                </h2>
                <p class="text-xs text-[var(--color-muted)] mt-1">
                  {{ previewExamData?.description || 'Không có mô tả bổ sung' }}. Tổng cộng <span class="num">{{ previewExamData?.questions?.length || 0 }}</span> câu hỏi.
                </p>
              </div>

              <button
                @click="showPreviewModal = false"
                type="button"
                aria-label="Đóng cửa sổ xem trước đề thi"
                class="w-8 h-8 rounded-lg flex items-center justify-center text-[var(--color-muted)] hover:text-[var(--color-ink)] hover:bg-[var(--color-paper-2)] transition-colors duration-150 cursor-pointer shrink-0"
              >
                <svg aria-hidden="true" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
                </svg>
              </button>
            </div>

            <div class="flex-1 overflow-y-auto p-5 space-y-3.5 custom-scrollbar bg-[var(--color-paper)]">
              <div v-if="isPreviewLoading" class="flex flex-col items-center justify-center py-16 text-[var(--color-muted)] space-y-3">
                <svg aria-hidden="true" class="w-6 h-6 motion-safe:animate-spin text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24">
                  <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                  <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
                </svg>
                <span class="text-sm font-medium">Đang tải chi tiết đề thi…</span>
              </div>

              <div v-else-if="!previewExamData?.questions || previewExamData.questions.length === 0" class="text-center py-16">
                <div class="w-11 h-11 rounded-xl bg-[var(--color-paper-2)] border border-[var(--color-rule)] flex items-center justify-center text-[var(--color-muted)] mx-auto mb-2.5">
                  <svg aria-hidden="true" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.8" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                  </svg>
                </div>
                <p class="text-[var(--color-muted)] font-medium text-sm">Đề thi này hiện chưa có câu hỏi nào.</p>
              </div>

              <div
                v-else
                v-for="(q, idx) in previewExamData.questions"
                :key="q.id || idx"
                class="p-4 bg-[var(--color-paper-card)] rounded-xl border border-[var(--color-rule)] space-y-3"
              >
                <div class="flex items-start justify-between gap-3">
                  <h4 class="font-semibold text-sm text-[var(--color-ink)] leading-snug">
                    <span class="text-[var(--color-accent)] mr-1.5">Câu <span class="num">{{ Number(idx) + 1 }}</span>:</span>
                    {{ q.content }}
                  </h4>
                  <span class="shrink-0 text-xs text-[var(--color-muted)] bg-[var(--color-paper-2)] px-2 py-0.5 rounded-md border border-[var(--color-rule)]">
                    <span class="num">{{ q.points || 1 }}</span> điểm
                  </span>
                </div>

                <div class="grid grid-cols-1 sm:grid-cols-2 gap-2 text-xs pt-1">
                  <div
                    v-for="(opt, optIdx) in parseOptions(q.optionsJSON)"
                    :key="optIdx"
                    class="p-2.5 rounded-lg border flex items-center justify-between gap-2"
                    :class="isCorrectOption(opt, q.correctAnswer) ? 'bg-[var(--color-ok-soft)] border-[var(--color-ok-border)] text-[var(--color-ink)] font-semibold' : 'bg-[var(--color-paper)] border-[var(--color-rule)] text-[var(--color-ink-2)]'"
                  >
                    <span class="truncate">{{ opt }}</span>
                    <span v-if="isCorrectOption(opt, q.correctAnswer)" class="text-xs font-semibold text-[var(--color-ok)] shrink-0">
                      Đáp án đúng
                    </span>
                  </div>
                </div>
              </div>
            </div>

            <div class="p-4 bg-[var(--color-paper-card)] border-t border-[var(--color-rule)] flex flex-col sm:flex-row sm:items-center justify-between gap-3">
              <span class="text-xs text-[var(--color-muted)]">
                Khung giờ thi: <span class="num">{{ formatDateTime(previewExamData?.startTime) }}</span> đến <span class="num">{{ formatDateTime(previewExamData?.endTime) }}</span>
              </span>
              <div class="flex items-center gap-2">
                <router-link
                  :to="'/teacher/create-exam?edit=' + previewExamData?.id"
                  class="dossier-btn-primary px-4 py-2 rounded-lg text-xs font-medium inline-flex items-center gap-1.5 whitespace-nowrap"
                >
                  <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M12 20h9"/>
                    <path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"/>
                  </svg>
                  <span>Chỉnh sửa đề thi</span>
                </router-link>
                <button
                  @click="showPreviewModal = false"
                  type="button"
                  class="px-4 py-2 bg-[var(--color-paper-2)] hover:bg-[var(--color-paper-3)] text-[var(--color-ink)] rounded-lg text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
                >
                  Đóng
                </button>
              </div>
            </div>
          </div>
        </div>
      </Teleport>

      <!-- DELETE EXAM CONFIRMATION MODAL -->
      <Teleport to="body">
        <div
          v-if="showDeleteModal"
          class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/55 transition-opacity duration-150"
          @click.self="showDeleteModal = false"
        >
          <div class="bg-[var(--color-paper-card)] rounded-xl w-full max-w-md p-6 border border-[var(--color-rule-2)] space-y-4 text-[var(--color-ink)]">
            <div class="w-11 h-11 rounded-xl bg-[var(--color-bad-soft)] text-[var(--color-bad)] border border-[var(--color-bad-border)] flex items-center justify-center mx-auto">
              <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                <path d="M3 6h18"/>
                <path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/>
                <path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/>
                <line x1="10" x2="10" y1="11" y2="17"/>
                <line x1="14" x2="14" y1="11" y2="17"/>
              </svg>
            </div>

            <div class="text-center">
              <h3 class="text-base font-semibold text-[var(--color-ink)]">Xác nhận xóa đề thi?</h3>
              <p class="text-xs text-[var(--color-muted)] mt-1.5 leading-relaxed">
                Bạn có chắc chắn muốn xóa vĩnh viễn đề thi <strong class="text-[var(--color-ink)]">“{{ examToDelete?.title }}”</strong> (Mã phòng: <span class="num font-semibold text-[var(--color-ink)]">{{ examToDelete?.accessCode }}</span>)?
              </p>
              <div class="text-xs text-[var(--color-bad)] bg-[var(--color-bad-soft)] border border-[var(--color-bad-border)] p-3 rounded-lg mt-3 text-left flex items-start gap-2">
                <svg aria-hidden="true" class="w-4 h-4 shrink-0 mt-0.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3Z"/>
                  <line x1="12" x2="12" y1="9" y2="13"/>
                  <line x1="12" x2="12.01" y1="17" y2="17"/>
                </svg>
                <span><strong>Cảnh báo:</strong> Toàn bộ câu hỏi và lịch sử liên kết với đề thi nháp này sẽ bị xóa khỏi hệ thống.</span>
              </div>
            </div>

            <div class="flex items-center gap-2 pt-2">
              <button
                @click="showDeleteModal = false"
                type="button"
                class="flex-1 py-2 bg-[var(--color-paper-2)] hover:bg-[var(--color-paper-3)] text-[var(--color-ink)] rounded-lg text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              >
                Hủy bỏ
              </button>
              <button
                @click="handleExecuteDelete"
                type="button"
                :disabled="isDeleting"
                class="flex-1 py-2 bg-[var(--color-bad)] hover:opacity-90 text-[var(--color-accent-ink)] rounded-lg text-xs font-semibold transition-opacity duration-150 flex items-center justify-center gap-1.5 cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed whitespace-nowrap"
              >
                <svg aria-hidden="true" v-if="isDeleting" class="w-4 h-4 motion-safe:animate-spin" fill="none" viewBox="0 0 24 24">
                  <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                  <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
                </svg>
                <span>{{ isDeleting ? 'Đang xóa…' : 'Xóa vĩnh viễn' }}</span>
              </button>
            </div>
          </div>
        </div>
      </Teleport>

      <!-- ARCHIVE EXAM CONFIRMATION MODAL -->
      <Teleport to="body">
        <div
          v-if="showArchiveModal"
          class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/55 transition-opacity duration-150"
          @click.self="showArchiveModal = false"
        >
          <div class="bg-[var(--color-paper-card)] rounded-xl w-full max-w-md p-6 border border-[var(--color-rule-2)] space-y-4 text-[var(--color-ink)]">
            <div class="w-11 h-11 rounded-xl bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)] flex items-center justify-center mx-auto">
              <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">
                <rect width="20" height="5" x="2" y="3" rx="1"/>
                <path d="M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8"/>
                <path d="M10 12h4"/>
              </svg>
            </div>

            <div class="text-center">
              <h3 class="text-base font-semibold text-[var(--color-ink)]">Lưu trữ ca thi?</h3>
              <p class="text-xs text-[var(--color-muted)] mt-1.5 leading-relaxed">
                Đề thi <strong class="text-[var(--color-ink)]">“{{ examToArchive?.title }}”</strong> (Mã phòng: <span class="num font-semibold text-[var(--color-ink)]">{{ examToArchive?.accessCode }}</span>) đã ghi nhận <strong class="num text-[var(--color-ink)]">{{ examToArchive?.sessionsCount || 0 }}</strong> lượt làm bài.
              </p>
              <div class="text-xs bg-[var(--color-warn-soft)] border border-[var(--color-warn-border)] p-3 rounded-lg mt-3 text-left space-y-1">
                <p class="font-semibold flex items-center gap-1.5 text-[var(--color-warn)]">
                  <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>
                    <path d="m9 12 2 2 4-4"/>
                  </svg>
                  Bảo toàn quy chế khảo thí và bằng chứng AI
                </p>
                <p class="text-[var(--color-ink-2)] leading-normal">
                  Theo quy định thanh tra khảo thí, ca thi không thể xóa cứng nhằm bảo vệ dữ liệu điểm số và bằng chứng AI phục vụ phúc khảo. Ca thi sẽ được chuyển vào mục <strong>Lưu trữ</strong> và có thể khôi phục bất cứ lúc nào.
                </p>
              </div>
            </div>

            <div class="flex items-center gap-2 pt-2">
              <button
                @click="showArchiveModal = false"
                type="button"
                class="flex-1 py-2 bg-[var(--color-paper-2)] hover:bg-[var(--color-paper-3)] text-[var(--color-ink)] rounded-lg text-xs font-medium transition-colors duration-150 cursor-pointer whitespace-nowrap"
              >
                Hủy bỏ
              </button>
              <button
                @click="handleExecuteArchive"
                type="button"
                :disabled="isArchiving"
                class="flex-1 py-2 bg-[var(--color-board)] hover:bg-[var(--color-board-hover)] text-[var(--color-board-type)] rounded-lg text-xs font-semibold transition-colors duration-150 flex items-center justify-center gap-1.5 cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed whitespace-nowrap"
              >
                <svg aria-hidden="true" v-if="isArchiving" class="w-4 h-4 motion-safe:animate-spin" fill="none" viewBox="0 0 24 24">
                  <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                  <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
                </svg>
                <span>{{ isArchiving ? 'Đang lưu trữ…' : 'Xác nhận lưu trữ' }}</span>
              </button>
            </div>
          </div>
        </div>
      </Teleport>

    </div>
  </MainLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useAuthStore } from '../stores/auth'
import api from '../api/axios'
import { useToast } from 'vue-toastification'
import MainLayout from '../components/MainLayout.vue'

// Chart.js Setup
import { Chart as ChartJS, ArcElement, Tooltip, Legend } from 'chart.js'
import { Doughnut } from 'vue-chartjs'
ChartJS.register(ArcElement, Tooltip, Legend)

const toast = useToast()
const auth = useAuthStore()
const logs = ref<any[]>([])
const exams = ref<any[]>([])
const examSearchQuery = ref('')
const examFilterStatus = ref<'all' | 'active' | 'completed' | 'whitelist' | 'archived'>('all')

const archivedExamsCount = computed(() => exams.value.filter(e => e.isArchived).length)
const activeExamsCount = computed(() => exams.value.filter(e => !e.isArchived).length)

// Copy PIN
const copyPin = (pin: string) => {
  if (!pin) return
  navigator.clipboard.writeText(pin)
  toast.success(`Đã sao chép mã phòng ${pin} vào bộ nhớ tạm!`)
}

// ==================== EXAM PREVIEW MODAL STATE ====================
const showPreviewModal = ref(false)
const isPreviewLoading = ref(false)
const previewExamData = ref<any>(null)

const openExamPreview = async (examId: number) => {
  showPreviewModal.value = true
  isPreviewLoading.value = true
  previewExamData.value = null
  try {
    const res = await api.get(`/Exam/${examId}`)
    previewExamData.value = res.data
  } catch (err: any) {
    console.error('Failed to fetch exam details for preview:', err)
    toast.error('Không thể tải chi tiết đề thi.')
    showPreviewModal.value = false
  } finally {
    isPreviewLoading.value = false
  }
}

const parseOptions = (optionsJSON: any): string[] => {
  if (!optionsJSON) return []
  if (Array.isArray(optionsJSON)) return optionsJSON
  try {
    const parsed = JSON.parse(optionsJSON)
    return Array.isArray(parsed) ? parsed : []
  } catch {
    return []
  }
}

const isCorrectOption = (opt: string, correctAnswer: string): boolean => {
  if (!opt || !correctAnswer) return false
  const trimmedOpt = opt.trim().toLowerCase()
  const trimmedAns = correctAnswer.trim().toLowerCase()
  if (trimmedOpt === trimmedAns) return true
  const prefixMatch = trimmedOpt.match(/^([a-d])\s*[\.:\)]\s*(.*)$/i)
  if (prefixMatch) {
    const letter = prefixMatch[1]
    const text = prefixMatch[2].trim()
    if (letter === trimmedAns || text === trimmedAns) return true
  }
  return false
}

const formatDateTime = (dateStr?: string) => {
  if (!dateStr) return '---'
  try {
    return new Date(dateStr).toLocaleString('vi-VN', {
      hour: '2-digit',
      minute: '2-digit',
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    })
  } catch {
    return dateStr
  }
}

// ==================== EXAM DELETE MODAL STATE (Draft only) ====================
const showDeleteModal = ref(false)
const examToDelete = ref<any>(null)
const isDeleting = ref(false)

const confirmDeleteExam = (exam: any) => {
  examToDelete.value = exam
  showDeleteModal.value = true
}

const handleExecuteDelete = async () => {
  if (!examToDelete.value) return
  isDeleting.value = true
  try {
    await api.delete(`/Exam/${examToDelete.value.id}`)
    toast.success(`Đã xóa vĩnh viễn đề thi "${examToDelete.value.title}" thành công!`)
    showDeleteModal.value = false
    examToDelete.value = null
    await fetchData()
  } catch (err: any) {
    console.error('Failed to delete exam:', err)
    const msg = err?.response?.data?.message || 'Không thể xóa đề thi này.'
    toast.error(msg)
  } finally {
    isDeleting.value = false
  }
}

// ==================== ARCHIVE EXAM MODAL STATE (Preserve Audit & Evidence) ====================
const showArchiveModal = ref(false)
const examToArchive = ref<any>(null)
const isArchiving = ref(false)

const confirmArchiveExam = (exam: any) => {
  examToArchive.value = exam
  showArchiveModal.value = true
}

const handleExecuteArchive = async () => {
  if (!examToArchive.value) return
  isArchiving.value = true
  try {
    const res = await api.put(`/Exam/${examToArchive.value.id}/archive`)
    toast.success(res.data?.message || 'Đã lưu trữ ca thi thành công! Bằng chứng AI và điểm số được bảo toàn an toàn.')
    showArchiveModal.value = false
    examToArchive.value = null
    await fetchData()
  } catch (err: any) {
    console.error('Failed to archive exam:', err)
    toast.error(err?.response?.data?.message || 'Không thể lưu trữ ca thi này.')
  } finally {
    isArchiving.value = false
  }
}

const handleToggleArchive = async (exam: any) => {
  try {
    const res = await api.put(`/Exam/${exam.id}/archive`)
    toast.success(res.data?.message || 'Đã cập nhật trạng thái ca thi!')
    await fetchData()
  } catch (err: any) {
    console.error('Failed to toggle archive:', err)
    toast.error(err?.response?.data?.message || 'Không thể thao tác lúc này.')
  }
}

// Exam Status Helper (Tokenized Coral Semantics)
const getExamStatus = (exam: any) => {
  if (exam.isArchived) {
    return {
      text: 'Đã lưu trữ',
      class: 'bg-[var(--color-warn-soft)] text-[var(--color-warn)] border-[var(--color-warn-border)]',
      dotClass: 'bg-[var(--color-warn)]',
      type: 'archived'
    }
  }
  const now = new Date()
  const start = new Date(exam.startTime)
  const end = new Date(exam.endTime)
  if (now < start) {
    return {
      text: 'Sắp diễn ra',
      class: 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]',
      dotClass: 'bg-[var(--color-accent)]',
      type: 'upcoming'
    }
  } else if (now >= start && now <= end) {
    return {
      text: 'Đang mở thi',
      class: 'bg-[var(--color-ok-soft)] text-[var(--color-ok)] border-[var(--color-ok-border)]',
      dotClass: 'bg-[var(--color-ok)]',
      type: 'active'
    }
  } else {
    return {
      text: 'Đã kết thúc',
      class: 'bg-[var(--color-paper-2)] text-[var(--color-muted)] border-[var(--color-rule)]',
      dotClass: 'bg-[var(--color-muted)]',
      type: 'completed'
    }
  }
}

// Filtered Exams
const filteredExams = computed(() => {
  let list = exams.value

  if (examFilterStatus.value === 'archived') {
    list = list.filter(e => e.isArchived)
  } else {
    list = list.filter(e => !e.isArchived)

    if (examFilterStatus.value === 'active') {
      list = list.filter(e => getExamStatus(e).type === 'active')
    } else if (examFilterStatus.value === 'completed') {
      list = list.filter(e => getExamStatus(e).type === 'completed')
    } else if (examFilterStatus.value === 'whitelist') {
      list = list.filter(e => e.requireWhitelist)
    }
  }

  if (examSearchQuery.value.trim()) {
    const q = examSearchQuery.value.toLowerCase().trim()
    list = list.filter(e =>
      (e.title && e.title.toLowerCase().includes(q)) ||
      (e.accessCode && e.accessCode.toLowerCase().includes(q))
    )
  }

  return list
})

// Violation Breakdown Computations
const faceLogsCount = computed(() => {
  return logs.value.filter(l => {
    const t = (l.cheatingType || '').toLowerCase()
    return t.includes('mặt') || t.includes('face') || t.includes('người')
  }).length
})

const tabLogsCount = computed(() => {
  return logs.value.filter(l => {
    const t = (l.cheatingType || '').toLowerCase()
    return t.includes('tab') || t.includes('màn hình') || t.includes('cửa sổ')
  }).length
})

const audioLogsCount = computed(() => {
  return logs.value.filter(l => {
    const t = (l.cheatingType || '').toLowerCase()
    return t.includes('âm thanh') || t.includes('ồn') || t.includes('audio') || t.includes('nói')
  }).length
})

const facePercent = computed(() => {
  if (logs.value.length === 0) return 0
  return Math.round((faceLogsCount.value / logs.value.length) * 100)
})

const tabPercent = computed(() => {
  if (logs.value.length === 0) return 0
  return Math.round((tabLogsCount.value / logs.value.length) * 100)
})

const audioPercent = computed(() => {
  if (logs.value.length === 0) return 0
  return Math.round((audioLogsCount.value / logs.value.length) * 100)
})

// Real Session Metrics (grounded in Exam.sessionsCount and distinct flagged ExamSessionId)
const totalSessionsCount = computed(() => {
  return exams.value.reduce((sum, exam) => sum + (Number(exam.sessionsCount) || 0), 0)
})

const flaggedSessionsCount = computed(() => {
  const uniqueFlaggedSessions = new Set(
    logs.value
      .map(l => l.examSessionId)
      .filter((id): id is number => typeof id === 'number' && id > 0)
  )
  if (totalSessionsCount.value > 0) {
    return Math.min(uniqueFlaggedSessions.size, totalSessionsCount.value)
  }
  return uniqueFlaggedSessions.size
})

const cleanSessionsCount = computed(() => {
  return Math.max(0, totalSessionsCount.value - flaggedSessionsCount.value)
})

const safeViolationRate = computed(() => {
  if (totalSessionsCount.value === 0) return '0%'
  const rate = Math.round((flaggedSessionsCount.value / totalSessionsCount.value) * 100)
  return `${isNaN(rate) ? 0 : rate}%`
})

const safeComplianceRate = computed(() => {
  if (totalSessionsCount.value === 0) return '—'
  const rate = Math.round((cleanSessionsCount.value / totalSessionsCount.value) * 100)
  return `${isNaN(rate) ? 0 : rate}%`
})

const chartData = computed(() => {
  if (totalSessionsCount.value === 0) {
    return {
      labels: ['Chưa có lượt thi'],
      datasets: [{
        data: [1],
        backgroundColor: ['#dcdce2'],
        borderWidth: 0,
        hoverOffset: 0
      }]
    }
  }
  return {
    labels: ['Phiên hợp lệ', 'Phiên có cảnh báo'],
    datasets: [{
      data: [cleanSessionsCount.value, flaggedSessionsCount.value],
      backgroundColor: ['#317a58', '#b94435'],
      borderWidth: 0,
      hoverOffset: 3
    }]
  }
})

const chartOptions = computed(() => ({
  responsive: true,
  maintainAspectRatio: false,
  cutout: '76%',
  plugins: {
    legend: {
      display: false
    },
    tooltip: {
      enabled: totalSessionsCount.value > 0,
      backgroundColor: '#24211e',
      padding: 10,
      titleFont: { size: 13, family: 'Be Vietnam Pro, sans-serif' },
      bodyFont: { size: 12, family: 'Be Vietnam Pro, sans-serif' },
      cornerRadius: 8,
      displayColors: false
    }
  }
}))

const fetchData = async () => {
  try {
    const [resLogs, resExams] = await Promise.all([
      api.get('/CheatingLog'),
      api.get('/Exam')
    ])
    logs.value = resLogs.data || []
    exams.value = resExams.data || []
  } catch (error: any) {
    console.error('fetchData error in TeacherDashboard:', error)
    if (error?.response?.status === 401) {
      toast.error('Phiên đăng nhập đã hết hạn. Đang chuyển hướng…')
    } else {
      toast.error('Không thể tải dữ liệu từ máy chủ.')
    }
  }
}

onMounted(() => {
  fetchData()
})

const exportCSV = () => {
  if (logs.value.length === 0) return toast.warning('Không có dữ liệu để xuất!')

  const headers = ['ID', 'Ca Thi', 'Loai Vi Pham', 'Thoi Gian']
  const rows = logs.value.map(log => [
    log.id,
    log.examSessionId,
    `"${log.cheatingType}"`,
    `"${new Date(log.createdAt).toLocaleString('vi-VN')}"`
  ])

  const csvContent = 'data:text/csv;charset=utf-8,\uFEFF'
    + headers.join(',') + '\n'
    + rows.map(e => e.join(',')).join('\n')

  const encodedUri = encodeURI(csvContent)
  const link = document.createElement('a')
  link.setAttribute('href', encodedUri)
  link.setAttribute('download', 'BaoCao_ViPham.csv')
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  toast.success('Đã tải xuống báo cáo CSV!')
}
</script>

<style scoped>
h1, h2, .exam-preview-title {
  overflow-wrap: break-word;
  min-width: 0;
  text-wrap: balance;
}
.custom-scrollbar::-webkit-scrollbar { width: 6px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background-color: var(--color-rule); border-radius: 20px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background-color: var(--color-rule-2); }
</style>
