<template>
  <MainLayout>
    <header class="flex flex-col md:flex-row md:items-end justify-between gap-4 pb-6 border-b border-zinc-200">
      <div>
        <p class="text-xs font-bold tracking-widest text-zinc-500 uppercase mb-1">Cổng Thí Sinh</p>
        <h1 class="text-2xl md:text-3xl font-extrabold tracking-tight text-zinc-900">Kỳ thi của bạn</h1>
        <p class="text-sm text-zinc-600 font-medium mt-1">
          Xin chào, <span class="font-bold text-zinc-900">{{ auth.fullName || 'Thí sinh' }}</span> • Hãy chuẩn bị sẵn sàng camera, micro và đường truyền trước khi vào thi.
        </p>
      </div>
      <div class="flex items-center gap-3">
        <button 
          @click="fetchExams" 
          :disabled="isFetching"
          class="inline-flex items-center justify-center gap-2 px-4 py-2 text-xs font-bold text-zinc-700 bg-white border border-zinc-300 rounded-xl hover:bg-zinc-50 transition-colors shadow-xs cursor-pointer disabled:opacity-50"
        >
          <svg class="w-4 h-4" :class="{ 'animate-spin': isFetching }" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
          </svg>
          Làm mới
        </button>
      </div>
    </header>

    <div class="space-y-6 mt-6">
      <!-- Tham gia phòng thi bằng mã PIN (Mỗi mã tương ứng 1 đề) -->
      <div class="bg-gradient-to-r from-zinc-900 to-zinc-800 text-white p-6 rounded-2xl shadow-md border border-zinc-700">
        <div class="max-w-2xl">
          <div class="flex items-center gap-2 text-blue-400 text-xs font-bold uppercase tracking-wider mb-1">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 7a2 2 0 012 2m4 0a6 6 0 01-7.743 5.743L11 17H9v2H7v2H4a1 1 0 01-1-1v-2.586a1 1 0 01.293-.707l5.964-5.964A6 6 0 1121 9z" />
            </svg>
            Vào phòng thi nhanh (Mỗi mã PIN là 1 đề thi)
          </div>
          <h2 class="text-xl font-bold mb-2">Nhập mã PIN phòng thi</h2>
          <p class="text-zinc-300 text-xs mb-4">
            Nhập mã PIN 6 chữ số do Giám thị cung cấp để vào thẳng phòng thi tương ứng.
          </p>

          <form @submit.prevent="joinExam" class="flex flex-col sm:flex-row gap-3">
            <input 
              v-model="accessCode" 
              type="text" 
              maxlength="10"
              placeholder="Nhập mã PIN 6 số (Ví dụ: 955128)..." 
              class="flex-1 bg-zinc-800/90 text-white placeholder-zinc-400 border border-zinc-600 px-4 py-3 rounded-xl focus:outline-none focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 font-mono text-base tracking-widest font-bold uppercase"
            >
            <button 
              type="submit" 
              :disabled="isJoining || !accessCode.trim()"
              class="bg-blue-600 hover:bg-blue-500 disabled:opacity-50 text-white font-bold px-6 py-3 rounded-xl transition-colors shadow-sm flex items-center justify-center gap-2 text-sm cursor-pointer whitespace-nowrap"
            >
              <svg v-if="isJoining" class="animate-spin w-4 h-4" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
              </svg>
              <span>{{ isJoining ? 'Đang kiểm tra...' : 'Vào làm bài ngay' }}</span>
              <svg v-if="!isJoining" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M14 5l7 7m0 0l-7 7m7-7H3" />
              </svg>
            </button>
          </form>
        </div>
      </div>

      <!-- Search & Filters -->
      <div class="flex flex-col md:flex-row items-stretch md:items-center justify-between gap-3">
        <!-- Tabs -->
        <div class="flex items-center gap-1.5 p-1 bg-zinc-100 rounded-xl border border-zinc-200 overflow-x-auto">
          <button 
            @click="activeFilter = 'all'"
            class="px-3.5 py-1.5 rounded-lg text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="activeFilter === 'all' ? 'bg-white text-zinc-900 shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Tất cả ({{ exams.length }})
          </button>
          <button 
            @click="activeFilter = 'pending'"
            class="px-3.5 py-1.5 rounded-lg text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="activeFilter === 'pending' ? 'bg-white text-blue-700 shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Chưa hoàn thành ({{ pendingCount }})
          </button>
          <button 
            @click="activeFilter = 'submitted'"
            class="px-3.5 py-1.5 rounded-lg text-xs font-bold transition-all whitespace-nowrap cursor-pointer"
            :class="activeFilter === 'submitted' ? 'bg-white text-emerald-700 shadow-xs' : 'text-zinc-600 hover:text-zinc-900'"
          >
            Đã nộp bài ({{ submittedCount }})
          </button>
        </div>

        <!-- Search -->
        <div class="relative w-full md:w-72">
          <svg class="w-4 h-4 absolute left-3 top-3 text-zinc-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
          </svg>
          <input 
            v-model="searchQuery" 
            type="text" 
            placeholder="Tìm theo tên hoặc mã PIN..." 
            class="w-full pl-9 pr-3 py-2 bg-white border border-zinc-200 rounded-xl text-xs font-medium focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900"
          >
        </div>
      </div>

      <!-- Empty State -->
      <div v-if="filteredExams.length === 0" class="flex flex-col items-center justify-center py-16 bg-white border border-zinc-200 rounded-2xl shadow-sm text-center px-4">
        <div class="w-14 h-14 bg-zinc-100 rounded-full flex items-center justify-center text-zinc-400 mb-3">
          <svg class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
        </div>
        <p class="text-zinc-800 font-bold text-sm">Không tìm thấy bài thi phù hợp</p>
        <p class="text-zinc-500 text-xs mt-1 max-w-sm">
          {{ exams.length === 0 ? 'Bạn chưa tham gia phòng thi nào. Hãy xin Giám thị mã PIN và nhập vào ô phía trên.' : 'Không có bài thi nào khớp với bộ lọc hoặc từ khóa tìm kiếm.' }}
        </p>
      </div>

      <!-- Exams Grid -->
      <div v-else class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
        <div 
          v-for="exam in filteredExams" 
          :key="exam.id" 
          class="bg-white border rounded-2xl p-5 transition-all flex flex-col justify-between shadow-xs hover:shadow-md"
          :class="exam.session?.status === 'Submitted' ? 'border-zinc-200 bg-zinc-50/40' : 'border-zinc-200 hover:border-zinc-300'"
        >
          <div>
            <!-- Header Card: PIN & Status Badge -->
            <div class="flex items-start justify-between gap-3 mb-3">
              <span class="inline-flex items-center gap-1 font-mono font-bold text-xs bg-zinc-100 border border-zinc-200 text-zinc-700 px-2.5 py-1 rounded-md">
                <svg class="w-3.5 h-3.5 text-zinc-500" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 7a2 2 0 012 2m4 0a6 6 0 01-7.743 5.743L11 17H9v2H7v2H4a1 1 0 01-1-1v-2.586a1 1 0 01.293-.707l5.964-5.964A6 6 0 1121 9z" />
                </svg>
                PIN: {{ exam.accessCode }}
              </span>

              <!-- Status Pill -->
              <span 
                class="border text-xs px-2.5 py-1 rounded-full flex items-center gap-1 font-bold"
                :class="getExamScheduleStatus(exam).pillClass"
              >
                {{ getExamScheduleStatus(exam).label }}
              </span>
            </div>

            <!-- Title & Description -->
            <h3 class="text-base font-bold text-zinc-900 mb-1.5 line-clamp-1">{{ exam.title }}</h3>
            <p class="text-zinc-600 text-xs mb-3 leading-relaxed line-clamp-2">
              {{ exam.description || 'Không có mô tả chi tiết cho kỳ thi này.' }}
            </p>

            <!-- Schedule Window Strip (Chuẩn Đại học) -->
            <div class="mb-3.5 p-2.5 rounded-xl bg-zinc-50 border border-zinc-200/80 space-y-1 text-[11px] text-zinc-600 font-sans">
              <div class="flex items-center justify-between">
                <span class="font-semibold text-zinc-500">Mở ca thi:</span>
                <span class="font-bold text-zinc-800">{{ formatDateTime(exam.startTime) }}</span>
              </div>
              <div class="flex items-center justify-between">
                <span class="font-semibold text-zinc-500">Đóng ca thi:</span>
                <span class="font-bold text-zinc-800">{{ formatDateTime(exam.endTime) }}</span>
              </div>
              <div class="flex items-center justify-between pt-1 border-t border-zinc-200/60">
                <span class="font-semibold text-amber-700">Vào trễ tối đa:</span>
                <span class="font-bold text-amber-800">
                  {{ exam.lateToleranceMinutes > 0 ? `${exam.lateToleranceMinutes} phút` : 'Không giới hạn (Tự do)' }}
                </span>
              </div>
            </div>

            <!-- Metrics -->
            <div class="flex items-center gap-4 text-xs font-semibold text-zinc-600 mb-4 pb-3 border-b border-zinc-100">
              <span class="flex items-center gap-1.5">
                <svg class="w-4 h-4 text-zinc-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                {{ exam.durationMinutes }} phút
              </span>
              <span class="flex items-center gap-1.5">
                <svg class="w-4 h-4 text-zinc-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 16H6a2 2 0 01-2-2V6a2 2 0 012-2h8a2 2 0 012 2v2m-6 12h8a2 2 0 002-2v-8a2 2 0 00-2-2h-8a2 2 0 00-2 2v8a2 2 0 002 2z" />
                </svg>
                {{ exam.questions?.length || 0 }} câu hỏi
              </span>
            </div>
          </div>

          <!-- Actions -->
          <div class="space-y-2">
            <!-- 1. ĐÃ NỘP BÀI: Nút Xem Kết Quả & Thi Lại (Thử nghiệm) -->
            <div v-if="exam.session?.status === 'Submitted'" class="flex items-center gap-2">
              <router-link 
                :to="'/exam-result/' + exam.session.id" 
                class="flex-1 text-center bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs py-2.5 rounded-xl transition-colors shadow-xs cursor-pointer flex items-center justify-center gap-1.5"
              >
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
                Xem kết quả bài thi
              </router-link>
              <button 
                @click="resetAndRetake(exam)"
                title="Đặt lại bài thi để thi lại thử nghiệm"
                class="px-3 py-2.5 bg-white hover:bg-zinc-100 text-zinc-700 border border-zinc-300 rounded-xl font-bold text-xs transition-colors cursor-pointer"
              >
                Thi lại
              </button>
            </div>

            <!-- 2. ĐANG LÀM DỞ: Tiếp tục làm bài -->
            <router-link 
              v-else-if="exam.session?.status === 'InProgress'"
              :to="'/exam/' + exam.id" 
              class="block w-full text-center bg-amber-600 hover:bg-amber-500 text-white font-bold text-xs py-2.5 rounded-xl transition-colors shadow-xs cursor-pointer"
            >
              Tiếp tục làm bài &rarr;
            </router-link>

            <!-- 3. CHƯA ĐẾN GIỜ MỞ CA THI -->
            <div 
              v-else-if="getExamScheduleStatus(exam).code === 'upcoming'"
              class="w-full text-center bg-indigo-50 border border-indigo-200 text-indigo-700 font-bold text-xs py-2.5 rounded-xl cursor-not-allowed flex items-center justify-center gap-1.5"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span>Chưa đến giờ mở ca thi</span>
            </div>

            <!-- 4. ĐÃ QUÁ HẠN VÀO MUỘN (LATE ENTRY BLOCKED) -->
            <div 
              v-else-if="getExamScheduleStatus(exam).code === 'too_late'"
              class="w-full text-center bg-rose-50 border border-rose-200 text-rose-700 font-bold text-xs py-2.5 rounded-xl cursor-not-allowed flex items-center justify-center gap-1.5"
              title="Đã quá thời gian cho phép vào thi (15 phút sau giờ mở ca)"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
              </svg>
              <span>Khóa phòng (Vào trễ quá quy định)</span>
            </div>

            <!-- 5. CA THI ĐÃ KẾT THÚC -->
            <div 
              v-else-if="getExamScheduleStatus(exam).code === 'ended'"
              class="w-full text-center bg-zinc-100 border border-zinc-200 text-zinc-500 font-bold text-xs py-2.5 rounded-xl cursor-not-allowed"
            >
              Ca thi đã kết thúc
            </div>

            <!-- 6. ĐANG MỞ HỢP LỆ: Bắt đầu làm bài -->
            <router-link 
              v-else
              :to="'/exam/' + exam.id" 
              class="block w-full text-center bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs py-2.5 rounded-xl transition-colors shadow-xs cursor-pointer"
            >
              Bắt đầu làm bài &rarr;
            </router-link>

            <!-- Rời phòng thi (nếu cần dọn dẹp) -->
            <button 
              @click="leaveExam(exam)"
              class="w-full text-center text-zinc-600 hover:text-red-500 font-semibold text-xs py-1 transition-colors cursor-pointer"
            >
              Rời phòng thi
            </button>
          </div>
        </div>
      </div>
    </div>
  </MainLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import api from '../api/axios'
