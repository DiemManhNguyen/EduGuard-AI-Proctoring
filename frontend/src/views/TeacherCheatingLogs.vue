<template>
    <div class="w-full max-w-full space-y-6 pb-12 min-w-0">
      
      <!-- 1. Header: Clean, Executive, High-contrast -->
      <div class="flex flex-col xl:flex-row xl:items-center justify-between gap-4 pb-5 border-b border-zinc-200 w-full min-w-0">
        <div class="min-w-0">
          <h1 class="text-2xl sm:text-3xl font-extrabold text-zinc-900 tracking-tight">
            Nhật ký vi phạm
          </h1>
          <p class="text-sm sm:text-base text-zinc-600 mt-1 font-medium">
            Danh sách sự vụ và bằng chứng bất thường được camera AI cùng giám sát trình duyệt ghi nhận.
          </p>
        </div>
        
        <!-- Top Action Buttons -->
        <div class="flex items-center gap-2.5 flex-wrap shrink-0">
          <!-- Auto-sync toggle -->
          <button 
            @click="toggleAutoRefresh" 
            class="flex items-center gap-2 px-3.5 py-2 rounded-xl border text-sm font-semibold transition-all cursor-pointer shadow-2xs"
            :class="autoRefresh ? 'bg-emerald-50 text-emerald-800 border-emerald-300' : 'bg-white text-zinc-700 border-zinc-300 hover:bg-zinc-50'"
            :title="autoRefresh ? 'Đang tự động cập nhật mỗi 15s' : 'Bật tự động cập nhật mỗi 15s'"
          >
            <span class="w-2.5 h-2.5 rounded-full" :class="autoRefresh ? 'bg-emerald-600 animate-pulse' : 'bg-zinc-400'"></span>
            <span>{{ autoRefresh ? 'Tự động đồng bộ: Bật' : 'Tự động đồng bộ' }}</span>
          </button>

          <!-- Export CSV -->
          <button 
            @click="exportCSV" 
            class="flex items-center gap-2 px-4 py-2 bg-white border border-zinc-300 text-zinc-800 text-sm font-semibold rounded-xl hover:bg-zinc-50 transition-colors shadow-2xs cursor-pointer"
          >
            <svg class="w-4 h-4 text-zinc-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
            </svg>
            Xuất CSV
          </button>

          <!-- Refresh Data -->
          <button 
            @click="fetchData" 
            class="flex items-center gap-2 px-4 py-2 bg-zinc-900 text-white text-sm font-semibold rounded-xl hover:bg-zinc-800 transition-colors shadow-2xs cursor-pointer"
            :disabled="loading"
          >
            <svg class="w-4 h-4" :class="{'animate-spin': loading}" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
            </svg>
            Làm mới
          </button>
        </div>
      </div>

      <!-- 2. 4 Thẻ Thống Kê & Lọc Nhanh (Không lặp bộ lọc) -->
      <div class="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
        <!-- Card 1: Tổng số sự vụ -->
        <div 
          @click="activeFilter = 'all'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-zinc-300 flex items-start justify-between"
          :class="activeFilter === 'all' ? 'border-zinc-900 ring-2 ring-zinc-900/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-zinc-500 uppercase tracking-wider">Tất cả sự vụ</span>
            <p class="text-3xl font-black text-zinc-900 mt-2">{{ logs.length }}</p>
            <p class="text-xs text-zinc-500 mt-1">{{ groupedCandidates.length }} thí sinh liên quan</p>
          </div>
          <div class="w-10 h-10 rounded-xl bg-zinc-100 flex items-center justify-center text-zinc-700 shrink-0">
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
              <line x1="12" x2="12" y1="8" y2="12"/>
              <line x1="12" x2="12.01" y1="16" y2="16"/>
            </svg>
          </div>
        </div>

        <!-- Card 2: Vi phạm cứng (Khuôn mặt & Tab/Màn hình) -->
        <div 
          @click="activeFilter = 'hard'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-rose-300 flex items-start justify-between"
          :class="activeFilter === 'hard' ? 'border-rose-600 ring-2 ring-rose-500/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-rose-700 uppercase tracking-wider">Vi phạm cứng</span>
            <p class="text-3xl font-black text-rose-600 mt-2">{{ hardLogsCount }}</p>
            <p class="text-xs text-zinc-500 mt-1">{{ faceLogsCount }} Khuôn mặt · {{ tabLogsCount }} Tab/Màn hình</p>
          </div>
          <div class="w-10 h-10 rounded-xl bg-rose-50 flex items-center justify-center text-rose-600 border border-rose-100 shrink-0">
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M3 7V5a2 2 0 0 1 2-2h2"/>
              <path d="M17 3h2a2 2 0 0 1 2 2v2"/>
              <path d="M21 17v2a2 2 0 0 1-2 2h-2"/>
              <path d="M7 21H5a2 2 0 0 1-2-2v-2"/>
              <circle cx="9" cy="9" r="1"/>
              <circle cx="15" cy="9" r="1"/>
              <path d="M10 15h4"/>
            </svg>
          </div>
        </div>

        <!-- Card 3: Cảnh báo mềm (Âm thanh, Quay đầu, Liếc mắt) -->
        <div 
          @click="activeFilter = 'soft'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-amber-300 flex items-start justify-between"
          :class="activeFilter === 'soft' ? 'border-amber-500 ring-2 ring-amber-500/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-amber-700 uppercase tracking-wider">Cảnh báo mềm</span>
            <p class="text-3xl font-black text-amber-600 mt-2">{{ softLogsCount }}</p>
            <p class="text-xs text-zinc-500 mt-1">Âm thanh, quay đầu, liếc mắt</p>
          </div>
          <div class="w-10 h-10 rounded-xl bg-amber-50 flex items-center justify-center text-amber-600 border border-amber-100 shrink-0">
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/>
              <line x1="12" x2="12" y1="9" y2="13"/>
              <line x1="12" x2="12.01" y1="17" y2="17"/>
            </svg>
          </div>
        </div>

        <!-- Card 4: Thí sinh nguy cơ cao -->
        <div 
          @click="activeFilter = 'highRisk'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-red-300 flex items-start justify-between"
          :class="activeFilter === 'highRisk' ? 'border-red-700 ring-2 ring-red-600/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-red-700 uppercase tracking-wider">Cần xử lý gấp</span>
            <p class="text-3xl font-black text-red-700 mt-2">{{ highRiskCandidatesCount }}</p>
            <p class="text-xs text-zinc-500 mt-1">Thí sinh có rủi ro ≥ 55 điểm</p>
          </div>
          <div class="w-10 h-10 rounded-xl bg-red-50 flex items-center justify-center text-red-700 border border-red-100 shrink-0">
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/>
              <circle cx="9" cy="7" r="4"/>
              <path d="M22 21v-2a4 4 0 0 0-3-3.87"/>
              <path d="M16 3.13a4 4 0 0 1 0 7.75"/>
            </svg>
          </div>
        </div>
      </div>

      <!-- 3. Thanh tìm kiếm, chọn bài thi & hướng dẫn thang điểm Rủi ro -->
      <div class="bg-white p-4 rounded-2xl border border-zinc-200 shadow-xs space-y-3">
        
        <!-- Row 1: Search + Exam Selector + View Mode Switcher -->
        <div class="flex flex-col lg:flex-row items-stretch lg:items-center justify-between gap-3">
          
          <!-- Search Input -->
          <div class="relative flex-1 min-w-[260px]">
            <!-- Lucide: Search -->
            <svg class="w-4 h-4 text-zinc-400 absolute left-3.5 top-1/2 -translate-y-1/2 pointer-events-none" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <circle cx="11" cy="11" r="8"/>
              <line x1="21" x2="16.65" y1="21" y2="16.65"/>
            </svg>
            <input 
              v-model="searchQuery" 
              type="text" 
              placeholder="Tìm theo tên thí sinh, mã sinh viên (MSSV), bài thi..." 
              class="w-full pl-10 pr-9 py-2.5 bg-zinc-50 border border-zinc-200 rounded-xl text-sm font-medium text-zinc-900 focus:bg-white focus:ring-2 focus:ring-zinc-900 outline-none transition-all placeholder:text-zinc-400"
            >
            <button 
              v-if="searchQuery" 
              @click="searchQuery = ''" 
              class="absolute right-3 top-1/2 -translate-y-1/2 text-zinc-400 hover:text-zinc-600 cursor-pointer"
            >
              <svg class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <line x1="18" x2="6" y1="6" y2="18"/>
                <line x1="6" x2="18" y1="6" y2="18"/>
              </svg>
            </button>
          </div>

          <!-- Custom Exam Selector Dropdown -->
          <div ref="examDropdownRef" class="relative min-w-[230px] shrink-0">
            <button
              type="button"
              @click="examDropdownOpen = !examDropdownOpen"
              class="w-full flex items-center justify-between gap-2 pl-3.5 pr-3 py-2.5 bg-zinc-50 hover:bg-white border rounded-xl text-sm font-semibold text-zinc-800 transition-all cursor-pointer"
              :class="examDropdownOpen ? 'bg-white border-zinc-900 ring-2 ring-zinc-900/10' : 'border-zinc-200'"
            >
              <span class="truncate">{{ selectedExamLabel }}</span>
              <svg
                class="w-4 h-4 text-zinc-500 transition-transform duration-150 shrink-0"
                :class="{ 'rotate-180': examDropdownOpen }"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                stroke-width="2"
                stroke-linecap="round"
                stroke-linejoin="round"
              >
                <polyline points="6 9 12 15 18 9"/>
              </svg>
            </button>

            <div
              v-if="examDropdownOpen"
              class="absolute right-0 mt-2 w-full sm:w-64 bg-white rounded-2xl border border-zinc-200 shadow-xl z-40 overflow-hidden"
            >
              <div v-if="uniqueExams.length > 4" class="p-2 border-b border-zinc-100 bg-zinc-50/70">
                <input
                  v-model="examFilterQuery"
                  type="text"
                  placeholder="Tìm nhanh bài thi..."
                  class="w-full px-3 py-1.5 bg-white border border-zinc-200 rounded-lg text-xs text-zinc-900 outline-none focus:border-zinc-900"
                />
              </div>

              <div class="max-h-64 overflow-y-auto p-1.5 space-y-0.5">
                <button
                  type="button"
                  @click="selectExamOption('all')"
                  class="w-full px-3 py-2 rounded-xl text-left text-xs sm:text-sm flex items-center justify-between gap-2 transition-colors cursor-pointer"
                  :class="selectedExamId === 'all' ? 'bg-zinc-900 text-white font-bold' : 'text-zinc-800 hover:bg-zinc-100 font-medium'"
                >
                  <span class="truncate">Tất cả bài thi ({{ uniqueExams.length }})</span>
                  <svg v-if="selectedExamId === 'all'" class="w-4 h-4 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                    <polyline points="20 6 9 17 4 12"/>
                  </svg>
                </button>

                <button
                  v-for="exam in filteredExamOptions"
                  :key="exam.id"
                  type="button"
                  @click="selectExamOption(exam.id)"
                  class="w-full px-3 py-2 rounded-xl text-left text-xs sm:text-sm flex items-center justify-between gap-2 transition-colors cursor-pointer"
                  :class="selectedExamId === exam.id ? 'bg-zinc-900 text-white font-bold' : 'text-zinc-800 hover:bg-zinc-100 font-medium'"
                >
                  <span class="truncate">{{ exam.title }}</span>
                  <svg v-if="selectedExamId === exam.id" class="w-4 h-4 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                    <polyline points="20 6 9 17 4 12"/>
                  </svg>
                </button>

                <div v-if="filteredExamOptions.length === 0" class="py-4 text-center text-xs text-zinc-400">
                  Không tìm thấy bài thi phù hợp
                </div>
              </div>
            </div>
          </div>

          <!-- View Mode Toggle: 2 Modes -->
          <div class="inline-flex p-1 bg-zinc-100 rounded-xl border border-zinc-200 shrink-0 self-start lg:self-auto">
            <button 
              @click="switchViewMode('grouped')"
              class="px-3 py-1.5 rounded-lg text-xs sm:text-sm font-semibold transition-all flex items-center gap-1.5 cursor-pointer"
              :class="viewMode === 'grouped' ? 'bg-white text-zinc-900 shadow-xs font-bold' : 'text-zinc-600 hover:text-zinc-900'"
              title="Gom nhóm vi phạm theo từng thí sinh"
            >
              <!-- Lucide: Users -->
              <svg class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/>
                <circle cx="9" cy="7" r="4"/>
              </svg>
              <span>Theo thí sinh</span>
            </button>
            <button 
              @click="switchViewMode('heatmap')"
              class="px-3 py-1.5 rounded-lg text-xs sm:text-sm font-semibold transition-all flex items-center gap-1.5 cursor-pointer"
              :class="viewMode === 'heatmap' ? 'bg-white text-zinc-900 shadow-xs font-bold' : 'text-zinc-600 hover:text-zinc-900'"
              title="Phân bố theo thời gian & chi tiết từng sự vụ"
            >
              <!-- Lucide: Activity -->
              <svg class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/>
              </svg>
              <span>Dòng thời gian chi tiết</span>
            </button>
          </div>

        </div>

        <!-- Compact Risk Score Guide Bar removed for clarity -->
      </div>

      <!-- 4A. VIEW MODE 1: THEO THÍ SINH (CANDIDATE CARDS - RÕ RÀNG, TINH TẾ, DỄ THEO DÕI) -->
      <div v-if="viewMode === 'grouped'" class="space-y-4">
        
        <!-- Empty State -->
        <div v-if="displayedGroupedCandidates.length === 0" class="p-12 text-center bg-white rounded-2xl border border-zinc-200 space-y-3">
          <div class="w-12 h-12 rounded-2xl bg-zinc-100 text-zinc-400 mx-auto flex items-center justify-center">
            <svg class="w-6 h-6" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round">
              <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/>
              <polyline points="22 4 12 14.01 9 11.01"/>
            </svg>
          </div>
          <h3 class="font-bold text-zinc-800 text-base">
            {{ hideReviewed && groupedCandidates.length > 0 ? 'Đã rà soát xong các ca hiện tại' : 'Không có dữ liệu thí sinh vi phạm' }}
          </h3>
          <p class="text-sm text-zinc-500 max-w-sm mx-auto">
            {{ hideReviewed && groupedCandidates.length > 0
              ? 'Các ca thi đã duyệt đang được tạm ẩn khỏi danh sách.'
              : 'Không tìm thấy hồ sơ thí sinh nào phù hợp với bài thi hoặc bộ lọc đang chọn.' }}
          </p>
          <button
            v-if="hideReviewed"
            type="button"
            @click="toggleHideReviewed"
            class="inline-flex items-center gap-2 px-4 py-2 bg-zinc-900 hover:bg-zinc-800 text-white text-xs font-bold rounded-xl transition-colors cursor-pointer"
          >
            Hiện lại các ca đã duyệt
          </button>
        </div>

        <!-- Candidate Cards Grid with Bulk Selection Bar -->
        <div v-else class="space-y-3">
          <!-- Bulk Selection Toolbar -->
          <div class="bg-white px-4 py-3 rounded-2xl border border-zinc-200 shadow-2xs flex flex-wrap items-center justify-between gap-3">
            <div class="flex flex-wrap items-center gap-3">
              <label class="inline-flex items-center gap-2.5 text-xs sm:text-sm font-semibold text-zinc-800 cursor-pointer select-none">
                <input
                  type="checkbox"
                  :checked="isAllDisplayedSelected"
                  @change="toggleSelectAllDisplayed"
                  class="w-4 h-4 rounded border-zinc-300 accent-zinc-900 cursor-pointer"
                />
                <span>Chọn tất cả ({{ displayedGroupedCandidates.length }} thí sinh)</span>
                <span v-if="selectedSessionIds.length > 0" class="px-2 py-0.5 rounded-md bg-zinc-900 text-white text-xs font-bold">
                  Đã chọn {{ selectedSessionIds.length }}
                </span>
              </label>

              <button
                type="button"
                @click="toggleHideReviewed"
                class="px-2.5 py-1 rounded-lg text-xs font-semibold border transition-colors cursor-pointer"
                :class="hideReviewed ? 'bg-emerald-50 text-emerald-700 border-emerald-200' : 'bg-zinc-50 text-zinc-600 border-zinc-200 hover:bg-zinc-100'"
              >
                {{ hideReviewed ? '✓ Đang ẩn ca đã duyệt' : 'Ẩn ca đã duyệt' }}
              </button>
            </div>

            <div v-if="selectedSessionIds.length > 0" class="flex flex-wrap items-center gap-2">
              <button
                type="button"
                @click="bulkDismissLogs(true)"
                :disabled="bulkActionLoading"
                class="px-3 py-1.5 bg-amber-50 hover:bg-amber-100 text-amber-800 border border-amber-200 rounded-xl text-xs font-bold transition-colors cursor-pointer disabled:opacity-50"
              >
                Bỏ qua lưu ý nhẹ
              </button>
              <button
                v-if="selectedInProgressCount > 0"
                type="button"
                @click="bulkWarnSelected"
                :disabled="bulkActionLoading"
                class="px-3 py-1.5 bg-[var(--color-accent-soft)] hover:opacity-90 text-[var(--color-accent)] border border-[var(--color-accent-border)] rounded-xl text-xs font-bold transition-opacity cursor-pointer disabled:opacity-50"
              >
                Nhắc nhở ({{ selectedInProgressCount }} đang thi)
              </button>
              <button
                v-if="selectedInProgressCount > 0"
                type="button"
                @click="bulkDisqualifySelected"
                :disabled="bulkActionLoading"
                class="px-3 py-1.5 bg-rose-600 hover:bg-rose-700 text-white rounded-xl text-xs font-bold transition-colors cursor-pointer disabled:opacity-50"
              >
                Đình chỉ ({{ selectedInProgressCount }} đang thi)
              </button>
              <button
                type="button"
                @click="bulkDismissLogs(false)"
                :disabled="bulkActionLoading"
                class="px-3 py-1.5 bg-white hover:bg-rose-50 text-rose-700 border border-rose-200 rounded-xl text-xs font-bold transition-colors cursor-pointer disabled:opacity-50"
              >
                Xóa toàn bộ log đã chọn
              </button>
            </div>
          </div>

          <div 
            v-for="candidate in displayedGroupedCandidates" 
            :key="candidate.examSessionId"
            class="bg-white rounded-2xl border shadow-xs overflow-hidden transition-all"
            :class="selectedSessionIds.includes(candidate.examSessionId) ? 'border-zinc-900 ring-2 ring-zinc-900/10' : 'border-zinc-200 hover:border-zinc-300'"
          >
            <!-- Card Header: Student & Actions -->
            <div class="p-4 sm:p-5 border-b border-zinc-100 flex flex-col xl:flex-row xl:items-center justify-between gap-4 bg-zinc-50/50 w-full min-w-0">
              
              <!-- Left: Checkbox + Student Info & Badges -->
              <div class="flex items-center gap-3.5 min-w-0 flex-1">
                <input
                  type="checkbox"
                  :checked="selectedSessionIds.includes(candidate.examSessionId)"
                  @change="toggleSelectSession(candidate.examSessionId)"
                  class="w-4 h-4 rounded border-zinc-300 accent-zinc-900 cursor-pointer shrink-0"
                  aria-label="Chọn thí sinh này để xử lý hàng loạt"
                />
                <!-- Avatar -->
                <div class="w-12 h-12 rounded-xl bg-zinc-200 border border-zinc-300 overflow-hidden flex items-center justify-center text-zinc-800 font-extrabold text-base shrink-0">
                  <img 
                    v-if="candidate.checkinSnapshotUrl" 
                    :src="resolveMediaUrl(candidate.checkinSnapshotUrl)" 
                    class="w-full h-full object-cover"
                    alt="Face"
                  />
                  <img 
                    v-else-if="candidate.studentAvatar" 
                    :src="resolveMediaUrl(candidate.studentAvatar)" 
                    class="w-full h-full object-cover"
                    alt="Avatar"
                  />
                  <span v-else>{{ candidate.studentName.charAt(0).toUpperCase() }}</span>
                </div>

                <div class="min-w-0 flex-1">
                  <!-- Name & Status Row -->
                  <div class="flex items-center gap-2 flex-wrap">
                    <h3 class="text-base sm:text-lg font-bold text-zinc-900 leading-snug">
                      {{ candidate.studentName }}
                    </h3>
                    <span v-if="candidate.studentUsername" class="font-mono text-xs font-medium text-zinc-600">
                      ({{ candidate.studentUsername }})
                    </span>
                    <!-- Session Status Pill -->
                    <span 
                      class="inline-flex items-center whitespace-nowrap px-2 py-0.5 rounded-md text-xs font-bold border"
                      :class="candidate.sessionStatusClass"
                    >
                      {{ candidate.sessionStatusText }}
                    </span>

                    <span
                      v-if="candidate.sessionIsReviewed"
                      class="inline-flex items-center whitespace-nowrap px-2 py-0.5 rounded-md text-xs font-bold bg-emerald-50 text-emerald-700 border border-emerald-200"
                    >
                      ✓ Đã duyệt
                    </span>

                    <span
                      v-if="candidate.sessionPenaltyPercent > 0"
                      class="inline-flex items-center whitespace-nowrap px-2 py-0.5 rounded-md text-xs font-bold bg-rose-50 text-rose-700 border border-rose-200"
                    >
                      Trừ {{ candidate.sessionPenaltyPercent }}% (Còn {{ candidate.totalScore }}đ)
                    </span>
                  </div>

                  <!-- Exam Title, Summary & Time Row -->
                  <div class="flex items-center gap-2 text-xs sm:text-sm text-zinc-600 mt-1 flex-wrap">
                    <span class="font-semibold text-zinc-800">{{ candidate.examTitle }}</span>
                    <span>&bull;</span>
                    <span v-if="candidate.hardCount > 0" class="font-bold text-rose-600">
                      {{ candidate.hardCount }} vi phạm
                    </span>
                    <span v-if="candidate.hardCount > 0 && candidate.softCount > 0" class="text-zinc-400">·</span>
                    <span v-if="candidate.softCount > 0" class="font-semibold text-amber-700">
                      {{ candidate.softCount }} lưu ý nhẹ
                    </span>
                    <span>&bull;</span>
                    <span class="text-zinc-500">Cập nhật: {{ new Date(candidate.latestLogTime).toLocaleTimeString('vi-VN') }}</span>
                  </div>
                </div>
              </div>

              <!-- Right Actions: Action Buttons -->
              <div class="flex items-center gap-2 flex-wrap shrink-0 self-start xl:self-center">
                <!-- Primary Action: Đối soát 3 chiều -->
                <button 
                  v-if="candidate.logs.length > 0"
                  @click="openModal(candidate.logs[0])"
                  class="inline-flex items-center gap-1.5 px-3.5 py-1.5 bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs sm:text-sm rounded-xl transition-all shadow-xs cursor-pointer"
                  title="Xem đối soát danh tính 3 chiều và chi tiết vi phạm"
                >
                  <!-- Lucide: Eye -->
                  <svg class="w-4 h-4 text-zinc-300" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7Z"/>
                    <circle cx="12" cy="12" r="3"/>
                  </svg>
                  <span>Đối soát ({{ candidate.logs.length }})</span>
                </button>

                <!-- Đánh dấu đã duyệt -->
                <button
                  type="button"
                  @click="toggleReviewStatus(candidate.examSessionId)"
                  class="inline-flex items-center gap-1 px-3 py-1.5 rounded-xl font-semibold text-xs sm:text-sm border transition-colors cursor-pointer"
                  :class="candidate.sessionIsReviewed ? 'bg-emerald-50 text-emerald-700 border-emerald-200 hover:bg-emerald-100' : 'bg-white text-zinc-700 border-zinc-200 hover:bg-zinc-100'"
                  title="Đánh dấu đã xem xong ca thi này"
                >
                  <span>{{ candidate.sessionIsReviewed ? '✓ Đã duyệt' : 'Đánh dấu duyệt' }}</span>
                </button>

                <!-- Trừ % điểm theo quy chế (chỉ hiện khi đã nộp bài) -->
                <BaseSelect
                  v-if="candidate.sessionStatus === 'Submitted'"
                  :modelValue="candidate.sessionPenaltyPercent"
                  :options="penaltyOptions"
                  size="xs"
                  :block="false"
                  align="right"
                  ariaLabel="Áp dụng trừ phần trăm điểm"
                  @change="applyPenalty(candidate.examSessionId, Number($event))"
                />

                <!-- Lập biên bản Button -->
                <router-link 
                  :to="'/teacher/incident-report/' + candidate.examSessionId"
                  class="inline-flex items-center gap-1.5 px-3 py-1.5 bg-white hover:bg-zinc-100 text-zinc-800 border border-zinc-200 font-semibold text-xs sm:text-sm rounded-xl transition-all shadow-2xs cursor-pointer"
                  title="In biên bản sự vụ mẫu A4 chuẩn Bộ GD&ĐT"
                >
                  <!-- Lucide: FileText -->
                  <svg class="w-4 h-4 text-zinc-500" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"/>
                    <polyline points="14 2 14 8 20 8"/>
                    <line x1="16" x2="8" y1="13" y2="13"/>
                    <line x1="16" x2="8" y1="17" y2="17"/>
                    <line x1="10" x2="8" y1="9" y2="9"/>
                  </svg>
                  <span>Biên bản</span>
                </router-link>

                <!-- Dòng thời gian Button -->
                <button 
                  @click="openCandidateTimeline(candidate.examSessionId)"
                  class="inline-flex items-center gap-1.5 px-3 py-1.5 bg-white hover:bg-zinc-100 text-zinc-800 border border-zinc-200 font-semibold text-xs sm:text-sm rounded-xl transition-all shadow-2xs cursor-pointer"
                  title="Xem bản đồ nhiệt và tua dòng thời gian chi tiết"
                >
                  <!-- Lucide: Clock -->
                  <svg class="w-4 h-4 text-zinc-500" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="12" cy="12" r="10"/>
                    <polyline points="12 6 12 12 16 14"/>
                  </svg>
                  <span>Timeline</span>
                </button>

                <!-- Đình chỉ thi (Disqualify): Only show if active and not submitted/banned -->
                <button 
                  v-if="candidate.sessionStatus !== 'Submitted' && candidate.sessionStatus !== 'Banned'"
                  @click="confirmDisqualify(candidate)"
                  class="inline-flex items-center gap-1.5 px-3 py-1.5 bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 font-bold text-xs sm:text-sm rounded-xl transition-all shadow-2xs cursor-pointer"
                  title="Đình chỉ bài thi ngay lập tức"
                >
                  <!-- Lucide: AlertOctagon -->
                  <svg class="w-4 h-4 text-rose-600" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <polygon points="7.86 2 16.14 2 22 7.86 22 16.14 16.14 22 7.86 22 2 16.14 2 7.86 7.86 2"/>
                    <line x1="12" x2="12" y1="8" y2="12"/>
                    <line x1="12" x2="12.01" y1="16" y2="16"/>
                  </svg>
                  <span>Đình chỉ</span>
                </button>
              </div>

            </div>

            <!-- Card Body: Clean Behavior List & Evidence Photos Gallery -->
            <div class="p-4 sm:p-5 space-y-4">
              
              <!-- Behavior Summary (Clean 2-group list instead of cluttered pills) -->
              <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
                <div v-if="candidate.hardItems.length > 0" class="space-y-1.5">
                  <p class="font-bold text-rose-700 uppercase tracking-wider text-[11px]">Vi phạm nghiêm trọng</p>
                  <ul class="space-y-1">
                    <li
                      v-for="item in candidate.hardItems"
                      :key="'h-' + item.type"
                      class="flex items-center justify-between gap-2 text-zinc-800 bg-rose-50/50 border border-rose-100 px-2.5 py-1.5 rounded-lg"
                    >
                      <span class="flex items-center gap-1.5 min-w-0 truncate">
                        <span class="w-1.5 h-1.5 rounded-full bg-rose-500 shrink-0"></span>
                        <span class="truncate">{{ item.type }}</span>
                      </span>
                      <span class="font-mono font-bold text-rose-700 shrink-0">{{ item.count }} lần</span>
                    </li>
                  </ul>
                </div>

                <div v-if="candidate.softItems.length > 0" class="space-y-1.5">
                  <p class="font-bold text-amber-700 uppercase tracking-wider text-[11px] flex items-center justify-between">
                    <span>Lưu ý nhẹ (AI nhắc nhở)</span>
                    <span v-if="candidate.audioCount > 0" class="normal-case font-semibold text-[var(--color-accent)]">
                      {{ candidate.audioCount }} file ghi âm
                    </span>
                  </p>
                  <ul class="space-y-1">
                    <li
                      v-for="item in candidate.softItems"
                      :key="'s-' + item.type"
                      class="flex items-center justify-between gap-2 text-zinc-700 bg-amber-50/50 border border-amber-100 px-2.5 py-1.5 rounded-lg"
                    >
                      <span class="flex items-center gap-1.5 min-w-0 truncate">
                        <span class="w-1.5 h-1.5 rounded-full bg-amber-500 shrink-0"></span>
                        <span class="truncate">{{ item.type }}</span>
                      </span>
                      <span class="font-mono font-bold text-amber-800 shrink-0">{{ item.count }} lần</span>
                    </li>
                  </ul>
                </div>
              </div>

              <!-- Evidence Photos Row -->
              <div>
                <div v-if="candidate.logsWithPhoto.length > 0" class="flex items-center gap-3 overflow-x-auto pb-1.5 w-full max-w-full min-w-0">
                  <div 
                    v-for="log in candidate.logsWithPhoto" 
                    :key="log.id"
                    @click="openModal(log)"
                    class="group flex flex-col items-start cursor-pointer shrink-0 w-32"
                  >
                    <div class="w-32 h-20 rounded-xl overflow-hidden border border-zinc-200 group-hover:border-zinc-900 group-hover:shadow-md transition-all bg-zinc-100 relative">
                      <img 
                        :src="resolveMediaUrl(log.snapshotUrl)" 
                        class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-200" 
                        alt="Bằng chứng"
                      />
                      <span
                        class="absolute top-1.5 left-1.5 px-1.5 py-0.5 rounded text-[9px] font-bold text-white"
                        :class="isSoftLog(log) ? 'bg-amber-600/90' : 'bg-rose-600/90'"
                      >
                        {{ shortLogLabel(log.cheatingType) }}
                      </span>
                    </div>
                    <!-- Time tag underneath -->
                    <span class="text-[11px] font-mono text-zinc-500 mt-1">
                      {{ new Date(log.createdAt).toLocaleTimeString('vi-VN') }}
                    </span>
                  </div>
                </div>

                <div v-else class="py-2.5 px-3 bg-zinc-50 rounded-xl border border-zinc-200 text-xs text-zinc-500 italic flex items-center gap-2">
                  <svg class="w-4 h-4 text-zinc-400 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="12" cy="12" r="10"/>
                    <line x1="12" x2="12" y1="8" y2="12"/>
                    <line x1="12" x2="12.01" y1="16" y2="16"/>
                  </svg>
                  <span>Sự vụ trình duyệt ghi nhận (không có ảnh chụp camera).</span>
                </div>
              </div>

            </div>

          </div>
        </div>

      </div>

      <!-- 4B. VIEW MODE 2: KHÔNG GIAN RÀ SOÁT 2 CỘT (HÀNG ĐỢI ƯU TIÊN + CHI TIẾT DÒNG THỜI GIAN) -->
      <div v-else-if="viewMode === 'heatmap'" class="grid grid-cols-1 lg:grid-cols-12 gap-5 items-start">

        <!-- Cột trái (4/12): Hàng đợi rà soát dọc (tối ưu cho nhiều thí sinh) -->
        <div class="lg:col-span-4 bg-white rounded-3xl border border-zinc-200 shadow-xs overflow-hidden flex flex-col">
          <div class="p-4 border-b border-zinc-200 bg-zinc-50/70 space-y-2.5">
            <div class="flex items-center justify-between gap-2">
              <div>
                <h3 class="font-bold text-sm text-zinc-900">Hàng đợi rà soát</h3>
                <p class="text-[11px] text-zinc-500">Ưu tiên thí sinh có vi phạm cứng lên đầu</p>
              </div>
              <span class="text-xs font-mono font-bold text-zinc-700 bg-white px-2.5 py-1 rounded-lg border border-zinc-200 shrink-0">
                {{ priorityQueueCandidates.length }} ca
              </span>
            </div>

            <button
              type="button"
              @click="onlyHardInQueue = !onlyHardInQueue"
              class="w-full px-3 py-1.5 rounded-xl text-xs font-semibold border transition-colors flex items-center justify-between cursor-pointer"
              :class="onlyHardInQueue ? 'bg-rose-50 text-rose-700 border-rose-200' : 'bg-white text-zinc-700 border-zinc-200 hover:bg-zinc-50'"
            >
              <span>Chỉ hiện có vi phạm cứng</span>
              <span class="font-mono text-[11px] font-bold">{{ onlyHardInQueue ? 'Đang bật' : 'Tất cả' }}</span>
            </button>
          </div>

          <div v-if="priorityQueueCandidates.length === 0" class="p-8 text-center text-xs text-zinc-500">
            Không có thí sinh nào phù hợp với bộ lọc hiện tại.
          </div>

          <div v-else class="divide-y divide-zinc-100 max-h-[680px] overflow-y-auto">
            <button
              v-for="(c, idx) in priorityQueueCandidates"
              :key="'q-' + c.examSessionId"
              type="button"
              @click="selectedHeatmapSessionId = c.examSessionId"
              class="w-full p-3.5 text-left transition-colors flex items-start gap-3 cursor-pointer"
              :class="selectedHeatmapSessionId === c.examSessionId ? 'bg-zinc-900 text-white' : 'hover:bg-zinc-50 text-zinc-900'"
            >
              <span
                class="w-6 h-6 rounded-full inline-flex items-center justify-center text-[11px] font-mono font-bold shrink-0 mt-0.5"
                :class="selectedHeatmapSessionId === c.examSessionId
                  ? 'bg-white/20 text-white'
                  : (c.hardCount > 0 ? 'bg-rose-100 text-rose-700' : 'bg-zinc-100 text-zinc-600')"
              >
                {{ idx + 1 }}
              </span>

              <div class="w-9 h-9 rounded-xl overflow-hidden bg-zinc-200 flex items-center justify-center font-bold shrink-0 text-zinc-900 text-xs">
                <img v-if="c.checkinSnapshotUrl" :src="resolveMediaUrl(c.checkinSnapshotUrl)" class="w-full h-full object-cover" />
                <img v-else-if="c.studentAvatar" :src="resolveMediaUrl(c.studentAvatar)" class="w-full h-full object-cover" />
                <span v-else>{{ c.studentName.charAt(0) }}</span>
              </div>

              <div class="min-w-0 flex-1">
                <div class="flex items-center justify-between gap-2">
                  <span class="font-bold text-sm truncate">{{ c.studentName }}</span>
                  <span
                    class="text-[10px] font-bold px-1.5 py-0.5 rounded shrink-0"
                    :class="selectedHeatmapSessionId === c.examSessionId
                      ? 'bg-white/15 text-white'
                      : (c.cri >= 55 ? 'bg-rose-50 text-rose-700' : (c.hardCount > 0 || c.cri >= 25 ? 'bg-amber-50 text-amber-800' : 'bg-zinc-100 text-zinc-600'))"
                  >
                    {{ c.cri >= 55 ? 'Nghiêm trọng' : (c.hardCount > 0 || c.cri >= 25 ? 'Cần xem xét' : 'Nhẹ') }}
                  </span>
                </div>

                <p class="text-[11px] truncate mt-0.5" :class="selectedHeatmapSessionId === c.examSessionId ? 'text-zinc-300' : 'text-zinc-500'">
                  {{ c.studentUsername || 'N/A' }} &bull; {{ c.examTitle }}
                </p>

                <div class="flex items-center gap-2 mt-1.5 text-[11px] font-semibold">
                  <span v-if="c.hardCount > 0" :class="selectedHeatmapSessionId === c.examSessionId ? 'text-rose-300' : 'text-rose-600'">
                    {{ c.hardCount }} vi phạm
                  </span>
                  <span v-if="c.softCount > 0" :class="selectedHeatmapSessionId === c.examSessionId ? 'text-amber-300' : 'text-amber-700'">
                    {{ c.softCount }} lưu ý
                  </span>
                  <span class="ml-auto text-[10px] font-normal" :class="selectedHeatmapSessionId === c.examSessionId ? 'text-zinc-300' : 'text-zinc-400'">
                    {{ c.sessionStatusText }}
                  </span>
                </div>
              </div>
            </button>
          </div>
        </div>

        <!-- Cột phải (8/12): Chi tiết dòng thời gian & bằng chứng của thí sinh đang chọn -->
        <div class="lg:col-span-8 min-w-0">
          <SessionTimelinePlayer 
            v-if="selectedHeatmapSessionId"
            :sessionId="selectedHeatmapSessionId"
            :refreshKey="timelineRefreshKey"
            @openForensic="openModal"
            @dismissEvent="deleteLog"
          />
          <div v-else class="bg-white rounded-3xl border border-zinc-200 p-12 text-center text-sm text-zinc-500">
            Chọn một thí sinh từ Hàng đợi rà soát bên trái để xem chi tiết diễn biến ca thi.
          </div>
        </div>

      </div>

      <!-- 5. MODAL ĐỐI SOÁT DANH TÍNH 3 CHIỀU & BẰNG CHỨNG PHÓNG TO (RÕ RÀNG, CHUYÊN NGHIỆP) -->
      <div 
        v-if="selectedLog" 
        class="fixed inset-0 z-50 flex items-center justify-center bg-zinc-950/70 backdrop-blur-xs p-4 sm:p-6" 
        @click="selectedLog = null"
      >
        <div 
          class="bg-white rounded-3xl max-w-4xl w-full overflow-hidden shadow-2xl border border-zinc-200 flex flex-col max-h-[92vh]" 
          @click.stop
        >
          <!-- Modal Header -->
          <div class="px-6 py-4 border-b border-zinc-200 flex items-center justify-between bg-zinc-50">
            <div>
              <div class="flex items-center gap-2.5">
                <h3 class="text-lg sm:text-xl font-bold text-zinc-900">
                  Đối soát & Thẩm định vi phạm khảo thí
                </h3>
                <span class="px-2.5 py-0.5 rounded-md text-xs font-mono font-bold bg-zinc-200 text-zinc-800">
                  Sự vụ #{{ selectedLog.id }}
                </span>
                <span
                  class="px-2.5 py-0.5 rounded-md text-xs font-bold border"
                  :class="isSoftLog(selectedLog) ? 'bg-amber-50 text-amber-800 border-amber-200' : 'bg-rose-50 text-rose-700 border-rose-200'"
                >
                  {{ isSoftLog(selectedLog) ? 'Lưu ý nhẹ' : 'Vi phạm cứng' }}
                </span>
              </div>
              <p class="text-sm text-zinc-700 mt-1.5 flex flex-wrap items-center gap-x-2 gap-y-1">
                <strong class="text-zinc-900">{{ selectedLog.studentName || 'Chưa rõ' }}</strong>
                <span v-if="selectedLog.studentUsername" class="font-mono text-xs text-zinc-500">({{ selectedLog.studentUsername }})</span>
                <span class="text-zinc-300">&bull;</span>
                <span>{{ selectedLog.examTitle }}</span>
                <span class="text-zinc-300">&bull;</span>
                <span class="font-semibold" :class="isSoftLog(selectedLog) ? 'text-amber-700' : 'text-rose-700'">{{ selectedLog.cheatingType }}</span>
                <span class="text-zinc-300">&bull;</span>
                <span class="font-mono text-xs text-zinc-500">{{ new Date(selectedLog.createdAt).toLocaleString('vi-VN') }}</span>
              </p>
            </div>
            
            <button 
              @click="selectedLog = null" 
              class="text-zinc-400 hover:text-zinc-800 p-2 rounded-xl hover:bg-zinc-100 transition-colors cursor-pointer shrink-0"
            >
              <!-- Lucide: X -->
              <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <line x1="18" x2="6" y1="6" y2="18"/>
                <line x1="6" x2="18" y1="6" y2="18"/>
              </svg>
            </button>
          </div>

          <!-- Modal Content (Gọn gàng: Chỉ đối chiếu 3 ảnh + File ghi âm nếu có) -->
          <div class="p-5 sm:p-6 overflow-y-auto space-y-5">
            
            <!-- Triple Photo Forensic Comparison -->
            <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <!-- 1. Bằng chứng vi phạm lúc đó -->
              <div class="bg-zinc-900 rounded-2xl p-3 border border-zinc-800 flex flex-col items-center justify-between">
                <div class="w-full h-48 rounded-xl overflow-hidden bg-black flex items-center justify-center relative">
                  <img 
                    v-if="selectedLog.snapshotUrl && !imageErrors[selectedLog.id]"
                    :src="resolveMediaUrl(selectedLog.snapshotUrl)"
                    @error="handleImageError(selectedLog.id)"
                    class="w-full h-full object-contain"
                    alt="Bằng chứng sự vụ"
                  />
                  <div v-else class="text-center text-zinc-400 p-3">
                    <span class="text-xs">Không có ảnh chụp</span>
                  </div>
                </div>
                <div class="w-full text-center mt-2.5">
                  <span class="inline-block px-2.5 py-1 rounded-md text-xs font-bold bg-rose-500/20 text-rose-300 border border-rose-500/30">
                    1. Lúc ghi nhận ({{ selectedLog.evidenceSource === 'screen' ? 'Màn hình' : 'Webcam' }})
                  </span>
                </div>
              </div>

              <!-- 2. Ảnh điểm danh lúc vào phòng thi -->
              <div class="bg-zinc-50 rounded-2xl p-3 border border-zinc-200 flex flex-col items-center justify-between">
                <div class="w-full h-48 rounded-xl overflow-hidden bg-zinc-100 flex items-center justify-center border border-zinc-200">
                  <img 
                    v-if="selectedLog.checkinSnapshotUrl"
                    :src="resolveMediaUrl(selectedLog.checkinSnapshotUrl)"
                    class="w-full h-full object-contain"
                    alt="Check-in Face"
                  />
                  <div v-else class="text-center text-zinc-400 p-3">
                    <span class="text-xs">Chưa có ảnh điểm danh</span>
                  </div>
                </div>
                <div class="w-full text-center mt-2.5">
                  <span class="inline-block px-2.5 py-1 rounded-md text-xs font-bold bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]">
                    2. Quét mặt vào thi
                  </span>
                </div>
              </div>

              <!-- 3. Ảnh thẻ hồ sơ đăng ký -->
              <div class="bg-zinc-50 rounded-2xl p-3 border border-zinc-200 flex flex-col items-center justify-between">
                <div class="w-full h-48 rounded-xl overflow-hidden bg-zinc-100 flex items-center justify-center border border-zinc-200">
                  <img 
                    v-if="selectedLog.studentAvatar"
                    :src="resolveMediaUrl(selectedLog.studentAvatar)"
                    class="w-full h-full object-contain"
                    alt="Avatar"
                  />
                  <div v-else class="text-center text-zinc-400 p-3">
                    <div class="w-14 h-14 rounded-full bg-zinc-200 text-zinc-700 font-extrabold flex items-center justify-center mx-auto mb-1 text-lg">
                      {{ (selectedLog.studentName || 'T').charAt(0).toUpperCase() }}
                    </div>
                    <span class="text-xs">Chưa có ảnh hồ sơ</span>
                  </div>
                </div>
                <div class="w-full text-center mt-2.5">
                  <span class="inline-block px-2.5 py-1 rounded-md text-xs font-bold bg-zinc-200 text-zinc-800 border border-zinc-300">
                    3. Ảnh hồ sơ gốc
                  </span>
                </div>
              </div>
            </div>

            <!-- Bằng chứng âm thanh (Audio clip if available) -->
            <div v-if="selectedLog.audioUrl" class="bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] rounded-2xl p-4 flex flex-col gap-2">
              <div class="flex items-center justify-between gap-2 flex-wrap">
                <span class="text-[var(--color-ink)] font-bold text-sm">Bằng chứng âm thanh (6s)</span>
              </div>
              <audio
                v-if="!audioErrors[selectedLog.id]"
                :key="selectedLog.audioUrl"
                :src="resolveMediaUrl(selectedLog.audioUrl)"
                controls
                preload="metadata"
                @error="audioErrors[selectedLog.id] = true"
                class="w-full accent-[var(--color-accent)]"
              ></audio>
              <div v-else class="p-2.5 rounded-lg bg-[var(--color-bad-soft)] border border-[var(--color-bad-border)] text-xs text-[var(--color-bad)] font-medium">
                Không thể phát tệp ghi âm cũ này.
              </div>
            </div>

          </div>

          <!-- Modal Footer Actions -->
          <div class="px-6 py-4 bg-zinc-50 border-t border-zinc-200 flex flex-wrap items-center justify-between gap-3 text-sm">
            <div class="flex items-center gap-2.5">
              <button 
                v-if="selectedLog.snapshotUrl && !imageErrors[selectedLog.id]"
                @click="downloadSnapshot(selectedLog)"
                class="px-3.5 py-2 bg-white border border-zinc-300 hover:bg-zinc-100 text-zinc-900 font-bold text-xs rounded-xl transition-colors cursor-pointer"
              >
                Tải ảnh
              </button>

              <button 
                @click="deleteLog(selectedLog.id)"
                class="px-3.5 py-2 bg-white border border-rose-200 text-rose-700 hover:bg-rose-50 font-bold text-xs rounded-xl transition-colors cursor-pointer"
                title="Xóa bản ghi này nếu giám thị xác nhận AI nhận diện nhầm"
              >
                Hủy sự vụ (Báo sai)
              </button>
            </div>

            <div class="flex items-center gap-2.5">
              <router-link 
                :to="'/teacher/incident-report/' + selectedLog.examSessionId"
                class="px-4 py-2 bg-white border border-zinc-300 hover:bg-zinc-100 text-zinc-900 font-bold text-xs rounded-xl transition-colors cursor-pointer"
              >
                Lập biên bản A4
              </router-link>

              <button 
                @click="selectedLog = null" 
                class="px-5 py-2 bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs rounded-xl transition-colors cursor-pointer"
              >
                Đóng
              </button>
            </div>
          </div>

        </div>
      </div>

    </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, computed } from 'vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import SessionTimelinePlayer from '../components/SessionTimelinePlayer.vue'
