<template>
    <div v-if="loading" class="flex justify-center items-center py-24">
      <div class="flex flex-col items-center gap-3">
        <div class="animate-spin rounded-full h-9 w-9 border-b-2 border-[var(--color-accent)]"></div>
        <p class="text-xs font-bold text-zinc-500">Đang đồng bộ dữ liệu Khảo thí & Chỉ số Sư phạm...</p>
      </div>
    </div>

    <div v-else class="max-w-6xl mx-auto w-full space-y-6 pb-12">
      <!-- Breadcrumb & Header -->
      <header class="flex flex-col sm:flex-row sm:items-end justify-between gap-4 border-b border-zinc-200 pb-5">
        <div>
          <div class="flex items-center gap-2 mb-2">
            <router-link to="/teacher" class="text-xs font-bold text-zinc-500 hover:text-zinc-900 transition-colors flex items-center gap-1">
              &larr; Bảng điều khiển
            </router-link>
            <span class="text-zinc-300">•</span>
            <router-link :to="'/teacher/exam/' + route.params.id + '/live'" class="text-xs font-bold text-rose-600 hover:text-rose-700 transition-colors flex items-center gap-1.5">
              <span class="w-2 h-2 rounded-full bg-rose-500 animate-pulse"></span>
              Phòng Giám sát Trực tiếp &rarr;
            </router-link>
          </div>

          <div class="flex flex-wrap items-center gap-3">
            <h1 class="text-2xl font-extrabold tracking-tight text-zinc-900">
              {{ examTitle || 'Báo cáo kết quả thi' }}
            </h1>
            <span class="px-2.5 py-0.5 rounded-full text-xs font-bold bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]">
              PIN: {{ accessCode || '------' }}
            </span>
            <span v-if="requireWhitelist" class="px-2.5 py-0.5 rounded-full text-xs font-bold bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)] flex items-center gap-1">
              <span class="w-1.5 h-1.5 rounded-full bg-[var(--color-warn)]"></span>
              Khóa Whitelist MSSV
            </span>
            <span v-else class="px-2.5 py-0.5 rounded-full text-xs font-bold bg-emerald-50 text-emerald-700 border border-emerald-200 flex items-center gap-1">
              <span class="w-1.5 h-1.5 rounded-full bg-emerald-500"></span>
              Phòng mở tự do
            </span>
          </div>
        </div>

        <div class="flex flex-wrap items-center gap-2">
          <button 
            @click="refreshData" 
            :disabled="refreshing"
            class="bg-white hover:bg-zinc-50 text-zinc-700 font-bold px-3.5 py-2 rounded-xl transition-colors border border-zinc-200 shadow-2xs flex items-center gap-1.5 text-xs cursor-pointer"
            title="Tải lại dữ liệu mới nhất"
          >
            <svg class="w-3.5 h-3.5 text-zinc-500" :class="{ 'animate-spin': refreshing }" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
            </svg>
            Làm mới
          </button>

          <button 
            @click="exportToExcel" 
            class="bg-emerald-600 hover:bg-emerald-700 text-white font-bold px-4 py-2 rounded-xl transition-colors shadow-2xs flex items-center gap-1.5 text-xs cursor-pointer"
          >
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
            </svg>
            Xuất Bảng Điểm (Excel / CSV)
          </button>
        </div>
      </header>

      <!-- Navigation Tabs (Gọn gàng, dễ hiểu) -->
      <nav class="flex border-b border-zinc-200 space-x-1 overflow-x-auto" aria-label="Tabs">
        <button
          @click="activeTab = 'grades'"
          :class="[
            activeTab === 'grades'
              ? 'border-[var(--color-accent)] text-[var(--color-accent)] font-extrabold'
              : 'border-transparent text-zinc-500 hover:text-zinc-700 hover:border-zinc-300 font-bold',
            'whitespace-nowrap py-3 px-4 border-b-2 text-xs sm:text-sm flex items-center gap-2 cursor-pointer transition-colors'
          ]"
        >
          <span>Bảng điểm &amp; Phổ điểm</span>
          <span class="px-2 py-0.5 rounded-full text-[11px] bg-zinc-100 text-zinc-700 font-bold">
            {{ leaderboard.length }}
          </span>
        </button>

        <button
          @click="activeTab = 'psychometrics'"
          :class="[
            activeTab === 'psychometrics'
              ? 'border-[var(--color-accent)] text-[var(--color-accent)] font-extrabold'
              : 'border-transparent text-zinc-500 hover:text-zinc-700 hover:border-zinc-300 font-bold',
            'whitespace-nowrap py-3 px-4 border-b-2 text-xs sm:text-sm flex items-center gap-2 cursor-pointer transition-colors'
          ]"
        >
          <span>Phân tích câu hỏi</span>
          <span class="px-2 py-0.5 rounded-full text-[11px] bg-zinc-100 text-zinc-700 font-bold">
            {{ itemAnalysisQuestions.length }} câu
          </span>
        </button>

        <button
          @click="activeTab = 'whitelist'"
          :class="[
            activeTab === 'whitelist'
              ? 'border-[var(--color-accent)] text-[var(--color-accent)] font-extrabold'
              : 'border-transparent text-zinc-500 hover:text-zinc-700 hover:border-zinc-300 font-bold',
            'whitespace-nowrap py-3 px-4 border-b-2 text-xs sm:text-sm flex items-center gap-2 cursor-pointer transition-colors'
          ]"
        >
          <span>Danh sách thí sinh (MSSV)</span>
          <span class="px-2 py-0.5 rounded-full text-[11px] bg-[var(--color-warn-soft)] text-[var(--color-warn)] font-bold border border-[var(--color-warn-border)]">
            {{ whitelistStudents.length }} SV
          </span>
        </button>
      </nav>

      <!-- ======================================================== -->
      <!-- TAB 1: BẢNG ĐIỂM & PHỔ ĐIỂM                              -->
      <!-- ======================================================== -->
      <div v-show="activeTab === 'grades'" class="space-y-6">
        <!-- 4 Key Metrics Cards (Gọn, đủ ý chính) -->
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Bài nộp</p>
            <p class="text-2xl font-black text-zinc-900 mt-1 font-mono">{{ leaderboard.length }}</p>
            <p class="text-xs text-zinc-500 mt-0.5">
              Đã hoàn thành<span v-if="classStats?.bannedCount > 0"> ({{ classStats.bannedCount }} đình chỉ)</span>
            </p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Điểm trung bình (Hệ 10)</p>
            <p class="text-2xl font-black text-[var(--color-accent)] mt-1 font-mono">
              {{ classStats?.averageScore10 ? classStats.averageScore10.toFixed(1) : '0.0' }}
            </p>
            <p class="text-xs text-zinc-500 mt-0.5">
              Cao nhất {{ classStats?.highestScore10 ?? 0 }} · Thấp nhất {{ classStats?.lowestScore10 ?? 0 }}
            </p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Tỷ lệ đạt (≥ 4.0đ)</p>
            <p class="text-2xl font-black text-emerald-600 mt-1 font-mono">
              {{ classStats?.passRatePercent ?? 0 }}%
            </p>
            <p class="text-xs text-emerald-700 font-medium mt-0.5">Đạt chuẩn qua môn</p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Không đạt (&lt; 4.0đ)</p>
            <p class="text-2xl font-black text-rose-600 mt-1 font-mono">
              {{ classStats?.failCount ?? 0 }}
            </p>
            <p class="text-xs text-rose-600 font-medium mt-0.5">
              {{ classStats?.bannedCount > 0 ? `Gồm ${classStats.bannedCount} đình chỉ` : 'Cần thi lại' }}
            </p>
          </div>
        </div>

        <!-- Phổ điểm & Cơ cấu học lực -->
        <div v-if="leaderboard.length > 0" class="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div class="lg:col-span-2 bg-white border border-zinc-200 rounded-2xl p-5 shadow-2xs">
            <div class="mb-4">
              <h2 class="text-xs font-bold text-zinc-900 uppercase tracking-wider">
                Phổ điểm theo thang chữ (A – F)
              </h2>
              <p class="text-xs text-zinc-500 mt-0.5">Phân bố điểm sinh viên theo quy chuẩn tín chỉ</p>
            </div>
            <div class="h-64">
              <Bar :data="chartData" :options="chartOptions" />
            </div>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-5 shadow-2xs flex flex-col justify-between">
            <div>
              <h3 class="text-xs font-bold text-zinc-900 uppercase tracking-wider mb-3">
                Cơ Cấu Học Lực Lớp Học Phần
              </h3>
              <div class="space-y-3">
                <div class="flex items-center justify-between p-2.5 rounded-xl bg-emerald-50 border border-emerald-100">
                  <div class="flex items-center gap-2">
                    <span class="w-6 h-6 rounded-lg bg-emerald-600 text-white font-black text-xs flex items-center justify-center">A</span>
                    <span class="text-xs font-bold text-emerald-950">Giỏi / Xuất sắc (8.5 - 10)</span>
                  </div>
                  <span class="font-mono font-bold text-emerald-900 text-xs">{{ classStats?.countA ?? 0 }} SV</span>
                </div>

                <div class="flex items-center justify-between p-2.5 rounded-xl bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)]">
                  <div class="flex items-center gap-2">
                    <span class="w-6 h-6 rounded-lg bg-[var(--color-accent)] text-white font-black text-xs flex items-center justify-center">B</span>
                    <span class="text-xs font-bold text-[var(--color-ink)]">Khá (7.0 - 8.4)</span>
                  </div>
                  <span class="font-mono font-bold text-[var(--color-ink)] text-xs">{{ classStats?.countB ?? 0 }} SV</span>
                </div>

                <div class="flex items-center justify-between p-2.5 rounded-xl bg-amber-50 border border-amber-100">
                  <div class="flex items-center gap-2">
                    <span class="w-6 h-6 rounded-lg bg-amber-600 text-white font-black text-xs flex items-center justify-center">C</span>
                    <span class="text-xs font-bold text-amber-950">Trung bình (5.5 - 6.9)</span>
                  </div>
                  <span class="font-mono font-bold text-amber-900 text-xs">{{ classStats?.countC ?? 0 }} SV</span>
                </div>

                <div class="flex items-center justify-between p-2.5 rounded-xl bg-orange-50 border border-orange-100">
                  <div class="flex items-center gap-2">
                    <span class="w-6 h-6 rounded-lg bg-orange-600 text-white font-black text-xs flex items-center justify-center">D</span>
                    <span class="text-xs font-bold text-orange-950">TB Yếu / Đạt (4.0 - 5.4)</span>
                  </div>
                  <span class="font-mono font-bold text-orange-900 text-xs">{{ classStats?.countD ?? 0 }} SV</span>
                </div>

                <div class="flex items-center justify-between p-2.5 rounded-xl bg-rose-50 border border-rose-100">
                  <div class="flex items-center gap-2">
                    <span class="w-6 h-6 rounded-lg bg-rose-600 text-white font-black text-xs flex items-center justify-center">F</span>
                    <span class="text-xs font-bold text-rose-950">Kém / Không đạt (&lt; 4.0)</span>
                  </div>
                  <span class="font-mono font-bold text-rose-900 text-xs">{{ classStats?.countF ?? 0 }} SV</span>
                </div>
              </div>
            </div>

            <div class="mt-4 pt-3 border-t border-zinc-100 text-[11px] text-zinc-500">
              * Điểm GPA 4.0 quy đổi tương ứng: A=4.0, B=3.0, C=2.0, D=1.0, F=0.0.
            </div>
          </div>
        </div>

        <!-- Bảng Điểm Chi Tiết -->
        <div v-if="leaderboard.length === 0" class="bg-white border border-zinc-200 rounded-2xl p-12 text-center shadow-sm">
          <svg class="w-12 h-12 text-zinc-300 mx-auto mb-3" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
          </svg>
          <p class="text-zinc-600 font-bold text-sm">Chưa có bài thi nào hoàn thành nộp bài.</p>
          <p class="text-zinc-400 text-xs mt-1">Khi sinh viên nộp bài, hệ thống sẽ tự động cập nhật phổ điểm và bảng điểm tín chỉ tại đây.</p>
        </div>

        <div v-else class="bg-white border border-zinc-200 rounded-2xl shadow-2xs overflow-hidden">
          <div class="p-4 border-b border-zinc-200 bg-zinc-50 flex items-center justify-between">
            <h2 class="text-xs font-bold text-zinc-900 uppercase tracking-wider">
              Bảng điểm thí sinh ({{ leaderboard.length }})
            </h2>
            <span class="text-xs text-zinc-500">Xếp từ cao xuống thấp</span>
          </div>

          <div class="overflow-x-auto">
            <table class="w-full text-left text-sm whitespace-nowrap">
              <thead class="bg-zinc-100/70 border-b border-zinc-200 text-zinc-700 uppercase tracking-wider text-[11px] font-bold">
                <tr>
                  <th class="px-4 py-3">Thí sinh</th>
                  <th class="px-4 py-3 text-center">Điểm (Hệ 10)</th>
                  <th class="px-4 py-3 text-center">Xếp loại &amp; GPA</th>
                  <th class="px-4 py-3 text-center">Kết quả</th>
                  <th class="px-4 py-3 text-center">Thời gian</th>
                  <th class="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-zinc-100 text-xs">
                <tr 
                  v-for="(student, index) in leaderboard" 
                  :key="student.sessionId"
                  class="hover:bg-zinc-50/80 transition-colors"
                  :class="{ 'bg-rose-50/40': student.isBanned }"
                >
                  <td class="px-4 py-3">
                    <div class="flex items-center gap-3">
                      <span v-if="student.isBanned" class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-zinc-900 text-white font-bold text-xs shrink-0" title="Bị đình chỉ thi">—</span>
                      <span v-else-if="index === 0" class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-yellow-100 text-yellow-800 font-black text-xs border border-yellow-200 shrink-0">1</span>
                      <span v-else-if="index === 1" class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-zinc-200 text-zinc-800 font-black text-xs border border-zinc-300 shrink-0">2</span>
                      <span v-else-if="index === 2" class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-amber-100 text-amber-900 font-black text-xs border border-amber-200 shrink-0">3</span>
                      <span v-else class="inline-flex items-center justify-center w-6 h-6 rounded-full text-zinc-700 font-bold text-xs bg-zinc-100 shrink-0">{{ index + 1 }}</span>
                      <div>
                        <div class="font-bold text-zinc-900">{{ student.studentName }}</div>
                        <div class="font-mono text-[11px] text-zinc-500">{{ student.studentCode || student.studentUsername || 'SV' + student.sessionId }}</div>
                      </div>
                    </div>
                  </td>

                  <td class="px-4 py-3 text-center">
                    <span class="font-mono font-black text-sm" :class="student.score10 >= 4.0 ? 'text-zinc-900' : 'text-rose-600'">
                      {{ student.score10 }}
                    </span>
                    <span class="text-[11px] text-zinc-400 font-mono ml-1">({{ student.totalScore }}/{{ maxScore }})</span>
                  </td>

                  <td class="px-4 py-3 text-center">
                    <div class="inline-flex items-center gap-1.5">
                      <span 
                        class="inline-block px-2 py-0.5 rounded-md font-black text-xs"
                        :class="{
                          'bg-emerald-100 text-emerald-800': student.letterGrade === 'A',
                          'bg-[var(--color-accent-soft)] text-[var(--color-accent)]': student.letterGrade === 'B',
                          'bg-amber-100 text-amber-800': student.letterGrade === 'C',
                          'bg-orange-100 text-orange-800': student.letterGrade === 'D',
                          'bg-rose-100 text-rose-800': student.letterGrade === 'F'
                        }"
                      >
                        {{ student.letterGrade }}
                      </span>
                      <span class="text-zinc-600 font-medium">{{ student.classification }} · {{ student.gpa4.toFixed(1) }}</span>
                    </div>
                  </td>

                  <td class="px-4 py-3 text-center">
                    <span
                      v-if="student.isBanned"
                      class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[11px] font-bold bg-zinc-900 text-white"
                    >
                      Đình chỉ (0đ)
                    </span>
                    <span 
                      v-else
                      class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[11px] font-bold"
                      :class="student.score10 >= 4.0 ? 'bg-emerald-50 text-emerald-700 border border-emerald-200' : 'bg-rose-50 text-rose-700 border border-rose-200'"
                    >
                      <span class="w-1.5 h-1.5 rounded-full" :class="student.score10 >= 4.0 ? 'bg-emerald-500' : 'bg-rose-500'"></span>
                      {{ student.passStatus }}
                    </span>
                  </td>

                  <td class="px-4 py-3 text-center text-zinc-600 font-medium text-xs tabular-nums">
                    {{ formatDuration(student.startTime, student.submitTime) }}
                  </td>

                  <td class="px-4 py-3 text-right">
                    <div class="flex items-center justify-end gap-1.5">
                      <router-link 
                        :to="'/teacher/incident-report/' + student.sessionId"
                        class="inline-flex items-center gap-1.5 px-2.5 py-1 bg-white hover:bg-zinc-100 border border-zinc-200 text-zinc-800 rounded-lg text-xs font-bold transition-colors shadow-2xs"
                        title="Xem và in biên bản sự vụ quy chế thi"
                      >
                        Biên bản
                      </router-link>
                      <button
                        v-if="student.studentId"
                        @click="resetStudentSession(student)"
                        :disabled="resettingStudentId === student.studentId"
                        type="button"
                        class="inline-flex items-center gap-1 px-2.5 py-1 bg-[var(--color-warn-soft)] hover:opacity-90 disabled:opacity-50 text-[var(--color-warn)] border border-[var(--color-warn-border)] rounded-lg text-xs font-semibold transition-opacity cursor-pointer"
                        title="Xóa phiên làm bài cũ để cho phép thí sinh thi lại từ đầu"
                      >
                        {{ resettingStudentId === student.studentId ? 'Đang xử lý...' : 'Thi lại' }}
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- ======================================================== -->
      <!-- TAB 2: PHÂN TÍCH CÂU HỎI (ĐỘ KHÓ & ĐỘ PHÂN CÁCH)         -->
      <!-- ======================================================== -->
      <div v-show="activeTab === 'psychometrics'" class="space-y-5">
        <!-- 4 Summary KPIs -->
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-3 sm:gap-4">
          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <span class="text-[11px] font-bold uppercase tracking-wider text-zinc-500">Tổng số câu hỏi</span>
            <div class="text-2xl font-black text-zinc-900 mt-1 tabular-nums">{{ itemStats.total }}</div>
            <p class="text-[11px] text-zinc-500 mt-0.5">
              Kelley 27% · {{ itemAnalysisSummary?.kelleyGroupSize ?? 0 }} SV mỗi nhóm
            </p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <span class="text-[11px] font-bold uppercase tracking-wider text-zinc-500">Đạt chuẩn (P &amp; D)</span>
            <div class="text-2xl font-black text-emerald-700 mt-1 tabular-nums">{{ itemStats.standard }}</div>
            <p class="text-[11px] text-zinc-500 mt-0.5">P 0.40–0.84 · D ≥ 0.20</p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <span class="text-[11px] font-bold uppercase tracking-wider text-zinc-500">Cần xem xét</span>
            <div class="text-2xl font-black text-amber-600 mt-1 tabular-nums">{{ itemStats.attention }}</div>
            <p class="text-[11px] text-zinc-500 mt-0.5">Quá dễ/khó hoặc ít phân hóa</p>
          </div>

          <div
            class="border rounded-2xl p-4 shadow-2xs"
            :class="itemStats.inverted > 0 ? 'bg-rose-50/70 border-rose-200' : 'bg-white border-zinc-200'"
          >
            <span class="text-[11px] font-bold uppercase tracking-wider text-zinc-500">Đảo chiều (D &lt; 0)</span>
            <div
              class="text-2xl font-black mt-1 tabular-nums"
              :class="itemStats.inverted > 0 ? 'text-rose-700' : 'text-zinc-900'"
            >
              {{ itemStats.inverted }}
            </div>
            <p class="text-[11px] text-zinc-500 mt-0.5">Nhóm cao làm sai nhiều hơn</p>
          </div>
        </div>

        <!-- Filter & Collapsible Kelley Legend -->
        <div class="bg-white border border-zinc-200 rounded-2xl p-3.5 sm:px-4 space-y-3">
          <div class="flex flex-wrap items-center justify-between gap-2.5">
            <div class="flex flex-wrap items-center gap-1.5">
              <button
                @click="itemFilter = 'all'"
                class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-colors"
                :class="itemFilter === 'all' ? 'bg-zinc-900 text-white' : 'bg-zinc-100 text-zinc-600 hover:bg-zinc-200'"
              >
                Tất cả ({{ itemStats.total }})
              </button>
              <button
                @click="itemFilter = 'attention'"
                class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-colors"
                :class="itemFilter === 'attention' ? 'bg-amber-600 text-white' : 'bg-zinc-100 text-zinc-600 hover:bg-zinc-200'"
              >
                Cần lưu ý ({{ itemStats.attention }})
              </button>
              <button
                @click="itemFilter = 'good'"
                class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-colors"
                :class="itemFilter === 'good' ? 'bg-emerald-700 text-white' : 'bg-zinc-100 text-zinc-600 hover:bg-zinc-200'"
              >
                Đạt chuẩn ({{ itemStats.standard }})
              </button>
              <button
                v-if="itemStats.inverted > 0"
                @click="itemFilter = 'inverted'"
                class="px-3 py-1.5 rounded-lg text-xs font-semibold transition-colors"
                :class="itemFilter === 'inverted' ? 'bg-rose-600 text-white' : 'bg-rose-50 text-rose-700 hover:bg-rose-100'"
              >
                Đảo chiều ({{ itemStats.inverted }})
              </button>
            </div>

            <button
              @click="showLegend = !showLegend"
              class="inline-flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-medium text-zinc-600 hover:text-zinc-900 hover:bg-zinc-100 transition-colors"
            >
              <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span>{{ showLegend ? 'Ẩn thang đo' : 'Thang đo P & D' }}</span>
            </button>
          </div>

          <div v-show="showLegend" class="pt-3 border-t border-zinc-100 grid grid-cols-1 md:grid-cols-2 gap-2.5 text-xs">
            <div class="flex flex-wrap items-center gap-1.5 text-zinc-600">
              <span class="font-bold text-zinc-800 mr-1">Độ khó (P):</span>
              <span class="px-2 py-0.5 rounded bg-emerald-50 text-emerald-700 font-semibold">≥ 0.85 Rất dễ</span>
              <span class="px-2 py-0.5 rounded bg-[var(--color-accent-soft)] text-[var(--color-accent)] font-semibold">0.40–0.84 Chuẩn</span>
              <span class="px-2 py-0.5 rounded bg-amber-50 text-amber-700 font-semibold">0.20–0.39 Khó</span>
              <span class="px-2 py-0.5 rounded bg-rose-50 text-rose-700 font-semibold">&lt; 0.20 Rất khó</span>
            </div>

            <div class="flex flex-wrap items-center gap-1.5 text-zinc-600">
              <span class="font-bold text-zinc-800 mr-1">Phân cách (D):</span>
              <span class="px-2 py-0.5 rounded bg-emerald-50 text-emerald-700 font-semibold">≥ 0.40 Xuất sắc</span>
              <span class="px-2 py-0.5 rounded bg-teal-50 text-teal-700 font-semibold">0.30–0.39 Tốt</span>
              <span class="px-2 py-0.5 rounded bg-amber-50 text-amber-700 font-semibold">0.20–0.29 Tạm</span>
              <span class="px-2 py-0.5 rounded bg-rose-50 text-rose-700 font-semibold">&lt; 0 Đảo chiều</span>
            </div>
          </div>
        </div>

        <!-- Questions List -->
        <div v-if="itemAnalysisQuestions.length === 0" class="bg-white border border-zinc-200 rounded-2xl p-12 text-center shadow-2xs">
          <p class="text-zinc-600 font-semibold text-sm">Chưa có dữ liệu câu hỏi.</p>
        </div>

        <div v-else-if="filteredItemQuestions.length === 0" class="bg-white border border-zinc-200 rounded-2xl p-10 text-center shadow-2xs space-y-2">
          <p class="text-zinc-700 font-semibold text-sm">Không có câu hỏi nào thuộc nhóm lọc này.</p>
          <button
            @click="itemFilter = 'all'"
            class="text-xs font-semibold text-[var(--color-accent)] hover:underline"
          >
            Xem tất cả câu hỏi
          </button>
        </div>

        <div v-else class="space-y-3">
          <div
            v-for="q in filteredItemQuestions"
            :key="q.id"
            class="bg-white border rounded-2xl p-4 sm:p-5 shadow-2xs transition-colors hover:border-zinc-300 space-y-3.5"
            :class="q.discriminationD < 0 ? 'border-rose-300 bg-rose-50/15' : 'border-zinc-200'"
          >
            <!-- Header Row: Question Meta + Side-by-side P & D Pills -->
            <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-2.5">
              <div class="flex flex-wrap items-center gap-2">
                <span class="px-2.5 py-0.5 rounded-md bg-zinc-900 text-white font-bold text-xs">
                  Câu {{ q.questionIndex }}
                </span>
                <span class="text-xs font-semibold text-emerald-700 bg-emerald-50 px-2 py-0.5 rounded border border-emerald-200">
                  Đáp án {{ q.correctAnswer }}
                </span>
                <span class="text-xs text-zinc-500">{{ q.points }} điểm</span>
                <span
                  v-if="q.discriminationD < 0"
                  class="px-2 py-0.5 rounded bg-rose-600 text-white font-bold text-[11px]"
                >
                  Đảo chiều
                </span>
              </div>

              <div class="flex flex-wrap items-center gap-2 shrink-0">
                <span
                  class="inline-flex items-center gap-1.5 font-mono text-xs font-bold px-2.5 py-1 rounded-lg border"
                  :class="{
                    'bg-emerald-50 text-emerald-800 border-emerald-200': q.difficultyP >= 0.85,
                    'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]': q.difficultyP >= 0.40 && q.difficultyP < 0.85,
                    'bg-amber-50 text-amber-800 border-amber-200': q.difficultyP >= 0.20 && q.difficultyP < 0.40,
                    'bg-rose-50 text-rose-800 border-rose-200': q.difficultyP < 0.20
                  }"
                >
                  <span>P = {{ q.difficultyP.toFixed(2) }}</span>
                  <span class="font-sans font-semibold opacity-80">· {{ q.difficultyLabel }}</span>
                </span>

                <span
                  class="inline-flex items-center gap-1.5 font-mono text-xs font-bold px-2.5 py-1 rounded-lg border"
                  :class="{
                    'bg-emerald-50 text-emerald-800 border-emerald-200': q.discriminationD >= 0.40,
                    'bg-teal-50 text-teal-800 border-teal-200': q.discriminationD >= 0.30 && q.discriminationD < 0.40,
                    'bg-amber-50 text-amber-800 border-amber-200': q.discriminationD >= 0.20 && q.discriminationD < 0.30,
                    'bg-zinc-100 text-zinc-700 border-zinc-200': q.discriminationD >= 0 && q.discriminationD < 0.20,
                    'bg-rose-600 text-white border-rose-600': q.discriminationD < 0
                  }"
                >
                  <span>D = {{ q.discriminationD.toFixed(2) }}</span>
                  <span class="font-sans font-semibold opacity-90">· {{ q.discriminationLabel }}</span>
                </span>
              </div>
            </div>

            <!-- Question Content -->
            <p class="text-[15px] font-semibold text-zinc-900 leading-snug">
              {{ q.content }}
            </p>

            <!-- Compact Distractor Frequency Bars -->
            <div class="space-y-2">
              <div class="flex items-center justify-between text-[11px] text-zinc-500">
                <span class="font-semibold uppercase tracking-wider text-zinc-600">Tỷ lệ chọn phương án</span>
                <span class="font-medium tabular-nums">
                  {{ q.correctCount }} / {{ q.totalAnswers }} thí sinh làm đúng
                </span>
              </div>

              <div class="grid grid-cols-2 sm:grid-cols-5 gap-2">
                <div
                  v-for="opt in ['A', 'B', 'C', 'D']"
                  :key="opt"
                  class="rounded-xl border px-3 py-2 transition-colors"
                  :class="
                    opt === q.correctAnswer
                      ? 'bg-emerald-50/70 border-emerald-300 text-emerald-950'
                      : (q.distractorCounts?.[opt] || 0) > 0
                        ? 'bg-white border-zinc-200 text-zinc-800'
                        : 'bg-zinc-50/70 border-zinc-200/80 text-zinc-400'
                  "
                >
                  <div class="flex items-center justify-between text-xs font-bold">
                    <span class="inline-flex items-center gap-1">
                      <span>{{ opt }}</span>
                      <span v-if="opt === q.correctAnswer" class="text-emerald-600">✓</span>
                    </span>
                    <span class="font-mono tabular-nums">
                      {{ getOptionPercent(q, opt) }}%
                      <span class="font-normal opacity-70">({{ q.distractorCounts?.[opt] || 0 }})</span>
                    </span>
                  </div>
                  <div class="h-1.5 w-full rounded-full bg-zinc-200/70 mt-1.5 overflow-hidden">
                    <div
                      class="h-full rounded-full transition-all duration-300"
                      :class="opt === q.correctAnswer ? 'bg-emerald-500' : 'bg-zinc-400'"
                      :style="{ width: `${getOptionPercent(q, opt)}%` }"
                    ></div>
                  </div>
                </div>

                <div class="rounded-xl border border-zinc-200/80 bg-zinc-50/70 px-3 py-2 text-zinc-500">
                  <div class="flex items-center justify-between text-xs font-semibold">
                    <span>Bỏ trống</span>
                    <span class="font-mono tabular-nums">
                      {{ getOptionPercent(q, 'Trống') }}%
                      <span class="font-normal opacity-70">({{ q.distractorCounts?.['Trống'] || 0 }})</span>
                    </span>
                  </div>
                  <div class="h-1.5 w-full rounded-full bg-zinc-200/70 mt-1.5 overflow-hidden">
                    <div
                      class="h-full rounded-full bg-zinc-300 transition-all duration-300"
                      :style="{ width: `${getOptionPercent(q, 'Trống')}%` }"
                    ></div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Subtle Recommendation Footer -->
            <div
              class="pt-2.5 border-t text-xs flex items-start gap-2"
              :class="q.discriminationD < 0 ? 'border-rose-200 text-rose-800' : 'border-zinc-100 text-zinc-600'"
            >
              <svg
                class="w-4 h-4 shrink-0 mt-0.5"
                :class="q.discriminationD < 0 ? 'text-rose-600' : 'text-[var(--color-accent)]'"
                fill="none"
                viewBox="0 0 24 24"
                stroke="currentColor"
              >
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <p class="leading-relaxed">
                <span class="font-semibold" :class="q.discriminationD < 0 ? 'text-rose-900' : 'text-zinc-800'">
                  Khuyến nghị:
                </span>
                {{ q.recommendation }}
              </p>
            </div>
          </div>
        </div>
      </div>

      <!-- ======================================================== -->
      <!-- TAB 3: QUẢN LÝ LỚP TÍN CHỈ & ĐIỂM DANH (MSSV WHITELIST)  -->
      <!-- ======================================================== -->
      <div v-show="activeTab === 'whitelist'" class="space-y-6">
        <!-- Control Card for Whitelist Enforcement -->
        <div class="bg-white border border-zinc-200 rounded-2xl p-5 shadow-2xs flex flex-col md:flex-row md:items-center justify-between gap-4">
          <div class="space-y-1">
            <div class="flex items-center gap-2">
              <span class="font-extrabold text-sm text-zinc-900">Chế độ Bảo Mật Lớp Tín Chỉ:</span>
              <span 
                class="px-2.5 py-0.5 rounded-full text-xs font-black"
                :class="requireWhitelist ? 'bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)]' : 'bg-zinc-100 text-zinc-700'"
              >
                {{ requireWhitelist ? 'ĐANG BẬT: CHỈ MSSV TRONG DANH SÁCH MỚI ĐƯỢC VÀO THI' : 'ĐANG TẮT: VÀO THI TỰ DO BẰNG MÃ PIN' }}
              </span>
            </div>
            <p class="text-xs text-zinc-500">
              Khi bật, hệ thống đối soát MSSV của thí sinh khi nhập mã PIN. Người ngoài lớp hoặc không có tên sẽ bị chặn ngay tại cửa phòng thi.
            </p>
          </div>

          <div class="flex flex-wrap items-center gap-2.5 shrink-0">
            <button
              @click="toggleWhitelistMode"
              :class="requireWhitelist ? 'bg-zinc-100 hover:bg-zinc-200 text-zinc-800' : 'bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] text-white'"
              class="font-bold px-4 py-2 rounded-xl text-xs transition-colors shadow-2xs flex items-center gap-1.5 cursor-pointer"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4" />
              </svg>
              {{ requireWhitelist ? 'Tắt Chế Độ Khóa Phòng' : 'Kích Hoạt Khóa Whitelist' }}
            </button>

            <button
              @click="openImportModal"
              class="bg-[var(--color-accent-soft)] hover:bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] font-bold px-4 py-2 rounded-xl text-xs transition-colors shadow-2xs flex items-center gap-1.5 cursor-pointer"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
              </svg>
              Nhập Danh Sách Lớp (Excel/Text)
            </button>

            <button
              v-if="whitelistStudents.length > 0"
              @click="clearWhitelistConfirm"
              class="bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 font-bold px-3 py-2 rounded-xl text-xs transition-colors cursor-pointer"
              title="Xóa toàn bộ danh sách lớp"
            >
              Dọn dẹp
            </button>
          </div>
        </div>

        <!-- Attendance Stats Row -->
        <div class="grid grid-cols-2 sm:grid-cols-5 gap-3">
          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Tổng Sĩ Số</p>
            <p class="text-2xl font-black text-zinc-900 mt-1 font-mono">{{ whitelistStats?.totalWhitelisted ?? whitelistStudents.length }}</p>
            <p class="text-[10px] text-zinc-400 mt-0.5">Sinh viên trong lớp</p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Có mặt / Điểm danh</p>
            <p class="text-2xl font-black text-emerald-600 mt-1 font-mono">{{ whitelistStats?.presentCount ?? 0 }}</p>
            <p class="text-[10px] text-emerald-600 font-bold mt-0.5">Đã vào phòng thi</p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Đã Nộp Bài</p>
            <p class="text-2xl font-black text-[var(--color-accent)] mt-1 font-mono">{{ whitelistStats?.submittedCount ?? 0 }}</p>
            <p class="text-[10px] text-zinc-400 mt-0.5">Hoàn tất thi</p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Vắng Thi</p>
            <p class="text-2xl font-black text-rose-600 mt-1 font-mono">{{ whitelistStats?.absentCount ?? 0 }}</p>
            <p class="text-[10px] text-rose-500 font-bold mt-0.5">Chưa vào phòng</p>
          </div>

          <div class="bg-white border border-zinc-200 rounded-2xl p-4 shadow-2xs">
            <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider">Tỷ Lệ Dự Thi</p>
            <p class="text-2xl font-black text-[var(--color-warn)] mt-1 font-mono">{{ whitelistStats?.attendanceRate ?? 0 }}%</p>
            <p class="text-[10px] text-zinc-400 mt-0.5">Chuyên cần ca thi</p>
          </div>
        </div>

        <!-- Whitelist Data Table -->
        <div v-if="whitelistStudents.length === 0" class="bg-white border border-zinc-200 rounded-2xl p-12 text-center shadow-sm">
          <svg class="w-12 h-12 text-zinc-300 mx-auto mb-3" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M18 9v3m0 0v3m0-3h3m-3 0h-3m-2-5a4 4 0 11-8 0 4 4 0 018 0zM3 20a6 6 0 0112 0v1H3v-1z" />
          </svg>
          <p class="text-zinc-600 font-bold text-sm">Chưa có danh sách lớp tín chỉ được gán cho ca thi này.</p>
          <p class="text-zinc-400 text-xs mt-1">Bấm "Nhập Danh Sách Lớp" để nạp danh sách MSSV từ file Excel hoặc dán danh sách sinh viên.</p>
          <button 
            @click="openImportModal"
            class="mt-4 px-4 py-2 bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] text-white font-bold text-xs rounded-xl shadow-xs cursor-pointer inline-flex items-center gap-1.5"
          >
            + Nhập Danh Sách Ngay
          </button>
        </div>

        <div v-else class="bg-white border border-zinc-200 rounded-2xl shadow-2xs overflow-hidden">
          <div class="p-4 border-b border-zinc-200 bg-zinc-50 flex items-center justify-between">
            <h2 class="text-xs font-bold text-zinc-900 uppercase tracking-wider">
              Danh Sách Sinh Viên Lớp Học Phần & Trạng Thái Tham Gia
            </h2>
            <span class="text-xs text-zinc-500 font-semibold">{{ whitelistStudents.length }} sinh viên</span>
          </div>

          <div class="overflow-x-auto">
            <table class="w-full text-left text-sm whitespace-nowrap">
              <thead class="bg-zinc-100/70 border-b border-zinc-200 text-zinc-700 uppercase tracking-wider text-[11px] font-bold">
                <tr>
                  <th class="px-4 py-3 w-12 text-center">STT</th>
                  <th class="px-4 py-3">Mã SV / MSSV</th>
                  <th class="px-4 py-3">Họ và Tên</th>
                  <th class="px-4 py-3">Lớp Sinh Hoạt</th>
                  <th class="px-4 py-3 text-center">Trạng Thái Ca Thi</th>
                  <th class="px-4 py-3 text-center">Điểm Hệ 10</th>
                  <th class="px-4 py-3 text-center">Điểm Chữ</th>
                  <th class="px-4 py-3 text-center">Ảnh Điểm Danh AI</th>
                  <th class="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-zinc-100 text-xs">
                <tr 
                  v-for="(st, idx) in whitelistStudents" 
                  :key="st.id"
                  class="hover:bg-zinc-50/80 transition-colors"
                >
                  <td class="px-4 py-3 text-center font-bold text-zinc-400">
                    {{ idx + 1 }}
                  </td>
                  <td class="px-4 py-3 font-mono font-bold text-[var(--color-accent)] text-xs">
                    {{ st.studentCode }}
                  </td>
                  <td class="px-4 py-3 font-bold text-zinc-900 text-xs">
                    {{ st.fullName }}
                  </td>
                  <td class="px-4 py-3 font-medium text-zinc-600">
                    {{ st.classRoom || 'Chưa phân lớp' }}
                  </td>
                  <td class="px-4 py-3 text-center">
                    <span 
                      v-if="st.status === 'Submitted'"
                      class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-emerald-50 text-emerald-700 border border-emerald-200"
                    >
                      <span class="w-1.5 h-1.5 rounded-full bg-emerald-500"></span>
                      ✓ Đã nộp bài
                    </span>
                    <span 
                      v-else-if="st.status === 'InProgress'"
                      class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] animate-pulse"
                    >
                      <span class="w-1.5 h-1.5 rounded-full bg-[var(--color-accent)]"></span>
                      Đang làm bài
                    </span>
                    <span 
                      v-else-if="st.status === 'Banned'"
                      class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-rose-50 text-rose-700 border border-rose-200"
                    >
                      ⚠ Đã bị đình chỉ
                    </span>
                    <span 
                      v-else
                      class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[11px] font-semibold bg-zinc-100 text-zinc-500"
                    >
                      ✕ Vắng thi
                    </span>
                  </td>
                  <td class="px-4 py-3 text-center font-mono font-black text-sm">
                    {{ st.score10 !== null ? st.score10 : '-' }}
                  </td>
                  <td class="px-4 py-3 text-center">
                    <span 
                      v-if="st.letterGrade"
                      class="inline-block px-2 py-0.5 rounded-md font-black text-xs"
                      :class="{
                        'bg-emerald-100 text-emerald-800': st.letterGrade === 'A',
                        'bg-[var(--color-accent-soft)] text-[var(--color-accent)]': st.letterGrade === 'B',
                        'bg-amber-100 text-amber-800': st.letterGrade === 'C',
                        'bg-orange-100 text-orange-800': st.letterGrade === 'D',
                        'bg-rose-100 text-rose-800': st.letterGrade === 'F'
                      }"
                    >
                      {{ st.letterGrade }}
                    </span>
                    <span v-else class="text-zinc-400">-</span>
                  </td>
                  <td class="px-4 py-3 text-center">
                    <img 
                      v-if="st.checkinSnapshotUrl" 
                      :src="resolveMediaUrl(st.checkinSnapshotUrl)" 
                      class="w-7 h-7 rounded-full object-cover border border-emerald-400 mx-auto" 
                      alt="Checkin"
                      title="Ảnh quét mặt webcam đầu vào"
                    />
                    <span v-else class="text-[10px] text-zinc-400 italic">Chưa quét</span>
                  </td>
                  <td class="px-4 py-3 text-right">
                    <button 
                      @click="removeWhitelistStudent(st.id)"
                      class="text-zinc-400 hover:text-rose-600 transition-colors p-1 rounded hover:bg-rose-50 cursor-pointer"
                      title="Xóa khỏi danh sách ca thi"
                    >
                      <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                      </svg>
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- ======================================================== -->
      <!-- MODAL: NHẬP DANH SÁCH LỚP TÍN CHỈ THEO MSSV             -->
      <!-- ======================================================== -->
      <div v-if="showImportModal" class="fixed inset-0 bg-black/60 backdrop-blur-xs flex items-center justify-center z-50 p-4">
        <div class="bg-white rounded-2xl max-w-xl w-full p-6 shadow-2xl border border-zinc-200 flex flex-col max-h-[90vh]">
          <div class="flex items-center justify-between pb-3 border-b border-zinc-100 mb-4">
            <div>
              <h3 class="text-base font-extrabold text-zinc-900">
                Nhập Danh Sách Lớp Tín Chỉ (MSSV Whitelist)
              </h3>
              <p class="text-xs text-zinc-500 mt-0.5">Dán văn bản hoặc tải file danh sách sinh viên được dự thi</p>
            </div>
            <button @click="showImportModal = false" class="text-zinc-400 hover:text-zinc-600 text-lg cursor-pointer">
              &times;
            </button>
          </div>

          <div class="space-y-4 overflow-y-auto flex-1 pr-1">
            <div class="flex items-center justify-between">
              <label class="block text-xs font-bold text-zinc-700 uppercase tracking-wider">
                Dán danh sách sinh viên:
              </label>
              <button 
                @click="loadSampleWhitelist"
                class="text-[11px] font-bold text-[var(--color-accent)] hover:text-[var(--color-accent)] bg-[var(--color-accent-soft)] px-2.5 py-1 rounded-lg border border-[var(--color-accent-border)] cursor-pointer"
              >
                + Nạp danh sách mẫu nhanh
              </button>
            </div>

            <p class="text-[11px] text-zinc-500 bg-zinc-50 p-2.5 rounded-xl border border-zinc-200 leading-relaxed">
              <strong>Cú pháp hỗ trợ:</strong> Mỗi sinh viên trên 1 dòng, định dạng:<br/>
              <code class="text-[var(--color-accent)] font-mono">Mã_SV, Họ và Tên, Lớp_Sinh_Hoạt</code><br/>
              (Hoặc phân cách bằng dấu phẩy, dấu chấm phẩy, hoặc phím Tab từ Excel).
            </p>

            <textarea
              v-model="importRawText"
              rows="8"
              class="w-full border border-zinc-200 p-3 rounded-xl text-xs font-mono focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors"
              placeholder="Ví dụ:
