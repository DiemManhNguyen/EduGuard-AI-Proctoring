<template>
    <header class="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[var(--color-rule)]">
      <div class="min-w-0">
        <h1 class="text-2xl font-semibold tracking-tight text-[var(--color-ink)]">Kỳ thi của bạn</h1>
        <p class="text-sm text-[var(--color-muted)] mt-1">
          Xin chào <span class="font-medium text-[var(--color-ink)]">{{ auth.fullName || 'Thí sinh' }}</span>, hãy kiểm tra sẵn sàng camera, micro và đường truyền trước khi vào thi.
        </p>
      </div>
      <div class="flex flex-wrap items-center gap-2.5 sm:shrink-0">
        <button
          @click="fetchExams"
          type="button"
          :disabled="isFetching"
          class="dossier-btn-secondary inline-flex items-center justify-center gap-2 px-3.5 py-2 text-xs font-medium rounded-lg cursor-pointer active:translate-y-px disabled:opacity-50 disabled:cursor-not-allowed whitespace-nowrap"
        >
          <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" :class="{ 'motion-safe:animate-spin': isFetching }" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
          </svg>
          <span>Làm mới</span>
        </button>
      </div>
    </header>

    <div class="space-y-6 mt-6">
      <!-- Tham gia phòng thi bằng mã PIN (Warm Espresso Board) -->
      <section class="bg-[var(--color-board)] text-[var(--color-board-type)] p-4 sm:p-6 rounded-xl border border-[var(--color-graphite-border)]">
        <div class="max-w-2xl">
          <div class="flex items-center gap-2 text-[var(--color-accent-border)] text-xs font-medium mb-1.5">
            <svg aria-hidden="true" class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.9" d="M15 7a2 2 0 012 2m4 0a6 6 0 01-7.743 5.743L11 17H9v2H7v2H4a1 1 0 01-1-1v-2.586a1 1 0 01.293-.707l5.964-5.964A6 6 0 1121 9z" />
            </svg>
            <span>Vào phòng thi nhanh theo mã PIN</span>
          </div>
          <h2 class="text-xl font-semibold text-[var(--color-board-type)] mb-1.5">Nhập mã phòng thi</h2>
          <p class="text-[var(--color-graphite-muted)] text-xs mb-4">
            Nhập mã phòng 6 chữ số do Giám thị cung cấp để vào thẳng ca thi tương ứng.
          </p>

          <form @submit.prevent="joinExam" class="flex flex-col sm:flex-row gap-3">
            <input
              v-model="accessCode"
              type="text"
              maxlength="10"
              aria-label="Mã phòng thi"
              placeholder="Ví dụ: 955128"
              class="flex-1 min-w-0 bg-[var(--color-graphite-2)] text-[var(--color-board-type)] placeholder:text-[var(--color-graphite-muted)] border border-[var(--color-graphite-border)] px-4 py-2.5 rounded-lg focus:outline-none focus:border-[var(--color-accent)] num text-base font-semibold"
            >
            <button
              type="submit"
              :disabled="isJoining || !accessCode.trim()"
              class="bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] text-[var(--color-accent-ink)] font-medium px-5 py-2.5 rounded-lg transition-colors duration-150 flex items-center justify-center gap-2 text-sm cursor-pointer active:translate-y-px disabled:opacity-50 disabled:cursor-not-allowed whitespace-nowrap"
            >
              <svg aria-hidden="true" v-if="isJoining" class="motion-safe:animate-spin w-4 h-4" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
              </svg>
              <span>{{ isJoining ? 'Đang kiểm tra…' : 'Vào phòng thi' }}</span>
            </button>
          </form>
        </div>
      </section>

      <!-- Lớp học phần của tôi & Tham gia bằng mã lớp -->
      <section class="dossier-sheet rounded-xl p-4 sm:p-5 space-y-4">
        <div class="flex flex-col md:flex-row md:items-center justify-between gap-3">
          <div class="min-w-0">
            <h2 class="text-base font-semibold text-[var(--color-ink)]">
              Lớp học phần của tôi (<span class="num">{{ myClasses.length }}</span>)
            </h2>
            <p class="text-xs text-[var(--color-muted)] mt-0.5">
              Các đề thi được giảng viên giao cho lớp học phần sẽ tự động hiển thị ở danh sách bên dưới.
            </p>
          </div>

          <form @submit.prevent="joinClassByCode" class="flex flex-col sm:flex-row items-stretch sm:items-center gap-2 w-full md:w-auto md:shrink-0">
            <input
              v-model="joinClassCode"
              type="text"
              maxlength="20"
              aria-label="Mã lớp học phần"
              placeholder="Nhập mã lớp (VD: A9B2K7)"
              class="w-full sm:w-48 min-w-0 px-3 py-1.5 rounded-lg text-xs font-mono bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)] uppercase"
            >
            <button
              type="submit"
              :disabled="isJoiningClass || !joinClassCode.trim()"
              class="dossier-btn-secondary px-3 py-1.5 rounded-lg text-xs font-medium cursor-pointer disabled:opacity-50 whitespace-nowrap"
            >
              {{ isJoiningClass ? 'Đang tham gia...' : 'Tham gia lớp' }}
            </button>
          </form>
        </div>

        <div v-if="myClasses.length > 0" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
          <div
            v-for="cls in myClasses"
            :key="cls.id"
            class="p-3.5 rounded-lg bg-[var(--color-paper)] border border-[var(--color-rule)] space-y-1 min-w-0"
          >
            <div class="flex items-center justify-between gap-2">
              <span class="text-[11px] font-mono font-semibold px-2 py-0.5 rounded bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] truncate">
                {{ cls.code }}
              </span>
              <span class="text-[11px] text-[var(--color-muted)] num shrink-0">{{ cls.examsCount }} đề thi</span>
            </div>
            <p class="text-xs font-semibold text-[var(--color-ink)] line-clamp-1 pt-0.5">{{ cls.name }}</p>
            <p class="text-[11px] text-[var(--color-muted)] truncate">
              GV: {{ cls.teacherName || 'Giảng viên phụ trách' }}
            </p>
          </div>
        </div>

        <div v-else class="rounded-lg border border-dashed border-[var(--color-rule-2)] bg-[var(--color-paper)] px-4 py-5 text-center">
          <p class="text-xs font-medium text-[var(--color-ink-2)]">Bạn chưa tham gia lớp học phần nào</p>
          <p class="text-[11px] text-[var(--color-muted)] mt-1">
            Nhập mã lớp do giảng viên cung cấp ở trên để tự động nhận các đề thi của lớp.
          </p>
        </div>
      </section>

      <!-- Search & Coral Groove Filter Tabs -->
      <div class="flex flex-col md:flex-row items-stretch md:items-center justify-between gap-3">
        <div class="dossier-groove p-1 rounded-lg flex items-center gap-1 overflow-x-auto" role="tablist" aria-label="Bộ lọc trạng thái bài thi">
          <button
            @click="activeFilter = 'all'"
            type="button"
            role="tab"
            :aria-selected="activeFilter === 'all'"
            class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 whitespace-nowrap shrink-0 cursor-pointer"
            :class="activeFilter === 'all' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
          >
            Tất cả (<span class="num">{{ exams.length }}</span>)
          </button>
          <button
            @click="activeFilter = 'pending'"
            type="button"
            role="tab"
            :aria-selected="activeFilter === 'pending'"
            class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 whitespace-nowrap shrink-0 cursor-pointer"
            :class="activeFilter === 'pending' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
          >
            Chưa hoàn thành (<span class="num">{{ pendingCount }}</span>)
          </button>
          <button
            @click="activeFilter = 'submitted'"
            type="button"
            role="tab"
            :aria-selected="activeFilter === 'submitted'"
            class="px-3 py-1.5 rounded-md text-xs font-medium transition-colors duration-150 whitespace-nowrap shrink-0 cursor-pointer"
            :class="activeFilter === 'submitted' ? 'bg-[var(--color-paper-card)] text-[var(--color-ink)] font-semibold border border-[var(--color-rule)]' : 'text-[var(--color-muted)] hover:text-[var(--color-ink)]'"
          >
            Đã nộp bài (<span class="num">{{ submittedCount }}</span>)
          </button>
        </div>

        <div class="relative w-full md:w-72">
          <svg aria-hidden="true" class="w-4 h-4 absolute left-3 top-1/2 -translate-y-1/2 text-[var(--color-muted)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
          </svg>
          <input
            v-model="searchQuery"
            type="text"
            aria-label="Tìm theo tên hoặc mã phòng"
            placeholder="Tìm theo tên hoặc mã phòng…"
            class="w-full pl-9 pr-3 py-2 bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] rounded-lg text-xs text-[var(--color-ink)] placeholder:text-[var(--color-muted)] focus:outline-none focus:border-[var(--color-focus)] transition-colors duration-150"
          >
        </div>
      </div>

      <!-- Empty State -->
      <div v-if="filteredExams.length === 0" class="flex flex-col items-center justify-center py-14 sm:py-16 dossier-sheet rounded-xl text-center px-4">
        <div class="w-12 h-12 bg-[var(--color-paper-2)] border border-[var(--color-rule)] rounded-xl flex items-center justify-center text-[var(--color-muted)] mb-3">
          <svg aria-hidden="true" class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
        </div>
        <p class="text-[var(--color-ink)] font-semibold text-sm">
          {{ exams.length === 0 ? 'Chưa có kỳ thi nào' : 'Không tìm thấy bài thi phù hợp' }}
        </p>
        <p class="text-[var(--color-muted)] text-xs mt-1 max-w-sm">
          {{ exams.length === 0 ? 'Bạn chưa tham gia phòng thi nào. Hãy nhập mã phòng do Giám thị cung cấp vào ô phía trên.' : 'Không có bài thi nào khớp với bộ lọc hoặc từ khóa tìm kiếm.' }}
        </p>
      </div>

      <!-- Exams Grid -->
      <div v-else class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
        <article
          v-for="exam in filteredExams"
          :key="exam.id"
          class="dossier-sheet rounded-xl p-4 sm:p-5 transition-colors duration-150 flex flex-col justify-between hover:border-[var(--color-rule-2)] min-w-0"
        >
          <div>
            <!-- Header Card: PIN, Class Badge & Status Badge -->
            <div class="flex flex-wrap items-start justify-between gap-2 mb-3">
              <div class="flex flex-wrap items-center gap-1.5 min-w-0">
                <span class="inline-flex items-center gap-1.5 text-xs bg-[var(--color-paper-2)] border border-[var(--color-rule)] text-[var(--color-ink-2)] px-2.5 py-1 rounded-md">
                  <span>Mã phòng</span>
                  <span class="num font-semibold text-[var(--color-ink)]">{{ exam.accessCode }}</span>
                </span>
                <span
                  v-if="exam.courseClassCode"
                  class="text-[11px] font-medium px-2 py-1 rounded-md bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]"
                  :title="exam.courseClassName"
                >
                  Lớp {{ exam.courseClassCode }}
                </span>
              </div>

              <span
                class="border text-xs px-2.5 py-0.5 rounded-md font-medium shrink-0 max-w-full"
                :class="getExamScheduleStatus(exam).pillClass"
              >
                {{ getExamScheduleStatus(exam).label }}
              </span>
            </div>

            <!-- Title & Description -->
            <h3 class="text-base font-semibold text-[var(--color-ink)] mb-1.5 line-clamp-1">{{ exam.title }}</h3>
            <p class="text-[var(--color-muted)] text-xs mb-3.5 leading-relaxed line-clamp-2">
              {{ exam.description || 'Không có mô tả chi tiết cho kỳ thi này.' }}
            </p>

            <!-- Schedule Window Strip -->
            <div class="mb-3.5 p-3 rounded-lg bg-[var(--color-paper)] border border-[var(--color-rule)] space-y-1.5 text-xs text-[var(--color-ink-2)]">
              <div class="flex items-center justify-between gap-2">
                <span class="text-[var(--color-muted)] shrink-0">Mở ca thi</span>
                <span class="num font-medium text-[var(--color-ink)] text-right">{{ formatDateTime(exam.startTime) }}</span>
              </div>
              <div class="flex items-center justify-between gap-2">
                <span class="text-[var(--color-muted)] shrink-0">Đóng ca thi</span>
                <span class="num font-medium text-[var(--color-ink)] text-right">{{ formatDateTime(exam.endTime) }}</span>
              </div>
              <div class="flex items-center justify-between gap-2 pt-1.5 border-t border-[var(--color-rule)]">
                <span class="text-[var(--color-warn)] font-medium shrink-0">Vào trễ tối đa</span>
                <span class="font-medium text-[var(--color-ink)] text-right">
                  {{ exam.lateToleranceMinutes > 0 ? `${exam.lateToleranceMinutes} phút` : 'Không giới hạn' }}
                </span>
              </div>
            </div>

            <!-- Metrics -->
            <div class="flex flex-wrap items-center gap-3 text-xs text-[var(--color-muted)] mb-4 pb-3 border-b border-[var(--color-rule)]">
              <span class="inline-flex items-center gap-1.5">
                <svg aria-hidden="true" class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                <span><span class="num font-medium text-[var(--color-ink)]">{{ exam.durationMinutes }}</span> phút</span>
              </span>
              <span class="h-3.5 w-px bg-[var(--color-rule-2)]" aria-hidden="true"></span>
              <span class="inline-flex items-center gap-1.5">
                <svg aria-hidden="true" class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 16H6a2 2 0 01-2-2V6a2 2 0 012-2h8a2 2 0 012 2v2m-6 12h8a2 2 0 002-2v-8a2 2 0 00-2-2h-8a2 2 0 00-2 2v8a2 2 0 002 2z" />
                </svg>
                <span><span class="num font-medium text-[var(--color-ink)]">{{ exam.questions?.length || 0 }}</span> câu hỏi</span>
              </span>
            </div>
          </div>

          <!-- Actions -->
          <div class="space-y-2">
            <!-- 1. ĐÃ NỘP BÀI -->
            <div v-if="exam.session?.status === 'Submitted'" class="flex items-center gap-2">
              <router-link
                :to="'/exam-result/' + exam.session.id"
                class="dossier-btn-primary flex-1 text-center font-medium text-xs py-2 px-3 rounded-lg cursor-pointer inline-flex items-center justify-center gap-1.5 whitespace-nowrap"
              >
                <svg aria-hidden="true" class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
                <span>Xem kết quả bài thi</span>
              </router-link>
            </div>

            <!-- 2. ĐANG LÀM DỞ -->
            <router-link
              v-else-if="exam.session?.status === 'InProgress'"
              :to="'/exam/' + exam.id"
              class="block w-full text-center bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] text-[var(--color-accent-ink)] font-medium text-xs py-2.5 px-3 rounded-lg transition-colors duration-150 cursor-pointer whitespace-nowrap"
            >
              Tiếp tục làm bài
            </router-link>

            <!-- 3. CHƯA ĐẾN GIỜ MỞ CA THI -->
            <div
              v-else-if="getExamScheduleStatus(exam).code === 'upcoming'"
              class="w-full text-center bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] text-[var(--color-accent)] font-medium text-xs py-2.5 px-3 rounded-lg cursor-not-allowed flex items-center justify-center gap-1.5"
            >
              <svg aria-hidden="true" class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span>Chưa đến giờ mở ca thi</span>
            </div>

            <!-- 4. QUÁ HẠN VÀO MUỘN -->
            <div
              v-else-if="getExamScheduleStatus(exam).code === 'too_late'"
              class="w-full text-center bg-[var(--color-bad-soft)] border border-[var(--color-bad-border)] text-[var(--color-bad)] font-medium text-xs py-2.5 px-3 rounded-lg cursor-not-allowed flex items-center justify-center gap-1.5"
              title="Đã quá thời gian cho phép vào thi"
            >
              <svg aria-hidden="true" class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
              </svg>
              <span>Khóa phòng (quá giờ quy định)</span>
            </div>

            <!-- 5. CA THI ĐÃ KẾT THÚC -->
            <div
              v-else-if="getExamScheduleStatus(exam).code === 'ended'"
              class="w-full text-center bg-[var(--color-paper-2)] border border-[var(--color-rule)] text-[var(--color-muted)] font-medium text-xs py-2.5 px-3 rounded-lg cursor-not-allowed"
            >
              Ca thi đã kết thúc
            </div>

            <!-- 6. ĐANG MỞ HỢP LỆ -->
            <router-link
              v-else
              :to="'/exam/' + exam.id"
              class="dossier-btn-primary block w-full text-center font-medium text-xs py-2.5 px-3 rounded-lg cursor-pointer whitespace-nowrap"
            >
              Bắt đầu làm bài
            </router-link>

            <!-- Rời phòng thi (Chỉ cho phép khi chưa phát sinh phiên làm bài và không gán cứng qua lớp) -->
            <button
              v-if="!exam.session && !exam.assignedViaClass"
              @click="leaveExam(exam)"
              type="button"
              class="w-full text-center text-[var(--color-muted)] hover:text-[var(--color-bad)] font-medium text-xs py-1 transition-colors duration-150 cursor-pointer"
            >
              Rời phòng thi
            </button>
          </div>
        </article>
      </div>
    </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import api from '../api/axios'
