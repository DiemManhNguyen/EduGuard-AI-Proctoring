<template>
  <div class="flex flex-col gap-5 pb-10">
    <!-- Page Header -->
    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
      <div class="min-w-0">
        <h1 class="text-xl sm:text-2xl font-bold tracking-tight text-[#0f172a] m-0 leading-tight">Kỳ thi của bạn</h1>
        <p class="text-sm text-[#6b7280] mt-1.5 mb-0">
          Xin chào <span class="font-semibold text-[#1f2937]">{{ auth.fullName || 'Thí sinh' }}</span>, hãy kiểm tra sẵn sàng camera, micro và đường truyền trước khi vào thi.
        </p>
      </div>
      <div class="flex flex-wrap items-center gap-2 sm:shrink-0">
        <a-button :loading="isFetching" @click="fetchExams">
          <template #icon><ReloadOutlined /></template>
          Làm mới
        </a-button>
        <a-button type="primary" @click="showJoinClassModal = true">
          <template #icon><PlusOutlined /></template>
          Tham gia lớp học phần
        </a-button>
      </div>
    </div>

    <!-- Nhắc cập nhật ảnh hồ sơ để điểm danh sinh trắc học -->
    <a-alert
      v-if="!auth.avatarUrl"
      type="warning"
      show-icon
      message="Bạn chưa cập nhật ảnh chân dung hồ sơ"
      description="Một số ca thi có giám sát AI sẽ đối soát khuôn mặt với ảnh đại diện trong hồ sơ thí sinh. Hãy cập nhật ảnh chân dung rõ nét trước giờ thi."
    >
      <template #action>
        <a-button size="small" type="primary" ghost @click="router.push('/profile')">
          Cập nhật ngay
        </a-button>
      </template>
    </a-alert>

    <!-- Tham gia phòng thi bằng mã PIN 6 chữ số -->
    <a-card :bordered="true" :body-style="{ padding: '18px 22px' }" class="rounded-xl shadow-xs">
      <a-row :gutter="[20, 16]" align="middle">
        <a-col :xs="24" :lg="11">
          <div class="flex items-center gap-3.5">
            <div
              class="w-11 h-11 rounded-xl flex items-center justify-center shrink-0 text-xl"
              style="background-color: #e6f4ff; color: #1677ff"
            >
              <KeyOutlined />
            </div>
            <div class="min-w-0">
              <h2 class="text-base font-bold text-[#0f172a] m-0 leading-snug">Vào phòng thi nhanh theo mã PIN</h2>
              <p class="text-xs text-[#6b7280] mt-1 mb-0">
                Nhập mã phòng 6 chữ số do Giám thị cung cấp để vào thẳng ca thi tương ứng.
              </p>
            </div>
          </div>
        </a-col>
        <a-col :xs="24" :lg="13">
          <form @submit.prevent="joinExam" class="grid grid-cols-1 sm:grid-cols-[1fr_auto] items-center gap-2.5">
            <a-input
              v-model:value="accessCode"
              size="large"
              :maxlength="10"
              allow-clear
              placeholder="Nhập mã phòng thi (Ví dụ: 955128)"
              aria-label="Mã phòng thi"
              class="font-mono font-semibold"
            >
              <template #prefix>
                <KeyOutlined class="text-slate-400" />
              </template>
            </a-input>
            <a-button
              type="primary"
              html-type="submit"
              size="large"
              :loading="isJoining"
              :disabled="!accessCode.trim()"
            >
              {{ isJoining ? 'Đang kiểm tra...' : 'Vào phòng thi' }}
            </a-button>
          </form>
        </a-col>
      </a-row>
    </a-card>

    <!-- Lớp học phần của tôi -->
    <a-card :bordered="true" size="small" :body-style="{ padding: '14px 18px' }" class="rounded-xl shadow-xs">
      <template #title>
        <div class="flex items-center gap-2">
          <BookOutlined style="color: #1677ff" />
          <span class="font-semibold text-[#0f172a]">Lớp học phần của tôi</span>
          <a-badge :count="myClasses.length" :number-style="{ backgroundColor: '#1677ff' }" show-zero />
        </div>
      </template>
      <template v-if="myClasses.length > 0" #extra>
        <a-button type="link" size="small" @click="showJoinClassModal = true">
          <template #icon><PlusOutlined /></template>
          Nhập mã lớp
        </a-button>
      </template>

      <a-row v-if="myClasses.length > 0" :gutter="[14, 14]">
        <a-col v-for="cls in myClasses" :key="cls.id" :xs="24" :sm="12" :lg="8">
          <a-card size="small" hoverable class="h-full bg-[#fafafa] rounded-lg border-[#f0f0f0]">
            <div class="flex items-center justify-between gap-2 mb-1.5">
              <a-tag color="blue" class="!m-0 font-mono font-semibold">{{ cls.code }}</a-tag>
              <span class="text-xs text-[#6b7280] shrink-0">{{ cls.examsCount }} đề thi</span>
            </div>
            <div class="text-sm font-semibold text-[#0f172a] truncate" :title="cls.name">
              {{ cls.name }}
            </div>
            <div class="text-xs text-[#6b7280] truncate mt-0.5">
              Giảng viên: {{ cls.teacherName || 'Giảng viên phụ trách' }}
            </div>
          </a-card>
        </a-col>
      </a-row>

      <div
        v-else
        class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 px-4 py-3 rounded-lg bg-[#fafafa] border border-dashed border-[#d9d9d9]"
      >
        <div class="flex items-center gap-3 min-w-0">
          <div
            class="w-9 h-9 rounded-lg flex items-center justify-center shrink-0 text-base"
            style="background-color: #f0f5ff; color: #1677ff"
          >
            <BookOutlined />
          </div>
          <p class="text-xs sm:text-sm text-[#595959] m-0">
            Bạn chưa tham gia lớp học phần nào. Nhập mã lớp do giảng viên cung cấp để tự động nhận các đề thi của lớp.
          </p>
        </div>
        <a-button size="small" class="shrink-0" @click="showJoinClassModal = true">
          <template #icon><PlusOutlined /></template>
          Nhập mã lớp
        </a-button>
      </div>
    </a-card>

    <!-- Danh sách ca thi theo Tabs + Tìm kiếm -->
    <a-card :bordered="true" :body-style="{ padding: '16px 20px 20px' }" class="rounded-xl shadow-xs">
      <div class="flex flex-col lg:flex-row lg:items-center justify-between gap-3 border-b border-[#f0f0f0] mb-4">
        <a-tabs v-model:activeKey="activeFilter" class="student-exam-tabs min-w-0 flex-1">
          <a-tab-pane key="all">
            <template #tab>
              <span class="inline-flex items-center gap-1.5">
                <span>Tất cả ca thi</span>
                <a-badge :count="exams.length" :number-style="{ backgroundColor: '#64748b' }" show-zero />
              </span>
            </template>
          </a-tab-pane>
          <a-tab-pane key="pending">
            <template #tab>
              <span class="inline-flex items-center gap-1.5">
                <span>Ca thi cần làm</span>
                <a-badge :count="pendingCount" :number-style="{ backgroundColor: '#1677ff' }" show-zero />
              </span>
            </template>
          </a-tab-pane>
          <a-tab-pane key="submitted">
            <template #tab>
              <span class="inline-flex items-center gap-1.5">
                <span>Lịch sử đã thi</span>
                <a-badge :count="submittedCount" :number-style="{ backgroundColor: '#16a34a' }" show-zero />
              </span>
            </template>
          </a-tab-pane>
        </a-tabs>

        <div class="pb-3 lg:pb-2 shrink-0 w-full lg:w-[270px]">
          <a-input
            v-model:value="searchQuery"
            allow-clear
            placeholder="Tìm theo tên hoặc mã phòng..."
            aria-label="Tìm theo tên hoặc mã phòng"
            style="width: 100%"
          >
            <template #prefix>
              <SearchOutlined class="text-slate-400" />
            </template>
          </a-input>
        </div>
      </div>

      <a-spin :spinning="isFetching">
        <!-- Empty State -->
        <div v-if="filteredExams.length === 0" class="py-10">
          <a-empty
            :description="exams.length === 0
              ? 'Bạn chưa có ca thi nào. Hãy nhập mã phòng PIN ở phía trên hoặc tham gia lớp học phần.'
              : 'Không tìm thấy bài thi nào khớp với bộ lọc hoặc từ khóa tìm kiếm.'"
          />
        </div>

        <!-- Exams Grid -->
        <a-row v-else :gutter="[16, 16]" class="pt-2">
          <a-col v-for="exam in filteredExams" :key="exam.id" :xs="24" :md="12" :xl="8">
            <a-card hoverable class="h-full flex flex-col exam-card" :body-style="{ display: 'flex', flexDirection: 'column', flex: 1, padding: '16px' }">
              <!-- Header Badges -->
              <div class="flex flex-wrap items-center justify-between gap-2 mb-3">
                <div class="flex flex-wrap items-center gap-1.5 min-w-0">
                  <a-tag class="m-0 font-mono">
                    Mã phòng: <strong>{{ exam.accessCode }}</strong>
                  </a-tag>
                  <a-tag
                    v-if="exam.courseClassCode"
                    color="blue"
                    class="m-0"
                    :title="exam.courseClassName"
                  >
                    Lớp {{ exam.courseClassCode }}
                  </a-tag>
                </div>

                <a-tag :color="getExamScheduleStatus(exam).color" class="m-0 shrink-0 font-medium">
                  {{ getExamScheduleStatus(exam).label }}
                </a-tag>
              </div>

              <!-- Title & Description -->
              <h3 class="text-base font-semibold text-slate-900 mb-1 line-clamp-1" :title="exam.title">
                {{ exam.title }}
              </h3>
              <p class="text-xs text-slate-500 mb-3 leading-relaxed line-clamp-2 min-h-[36px]">
                {{ exam.description || 'Không có mô tả chi tiết cho kỳ thi này.' }}
              </p>

              <!-- Schedule Window Strip -->
              <div class="mb-3 p-3 rounded-lg bg-slate-50 border border-slate-200/80 space-y-1.5 text-xs">
                <div class="flex items-center justify-between gap-2">
                  <span class="text-slate-500 shrink-0">Mở ca thi</span>
                  <span class="font-medium text-slate-800 text-right">{{ formatDateTime(exam.startTime) }}</span>
                </div>
                <div class="flex items-center justify-between gap-2">
                  <span class="text-slate-500 shrink-0">Đóng ca thi</span>
                  <span class="font-medium text-slate-800 text-right">{{ formatDateTime(exam.endTime) }}</span>
                </div>
                <div class="flex items-center justify-between gap-2 pt-1.5 border-t border-slate-200/80">
                  <span class="text-amber-600 font-medium shrink-0">Vào trễ tối đa</span>
                  <span class="font-medium text-slate-800 text-right">
                    {{ exam.lateToleranceMinutes > 0 ? `${exam.lateToleranceMinutes} phút` : 'Không giới hạn' }}
                  </span>
                </div>
              </div>

              <!-- Metrics -->
              <div class="flex flex-wrap items-center gap-3 text-xs text-slate-500 mb-4 pb-3 border-b border-slate-100">
                <span class="inline-flex items-center gap-1.5">
                  <ClockCircleOutlined />
                  <span><strong class="text-slate-800">{{ exam.durationMinutes }}</strong> phút</span>
                </span>
                <span class="text-slate-300">|</span>
                <span class="inline-flex items-center gap-1.5">
                  <FileTextOutlined />
                  <span><strong class="text-slate-800">{{ exam.questions?.length || 0 }}</strong> câu hỏi</span>
                </span>
              </div>

              <!-- Actions -->
              <div class="mt-auto space-y-2">
                <!-- 1. ĐÃ NỘP BÀI -->
                <a-button
                  v-if="exam.session?.status === 'Submitted'"
                  type="primary"
                  block
                  @click="router.push('/exam-result/' + exam.session.id)"
                >
                  <template #icon><CheckCircleOutlined /></template>
                  Xem kết quả bài thi
                </a-button>

                <!-- 2. ĐANG LÀM DỞ -->
                <a-button
                  v-else-if="exam.session?.status === 'InProgress'"
                  type="primary"
                  block
                  @click="router.push('/exam/' + exam.id)"
                >
                  <template #icon><PlayCircleOutlined /></template>
                  Tiếp tục làm bài
                </a-button>

                <!-- 3. CHƯA ĐẾN GIỜ MỞ CA THI -->
                <a-button
                  v-else-if="getExamScheduleStatus(exam).code === 'upcoming'"
                  block
                  disabled
                >
                  <template #icon><ClockCircleOutlined /></template>
                  Chưa đến giờ mở ca thi
                </a-button>

                <!-- 4. QUÁ HẠN VÀO MUỘN -->
                <a-button
                  v-else-if="getExamScheduleStatus(exam).code === 'too_late'"
                  danger
                  block
                  disabled
                >
                  <template #icon><LockOutlined /></template>
                  Khóa phòng (quá giờ quy định)
                </a-button>

                <!-- 5. CA THI ĐÃ KẾT THÚC -->
                <a-button
                  v-else-if="getExamScheduleStatus(exam).code === 'ended'"
                  block
                  disabled
                >
                  Ca thi đã kết thúc
                </a-button>

                <!-- 6. ĐANG MỞ HỢP LỆ -->
                <a-button
                  v-else
                  type="primary"
                  block
                  @click="router.push('/exam/' + exam.id)"
                >
                  <template #icon><PlayCircleOutlined /></template>
                  Bắt đầu làm bài
                </a-button>

                <!-- Rời phòng thi -->
                <a-button
                  v-if="!exam.session && !exam.assignedViaClass"
                  type="text"
                  danger
                  size="small"
                  block
                  @click="leaveExam(exam)"
                >
                  <template #icon><LogoutOutlined /></template>
                  Rời phòng thi
                </a-button>
              </div>
            </a-card>
          </a-col>
        </a-row>
      </a-spin>
    </a-card>

    <!-- Modal tham gia lớp học phần bằng mã 6 ký tự -->
    <a-modal
      v-model:open="showJoinClassModal"
      title="Tham gia lớp học phần"
      ok-text="Tham gia lớp"
      cancel-text="Hủy"
      centered
      :confirm-loading="isJoiningClass"
      :ok-button-props="{ disabled: !joinClassCode.trim() }"
      @ok="joinClassByCode"
    >
      <div class="flex flex-col gap-3.5 pt-2 pb-1">
        <p class="text-xs sm:text-sm text-slate-600 leading-relaxed m-0">
          Nhập mã lớp học phần do giảng viên cung cấp. Sau khi tham gia, toàn bộ đề thi giao cho lớp sẽ tự động hiển thị trên bảng điều khiển của bạn.
        </p>
        <a-input
          v-model:value="joinClassCode"
          size="large"
          :maxlength="20"
          allow-clear
          placeholder="Nhập mã lớp (Ví dụ: A9B2K7)"
          aria-label="Mã lớp học phần"
          class="font-mono uppercase"
          @press-enter="joinClassByCode"
        />
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Modal } from 'ant-design-vue'
import {
  ReloadOutlined,
  KeyOutlined,
  PlusOutlined,
  SearchOutlined,
  ClockCircleOutlined,
  FileTextOutlined,
  LockOutlined,
  PlayCircleOutlined,
  CheckCircleOutlined,
  BookOutlined,
  LogoutOutlined,
} from '@ant-design/icons-vue'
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
const showJoinClassModal = ref(false)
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
    return { code: 'submitted', label: `Đã nộp (${exam.session.totalScore} điểm)`, color: 'success' }
  }
  if (exam.session?.status === 'InProgress') {
    return { code: 'in_progress', label: 'Đang làm dở', color: 'warning' }
  }

  const now = new Date()
  const start = parseApiDate(exam.startTime)
  const end = parseApiDate(exam.endTime)
  const lateTolerance = exam.lateToleranceMinutes !== undefined ? Number(exam.lateToleranceMinutes) : 0

  if (now < start) {
    return { code: 'upcoming', label: `Sắp mở (${formatDateTime(exam.startTime)})`, color: 'processing' }
  }
  if (now > end) {
    return { code: 'ended', label: 'Đã kết thúc', color: 'default' }
  }

  if (lateTolerance > 0) {
    const lateLimit = new Date(start.getTime() + lateTolerance * 60 * 1000)
    if (now > lateLimit) {
      return { code: 'too_late', label: 'Quá giờ vào phòng', color: 'error' }
    }
  }

  return { code: 'open', label: 'Đang mở ca thi', color: 'success' }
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
    showJoinClassModal.value = false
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
      toast.info(`Bạn đã nộp bài đề "${res.data.examTitle}". Đang mở kết quả...`)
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

const leaveExam = (exam: any) => {
  Modal.confirm({
    title: 'Xác nhận rời phòng thi',
    content: `Bạn có chắc muốn rời khỏi phòng thi "${exam.title}"?`,
    okText: 'Rời phòng',
    okType: 'danger',
    cancelText: 'Hủy',
    async onOk() {
      try {
        await api.delete(`/Exam/enrollment/${exam.id}`)
        toast.success(`Đã rời khỏi phòng "${exam.title}"`)
        await fetchExams()
      } catch (err: any) {
        toast.error('Không thể rời phòng: ' + (err.response?.data?.message || err.message))
      }
    }
  })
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

<style scoped>
.student-exam-tabs :deep(.ant-tabs-nav) {
  margin-bottom: 0;
}

.student-exam-tabs :deep(.ant-tabs-nav::before) {
  display: none;
}
</style>