import BaseSelect from '../components/BaseSelect.vue'

const penaltyOptions = [
  { value: 0, label: 'Điểm gốc (0%)' },
  { value: 25, label: 'Trừ 25% điểm' },
  { value: 50, label: 'Trừ 50% điểm' }
]

const toast = useToast()
const logs = ref<any[]>([])
const loading = ref(false)
const searchQuery = ref('')
const activeFilter = ref<'all' | 'hard' | 'soft' | 'highRisk'>('all')
const onlyHardInQueue = ref(false)
const hideReviewed = ref(localStorage.getItem('eduguard_hide_reviewed_logs') === 'true')

const toggleHideReviewed = () => {
  hideReviewed.value = !hideReviewed.value
  localStorage.setItem('eduguard_hide_reviewed_logs', hideReviewed.value ? 'true' : 'false')
}
const timelineRefreshKey = ref(0)
const selectedSessionIds = ref<number[]>([])
const bulkActionLoading = ref(false)
const selectedExamId = ref<string | number>('all')
const examDropdownOpen = ref(false)
const examDropdownRef = ref<HTMLElement | null>(null)
const examFilterQuery = ref('')
const viewMode = ref<'grouped' | 'heatmap'>('grouped')
const selectedHeatmapSessionId = ref<number | null>(null)
const selectedLog = ref<any | null>(null)
const imageErrors = ref<Record<number, boolean>>({})
const audioErrors = ref<Record<number, boolean>>({})
const autoRefresh = ref(false)
let refreshTimer: any = null

