<template>
  <MainLayout>
    <header class="flex justify-between items-center pb-6 border-b border-zinc-200">
      <div>
        <p class="text-xs font-bold tracking-widest text-zinc-500 uppercase mb-1">
          {{ isEditMode ? 'Cập nhật cấu hình & câu hỏi' : 'Công cụ Giảng viên' }}
        </p>
        <h1 class="text-2xl font-black tracking-tight text-zinc-900 flex items-center gap-2">
          {{ isEditMode ? 'Chỉnh sửa đề thi' : 'Soạn đề thi mới' }}
          <span v-if="isEditMode" class="text-xs font-mono font-bold px-2 py-0.5 rounded-md bg-blue-50 text-blue-700 border border-blue-200">
            ID: {{ editId }}
          </span>
        </h1>
      </div>
      <router-link to="/teacher" class="text-sm font-semibold text-zinc-600 hover:text-zinc-900 transition-colors border border-zinc-200 px-3.5 py-2 rounded-xl bg-white shadow-2xs">
        &larr; Quay lại
      </router-link>
    </header>

    <!-- Loading State for Edit Mode -->
    <div v-if="isLoadingExam" class="bg-white p-12 rounded-2xl border border-zinc-200 shadow-sm mt-6 text-center space-y-3 animate-in fade-in duration-200">
      <svg class="w-8 h-8 animate-spin text-blue-600 mx-auto" fill="none" viewBox="0 0 24 24">
        <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
        <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
      </svg>
      <h3 class="text-sm font-bold text-zinc-900">Đang nạp cấu hình đề thi & ngân hàng câu hỏi...</h3>
      <p class="text-xs text-zinc-500">Vui lòng chờ trong giây lát trong khi EduGuard đồng bộ dữ liệu.</p>
    </div>

    <template v-else>
      <!-- Form Info -->
    <section class="bg-white p-5 md:p-6 rounded-2xl border border-zinc-200 shadow-sm mt-6">
      <h2 class="text-lg font-bold tracking-tight mb-5 flex items-center gap-2 text-zinc-900">
        <span class="bg-zinc-100 text-zinc-800 px-2 py-0.5 rounded-lg text-xs font-bold">1</span> 
        Cấu hình ca thi, khung giờ & Xáo trộn đề
      </h2>
      <div class="grid grid-cols-1 md:grid-cols-3 gap-5">
        <div class="md:col-span-2">
          <label class="block text-sm font-bold text-zinc-800 mb-1.5">Tên kỳ thi / Học phần</label>
          <input v-model="exam.title" type="text" class="w-full border border-zinc-200 p-3 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all font-medium bg-zinc-50/50 hover:bg-white focus:bg-white" placeholder="VD: Kiểm tra Giữa kỳ Mạng Máy Tính...">
        </div>
        <div>
          <label class="block text-sm font-bold text-zinc-800 mb-1.5">Thời lượng làm bài (Phút)</label>
          <input v-model="exam.durationMinutes" type="number" min="1" class="w-full border border-zinc-200 p-3 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all font-medium bg-zinc-50/50 hover:bg-white focus:bg-white">
        </div>
      </div>

      <!-- Khung giờ ca thi chuẩn Đại học (Scheduled Exam Window & Late Tolerance) -->
      <div class="mt-5 pt-4 border-t border-zinc-100 grid grid-cols-1 md:grid-cols-3 gap-5">
        <div>
          <label class="block text-xs font-bold uppercase tracking-wider text-zinc-700 mb-1.5 flex items-center gap-1.5">
            <svg class="w-4 h-4 text-blue-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
            </svg>
            Giờ mở ca thi (Start)
          </label>
          <input 
            v-model="exam.startTime" 
            type="datetime-local" 
            class="w-full border border-zinc-200 p-2.5 rounded-xl text-xs focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all font-medium text-zinc-800 bg-zinc-50/50 hover:bg-white focus:bg-white"
          >
          <p class="text-[11px] text-zinc-500 mt-1">Hệ thống mở cổng cho thí sinh bắt đầu vào phòng thi.</p>
        </div>

        <div>
          <label class="block text-xs font-bold uppercase tracking-wider text-zinc-700 mb-1.5 flex items-center gap-1.5">
            <svg class="w-4 h-4 text-rose-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            Giờ đóng ca thi (End)
          </label>
          <input 
            v-model="exam.endTime" 
            type="datetime-local" 
            class="w-full border border-zinc-200 p-2.5 rounded-xl text-xs focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all font-medium text-zinc-800 bg-zinc-50/50 hover:bg-white focus:bg-white"
          >
          <p class="text-[11px] text-zinc-500 mt-1">Đóng toàn bộ ca thi, mọi thí sinh đều bị thu bài.</p>
        </div>

        <div>
          <label class="block text-xs font-bold uppercase tracking-wider text-zinc-700 mb-1.5 flex items-center gap-1.5">
            <svg class="w-4 h-4 text-amber-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
            </svg>
            Vào trễ tối đa (0 = Tự do)
          </label>
          <input 
            v-model="exam.lateToleranceMinutes" 
            type="number" 
            min="0" 
            max="120"
            class="w-full border border-zinc-200 p-2.5 rounded-xl text-xs focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all font-medium text-zinc-800 bg-zinc-50/50 hover:bg-white focus:bg-white"
            placeholder="0: Tự do, 15: Khóa sau 15p"
          >
          <p class="text-[11px] text-zinc-500 mt-1">
            Đặt <strong>0</strong> để mở tự do (bài tập tuần/ngày). Đặt <strong>15</strong> nếu là ca thi tập trung cố định.
          </p>
        </div>
      </div>

      <!-- University Shuffle Security Toggles -->
      <div class="mt-5 pt-4 border-t border-zinc-100 grid grid-cols-1 sm:grid-cols-2 gap-4">
        <label class="flex items-center gap-3 p-3.5 rounded-xl border border-zinc-200 bg-zinc-50/70 hover:bg-zinc-50 cursor-pointer transition-colors">
          <input type="checkbox" v-model="exam.shuffleQuestions" class="w-4.5 h-4.5 text-blue-600 rounded focus:ring-blue-500 cursor-pointer">
          <div>
            <p class="text-xs font-bold text-zinc-900 flex items-center gap-1.5">
              <svg class="w-4 h-4 text-blue-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
              </svg>
              Xáo trộn thứ tự câu hỏi ngẫu nhiên
            </p>
            <p class="text-[11px] text-zinc-500 mt-0.5">Mỗi sinh viên sẽ nhận một mã đề với thứ tự câu hỏi khác nhau hoàn toàn.</p>
          </div>
        </label>

        <label class="flex items-center gap-3 p-3.5 rounded-xl border border-zinc-200 bg-zinc-50/70 hover:bg-zinc-50 cursor-pointer transition-colors">
          <input type="checkbox" v-model="exam.shuffleOptions" class="w-4.5 h-4.5 text-blue-600 rounded focus:ring-blue-500 cursor-pointer">
          <div>
            <p class="text-xs font-bold text-zinc-900 flex items-center gap-1.5">
              <svg class="w-4 h-4 text-emerald-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4" />
              </svg>
              Xáo trộn các đáp án A, B, C, D
            </p>
            <p class="text-[11px] text-zinc-500 mt-0.5">Thứ tự các lựa chọn trong mỗi câu được hoán vị để chống nhìn trộm bài.</p>
          </div>
        </label>

        <label class="flex items-center gap-3 p-3.5 rounded-xl border border-zinc-200 bg-zinc-50/70 hover:bg-zinc-50 cursor-pointer transition-colors sm:col-span-2">
          <input type="checkbox" v-model="exam.requireWhitelist" class="w-4.5 h-4.5 text-purple-600 rounded focus:ring-purple-500 cursor-pointer">
          <div>
            <p class="text-xs font-bold text-zinc-900 flex items-center gap-1.5">
              <svg class="w-4 h-4 text-purple-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
              </svg>
              Khóa phòng theo Danh sách Lớp tín chỉ (Whitelist bảo mật MSSV)
            </p>
            <p class="text-[11px] text-zinc-500 mt-0.5">Chỉ những sinh viên có trong danh sách lớp được cấp phép mới được vào thi (có thể nhập danh sách MSSV sau khi tạo đề).</p>
          </div>
        </label>
      </div>
    </section>

    <!-- Questions Section -->
    <section class="bg-white p-6 md:p-8 rounded-2xl border border-zinc-200 shadow-sm mt-6">
      <div class="flex flex-col md:flex-row justify-between items-start md:items-center mb-6 border-b border-zinc-100 pb-4 gap-4">
        <div>
          <h2 class="text-xl font-bold tracking-tight flex items-center gap-2 text-zinc-900">
            <span class="bg-zinc-100 text-zinc-800 px-2.5 py-0.5 rounded-lg text-sm font-bold">2</span>
            Ngân hàng câu hỏi ({{ questions.length }})
          </h2>
          <p class="text-xs text-zinc-500 mt-0.5">Hỗ trợ soạn thủ công, nhập nhanh từ file Excel hoặc dán đề từ file Word.</p>
        </div>

        <div class="flex flex-wrap gap-2.5">
          <input type="file" ref="excelInputRef" accept=".xlsx, .xls, .csv" class="hidden" @change="handleExcelUpload">
          <button @click="downloadTemplate" class="text-xs font-bold text-emerald-700 bg-emerald-50 px-3 py-2 rounded-xl hover:bg-emerald-100 transition-colors flex items-center gap-1.5 border border-emerald-200 cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" /></svg>
            Mẫu Excel
          </button>

          <button @click="triggerExcelUpload" class="text-xs font-bold text-emerald-700 bg-emerald-50 px-3 py-2 rounded-xl hover:bg-emerald-100 transition-colors flex items-center gap-1.5 border border-emerald-200 cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12" /></svg>
            Nhập Excel
          </button>

          <!-- Nút Nhập từ Word / Dán văn bản -->
          <button @click="openWordImportModal" class="text-xs font-bold text-blue-700 bg-blue-50 px-3.5 py-2 rounded-xl hover:bg-blue-100 transition-colors flex items-center gap-1.5 border border-blue-200 cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
            </svg>
            Nhập từ Word / Dán Text
          </button>

          <button @click="addEmptyQuestion" class="text-xs font-bold text-blue-700 bg-blue-50 px-3.5 py-2 rounded-xl hover:bg-blue-100 transition-colors flex items-center gap-1.5 border border-blue-200 cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" /></svg>
            Thêm 1 câu
          </button>
        </div>
      </div>

      <!-- Question List -->
      <div class="space-y-5">
        <div v-for="(q, index) in questions" :key="index" class="relative bg-zinc-50/70 border border-zinc-200 rounded-2xl p-5 group transition-all hover:border-zinc-300">
          <button @click="removeQuestion(index)" class="absolute top-4 right-4 text-xs font-bold text-rose-600 bg-rose-50 px-2.5 py-1 rounded-lg hover:bg-rose-100 transition-colors opacity-0 group-hover:opacity-100 cursor-pointer">
            Xóa câu
          </button>
          
          <label class="block text-sm font-bold text-zinc-900 mb-2">Câu hỏi {{ index + 1 }}</label>
          <textarea v-model="q.content" class="w-full bg-white border border-zinc-200 p-3 rounded-xl mb-3 focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all text-sm font-medium" rows="2" placeholder="Nhập nội dung câu hỏi trắc nghiệm..."></textarea>
          
          <div class="grid grid-cols-1 md:grid-cols-2 gap-2.5">
            <div v-for="opt in ['A', 'B', 'C', 'D']" :key="opt" class="flex items-center gap-2.5 bg-white border border-zinc-200 p-2.5 rounded-xl focus-within:border-blue-600 focus-within:ring-2 focus-within:ring-blue-500/20 transition-all">
              <input type="radio" :name="'correct_' + index" :value="opt" v-model="q.correctAnswer" class="w-4 h-4 text-blue-600 focus:ring-blue-500 cursor-pointer">
              <span class="font-bold text-xs w-5 h-5 rounded-md flex items-center justify-center shrink-0" :class="q.correctAnswer === opt ? 'bg-blue-600 text-white' : 'bg-zinc-100 text-zinc-600'">
                {{ opt }}
              </span> 
              <input v-model="q['opt' + opt]" type="text" class="flex-1 bg-transparent border-none focus:outline-none text-xs text-zinc-900 font-medium" :placeholder="'Nội dung đáp án ' + opt">
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Submit Action Bar -->
    <div class="mt-6">
      <button 
        @click="saveExam" 
        :disabled="isSaving || isLoadingExam" 
        class="w-full bg-blue-600 hover:bg-blue-700 text-white font-bold py-3.5 rounded-xl transition-all shadow-md shadow-blue-600/20 hover:scale-[1.005] active:scale-[0.99] disabled:bg-blue-400 flex justify-center items-center gap-2 text-base cursor-pointer"
      >
        <svg v-if="isSaving" class="animate-spin h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
        </svg>
        {{ isSaving ? (isEditMode ? 'Đang lưu cập nhật...' : 'Đang xuất bản đề thi...') : (isEditMode ? `Lưu Cập Nhật Đề Thi (${questions.length} câu hỏi)` : `Xuất bản Đề Thi (${questions.length} câu hỏi)`) }}
      </button>
    </div>
    </template>

    <!-- MODAL: Nhập nhanh từ văn bản Word / Text Parser -->
    <div v-if="showWordModal" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl max-w-3xl w-full p-6 shadow-2xl border border-zinc-200 max-h-[90vh] flex flex-col">
        <div class="flex items-center justify-between pb-4 border-b border-zinc-200 mb-4 shrink-0">
          <div class="flex items-center gap-2.5">
            <span class="w-8 h-8 rounded-lg bg-blue-100 text-blue-700 flex items-center justify-center font-bold">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
            </span>
            <div>
              <h3 class="text-base font-bold text-zinc-900">Bóc tách đề thi từ Word / Văn bản (Smart Parser)</h3>
              <p class="text-xs text-zinc-500">Dán trực tiếp nội dung đề thi từ Microsoft Word hoặc file Text</p>
            </div>
          </div>
          <button @click="showWordModal = false" class="text-zinc-400 hover:text-zinc-600 text-2xl font-bold cursor-pointer">&times;</button>
        </div>

        <div class="space-y-3 overflow-y-auto flex-1 pr-1">
          <div class="flex items-center justify-between text-xs">
            <span class="text-zinc-600 font-semibold">Cú pháp hỗ trợ: <code>Câu 1: ... A. ... B. ... Đáp án: A</code></span>
            <button @click="loadSampleWordText" class="text-indigo-600 hover:text-indigo-800 font-bold underline cursor-pointer">
              Nạp mẫu đề thử nghiệm
            </button>
          </div>

          <textarea 
            v-model="wordRawText" 
            @input="parseWordText"
            rows="8" 
            placeholder="Dán nội dung đề thi vào đây... Ví dụ:&#10;Câu 1: Thủ đô của Việt Nam là gì?&#10;A. Hà Nội&#10;B. TP. Hồ Chí Minh&#10;C. Đà Nẵng&#10;D. Cần Thơ&#10;Đáp án: A&#10;&#10;Câu 2: 1 + 1 bằng mấy?&#10;A. 1&#10;B. 2&#10;C. 3&#10;D. 4&#10;Đáp án: B"
            class="w-full border border-zinc-300 rounded-xl p-3 text-xs font-mono focus:outline-none focus:border-indigo-600 focus:ring-1 focus:ring-indigo-600"
          ></textarea>

          <!-- Live Parsed Preview -->
          <div class="mt-2">
            <div class="flex items-center justify-between mb-2">
              <span class="text-xs font-bold uppercase tracking-wider text-zinc-700">
                Bản xem trước nhận diện: 
                <span class="text-indigo-600 font-black">({{ parsedQuestionsPreview.length }} câu hỏi hợp lệ)</span>
              </span>
            </div>

            <div v-if="parsedQuestionsPreview.length === 0" class="p-6 bg-zinc-50 border border-zinc-200 rounded-xl text-center text-xs text-zinc-400">
              Chưa nhận diện được câu hỏi nào. Hãy dán đề thi theo mẫu hoặc bấm "Nạp mẫu đề thử nghiệm".
            </div>

            <div v-else class="max-h-48 overflow-y-auto space-y-2 border border-zinc-200 rounded-xl p-3 bg-zinc-50">
              <div v-for="(pq, pidx) in parsedQuestionsPreview" :key="pidx" class="p-2.5 bg-white rounded-lg border border-zinc-200 text-xs">
                <p class="font-bold text-zinc-900 mb-1">Câu {{ pidx + 1 }}: {{ pq.content }}</p>
                <div class="grid grid-cols-2 gap-1 text-[11px] text-zinc-600">
                  <span :class="pq.correctAnswer === 'A' ? 'font-bold text-emerald-700' : ''">A. {{ pq.optA }}</span>
                  <span :class="pq.correctAnswer === 'B' ? 'font-bold text-emerald-700' : ''">B. {{ pq.optB }}</span>
                  <span :class="pq.correctAnswer === 'C' ? 'font-bold text-emerald-700' : ''">C. {{ pq.optC }}</span>
                  <span :class="pq.correctAnswer === 'D' ? 'font-bold text-emerald-700' : ''">D. {{ pq.optD }}</span>
                </div>
                <div class="mt-1 text-[11px] font-bold text-emerald-700">✓ Đáp án đúng: {{ pq.correctAnswer }}</div>
              </div>
            </div>
          </div>
        </div>

        <div class="pt-4 border-t border-zinc-200 mt-4 flex items-center justify-end gap-2.5 shrink-0">
          <button @click="showWordModal = false" class="px-4 py-2 bg-zinc-100 hover:bg-zinc-200 text-zinc-700 font-bold text-xs rounded-xl cursor-pointer">
            Hủy
          </button>
          <button 
            @click="applyParsedQuestions" 
            :disabled="parsedQuestionsPreview.length === 0"
            class="px-5 py-2 bg-indigo-600 hover:bg-indigo-700 disabled:opacity-40 text-white font-bold text-xs rounded-xl shadow-sm cursor-pointer"
          >
            Chèn {{ parsedQuestionsPreview.length }} câu hỏi vào đề
          </button>
        </div>
      </div>
    </div>

  </MainLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import api from '../api/axios'
