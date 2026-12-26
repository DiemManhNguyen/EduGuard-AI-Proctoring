<template>
  <div class="max-w-4xl mx-auto w-full flex flex-col gap-5 pb-10">
    <!-- Loading State -->
    <a-card v-if="loading" :bordered="true" class="rounded-xl py-16 text-center shadow-xs">
      <a-spin size="large" tip="Đang tải phiếu kết quả bài thi..." />
    </a-card>

    <!-- Error / Not Found State -->
    <a-card v-else-if="!result" :bordered="true" class="rounded-xl shadow-xs">
      <a-result
        status="error"
        title="Không thể tải kết quả bài thi"
        sub-title="Phiên thi không tồn tại, chưa hoàn thành hoặc bạn không có quyền truy cập."
      >
        <template #extra>
          <a-button type="primary" @click="router.push('/student')">
            <template #icon><HomeOutlined /></template>
            Trở về danh sách kỳ thi
          </a-button>
        </template>
      </a-result>
    </a-card>

    <!-- Result Content -->
    <template v-else>
      <!-- Summary Result Card (gọn trọn trong 1 khung phiếu kết quả chuẩn) -->
      <a-card :bordered="true" :body-style="{ padding: '0px' }" class="rounded-xl shadow-xs overflow-hidden">
        <!-- Dải tiêu đề xác nhận nộp bài -->
        <div class="px-5 sm:px-6 py-5 bg-[#f6ffed] border-b border-[#b7eb8f] flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <div class="flex items-center gap-3.5 min-w-0">
            <div
              class="w-12 h-12 rounded-full flex items-center justify-center shrink-0 text-2xl shadow-xs"
              style="background-color: #52c41a; color: #ffffff"
            >
              <CheckCircleOutlined />
            </div>
            <div class="min-w-0">
              <div class="flex items-center gap-2 flex-wrap">
                <a-tag color="success" class="!m-0 font-semibold">Đã nộp bài thành công</a-tag>
                <span class="text-xs text-[#595959] num">{{ formatDateTime(result.submitTime) }}</span>
              </div>
              <h1 class="text-xl sm:text-2xl font-bold text-[#0f172a] tracking-tight m-0 mt-1 leading-tight truncate">
                {{ result.examTitle || 'Kết quả bài thi' }}
              </h1>
              <p class="text-xs sm:text-sm text-[#595959] mt-0.5 mb-0">
                Phiếu xác nhận kết quả làm bài trắc nghiệm trực tuyến
              </p>
            </div>
          </div>

          <a-button type="primary" class="shrink-0" @click="router.push('/student')">
            <template #icon><HomeOutlined /></template>
            Trở về danh sách kỳ thi
          </a-button>
        </div>

        <!-- Nội dung điểm số & thông tin phiên thi -->
        <div class="p-5 sm:p-6 flex flex-col gap-5">
          <a-row :gutter="[16, 16]">
            <a-col :xs="24" :sm="8">
              <div class="rounded-xl p-4 text-center border border-[#bae0ff] bg-[#f0f7ff] h-full flex flex-col justify-center">
                <div class="text-xs font-medium text-[#595959]">Tổng điểm đạt được</div>
                <div class="text-3xl sm:text-4xl font-bold mt-1.5 num" style="color: #1677ff">
                  {{ result.totalScore }}
                </div>
                <div v-if="hasPenaltyInfo" class="text-xs text-rose-600 mt-1.5">
                  Điểm gốc: <strong>{{ result.rawScore }}</strong>
                  <span v-if="result.penaltyPercent"> (-{{ result.penaltyPercent }}% phạt vi phạm)</span>
                </div>
              </div>
            </a-col>

            <a-col :xs="24" :sm="8">
              <div class="rounded-xl p-4 text-center border border-[#b7eb8f] bg-[#f6ffed] h-full flex flex-col justify-center">
                <div class="text-xs font-medium text-[#595959]">Số câu trả lời đúng</div>
                <div class="text-3xl sm:text-4xl font-bold mt-1.5 num" style="color: #16a34a">
                  {{ correctCount }}<span class="text-xl font-semibold text-[#595959] ml-1">/ {{ totalQuestions }}</span>
                </div>
              </div>
            </a-col>

            <a-col :xs="24" :sm="8">
              <div class="rounded-xl p-4 text-center border border-[#e2e8f0] bg-[#f8fafc] h-full flex flex-col justify-center">
                <div class="text-xs font-medium text-[#595959]">Tỷ lệ chính xác</div>
                <div class="text-3xl sm:text-4xl font-bold mt-1.5 num text-[#1e293b]">
                  {{ accuracyPercent }}<span class="text-xl font-semibold ml-0.5">%</span>
                </div>
              </div>
            </a-col>
          </a-row>

          <a-descriptions
            bordered
            size="small"
            :column="{ xs: 1, sm: 2 }"
          >
            <a-descriptions-item label="Mã phiên thi">
              <span class="font-mono font-semibold text-[#0f172a]">#{{ result.sessionId }}</span>
            </a-descriptions-item>
            <a-descriptions-item label="Thời điểm nộp bài">
              <span class="num">{{ formatDateTime(result.submitTime) }}</span>
            </a-descriptions-item>
            <a-descriptions-item label="Tổng số câu hỏi">
              <span class="font-medium num">{{ totalQuestions }} câu</span>
            </a-descriptions-item>
            <a-descriptions-item label="Trạng thái đáp án">
              <a-tag v-if="canViewAnswers" color="success" class="!m-0">Đã mở khóa đối chiếu</a-tag>
              <a-tag v-else color="warning" class="!m-0">Đang niêm phong</a-tag>
            </a-descriptions-item>
          </a-descriptions>
        </div>
      </a-card>

      <!-- Trạng thái niêm phong đáp án (khi ca thi chưa đóng) -->
      <a-alert
        v-if="!canViewAnswers"
        type="warning"
        show-icon
        class="rounded-xl"
        message="Đáp án chi tiết đang được niêm phong"
      >
        <template #icon><LockOutlined /></template>
        <template #description>
          Để đảm bảo công bằng cho các thí sinh vẫn đang làm bài trong cùng ca thi, hệ thống sẽ tự động mở xem đáp án đúng sau khi ca thi kết thúc lúc
          <strong>{{ formatDateTime(result.answersUnlockTime) }}</strong>.
        </template>
      </a-alert>

      <!-- Chi tiết đối chiếu bài làm (Chỉ hiển thị khi đã mở khóa) -->
      <a-card
        v-if="canViewAnswers && result.details?.length"
        :bordered="true"
        title="Chi tiết đối chiếu bài làm"
        class="rounded-xl shadow-xs"
      >
        <template #extra>
          <a-tag color="blue" class="!m-0">{{ result.details.length }} câu hỏi</a-tag>
        </template>

        <div class="flex flex-col gap-4">
          <a-card
            v-for="(q, idx) in result.details"
            :key="q.questionId"
            size="small"
            class="border-slate-200 rounded-lg"
          >
            <template #title>
              <div class="flex items-center justify-between gap-2 flex-wrap">
                <div class="flex items-center gap-2">
                  <a-tag :color="q.isCorrect ? 'success' : 'error'" class="!m-0 font-semibold">
                    Câu {{ Number(idx) + 1 }}
                  </a-tag>
                  <span v-if="q.points" class="text-xs text-slate-500 font-normal">
                    ({{ q.points }} điểm)
                  </span>
                </div>
                <a-tag :color="q.isCorrect ? 'success' : 'error'" class="!m-0">
                  <template #icon>
                    <CheckCircleOutlined v-if="q.isCorrect" />
                    <CloseCircleOutlined v-else />
                  </template>
                  {{ q.isCorrect ? 'Trả lời đúng' : 'Trả lời sai' }}
                </a-tag>
              </div>
            </template>

            <p class="font-medium text-slate-900 text-sm sm:text-base leading-relaxed mb-3">
              {{ q.content }}
            </p>

            <div v-if="q.imageUrl" class="mb-3">
              <img
                :src="resolveMediaUrl(q.imageUrl)"
                alt="Hình minh họa câu hỏi"
                class="max-h-64 rounded-lg border border-slate-200 object-contain bg-slate-50 p-1.5"
              />
            </div>

            <a-row :gutter="[10, 10]">
              <a-col
                v-for="opt in parseOptions(q.optionsJSON)"
                :key="opt"
                :xs="24"
                :md="12"
              >
                <div
                  class="p-3 border rounded-lg text-xs sm:text-sm flex items-center justify-between gap-2 h-full"
                  :class="getOptionClass(q, opt)"
                >
                  <span>{{ opt }}</span>
                  <CheckCircleOutlined
                    v-if="isOptionCorrect(q, opt)"
                    class="text-emerald-600 text-base shrink-0"
                  />
                  <CloseCircleOutlined
                    v-else-if="isOptionSelectedWrong(q, opt)"
                    class="text-rose-600 text-base shrink-0"
                  />
                </div>
              </a-col>
            </a-row>
          </a-card>
        </div>

        <div class="pt-5 mt-5 border-t border-[#f0f0f0] flex items-center justify-center">
          <a-button type="primary" @click="router.push('/student')">
            <template #icon><HomeOutlined /></template>
            Trở về danh sách kỳ thi
          </a-button>
        </div>
      </a-card>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  CheckCircleOutlined,
  CloseCircleOutlined,
  LockOutlined,
  HomeOutlined,
} from '@ant-design/icons-vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const loading = ref(true)
const result = ref<any>(null)