import { useToast } from 'vue-toastification'
import MainLayout from '../components/MainLayout.vue'

const router = useRouter()
const auth = useAuthStore()
const toast = useToast()

const exams = ref<any[]>([])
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
    return { code: 'submitted', label: `Đã nộp (${exam.session.totalScore} điểm)`, pillClass: 'bg-emerald-50 border-emerald-200 text-emerald-700' }
  }
  if (exam.session?.status === 'InProgress') {
    return { code: 'in_progress', label: 'Đang làm dở', pillClass: 'bg-amber-50 border-amber-200 text-amber-700 animate-pulse' }
  }

  const now = new Date()
  const start = parseApiDate(exam.startTime)
  const end = parseApiDate(exam.endTime)
  const lateTolerance = exam.lateToleranceMinutes !== undefined ? Number(exam.lateToleranceMinutes) : 0

  if (now < start) {
    return { code: 'upcoming', label: `Sắp mở (${formatDateTime(exam.startTime)})`, pillClass: 'bg-indigo-50 border-indigo-200 text-indigo-700 font-bold' }
  }
  if (now > end) {
    return { code: 'ended', label: 'Đã kết thúc', pillClass: 'bg-zinc-100 border-zinc-200 text-zinc-500 font-bold' }
  }

  // CHỈ kiểm tra quá giờ vào phòng khi ca thi có cấu hình lateTolerance > 0
  if (lateTolerance > 0) {
    const lateLimit = new Date(start.getTime() + lateTolerance * 60 * 1000)
    if (now > lateLimit) {
      return { code: 'too_late', label: 'Quá giờ vào phòng', pillClass: 'bg-rose-50 border-rose-200 text-rose-700 font-bold' }
    }
  }

  return { code: 'open', label: 'Đang mở ca thi', pillClass: 'bg-emerald-50 border-emerald-200 text-emerald-700 font-bold' }
}