const switchViewMode = (mode: 'grouped' | 'heatmap') => {
  viewMode.value = mode
  if (mode === 'heatmap') {
    if (!selectedHeatmapSessionId.value && priorityQueueCandidates.value.length > 0) {
      selectedHeatmapSessionId.value = priorityQueueCandidates.value[0].examSessionId
    }
  }
}

const openCandidateTimeline = (sessionId: number) => {
  selectedHeatmapSessionId.value = sessionId
  viewMode.value = 'heatmap'
}

// Fetch data
const fetchData = async () => {
  loading.value = true
  try {
    const resLogs = await api.get('/CheatingLog')
    logs.value = resLogs.data
    imageErrors.value = {}
  } catch (error) {
    toast.error("Không thể tải dữ liệu nhật ký vi phạm.")
  } finally {
    loading.value = false
  }
}

// Auto-refresh logic
const toggleAutoRefresh = () => {
  autoRefresh.value = !autoRefresh.value
  if (autoRefresh.value) {
    toast.info("Đã bật tự động cập nhật nhật ký mỗi 15 giây.")
    refreshTimer = setInterval(() => {
      fetchData()
    }, 15000)
  } else {
    if (refreshTimer) clearInterval(refreshTimer)
    toast.info("Đã tắt tự động cập nhật.")
  }
}

