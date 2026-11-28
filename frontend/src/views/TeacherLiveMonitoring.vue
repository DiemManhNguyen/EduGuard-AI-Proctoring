<template>
    <div class="space-y-6 max-w-7xl mx-auto">
      
      <!-- Top Navigation & Live Header -->
      <header class="flex flex-col lg:flex-row lg:items-center justify-between gap-4 pb-5 border-b border-zinc-200">
        <div>
          <div class="flex items-center gap-2 mb-2">
            <router-link to="/teacher" class="text-xs font-bold text-zinc-500 hover:text-zinc-900 transition-colors flex items-center gap-1">
              &larr; Bảng điều khiển
            </router-link>
            <span class="text-zinc-300">•</span>
            <span class="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-[11px] font-black uppercase tracking-wider bg-rose-50 border border-rose-200 text-rose-600">
              <span class="w-2 h-2 rounded-full bg-rose-500 animate-ping"></span>
              Phòng Giám Sát Trực Tiếp
            </span>
          </div>

          <h1 class="text-2xl sm:text-3xl font-extrabold text-zinc-900 tracking-tight flex items-center gap-3">
            {{ examData?.title || 'Đang tải thông tin phòng thi...' }}
            <span v-if="examData?.accessCode" class="font-mono text-sm font-bold bg-zinc-100 text-zinc-700 px-3 py-1 rounded-lg border border-zinc-200">
              PIN: {{ examData.accessCode }}
            </span>
          </h1>
          <p class="text-xs sm:text-sm text-zinc-600 font-medium mt-1">
            Thời lượng: {{ examData?.durationMinutes || 0 }} phút • {{ examData?.totalQuestions || 0 }} câu hỏi • Tự động cập nhật dữ liệu mỗi 4 giây.
          </p>
        </div>

        <div class="flex flex-wrap items-center gap-2.5">
          <button 
            @click="toggleAutoRefresh"
            class="px-3.5 py-2 rounded-xl text-xs font-bold border transition-colors flex items-center gap-2 cursor-pointer shadow-2xs"
            :class="autoRefresh ? 'bg-emerald-50 border-emerald-200 text-emerald-700' : 'bg-white border-zinc-200 text-zinc-600'"
          >
            <span class="w-2 h-2 rounded-full" :class="autoRefresh ? 'bg-emerald-500' : 'bg-zinc-400'"></span>
            {{ autoRefresh ? 'Tự động làm mới: Bật' : 'Tự động làm mới: Tắt' }}
          </button>

          <button 
            @click="fetchLiveStatus" 
            :disabled="loading"
            class="px-3.5 py-2 bg-white border border-zinc-200 hover:bg-zinc-50 text-zinc-800 text-xs font-bold rounded-xl transition-colors shadow-2xs flex items-center gap-1.5 cursor-pointer disabled:opacity-50"
          >
            <svg class="w-3.5 h-3.5" :class="{ 'animate-spin': loading }" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
            </svg>
            Làm mới
          </button>

          <router-link 
            :to="'/teacher/exam/' + examId + '/leaderboard'"
            class="px-3.5 py-2 bg-zinc-900 hover:bg-zinc-800 text-white text-xs font-bold rounded-xl transition-colors shadow-xs flex items-center gap-1.5 cursor-pointer"
          >
            <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
            </svg>
            Bảng điểm
          </router-link>
        </div>
      </header>

      <!-- KPI Metrics Strip -->
      <div class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3.5">
        <div class="bg-white p-4 rounded-2xl border border-zinc-200 shadow-2xs">
          <p class="text-[11px] font-bold uppercase tracking-wider text-zinc-500 mb-1">Ghi danh</p>
          <p class="text-2xl font-black text-zinc-900">{{ stats.totalEnrolled }} <span class="text-xs font-semibold text-zinc-400">thí sinh</span></p>
        </div>

        <div class="bg-white p-4 rounded-2xl border border-emerald-200 bg-emerald-50/20 shadow-2xs">
          <p class="text-[11px] font-bold uppercase tracking-wider text-emerald-700 mb-1 flex items-center gap-1">
            <span class="w-1.5 h-1.5 rounded-full bg-emerald-500 animate-pulse"></span>
            Đang làm bài
          </p>
          <p class="text-2xl font-black text-emerald-700">{{ stats.inProgressCount }}</p>
        </div>

        <div class="bg-white p-4 rounded-2xl border border-rose-200 bg-rose-50/20 shadow-2xs">
          <p class="text-[11px] font-bold uppercase tracking-wider text-rose-700 mb-1 flex items-center gap-1">
            <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
            </svg>
            Có cảnh báo AI
          </p>
          <p class="text-2xl font-black text-rose-700">{{ stats.violatingStudentsCount }} <span class="text-xs font-bold text-rose-500">({{ stats.totalViolations }} lỗi)</span></p>
        </div>

        <div class="bg-white p-4 rounded-2xl border border-[var(--color-accent-border)] bg-[var(--color-accent-soft)] shadow-2xs">
          <p class="text-[11px] font-bold uppercase tracking-wider text-[var(--color-accent)] mb-1">Đã nộp bài</p>
          <p class="text-2xl font-black text-[var(--color-accent)]">{{ stats.submittedCount }}</p>
        </div>

        <div class="bg-white p-4 rounded-2xl border border-zinc-200 shadow-2xs">
          <p class="text-[11px] font-bold uppercase tracking-wider text-zinc-500 mb-1">Bị đình chỉ</p>
          <p class="text-2xl font-black text-zinc-800">{{ stats.bannedCount }}</p>
        </div>
      </div>

      <!-- Filters & Search Toolbar -->
      <div class="flex flex-col md:flex-row md:items-center justify-between gap-3 bg-zinc-50 p-2.5 rounded-2xl border border-zinc-200">
        <div class="flex items-center gap-1 overflow-x-auto">
          <button 
            @click="filterStatus = 'all'"
            class="px-3.5 py-1.5 rounded-xl text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="filterStatus === 'all' ? 'bg-white text-zinc-900 shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Tất cả ({{ students.length }})
          </button>
          <button 
            @click="filterStatus = 'in_progress'"
            class="px-3.5 py-1.5 rounded-xl text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="filterStatus === 'in_progress' ? 'bg-white text-emerald-700 shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Đang làm ({{ stats.inProgressCount }})
          </button>
          <button 
            @click="filterStatus = 'violating'"
            class="px-3.5 py-1.5 rounded-xl text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="filterStatus === 'violating' ? 'bg-white text-rose-700 shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Cảnh báo AI ({{ stats.violatingStudentsCount }})
          </button>
          <button 
            @click="filterStatus = 'submitted'"
            class="px-3.5 py-1.5 rounded-xl text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="filterStatus === 'submitted' ? 'bg-white text-[var(--color-accent)] shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Đã nộp bài ({{ stats.submittedCount }})
          </button>
          <button 
            @click="filterStatus = 'banned'"
            class="px-3.5 py-1.5 rounded-xl text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="filterStatus === 'banned' ? 'bg-white text-zinc-900 shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Đình chỉ ({{ stats.bannedCount }})
          </button>
        </div>

        <div class="flex items-center gap-2.5 w-full md:w-auto">
          <div class="inline-flex p-1 bg-white rounded-xl border border-zinc-200 shrink-0">
            <button
              type="button"
              @click="viewMode = 'grid'"
              class="px-2.5 py-1 rounded-lg text-xs font-bold transition-all cursor-pointer"
              :class="viewMode === 'grid' ? 'bg-zinc-900 text-white' : 'text-zinc-600 hover:text-zinc-900'"
            >
              Chi tiết
            </button>
            <button
              type="button"
              @click="viewMode = 'wall'"
              class="px-2.5 py-1 rounded-lg text-xs font-bold transition-all cursor-pointer"
              :class="viewMode === 'wall' ? 'bg-zinc-900 text-white' : 'text-zinc-600 hover:text-zinc-900'"
            >
              Tường Camera ({{ stats.inProgressCount }})
            </button>
          </div>

          <div class="relative flex-1 md:w-64">
            <svg class="w-4 h-4 absolute left-3 top-2.5 text-zinc-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
            </svg>
            <input 
              v-model="searchQuery" 
              type="text" 
              placeholder="Tìm theo tên hoặc MSSV..." 
              class="w-full pl-9 pr-3 py-1.5 bg-white border border-zinc-200 rounded-xl text-xs font-medium focus:outline-none focus:border-zinc-900"
            >
          </div>
        </div>
      </div>

      <!-- Camera Wall Mode (High-density live Webcam + Screen grid for InProgress students) -->
      <div v-if="viewMode === 'wall'" class="space-y-4">
        <div v-if="cameraWallStudents.length === 0" class="py-14 bg-white border border-zinc-200 rounded-2xl text-center shadow-2xs px-4">
          <p class="text-zinc-800 font-bold text-sm">Chưa có thí sinh nào đang làm bài</p>
          <p class="text-zinc-500 text-xs mt-1">Tường Camera tự động hiển thị khung hình Webcam và Màn hình của các thí sinh ở trạng thái Đang thi.</p>
        </div>

        <div v-else class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
          <div
            v-for="s in cameraWallStudents"
            :key="'wall-' + s.userId"
            class="bg-white border rounded-2xl p-3.5 shadow-2xs flex flex-col gap-3"
            :class="(s.hardViolationsCount ?? s.violationsCount) > 0 ? 'border-rose-400 ring-1 ring-rose-500/20' : 'border-zinc-200'"
          >
            <div class="flex items-center justify-between gap-2">
              <div class="min-w-0">
                <h3 class="font-bold text-zinc-900 text-sm truncate">{{ s.fullName }}</h3>
                <p class="text-[11px] font-mono text-zinc-500 truncate">{{ s.username || 'MSSV' }} • {{ s.answeredCount }}/{{ s.totalQuestions }} câu</p>
              </div>
              <div class="flex items-center gap-1.5 shrink-0">
                <span
                  v-if="(s.softWarningsCount ?? 0) > 0"
                  class="px-1.5 py-0.5 rounded text-[10px] font-bold bg-amber-50 text-amber-800 border border-amber-200"
                  title="Cảnh báo mềm (hành vi)"
                >
                  Lưu ý: {{ s.softWarningsCount }}
                </span>
                <span
                  class="px-1.5 py-0.5 rounded text-[10px] font-bold border"
                  :class="(s.hardViolationsCount ?? s.violationsCount) > 0 ? 'bg-rose-50 text-rose-700 border-rose-200' : 'bg-emerald-50 text-emerald-700 border-emerald-200'"
                >
                  Vi phạm: {{ s.hardViolationsCount ?? s.violationsCount }}
                </span>
              </div>
            </div>

            <div class="grid grid-cols-2 gap-2">
              <div
                v-if="s.liveWebcamUrl"
                @click="openLightbox(s.liveWebcamUrl)"
                class="aspect-video rounded-lg overflow-hidden bg-zinc-900 border border-emerald-300 relative cursor-pointer"
              >
                <img :src="resolveMediaUrl(s.liveWebcamUrl)" class="w-full h-full object-cover" alt="Webcam" />
                <span class="absolute bottom-0 inset-x-0 bg-black/70 text-white text-[9px] text-center font-semibold py-0.5">Webcam</span>
              </div>
              <div v-else class="aspect-video rounded-lg border border-dashed border-zinc-300 bg-zinc-50 flex items-center justify-center text-[10px] text-zinc-400">
                Chờ Webcam…
              </div>

              <div
                v-if="s.liveScreenUrl"
                @click="openLightbox(s.liveScreenUrl)"
                class="aspect-video rounded-lg overflow-hidden bg-zinc-900 border border-[var(--color-accent-border)] relative cursor-pointer"
              >
                <img :src="resolveMediaUrl(s.liveScreenUrl)" class="w-full h-full object-cover" alt="Màn hình" />
                <span class="absolute bottom-0 inset-x-0 bg-[var(--color-board)]/85 text-white text-[9px] text-center font-semibold py-0.5">Màn hình</span>
              </div>
              <div v-else class="aspect-video rounded-lg border border-dashed border-zinc-300 bg-zinc-50 flex items-center justify-center text-[10px] text-zinc-400">
                Chưa chia sẻ
              </div>
            </div>

            <div class="flex items-center justify-between gap-2 pt-1 border-t border-zinc-100">
              <span class="text-[10px] font-mono text-zinc-400">
                {{ s.lastLiveSnapshotAt ? `Cập nhật ${formatTime(s.lastLiveSnapshotAt)}` : 'Đang đồng bộ…' }}
              </span>
              <div class="flex items-center gap-1.5">
                <button
                  v-if="s.violationsCount > 0"
                  @click="openDetailsModal(s)"
                  class="px-2 py-1 bg-zinc-100 hover:bg-zinc-200 text-zinc-800 rounded-lg font-bold text-[10px] cursor-pointer"
                >
                  Log ({{ s.violationsCount }})
                </button>
                <button
                  v-if="s.sessionId"
                  @click="openWarnModal(s)"
                  class="px-2 py-1 bg-amber-50 hover:bg-amber-100 text-amber-800 border border-amber-200 rounded-lg font-bold text-[10px] cursor-pointer"
                >
                  Nhắc nhở
                </button>
                <button
                  v-if="s.sessionId && s.status === 'InProgress'"
                  @click="openExtendModal(s)"
                  class="px-2 py-1 bg-emerald-50 hover:bg-emerald-100 text-emerald-700 border border-emerald-200 rounded-lg font-bold text-[10px] cursor-pointer"
                  title="Gia hạn thêm thời gian làm bài"
                >
                  +Giờ<span v-if="s.extraMinutes > 0"> (+{{ s.extraMinutes }}p)</span>
                </button>
                <button
                  v-if="s.sessionId"
                  @click="disqualify(s)"
                  class="px-2 py-1 bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 rounded-lg font-bold text-[10px] cursor-pointer"
                >
                  Đình chỉ
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Students Classroom Grid -->
      <div v-else-if="filteredStudents.length === 0" class="py-16 bg-white border border-zinc-200 rounded-2xl text-center shadow-2xs px-4">
        <div class="w-12 h-12 bg-zinc-100 rounded-full flex items-center justify-center text-zinc-400 mx-auto mb-3">
          <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
          </svg>
        </div>
        <p class="text-zinc-800 font-bold text-sm">Không tìm thấy thí sinh nào</p>
        <p class="text-zinc-500 text-xs mt-1">Chưa có thí sinh nào tham gia hoặc không khớp với bộ lọc hiện tại.</p>
      </div>

      <div v-else class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
        <div 
          v-for="s in filteredStudents" 
          :key="s.userId"
          class="bg-white border rounded-2xl p-5 shadow-2xs hover:shadow-md transition-all flex flex-col justify-between"
          :class="getCardBorderClass(s)"
        >
          <div>
            <!-- Card Header: Student Info & Dual-Photo Identity Check -->
            <div class="flex items-start justify-between gap-3 mb-3">
              <div class="flex items-start gap-2.5">
                <!-- Dual Avatar Container (Ảnh Thẻ SV gốc vs Ảnh Quét Mặt Điểm Danh) -->
                <div class="flex items-center gap-1 shrink-0 p-1 bg-zinc-50 rounded-xl border border-zinc-200">
                  <!-- 1. Ảnh thẻ gốc hồ sơ -->
                  <div 
                    v-if="s.avatarUrl"
                    @click="openLightbox(s.avatarUrl)"
                    class="w-9 h-11 rounded-lg overflow-hidden border border-[var(--color-accent-border)] shrink-0 cursor-pointer relative group bg-zinc-100 shadow-2xs"
                    title="Ảnh thẻ sinh viên gốc (Dữ liệu trường) - Nhấn phóng to"
                  >
                    <img :src="resolveMediaUrl(s.avatarUrl)" class="w-full h-full object-cover" />
                    <span class="absolute bottom-0 inset-x-0 bg-[var(--color-board)]/90 text-[8px] text-white text-center font-bold py-0.2">Hồ sơ</span>
                  </div>
                  <div 
                    v-else
                    class="w-9 h-11 rounded-lg border border-dashed border-zinc-300 flex flex-col items-center justify-center text-[8px] font-bold text-zinc-400 bg-white"
                    title="Chưa có ảnh thẻ hồ sơ sinh viên"
                  >
                    <span>No ID</span>
                  </div>

                  <!-- Ký hiệu đối chiếu -->
                  <span class="text-zinc-400 text-[9px] font-black">vs</span>

                  <!-- 2. Ảnh quét mặt lúc vào phòng thi (Check-in) -->
                  <div 
                    v-if="s.checkinSnapshotUrl"
                    @click="openLightbox(s.checkinSnapshotUrl)"
                    class="w-9 h-11 rounded-lg overflow-hidden border border-emerald-400 shrink-0 cursor-pointer relative group bg-zinc-100 shadow-2xs"
                    title="Ảnh quét mặt điểm danh đầu vào (Webcam) - Nhấn phóng to"
                  >
                    <img :src="resolveMediaUrl(s.checkinSnapshotUrl)" class="w-full h-full object-cover" />
                    <span class="absolute bottom-0 inset-x-0 bg-emerald-800/80 text-[8px] text-white text-center font-bold py-0.2">Vào thi</span>
                  </div>
                  <div 
                    v-else
                    class="w-9 h-11 rounded-lg border border-dashed border-zinc-300 flex flex-col items-center justify-center text-[8px] font-bold text-zinc-400 bg-white"
                    title="Chưa quét mặt điểm danh"
                  >
                    <span>Chưa</span>
                  </div>
                </div>

                <div>
                  <h3 class="font-bold text-zinc-900 text-sm leading-snug">{{ s.fullName }}</h3>
                  <div class="flex flex-wrap items-center gap-1.5 mt-0.5">
                    <p class="text-zinc-500 text-xs font-mono font-medium">{{ s.username || 'MSSV' }}</p>
                    <span v-if="s.checkinSnapshotUrl" class="inline-flex items-center text-[9px] text-emerald-700 font-bold bg-emerald-50 px-1.5 py-0.5 rounded border border-emerald-200">
                      ✓ Đã điểm danh
                    </span>
                    <span v-if="s.avatarUrl && s.checkinSnapshotUrl" class="inline-flex items-center text-[9px] text-[var(--color-accent)] font-bold bg-[var(--color-accent-soft)] px-1.5 py-0.5 rounded border border-[var(--color-accent-border)]" title="Có đầy đủ ảnh thẻ và ảnh điểm danh để đối chiếu">
                      Đã gán ID
                    </span>
                  </div>
                </div>
              </div>

              <!-- Status Badge -->
              <span 
                v-if="s.status === 'InProgress'"
                class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-[11px] font-bold bg-emerald-50 border border-emerald-200 text-emerald-700"
              >
                <span class="w-2 h-2 rounded-full bg-emerald-500 animate-pulse"></span>
                Đang thi
              </span>
              <span 
                v-else-if="s.status === 'Submitted'"
                class="inline-flex items-center gap-1 px-2.5 py-1 rounded-full text-[11px] font-bold bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] text-[var(--color-accent)]"
              >
                ✓ Đã nộp ({{ s.totalScore }}đ)
              </span>
              <span 
                v-else-if="s.status === 'Banned'"
                class="inline-flex items-center gap-1 px-2.5 py-1 rounded-full text-[11px] font-bold bg-zinc-900 text-white"
              >
                Đình chỉ thi
              </span>
              <span 
                v-else
                class="inline-flex items-center gap-1 px-2.5 py-1 rounded-full text-[11px] font-bold bg-zinc-100 text-zinc-600 border border-zinc-200"
              >
                Chưa vào thi
              </span>
            </div>

            <!-- Progress Bar -->
            <div class="mb-4">
              <div class="flex items-center justify-between text-xs font-semibold text-zinc-600 mb-1.5">
                <span>Tiến độ làm bài</span>
                <span class="font-bold text-zinc-900">{{ s.answeredCount }}/{{ s.totalQuestions }} câu</span>
              </div>
              <div class="w-full h-2 bg-zinc-100 rounded-full overflow-hidden border border-zinc-200">
                <div 
                  class="h-full rounded-full transition-all duration-500"
                  :class="s.status === 'Submitted' ? 'bg-[var(--color-accent)]' : 'bg-emerald-500'"
                  :style="{ width: `${Math.min(100, (s.answeredCount / (s.totalQuestions || 1)) * 100)}%` }"
                ></div>
              </div>
            </div>

            <!-- Live Webcam & Screen Thumbnail Feed (15s) -->
            <div v-if="s.status === 'InProgress'" class="mb-4 p-2.5 rounded-xl border border-emerald-200 bg-emerald-50/40">
              <div class="flex items-center justify-between mb-2">
                <span class="text-[11px] font-bold text-emerald-800 flex items-center gap-1.5">
                  <span class="w-1.5 h-1.5 rounded-full bg-emerald-500 animate-pulse"></span>
                  Khung hình trực tiếp (15s)
                </span>
                <span v-if="s.lastLiveSnapshotAt" class="text-[10px] font-mono text-emerald-700">
                  {{ formatTime(s.lastLiveSnapshotAt) }}
                </span>
              </div>

              <div class="grid grid-cols-2 gap-2">
                <!-- Live Webcam -->
                <div
                  v-if="s.liveWebcamUrl"
                  @click="openLightbox(s.liveWebcamUrl)"
                  class="aspect-video rounded-lg overflow-hidden bg-zinc-900 border border-emerald-300 relative cursor-pointer group"
                  title="Webcam thí sinh trực tiếp - Nhấn phóng to"
                >
                  <img :src="resolveMediaUrl(s.liveWebcamUrl)" class="w-full h-full object-cover" alt="Webcam trực tiếp" />
                  <span class="absolute bottom-0 inset-x-0 bg-black/70 text-white text-[9px] text-center font-semibold py-0.5">
                    Webcam
                  </span>
                </div>
                <div
                  v-else
                  class="aspect-video rounded-lg border border-dashed border-zinc-300 bg-white flex items-center justify-center text-[10px] text-zinc-400 text-center px-1"
                >
                  Đang chờ Webcam…
                </div>

                <!-- Live Screen -->
                <div
                  v-if="s.liveScreenUrl"
                  @click="openLightbox(s.liveScreenUrl)"
                  class="aspect-video rounded-lg overflow-hidden bg-zinc-900 border border-[var(--color-accent-border)] relative cursor-pointer group"
                  title="Màn hình bài làm đang chia sẻ - Nhấn phóng to"
                >
                  <img :src="resolveMediaUrl(s.liveScreenUrl)" class="w-full h-full object-cover" alt="Màn hình trực tiếp" />
                  <span class="absolute bottom-0 inset-x-0 bg-[var(--color-board)]/85 text-white text-[9px] text-center font-semibold py-0.5">
                    Màn hình
                  </span>
                </div>
                <div
                  v-else
                  class="aspect-video rounded-lg border border-dashed border-zinc-300 bg-white flex items-center justify-center text-[10px] text-zinc-400 text-center px-1"
                >
                  Chưa chia sẻ màn hình
                </div>
              </div>
            </div>

            <!-- AI Proctoring Alert Box -->
            <div class="mb-4 p-3 rounded-xl border text-xs" :class="s.violationsCount > 0 ? 'bg-rose-50/60 border-rose-200' : 'bg-zinc-50 border-zinc-200/80'">
              <div class="flex items-center justify-between mb-1.5">
                <span class="font-bold flex items-center gap-1" :class="s.violationsCount > 0 ? 'text-rose-700' : 'text-zinc-700'">
                  <svg v-if="s.violationsCount > 0" class="w-4 h-4 text-rose-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                  </svg>
                  <svg v-else class="w-4 h-4 text-emerald-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                  </svg>
                  {{ s.violationsCount > 0 ? `${s.hardViolationsCount ?? s.violationsCount} vi phạm cứng` : 'Tình trạng bình thường' }}
                  <span v-if="(s.softWarningsCount ?? 0) > 0" class="ml-1 px-1.5 py-0.5 rounded bg-amber-100 text-amber-800 text-[10px] font-bold">
                    +{{ s.softWarningsCount }} lưu ý
                  </span>
                </span>
                
                <button 
                  v-if="s.violationsCount > 0"
                  @click="openDetailsModal(s)"
                  class="text-[11px] font-bold text-rose-600 hover:text-rose-800 underline cursor-pointer"
                >
                  Chi tiết ảnh
                </button>
              </div>

              <!-- Latest Violation Snapshot Preview -->
              <div v-if="s.latestLog" class="flex items-center gap-2.5 mt-2 pt-2 border-t border-rose-200/60">
                <div 
                  v-if="s.latestLog.snapshotUrl"
                  @click="openLightbox(s.latestLog.snapshotUrl)"
                  class="w-12 h-9 rounded-lg bg-zinc-200 overflow-hidden border border-rose-300 shrink-0 cursor-pointer relative group"
                  title="Nhấn để phóng to ảnh chụp vi phạm"
                >
                  <img :src="resolveMediaUrl(s.latestLog.snapshotUrl)" class="w-full h-full object-cover" />
                  <span v-if="s.latestLog.evidenceSource" class="absolute bottom-0 inset-x-0 bg-black/75 text-white text-[7px] text-center font-bold">
                    {{ s.latestLog.evidenceSource === 'screen' ? 'Màn hình' : 'Webcam' }}
                  </span>
                  <div class="absolute inset-0 bg-black/40 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center text-white text-[10px] font-bold">
                    Xem
                  </div>
                </div>
                <div class="flex-1 min-w-0">
                  <div class="flex items-center gap-1.5 flex-wrap">
                    <p class="font-bold text-rose-900 truncate text-[11px]">{{ s.latestLog.cheatingType }}</p>
                    <span v-if="s.latestLog.audioUrl" class="text-[9px] bg-[var(--color-accent-soft)] text-[var(--color-accent)] px-1 py-0.2 rounded font-bold shrink-0">Audio</span>
                  </div>
                  <p class="text-rose-600 text-[10px] font-mono">{{ formatTime(s.latestLog.createdAt) }}</p>
                </div>
              </div>
            </div>
          </div>

          <!-- Proctor Action Buttons -->
          <div class="pt-2 border-t border-zinc-100 flex flex-wrap items-center gap-2">
            <!-- Nhắc nhở (Gửi tin nhắn cảnh cáo) -->
            <button 
              v-if="s.sessionId && s.status === 'InProgress'"
              @click="openWarnModal(s)"
              class="flex-1 py-2 px-3 bg-amber-50 hover:bg-amber-100 text-amber-800 border border-amber-200 rounded-xl font-bold text-xs transition-colors flex items-center justify-center gap-1.5 cursor-pointer"
              title="Gửi thông điệp nhắc nhở trực tiếp tới thí sinh này"
            >
              <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 10h.01M12 10h.01M16 10h.01M9 16H5a2 2 0 01-2-2V6a2 2 0 012-2h14a2 2 0 012 2v8a2 2 0 01-2 2h-5l-5 5v-5z" />
              </svg>
              Nhắc nhở
            </button>

            <!-- Gia hạn thêm giờ làm bài -->
            <button
              v-if="s.sessionId && s.status === 'InProgress'"
              @click="openExtendModal(s)"
              class="py-2 px-3 bg-emerald-50 hover:bg-emerald-100 text-emerald-800 border border-emerald-200 rounded-xl font-bold text-xs transition-colors flex items-center justify-center gap-1.5 cursor-pointer"
              title="Cộng thêm phút làm bài khi thí sinh gặp sự cố mạng hoặc thiết bị"
            >
              <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span>{{ s.extraMinutes > 0 ? `+${s.extraMinutes}p` : 'Cộng giờ' }}</span>
            </button>

            <!-- Lập Biên bản Vi phạm -->
            <router-link 
              v-if="s.sessionId && s.violationsCount > 0"
              :to="'/teacher/incident-report/' + s.sessionId"
              class="py-2 px-3 bg-white hover:bg-zinc-50 text-zinc-800 border border-zinc-300 rounded-xl font-bold text-xs transition-colors flex items-center justify-center gap-1.5 cursor-pointer shadow-2xs"
              title="In biên bản sự vụ vi phạm thi cử chuẩn Bộ GD&ĐT"
            >
              <svg class="w-3.5 h-3.5 text-zinc-500" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
              Biên bản
            </router-link>

            <!-- Đình chỉ thi -->
            <button 
              v-if="s.sessionId && s.status === 'InProgress'"
              @click="disqualify(s)"
              class="py-2 px-3 bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 rounded-xl font-bold text-xs transition-colors flex items-center justify-center gap-1.5 cursor-pointer"
              title="Đình chỉ thi ngay lập tức do vi phạm nghiêm trọng"
            >
              <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M18.364 18.364A9 9 0 005.636 5.636m12.728 12.728A9 9 0 015.636 5.636m12.728 12.728L5.636 5.636" />
              </svg>
              Đình chỉ
            </button>

            <!-- Cho phép thi lại (Reset) -->
            <button
              v-if="s.sessionId && (s.status === 'Banned' || s.status === 'Submitted')"
              @click="resetStudentSession(s)"
              :disabled="resettingUserId === s.userId"
              type="button"
              class="py-2 px-3 bg-[var(--color-warn-soft)] hover:opacity-90 disabled:opacity-50 text-[var(--color-warn)] border border-[var(--color-warn-border)] rounded-xl font-bold text-xs transition-opacity flex items-center justify-center gap-1.5 cursor-pointer"
              title="Xóa phiên làm bài và vi phạm cũ để thí sinh được vào thi lại"
            >
              {{ resettingUserId === s.userId ? 'Đang đặt lại...' : 'Cho phép thi lại' }}
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal 1: Gửi Tin Nhắn Nhắc Nhở Thí Sinh -->
    <div v-if="selectedStudentForWarn" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl max-w-md w-full p-6 shadow-xl border border-zinc-200">
        <div class="flex items-center justify-between mb-4">
          <div class="flex items-center gap-2">
            <span class="w-8 h-8 rounded-full bg-amber-100 text-amber-800 flex items-center justify-center">
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
              </svg>
            </span>
            <h3 class="text-base font-bold text-zinc-900">Gửi nhắc nhở giám thị</h3>
          </div>
          <button @click="selectedStudentForWarn = null" class="text-zinc-400 hover:text-zinc-600 text-lg font-bold">&times;</button>
        </div>

        <p class="text-xs text-zinc-600 mb-3">
          Thông điệp sẽ xuất hiện tức thì trên màn hình làm bài của thí sinh 
          <span class="font-bold text-zinc-900">{{ selectedStudentForWarn.fullName }}</span>:
        </p>

        <!-- Mẫu câu nhanh -->
        <div class="mb-3 space-y-1.5">
          <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Mẫu cảnh báo nhanh:</p>
          <div class="flex flex-wrap gap-1.5">
            <button 
              v-for="template in warningTemplates" 
              :key="template"
              @click="customWarningMessage = template"
              type="button"
              class="text-[11px] bg-zinc-100 hover:bg-zinc-200 text-zinc-800 px-2.5 py-1 rounded-lg transition-colors font-medium text-left cursor-pointer"
            >
              {{ template }}
            </button>
          </div>
        </div>

        <textarea 
          v-model="customWarningMessage" 
          rows="3" 
          placeholder="Nhập nội dung nhắc nhở thí sinh..."
          class="w-full border border-zinc-300 rounded-xl p-3 text-xs focus:outline-none focus:border-zinc-900 mb-4"
        ></textarea>

        <div class="flex items-center justify-end gap-2">
          <button 
            @click="selectedStudentForWarn = null"
            class="px-4 py-2 bg-zinc-100 hover:bg-zinc-200 text-zinc-700 font-bold text-xs rounded-xl transition-colors cursor-pointer"
          >
            Hủy
          </button>
          <button 
            @click="submitWarn" 
            :disabled="isSubmittingWarn || !customWarningMessage.trim()"
            class="px-5 py-2 bg-zinc-900 hover:bg-zinc-800 disabled:opacity-50 text-white font-bold text-xs rounded-xl transition-colors cursor-pointer"
          >
            {{ isSubmittingWarn ? 'Đang gửi...' : 'Gửi cảnh báo ngay' }}
          </button>
        </div>
      </div>
    </div>

    <!-- Modal 1B: Gia hạn thêm thời gian làm bài cho thí sinh gặp sự cố -->
    <div v-if="selectedStudentForExtend" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl max-w-md w-full p-6 shadow-xl border border-zinc-200">
        <div class="flex items-center justify-between mb-4">
          <div class="flex items-center gap-2">
            <span class="w-8 h-8 rounded-full bg-emerald-100 text-emerald-800 flex items-center justify-center">
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </span>
            <h3 class="text-base font-bold text-zinc-900">Gia hạn thời gian làm bài</h3>
          </div>
          <button @click="selectedStudentForExtend = null" class="text-zinc-400 hover:text-zinc-600 text-lg font-bold">&times;</button>
        </div>

        <p class="text-xs text-zinc-600 mb-3">
          Cộng thêm thời gian cho thí sinh
          <span class="font-bold text-zinc-900">{{ selectedStudentForExtend.fullName }}</span>
          <span v-if="selectedStudentForExtend.extraMinutes > 0" class="text-emerald-700 font-semibold">
            (đã gia hạn +{{ selectedStudentForExtend.extraMinutes }} phút)
          </span>:
        </p>

        <div class="mb-3 space-y-1.5">
          <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Chọn nhanh số phút cộng thêm:</p>
          <div class="grid grid-cols-4 gap-2">
            <button
              v-for="mins in [5, 10, 15, 30]"
              :key="mins"
              type="button"
              @click="extendMinutes = mins"
              class="py-2 rounded-xl text-xs font-bold border transition-colors cursor-pointer"
              :class="extendMinutes === mins ? 'bg-emerald-600 text-white border-emerald-600' : 'bg-zinc-50 text-zinc-700 border-zinc-200 hover:bg-zinc-100'"
            >
              +{{ mins }} phút
            </button>
          </div>
        </div>

        <div class="mb-4">
          <label class="block text-[11px] font-bold text-zinc-500 uppercase tracking-wider mb-1">Hoặc nhập số phút (1–120):</label>
          <input
            v-model.number="extendMinutes"
            type="number"
            min="1"
            max="120"
            class="w-full border border-zinc-300 rounded-xl px-3 py-2 text-xs font-mono font-bold focus:outline-none focus:border-zinc-900"
          />
        </div>

        <div class="flex items-center justify-end gap-2">
          <button
            @click="selectedStudentForExtend = null"
            class="px-4 py-2 bg-zinc-100 hover:bg-zinc-200 text-zinc-700 font-bold text-xs rounded-xl transition-colors cursor-pointer"
          >
            Hủy
          </button>
          <button
            @click="submitExtendTime"
            :disabled="isSubmittingExtend || !extendMinutes || extendMinutes < 1 || extendMinutes > 120"
            class="px-5 py-2 bg-emerald-600 hover:bg-emerald-700 disabled:opacity-50 text-white font-bold text-xs rounded-xl transition-colors cursor-pointer"
          >
            {{ isSubmittingExtend ? 'Đang xử lý...' : `Cộng +${extendMinutes || 0} phút` }}
          </button>
        </div>
      </div>
    </div>

    <!-- Modal 2: Chi Tiết Các Lần Vi Phạm Của Thí Sinh -->
    <div v-if="selectedStudentDetails" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl max-w-2xl w-full p-6 shadow-xl border border-zinc-200 max-h-[85vh] flex flex-col">
        <div class="flex items-center justify-between pb-4 border-b border-zinc-200 mb-4 shrink-0">
          <div>
            <h3 class="text-base font-bold text-zinc-900">Chi tiết vi phạm: {{ selectedStudentDetails.fullName }}</h3>
            <p class="text-xs text-zinc-500 font-medium">Tổng số: {{ selectedStudentDetails.violationsCount }} sự vụ vi phạm AI</p>
          </div>
          <button @click="selectedStudentDetails = null" class="text-zinc-400 hover:text-zinc-600 text-2xl font-bold cursor-pointer">&times;</button>
        </div>

        <!-- Top Reference: 3-Way Identity Verification Hub (Đối Chiếu Chống Thi Hộ) -->
        <div class="mb-4 p-3.5 bg-[var(--color-accent-soft)] rounded-xl border border-[var(--color-accent-border)] shrink-0">
          <div class="flex items-center justify-between mb-2">
            <div class="flex items-center gap-2">
              <span class="w-2 h-2 rounded-full bg-[var(--color-accent)]"></span>
              <p class="text-xs font-black uppercase tracking-wider text-[var(--color-ink)]">
                Xác minh danh tính chống thi hộ (Ground Truth Identity Check)
              </p>
            </div>
            <span class="text-[10px] font-bold text-[var(--color-accent)] bg-white px-2 py-0.5 rounded-md border border-[var(--color-accent-border)]">
              Đối chiếu song song
            </span>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-3 items-center">
            <!-- 1. Ảnh thẻ hồ sơ gốc -->
            <div class="bg-white p-2 rounded-xl border border-[var(--color-accent-border)] flex items-center justify-between gap-2">
              <div class="flex items-center gap-2.5 min-w-0">
                <div 
                  v-if="selectedStudentDetails.avatarUrl"
                  @click="openLightbox(selectedStudentDetails.avatarUrl)"
                  class="w-12 h-14 rounded-lg bg-zinc-100 overflow-hidden border border-[var(--color-accent-border)] shrink-0 cursor-pointer shadow-xs relative group"
                  title="Ảnh thẻ hồ sơ gốc - Nhấn phóng to"
                >
                  <img :src="resolveMediaUrl(selectedStudentDetails.avatarUrl)" class="w-full h-full object-cover" />
                  <div class="absolute inset-0 bg-black/40 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center text-white text-[8px] font-bold">
                    Phóng to
                  </div>
                </div>
                <div v-else class="w-12 h-14 rounded-lg border border-dashed border-zinc-300 flex items-center justify-center text-zinc-400 text-[9px] font-bold text-center p-1 bg-zinc-50 shrink-0">
                  Chưa có ảnh thẻ
                </div>
                <div class="min-w-0">
                  <span class="text-[10px] font-bold text-[var(--color-accent)] uppercase block">1. Ảnh thẻ SV gốc</span>
                  <p class="text-[11px] text-zinc-600 font-medium truncate">Dữ liệu trường</p>
                </div>
              </div>

              <!-- Nút cho Giám thị cập nhật ảnh thẻ cho thí sinh -->
              <div class="shrink-0">
                <input 
                  type="file" 
                  ref="proctorAvatarInputRef" 
                  accept="image/*" 
                  @change="handleProctorUploadAvatar" 
                  class="hidden" 
                />
                <button 
                  type="button" 
                  @click="proctorAvatarInputRef?.click()"
                  class="px-2 py-1 bg-[var(--color-accent-soft)] hover:bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] rounded-lg text-[10px] font-bold transition-colors cursor-pointer"
                  title="Cán bộ giám thị cập nhật ảnh thẻ chuẩn cho thí sinh"
                >
                  Đổi ảnh
                </button>
              </div>
            </div>

            <!-- 2. Ảnh quét mặt lúc vào phòng thi -->
            <div class="bg-white p-2 rounded-xl border border-emerald-200 flex items-center gap-2.5">
              <div 
                v-if="selectedStudentDetails.checkinSnapshotUrl"
                @click="openLightbox(selectedStudentDetails.checkinSnapshotUrl)"
                class="w-12 h-14 rounded-lg bg-zinc-100 overflow-hidden border border-emerald-400 shrink-0 cursor-pointer shadow-xs relative group"
                title="Ảnh quét mặt điểm danh đầu vào - Nhấn phóng to"
              >
                <img :src="resolveMediaUrl(selectedStudentDetails.checkinSnapshotUrl)" class="w-full h-full object-cover" />
                <div class="absolute inset-0 bg-black/40 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center text-white text-[8px] font-bold">
                  Phóng to
                </div>
              </div>
              <div v-else class="w-12 h-14 rounded-lg border border-dashed border-zinc-300 flex items-center justify-center text-zinc-400 text-[9px] font-bold text-center p-1 bg-zinc-50 shrink-0">
                Chưa điểm danh
              </div>
              <div class="min-w-0">
                <span class="text-[10px] font-bold text-emerald-700 uppercase block">2. Quét mặt vào thi</span>
                <p class="text-[11px] text-zinc-600 font-medium truncate">Webcam thí sinh</p>
              </div>
            </div>

            <!-- 3. Kết luận đối soát trực quan & Nút hành động khẩn cấp -->
            <div class="bg-white p-2 rounded-xl border border-zinc-200 flex flex-col justify-between h-full">
              <p class="text-[10px] text-zinc-500 font-medium leading-tight">
                Nếu phát hiện người quét mặt không phải SV chính chủ:
              </p>
              <button 
                v-if="selectedStudentDetails.sessionId && selectedStudentDetails.status === 'InProgress'"
                @click="disqualifyForImpersonation(selectedStudentDetails)"
                class="mt-1.5 w-full py-1 px-2 bg-rose-600 hover:bg-rose-700 text-white rounded-lg font-bold text-[10px] transition-colors flex items-center justify-center gap-1 cursor-pointer"
              >
                <svg class="w-3 h-3" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                </svg>
                Đình chỉ: Nghi vấn thi hộ
              </button>
              <div v-else class="text-[10px] font-bold text-zinc-400 text-center py-1">
                Phiên đã nộp / dừng
              </div>
            </div>
          </div>
        </div>

        <div class="overflow-y-auto space-y-3 pr-1 flex-1">
          <div 
            v-for="log in selectedStudentDetails.recentLogs" 
            :key="log.id"
            class="p-3 bg-zinc-50 rounded-xl border border-zinc-200 flex items-start gap-3"
          >
            <div 
              v-if="log.snapshotUrl"
              @click="openLightbox(log.snapshotUrl)"
              class="w-20 h-14 bg-zinc-200 rounded-lg overflow-hidden border border-zinc-300 shrink-0 cursor-pointer relative group"
            >
              <img :src="resolveMediaUrl(log.snapshotUrl)" class="w-full h-full object-cover" />
              <span v-if="log.evidenceSource" class="absolute bottom-0 inset-x-0 bg-black/70 text-white text-[8px] text-center font-bold py-0.5">
                {{ log.evidenceSource === 'screen' ? 'Màn hình' : 'Webcam' }}
              </span>
              <div class="absolute inset-0 bg-black/40 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center text-white text-[10px] font-bold">
                Phóng to
              </div>
            </div>
            <div class="flex-1 min-w-0">
              <div class="flex items-center justify-between gap-2 flex-wrap mb-1">
                <div class="flex items-center gap-1.5 flex-wrap">
                  <span
                    class="inline-block px-2 py-0.5 rounded-md text-[11px] font-bold"
                    :class="log.severity === 'Soft' ? 'bg-amber-100 text-amber-800' : 'bg-rose-100 text-rose-800'"
                  >
                    {{ log.severity === 'Soft' ? 'Cảnh báo mềm' : 'Vi phạm cứng' }} · {{ log.cheatingType }}
                  </span>
                  <span 
                    v-if="log.evidenceSource" 
                    class="text-[10px] px-1.5 py-0.5 rounded border font-semibold"
                    :class="log.evidenceSource === 'screen' ? 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]' : 'bg-zinc-100 text-zinc-700 border-zinc-300'"
                  >
                    {{ log.evidenceSource === 'screen' ? 'Màn hình' : 'Webcam' }}
                  </span>
                </div>
                <button
                  type="button"
                  @click="dismissLog(log.id)"
                  :disabled="dismissingLogId === log.id"
                  class="px-2 py-0.5 text-[10px] font-bold text-zinc-600 hover:text-rose-700 bg-white hover:bg-rose-50 border border-zinc-200 hover:border-rose-200 rounded-md transition-colors cursor-pointer disabled:opacity-50"
                  title="Bỏ qua cảnh báo này nếu xác nhận không phải gian lận"
                >
                  {{ dismissingLogId === log.id ? 'Đang xóa...' : 'Bỏ qua cảnh báo' }}
                </button>
              </div>
              <p class="text-xs text-zinc-500 font-mono">{{ new Date(log.createdAt).toLocaleString('vi-VN') }}</p>
              
              <!-- Audio player if audio clip is present -->
              <div v-if="log.audioUrl" class="mt-2 flex items-center gap-2 bg-[var(--color-accent-soft)] p-1.5 rounded-lg border border-[var(--color-accent-border)]">
                <template v-if="!audioErrors[log.id]">
                  <audio
                    :key="log.audioUrl"
                    :src="resolveMediaUrl(log.audioUrl)"
                    controls
                    preload="metadata"
                    @error="audioErrors[log.id] = true"
                    class="h-6 w-full max-w-[240px]"
                  ></audio>
                  <span class="text-[10px] text-[var(--color-accent)] font-semibold shrink-0">File ghi âm</span>
                </template>
                <span v-else class="text-[11px] text-[var(--color-bad)] font-medium px-1">
                  Tệp ghi âm cũ bị lỗi định dạng — các bản ghi mới sẽ phát đầy đủ.
                </span>
              </div>
            </div>
          </div>
        </div>

        <div class="pt-4 border-t border-zinc-200 mt-4 flex justify-between items-center shrink-0 flex-wrap gap-2">
          <div class="flex items-center gap-3">
            <router-link 
              to="/teacher/logs"
              class="text-xs font-bold text-[var(--color-accent)] hover:text-[var(--color-accent)] flex items-center gap-1.5"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
              </svg>
              Xem Bản đồ nhiệt & Timeline (CRI)
            </router-link>
            <span class="text-zinc-300">•</span>
            <router-link 
              :to="'/teacher/incident-report/' + selectedStudentDetails.sessionId"
              class="text-xs font-bold text-zinc-900 hover:underline flex items-center gap-1"
            >
              Lập biên bản A4 &rarr;
            </router-link>
          </div>
          <button 
            @click="selectedStudentDetails = null"
            class="px-4 py-2 bg-zinc-900 text-white font-bold text-xs rounded-xl cursor-pointer"
          >
            Đóng
          </button>
        </div>
      </div>
    </div>

    <!-- Lightbox Modal Phóng to ảnh -->
    <div 
      v-if="lightboxUrl" 
      @click="lightboxUrl = null"
      class="fixed inset-0 z-60 bg-black/90 flex items-center justify-center p-4 cursor-zoom-out"
    >
      <img :src="lightboxUrl" class="max-w-full max-h-[90vh] rounded-lg shadow-2xl object-contain" />
    </div>