B21DCCN001, Nguyễn Thị Mai, D21CQCN01-B
B21DCCN002, Lê Hoàng Nam, D21CQCN01-B
sv01, Sinh Viên Thử Nghiệm 1, Lớp CNTT
vanmanh, Nguyễn Văn Mạnh, D21CQCN02"
            ></textarea>

            <div v-if="parsedImportPreview.length > 0" class="text-xs text-zinc-600 font-medium">
              Đã nhận diện: <strong class="text-emerald-600 font-bold">{{ parsedImportPreview.length }}</strong> sinh viên hợp lệ.
            </div>
          </div>

          <div class="pt-4 border-t border-zinc-100 mt-4 flex items-center justify-end gap-2.5">
            <button 
              @click="showImportModal = false" 
              class="px-4 py-2 bg-zinc-100 hover:bg-zinc-200 text-zinc-700 font-bold text-xs rounded-xl cursor-pointer"
            >
              Hủy
            </button>
            <button 
              @click="submitImportWhitelist" 
              :disabled="importSubmitting || parsedImportPreview.length === 0"
              class="px-5 py-2 bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] disabled:opacity-40 text-white font-bold text-xs rounded-xl shadow-xs cursor-pointer flex items-center gap-1.5"
            >
              <span v-if="importSubmitting" class="animate-spin w-3.5 h-3.5 border-2 border-white border-t-transparent rounded-full"></span>
              Lưu {{ parsedImportPreview.length }} Sinh Viên Vào Lớp
            </button>
          </div>
        </div>
      </div>

    </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import { Bar } from 'vue-chartjs'