// Helpers
const isFaceType = (type: string) => {
  const t = (type || '').toLowerCase()
  return t.includes('khuôn mặt') || t.includes('face') || t.includes('mặt') || t.includes('người')
}

const isTabType = (type: string) => {
  const t = (type || '').toLowerCase()
  return t.includes('tab') || t.includes('màn hình') || t.includes('fullscreen') || t.includes('cửa sổ')
}

// Unique Exams List
const uniqueExams = computed(() => {
  const map = new Map<number, { id: number; title: string; count: number }>()
  logs.value.forEach(l => {
    if (l.examId && l.examTitle) {
      const existing = map.get(l.examId)
      if (existing) {
        existing.count++
      } else {
        map.set(l.examId, { id: l.examId, title: l.examTitle, count: 1 })
      }
    }
  })
  return Array.from(map.values())
})

const selectedExamLabel = computed(() => {
  if (selectedExamId.value === 'all') {
    return `Tất cả bài thi (${uniqueExams.value.length})`
  }
  const found = uniqueExams.value.find(e => e.id == selectedExamId.value)
  return found ? found.title : 'Chọn bài thi'
})

const filteredExamOptions = computed(() => {
  const q = examFilterQuery.value.trim().toLowerCase()
  if (!q) return uniqueExams.value
  return uniqueExams.value.filter(e => e.title.toLowerCase().includes(q))
})

