<template>
  <div class="min-h-screen bg-zinc-50 text-zinc-900 p-4 md:p-8 font-sans selection:bg-blue-200">
    <div class="max-w-7xl mx-auto space-y-8">
      
      <!-- Header (Clean, left-aligned, premium feel) -->
      <header class="flex flex-col md:flex-row md:items-end justify-between gap-4 pb-6 border-b border-zinc-200">
        <div>
          <p class="text-sm font-medium tracking-widest text-zinc-500 uppercase mb-1">Cổng Quản Trị Hệ Thống</p>
          <h1 class="text-3xl md:text-4xl font-bold tracking-tight text-zinc-900">Dashboard Giám Thị</h1>
        </div>
        <div class="flex items-center gap-3">
          <button @click="exportCSV" class="inline-flex items-center justify-center px-4 py-2.5 text-sm font-semibold text-emerald-700 bg-emerald-50 border border-emerald-200 rounded-lg hover:bg-emerald-100 transition-colors shadow-sm">
            📥 Xuất CSV
          </button>
          <router-link to="/teacher/create-exam" class="inline-flex items-center justify-center px-4 py-2.5 text-sm font-semibold text-white bg-zinc-900 rounded-lg hover:bg-zinc-800 transition-colors shadow-sm">
            + Soạn đề thi mới
          </router-link>
          <button @click="logout" class="inline-flex items-center justify-center px-4 py-2.5 text-sm font-semibold text-zinc-700 bg-white border border-zinc-300 rounded-lg hover:bg-zinc-50 transition-colors shadow-sm">
            Đăng xuất
          </button>
        </div>
      </header>

      <!-- Bento Grid Layout -->
      <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
        
        <!-- Widget 1: Thống kê (Doughnut Chart) -->
        <div class="lg:col-span-1 bg-white p-6 rounded-2xl border border-zinc-200 shadow-sm flex flex-col">
          <h2 class="text-lg font-semibold tracking-tight mb-6 text-zinc-800">Tổng quan AI Giám sát</h2>
          <div class="flex-1 relative min-h-[280px] flex items-center justify-center">
            <Doughnut v-if="chartData.datasets[0].data.length" :data="chartData" :options="chartOptions" />
          </div>
        </div>

        <!-- Widget 2: Danh sách Đề thi (Mã PIN) -->
        <div class="lg:col-span-2 bg-white p-6 rounded-2xl border border-zinc-200 shadow-sm flex flex-col">
          <h2 class="text-lg font-semibold tracking-tight text-zinc-800 mb-6">Đề thi đã xuất bản</h2>
          
          <div v-if="exams.length === 0" class="flex-1 flex flex-col items-center justify-center text-zinc-400 py-12">
            <p>Chưa có đề thi nào.</p>
          </div>

          <div v-else class="space-y-4">
            <div v-for="exam in exams" :key="exam.id" class="flex justify-between items-center p-4 border border-zinc-100 bg-zinc-50 rounded-xl">
              <div>
                <h3 class="font-bold text-zinc-900">{{ exam.title }}</h3>
                <p class="text-sm text-zinc-500">{{ exam.questions?.length || 0 }} câu hỏi • {{ exam.durationMinutes }} phút</p>
              </div>
              <div class="text-center bg-white px-4 py-2 rounded-lg border border-zinc-200 shadow-sm">
                <p class="text-xs text-zinc-500 font-semibold mb-1 uppercase tracking-wider">Mã Phòng Thi</p>
                <p class="text-xl font-mono font-bold text-blue-600 tracking-widest">{{ exam.accessCode }}</p>
              </div>
            </div>
          </div>
        </div>

        <!-- Widget 3: Báo cáo gian lận gần đây (Chuyển xuống dưới hoặc ghép chung) -->
        <div class="lg:col-span-3 bg-white p-6 rounded-2xl border border-zinc-200 shadow-sm flex flex-col">
          <div class="flex justify-between items-center mb-6">
            <h2 class="text-lg font-semibold tracking-tight text-zinc-800 flex items-center gap-2">
              <span class="w-2 h-2 rounded-full bg-red-500 animate-pulse"></span>
              Nhật ký vi phạm (Camera AI)
            </h2>
            <button @click="fetchData" class="text-sm font-medium text-blue-600 hover:text-blue-700 transition-colors px-2 py-1 bg-blue-50 rounded-md">
              Làm mới dữ liệu
            </button>
          </div>

          <div v-if="logs.length === 0" class="flex flex-col items-center justify-center text-zinc-400 py-12">
            <svg class="w-12 h-12 mb-3 opacity-20" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
            <p>Hệ thống hoàn toàn trong sạch. Chưa ghi nhận vi phạm nào.</p>
          </div>

          <div v-else class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 xl:grid-cols-4 gap-4 overflow-y-auto max-h-[500px] pr-2 custom-scrollbar">
            <!-- Thẻ báo cáo phong cách Premium -->
            <div v-for="log in logs" :key="log.id" class="group relative overflow-hidden rounded-xl border border-zinc-200 bg-white transition-all hover:border-red-300 hover:shadow-md">
              <div class="aspect-video w-full bg-zinc-100 overflow-hidden relative">
                <!-- Fallback nếu không có ảnh -->
                <div class="absolute inset-0 flex items-center justify-center text-zinc-300" v-if="!log.snapshotUrl">
                  <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L28 20" /></svg>
                </div>
                <img v-if="log.snapshotUrl" :src="'http://localhost:5038' + log.snapshotUrl" class="w-full h-full object-cover filter mix-blend-multiply group-hover:mix-blend-normal transition-all duration-500 group-hover:scale-105" />
              </div>
              <div class="p-4 border-t border-zinc-100">
                <p class="font-semibold text-red-600 text-sm mb-1 uppercase tracking-wider">{{ log.cheatingType }}</p>
                <div class="flex justify-between items-center text-xs text-zinc-500 mt-2">
                  <span class="bg-zinc-100 px-2 py-1 rounded-md font-medium text-zinc-700">Ca thi: #{{ log.examSessionId }}</span>
                  <span>{{ new Date(log.createdAt).toLocaleTimeString('vi-VN') }}</span>
                </div>
              </div>
            </div>
          </div>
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