</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'

const route = useRoute()
const toast = useToast()
const examId = route.params.id

const loading = ref(true)
const autoRefresh = ref(true)
let refreshInterval: any = null

const examData = ref<any>(null)
const stats = ref<any>({
  totalEnrolled: 0,
  inProgressCount: 0,
  submittedCount: 0,
  bannedCount: 0,
  notStartedCount: 0,
  violatingStudentsCount: 0,
  totalViolations: 0
})
const students = ref<any[]>([])

const filterStatus = ref<'all' | 'in_progress' | 'violating' | 'submitted' | 'banned'>('all')
const viewMode = ref<'grid' | 'wall'>('grid')
const searchQuery = ref('')
const resettingUserId = ref<number | null>(null)

// Modals
const selectedStudentForWarn = ref<any>(null)
const customWarningMessage = ref('')
const isSubmittingWarn = ref(false)
const selectedStudentForExtend = ref<any>(null)
const extendMinutes = ref(5)
const isSubmittingExtend = ref(false)

const selectedStudentDetails = ref<any>(null)
const lightboxUrl = ref<string | null>(null)
const audioErrors = ref<Record<number, boolean>>({})
const dismissingLogId = ref<number | null>(null)

const warningTemplates = [
  'Cảnh báo: Khuôn mặt trước camera không khớp với ảnh thẻ hồ sơ! Yêu cầu xác thực lại.',
  'Yêu cầu em ngồi thẳng lại trước camera, không nhìn lệch sang bên!',
  'Hệ thống ghi nhận âm thanh lạ, vui lòng giữ trật tự tuyệt đối trong phòng thi.',
  'Cảnh cáo: Không được phép chuyển Tab hoặc thu nhỏ màn hình thi!',
  'Không che khuất camera hoặc cúi đầu quá thấp!'
]