const selectExamOption = (id: string | number) => {
  selectedExamId.value = id
  examDropdownOpen.value = false
  examFilterQuery.value = ''
}

const handleDocumentClick = (e: MouseEvent) => {
  if (examDropdownOpen.value && examDropdownRef.value && !examDropdownRef.value.contains(e.target as Node)) {
    examDropdownOpen.value = false
  }
}

const isSoftLog = (log: any) => {
  if (log?.severity === 'Soft') return true
  const t = (log?.cheatingType || '').toLowerCase()
  return t.includes('âm thanh') || t.includes('tiếng') || t.includes('quay đầu') || t.includes('liếc mắt')
}

const shortLogLabel = (type: string) => {
  const t = (type || '').toLowerCase()
  if (t.includes('tab') || t.includes('cửa sổ') || t.includes('blur')) return 'Rời Tab'
  if (t.includes('toàn màn hình')) return 'Thoát FS'
  if (t.includes('âm thanh') || t.includes('tiếng')) return 'Âm thanh'
  if (t.includes('liếc mắt')) return 'Liếc mắt'
  if (t.includes('quay đầu')) return 'Quay đầu'
  if (t.includes('nhiều người')) return 'Nhiều người'
  if (t.includes('đổi người') || t.includes('không khớp')) return 'Đổi người'
  if (t.includes('không thấy')) return 'Mất mặt'
  return 'Cảnh báo'
}

