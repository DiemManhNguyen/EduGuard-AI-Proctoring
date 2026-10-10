<template>
  <div class="min-h-screen bg-zinc-50 text-zinc-900 p-4 md:p-8 font-sans selection:bg-blue-200">
    <div class="max-w-4xl mx-auto space-y-8">
      
      <header class="flex justify-between items-end pb-6 border-b border-zinc-200">
        <div>
          <p class="text-sm font-medium tracking-widest text-zinc-500 uppercase mb-1">Công cụ Giáo viên</p>
          <h1 class="text-3xl md:text-4xl font-bold tracking-tight">Soạn đề thi mới</h1>
        </div>
        <router-link to="/teacher" class="text-sm font-semibold text-zinc-500 hover:text-zinc-900 transition-colors border border-zinc-200 px-4 py-2 rounded-lg bg-white shadow-sm">
          &larr; Quay lại
        </router-link>
      </header>

      <!-- Form Info -->
      <section class="bg-white p-6 md:p-8 rounded-2xl border border-zinc-200 shadow-sm">
        <h2 class="text-lg font-semibold tracking-tight mb-6 flex items-center gap-2">
          <span class="bg-zinc-100 text-zinc-700 px-2 py-0.5 rounded text-sm">1</span> 
          Cấu hình cơ bản
        </h2>
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
          <div class="md:col-span-2">
            <label class="block text-sm font-medium text-zinc-700 mb-2">Tên kỳ thi</label>
            <input v-model="exam.title" type="text" class="w-full border border-zinc-200 p-3.5 rounded-xl focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors" placeholder="VD: Bài kiểm tra 15 phút...">
          </div>
          <div>
            <label class="block text-sm font-medium text-zinc-700 mb-2">Thời gian (Phút)</label>
            <input v-model="exam.durationMinutes" type="number" class="w-full border border-zinc-200 p-3.5 rounded-xl focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors">
          </div>
        </div>
      </section>

      <!-- Questions -->
      <section class="bg-white p-6 md:p-8 rounded-2xl border border-zinc-200 shadow-sm">
        <div class="flex justify-between items-center mb-6 border-b border-zinc-100 pb-4">
          <h2 class="text-lg font-semibold tracking-tight flex items-center gap-2">
            <span class="bg-zinc-100 text-zinc-700 px-2 py-0.5 rounded text-sm">2</span>
            Ngân hàng câu hỏi ({{ questions.length }})
          </h2>
          <button @click="addEmptyQuestion" class="text-sm font-semibold text-blue-600 bg-blue-50 px-3 py-1.5 rounded-lg hover:bg-blue-100 transition-colors">
            + Thêm câu hỏi
          </button>
        </div>

        <div class="space-y-6">
          <div v-for="(q, index) in questions" :key="index" class="relative bg-zinc-50 border border-zinc-200 rounded-xl p-6 group transition-all hover:border-zinc-300">
            <button @click="removeQuestion(index)" class="absolute top-4 right-4 text-xs font-semibold text-red-500 bg-red-50 px-2 py-1 rounded hover:bg-red-100 transition-colors opacity-0 group-hover:opacity-100">
              Xóa câu này
            </button>
            
            <label class="block text-sm font-bold text-zinc-800 mb-2">Câu {{ index + 1 }}</label>
            <textarea v-model="q.content" class="w-full bg-white border border-zinc-200 p-3 rounded-lg mb-4 focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors" rows="2" placeholder="Nội dung câu hỏi..."></textarea>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
              <div v-for="opt in ['A', 'B', 'C', 'D']" :key="opt" class="flex items-center gap-3 bg-white border border-zinc-200 p-2.5 rounded-lg focus-within:border-zinc-500 transition-colors">
                <input type="radio" :name="'correct_' + index" :value="opt" v-model="q.correctAnswer" class="w-4 h-4 text-zinc-900 focus:ring-zinc-900 cursor-pointer">
                <span class="font-bold text-zinc-500 text-sm w-4">{{ opt }}</span> 
                <input v-model="q['opt' + opt]" type="text" class="flex-1 bg-transparent border-none focus:outline-none text-sm text-zinc-800" :placeholder="'Nội dung đáp án ' + opt">
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- Submit -->
      <button @click="saveExam" :disabled="isSaving" class="w-full bg-zinc-900 text-white font-bold py-4 rounded-xl hover:bg-zinc-800 disabled:bg-zinc-400 transition-all active:scale-95 shadow-lg flex justify-center items-center gap-2 text-lg">
        <svg v-if="isSaving" class="animate-spin h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
        </svg>
        {{ isSaving ? 'Đang lưu...' : 'Xuất bản Đề Thi' }}
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import api from '../api/axios'
import { useToast } from 'vue-toastification'

const router = useRouter()
const toast = useToast()
const isSaving = ref(false)

const exam = ref({
  title: '',
  durationMinutes: 60,
  startTime: new Date().toISOString(),
  endTime: new Date(new Date().getTime() + 7 * 24 * 60 * 60 * 1000).toISOString(),
})

const questions = ref([
  { content: '', optA: '', optB: '', optC: '', optD: '', correctAnswer: 'A' }
])

const addEmptyQuestion = () => {
  questions.value.push({ content: '', optA: '', optB: '', optC: '', optD: '', correctAnswer: 'A' })
}

const removeQuestion = (idx: number) => {
  if (questions.value.length === 1) return toast.warning('Phải có ít nhất 1 câu hỏi!')
  questions.value.splice(idx, 1)
}

const saveExam = async () => {
  if (!exam.value.title.trim()) return toast.error('Vui lòng nhập tên kỳ thi!')
  
  for (let i = 0; i < questions.value.length; i++) {
    const q = questions.value[i]
    if (!q.content || !q.optA || !q.optB) {
      return toast.error(`Câu hỏi ${i + 1} chưa điền đủ nội dung!`)
    }
  }
  
  isSaving.value = true
  try {
    const examRes = await api.post('/Exam', {
      title: exam.value.title,
      description: 'Bài thi tự động sinh từ hệ thống',
      startTime: exam.value.startTime,
      endTime: exam.value.endTime,
      durationMinutes: exam.value.durationMinutes
    })
    
    const newExamId = examRes.data.id

    for (const q of questions.value) {
      const optionsArray = [`A. ${q.optA}`, `B. ${q.optB}`, `C. ${q.optC}`, `D. ${q.optD}`]
      await api.post('/Question', {
        examId: newExamId,
        content: q.content,
        optionsJSON: JSON.stringify(optionsArray.filter(o => o.length > 3)),
        correctAnswer: q.correctAnswer,
        points: 1
      })
    }

    toast.success('Đã xuất bản đề thi thành công!')
    router.push('/teacher')
  } catch (err) {
    toast.error('Có lỗi xảy ra trong quá trình lưu đề thi')
  } finally {
    isSaving.value = false
  }
}
</script>