// Tải dữ liệu phòng giám sát
const fetchLiveStatus = async () => {
  try {
    const res = await api.get(`/Exam/${examId}/live-status`)
    examData.value = res.data.exam
    stats.value = res.data.stats
    students.value = res.data.students
  } catch (err: any) {
    console.error('Lỗi khi tải trạng thái phòng thi:', err)
  } finally {
    loading.value = false
  }
}

// Bật / tắt tự động làm mới
const toggleAutoRefresh = () => {
  autoRefresh.value = !autoRefresh.value
  if (autoRefresh.value) {
    startAutoRefresh()
    toast.info('Đã bật tự động làm mới phòng thi')
  } else {
    stopAutoRefresh()
    toast.info('Đã dừng tự động làm mới')
  }
}

const startAutoRefresh = () => {
  stopAutoRefresh()
  refreshInterval = setInterval(fetchLiveStatus, 4000)
}

const stopAutoRefresh = () => {
  if (refreshInterval) clearInterval(refreshInterval)
}

// Mở modal gửi nhắc nhở
const openWarnModal = (student: any) => {
  selectedStudentForWarn.value = student
  customWarningMessage.value = warningTemplates[0]
}

const submitWarn = async () => {
  if (!selectedStudentForWarn.value?.sessionId) return
  isSubmittingWarn.value = true
  try {
    await api.post(`/ExamSession/${selectedStudentForWarn.value.sessionId}/warn`, {
      message: customWarningMessage.value
    })
    toast.success(`Đã gửi cảnh báo tới thí sinh ${selectedStudentForWarn.value.fullName}!`)
    selectedStudentForWarn.value = null
  } catch (err: any) {
    toast.error('Lỗi gửi cảnh báo: ' + (err.response?.data?.message || err.message))
  } finally {
    isSubmittingWarn.value = false
  }
}