const canViewAnswers = computed(() => {
  if (!result.value) return false
  return result.value.canViewAnswers !== false
})

const totalQuestions = computed(() => {
  if (!result.value) return 0
  return result.value.totalQuestions ?? result.value.details?.length ?? 0
})

const correctCount = computed(() => {
  if (!result.value) return 0
  if (typeof result.value.correctCount === 'number') return result.value.correctCount
  return (result.value.details || []).filter((d: any) => d.isCorrect).length
})

const accuracyPercent = computed(() => {
  if (!totalQuestions.value) return 0
  return Math.round((correctCount.value / totalQuestions.value) * 100)
})

const hasPenaltyInfo = computed(() => {
  if (!result.value) return false
  return (
    typeof result.value.rawScore === 'number' &&
    result.value.rawScore !== result.value.totalScore
  )
})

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

const formatDateTime = (dateStr?: string) => {
  if (!dateStr) return '---'
  try {
    const normalized = typeof dateStr === 'string' && !dateStr.endsWith('Z') && !/[+-]\d{2}:\d{2}$/.test(dateStr)
      ? dateStr + 'Z'
      : dateStr
    return new Date(normalized).toLocaleString('vi-VN', {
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

const getOptionPrefix = (optStr: string) => optStr.charAt(0)

const isOptionCorrect = (q: any, opt: string) => {
  return Boolean(q.correctAnswer) && getOptionPrefix(opt) === q.correctAnswer
}

const isOptionSelectedWrong = (q: any, opt: string) => {
  return q.isCorrect === false && getOptionPrefix(opt) === q.selectedOption
}

const getOptionClass = (q: any, opt: string) => {
  if (isOptionCorrect(q, opt)) {
    return 'bg-emerald-50 border-emerald-300 text-emerald-950 font-semibold'
  }
  if (isOptionSelectedWrong(q, opt)) {
    return 'bg-rose-50 border-rose-300 text-rose-800 font-semibold'
  }
  return 'bg-slate-50/70 border-slate-200 text-slate-700'
}

onMounted(async () => {
  try {
    const sessionId = route.params.id
    const res = await api.get(`/ExamSession/${sessionId}/result`)
    result.value = res.data
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể tải kết quả bài thi')
  } finally {
    loading.value = false
  }
})
</script>