// Lấy danh sách kỳ thi
const fetchExams = async () => {
  isFetching.value = true
  try {
    const res = await api.get('/Exam')
    exams.value = res.data
  } catch (err) {
    toast.error('Lỗi tải danh sách kỳ thi')
  } finally {
    isFetching.value = false
  }
}

// Tham gia phòng thi bằng mã PIN (Mỗi mã tương ứng 1 đề)
const joinExam = async () => {
  const code = accessCode.value.trim()
  if (!code) return toast.warning('Vui lòng nhập mã PIN phòng thi!')

  isJoining.value = true
  try {
    const res = await api.post('/Exam/join', { accessCode: code })
    accessCode.value = ''
    
    // Nếu đề thi đã nộp bài trước đó -> Chuyển thẳng tới trang kết quả
    if (res.data.status === 'Submitted') {
      toast.info(`Bạn đã nộp bài đề "${res.data.examTitle}". Đang mở kết quả...`)
      return router.push(`/exam-result/${res.data.sessionId}`)
    }

    // Nếu đang làm dở hoặc chưa làm -> Vào thẳng phòng thi
    toast.success(`Đã vào phòng thi "${res.data.examTitle}". Chuẩn bị làm bài!`)
    router.push(`/exam/${res.data.examId}`)
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Mã phòng thi không chính xác hoặc không tồn tại!')
  } finally {
    isJoining.value = false
  }
}