const openExtendModal = (student: any) => {
  selectedStudentForExtend.value = student
  extendMinutes.value = 5
}

const submitExtendTime = async () => {
  if (!selectedStudentForExtend.value?.sessionId) return
  isSubmittingExtend.value = true
  try {
    const res = await api.post(`/ExamSession/${selectedStudentForExtend.value.sessionId}/extend-time`, {
      additionalMinutes: Number(extendMinutes.value)
    })
    selectedStudentForExtend.value.extraMinutes = res.data.extraMinutes ?? ((selectedStudentForExtend.value.extraMinutes || 0) + Number(extendMinutes.value))
    toast.success(res.data.message || `Đã gia hạn thêm ${extendMinutes.value} phút!`)
    selectedStudentForExtend.value = null
  } catch (err: any) {
    toast.error('Lỗi gia hạn thời gian: ' + (err.response?.data?.message || err.message))
  } finally {
    isSubmittingExtend.value = false
  }
}

// Đình chỉ thi thí sinh
const disqualify = async (student: any) => {
  if (!confirm(`XÁC NHẬN ĐÌNH CHỈ THI: Bạn có chắc chắn muốn hủy phiên thi của thí sinh "${student.fullName}"? Thí sinh sẽ bị dừng làm bài ngay lập tức!`)) {
    return
  }

  try {
    await api.post(`/ExamSession/${student.sessionId}/disqualify`)
    toast.success(`Đã đình chỉ bài thi của thí sinh ${student.fullName}`)
    fetchLiveStatus()
  } catch (err: any) {
    toast.error('Lỗi khi đình chỉ thi: ' + (err.response?.data?.message || err.message))
  }
}