import { useToast } from 'vue-toastification'
import MainLayout from '../components/MainLayout.vue'
import * as XLSX from 'xlsx'

const router = useRouter()
const route = useRoute()
const toast = useToast()
const isSaving = ref(false)
const isLoadingExam = ref(false)

const editId = computed(() => {
  const q = route.query.edit
  return q ? Number(q) : null
})
const isEditMode = computed(() => !!editId.value && !isNaN(editId.value))

const toLocalDatetimeInput = (date: Date) => {
  const pad = (n: number) => n.toString().padStart(2, '0')
  const y = date.getFullYear()
  const m = pad(date.getMonth() + 1)
  const d = pad(date.getDate())
  const hh = pad(date.getHours())
  const mm = pad(date.getMinutes())
  return `${y}-${m}-${d}T${hh}:${mm}`
}

const exam = ref({
  title: '',
  durationMinutes: 60,
  startTime: toLocalDatetimeInput(new Date()),
  endTime: toLocalDatetimeInput(new Date(Date.now() + 7 * 24 * 60 * 60 * 1000)),
  lateToleranceMinutes: 0,
  shuffleQuestions: true,
  shuffleOptions: true,
  requireWhitelist: false
})

interface QuestionForm {
  content: string;
  optA: string;
  optB: string;
  optC: string;
  optD: string;
  correctAnswer: string;
  [key: string]: string;
}