import {
  Chart as ChartJS,
  Title,
  Tooltip,
  Legend,
  BarElement,
  CategoryScale,
  LinearScale
} from 'chart.js'

ChartJS.register(Title, Tooltip, Legend, BarElement, CategoryScale, LinearScale)

const route = useRoute()
const toast = useToast()

const activeTab = ref<'grades' | 'psychometrics' | 'whitelist'>('grades')
const loading = ref(true)
const refreshing = ref(false)

const examTitle = ref('')
const accessCode = ref('')
const maxScore = ref(10)
const requireWhitelist = ref(false)

// Tab 1: Grades & Leaderboard
const leaderboard = ref<any[]>([])
const classStats = ref<any>(null)
const resettingStudentId = ref<number | null>(null)

// Tab 2: Psychometrics & Item Analysis
const itemAnalysisSummary = ref<any>(null)
const itemAnalysisQuestions = ref<any[]>([])
const itemFilter = ref<'all' | 'attention' | 'good' | 'inverted'>('all')
const showLegend = ref(false)

const isQuestionStandard = (q: any) =>
  q.difficultyP >= 0.40 && q.difficultyP < 0.85 && q.discriminationD >= 0.20

const isQuestionAttention = (q: any) =>
  q.discriminationD < 0 || q.difficultyP >= 0.85 || q.difficultyP < 0.20 || q.discriminationD < 0.20