// Đình chỉ ngay do nghi vấn thi hộ / mạo danh
const disqualifyForImpersonation = async (student: any) => {
  if (!confirm(`XÁC NHẬN PHÁT HIỆN THI HỘ / MẠO DANH: Bạn xác nhận thí sinh "${student.fullName}" không khớp với ảnh thẻ hồ sơ gốc và muốn ĐÌNH CHỈ THI ngay lập tức?`)) {
    return
  }

  try {
    await api.post(`/ExamSession/${student.sessionId}/disqualify`)
    toast.error(`ĐÃ ĐÌNH CHỈ THI do nghi vấn thi hộ: ${student.fullName}`)
    selectedStudentDetails.value = null
    fetchLiveStatus()
  } catch (err: any) {
    toast.error('Lỗi khi đình chỉ thi: ' + (err.response?.data?.message || err.message))
  }
}

// Cho phép thí sinh thi lại (đặt lại phiên thi)
const resetStudentSession = async (student: any) => {
  if (!student?.userId) return
  if (!confirm(`CHO PHÉP THI LẠI: Đặt lại phiên thi của "${student.fullName}" sẽ xóa toàn bộ bài làm, điểm số và nhật ký vi phạm cũ của thí sinh này trong ca thi. Tiếp tục?`)) {
    return
  }

  resettingUserId.value = student.userId
  try {
    await api.post(`/ExamSession/reset/${examId}?studentId=${student.userId}`)
    toast.success(`Đã đặt lại phiên thi cho thí sinh ${student.fullName}`)
    await fetchLiveStatus()
  } catch (err: any) {
    const msg = err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
    toast.error('Lỗi khi đặt lại phiên thi: ' + msg)
  } finally {
    resettingUserId.value = null
  }
}