// Chart.js Setup
import { Chart as ChartJS, ArcElement, Tooltip, Legend } from 'chart.js'
import { Doughnut } from 'vue-chartjs'
ChartJS.register(ArcElement, Tooltip, Legend)

const toast = useToast()
const auth = useAuthStore()
const router = useRouter()
const logs = ref<any[]>([])
const exams = ref<any[]>([])

// Dữ liệu Chart
const chartData = ref({
  labels: ['Bình thường', 'Vi phạm quy chế'],
  datasets: [{
    data: [],
    backgroundColor: ['#27272a', '#ef4444'], // Zinc-900, Red-500
    borderWidth: 0,
    hoverOffset: 4
  }]
})

const chartOptions = {
  responsive: true,
  maintainAspectRatio: false,
  cutout: '75%',
  plugins: {
    legend: { 
      position: 'bottom' as const, 
      labels: { usePointStyle: true, padding: 20, font: { family: 'inherit', size: 13 } } 
    },
    tooltip: {
      backgroundColor: 'rgba(24, 24, 27, 0.9)',
      padding: 12,
      titleFont: { size: 14, family: 'inherit' },
      bodyFont: { size: 13, family: 'inherit' },
      cornerRadius: 8,
      displayColors: false
    }
  }
}

const fetchData = async () => {
  try {
    const resLogs = await api.get('/CheatingLog')
    logs.value = resLogs.data
    
    const resExams = await api.get('/Exam')
    exams.value = resExams.data
    
    // Tạo Mock Data cho biểu đồ dựa trên số lượng vi phạm
    const cheatCount = logs.value.length
    const normalCount = cheatCount === 0 ? 100 : Math.max(50, cheatCount * 3)
    
    chartData.value.datasets[0].data = [normalCount, cheatCount]
    
  } catch (error) {
    toast.error("Không thể tải dữ liệu từ máy chủ.")
  }
}

onMounted(() => {
  fetchData()
})

const exportCSV = () => {
  if (logs.value.length === 0) return toast.warning("Không có dữ liệu để xuất!")
  
  const headers = ["ID", "Ca Thi", "Loai Vi Pham", "Thoi Gian"]
  const rows = logs.value.map(log => [
    log.id,
    log.examSessionId,
    `"${log.cheatingType}"`,
    `"${new Date(log.createdAt).toLocaleString('vi-VN')}"`
  ])
  
  const csvContent = "data:text/csv;charset=utf-8,\uFEFF" 
    + headers.join(",") + "\n"
    + rows.map(e => e.join(",")).join("\n")
    
  const encodedUri = encodeURI(csvContent)
  const link = document.createElement("a")
  link.setAttribute("href", encodedUri)
  link.setAttribute("download", "BaoCao_ViPham.csv")
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  toast.success("Đã tải xuống báo cáo CSV!")
}

const logout = () => {
  auth.logout()
  router.push('/login')
}
</script>

<style scoped>
.custom-scrollbar::-webkit-scrollbar { width: 6px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background-color: #e4e4e7; border-radius: 20px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background-color: #d4d4d8; }
</style>
