<template>
  <MainLayout>
    <div v-if="loading" class="flex justify-center items-center py-20">
      <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-zinc-900"></div>
    </div>

    <div v-else-if="result" class="max-w-4xl mx-auto w-full">
      <!-- Header / Score Summary -->
      <header class="bg-white border border-zinc-200 rounded-xl p-8 text-center mb-8 shadow-sm relative">
        <button @click="$router.back()" class="absolute top-6 left-6 text-sm font-semibold text-zinc-500 hover:text-zinc-900 transition-colors border border-zinc-200 px-3 py-1.5 rounded-md bg-white shadow-sm hidden md:block">
          &larr; Quay lại
        </button>
        <h1 class="text-3xl font-bold tracking-tight text-zinc-900 mb-2">{{ result.examTitle }}</h1>
        <p class="text-zinc-500 mb-8">Nộp lúc: {{ new Date(result.submitTime).toLocaleString('vi-VN') }}</p>
        
        <div class="flex flex-col md:flex-row items-center justify-center gap-8 md:gap-16">
          <div class="text-center">
            <p class="text-sm font-semibold text-zinc-400 uppercase tracking-widest mb-1">Tổng điểm</p>
            <p class="text-5xl font-bold text-zinc-900">{{ result.totalScore }}</p>
          </div>
          
          <div class="h-16 w-px bg-zinc-200 hidden md:block"></div>
          
          <div class="text-center">
            <p class="text-sm font-semibold text-zinc-400 uppercase tracking-widest mb-1">Số câu đúng</p>
            <p class="text-5xl font-bold text-emerald-600">
              {{ correctCount }}<span class="text-2xl text-zinc-400">/{{ result.details.length }}</span>
            </p>
          </div>
        </div>
      </header>

      <!-- Detailed Review -->
      <div class="space-y-6">
        <h2 class="text-xl font-bold tracking-tight text-zinc-900 mb-4">Chi tiết bài làm</h2>
        
        <div v-for="(q, idx) in result.details" :key="q.questionId" class="bg-white border border-zinc-200 rounded-xl p-6 shadow-sm">
          <div class="flex items-start gap-4 mb-4">
            <span 
              class="flex-shrink-0 w-8 h-8 rounded-full flex items-center justify-center font-bold text-white text-sm"
              :class="q.isCorrect ? 'bg-emerald-500' : 'bg-red-500'"
            >
              {{ Number(idx) + 1 }}
            </span>
            <p class="font-medium text-zinc-900 text-lg leading-relaxed">{{ q.content }}</p>
          </div>
          
          <div class="grid grid-cols-1 md:grid-cols-2 gap-3 pl-12">
            <div 
              v-for="opt in JSON.parse(q.optionsJSON)" 
              :key="opt"
              class="p-3 border rounded-lg text-sm transition-colors flex items-center justify-between"
              :class="getOptionClass(q, opt)"
            >
              <span>{{ opt }}</span>
              <!-- Icons for clarity -->
              <svg v-if="isOptionCorrect(q, opt)" class="w-5 h-5 text-emerald-600" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" /></svg>
              <svg v-else-if="isOptionSelectedWrong(q, opt)" class="w-5 h-5 text-red-600" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
            </div>
          </div>
        </div>
      </div>
      
      <div class="mt-8 flex flex-col sm:flex-row items-center justify-center gap-3">
        <router-link to="/student" class="w-full sm:w-auto text-center bg-zinc-900 text-white font-medium px-8 py-3 rounded-xl hover:bg-zinc-800 transition-colors shadow-sm">
          Trở về Bảng điều khiển
        </router-link>
        <button 
          v-if="result?.examId"
          @click="retakeExam" 
          class="w-full sm:w-auto text-center bg-white border border-zinc-300 text-zinc-800 hover:bg-zinc-50 font-medium px-6 py-3 rounded-xl transition-colors shadow-xs cursor-pointer"
        >
          Thi lại bài này (Thử nghiệm)
        </button>
      </div>
    </div>
  </MainLayout>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import api from '../api/axios'
import MainLayout from '../components/MainLayout.vue'
import { useToast } from 'vue-toastification'

const route = useRoute()
const router = useRouter()
const toast = useToast()
const loading = ref(true)
const result = ref<any>(null)

const retakeExam = async () => {
  if (!result.value?.examId) return
  if (!confirm('Bạn có chắc muốn làm lại bài thi này? Kết quả lần thi này sẽ được đặt lại để bạn làm lại từ đầu.')) return

  try {
    await api.post(`/ExamSession/reset/${result.value.examId}`)
    localStorage.removeItem(`exam_answers_${result.value.examId}`)
    localStorage.removeItem(`exam_flags_${result.value.examId}`)
    toast.success('Đã đặt lại bài thi thành công!')
    router.push(`/exam/${result.value.examId}`)
  } catch (err: any) {
    toast.error('Lỗi khi đặt lại bài thi: ' + (err.response?.data?.message || err.message))
  }
}

const correctCount = computed(() => {
  if (!result.value) return 0
  return result.value.details.filter((d: any) => d.isCorrect).length
})

const getOptionPrefix = (optStr: string) => optStr.charAt(0)

const isOptionCorrect = (q: any, opt: string) => {
  return getOptionPrefix(opt) === q.correctAnswer
}

const isOptionSelectedWrong = (q: any, opt: string) => {
  return !q.isCorrect && getOptionPrefix(opt) === q.selectedOption
}

const getOptionClass = (q: any, opt: string) => {
  const isCorrectOpt = isOptionCorrect(q, opt)
  const isSelectedOpt = getOptionPrefix(opt) === q.selectedOption

  if (isCorrectOpt) {
    return 'bg-emerald-50 border-emerald-200 text-emerald-800 font-bold'
  }
  
  if (isSelectedOpt && !q.isCorrect) {
    return 'bg-red-50 border-red-200 text-red-800 font-bold'
  }
  
  return 'bg-zinc-50 border-zinc-200 text-zinc-600 opacity-70'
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