// Cán bộ giám thị cập nhật ảnh thẻ hồ sơ cho thí sinh
const proctorAvatarInputRef = ref<HTMLInputElement | null>(null)
const handleProctorUploadAvatar = async (e: Event) => {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (!file || !selectedStudentDetails.value) return

  if (!file.type.startsWith('image/')) {
    return toast.error('Vui lòng chọn file hình ảnh hợp lệ (.jpg, .png).')
  }

  const reader = new FileReader()
  reader.onload = async () => {
    const base64 = reader.result as string
    try {
      const res = await api.post('/Auth/upload-avatar', {
        base64Image: base64,
        targetUserId: selectedStudentDetails.value.userId
      })
      toast.success(`Đã cập nhật ảnh hồ sơ cho ${selectedStudentDetails.value.fullName}!`)
      selectedStudentDetails.value.avatarUrl = res.data.avatarUrl
      fetchLiveStatus()
    } catch (err: any) {
      toast.error('Không thể cập nhật ảnh: ' + (err.response?.data?.message || err.message))
    }
  }
  reader.readAsDataURL(file)
}

const openDetailsModal = (student: any) => {
  selectedStudentDetails.value = student
}

const dismissLog = async (logId: number) => {
  if (!confirm('Xác nhận bỏ qua cảnh báo này? Bản ghi sẽ được xóa khỏi nhật ký và biên bản sự cố của thí sinh.')) {
    return
  }

  dismissingLogId.value = logId
  try {
    await api.delete(`/CheatingLog/${logId}`)
    toast.success('Đã bỏ qua cảnh báo oan.')
    await fetchLiveStatus()
    if (selectedStudentDetails.value) {
      const updated = students.value.find(s => s.userId === selectedStudentDetails.value.userId)
      selectedStudentDetails.value = updated || null
    }
  } catch (err: any) {
    toast.error('Không thể bỏ qua cảnh báo: ' + (err.response?.data?.message || err.message))
  } finally {
    dismissingLogId.value = null
  }
}