// Counts
const faceLogsCount = computed(() => logs.value.filter(l => !isSoftLog(l) && isFaceType(l.cheatingType)).length)
const tabLogsCount = computed(() => logs.value.filter(l => !isSoftLog(l) && isTabType(l.cheatingType)).length)
const softLogsCount = computed(() => logs.value.filter(l => isSoftLog(l)).length)
const hardLogsCount = computed(() => logs.value.filter(l => !isSoftLog(l)).length)

// Group Logs by Candidate Session
const groupedCandidates = computed(() => {
  const map = new Map<number, any>()

  logs.value.forEach(log => {
    const sid = log.examSessionId
    if (!map.has(sid)) {
      map.set(sid, {
        examSessionId: sid,
        studentName: log.studentName || 'Thí sinh ẩn danh',
        studentUsername: log.studentUsername || '',
        studentAvatar: log.studentAvatar || null,
        checkinSnapshotUrl: log.checkinSnapshotUrl || null,
        examId: log.examId,
        examTitle: log.examTitle || 'Chưa xác định',
        examDurationMinutes: log.examDurationMinutes || 45,
        sessionStartTime: log.sessionStartTime || null,
        sessionSubmitTime: log.sessionSubmitTime || null,
        sessionStatus: log.sessionStatus || 'InProgress',
        totalScore: log.totalScore || 0,
        sessionIsReviewed: !!log.sessionIsReviewed,
        sessionPenaltyPercent: log.sessionPenaltyPercent || 0,
        logs: [],
        logsWithPhoto: [],
        typeCounts: {} as Record<string, { count: number; isSoft: boolean }>,
        hasFaceViolation: false,
        faceCount: 0,
        tabCount: 0,
        hardCount: 0,
        softCount: 0,
        audioCount: 0,
        latestLogTime: log.createdAt
      })
    }

    const c = map.get(sid)
    const soft = isSoftLog(log)
    c.logs.push(log)
    if (log.snapshotUrl) {
      c.logsWithPhoto.push(log)
    }
    if (log.audioUrl) {
      c.audioCount++
    }
    if (!c.typeCounts[log.cheatingType]) {
      c.typeCounts[log.cheatingType] = { count: 0, isSoft: soft }
    }
    c.typeCounts[log.cheatingType].count++
    if (soft) {
      c.softCount++
    } else {
      c.hardCount++
      if (isFaceType(log.cheatingType)) {
        c.hasFaceViolation = true
        c.faceCount++
      } else if (isTabType(log.cheatingType)) {
        c.tabCount++
      }
    }
  })

  // Calculate Risk Level, CRI (0-100đ), and mini-timeline markers for each candidate
  return Array.from(map.values()).map(c => {
    // Compute CRI (Cheating Risk Index) - cảnh báo mềm có trọng số thấp (5đ)
    const hardOtherCount = Math.max(0, c.hardCount - c.faceCount - c.tabCount)
    let rawScore = (c.faceCount * 25) + (c.tabCount * 15) + (hardOtherCount * 10) + (c.softCount * 5)
    
    // Check clusters on hard violations only
    let hasClusteredViolations = false
    const sortedHardLogs = [...c.logs]
      .filter((l: any) => !isSoftLog(l))
      .sort((a: any, b: any) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime())
    for (let i = 0; i < sortedHardLogs.length - 2; i++) {
      const diffMin = (new Date(sortedHardLogs[i + 2].createdAt).getTime() - new Date(sortedHardLogs[i].createdAt).getTime()) / 60000
      if (diffMin <= 5.0) {
        hasClusteredViolations = true
        rawScore += 15
        break
      }
    }
    const cri = Math.min(Math.max(rawScore, 0), 100)
    const isHigh = c.sessionStatus === 'Banned' || cri >= 55

    let riskLevelText = 'Cần lưu ý'
    let riskLevelClass = 'bg-amber-50 text-amber-800 border-amber-200'
    let riskDotClass = 'bg-amber-500'

    if (c.sessionStatus === 'Banned') {
      riskLevelText = 'Đã đình chỉ'
      riskLevelClass = 'bg-red-50 text-red-700 border-red-300'
      riskDotClass = 'bg-red-600'
    } else if (cri >= 55) {
      riskLevelText = 'Nguy cơ cao'
      riskLevelClass = 'bg-rose-50 text-rose-700 border-rose-300'
      riskDotClass = 'bg-rose-500'
    } else if (cri < 25) {
      riskLevelText = 'An toàn'
      riskLevelClass = 'bg-emerald-50 text-emerald-700 border-emerald-200'
      riskDotClass = 'bg-emerald-500'
    }

    let criBadgeClass = 'bg-emerald-50 text-emerald-700 border-emerald-200'
    let criDotClass = 'bg-emerald-500'
    let criLevelLabel = 'An toàn'
    if (cri >= 55) {
      criBadgeClass = 'bg-rose-50 text-rose-700 border-rose-200'
      criDotClass = 'bg-rose-600'
      criLevelLabel = 'Cao'
    } else if (cri >= 25) {
      criBadgeClass = 'bg-amber-50 text-amber-800 border-amber-200'
      criDotClass = 'bg-amber-500'
      criLevelLabel = 'Trung bình'
    }

    // Mini markers for timeline preview on card
    const sortedLogs = [...c.logs].sort((a: any, b: any) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime())
    const durationMs = (c.examDurationMinutes || 45) * 60000
    const startMs = c.sessionStartTime ? new Date(c.sessionStartTime).getTime() : (sortedLogs.length > 0 ? new Date(sortedLogs[0].createdAt).getTime() - 60000 : 0)

    const miniMarkers = sortedLogs.slice(0, 15).map((l: any) => {
      let percent = 50
      if (startMs > 0 && durationMs > 0) {
        const curMs = new Date(l.createdAt).getTime()
        percent = Math.min(Math.max(Math.round(((curMs - startMs) / durationMs) * 100), 4), 96)
      }
      return {
        id: l.id,
        type: l.cheatingType,
        percent,
        isFace: isFaceType(l.cheatingType)
      }
    })

    const sessionStatusClass = c.sessionStatus === 'Banned' ? 'bg-red-50 text-red-700 border-red-200' : c.sessionStatus === 'Submitted' ? 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]' : 'bg-emerald-50 text-emerald-700 border-emerald-200'
    const sessionStatusText = c.sessionStatus === 'Banned' ? 'Đã đình chỉ' : c.sessionStatus === 'Submitted' ? 'Đã nộp bài' : 'Đang làm bài'

    const entries = Object.entries(c.typeCounts).map(([type, info]: [string, any]) => ({
      type,
      count: info.count,
      isSoft: info.isSoft
    }))
    const hardItems = entries.filter(e => !e.isSoft)
    const softItems = entries.filter(e => e.isSoft)

    return {
      ...c,
      hardItems,
      softItems,
      isHighRisk: isHigh,
      riskLevelText,
      riskLevelClass,
      riskDotClass,
      cri,
      criBadgeClass,
      criDotClass,
      criLevelLabel,
      hasClusteredViolations,
      miniMarkers,
      sessionStatusClass,
      sessionStatusText
    }
  })
})

