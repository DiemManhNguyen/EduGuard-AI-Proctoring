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

      <!-- 2. Clean Proctor KPI Cards: High-impact, No Visual Clutter -->
      <div class="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
        <!-- Card 1: Tổng số sự vụ -->
        <div 
          @click="activeFilter = 'all'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-zinc-300 flex items-start justify-between"
          :class="activeFilter === 'all' ? 'border-zinc-900 ring-2 ring-zinc-900/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-zinc-500 uppercase tracking-wider">Tổng sự vụ ghi nhận</span>
            <p class="text-3xl font-black text-zinc-900 mt-2">{{ logs.length }}</p>
          </div>
          <div class="w-10 h-10 rounded-xl bg-zinc-100 flex items-center justify-center text-zinc-700 shrink-0">
            <!-- Lucide: ShieldAlert -->
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
              <line x1="12" x2="12" y1="8" y2="12"/>
              <line x1="12" x2="12.01" y1="16" y2="16"/>
            </svg>
          </div>
        </div>

        <!-- Card 2: Thí sinh vi phạm -->
        <div 
          @click="viewMode = 'grouped'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-zinc-300 flex items-start justify-between"
          :class="viewMode === 'grouped' ? 'border-zinc-900 ring-2 ring-zinc-900/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-zinc-500 uppercase tracking-wider">Thí sinh có vi phạm</span>
            <div class="flex items-baseline gap-2 mt-2">
              <p class="text-3xl font-black text-zinc-900">{{ groupedCandidates.length }}</p>
              <span v-if="highRiskCandidatesCount > 0" class="text-xs font-bold text-rose-700 bg-rose-50 px-2 py-0.5 rounded-md border border-rose-200">
                {{ highRiskCandidatesCount }} nguy cơ cao
              </span>
            </div>
          </div>
          <div class="w-10 h-10 rounded-xl bg-zinc-100 flex items-center justify-center text-zinc-700 shrink-0">
            <!-- Lucide: Users -->
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/>
              <circle cx="9" cy="7" r="4"/>
              <path d="M22 21v-2a4 4 0 0 0-3-3.87"/>
              <path d="M16 3.13a4 4 0 0 1 0 7.75"/>
            </svg>
          </div>
        </div>

        <!-- Card 3: Gian lận khuôn mặt (AI Face) -->
        <div 
          @click="activeFilter = 'face'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-rose-300 flex items-start justify-between"
          :class="activeFilter === 'face' ? 'border-rose-600 ring-2 ring-rose-500/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-rose-700 uppercase tracking-wider">Khuôn mặt AI</span>
            <p class="text-3xl font-black text-rose-600 mt-2">{{ faceLogsCount }}</p>
          </div>
          <div class="w-10 h-10 rounded-xl bg-rose-50 flex items-center justify-center text-rose-600 border border-rose-100 shrink-0">
            <!-- Lucide: ScanFace -->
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

        <!-- Card 4: Vi phạm màn hình & Tab -->
        <div 
          @click="activeFilter = 'tab'"
          class="p-5 bg-white rounded-2xl border transition-all cursor-pointer shadow-xs hover:border-amber-300 flex items-start justify-between"
          :class="activeFilter === 'tab' ? 'border-amber-500 ring-2 ring-amber-500/10' : 'border-zinc-200'"
        >
          <div>
            <span class="text-xs font-bold text-amber-700 uppercase tracking-wider">Rời màn hình / Tab</span>
            <p class="text-3xl font-black text-amber-600 mt-2">{{ tabLogsCount }}</p>
          </div>
          <div class="w-10 h-10 rounded-xl bg-amber-50 flex items-center justify-center text-amber-600 border border-amber-100 shrink-0">
            <!-- Lucide: MonitorX -->
            <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="m14.5 9.5-5 5"/>
              <path d="m9.5 9.5 5 5"/>
              <rect width="20" height="14" x="2" y="3" rx="2"/>
              <line x1="12" x2="12" y1="17" y2="21"/>
              <line x1="8" x2="16" y1="21" y2="21"/>
            </svg>
          </div>
        </div>
      </div>

      <!-- 3. Smart Controls Bar: Ergonomic, Clean & Focused -->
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

          <!-- Exam Selector Dropdown -->
          <div class="relative min-w-[200px] shrink-0">
            <select 
              v-model="selectedExamId" 
              class="w-full appearance-none pl-3.5 pr-8 py-2.5 bg-zinc-50 border border-zinc-200 rounded-xl text-sm font-semibold text-zinc-800 outline-none focus:bg-white focus:ring-2 focus:ring-zinc-900 transition-all cursor-pointer"
            >
              <option value="all">Tất cả bài thi ({{ uniqueExams.length }})</option>
              <option v-for="exam in uniqueExams" :key="exam.id" :value="exam.id">
                {{ exam.title }}
              </option>
            </select>
            <!-- Lucide: ChevronDown -->
            <svg class="w-4 h-4 text-zinc-500 absolute right-3 top-1/2 -translate-y-1/2 pointer-events-none" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <polyline points="6 9 12 15 18 9"/>
            </svg>
          </div>

          <!-- View Mode Toggle: 3 Modes -->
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
              @click="switchViewMode('timeline')"
              class="px-3 py-1.5 rounded-lg text-xs sm:text-sm font-semibold transition-all flex items-center gap-1.5 cursor-pointer"
              :class="viewMode === 'timeline' ? 'bg-white text-zinc-900 shadow-xs font-bold' : 'text-zinc-600 hover:text-zinc-900'"
              title="Xem danh sách chi tiết theo thời gian"
            >
              <!-- Lucide: List -->
              <svg class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <line x1="8" x2="21" y1="6" y2="6"/>
                <line x1="8" x2="21" y1="12" y2="12"/>
                <line x1="8" x2="21" y1="18" y2="18"/>
                <line x1="3" x2="3.01" y1="6" y2="6"/>
                <line x1="3" x2="3.01" y1="12" y2="12"/>
                <line x1="3" x2="3.01" y1="18" y2="18"/>
              </svg>
              <span>Dòng sự kiện</span>
            </button>
            <button 
              @click="switchViewMode('heatmap')"
              class="px-3 py-1.5 rounded-lg text-xs sm:text-sm font-semibold transition-all flex items-center gap-1.5 cursor-pointer"
              :class="viewMode === 'heatmap' ? 'bg-white text-zinc-900 shadow-xs font-bold' : 'text-zinc-600 hover:text-zinc-900'"
              title="Bản đồ nhiệt ma trận rủi ro & Dòng thời gian chi tiết"
            >
              <!-- Lucide: Activity -->
              <svg class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/>
              </svg>
              <span>Bản đồ nhiệt</span>
            </button>
          </div>

        </div>

        <!-- Row 2: Filter Category Chips -->
        <div class="pt-2.5 border-t border-zinc-100 flex items-center gap-1.5 flex-wrap">
          <button 
            @click="activeFilter = 'all'"
            class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-all cursor-pointer flex items-center gap-1.5"
            :class="activeFilter === 'all' ? 'bg-zinc-900 text-white font-bold shadow-2xs' : 'text-zinc-600 bg-zinc-50 hover:bg-zinc-100 hover:text-zinc-900 border border-zinc-200'"
          >
            <span>Tất cả</span>
            <span class="opacity-75 font-mono text-[11px]">({{ logs.length }})</span>
          </button>

          <button 
            @click="activeFilter = 'face'"
            class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-all cursor-pointer flex items-center gap-1.5"
            :class="activeFilter === 'face' ? 'bg-rose-600 text-white font-bold shadow-2xs' : 'text-zinc-600 bg-zinc-50 hover:bg-zinc-100 hover:text-zinc-900 border border-zinc-200'"
          >
            <span class="w-1.5 h-1.5 rounded-full" :class="activeFilter === 'face' ? 'bg-white' : 'bg-rose-500'"></span>
            <span>Khuôn mặt AI</span>
            <span class="opacity-75 font-mono text-[11px]">({{ faceLogsCount }})</span>
          </button>

          <button 
            @click="activeFilter = 'tab'"
            class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-all cursor-pointer flex items-center gap-1.5"
            :class="activeFilter === 'tab' ? 'bg-amber-600 text-white font-bold shadow-2xs' : 'text-zinc-600 bg-zinc-50 hover:bg-zinc-100 hover:text-zinc-900 border border-zinc-200'"
          >
            <span class="w-1.5 h-1.5 rounded-full" :class="activeFilter === 'tab' ? 'bg-white' : 'bg-amber-500'"></span>
            <span>Rời màn hình / Tab</span>
            <span class="opacity-75 font-mono text-[11px]">({{ tabLogsCount }})</span>
          </button>

          <button 
            @click="activeFilter = 'highRisk'"
            class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-all cursor-pointer flex items-center gap-1.5"
            :class="activeFilter === 'highRisk' ? 'bg-red-700 text-white font-bold shadow-2xs' : 'text-zinc-600 bg-zinc-50 hover:bg-zinc-100 hover:text-zinc-900 border border-zinc-200'"
          >
            <span class="w-1.5 h-1.5 rounded-full" :class="activeFilter === 'highRisk' ? 'bg-white' : 'bg-red-600'"></span>
            <span>Nguy cơ cao</span>
            <span class="opacity-75 font-mono text-[11px]">({{ highRiskCandidatesCount }})</span>
          </button>
        </div>

      </div>

      <!-- 4A. VIEW MODE 1: THEO THÍ SINH (CANDIDATE CARDS - RÕ RÀNG, TINH TẾ, DỄ THEO DÕI) -->
      <div v-if="viewMode === 'grouped'" class="space-y-4">
        
        <!-- Empty State -->
        <div v-if="displayedGroupedCandidates.length === 0" class="p-12 text-center bg-white rounded-2xl border border-zinc-200">
          <div class="w-12 h-12 rounded-2xl bg-zinc-100 text-zinc-400 mx-auto flex items-center justify-center mb-3">
            <svg class="w-6 h-6" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round">
              <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/>
              <polyline points="22 4 12 14.01 9 11.01"/>
            </svg>
          </div>
          <h3 class="font-bold text-zinc-800 text-base">Không có dữ liệu thí sinh vi phạm</h3>
          <p class="text-sm text-zinc-500 mt-1 max-w-sm mx-auto">
            Không tìm thấy hồ sơ thí sinh nào phù hợp với bài thi hoặc bộ lọc đang chọn.
          </p>
        </div>

        <!-- Candidate Cards Grid -->
        <div v-else class="space-y-4">
          <div 
            v-for="candidate in displayedGroupedCandidates" 
            :key="candidate.examSessionId"
            class="bg-white rounded-2xl border border-zinc-200 shadow-xs overflow-hidden hover:border-zinc-300 transition-all"
          >
            <!-- Card Header: Student & Actions -->
            <div class="p-4 sm:p-5 border-b border-zinc-100 flex flex-col xl:flex-row xl:items-center justify-between gap-4 bg-zinc-50/50 w-full min-w-0">
              
              <!-- Left: Student Info & Badges -->
              <div class="flex items-center gap-3.5 min-w-0 flex-1">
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
                    :src="candidate.studentAvatar" 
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
                    <span v-if="candidate.studentUsername" class="font-mono text-xs font-semibold text-zinc-700 bg-zinc-100 px-2 py-0.5 rounded-md border border-zinc-200">
                      MSSV: {{ candidate.studentUsername }}
                    </span>
                    <!-- Session Status Pill -->
                    <span 
                      class="px-2 py-0.5 rounded-md text-xs font-bold border"
                      :class="candidate.sessionStatusClass"
                    >
                      {{ candidate.sessionStatusText }}
                    </span>

                    <!-- CRI Risk Score Badge -->
                    <span 
                      class="px-2 py-0.5 rounded-md text-xs font-black border flex items-center gap-1.5"
                      :class="candidate.criBadgeClass"
                      title="Chỉ số rủi ro gian lận tổng hợp CRI (0-100%)"
                    >
                      <span class="w-1.5 h-1.5 rounded-full" :class="candidate.criDotClass"></span>
                      CRI: {{ candidate.cri }}%
                    </span>
                  </div>

                  <!-- Exam Title & Time Row -->
                  <div class="flex items-center gap-2 text-xs sm:text-sm text-zinc-600 mt-1 flex-wrap">
                    <span class="font-semibold text-zinc-800">{{ candidate.examTitle }}</span>
                    <span>&bull;</span>
                    <span class="text-zinc-500">Lần cuối: {{ new Date(candidate.latestLogTime).toLocaleTimeString('vi-VN') }} - {{ new Date(candidate.latestLogTime).toLocaleDateString('vi-VN') }}</span>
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

            <!-- Card Body: Violations Tags & Evidence Photos Gallery -->
            <div class="p-4 sm:p-5 space-y-3.5">
              
              <!-- Violation tags -->
              <div class="flex items-center gap-2 flex-wrap">
                <span class="text-xs font-bold text-zinc-500 uppercase tracking-wider mr-1">Hành vi ghi nhận:</span>
                <span 
                  v-for="(count, type) in candidate.typeCounts" 
                  :key="type"
                  class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg text-xs font-semibold border"
                  :class="isFaceType(type as string) ? 'bg-rose-50 text-rose-700 border-rose-200' : 'bg-amber-50 text-amber-800 border-amber-200'"
                >
                  <span class="w-1.5 h-1.5 rounded-full" :class="isFaceType(type as string) ? 'bg-rose-500' : 'bg-amber-500'"></span>
                  <strong>{{ count }}x</strong> {{ type }}
                </span>
              </div>

              <!-- Evidence Photos Row -->
              <div>
                <div v-if="candidate.logsWithPhoto.length > 0" class="flex items-center gap-3 overflow-x-auto pb-1.5 w-full max-w-full min-w-0">
                  <div 
                    v-for="log in candidate.logsWithPhoto" 
                    :key="log.id"
                    @click="openModal(log)"
                    class="group flex flex-col items-center cursor-pointer shrink-0"
                  >
                    <div class="w-28 h-18 sm:w-32 sm:h-20 rounded-xl overflow-hidden border border-zinc-200 group-hover:border-zinc-900 group-hover:shadow-md transition-all bg-zinc-100 relative">
                      <img 
                        :src="resolveMediaUrl(log.snapshotUrl)" 
                        class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-200" 
                        alt="Bằng chứng"
                      />
                      <!-- Hover Overlay -->
                      <div class="absolute inset-0 bg-zinc-950/60 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center text-white text-[11px] font-bold gap-1">
                        <svg class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                          <circle cx="11" cy="11" r="8"/>
                          <line x1="21" x2="16.65" y1="21" y2="16.65"/>
                        </svg>
                        Phóng to
                      </div>
                    </div>
                    <!-- Time tag underneath -->
                    <span class="text-[11px] font-mono font-semibold text-zinc-600 mt-1 bg-zinc-100 px-1.5 py-0.5 rounded border border-zinc-200">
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

      <!-- 4B. VIEW MODE 2: DÒNG THỜI GIAN SỰ KIỆN (TIMELINE TABLE) -->
      <div v-else-if="viewMode === 'timeline'" class="bg-white rounded-2xl border border-zinc-200 overflow-hidden shadow-xs w-full max-w-full min-w-0">
        <div class="overflow-x-auto w-full max-w-full">
          <table class="w-full text-left border-collapse min-w-[700px]">
            <thead>
              <tr class="bg-zinc-50 border-b border-zinc-200 text-zinc-600 font-bold uppercase tracking-wider text-xs">
                <th class="py-4 px-6 w-36">Ảnh bằng chứng</th>
                <th class="py-4 px-6">Thí sinh</th>
                <th class="py-4 px-6">Bài thi</th>
                <th class="py-4 px-6">Loại sự vụ</th>
                <th class="py-4 px-6">Thời gian ghi nhận</th>
                <th class="py-4 px-6 text-right">Thao tác</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-zinc-100 text-sm">
              
              <!-- Empty state -->
              <tr v-if="filteredLogs.length === 0">
                <td colspan="6" class="py-16 text-center text-zinc-400">
                  <p class="font-bold text-base text-zinc-700">Không có dữ liệu vi phạm phù hợp</p>
                  <p class="text-sm text-zinc-500 mt-1">Không tìm thấy sự vụ nào theo tiêu chí bộ lọc hiện tại.</p>
                </td>
              </tr>

              <!-- Log Rows -->
              <tr 
                v-for="log in filteredLogs" 
                :key="log.id" 
                class="hover:bg-zinc-50/80 transition-colors"
              >
                <!-- Image column -->
                <td class="py-3.5 px-6">
                  <div 
                    class="w-24 h-16 rounded-xl overflow-hidden border border-zinc-200 bg-zinc-100 relative group/thumb cursor-pointer flex items-center justify-center shrink-0 shadow-2xs"
                    @click="openModal(log)"
                  >
                    <img 
                      v-if="log.snapshotUrl && !imageErrors[log.id]"
                      :src="resolveMediaUrl(log.snapshotUrl)"
                      @error="handleImageError(log.id)"
                      class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-200"
                      alt="Ảnh vi phạm"
                    />
                    
                    <!-- Evidence Source Badge on thumbnail -->
                    <div 
                      v-if="log.evidenceSource"
                      class="absolute top-1 left-1 px-1.5 py-0.5 rounded text-[9px] font-bold z-10 shadow-xs"
                      :class="log.evidenceSource === 'screen' ? 'bg-[var(--color-accent)] text-white' : 'bg-zinc-800 text-zinc-100'"
                    >
                      {{ log.evidenceSource === 'screen' ? 'Màn hình' : 'Webcam' }}
                    </div>

                    <!-- Overlay on hover -->
                    <div 
                      v-if="log.snapshotUrl && !imageErrors[log.id]"
                      class="absolute inset-0 bg-zinc-950/60 opacity-0 group-hover/thumb:opacity-100 transition-opacity flex items-center justify-center text-white text-xs font-bold gap-1"
                    >
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                      </svg>
                      Phóng to
                    </div>

                    <!-- Clean Fallback when no photo -->
                    <div v-else class="flex flex-col items-center justify-center text-zinc-400 p-1 text-center w-full h-full bg-zinc-50">
                      <span class="text-xs font-semibold text-zinc-500">Sự kiện tab</span>
                    </div>
                  </div>
                </td>

                <!-- Student & MSSV column -->
                <td class="py-3.5 px-6">
                  <div class="flex items-center gap-3">
                    <div class="w-9 h-9 rounded-full bg-zinc-100 border border-zinc-200 text-zinc-800 font-bold flex items-center justify-center shrink-0 text-sm shadow-2xs">
                      {{ (log.studentName || 'T').charAt(0).toUpperCase() }}
                    </div>
                    <div>
                      <p class="font-bold text-zinc-900 text-sm sm:text-base leading-snug">
                        {{ log.studentName || 'Thí sinh ẩn danh' }}
                      </p>
                      <p v-if="log.studentUsername" class="text-zinc-600 text-xs font-mono font-semibold mt-0.5">
                        MSSV: {{ log.studentUsername }}
                      </p>
                    </div>
                  </div>
                </td>

                <!-- Exam column -->
                <td class="py-3.5 px-6">
                  <p class="text-zinc-900 font-semibold text-sm leading-snug">
                    {{ log.examTitle || 'Chưa xác định' }}
                  </p>
                  <p class="text-zinc-500 text-xs font-mono mt-0.5">
                    Ca thi: #{{ log.examSessionId }}
                  </p>
                </td>

                <!-- Violation Type column -->
                <td class="py-3.5 px-6">
                  <div class="flex flex-col gap-1.5 items-start">
                    <span 
                      class="inline-flex items-center gap-1.5 px-3 py-1 rounded-lg text-xs sm:text-sm font-semibold border"
                      :class="isFaceType(log.cheatingType) ? 'bg-rose-50 text-rose-700 border-rose-200' : 'bg-amber-50 text-amber-800 border-amber-200'"
                    >
                      <span class="w-1.5 h-1.5 rounded-full" :class="isFaceType(log.cheatingType) ? 'bg-rose-500' : 'bg-amber-500'"></span>
                      {{ log.cheatingType }}
                    </span>

                    <div class="flex items-center gap-1.5">
                      <!-- Evidence source badge -->
                      <span 
                        v-if="log.evidenceSource"
                        class="inline-flex items-center gap-1 px-2 py-0.5 rounded text-[11px] font-medium border"
                        :class="log.evidenceSource === 'screen' ? 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]' : 'bg-zinc-100 text-zinc-700 border-zinc-200'"
                      >
                        <svg v-if="log.evidenceSource === 'screen'" class="w-3 h-3" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                        </svg>
                        <svg v-else class="w-3 h-3" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 10l4.553-2.276A1 1 0 0121 8.618v6.764a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z" />
                        </svg>
                        {{ log.evidenceSource === 'screen' ? 'Màn hình' : 'Webcam' }}
                      </span>

                      <!-- Audio badge if available -->
                      <span 
                        v-if="log.audioUrl"
                        class="inline-flex items-center gap-1 px-2 py-0.5 rounded text-[11px] font-bold bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]"
                        title="Có kèm file ghi âm tiếng nói / nghi vấn nhắc bài"
                      >
                        <svg class="w-3 h-3 text-[var(--color-accent)] animate-pulse" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15.536 8.464a5 5 0 010 7.072m2.828-9.9a9 9 0 010 12.728M5.586 15H4a1 1 0 01-1-1v-4a1 1 0 011-1h1.586l4.707-4.707C10.923 3.663 12 4.109 12 5v14c0 .891-1.077 1.337-1.707.707L5.586 15z" />
                        </svg>
                        Ghi âm 5s
                      </span>
                    </div>
                  </div>
                </td>

                <!-- Time column -->
                <td class="py-3.5 px-6 whitespace-nowrap">
                  <p class="text-zinc-900 font-bold text-sm">
                    {{ new Date(log.createdAt).toLocaleTimeString('vi-VN') }}
                  </p>
                  <p class="text-zinc-500 text-xs mt-0.5">
                    {{ new Date(log.createdAt).toLocaleDateString('vi-VN') }}
                  </p>
                </td>

                <!-- Actions column -->
                <td class="py-3.5 px-6 text-right whitespace-nowrap">
                  <div class="flex items-center justify-end gap-2">
                    <!-- Biên bản -->
                    <router-link 
                      :to="'/teacher/incident-report/' + log.examSessionId"
                      class="inline-flex items-center gap-1.5 px-3 py-1.5 bg-white hover:bg-zinc-100 text-zinc-800 border border-zinc-200 font-semibold text-xs rounded-xl transition-all shadow-2xs cursor-pointer"
                      title="Lập và in biên bản sự vụ cho ca thi này"
                    >
                      <!-- Lucide: FileText -->
                      <svg class="w-3.5 h-3.5 text-zinc-500" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"/>
                        <polyline points="14 2 14 8 20 8"/>
                        <line x1="16" x2="8" y1="13" y2="13"/>
                        <line x1="16" x2="8" y1="17" y2="17"/>
                        <line x1="10" x2="8" y1="9" y2="9"/>
                      </svg>
                      Biên bản
                    </router-link>

                    <!-- Xem & Đối soát -->
                    <button 
                      @click="openModal(log)" 
                      class="inline-flex items-center gap-1.5 px-3 py-1.5 bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs rounded-xl transition-all shadow-2xs cursor-pointer"
                    >
                      <!-- Lucide: Eye -->
                      <svg class="w-3.5 h-3.5 text-zinc-300" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7Z"/>
                        <circle cx="12" cy="12" r="3"/>
                      </svg>
                      Đối soát
                    </button>

                    <!-- Xóa / Bỏ qua do báo nhầm -->
                    <button 
                      @click="deleteLog(log.id)"
                      class="p-2 text-zinc-400 hover:text-rose-600 hover:bg-rose-50 rounded-xl transition-colors cursor-pointer"
                      title="Bỏ qua / Hủy sự vụ này (Báo sai)"
                    >
                      <!-- Lucide: Trash2 -->
                      <svg class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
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
        <div class="px-6 py-4 bg-zinc-50 border-t border-zinc-200 flex items-center justify-between text-sm text-zinc-600 font-semibold">
          <span>Hiển thị <strong>{{ filteredLogs.length }}</strong> trên tổng số <strong>{{ logs.length }}</strong> sự vụ vi phạm</span>
          <span class="text-zinc-500 text-xs">Cập nhật tự động từ AI Proctoring Service</span>
        </div>
      </div>

      <!-- 4C. VIEW MODE 3: BẢN ĐỒ NHIỆT RỦI RO & DÒNG THỜI GIAN (RISK HEATMAP & TIMELINE PLAYER) -->
      <div v-else-if="viewMode === 'heatmap'" class="space-y-6">
        
        <!-- Risk Heatmap KPI Metrics -->
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="bg-white p-4 sm:p-5 rounded-2xl border border-zinc-200 shadow-2xs">
            <span class="text-xs font-bold text-zinc-500 uppercase tracking-wider">Tổng số ca thi vi phạm</span>
            <p class="text-2xl sm:text-3xl font-black text-zinc-900 mt-1">{{ displayedGroupedCandidates.length }}</p>
            <p class="text-xs text-zinc-500 mt-0.5">Ca thi phát hiện sự vụ bất thường</p>
          </div>

          <div class="bg-white p-4 sm:p-5 rounded-2xl border border-rose-200 shadow-2xs">
            <span class="text-xs font-bold text-rose-600 uppercase tracking-wider">CRI Cao (Nguy cơ cao)</span>
            <p class="text-2xl sm:text-3xl font-black text-rose-600 mt-1">{{ highCriCandidatesCount }}</p>
            <p class="text-xs text-zinc-500 mt-0.5">Điểm rủi ro CRI &ge; 55%</p>
          </div>

          <div class="bg-white p-4 sm:p-5 rounded-2xl border border-amber-200 shadow-2xs">
            <span class="text-xs font-bold text-amber-700 uppercase tracking-wider">CRI Trung bình (Cảnh báo)</span>
            <p class="text-2xl sm:text-3xl font-black text-amber-600 mt-1">{{ mediumCriCandidatesCount }}</p>
            <p class="text-xs text-zinc-500 mt-0.5">Điểm rủi ro 25% &le; CRI &lt; 55%</p>
          </div>

          <div class="bg-white p-4 sm:p-5 rounded-2xl border border-emerald-200 shadow-2xs">
            <span class="text-xs font-bold text-emerald-700 uppercase tracking-wider">CRI Thấp (An toàn)</span>
            <p class="text-2xl sm:text-3xl font-black text-emerald-600 mt-1">{{ lowCriCandidatesCount }}</p>
            <p class="text-xs text-zinc-500 mt-0.5">Điểm rủi ro CRI &lt; 25%</p>
          </div>
        </div>

        <!-- Candidate Sessions Selector & Active Timeline Player -->
        <div class="bg-white p-5 rounded-3xl border border-zinc-200 shadow-xs space-y-4">
          <div class="flex items-center justify-between flex-wrap gap-2">
            <div>
              <h3 class="text-base font-bold text-zinc-900">Chọn ca thi để xem dòng thời gian chi tiết (Timeline & Heatmap Player)</h3>
              <p class="text-xs text-zinc-500">Bấm vào thí sinh để kiểm tra phân bổ vi phạm từng phút, tua sự vụ và chỉ số CRI</p>
            </div>
            <span class="text-xs font-semibold text-zinc-600 bg-zinc-100 px-3 py-1 rounded-xl">
              {{ displayedGroupedCandidates.length }} thí sinh
            </span>
          </div>

          <!-- Candidate Session Chips List -->
          <div class="flex items-center gap-3 overflow-x-auto pb-2">
            <button 
              v-for="c in displayedGroupedCandidates"
              :key="c.examSessionId"
              @click="selectedHeatmapSessionId = c.examSessionId"
              class="flex items-center gap-3 p-3 rounded-2xl border text-left transition-all shrink-0 cursor-pointer"
              :class="selectedHeatmapSessionId === c.examSessionId ? 'bg-zinc-900 text-white border-zinc-900 shadow-sm' : 'bg-zinc-50 text-zinc-900 border-zinc-200 hover:border-zinc-300 hover:bg-white'"
            >
              <div class="w-10 h-10 rounded-xl overflow-hidden bg-zinc-200 flex items-center justify-center font-bold shrink-0 text-zinc-900">
                <img v-if="c.checkinSnapshotUrl" :src="resolveMediaUrl(c.checkinSnapshotUrl)" class="w-full h-full object-cover" />
                <img v-else-if="c.studentAvatar" :src="c.studentAvatar" class="w-full h-full object-cover" />
                <span v-else>{{ c.studentName.charAt(0) }}</span>
              </div>
              <div>
                <div class="flex items-center gap-2">
                  <span class="font-bold text-sm">{{ c.studentName }}</span>
                  <span class="text-[10px] font-mono font-bold px-1.5 py-0.5 rounded" :class="selectedHeatmapSessionId === c.examSessionId ? 'bg-white/20 text-white' : 'bg-zinc-200 text-zinc-700'">
                    Ca #{{ c.examSessionId }}
                  </span>
                </div>
                <div class="flex items-center gap-2 mt-1 text-xs">
                  <span class="font-bold" :class="selectedHeatmapSessionId === c.examSessionId ? 'text-rose-300' : (c.cri >= 55 ? 'text-rose-600' : 'text-amber-600')">
                    CRI: {{ c.cri }}%
                  </span>
                  <span class="opacity-60">&bull;</span>
                  <span :class="selectedHeatmapSessionId === c.examSessionId ? 'text-zinc-300' : 'text-zinc-500'">
                    {{ c.logs.length }} vi phạm
                  </span>
                </div>
              </div>
            </button>
          </div>

          <!-- Active Timeline Player Component -->
          <div v-if="selectedHeatmapSessionId" class="pt-2">
            <SessionTimelinePlayer 
              :sessionId="selectedHeatmapSessionId" 
              @openForensic="openModal"
            />
          </div>
        </div>

        <!-- Forensic Risk Ranking Matrix Table -->
        <div class="bg-white rounded-3xl border border-zinc-200 shadow-xs overflow-hidden">
          <div class="p-5 border-b border-zinc-200 flex items-center justify-between">
            <div>
              <h3 class="font-bold text-base text-zinc-900">Bảng xếp hạng mức độ rủi ro gian lận (Forensic Risk Ranking)</h3>
              <p class="text-xs text-zinc-500 mt-0.5">Sắp xếp theo thứ tự điểm số rủi ro CRI từ cao đến thấp</p>
            </div>
            <span class="text-xs font-semibold text-zinc-500 font-mono">EduGuard AI Audit Engine</span>
          </div>

          <div class="overflow-x-auto">
            <table class="w-full text-left border-collapse text-sm">
              <thead>
                <tr class="bg-zinc-50 border-b border-zinc-200 text-xs font-bold uppercase tracking-wider text-zinc-600">
                  <th class="py-3.5 px-6">Xếp hạng</th>
                  <th class="py-3.5 px-6">Thí sinh</th>
                  <th class="py-3.5 px-6">Bài thi</th>
                  <th class="py-3.5 px-6 text-center">Chỉ số CRI</th>
                  <th class="py-3.5 px-6 text-center">Phân bổ vi phạm</th>
                  <th class="py-3.5 px-6 text-center">Trạng thái</th>
                  <th class="py-3.5 px-6 text-right">Hành động</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-zinc-100">
                <tr 
                  v-for="(candidate, idx) in sortedByCriCandidates" 
                  :key="candidate.examSessionId"
                  class="hover:bg-zinc-50/80 transition-colors cursor-pointer"
                  :class="selectedHeatmapSessionId === candidate.examSessionId ? 'bg-zinc-50 font-medium' : ''"
                  @click="selectedHeatmapSessionId = candidate.examSessionId"
                >
                  <td class="py-4 px-6 font-mono font-bold text-zinc-500">
                    <span 
                      class="w-6 h-6 rounded-full inline-flex items-center justify-center text-xs"
                      :class="idx === 0 ? 'bg-rose-100 text-rose-700 font-black' : (idx === 1 ? 'bg-amber-100 text-amber-800' : 'bg-zinc-100 text-zinc-600')"
                    >
                      #{{ idx + 1 }}
                    </span>
                  </td>

                  <td class="py-4 px-6">
                    <div class="flex items-center gap-3">
                      <div class="w-9 h-9 rounded-xl overflow-hidden bg-zinc-200 shrink-0 font-bold flex items-center justify-center text-zinc-800 text-xs">
                        <img v-if="candidate.checkinSnapshotUrl" :src="resolveMediaUrl(candidate.checkinSnapshotUrl)" class="w-full h-full object-cover" />
                        <img v-else-if="candidate.studentAvatar" :src="candidate.studentAvatar" class="w-full h-full object-cover" />
                        <span v-else>{{ candidate.studentName.charAt(0) }}</span>
                      </div>
                      <div>
                        <div class="font-bold text-zinc-900">{{ candidate.studentName }}</div>
                        <div class="text-xs text-zinc-500 font-mono">MSSV: {{ candidate.studentUsername || 'N/A' }}</div>
                      </div>
                    </div>
                  </td>

                  <td class="py-4 px-6 text-zinc-700 font-medium">
                    <div>{{ candidate.examTitle }}</div>
                    <div class="text-xs text-zinc-400 font-mono">Ca #{{ candidate.examSessionId }}</div>
                  </td>

                  <td class="py-4 px-6 text-center">
                    <div class="inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-xs font-black border" :class="candidate.criBadgeClass">
                      <span class="w-2 h-2 rounded-full" :class="candidate.criDotClass"></span>
                      {{ candidate.cri }}%
                    </div>
                  </td>

                  <td class="py-4 px-6 text-center">
                    <div class="flex items-center justify-center gap-2 text-xs">
                      <span class="inline-flex items-center gap-1 text-rose-600 font-bold" title="Vi phạm khuôn mặt">
                        <!-- Lucide: ScanFace -->
                        <svg class="w-3.5 h-3.5 text-rose-500" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                          <path d="M3 7V5a2 2 0 0 1 2-2h2"/>
                          <path d="M17 3h2a2 2 0 0 1 2 2v2"/>
                          <circle cx="9" cy="9" r="1"/>
                          <circle cx="15" cy="9" r="1"/>
                          <path d="M10 15h4"/>
                        </svg>
                        {{ candidate.faceCount }}
                      </span>
                      <span class="inline-flex items-center gap-1 text-amber-600 font-bold" title="Chuyển Tab / Màn hình">
                        <!-- Lucide: MonitorX -->
                        <svg class="w-3.5 h-3.5 text-amber-500" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                          <path d="m14.5 9.5-5 5"/>
                          <path d="m9.5 9.5 5 5"/>
                          <rect width="20" height="14" x="2" y="3" rx="2"/>
                        </svg>
                        {{ candidate.tabCount }}
                      </span>
                      <span v-if="candidate.hasClusteredViolations" class="px-1.5 py-0.5 rounded text-[10px] font-bold bg-rose-100 text-rose-700">Dồn dập</span>
                    </div>
                  </td>

                  <td class="py-4 px-6 text-center">
                    <span 
                      class="text-xs font-bold px-2.5 py-1 rounded-lg border" 
                      :class="candidate.sessionStatus === 'Banned' ? 'bg-red-50 text-red-700 border-red-200' : candidate.sessionStatus === 'Submitted' ? 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]' : 'bg-emerald-50 text-emerald-700 border-emerald-200'"
                    >
                      {{ candidate.sessionStatus === 'Banned' ? 'Đã đình chỉ' : candidate.sessionStatus === 'Submitted' ? 'Đã nộp bài' : 'Đang làm bài' }}
                    </span>
                  </td>

                  <td class="py-4 px-6 text-right">
                    <div class="flex items-center justify-end gap-2" @click.stop>
                      <button 
                        @click="selectedHeatmapSessionId = candidate.examSessionId"
                        class="px-3 py-1.5 bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs rounded-xl transition-colors cursor-pointer"
                      >
                        Soi dòng thời gian
                      </button>
                      <button 
                        v-if="candidate.logs.length > 0"
                        @click="openModal(candidate.logs[0])"
                        class="px-3 py-1.5 bg-white hover:bg-zinc-100 text-zinc-800 border border-zinc-200 font-bold text-xs rounded-xl transition-colors cursor-pointer"
                      >
                        Đối soát 3 ảnh
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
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
              </div>
              <p class="text-sm text-zinc-600 mt-1">
                Ca thi #{{ selectedLog.examSessionId }} &bull; Đề thi: <strong class="text-zinc-800">{{ selectedLog.examTitle }}</strong>
              </p>
            </div>
            
            <button 
              @click="selectedLog = null" 
              class="text-zinc-400 hover:text-zinc-800 p-2 rounded-xl hover:bg-zinc-100 transition-colors cursor-pointer"
            >
              <!-- Lucide: X -->
              <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <line x1="18" x2="6" y1="6" y2="18"/>
                <line x1="6" x2="18" y1="6" y2="18"/>
              </svg>
            </button>
          </div>

          <!-- Modal Scrollable Content -->
          <div class="p-6 overflow-y-auto space-y-6">
            
            <!-- Triple Photo Forensic Comparison -->
            <div>
              <h4 class="text-sm font-bold text-zinc-800 mb-3">
                Đối chiếu hình ảnh 3 chiều (Chống thi hộ & Xác thực danh tính)
              </h4>

              <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
                <!-- 1. Bằng chứng vi phạm lúc đó -->
                <div class="bg-zinc-900 rounded-2xl p-3 border border-zinc-800 flex flex-col items-center justify-between min-h-[240px]">
                  <div class="w-full h-44 rounded-xl overflow-hidden bg-black flex items-center justify-center relative">
                    <img 
                      v-if="selectedLog.snapshotUrl && !imageErrors[selectedLog.id]"
                      :src="resolveMediaUrl(selectedLog.snapshotUrl)"
                      class="w-full h-full object-contain"
                      alt="Bằng chứng sự vụ"
                    />
                    <div v-else class="text-center text-zinc-400 p-3">
                      <svg class="w-8 h-8 mx-auto mb-1 text-zinc-600" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L28 20" /></svg>
                      <span class="text-xs">Không có ảnh chụp</span>
                    </div>
                  </div>
                  <div class="w-full text-center mt-2.5">
                    <span class="inline-block px-2.5 py-1 rounded-md text-xs font-bold bg-rose-500/20 text-rose-300 border border-rose-500/30">
                      1. Bằng chứng vi phạm ({{ selectedLog.evidenceSource === 'screen' ? 'Ảnh Màn hình' : 'Webcam Thí sinh' }})
                    </span>
                    <p class="text-xs font-mono text-zinc-300 mt-1">
                      {{ new Date(selectedLog.createdAt).toLocaleTimeString('vi-VN') }}
                    </p>
                  </div>
                </div>

                <!-- 2. Ảnh điểm danh lúc vào phòng thi -->
                <div class="bg-zinc-50 rounded-2xl p-3 border border-zinc-200 flex flex-col items-center justify-between min-h-[240px]">
                  <div class="w-full h-44 rounded-xl overflow-hidden bg-zinc-100 flex items-center justify-center border border-zinc-200">
                    <img 
                      v-if="selectedLog.checkinSnapshotUrl"
                      :src="resolveMediaUrl(selectedLog.checkinSnapshotUrl)"
                      class="w-full h-full object-contain"
                      alt="Check-in Face"
                    />
                    <div v-else class="text-center text-zinc-400 p-3">
                      <svg class="w-8 h-8 mx-auto mb-1 text-zinc-300" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" /></svg>
                      <span class="text-xs">Chưa có ảnh điểm danh</span>
                    </div>
                  </div>
                  <div class="w-full text-center mt-2.5">
                    <span class="inline-block px-2.5 py-1 rounded-md text-xs font-bold bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]">
                      2. Ảnh quét mặt lúc vào phòng
                    </span>
                    <p class="text-xs text-zinc-500 mt-1">Xác thực lúc phát đề</p>
                  </div>
                </div>

                <!-- 3. Ảnh thẻ hồ sơ đăng ký -->
                <div class="bg-zinc-50 rounded-2xl p-3 border border-zinc-200 flex flex-col items-center justify-between min-h-[240px]">
                  <div class="w-full h-44 rounded-xl overflow-hidden bg-zinc-100 flex items-center justify-center border border-zinc-200">
                    <img 
                      v-if="selectedLog.studentAvatar"
                      :src="selectedLog.studentAvatar"
                      class="w-full h-full object-contain"
                      alt="Avatar"
                    />
                    <div v-else class="text-center text-zinc-400 p-3">
                      <div class="w-14 h-14 rounded-full bg-zinc-200 text-zinc-700 font-extrabold flex items-center justify-center mx-auto mb-1 text-lg">
                        {{ (selectedLog.studentName || 'T').charAt(0).toUpperCase() }}
                      </div>
                      <span class="text-xs">Chưa đăng ký ảnh thẻ</span>
                    </div>
                  </div>
                  <div class="w-full text-center mt-2.5">
                    <span class="inline-block px-2.5 py-1 rounded-md text-xs font-bold bg-zinc-200 text-zinc-800 border border-zinc-300">
                      3. Ảnh thẻ sinh viên chính chủ
                    </span>
                    <p class="text-xs text-zinc-500 mt-1">Hồ sơ sinh viên gốc</p>
                  </div>
                </div>
              </div>
            </div>

            <!-- Bằng chứng âm thanh (Audio clip if available) -->
            <div v-if="selectedLog.audioUrl" class="bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] rounded-2xl p-4 flex flex-col gap-2 shadow-2xs">
              <div class="flex items-center justify-between gap-2 flex-wrap">
                <div class="flex items-center gap-2 text-[var(--color-ink)] font-bold text-sm">
                  <svg class="w-5 h-5 text-[var(--color-accent)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11a7 7 0 01-7 7m0 0a7 7 0 01-7-7m7 7v4m0 0H8m4 0h4m-4-8a3 3 0 01-3-3V5a3 3 0 116 0v6a3 3 0 01-3 3z" />
                  </svg>
                  <span>Bằng chứng âm thanh (Ghi âm giọng nói / nghi vấn nhắc bài):</span>
                </div>
                <span class="text-xs px-2.5 py-0.5 rounded-full bg-[var(--color-accent-soft)] text-[var(--color-accent)] font-semibold border border-[var(--color-accent-border)]">
                  6s Clip VAD
                </span>
              </div>
              <audio
                v-if="!audioErrors[selectedLog.id]"
                :key="selectedLog.audioUrl"
                :src="resolveMediaUrl(selectedLog.audioUrl)"
                controls
                preload="metadata"
                @error="audioErrors[selectedLog.id] = true"
                class="w-full mt-1 accent-[var(--color-accent)]"
              ></audio>
              <div v-else class="mt-1 p-3 rounded-lg bg-[var(--color-bad-soft)] border border-[var(--color-bad-border)] text-xs text-[var(--color-bad)] font-medium">
                Không thể phát tệp ghi âm này (tệp cũ bị lỗi định dạng trước khi cập nhật bộ đệm âm thanh). Các bản ghi mới sẽ phát đầy đủ.
              </div>
            </div>

            <!-- Detail Grid -->
            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4 bg-zinc-50 p-5 rounded-2xl border border-zinc-200 text-sm">
              <div>
                <span class="text-zinc-500 block text-xs uppercase font-bold tracking-wider">Thí sinh:</span>
                <strong class="text-zinc-900 text-base font-bold">{{ selectedLog.studentName || 'Chưa rõ' }}</strong>
                <span v-if="selectedLog.studentUsername" class="ml-2 font-mono text-zinc-600 font-semibold">({{ selectedLog.studentUsername }})</span>
              </div>

              <div>
                <span class="text-zinc-500 block text-xs uppercase font-bold tracking-wider">Học phần / Bài thi:</span>
                <span class="text-zinc-900 font-bold text-base">{{ selectedLog.examTitle || 'Chưa rõ' }}</span>
              </div>

              <div>
                <span class="text-zinc-500 block text-xs uppercase font-bold tracking-wider">Loại sự vụ:</span>
                <span class="inline-flex items-center gap-1.5 font-bold text-base text-rose-600">
                  <span class="w-2 h-2 rounded-full bg-rose-500"></span>
                  {{ selectedLog.cheatingType }}
                </span>
              </div>

              <div>
                <span class="text-zinc-500 block text-xs uppercase font-bold tracking-wider">Nguồn bằng chứng:</span>
                <span class="inline-flex items-center gap-1.5 font-bold text-sm" :class="selectedLog.evidenceSource === 'screen' ? 'text-[var(--color-accent)]' : 'text-zinc-800'">
                  {{ selectedLog.evidenceSource === 'screen' ? 'Chụp Màn hình vi tính' : 'Chụp từ Webcam trực diện' }}
                </span>
              </div>

              <div>
                <span class="text-zinc-500 block text-xs uppercase font-bold tracking-wider">Thời gian ghi nhận:</span>
                <span class="text-zinc-800 font-bold text-sm font-mono">
                  {{ new Date(selectedLog.createdAt).toLocaleTimeString('vi-VN') }} &mdash; {{ new Date(selectedLog.createdAt).toLocaleDateString('vi-VN') }}
                </span>
              </div>
            </div>

            <!-- Pedagogical & Discipline Assessment Suggestion -->
            <div class="p-4 bg-amber-50 rounded-2xl border border-amber-200 text-sm text-amber-900">
              <strong class="font-bold flex items-center gap-1.5 mb-1.5 text-base">
                <svg class="w-5 h-5 text-amber-600" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
                Khuyến nghị xử lý của Giám khảo AI:
              </strong>
              <p v-if="isFaceType(selectedLog.cheatingType)" class="leading-relaxed">
                Hành vi liên quan đến khuôn mặt sinh trắc. Nếu khuôn mặt trong ảnh vi phạm khác biệt hoàn toàn với ảnh thẻ hoặc không thấy thí sinh, giám thị nên kích hoạt <strong>"Lập biên bản"</strong> và đình chỉ thi theo Quy chế Khảo thí.
              </p>
              <p v-else class="leading-relaxed">
                Hành vi thoát toàn màn hình hoặc mở tab mới. Nếu xảy ra lần đầu, giám thị có thể gửi cảnh cáo. Nếu lặp lại $\ge 3$ lần, tiến hành lập biên bản trừ 25% - 50% điểm thi.
              </p>
            </div>

            <!-- Integrated Session Timeline Player in Forensic Modal -->
            <div class="space-y-2 pt-2">
              <h4 class="text-sm font-bold text-zinc-900 flex items-center gap-2">
                <svg class="w-4 h-4 text-zinc-700" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                Dòng thời gian sự vụ & Chỉ số rủi ro CRI ca thi #{{ selectedLog.examSessionId }}
              </h4>
              <SessionTimelinePlayer 
                :sessionId="selectedLog.examSessionId" 
                @openForensic="openModal"
              />
            </div>

          </div>

          <!-- Modal Footer Actions -->
          <div class="px-6 py-4 bg-zinc-50 border-t border-zinc-200 flex flex-wrap items-center justify-between gap-3 text-sm">
            <div class="flex items-center gap-3">
              <button 
                v-if="selectedLog.snapshotUrl && !imageErrors[selectedLog.id]"
                @click="downloadSnapshot(selectedLog)"
                class="px-4 py-2 bg-white border border-zinc-300 hover:bg-zinc-100 text-zinc-900 font-bold rounded-xl transition-colors cursor-pointer shadow-2xs flex items-center gap-2"
              >
                <!-- Lucide: Download -->
                <svg class="w-4 h-4 text-zinc-600" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/>
                  <polyline points="7 10 12 15 17 10"/>
                  <line x1="12" x2="12" y1="15" y2="3"/>
                </svg>
                Tải ảnh bằng chứng
              </button>

              <button 
                @click="deleteLog(selectedLog.id)"
                class="px-4 py-2 bg-white border border-rose-200 text-rose-700 hover:bg-rose-50 font-bold rounded-xl transition-colors cursor-pointer shadow-2xs flex items-center gap-2"
                title="Xóa bản ghi này nếu giám thị xác nhận AI nhận diện nhầm"
              >
                <!-- Lucide: Trash2 -->
                <svg class="w-4 h-4 text-rose-600" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M3 6h18"/>
                  <path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/>
                  <path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/>
                  <line x1="10" x2="10" y1="11" y2="17"/>
                  <line x1="14" x2="14" y1="11" y2="17"/>
                </svg>
                Hủy sự vụ (Báo sai)
              </button>
            </div>

            <div class="flex items-center gap-3">
              <router-link 
                :to="'/teacher/incident-report/' + selectedLog.examSessionId"
                class="px-5 py-2 bg-white border border-zinc-300 hover:bg-zinc-100 text-zinc-900 font-bold rounded-xl transition-colors cursor-pointer shadow-2xs flex items-center gap-2"
              >
                <svg class="w-4 h-4 text-zinc-600" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" /></svg>
                Lập biên bản kỷ luật
              </router-link>

              <button 
                @click="selectedLog = null" 
                class="px-6 py-2 bg-zinc-900 hover:bg-zinc-800 text-white font-bold rounded-xl transition-colors cursor-pointer shadow-2xs"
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

