<template>
  <div class="max-w-4xl mx-auto w-full space-y-5">
    <!-- Loading State -->
    <a-card v-if="loading" :bordered="true" class="py-16 text-center">
      <a-spin size="large" tip="Đang tải phiếu kết quả bài thi..." />
    </a-card>

    <!-- Error / Not Found State -->
    <a-card v-else-if="!result" :bordered="true">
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
      <!-- Top Action Bar -->
      <div class="flex items-center justify-between gap-3 flex-wrap">
        <a-button @click="router.back()">
          <template #icon><ArrowLeftOutlined /></template>
          Quay lại
        </a-button>
        <a-tag color="processing" class="m-0">
          Nộp bài lúc: {{ formatDateTime(result.submitTime) }}
        </a-tag>
      </div>

      <!-- Summary Result Card -->
      <a-card :bordered="true">
        <a-result
          status="success"
          :title="result.examTitle || 'Kết quả bài thi'"
          sub-title="Phiếu xác nhận kết quả làm bài trắc nghiệm trực tuyến"
          class="pb-2 pt-4"
        >
          <template #extra>
            <a-button type="primary" @click="router.push('/student')">
              <template #icon><HomeOutlined /></template>
              Trở về danh sách kỳ thi
            </a-button>
          </template>
        </a-result>

        <a-row :gutter="[16, 16]" class="mt-2">
          <a-col :xs="24" :sm="hasPenaltyInfo ? 8 : 8">
            <a-card size="small" class="text-center bg-blue-50/50 border-blue-200">
              <a-statistic
                title="Tổng điểm đạt được"
                :value="result.totalScore"
                :value-style="{ color: '#1677ff', fontWeight: 700, fontSize: '32px' }"
              />
              <div v-if="hasPenaltyInfo" class="text-xs text-rose-600 mt-1">
                Điểm gốc: <strong>{{ result.rawScore }}</strong>
                <span v-if="result.penaltyPercent"> (-{{ result.penaltyPercent }}% phạt vi phạm)</span>
              </div>
            </a-card>
          </a-col>

          <a-col :xs="24" :sm="8">
            <a-card size="small" class="text-center bg-emerald-50/50 border-emerald-200">
              <a-statistic
                title="Số câu trả lời đúng"
                :value="correctCount"
                :suffix="`/ ${totalQuestions}`"
                :value-style="{ color: '#16a34a', fontWeight: 700, fontSize: '32px' }"
              />
            </a-card>
          </a-col>

          <a-col :xs="24" :sm="8">
            <a-card size="small" class="text-center bg-slate-50 border-slate-200">
              <a-statistic
                title="Tỷ lệ chính xác"
                :value="accuracyPercent"
                suffix="%"
                :value-style="{ color: '#334155', fontWeight: 700, fontSize: '32px' }"
              />
            </a-card>
          </a-col>
        </a-row>

        <a-descriptions
          bordered
          size="small"
          :column="{ xs: 1, sm: 2 }"
          class="mt-5"
        >
          <a-descriptions-item label="Mã phiên thi">
            <span class="font-mono font-semibold">#{{ result.sessionId }}</span>
          </a-descriptions-item>
          <a-descriptions-item label="Thời điểm nộp bài">
            {{ formatDateTime(result.submitTime) }}
          </a-descriptions-item>
          <a-descriptions-item label="Tổng số câu hỏi">
            {{ totalQuestions }} câu
          </a-descriptions-item>
          <a-descriptions-item label="Trạng thái đáp án">
            <a-tag v-if="canViewAnswers" color="success">Đã mở khóa đối chiếu</a-tag>
            <a-tag v-else color="warning">Đang niêm phong</a-tag>
          </a-descriptions-item>
        </a-descriptions>
      </a-card>

      <!-- Trạng thái niêm phong đáp án (khi ca thi chưa đóng) -->
      <a-alert
        v-if="!canViewAnswers"
        type="warning"
        show-icon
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
      >
        <template #extra>
          <a-tag color="blue" class="m-0">{{ result.details.length }} câu hỏi</a-tag>
        </template>

        <div class="space-y-4">
          <a-card
            v-for="(q, idx) in result.details"
            :key="q.questionId"
            size="small"
            class="border-slate-200"
          >
            <template #title>
              <div class="flex items-center justify-between gap-2 flex-wrap">
                <div class="flex items-center gap-2">
                  <a-tag :color="q.isCorrect ? 'success' : 'error'" class="m-0 font-semibold">
                    Câu {{ Number(idx) + 1 }}
                  </a-tag>
                  <span v-if="q.points" class="text-xs text-slate-500 font-normal">
                    ({{ q.points }} điểm)
                  </span>
                </div>
                <a-tag :color="q.isCorrect ? 'success' : 'error'" class="m-0">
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
      </a-card>

      <!-- Bottom Return Action -->
      <div class="pt-1 flex items-center justify-center">
        <a-button type="primary" size="large" @click="router.push('/student')">
          <template #icon><HomeOutlined /></template>
          Trở về danh sách kỳ thi
        </a-button>
      </div>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  ArrowLeftOutlined,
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