import { useToast } from 'vue-toastification'

const router = useRouter()
const auth = useAuthStore()
const toast = useToast()

const exams = ref<any[]>([])
const myClasses = ref<any[]>([])
const joinClassCode = ref('')
const isJoiningClass = ref(false)
const accessCode = ref('')
const searchQuery = ref('')
const activeFilter = ref<'all' | 'pending' | 'submitted'>('all')

const isFetching = ref(false)
const isJoining = ref(false)

const parseApiDate = (dateStr: string | null | undefined): Date => {
  if (!dateStr) return new Date()
  if (typeof dateStr === 'string' && !dateStr.endsWith('Z') && !/[+-]\d{2}:\d{2}$/.test(dateStr)) {
    return new Date(dateStr + 'Z')
  }
  return new Date(dateStr)
}

const formatDateTime = (dateStr: string) => {
  if (!dateStr) return ''
  const d = parseApiDate(dateStr)
  return d.toLocaleString('vi-VN', {
    hour: '2-digit',
    minute: '2-digit',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric'
  })
}

const getExamScheduleStatus = (exam: any) => {
  if (exam.session?.status === 'Submitted') {
    return { code: 'submitted', label: `Đã nộp (${exam.session.totalScore} điểm)`, pillClass: 'bg-[var(--color-ok-soft)] border-[var(--color-ok-border)] text-[var(--color-ok)]' }
  }
  if (exam.session?.status === 'InProgress') {
    return { code: 'in_progress', label: 'Đang làm dở', pillClass: 'bg-[var(--color-warn-soft)] border-[var(--color-warn-border)] text-[var(--color-warn)]' }
  }

  const now = new Date()
  const start = parseApiDate(exam.startTime)
  const end = parseApiDate(exam.endTime)
  const lateTolerance = exam.lateToleranceMinutes !== undefined ? Number(exam.lateToleranceMinutes) : 0

  if (now < start) {
    return { code: 'upcoming', label: `Sắp mở (${formatDateTime(exam.startTime)})`, pillClass: 'bg-[var(--color-accent-soft)] border-[var(--color-accent-border)] text-[var(--color-accent)]' }
  }
  if (now > end) {
    return { code: 'ended', label: 'Đã kết thúc', pillClass: 'bg-[var(--color-paper-2)] border-[var(--color-rule)] text-[var(--color-muted)]' }
  }

  if (lateTolerance > 0) {
    const lateLimit = new Date(start.getTime() + lateTolerance * 60 * 1000)
    if (now > lateLimit) {
      return { code: 'too_late', label: 'Quá giờ vào phòng', pillClass: 'bg-[var(--color-bad-soft)] border-[var(--color-bad-border)] text-[var(--color-bad)]' }
    }
  }

  return { code: 'open', label: 'Đang mở ca thi', pillClass: 'bg-[var(--color-ok-soft)] border-[var(--color-ok-border)] text-[var(--color-ok)]' }
}