const toast = useToast()
const logs = ref<any[]>([])
const loading = ref(false)
const searchQuery = ref('')
const activeFilter = ref<'all' | 'face' | 'tab' | 'highRisk'>('all')
const selectedExamId = ref<string | number>('all')
const viewMode = ref<'grouped' | 'timeline' | 'heatmap'>('grouped')
const selectedHeatmapSessionId = ref<number | null>(null)
const selectedLog = ref<any | null>(null)
const imageErrors = ref<Record<number, boolean>>({})
const audioErrors = ref<Record<number, boolean>>({})
const autoRefresh = ref(false)
let refreshTimer: any = null

const switchViewMode = (mode: 'grouped' | 'timeline' | 'heatmap') => {
  viewMode.value = mode
  if (mode === 'heatmap') {
    if (!selectedHeatmapSessionId.value && displayedGroupedCandidates.value.length > 0) {
      selectedHeatmapSessionId.value = displayedGroupedCandidates.value[0].examSessionId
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
  const map = new Map<number, string>()
  logs.value.forEach(l => {
    if (l.examId && l.examTitle) {
      map.set(l.examId, l.examTitle)
    }
  })
  return Array.from(map.entries()).map(([id, title]) => ({ id, title }))
})

// Counts
const faceLogsCount = computed(() => logs.value.filter(l => isFaceType(l.cheatingType)).length)
const tabLogsCount = computed(() => logs.value.filter(l => isTabType(l.cheatingType)).length)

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
        logs: [],
        logsWithPhoto: [],
        typeCounts: {} as Record<string, number>,
        hasFaceViolation: false,
        faceCount: 0,
        tabCount: 0,
        latestLogTime: log.createdAt
      })
    }

    const c = map.get(sid)
    c.logs.push(log)
    if (log.snapshotUrl) {
      c.logsWithPhoto.push(log)
    }
    c.typeCounts[log.cheatingType] = (c.typeCounts[log.cheatingType] || 0) + 1
    if (isFaceType(log.cheatingType)) {
      c.hasFaceViolation = true
      c.faceCount++
    } else if (isTabType(log.cheatingType)) {
      c.tabCount++
    }
  })

  // Calculate Risk Level, CRI (0-100%), and mini-timeline markers for each candidate
  return Array.from(map.values()).map(c => {
    const isHigh = c.hasFaceViolation || c.logs.length >= 3
    let riskLevelText = 'Nhắc nhở nhẹ'
    let riskLevelClass = 'bg-amber-50 text-amber-800 border-amber-200'
    let riskDotClass = 'bg-amber-500'

    if (c.sessionStatus === 'Banned') {
      riskLevelText = 'Đã đình chỉ'
      riskLevelClass = 'bg-red-50 text-red-700 border-red-300'
      riskDotClass = 'bg-red-600'
    } else if (c.hasFaceViolation) {
      riskLevelText = 'Khuôn mặt AI'
      riskLevelClass = 'bg-rose-50 text-rose-700 border-rose-300'
      riskDotClass = 'bg-rose-500'
    } else if (c.logs.length >= 3) {
      riskLevelText = 'Cảnh báo tái phạm'
      riskLevelClass = 'bg-amber-50 text-amber-800 border-amber-300'
      riskDotClass = 'bg-amber-500'
    }

    // Compute CRI (Cheating Risk Index)
    let rawScore = (c.faceCount * 25) + (c.tabCount * 15) + (Math.max(0, c.logs.length - c.faceCount - c.tabCount) * 10)
    
    // Check clusters
    let hasClusteredViolations = false
    const sortedLogs = [...c.logs].sort((a: any, b: any) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime())
    for (let i = 0; i < sortedLogs.length - 2; i++) {
      const diffMin = (new Date(sortedLogs[i + 2].createdAt).getTime() - new Date(sortedLogs[i].createdAt).getTime()) / 60000
      if (diffMin <= 5.0) {
        hasClusteredViolations = true
        rawScore += 15
        break
      }
    }
    const cri = Math.min(Math.max(rawScore, 0), 100)

    let criBadgeClass = 'bg-emerald-50 text-emerald-700 border-emerald-200'
    let criDotClass = 'bg-emerald-500'
    if (cri >= 55) {
      criBadgeClass = 'bg-rose-50 text-rose-700 border-rose-200'
      criDotClass = 'bg-rose-600'
    } else if (cri >= 25) {
      criBadgeClass = 'bg-amber-50 text-amber-800 border-amber-200'
      criDotClass = 'bg-amber-500'
    }

    // Mini markers for timeline preview on card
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

    return {
      ...c,
      isHighRisk: isHigh,
      riskLevelText,
      riskLevelClass,
      riskDotClass,
      cri,
      criBadgeClass,
      criDotClass,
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

const highCriCandidatesCount = computed(() => {
  return displayedGroupedCandidates.value.filter(c => c.cri >= 55).length
})

const mediumCriCandidatesCount = computed(() => {
  return displayedGroupedCandidates.value.filter(c => c.cri >= 25 && c.cri < 55).length
})

const lowCriCandidatesCount = computed(() => {
  return displayedGroupedCandidates.value.filter(c => c.cri < 25).length
})

const sortedByCriCandidates = computed(() => {
  return [...displayedGroupedCandidates.value].sort((a, b) => b.cri - a.cri)
})

// Filtered Candidates
const displayedGroupedCandidates = computed(() => {
  let list = groupedCandidates.value

  if (selectedExamId.value !== 'all') {
    list = list.filter(c => c.examId == selectedExamId.value)
  }

  if (activeFilter.value === 'face') {
    list = list.filter(c => c.hasFaceViolation)
  } else if (activeFilter.value === 'tab') {
    list = list.filter(c => Object.keys(c.typeCounts).some(isTabType))
  } else if (activeFilter.value === 'highRisk') {
    list = list.filter(c => c.isHighRisk)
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

  if (activeFilter.value === 'face') {
    list = list.filter(l => isFaceType(l.cheatingType))
  } else if (activeFilter.value === 'tab') {
    list = list.filter(l => isTabType(l.cheatingType))
  } else if (activeFilter.value === 'highRisk') {
    const highRiskSessionIds = new Set(groupedCandidates.value.filter(c => c.isHighRisk).map(c => c.examSessionId))
    list = list.filter(l => highRiskSessionIds.has(l.examSessionId))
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
    await fetchData()
  } catch (error) {
    toast.error("Không thể xóa bản ghi vi phạm.")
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
})

onUnmounted(() => {
  if (refreshTimer) clearInterval(refreshTimer)
})
</script>