// Đặt lại bài thi để thi lại thử nghiệm
const resetAndRetake = async (exam: any) => {
  if (!confirm(`Bạn có chắc muốn làm lại bài thi "${exam.title}"? Kết quả thi trước sẽ bị xóa để bạn làm lại từ đầu.`)) {
    return
  }

  try {
    await api.post(`/ExamSession/reset/${exam.id}`)
    localStorage.removeItem(`exam_answers_${exam.id}`)
    localStorage.removeItem(`exam_flags_${exam.id}`)
    toast.success('Đã đặt lại bài thi thành công!')
    router.push(`/exam/${exam.id}`)
  } catch (err: any) {
    toast.error('Không thể đặt lại bài thi: ' + (err.response?.data?.message || err.message))
  }
}

// Rời phòng thi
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

// Đếm số lượng
const pendingCount = computed(() => {
  return exams.value.filter(e => !e.session || e.session.status !== 'Submitted').length
})

const submittedCount = computed(() => {
  return exams.value.filter(e => e.session?.status === 'Submitted').length
})

// Lọc bài thi
const filteredExams = computed(() => {
  return exams.value.filter(e => {
    // Lọc theo tab
    if (activeFilter.value === 'pending') {
      if (e.session?.status === 'Submitted') return false
    } else if (activeFilter.value === 'submitted') {
      if (e.session?.status !== 'Submitted') return false
    }

    // Lọc theo từ khóa tìm kiếm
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