const highRiskCandidatesCount = computed(() => {
  return groupedCandidates.value.filter(c => c.isHighRisk).length
})

const priorityQueueCandidates = computed(() => {
  let list = [...displayedGroupedCandidates.value]
  if (onlyHardInQueue.value) {
    list = list.filter(c => c.hardCount > 0)
  }
  return list.sort((a, b) => {
    const aHasHard = a.hardCount > 0 ? 1 : 0
    const bHasHard = b.hardCount > 0 ? 1 : 0
    if (bHasHard !== aHasHard) return bHasHard - aHasHard
    if (b.cri !== a.cri) return b.cri - a.cri
    return new Date(b.latestLogTime).getTime() - new Date(a.latestLogTime).getTime()
  })
})

// Filtered Candidates
const displayedGroupedCandidates = computed(() => {
  let list = groupedCandidates.value

  if (selectedExamId.value !== 'all') {
    list = list.filter(c => c.examId == selectedExamId.value)
  }

  if (activeFilter.value === 'hard') {
    list = list.filter(c => c.hardCount > 0)
  } else if (activeFilter.value === 'highRisk') {
    list = list.filter(c => c.isHighRisk)
  } else if (activeFilter.value === 'soft') {
    list = list.filter(c => c.softCount > 0)
  }

  if (hideReviewed.value) {
    list = list.filter(c => !c.sessionIsReviewed)
  }

  if (searchQuery.value.trim()) {
    const q = searchQuery.value.toLowerCase().trim()
    list = list.filter(c => 
      c.studentName.toLowerCase().includes(q) ||
      c.studentUsername.toLowerCase().includes(q) ||
      c.examTitle.toLowerCase().includes(q) ||
      c.examSessionId.toString().includes(q)
    )
  }

  return list
})

