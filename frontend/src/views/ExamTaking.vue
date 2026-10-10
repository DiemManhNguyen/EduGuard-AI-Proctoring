<template>
  <div v-if="!hasStarted" class="min-h-screen flex items-center justify-center bg-gray-100 p-4">
    <div class="bg-white p-8 rounded-lg shadow-lg max-w-md text-center border-t-8 border-red-600">
      <h2 class="text-2xl font-bold text-gray-800 mb-4">⚠️ Nội quy phòng thi</h2>
      <ul class="text-left text-gray-700 mb-6 space-y-3 font-medium">
        <li class="flex items-center gap-2">📺 Hệ thống sẽ tự động bật <b>Toàn màn hình</b>.</li>
        <li class="flex items-center gap-2">🚫 <b>Cấm</b> sao chép, bôi đen hoặc dán tài liệu.</li>
        <li class="flex items-center gap-2">🌐 <b>Không được</b> chuyển Tab hoặc thu nhỏ trình duyệt.</li>
        <li class="flex items-center gap-2">🤖 <b>Camera AI</b> sẽ giám sát khuôn mặt liên tục.</li>
      </ul>
      <p class="text-sm text-red-500 mb-6 italic">* Mọi hành vi vi phạm sẽ được hệ thống chụp lại và gửi cho Giám thị.</p>
      
      <div v-if="isLoadingExam" class="text-blue-500 font-bold mb-4">Đang tải đề thi từ CSDL...</div>
      <button v-else @click="startExamProcess" class="bg-blue-600 text-white px-6 py-3 rounded-lg font-bold hover:bg-blue-700 w-full shadow-lg hover:shadow-xl transition-all uppercase">
        Tôi đã hiểu & Bắt đầu làm bài
      </button>
    </div>
  </div>

  <div v-else class="p-8 max-w-6xl mx-auto flex gap-6" 
       @contextmenu.prevent 
       @copy.prevent 
       @paste.prevent 
       @selectstart.prevent>
       
    <div class="flex-1 select-none">
      <div class="flex justify-between items-center mb-6 bg-white p-4 rounded-lg shadow sticky top-0 z-50">
        <h1 class="text-2xl font-bold text-gray-800">{{ examData?.title || 'Đang làm bài thi...' }}</h1>
        <div class="text-xl font-mono px-4 py-2 rounded-lg font-bold"
             :class="timeLeft < 300 ? 'bg-red-100 text-red-600 animate-pulse' : 'bg-gray-100 text-gray-800'">
          ⏳ {{ formatTime(timeLeft) }}
        </div>
        <button @click="submitExam" class="bg-green-600 text-white px-6 py-2 rounded font-bold hover:bg-green-700 shadow">
          Nộp bài ngay
        </button>
      </div>

      <div class="space-y-6">
        <!-- Render danh sách Câu hỏi động từ DB -->
        <div v-for="(q, index) in questions" :key="q.id" class="bg-white p-6 rounded-lg shadow border border-gray-100">
          <h3 class="font-bold text-lg mb-4">Câu {{ index + 1 }}: {{ q.content }}</h3>
          <div class="space-y-2">
            <!-- Render danh sách Option (A,B,C,D) động từ mảng đã JSON.parse -->
            <label v-for="(opt, optIdx) in q.parsedOptions" :key="optIdx" class="flex items-center space-x-3 cursor-pointer p-3 hover:bg-blue-50 rounded border transition-colors">
              <input type="radio" :name="'question_' + q.id" :value="['A','B','C','D'][optIdx]" v-model="answers[q.id]" class="form-radio h-5 w-5 text-blue-600">
              <span>{{ opt }}</span>
            </label>
          </div>
        </div>
      </div>
    </div>

    <!-- Cột Phải: AI Camera Giám Sát (Giữ nguyên logic bảo mật) -->
    <div class="w-80 flex flex-col gap-4">
      <div class="bg-white p-4 rounded-lg shadow sticky top-0">
        <h3 class="font-bold text-lg mb-2 text-center text-red-600 flex items-center justify-center gap-2">
          <span class="animate-pulse">🔴</span> Giám sát AI
        </h3>
        
        <div class="relative rounded-lg overflow-hidden bg-black border-4 border-gray-200 aspect-video">
          <video ref="videoRef" autoplay muted playsinline class="w-full h-full object-cover"></video>
          <canvas ref="canvasRef" class="absolute top-0 left-0 w-full h-full object-cover"></canvas>
        </div>

        <div class="mt-4 p-3 rounded text-center font-bold" 
             :class="isCheating ? 'bg-red-100 text-red-600 animate-pulse' : 'bg-green-100 text-green-600'">
          {{ statusMessage }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import * as faceapi from 'face-api.js'
import api from '../api/axios'

const router = useRouter()
const route = useRoute()
const examId = route.params.id

const hasStarted = ref(false)
const isLoadingExam = ref(true)

// Dữ liệu Đề thi thật
const examData = ref<any>(null)
const questions = ref<any[]>([])
const answers = ref<Record<number, string>>({}) // Lưu bài làm { [questionId]: "A" }

// Timer
const timeLeft = ref(60 * 60)
let timer: number

// AI Refs
const videoRef = ref<HTMLVideoElement | null>(null)
const canvasRef = ref<HTMLCanvasElement | null>(null)
const isCheating = ref(false)
const statusMessage = ref('Đang khởi động AI...')
let faceDetectionInterval: number
let lastLogTime = 0

// Tải đề thi từ Backend
onMounted(async () => {
  try {
    const res = await api.get(`/Exam/${examId}`)
    examData.value = res.data
    // Dữ liệu optionsJSON đang ở dạng chuỗi "["A..."]" cần Parse ra mảng
    questions.value = res.data.questions.map((q: any) => ({
      ...q,
      parsedOptions: JSON.parse(q.optionsJSON)
    }))
    timeLeft.value = examData.value.durationMinutes * 60
  } catch (err) {
    alert("Không thể tải đề thi hoặc đề thi không tồn tại!")
    router.push('/student')
  } finally {
    isLoadingExam.value = false
  }

  document.addEventListener('visibilitychange', handleVisibilityChange)
  document.addEventListener('fullscreenchange', handleFullscreenChange)
})

const handleVisibilityChange = () => {
  if (document.hidden && hasStarted.value) {
    alert('CẢNH BÁO: Bạn vừa chuyển Tab hoặc thu nhỏ trình duyệt! Hành vi này đã được ghi lại.')
    logCheating('Chuyển Tab / Thu nhỏ trình duyệt')
  }
}

const handleFullscreenChange = () => {
  if (!document.fullscreenElement && hasStarted.value) {
    alert('CẢNH BÁO: Bạn vừa thoát chế độ toàn màn hình! Vui lòng quay lại ngay lập tức.')
    logCheating('Thoát Toàn màn hình')
  }
}

onUnmounted(() => {
  document.removeEventListener('visibilitychange', handleVisibilityChange)
  document.removeEventListener('fullscreenchange', handleFullscreenChange)
  clearInterval(timer)
  clearInterval(faceDetectionInterval)
  if (videoRef.value && videoRef.value.srcObject) {
    const stream = videoRef.value.srcObject as MediaStream
    stream.getTracks().forEach(track => track.stop())
  }
})

// Lưu ID của phiên thi để gửi log gian lận chính xác
let currentSessionId = 0

const startExamProcess = async () => {
  try {
    await document.documentElement.requestFullscreen()
  } catch (e) {
    console.warn("Trình duyệt không hỗ trợ Fullscreen:", e)
  }
  
  hasStarted.value = true

  // Gọi API để tạo Phiên thi mới (Tránh làm lại nhiều lần)
  try {
    const res = await api.post(`/ExamSession/start/${examId}`)
    currentSessionId = res.data.id
  } catch (err) {
    console.log("Đã bắt đầu phiên thi trước đó")
  }

  timer = setInterval(() => {
    if (timeLeft.value > 0) timeLeft.value--
    else submitExam()
  }, 1000)

  await startAI()
}

const startAI = async () => {
  try {
    await faceapi.nets.tinyFaceDetector.loadFromUri('/models')
    const stream = await navigator.mediaDevices.getUserMedia({ video: true })
    if (videoRef.value) {
      videoRef.value.srcObject = stream
      videoRef.value.onplay = () => {
        statusMessage.value = 'Hệ thống giám sát bình thường'
        detectFaces()
      }
    }
  } catch (err) {
    statusMessage.value = 'Vui lòng cho phép truy cập Camera!'
  }
}

const detectFaces = () => {
  if (!videoRef.value || !canvasRef.value) return
  const displaySize = { width: videoRef.value.clientWidth, height: videoRef.value.clientHeight }
  faceapi.matchDimensions(canvasRef.value, displaySize)

  faceDetectionInterval = setInterval(async () => {
    if (!videoRef.value || !canvasRef.value) return
    const detections = await faceapi.detectAllFaces(videoRef.value, new faceapi.TinyFaceDetectorOptions())
    const resizedDetections = faceapi.resizeResults(detections, displaySize)
    canvasRef.value.getContext('2d')?.clearRect(0, 0, canvasRef.value.width, canvasRef.value.height)
    faceapi.draw.drawDetections(canvasRef.value, resizedDetections)

    let cheatType = ''
    if (detections.length === 0) cheatType = 'Không thấy khuôn mặt'
    else if (detections.length > 1) cheatType = 'Phát hiện nhiều người'

    if (cheatType) {
      isCheating.value = true
      statusMessage.value = `⚠️ CẢNH BÁO: ${cheatType}!`
      logCheating(cheatType)
    } else {
      isCheating.value = false
      statusMessage.value = 'Hệ thống giám sát bình thường'
    }
  }, 1000)
}

const logCheating = async (type: string) => {
  const now = Date.now()
  if (now - lastLogTime < 5000) return
  lastLogTime = now
  
  if (currentSessionId === 0) return // Chưa có session thì không log

  let base64Image = ''
  if (videoRef.value) {
    const tempCanvas = document.createElement('canvas')
    tempCanvas.width = videoRef.value.videoWidth
    tempCanvas.height = videoRef.value.videoHeight
    const ctx = tempCanvas.getContext('2d')
    ctx?.drawImage(videoRef.value, 0, 0, tempCanvas.width, tempCanvas.height)
    base64Image = tempCanvas.toDataURL('image/jpeg', 0.8)
  }

  try {
    await api.post('/CheatingLog', {
      ExamSessionId: currentSessionId, // Lấy đúng ID của Phiên thi
      CheatingType: type,
      Base64Image: base64Image
    })
  } catch (e) {
    console.error(e)
  }
}

const submitExam = async () => {
  clearInterval(timer)
  
  try {
    // Gọi API Chấm điểm tự động
    const res = await api.post('/ExamSession/submit', {
      examId: parseInt(examId.toString()),
      answers: answers.value
    })
    alert(`Đã nộp bài thành công! Hệ thống tự động chấm điểm của bạn là: ${res.data.score}`)
  } catch (err) {
    alert("Đã nộp bài (hoặc bạn đã nộp trước đó)!")
  }

  if (document.fullscreenElement) document.exitFullscreen()
  router.push('/student')
}
</script>