const itemStats = computed(() => {
  const list = itemAnalysisQuestions.value
  return {
    total: list.length,
    standard: list.filter(isQuestionStandard).length,
    attention: list.filter(isQuestionAttention).length,
    inverted: list.filter((q) => q.discriminationD < 0).length
  }
})

const filteredItemQuestions = computed(() => {
  const list = itemAnalysisQuestions.value
  if (itemFilter.value === 'inverted') return list.filter((q) => q.discriminationD < 0)
  if (itemFilter.value === 'attention') return list.filter(isQuestionAttention)
  if (itemFilter.value === 'good') return list.filter(isQuestionStandard)
  return list
})

const getOptionPercent = (q: any, opt: string) => {
  if (!q.totalAnswers || q.totalAnswers <= 0) return 0
  return Math.round(((q.distractorCounts?.[opt] || 0) / q.totalAnswers) * 100)
}

// Tab 3: Whitelist & Attendance
const whitelistStudents = ref<any[]>([])
const whitelistStats = ref<any>(null)
const showImportModal = ref(false)
const importRawText = ref('')
const importSubmitting = ref(false)

// Biểu đồ phân bố điểm theo thang chữ (A, B, C, D, F)
const chartData = computed(() => {
  const counts = [
    classStats.value?.countA ?? 0,
    classStats.value?.countB ?? 0,
    classStats.value?.countC ?? 0,
    classStats.value?.countD ?? 0,
    classStats.value?.countF ?? 0
  ]

  return {
    labels: [
      'A (8.5 - 10) Giỏi',
      'B (7.0 - 8.4) Khá',
      'C (5.5 - 6.9) TB',
      'D (4.0 - 5.4) Đạt',
      'F (< 4.0) Học lại'
    ],
    datasets: [
      {
        label: 'Số lượng sinh viên',
        backgroundColor: ['#10b981', '#3b82f6', '#f59e0b', '#f97316', '#ef4444'],
        borderRadius: 8,
        data: counts
      }
    ]
  }
})

