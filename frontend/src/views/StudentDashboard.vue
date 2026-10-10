<template>
  <div class="min-h-screen bg-zinc-50 text-zinc-900 p-4 md:p-8 font-sans selection:bg-blue-200">
    <div class="max-w-7xl mx-auto space-y-8">
      
      <!-- Header -->
      <header class="flex flex-col md:flex-row md:items-end justify-between gap-4 pb-6 border-b border-zinc-200">
        <div>
          <p class="text-sm font-medium tracking-widest text-zinc-500 uppercase mb-1">Cổng Thí Sinh</p>
          <h1 class="text-3xl md:text-4xl font-bold tracking-tight text-zinc-900">Kỳ thi của bạn</h1>
        </div>
        <div class="flex items-center gap-3">
          <button @click="fetchExams" class="inline-flex items-center justify-center px-4 py-2.5 text-sm font-semibold text-zinc-700 bg-white border border-zinc-300 rounded-lg hover:bg-zinc-50 transition-colors shadow-sm">
            Làm mới
          </button>
          <button @click="logout" class="inline-flex items-center justify-center px-4 py-2.5 text-sm font-semibold text-white bg-red-600 rounded-lg hover:bg-red-700 transition-colors shadow-sm">
            Đăng xuất
          </button>
        </div>
      </header>

      <!-- Join Exam Bar -->
      <div class="bg-white p-6 rounded-2xl border border-zinc-200 shadow-sm flex flex-col md:flex-row gap-4 items-center">
        <div class="flex-1 w-full">
          <label class="block text-sm font-medium text-zinc-700 mb-1">Tham gia phòng thi mới</label>
          <input v-model="accessCode" type="text" placeholder="Nhập mã PIN 6 số..." class="w-full border border-zinc-200 p-3 rounded-lg focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 font-mono text-lg tracking-widest transition-colors">
        </div>
        <button @click="joinExam" class="w-full md:w-auto bg-zinc-900 text-white font-semibold py-3 px-8 rounded-lg hover:bg-zinc-800 transition-colors shadow-sm self-end">
          Vào phòng
        </button>
      </div>

      <!-- Empty State -->
      <div v-if="exams.length === 0" class="flex flex-col items-center justify-center py-20 bg-white border border-zinc-200 rounded-2xl shadow-sm">
        <svg class="w-16 h-16 text-zinc-300 mb-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" /></svg>
        <p class="text-zinc-500 font-medium">Bạn chưa tham gia kỳ thi nào.</p>
        <p class="text-zinc-400 text-sm mt-1">Hãy xin Giám thị mã PIN và nhập vào ô phía trên.</p>
      </div>

      <!-- Exams Grid -->
      <div v-else class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-6">
        <div v-for="exam in exams" :key="exam.id" class="group bg-white border border-zinc-200 rounded-2xl p-6 hover:shadow-md transition-all flex flex-col justify-between hover:border-zinc-300">
          <div>
            <div class="flex justify-between items-start mb-4">
              <h3 class="text-xl font-bold tracking-tight text-zinc-900">{{ exam.title }}</h3>
              <span class="bg-green-100 text-green-700 text-xs font-bold px-3 py-1.5 rounded-md animate-pulse">Đang mở</span>
            </div>
            <p class="text-zinc-500 text-sm mb-6 leading-relaxed">{{ exam.description }}</p>
            <div class="flex items-center gap-6 text-sm font-medium text-zinc-700 mb-8">
              <span class="flex items-center gap-1">
                <svg class="w-4 h-4 text-zinc-400" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
                {{ exam.durationMinutes }} Phút
              </span>
              <span class="flex items-center gap-1">
                <svg class="w-4 h-4 text-zinc-400" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 16H6a2 2 0 01-2-2V6a2 2 0 012-2h8a2 2 0 012 2v2m-6 12h8a2 2 0 002-2v-8a2 2 0 00-2-2h-8a2 2 0 00-2 2v8a2 2 0 002 2z" /></svg>
                {{ exam.questions?.length || 0 }} Câu
              </span>
            </div>
          </div>
          <router-link :to="'/exam/' + exam.id" class="block w-full text-center bg-zinc-900 text-white font-semibold py-3.5 rounded-xl group-hover:bg-zinc-800 transition-colors shadow-sm">
            Bắt đầu làm bài
          </router-link>
        </div>
      </div>
      
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import api from '../api/axios'
import { useToast } from 'vue-toastification'

const auth = useAuthStore()
const router = useRouter()
const toast = useToast()
const exams = ref<any[]>([])
const accessCode = ref('')

const joinExam = async () => {
  if (!accessCode.value.trim()) return toast.warning('Vui lòng nhập mã phòng thi!')
  try {
    await api.post('/Exam/join', { accessCode: accessCode.value })
    toast.success('Đã tham gia phòng thi thành công!')
    accessCode.value = ''
    fetchExams()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Mã phòng thi không đúng!')
  }
}

const fetchExams = async () => {
  try {
    const res = await api.get('/Exam')
    exams.value = res.data
    toast.success("Đã làm mới danh sách đề thi")
  } catch (err) {
    toast.error('Lỗi tải danh sách kỳ thi')
  }
}

onMounted(() => {
  fetchExams()
})

const logout = () => {
  auth.logout()
  router.push('/login')
}
</script>
