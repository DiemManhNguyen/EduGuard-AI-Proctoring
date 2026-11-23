<template>
    <div v-if="loading" class="flex flex-col items-center justify-center py-24 text-[var(--color-muted)] gap-3">
      <svg aria-hidden="true" class="w-7 h-7 motion-safe:animate-spin text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24">
        <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
        <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
      </svg>
      <span class="text-sm font-medium">Đang tải phiếu kết quả bài thi…</span>
    </div>

    <div v-else-if="result" class="max-w-4xl mx-auto w-full space-y-6">
      <!-- Phiếu Kết Quả Bài Thi (Archival Dossier Sheet) -->
      <header class="bg-[var(--color-paper-card)] border-2 border-[var(--color-rule-heavy)] rounded-sm overflow-hidden">
        <div class="px-6 py-4 bg-[var(--color-paper-2)] border-b border-[var(--color-rule-heavy)] flex items-center justify-between gap-3 flex-wrap">
          <button
            @click="$router.back()"
            type="button"
            class="dossier-btn-secondary inline-flex items-center gap-1.5 text-xs font-medium px-3 py-1.5 rounded-sm cursor-pointer whitespace-nowrap"
          >
            <svg aria-hidden="true" class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" />
            </svg>
            <span>Quay lại</span>
          </button>

          <span class="text-xs text-[var(--color-muted)]">
            Nộp bài lúc: <span class="num font-semibold text-[var(--color-ink)]">{{ formatDateTime(result.submitTime) }}</span>
          </span>
        </div>

        <div class="p-6 sm:p-8 text-center space-y-6">
          <div>
            <h1 class="font-editorial text-2xl sm:text-3xl font-bold text-[var(--color-ink)]">
              {{ result.examTitle }}
            </h1>
            <p class="text-xs text-[var(--color-muted)] mt-1">Phiếu xác nhận kết quả làm bài trắc nghiệm trực tuyến</p>
          </div>

          <div class="flex flex-col sm:flex-row items-center justify-center gap-6 sm:gap-14 py-4 border-t border-b border-[var(--color-rule)]">
            <div class="text-center">
              <p class="text-xs font-medium text-[var(--color-muted)] mb-1">Tổng điểm đạt được</p>
              <p class="text-4xl sm:text-5xl font-semibold text-[var(--color-ink)] num">{{ result.totalScore }}</p>
            </div>

            <div class="h-14 w-px bg-[var(--color-rule)] hidden sm:block" aria-hidden="true"></div>

            <div class="text-center">
              <p class="text-xs font-medium text-[var(--color-muted)] mb-1">Số câu trả lời đúng</p>
              <p class="text-4xl sm:text-5xl font-semibold text-[var(--color-ok)] num">
                {{ correctCount }}<span class="text-xl text-[var(--color-muted)]">/{{ totalQuestions }}</span>
              </p>
            </div>
          </div>
        </div>
      </header>

      <!-- Trạng thái niêm phong đáp án (khi ca thi chưa đóng) -->
      <section
        v-if="!canViewAnswers"
        class="bg-[var(--color-warn-soft)] border border-[var(--color-warn-border)] rounded-sm p-6 space-y-2.5"
      >
        <div class="flex items-start gap-3">
          <svg aria-hidden="true" class="w-5 h-5 text-[var(--color-warn)] shrink-0 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
          </svg>
          <div class="space-y-1">
            <h2 class="text-base font-semibold text-[var(--color-ink)]">Đáp án chi tiết đang được niêm phong</h2>
            <p class="text-sm text-[var(--color-ink-2)] leading-relaxed">
              Để đảm bảo công bằng cho các thí sinh vẫn đang làm bài trong cùng ca thi, hệ thống sẽ tự động mở xem đáp án đúng sau khi ca thi kết thúc lúc
              <strong class="num text-[var(--color-ink)]">{{ formatDateTime(result.answersUnlockTime) }}</strong>.
            </p>
          </div>
        </div>
      </section>

      <!-- Chi tiết bài làm (Chỉ hiển thị đáp án đúng khi đã mở khóa) -->
      <section v-if="canViewAnswers && result.details?.length" class="space-y-4">
        <h2 class="font-editorial text-xl font-bold text-[var(--color-ink)]">Chi tiết đối chiếu bài làm</h2>

        <article
          v-for="(q, idx) in result.details"
          :key="q.questionId"
          class="dossier-sheet rounded-sm p-5 space-y-4"
        >
          <div class="flex items-start gap-3.5">
            <span
              class="shrink-0 w-7 h-7 rounded-sm flex items-center justify-center font-semibold text-xs num border"
              :class="q.isCorrect
                ? 'bg-[var(--color-ok-soft)] text-[var(--color-ok)] border-[var(--color-ok-border)]'
                : 'bg-[var(--color-bad-soft)] text-[var(--color-bad)] border-[var(--color-bad-border)]'"
            >
              {{ Number(idx) + 1 }}
            </span>
            <p class="font-medium text-[var(--color-ink)] text-sm sm:text-base leading-relaxed">{{ q.content }}</p>
          </div>

          <div v-if="q.imageUrl" class="pl-0 sm:pl-10">
            <img
              :src="resolveMediaUrl(q.imageUrl)"
              alt="Hình minh họa câu hỏi"
              class="max-h-64 rounded-sm border border-[var(--color-rule)] object-contain bg-[var(--color-paper)] p-1.5"
            />
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-2.5 pl-0 sm:pl-10">
            <div
              v-for="opt in parseOptions(q.optionsJSON)"
              :key="opt"
              class="p-3 border rounded-sm text-xs sm:text-sm flex items-center justify-between gap-2"
              :class="getOptionClass(q, opt)"
            >
              <span>{{ opt }}</span>
              <svg aria-hidden="true" v-if="isOptionCorrect(q, opt)" class="w-4 h-4 text-[var(--color-ok)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.2" d="M5 13l4 4L19 7" />
              </svg>
              <svg aria-hidden="true" v-else-if="isOptionSelectedWrong(q, opt)" class="w-4 h-4 text-[var(--color-bad)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </div>
          </div>
        </article>
      </section>

      <div class="pt-2 flex items-center justify-center">
        <router-link
          to="/student"
          class="dossier-btn-primary text-center font-medium px-6 py-2.5 rounded-sm text-sm cursor-pointer whitespace-nowrap"
        >
          Trở về danh sách kỳ thi
        </router-link>
      </div>
    </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'

const route = useRoute()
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
    return 'bg-[var(--color-ok-soft)] border-[var(--color-ok-border)] text-[var(--color-ink)] font-semibold'
  }
  if (isOptionSelectedWrong(q, opt)) {
    return 'bg-[var(--color-bad-soft)] border-[var(--color-bad-border)] text-[var(--color-bad)] font-semibold'
  }
  return 'bg-[var(--color-paper)] border-[var(--color-rule)] text-[var(--color-ink-2)]'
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