const chartOptions = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: { 
    legend: { display: false },
    tooltip: {
      callbacks: {
        label: (context: any) => ` ${context.raw} sinh viên`
      }
    }
  },
  scales: { 
    y: { 
      beginAtZero: true, 
      ticks: { stepSize: 1, precision: 0 },
      grid: { color: '#f3f4f6' }
    },
    x: {
      grid: { display: false }
    }
  }
}

const formatDuration = (start: string, end: string) => {
  if (!start || !end) return '-'
  const diff = new Date(end).getTime() - new Date(start).getTime()
  const m = Math.floor(diff / 60000)
  const s = Math.floor((diff % 60000) / 1000)
  return `${m}p ${s}s`
}

// Xuất file Bảng Điểm CSV chuẩn Bộ GD&ĐT
const exportToExcel = () => {
  if (!leaderboard.value || leaderboard.value.length === 0) {
    return toast.warning('Chưa có dữ liệu điểm để xuất!')
  }

  const headers = [
    'Hạng',
    'Mã SV / MSSV',
    'Họ và tên thí sinh',
    'Điểm gốc',
    'Thang điểm gốc',
    'Điểm thang 10',
    'Điểm Chữ',
    'GPA Thang 4',
    'Xếp loại',
    'Kết quả',
    'Trạng thái',
    'Thời gian làm bài',
    'Thời điểm nộp bài'
  ]

  const rows = leaderboard.value.map((s, idx) => [
    s.isBanned ? '-' : idx + 1,
    `"${s.studentCode || s.studentUsername || ''}"`,
    `"${s.studentName}"`,
    s.totalScore,
    maxScore.value,
    s.score10,
    `"${s.letterGrade}"`,
    s.gpa4,
    `"${s.classification}"`,
    `"${s.passStatus}"`,
    `"${s.isBanned || s.status === 'Banned' ? 'Đình chỉ thi' : 'Đã nộp bài'}"`,
    `"${formatDuration(s.startTime, s.submitTime)}"`,
    `"${s.submitTime ? new Date(s.submitTime).toLocaleString('vi-VN') : '-'}"`
  ])

  const csvContent = '\uFEFF' + [headers.join(','), ...rows.map(r => r.join(','))].join('\n')
  const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' })
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.setAttribute('href', url)
  link.setAttribute('download', `BangDiem_TínChỉ_${examTitle.value || 'Exam'}_${Date.now()}.csv`)
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  URL.revokeObjectURL(url)
  toast.success('Đã xuất Bảng điểm Tín chỉ Đại học thành công!')
}