// Filtered Timeline Logs
const filteredLogs = computed(() => {
  let list = logs.value

  if (selectedExamId.value !== 'all') {
    list = list.filter(l => l.examId == selectedExamId.value)
  }

  if (activeFilter.value === 'hard') {
    list = list.filter(l => !isSoftLog(l))
  } else if (activeFilter.value === 'highRisk') {
    const highRiskSessionIds = new Set(groupedCandidates.value.filter(c => c.isHighRisk).map(c => c.examSessionId))
    list = list.filter(l => highRiskSessionIds.has(l.examSessionId))
  } else if (activeFilter.value === 'soft') {
    list = list.filter(l => isSoftLog(l))
  }

  if (searchQuery.value.trim()) {
    const q = searchQuery.value.toLowerCase().trim()
    list = list.filter(log => 
      (log.studentName && log.studentName.toLowerCase().includes(q)) ||
      (log.studentUsername && log.studentUsername.toLowerCase().includes(q)) ||
      (log.examTitle && log.examTitle.toLowerCase().includes(q)) ||
      (log.cheatingType && log.cheatingType.toLowerCase().includes(q)) ||
      log.examSessionId.toString().includes(q)
    )
  }

  return list
})

// Modal & Image Handlers
const handleImageError = (id: number) => {
  imageErrors.value[id] = true
}

const openModal = (log: any) => {
  selectedLog.value = log
}

const downloadSnapshot = (log: any) => {
  if (!log.snapshotUrl) return
  const link = document.createElement('a')
  link.href = resolveMediaUrl(log.snapshotUrl)
  link.download = `BangChung_${log.studentName || 'ThiSinh'}_${log.id}.jpg`
  link.target = '_blank'
  link.click()
}

// Delete / Dismiss false-alarm log
const deleteLog = async (id: number) => {
  if (!confirm("Giám thị có chắc chắn muốn hủy / xóa sự vụ này không? (Sử dụng khi xác nhận AI nhận diện nhầm)")) {
    return
  }

  try {
    await api.delete(`/CheatingLog/${id}`)
    toast.success("Đã xóa bản ghi sự vụ thành công.")
    if (selectedLog.value && selectedLog.value.id === id) {
      selectedLog.value = null
    }
    timelineRefreshKey.value++
    await fetchData()
  } catch (error) {
    toast.error("Không thể xóa bản ghi vi phạm.")
  }
}

const isAllDisplayedSelected = computed(() => {
  if (displayedGroupedCandidates.value.length === 0) return false
  return displayedGroupedCandidates.value.every(c => selectedSessionIds.value.includes(c.examSessionId))
})

const selectedInProgressCount = computed(() => {
  return displayedGroupedCandidates.value.filter(
    c => selectedSessionIds.value.includes(c.examSessionId) && c.sessionStatus === 'InProgress'
  ).length
})

const toggleSelectSession = (sessionId: number) => {
  const idx = selectedSessionIds.value.indexOf(sessionId)
  if (idx >= 0) {
    selectedSessionIds.value.splice(idx, 1)
  } else {
    selectedSessionIds.value.push(sessionId)
  }
}

const toggleSelectAllDisplayed = () => {
  if (isAllDisplayedSelected.value) {
    selectedSessionIds.value = []
  } else {
    selectedSessionIds.value = displayedGroupedCandidates.value.map(c => c.examSessionId)
  }
}

const toggleReviewStatus = async (sessionId: number) => {
  try {
    const res = await api.post(`/ExamSession/${sessionId}/toggle-review`)
    toast.success(res.data?.message || 'Đã cập nhật trạng thái rà soát.')
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể cập nhật trạng thái rà soát.')
  }
}

const applyPenalty = async (sessionId: number, penaltyPercent: number) => {
  const confirmMsg = penaltyPercent > 0
    ? `Xác nhận trừ ${penaltyPercent}% tổng số điểm của ca thi #${sessionId}?`
    : `Khôi phục điểm gốc (0% phạt) cho ca thi #${sessionId}?`
  if (!confirm(confirmMsg)) {
    await fetchData()
    return
  }

  try {
    const res = await api.post(`/ExamSession/${sessionId}/apply-penalty`, { penaltyPercent })
    toast.success(res.data?.message || 'Đã cập nhật mức xử lý điểm.')
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể áp dụng trừ điểm.')
    await fetchData()
  }
}

const bulkDismissLogs = async (onlySoft: boolean) => {
  if (selectedSessionIds.value.length === 0) return
  const label = onlySoft
    ? `Xác nhận bỏ qua toàn bộ LƯU Ý NHẸ (âm thanh, quay đầu, liếc mắt) của ${selectedSessionIds.value.length} thí sinh đã chọn?`
    : `XÁC NHẬN XÓA TOÀN BỘ nhật ký vi phạm của ${selectedSessionIds.value.length} thí sinh đã chọn?`
  if (!confirm(label)) return

  bulkActionLoading.value = true
  try {
    const res = await api.post('/CheatingLog/bulk-dismiss', {
      sessionIds: selectedSessionIds.value,
      onlySoft
    })
    toast.success(res.data?.message || 'Đã xử lý hàng loạt thành công.')
    selectedSessionIds.value = []
    timelineRefreshKey.value++
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể xử lý hàng loạt.')
  } finally {
    bulkActionLoading.value = false
  }
}

const bulkWarnSelected = async () => {
  if (selectedInProgressCount.value === 0) return
  const msg = prompt(
    `Nhập nội dung nhắc nhở gửi tới ${selectedInProgressCount.value} thí sinh đang làm bài:`,
    'Cảnh báo: Vui lòng tập trung làm bài nghiêm túc, không chuyển tab hoặc trao đổi!'
  )
  if (!msg || !msg.trim()) return

  bulkActionLoading.value = true
  try {
    const res = await api.post('/ExamSession/bulk-warn', {
      sessionIds: selectedSessionIds.value,
      message: msg.trim()
    })
    toast.success(res.data?.message || 'Đã gửi nhắc nhở hàng loạt.')
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể gửi nhắc nhở hàng loạt.')
  } finally {
    bulkActionLoading.value = false
  }
}

const bulkDisqualifySelected = async () => {
  if (selectedInProgressCount.value === 0) return
  if (!confirm(`XÁC NHẬN ĐÌNH CHỈ HÀNG LOẠT: Bạn có chắc chắn muốn đình chỉ ${selectedInProgressCount.value} thí sinh đang thi đã chọn?`)) {
    return
  }

  bulkActionLoading.value = true
  try {
    const res = await api.post('/ExamSession/bulk-disqualify', {
      sessionIds: selectedSessionIds.value
    })
    toast.success(res.data?.message || 'Đã đình chỉ hàng loạt.')
    selectedSessionIds.value = []
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể đình chỉ hàng loạt.')
  } finally {
    bulkActionLoading.value = false
  }
}

// Disqualify student directly
const confirmDisqualify = async (candidate: any) => {
  if (!confirm(`XÁC NHẬN ĐÌNH CHỈ THI:\nBạn có chắc chắn muốn đình chỉ ca thi của thí sinh ${candidate.studentName} (MSSV: ${candidate.studentUsername || 'N/A'}) không? Thí sinh sẽ bị đóng bài ngay lập tức!`)) {
    return
  }

  try {
    await api.post(`/ExamSession/${candidate.examSessionId}/disqualify`)
    toast.success(`Đã đình chỉ bài thi của thí sinh ${candidate.studentName}.`)
    await fetchData()
  } catch (error) {
    toast.error("Không thể đình chỉ ca thi.")
  }
}

// Export CSV
const exportCSV = () => {
  if (filteredLogs.value.length === 0) {
    return toast.warning("Không có dữ liệu để xuất!")
  }
  
  const headers = ["ID", "Ca Thi", "MSSV", "Thi Sinh", "Bai Thi", "Loai Vi Pham", "Muc Do", "Thoi Gian"]
  const rows = filteredLogs.value.map(log => [
    log.id,
    log.examSessionId,
    `"${log.studentUsername || ''}"`,
    `"${log.studentName || 'N/A'}"`,
    `"${log.examTitle || 'N/A'}"`,
    `"${log.cheatingType}"`,
    isFaceType(log.cheatingType) ? '"Nghiem trong (AI Face)"' : '"Canh bao (Screen/Tab)"',
    `"${new Date(log.createdAt).toLocaleString('vi-VN')}"`
  ])
  
  const csvContent = "data:text/csv;charset=utf-8,\uFEFF" 
    + headers.join(",") + "\n"
    + rows.map(e => e.join(",")).join("\n")
    
  const encodedUri = encodeURI(csvContent)
  const link = document.createElement("a")
  link.setAttribute("href", encodedUri)
  link.setAttribute("download", `BaoCao_ViPham_EduGuard_${new Date().toISOString().slice(0,10)}.csv`)
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  toast.success("Đã xuất báo cáo vi phạm khảo thí thành công!")
}

onMounted(() => {
  fetchData()
  document.addEventListener('click', handleDocumentClick)
})

onUnmounted(() => {
  if (refreshTimer) clearInterval(refreshTimer)
  document.removeEventListener('click', handleDocumentClick)
})
</script>
