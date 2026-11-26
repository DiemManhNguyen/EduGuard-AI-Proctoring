<template>
    <div class="max-w-4xl mx-auto space-y-6">
      
      <!-- Action Bar (Hidden when printing) -->
      <div class="print:hidden flex items-center justify-between bg-white p-4 rounded-2xl border border-zinc-200 shadow-sm">
        <button 
          @click="$router.back()"
          class="text-xs font-bold text-zinc-600 hover:text-zinc-900 transition-colors flex items-center gap-1.5 cursor-pointer"
        >
          &larr; Quay lại danh sách
        </button>

        <div class="flex items-center gap-3">
          <button 
            @click="printReport"
            class="px-5 py-2.5 bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs rounded-xl transition-colors shadow-sm flex items-center gap-2 cursor-pointer"
          >
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z" />
            </svg>
            In biên bản / Xuất PDF (A4)
          </button>
        </div>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="flex justify-center items-center py-24 bg-white rounded-2xl border border-zinc-200">
        <div class="animate-spin rounded-full h-8 w-8 border-b-2 border-zinc-900"></div>
      </div>

      <!-- Printable Incident Report Sheet -->
      <div v-else-if="reportData" class="bg-white p-8 sm:p-12 rounded-2xl border border-zinc-300 shadow-sm text-zinc-900 font-serif print:border-none print:shadow-none print:p-0 print:m-0">
        
        <!-- National Header -->
        <div class="grid grid-cols-2 gap-4 pb-6 border-b-2 border-zinc-900 text-center font-sans">
          <div>
            <p class="font-bold text-xs uppercase tracking-wider">HỘI ĐỒNG THI TRỰC TUYẾN EDUGUARD</p>
            <p class="font-bold text-sm text-zinc-800">BAN GIÁM SÁT KHẢO THÍ AI</p>
            <p class="text-[11px] text-zinc-600 font-mono mt-1">Số: {{ reportData.sessionId }}/BB-XLSV-2026</p>
          </div>

          <div>
            <p class="font-bold text-xs uppercase tracking-wider">CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</p>
            <p class="font-bold text-xs underline decoration-zinc-800 decoration-1 underline-offset-4">Độc lập - Tự do - Hạnh phúc</p>
            <p class="text-[11px] text-zinc-600 italic mt-1 font-serif">
              Hà Nội, ngày {{ currentDate.getDate() }} tháng {{ currentDate.getMonth() + 1 }} năm {{ currentDate.getFullYear() }}
            </p>
          </div>
        </div>

        <!-- Document Title -->
        <div class="text-center py-6 font-sans">
          <h1 class="text-xl sm:text-2xl font-black uppercase tracking-tight text-zinc-900">
            BIÊN BẢN XÁC NHẬN SỰ VỤ VI PHẠM QUY CHẾ THI
          </h1>
          <p class="text-xs text-zinc-600 mt-1 italic font-serif">
            (Được hệ thống giám sát tự động AI và Giám thị phòng thi lập tại thời điểm diễn ra kỳ thi)
          </p>
        </div>

        <!-- Section 1: Exam & Proctor Info -->
        <div class="space-y-4 text-xs font-sans">
          <div class="bg-zinc-50 p-4 rounded-xl border border-zinc-200 space-y-2">
            <h2 class="font-bold text-zinc-900 uppercase text-[11px] tracking-wider mb-2">I. THÔNG TIN PHÒNG THI & CÁN BỘ GIÁM THỊ</h2>
            <div class="grid grid-cols-1 sm:grid-cols-2 gap-2">
              <p><span class="font-bold">Đề thi / Học phần:</span> {{ reportData.examTitle }}</p>
              <p><span class="font-bold">Mã PIN phòng thi:</span> <span class="font-mono font-bold">{{ reportData.accessCode }}</span></p>
              <p><span class="font-bold">Thời gian làm bài:</span> {{ reportData.examDuration }} phút</p>
              <p><span class="font-bold">Cán bộ giám thị lập biên bản:</span> {{ reportData.teacherName }}</p>
            </div>
          </div>

          <!-- Section 2: Student Info & Dual-Proof Identity Verification (Chống Thi Hộ) -->
          <div class="bg-zinc-50 p-4 rounded-xl border border-zinc-200">
            <h2 class="font-bold text-zinc-900 uppercase text-[11px] tracking-wider mb-2">
              II. THÔNG TIN THÍ SINH & ĐỐI SOÁT DANH TÍNH CHỐNG THI HỘ
            </h2>
            <div class="flex flex-col lg:flex-row items-start gap-4">
              <div class="grid grid-cols-1 sm:grid-cols-2 gap-2 flex-1 text-xs">
                <p><span class="font-bold">Họ và tên thí sinh:</span> <span class="text-sm font-black text-zinc-900">{{ reportData.student.fullName }}</span></p>
                <p><span class="font-bold">Mã số SV / Tài khoản:</span> <span class="font-mono font-bold">{{ reportData.student.username }}</span></p>
                <p><span class="font-bold">Thời gian bắt đầu làm bài:</span> {{ formatDateTime(reportData.session.startTime) }}</p>
                <p><span class="font-bold">Tình trạng phiên thi:</span> 
                  <span class="font-bold" :class="reportData.session.status === 'Banned' ? 'text-red-700' : 'text-zinc-800'">
                    {{ reportData.session.status === 'Banned' ? 'Đã bị đình chỉ thi' : 'Đã nộp bài' }}
                  </span>
                  ({{ reportData.session.totalScore }} điểm)
                </p>
                <div class="col-span-1 sm:col-span-2 p-2.5 bg-white rounded-lg border border-zinc-300 text-[11px] leading-relaxed text-zinc-600">
                  <span class="font-bold text-zinc-900">Quy chuẩn đối soát danh tính:</span> Hai ảnh chân dung dưới đây được Hội đồng khảo thí sử dụng để xác minh tính chính chủ của thí sinh dự thi. Mọi trường hợp sai lệch khuôn mặt giữa <span class="font-semibold text-[var(--color-accent)]">Ảnh thẻ hồ sơ</span> và <span class="font-semibold text-emerald-700">Ảnh quét mặt lúc vào phòng thi</span> là bằng chứng pháp lý xác thực hành vi thi hộ theo Quy chế thi của Bộ GD&ĐT.
                </div>
              </div>

              <!-- Side-by-side Portrait comparison boxes -->
              <div class="flex items-center gap-3 shrink-0 mx-auto lg:mx-0">
                <!-- 1. Ảnh thẻ sinh viên gốc -->
                <div class="text-center border border-[var(--color-accent-border)] p-1.5 rounded-xl bg-white shadow-2xs">
                  <div class="w-24 h-28 sm:w-28 sm:h-32 rounded-lg overflow-hidden bg-zinc-100 border border-zinc-200">
                    <img v-if="reportData.student.avatarUrl" :src="resolveMediaUrl(reportData.student.avatarUrl)" class="w-full h-full object-cover" />
                    <div v-else class="w-full h-full flex flex-col items-center justify-center text-zinc-400 text-[10px] font-bold p-2 text-center bg-zinc-50">
                      Chưa có ảnh thẻ hồ sơ
                    </div>
                  </div>
                  <p class="text-[9px] font-black text-[var(--color-accent)] mt-1 uppercase tracking-tight">1. Ảnh thẻ SV gốc</p>
                  <p class="text-[8px] text-zinc-500">(Hồ sơ Nhà trường)</p>
                </div>

                <!-- 2. Ảnh camera quét mặt vào thi -->
                <div class="text-center border border-emerald-300 p-1.5 rounded-xl bg-white shadow-2xs">
                  <div class="w-24 h-28 sm:w-28 sm:h-32 rounded-lg overflow-hidden bg-zinc-100 border border-zinc-200">
                    <img v-if="reportData.session.checkinSnapshotUrl" :src="resolveMediaUrl(reportData.session.checkinSnapshotUrl)" class="w-full h-full object-cover" />
                    <div v-else class="w-full h-full flex flex-col items-center justify-center text-zinc-400 text-[10px] font-bold p-2 text-center bg-zinc-50">
                      Chưa có ảnh quét mặt
                    </div>
                  </div>
                  <p class="text-[9px] font-black text-emerald-800 mt-1 uppercase tracking-tight">2. Quét mặt vào thi</p>
                  <p class="text-[8px] text-zinc-500">(Webcam AI Check-in)</p>
                </div>
              </div>
            </div>
          </div>

          <!-- Section 3: AI Evidence Log Table -->
          <div>
            <h2 class="font-bold text-zinc-900 uppercase text-[11px] tracking-wider mb-2">
              III. DIỄN BIẾN SỰ VỤ & BẰNG CHỨNG HỆ THỐNG AI GHI NHẬN ({{ reportData.violations.length }} LẦN)
            </h2>

            <div v-if="reportData.violations.length === 0" class="p-6 text-center text-zinc-500 bg-zinc-50 rounded-xl border">
              Không có bằng chứng vi phạm nào được ghi nhận.
            </div>

            <div v-else class="border border-zinc-300 rounded-xl overflow-hidden">
              <table class="w-full text-left text-xs border-collapse">
                <thead class="bg-zinc-100 border-b border-zinc-300 font-bold text-zinc-800">
                  <tr>
                    <th class="p-2.5 w-12 text-center border-r border-zinc-300">STT</th>
                    <th class="p-2.5 w-32 border-r border-zinc-300">Thời gian</th>
                    <th class="p-2.5 border-r border-zinc-300">Hành vi vi phạm ghi nhận</th>
                    <th class="p-2.5 w-36 text-center">Bằng chứng AI chụp</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-zinc-200">
                  <tr v-for="(v, index) in reportData.violations" :key="v.id" class="hover:bg-zinc-50">
                    <td class="p-2.5 text-center font-bold border-r border-zinc-200">{{ Number(index) + 1 }}</td>
                    <td class="p-2.5 font-mono text-[11px] border-r border-zinc-200">{{ formatDateTime(v.createdAt) }}</td>
                    <td class="p-2.5 border-r border-zinc-200">
                      <div class="flex items-center gap-1.5 flex-wrap">
                        <span
                          class="text-[10px] px-1.5 py-0.5 rounded border font-bold"
                          :class="v.severity === 'Soft' ? 'bg-amber-50 text-amber-800 border-amber-200' : 'bg-rose-50 text-rose-700 border-rose-200'"
                        >
                          {{ v.severity === 'Soft' ? 'Cảnh báo mềm' : 'Vi phạm cứng' }}
                        </span>
                        <span class="font-bold" :class="v.severity === 'Soft' ? 'text-amber-800' : 'text-rose-800'">{{ v.cheatingType }}</span>
                        <span 
                          v-if="v.evidenceSource" 
                          class="text-[10px] px-1.5 py-0.5 rounded border font-semibold"
                          :class="v.evidenceSource === 'screen' ? 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]' : 'bg-zinc-100 text-zinc-700 border-zinc-300'"
                        >
                          {{ v.evidenceSource === 'screen' ? 'Chụp Màn hình' : 'Webcam' }}
                        </span>
                      </div>
                      <p class="text-[11px] text-zinc-500 mt-0.5">Phát hiện tự động bởi mô-đun giám sát AI (Camera/Mic/Màn hình).</p>
                      
                      <!-- Audio evidence player (Web view) -->
                      <div v-if="v.audioUrl" class="mt-2 flex items-center gap-2 print:hidden bg-[var(--color-accent-soft)] p-1.5 rounded-lg border border-[var(--color-accent-border)]">
                        <template v-if="!audioErrors[v.id]">
                          <audio
                            :key="v.audioUrl"
                            :src="resolveMediaUrl(v.audioUrl)"
                            controls
                            preload="metadata"
                            @error="audioErrors[v.id] = true"
                            class="h-6 max-w-[200px]"
                          ></audio>
                          <span class="text-[10px] text-[var(--color-accent)] font-semibold">Tệp ghi âm VAD</span>
                        </template>
                        <span v-else class="text-[10px] text-[var(--color-bad)] font-medium px-1">
                          Tệp ghi âm cũ bị lỗi định dạng (các bản ghi mới sẽ phát đầy đủ).
                        </span>
                      </div>
                      <!-- Audio evidence note (Print view) -->
                      <div v-if="v.audioUrl" class="hidden print:block text-[10px] text-[var(--color-accent)] font-semibold mt-1">
                        [Đính kèm tệp ghi âm giọng nói: {{ v.audioUrl.split('/').pop() }}]
                      </div>
                    </td>
                    <td class="p-2.5 text-center">
                      <div v-if="v.snapshotUrl" class="w-24 h-16 mx-auto rounded overflow-hidden border border-zinc-300 bg-zinc-100 relative">
                        <img :src="resolveMediaUrl(v.snapshotUrl)" class="w-full h-full object-cover" />
                        <span v-if="v.evidenceSource" class="absolute bottom-0 inset-x-0 bg-black/70 text-white text-[9px] py-0.5 font-bold">
                          {{ v.evidenceSource === 'screen' ? 'Màn hình' : 'Webcam' }}
                        </span>
                      </div>
                      <span v-else class="text-[10px] text-zinc-400 italic">Ghi nhận log hệ thống</span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Section 4: Conclusion -->
          <div class="space-y-2 pt-2">
            <h2 class="font-bold text-zinc-900 uppercase text-[11px] tracking-wider">IV. KẾT LUẬN & HÌNH THỨC XỬ LÝ</h2>
            <p class="text-xs leading-relaxed text-zinc-700">
              Căn cứ Quy chế thi trực tuyến hiện hành, các bằng chứng do hệ thống AI EduGuard trích xuất và sự giám sát thực tế của Cán bộ coi thi, Hội đồng khảo thí xác nhận thí sinh <span class="font-bold text-zinc-900">{{ reportData.student.fullName }}</span> đã vi phạm quy chế thi.
            </p>
            <div class="p-3 bg-zinc-100 rounded-lg border border-zinc-300 font-bold text-xs">
              <span v-if="reportData.session.penaltyPercent > 0">
                Hình thức xử lý đã áp dụng:
                <span class="text-rose-700 font-black">
                  Trừ {{ reportData.session.penaltyPercent }}% tổng số điểm bài thi (Điểm sau kỷ luật: {{ reportData.session.totalScore }} điểm)
                </span>
              </span>
              <span v-else>
                Hình thức đề xuất xử lý: 
                <span class="text-rose-700 font-black">
                  {{ reportData.session.status === 'Banned' || reportData.violations.length >= 3 ? 'Đình chỉ thi & Hủy toàn bộ kết quả bài thi' : 'Trừ 50% tổng số điểm bài thi' }}
                </span>
              </span>
            </div>
          </div>

          <!-- Section 5: Signatures -->
          <div class="grid grid-cols-3 gap-4 pt-8 text-center font-sans">
            <div>
              <p class="font-bold text-xs">THÍ SINH VI PHẠM</p>
              <p class="text-[11px] text-zinc-500 italic mt-0.5">(Ký và ghi rõ họ tên)</p>
              <div class="h-20"></div>
              <p class="font-bold text-xs">{{ reportData.student.fullName }}</p>
            </div>

            <div>
              <p class="font-bold text-xs">CÁN BỘ GIÁM THỊ 1</p>
              <p class="text-[11px] text-zinc-500 italic mt-0.5">(Ký và ghi rõ họ tên)</p>
              <div class="h-20"></div>
              <p class="font-bold text-xs">{{ reportData.teacherName }}</p>
            </div>

            <div>
              <p class="font-bold text-xs">CÁN BỘ GIÁM THỊ 2</p>
              <p class="text-[11px] text-zinc-500 italic mt-0.5">(Ký và ghi rõ họ tên)</p>
              <div class="h-20"></div>
              <p class="font-bold text-xs text-zinc-400">....................................</p>
            </div>
          </div>

        </div>
      </div>
    </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'

const route = useRoute()
const toast = useToast()
const sessionId = route.params.sessionId

const loading = ref(true)
const reportData = ref<any>(null)
const audioErrors = ref<Record<number, boolean>>({})
const currentDate = new Date()

const fetchReportData = async () => {
  try {
    const res = await api.get(`/ExamSession/${sessionId}/incident-report`)
    reportData.value = res.data
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể tải biên bản sự vụ')
  } finally {
    loading.value = false
  }
}

const formatDateTime = (dateStr: string) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  return `${d.toLocaleTimeString('vi-VN')} ngày ${d.toLocaleDateString('vi-VN')}`
}

const printReport = () => {
  window.print()
}

onMounted(() => {
  fetchReportData()
})
</script>

<style scoped>
@media print {
  @page {
    size: A4;
    margin: 15mm;
  }
  body {
    background: white !important;
  }
}
</style>