const resetStudentSession = async (student: any) => {
  if (!student?.studentId) return
  const name = student.studentName || student.studentCode || 'thí sinh này'
  if (!confirm(`CHO PHÉP THI LẠI: Đặt lại phiên làm bài của "${name}" sẽ xóa điểm số, câu trả lời và nhật ký vi phạm cũ để sinh viên làm bài lại từ đầu. Bạn chắc chắn muốn tiếp tục?`)) {
    return
  }

  resettingStudentId.value = student.studentId
  try {
    await api.post(`/ExamSession/reset/${route.params.id}?studentId=${student.studentId}`)
    toast.success(`Đã đặt lại phiên thi cho ${name}. Sinh viên có thể vào thi lại!`)
    await loadAllData()
  } catch (err: any) {
    const msg = err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
    toast.error('Không thể đặt lại phiên thi: ' + msg)
  } finally {
    resettingStudentId.value = null
  }
}

// Tải tất cả dữ liệu
const loadAllData = async () => {
  const examId = route.params.id
  try {
    // 1. Leaderboard & Grades
    const lbRes = await api.get(`/Exam/${examId}/leaderboard`)
    examTitle.value = lbRes.data.examTitle
    maxScore.value = lbRes.data.maxScore || 10
    leaderboard.value = lbRes.data.leaderboard || []
    classStats.value = lbRes.data.classStats || null

    // 2. Exam Meta
    const examRes = await api.get(`/Exam/${examId}`)
    accessCode.value = examRes.data.accessCode || ''
    requireWhitelist.value = examRes.data.requireWhitelist || false

    // 3. Item Analysis
    const iaRes = await api.get(`/Exam/${examId}/item-analysis`)
    itemAnalysisSummary.value = iaRes.data.classSummary || null
    itemAnalysisQuestions.value = iaRes.data.questions || []

    // 4. Whitelist
    const wlRes = await api.get(`/Exam/${examId}/whitelist`)
    whitelistStudents.value = wlRes.data.students || []
    whitelistStats.value = wlRes.data.stats || null
    if (wlRes.data.requireWhitelist !== undefined) {
      requireWhitelist.value = wlRes.data.requireWhitelist
    }
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể tải dữ liệu Khảo thí')
  }
}