const questions = ref<QuestionForm[]>([
  { content: '', optA: '', optB: '', optC: '', optD: '', correctAnswer: 'A' }
])

const addEmptyQuestion = () => {
  questions.value.push({ content: '', optA: '', optB: '', optC: '', optD: '', correctAnswer: 'A' })
}

const removeQuestion = (idx: number) => {
  if (questions.value.length === 1) return toast.warning('Phải có ít nhất 1 câu hỏi!')
  questions.value.splice(idx, 1)
}

// Nạp dữ liệu ca thi & câu hỏi khi ở chế độ chỉnh sửa
const loadExistingExam = async () => {
  if (!editId.value) return
  isLoadingExam.value = true
  try {
    const res = await api.get(`/Exam/${editId.value}`)
    const data = res.data
    if (!data) throw new Error('Không tìm thấy dữ liệu đề thi')

    exam.value.title = data.title || ''
    exam.value.durationMinutes = data.durationMinutes || 60
    if (data.startTime) exam.value.startTime = toLocalDatetimeInput(new Date(data.startTime))
    if (data.endTime) exam.value.endTime = toLocalDatetimeInput(new Date(data.endTime))
    exam.value.lateToleranceMinutes = data.lateToleranceMinutes ?? 0
    exam.value.shuffleQuestions = data.shuffleQuestions ?? true
    exam.value.shuffleOptions = data.shuffleOptions ?? true
    exam.value.requireWhitelist = data.requireWhitelist ?? false

    if (data.questions && data.questions.length > 0) {
      questions.value = data.questions.map((q: any) => {
        let opts: string[] = []
        if (Array.isArray(q.optionsJSON)) {
          opts = q.optionsJSON
        } else if (typeof q.optionsJSON === 'string') {
          try {
            opts = JSON.parse(q.optionsJSON)
          } catch {
            opts = []
          }
        }

        const cleanOpt = (optStr?: string) => {
          if (!optStr) return ''
          const match = String(optStr).match(/^[A-D]\s*[\.:\)]\s*(.*)$/i)
          return match ? match[1].trim() : String(optStr).trim()
        }

        const optA = cleanOpt(opts[0])
        const optB = cleanOpt(opts[1])
        const optC = cleanOpt(opts[2])
        const optD = cleanOpt(opts[3])

        let ans = (q.correctAnswer || 'A').trim().toUpperCase()
        if (ans.length > 1) {
          const m = ans.match(/^([A-D])\s*[\.:\)]/i)
          if (m) ans = m[1].toUpperCase()
          else {
            if (ans === optA || ans === opts[0]) ans = 'A'
            else if (ans === optB || ans === opts[1]) ans = 'B'
            else if (ans === optC || ans === opts[2]) ans = 'C'
            else if (ans === optD || ans === opts[3]) ans = 'D'
          }
        }

        return {
          id: q.id,
          content: q.content || '',
          optA,
          optB,
          optC,
          optD,
          correctAnswer: ans
        }
      })
    }
    toast.info(`Đã nạp thành công đề thi "${data.title}"`)
  } catch (err: any) {
    console.error('Error loading exam for edit:', err)
    toast.error('Không thể tải dữ liệu đề thi để chỉnh sửa: ' + (err.response?.data?.message || err.message))
    router.push('/teacher')
  } finally {
    isLoadingExam.value = false
  }
}