const fetchExams = async () => {
  isFetching.value = true
  try {
    const [examsRes, classesRes] = await Promise.all([
      api.get('/Exam'),
      api.get('/CourseClass').catch(() => ({ data: [] }))
    ])
    exams.value = examsRes.data
    myClasses.value = classesRes.data || []
  } catch {
    toast.error('Lỗi tải danh sách kỳ thi')
  } finally {
    isFetching.value = false
  }
}

const joinClassByCode = async () => {
  const code = joinClassCode.value.trim()
  if (!code) return
  isJoiningClass.value = true
  try {
    const res = await api.post('/CourseClass/join', { joinCode: code })
    joinClassCode.value = ''
    toast.success(res.data?.message || 'Đã tham gia lớp học phần!')
    await fetchExams()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Mã lớp học phần không chính xác hoặc đã lưu trữ.')
  } finally {
    isJoiningClass.value = false
  }
}

const joinExam = async () => {
  const code = accessCode.value.trim()
  if (!code) return toast.warning('Vui lòng nhập mã phòng thi!')

  isJoining.value = true
  try {
    const res = await api.post('/Exam/join', { accessCode: code })
    accessCode.value = ''

    if (res.data.status === 'Submitted') {
      toast.info(`Bạn đã nộp bài đề "${res.data.examTitle}". Đang mở kết quả…`)
      return router.push(`/exam-result/${res.data.sessionId}`)
    }

    toast.success(`Đã vào phòng thi "${res.data.examTitle}". Chuẩn bị làm bài!`)
    router.push(`/exam/${res.data.examId}`)
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Mã phòng thi không chính xác hoặc không tồn tại!')
  } finally {
    isJoining.value = false
  }
}