const refreshData = async () => {
  refreshing.value = true
  await loadAllData()
  refreshing.value = false
  toast.info('Đã làm mới dữ liệu mới nhất!')
}

// Toggle Whitelist Mode
const toggleWhitelistMode = async () => {
  const examId = route.params.id
  try {
    const res = await api.post(`/Exam/${examId}/whitelist/toggle`)
    requireWhitelist.value = res.data.requireWhitelist
    toast.success(res.data.message)
  } catch (err: any) {
    toast.error('Không thể thay đổi chế độ bảo mật: ' + (err.response?.data?.message || err.message))
  }
}

// Parser cho danh sách Whitelist
const parsedImportPreview = computed(() => {
  if (!importRawText.value.trim()) return []
  const lines = importRawText.value.split('\n')
  const results: any[] = []

  for (const line of lines) {
    const trimmed = line.trim()
    if (!trimmed) continue

    // Tách bằng tab, dấu phẩy, hoặc chấm phẩy
    const parts = trimmed.split(/[\t,;]+/).map(p => p.trim()).filter(Boolean)
    if (parts.length >= 2) {
      results.push({
        studentCode: parts[0],
        fullName: parts[1],
        classRoom: parts[2] || '',
        notes: parts[3] || ''
      })
    } else if (parts.length === 1 && parts[0]) {
      // Trường hợp chỉ có MSSV hoặc Username
      results.push({
        studentCode: parts[0],
        fullName: parts[0],
        classRoom: '',
        notes: ''
      })
    }
  }
  return results
})