onMounted(() => {
  if (isEditMode.value) {
    loadExistingExam()
  }
})

// 1. Nhập Excel
const excelInputRef = ref<HTMLInputElement | null>(null)

const triggerExcelUpload = () => {
  excelInputRef.value?.click()
}

const downloadTemplate = () => {
  const ws = XLSX.utils.aoa_to_sheet([
    ['Nội dung câu hỏi', 'Đáp án A', 'Đáp án B', 'Đáp án C', 'Đáp án D', 'Đáp án đúng (A/B/C/D)'],
    ['1 + 1 bằng mấy?', '1', '2', '3', '4', 'B'],
    ['Thủ đô của Việt Nam là?', 'Hà Nội', 'Hồ Chí Minh', 'Đà Nẵng', 'Hải Phòng', 'A']
  ])
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'Template')
  XLSX.writeFile(wb, 'Mau_Nhap_Cau_Hoi.xlsx')
}

const handleExcelUpload = (event: Event) => {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  if (!file) return

  const reader = new FileReader()
  reader.onload = (e) => {
    try {
      const data = new Uint8Array(e.target?.result as ArrayBuffer)
      const workbook = XLSX.read(data, { type: 'array' })
      const firstSheet = workbook.Sheets[workbook.SheetNames[0]]
      const rows = XLSX.utils.sheet_to_json(firstSheet, { header: 1 })
      
      let importedCount = 0
      const newQuestions: QuestionForm[] = []
      
      for (let i = 1; i < rows.length; i++) {
        const row = rows[i] as any[]
        if (!row || row.length < 6 || !row[0]) continue
        
        newQuestions.push({
          content: String(row[0] || '').trim(),
          optA: String(row[1] || '').trim(),
          optB: String(row[2] || '').trim(),
          optC: String(row[3] || '').trim(),
          optD: String(row[4] || '').trim(),
          correctAnswer: String(row[5] || 'A').trim().toUpperCase()
        })
        importedCount++
      }
      
      if (importedCount > 0) {
        if (questions.value.length === 1 && !questions.value[0].content) {
          questions.value = newQuestions
        } else {
          questions.value.push(...newQuestions)
        }
        toast.success(`Đã nhập thành công ${importedCount} câu hỏi từ Excel!`)
      } else {
        toast.warning('Không tìm thấy dữ liệu hợp lệ trong file Excel.')
      }
    } catch (err) {
      toast.error('Lỗi khi đọc file Excel!')
    } finally {
      if (excelInputRef.value) excelInputRef.value.value = ''
    }
  }
  reader.readAsArrayBuffer(file)
}