const openLightbox = (url: string) => {
  lightboxUrl.value = resolveMediaUrl(url)
}

const formatTime = (dateStr: string) => {
  if (!dateStr) return ''
  return new Date(dateStr).toLocaleTimeString('vi-VN')
}

const getCardBorderClass = (s: any) => {
  if (s.violationsCount > 0) return 'border-rose-300 ring-1 ring-rose-500/10'
  if (s.status === 'InProgress') return 'border-emerald-200'
  if (s.status === 'Submitted') return 'border-[var(--color-accent-border)]'
  return 'border-zinc-200'
}

// Lọc danh sách
const filteredStudents = computed(() => {
  return students.value.filter(s => {
    if (filterStatus.value === 'in_progress' && s.status !== 'InProgress') return false
    if (filterStatus.value === 'violating' && s.violationsCount === 0) return false
    if (filterStatus.value === 'submitted' && s.status !== 'Submitted') return false
    if (filterStatus.value === 'banned' && s.status !== 'Banned') return false

    if (searchQuery.value.trim()) {
      const q = searchQuery.value.trim().toLowerCase()
      const matchName = s.fullName?.toLowerCase().includes(q)
      const matchUsername = s.username?.toLowerCase().includes(q)
      if (!matchName && !matchUsername) return false
    }

    return true
  })
})

const cameraWallStudents = computed(() => {
  return students.value.filter(s => {
    if (s.status !== 'InProgress') return false
    if (searchQuery.value.trim()) {
      const q = searchQuery.value.trim().toLowerCase()
      const matchName = s.fullName?.toLowerCase().includes(q)
      const matchUsername = s.username?.toLowerCase().includes(q)
      if (!matchName && !matchUsername) return false
    }
    return true
  })
})

onMounted(() => {
  fetchLiveStatus()
  startAutoRefresh()
})

onUnmounted(() => {
  stopAutoRefresh()
})
</script>