const openImportModal = () => {
  importRawText.value = ''
  showImportModal.value = true
}

const loadSampleWhitelist = () => {
  importRawText.value = `B21DCCN001, Nguyễn Thị Mai, D21CQCN01-B
B21DCCN002, Lê Hoàng Nam, D21CQCN01-B
B21DCCN003, Vũ Đức Anh, D21CQCN02
vanmanh, Nguyễn Văn Mạnh, D21CQCN01
student1, Thí Sinh Mẫu 1, Lớp CNTT
sv01, Sinh Viên Thử Nghiệm, Lớp KTPM`
}

const submitImportWhitelist = async () => {
  if (parsedImportPreview.value.length === 0) {
    return toast.warning('Chưa có thông tin sinh viên hợp lệ!')
  }

  importSubmitting.value = true
  const examId = route.params.id
  try {
    const res = await api.post(`/Exam/${examId}/whitelist/import`, {
      students: parsedImportPreview.value
    })
    toast.success(res.data.message)
    showImportModal.value = false
    await loadAllData()
  } catch (err: any) {
    toast.error('Lỗi khi nhập danh sách: ' + (err.response?.data?.message || err.message))
  } finally {
    importSubmitting.value = false
  }
}

const removeWhitelistStudent = async (studentId: number) => {
  if (!confirm('Bạn có chắc chắn muốn xóa sinh viên này khỏi danh sách lớp ca thi?')) return
  const examId = route.params.id
  try {
    await api.delete(`/Exam/${examId}/whitelist/${studentId}`)
    toast.success('Đã xóa sinh viên khỏi danh sách')
    await loadAllData()
  } catch (err: any) {
    toast.error('Lỗi khi xóa sinh viên')
  }
}

const clearWhitelistConfirm = async () => {
  if (!confirm('Bạn có chắc chắn muốn xóa toàn bộ danh sách lớp của ca thi này?')) return
  const examId = route.params.id
  try {
    await api.delete(`/Exam/${examId}/whitelist/clear`)
    toast.success('Đã xóa toàn bộ danh sách lớp')
    await loadAllData()
  } catch (err: any) {
    toast.error('Lỗi khi dọn dẹp danh sách')
  }
}

onMounted(async () => {
  loading.value = true
  await loadAllData()
  loading.value = false
})
</script>