// 2. Nhập nhanh từ văn bản Word / Smart Parser
const showWordModal = ref(false)
const wordRawText = ref('')
const parsedQuestionsPreview = ref<QuestionForm[]>([])

const openWordImportModal = () => {
  showWordModal.value = true
  if (wordRawText.value) {
    parseWordText()
  }
}

const loadSampleWordText = () => {
  wordRawText.value = `Câu 1: Giao thức mạng nào sau đây hoạt động ở tầng Transport trong mô hình OSI?
A. IP
B. TCP
C. HTTP
D. Ethernet
Đáp án: B

Câu 2: Đâu là ngôn ngữ lập trình chạy trực tiếp trên trình duyệt Web?
A. Python
B. C#
C. JavaScript
D. Java
Đáp án: C

Câu 3: Đâu là cổng mặc định của dịch vụ MySQL?
A. 80
B. 443
C. 3306
D. 5038
Đáp án: C`
  parseWordText()
}

// Bộ phân tích cú pháp đề thi đa định dạng
const parseWordText = () => {
  const text = wordRawText.value.trim()
  if (!text) {
    parsedQuestionsPreview.value = []
    return
  }

  const lines = text.split('\n').map(l => l.trim()).filter(l => l.length > 0)
  const result: QuestionForm[] = []
  let currentQ: Partial<QuestionForm> = {}

  for (const line of lines) {
    // 1. Nhận diện bắt đầu câu hỏi mới: "Câu 1:", "Câu 1.", "1.", "1:", "Question 1:"
    const questionMatch = line.match(/^(?:Câu\s*\d+[\.:\)]|\d+[\.:\)]|Question\s*\d+[\.:\)])\s*(.+)$/i)
    if (questionMatch) {
      if (currentQ.content && currentQ.optA && currentQ.optB) {
        result.push({
          content: currentQ.content,
          optA: currentQ.optA || '',
          optB: currentQ.optB || '',
          optC: currentQ.optC || '',
          optD: currentQ.optD || '',
          correctAnswer: currentQ.correctAnswer || 'A'
        })
      }
      currentQ = { content: questionMatch[1].trim(), correctAnswer: 'A' }
      continue
    }

    // 2. Nhận diện đáp án A, B, C, D
    const optAMatch = line.match(/^[AА][\.\)]\s*(.+)$/i)
    const optBMatch = line.match(/^[BВ][\.\)]\s*(.+)$/i)
    const optCMatch = line.match(/^[CС][\.\)]\s*(.+)$/i)
    const optDMatch = line.match(/^[D][\.\)]\s*(.+)$/i)

    if (optAMatch) { currentQ.optA = optAMatch[1].trim(); continue }
    if (optBMatch) { currentQ.optB = optBMatch[1].trim(); continue }
    if (optCMatch) { currentQ.optC = optCMatch[1].trim(); continue }
    if (optDMatch) { currentQ.optD = optDMatch[1].trim(); continue }

    // 3. Nhận diện đáp án đúng: "Đáp án: A", "ĐA: B", "Answer: C", "Key: D"
    const ansMatch = line.match(/^(?:Đáp\s*án|ĐA|Answer|Key)[\s.:=]+([A-D])/i)
    if (ansMatch) {
      currentQ.correctAnswer = ansMatch[1].toUpperCase()
      continue
    }

    // 4. Nếu dòng phụ nối dài nội dung câu hỏi
    if (currentQ.content && !currentQ.optA) {
      currentQ.content += ' ' + line
    }
  }

  // Đẩy câu hỏi cuối cùng
  if (currentQ.content && currentQ.optA && currentQ.optB) {
    result.push({
      content: currentQ.content,
      optA: currentQ.optA || '',
      optB: currentQ.optB || '',
      optC: currentQ.optC || '',
      optD: currentQ.optD || '',
      correctAnswer: currentQ.correctAnswer || 'A'
    })
  }

  parsedQuestionsPreview.value = result
}