const leaveExam = async (exam: any) => {
  if (!confirm(`Bạn có chắc muốn rời khỏi phòng thi "${exam.title}"?`)) {
    return
  }

  try {
    await api.delete(`/Exam/enrollment/${exam.id}`)
    toast.success(`Đã rời khỏi phòng "${exam.title}"`)
    fetchExams()
  } catch (err: any) {
    toast.error('Không thể rời phòng: ' + (err.response?.data?.message || err.message))
  }
}

const pendingCount = computed(() => {
  return exams.value.filter(e => !e.session || e.session.status !== 'Submitted').length
})

const submittedCount = computed(() => {
  return exams.value.filter(e => e.session?.status === 'Submitted').length
})

const filteredExams = computed(() => {
  return exams.value.filter(e => {
    if (activeFilter.value === 'pending') {
      if (e.session?.status === 'Submitted') return false
    } else if (activeFilter.value === 'submitted') {
      if (e.session?.status !== 'Submitted') return false
    }

    if (searchQuery.value.trim()) {
      const q = searchQuery.value.trim().toLowerCase()
      const titleMatch = e.title?.toLowerCase().includes(q)
      const pinMatch = e.accessCode?.toLowerCase().includes(q)
      if (!titleMatch && !pinMatch) return false
    }

    return true
  })
})

onMounted(() => {
  fetchExams()
})
</script>