const applyParsedQuestions = () => {
  if (parsedQuestionsPreview.value.length === 0) return

  if (questions.value.length === 1 && !questions.value[0].content) {
    questions.value = [...parsedQuestionsPreview.value]
  } else {
    questions.value.push(...parsedQuestionsPreview.value)
  }

  toast.success(`Đã chèn thành công ${parsedQuestionsPreview.value.length} câu hỏi vào đề thi!`)
  showWordModal.value = false
  wordRawText.value = ''
  parsedQuestionsPreview.value = []
}

// Lưu & Xuất bản đề thi
const saveExam = async () => {
  if (!exam.value.title.trim()) return toast.error('Vui lòng nhập tên kỳ thi!')
  
  const startDate = new Date(exam.value.startTime)
  const endDate = new Date(exam.value.endTime)
  if (isNaN(startDate.getTime()) || isNaN(endDate.getTime())) {
    return toast.error('Vui lòng chọn thời gian mở và kết thúc ca thi hợp lệ!')
  }
  if (endDate <= startDate) {
    return toast.error('Thời gian kết thúc ca thi phải diễn ra sau thời gian mở ca thi!')
  }

  for (let i = 0; i < questions.value.length; i++) {
    const q = questions.value[i]
    if (!q.content || !q.optA || !q.optB) {
      return toast.error(`Câu hỏi ${i + 1} chưa điền đủ nội dung!`)
    }
  }
  
  isSaving.value = true
  try {
    if (isEditMode.value) {
      const questionsPayload = questions.value.map(q => {
        const optionsArray = [`A. ${q.optA}`, `B. ${q.optB}`, `C. ${q.optC}`, `D. ${q.optD}`]
        return {
          id: (q as any).id,
          content: q.content,
          optionsJSON: JSON.stringify(optionsArray.filter(o => o.length > 3)),
          correctAnswer: q.correctAnswer,
          points: 1
        }
      })

      await api.put(`/Exam/${editId.value}`, {
        title: exam.value.title,
        description: 'Bài thi trắc nghiệm trực tuyến EduGuard',
        startTime: startDate.toISOString(),
        endTime: endDate.toISOString(),
        durationMinutes: Number(exam.value.durationMinutes) || 60,
        lateToleranceMinutes: Number(exam.value.lateToleranceMinutes) >= 0 ? Number(exam.value.lateToleranceMinutes) : 0,
        shuffleQuestions: exam.value.shuffleQuestions,
        shuffleOptions: exam.value.shuffleOptions,
        requireWhitelist: exam.value.requireWhitelist,
        questions: questionsPayload
      })

      toast.success('Đã lưu cập nhật đề thi thành công!')
      router.push('/teacher')
      return
    }

    const examRes = await api.post('/Exam', {
      title: exam.value.title,
      description: 'Bài thi trắc nghiệm trực tuyến EduGuard',
      startTime: startDate.toISOString(),
      endTime: endDate.toISOString(),
      durationMinutes: Number(exam.value.durationMinutes) || 60,
      lateToleranceMinutes: Number(exam.value.lateToleranceMinutes) >= 0 ? Number(exam.value.lateToleranceMinutes) : 15,
      shuffleQuestions: exam.value.shuffleQuestions,
      shuffleOptions: exam.value.shuffleOptions,
      requireWhitelist: exam.value.requireWhitelist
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
  } catch (err: any) {
    toast.error('Có lỗi xảy ra: ' + (err.response?.data?.message || err.message))
  } finally {
    isSaving.value = false
  }
}
</script>
