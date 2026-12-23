<template>
  <div class="max-w-7xl mx-auto flex flex-col gap-4 pb-10">
    <!-- 1. Tiêu đề trang -->
    <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
      <div class="min-w-0">
        <h1 class="text-2xl font-semibold text-[#1f2937] tracking-tight leading-tight m-0">
          Ngân hàng câu hỏi
        </h1>
        <p class="text-sm text-[#6b7280] mt-1 mb-0">
          Lưu trữ, phân loại theo môn học, chủ đề và mức độ khó để tái sử dụng hoặc sinh đề theo ma trận.
        </p>
      </div>

      <a-space wrap>
        <a-button @click="openBulkModal">
          <template #icon><UploadOutlined /></template>
          Nhập Word / Excel
        </a-button>
        <a-button type="primary" @click="openCreateModal">
          <template #icon><PlusOutlined /></template>
          Thêm câu hỏi
        </a-button>
      </a-space>
    </div>

    <!-- 2. 4 Thẻ chỉ số KPI (icon có màu phân biệt chuẩn Ant Design) -->
    <a-row :gutter="[16, 16]">
      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-3.5">
            <div
              class="w-10 h-10 rounded-lg flex items-center justify-center shrink-0 text-lg"
              style="background-color: #e6f4ff; color: #1677ff"
            >
              <DatabaseOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Tổng câu hỏi</div>
              <div class="text-xl font-bold text-[#1f1f1f] leading-tight mt-0.5 num">{{ stats.total }}</div>
            </div>
          </div>
        </a-card>
      </a-col>
      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-3.5">
            <div
              class="w-10 h-10 rounded-lg flex items-center justify-center shrink-0 text-lg"
              style="background-color: #f6ffed; color: #52c41a"
            >
              <CheckCircleOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Mức độ Dễ</div>
              <div class="text-xl font-bold leading-tight mt-0.5 num" style="color: #389e0d">{{ stats.easy }}</div>
            </div>
          </div>
        </a-card>
      </a-col>
      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-3.5">
            <div
              class="w-10 h-10 rounded-lg flex items-center justify-center shrink-0 text-lg"
              style="background-color: #fff7e6; color: #fa8c16"
            >
              <ExclamationCircleOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Mức độ Trung bình</div>
              <div class="text-xl font-bold leading-tight mt-0.5 num" style="color: #d46b08">{{ stats.medium }}</div>
            </div>
          </div>
        </a-card>
      </a-col>
      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-3.5">
            <div
              class="w-10 h-10 rounded-lg flex items-center justify-center shrink-0 text-lg"
              style="background-color: #fff1f0; color: #ff4d4f"
            >
              <FireOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Mức độ Khó</div>
              <div class="text-xl font-bold leading-tight mt-0.5 num" style="color: #cf1322">{{ stats.hard }}</div>
            </div>
          </div>
        </a-card>
      </a-col>
    </a-row>

    <!-- 3. Thanh bộ lọc -->
    <a-card :bordered="true" :body-style="{ padding: '14px 16px' }" class="rounded-lg shadow-xs">
      <a-row :gutter="[12, 12]" align="middle">
        <a-col :xs="24" :lg="11">
          <a-input-search
            v-model:value="searchQuery"
            placeholder="Tìm theo nội dung câu hỏi, chủ đề, môn học..."
            allow-clear
            @change="debouncedFetch"
            @search="fetchQuestions"
          />
        </a-col>
        <a-col :xs="24" :sm="12" :lg="6">
          <a-select
            v-model:value="selectedSubject"
            :options="subjectFilterOptions"
            show-search
            option-filter-prop="label"
            placeholder="Tất cả môn học"
            class="w-full"
            @change="fetchQuestions"
          />
        </a-col>
        <a-col :xs="24" :sm="12" :lg="5">
          <a-select
            v-model:value="selectedDifficulty"
            :options="difficultyFilterOptions"
            placeholder="Tất cả mức độ"
            class="w-full"
            @change="fetchQuestions"
          />
        </a-col>
        <a-col v-if="hasActiveFilters" :xs="24" :lg="2">
          <a-button block @click="resetFilters">Xóa lọc</a-button>
        </a-col>
      </a-row>
    </a-card>

    <!-- 4. Bảng danh sách câu hỏi -->
    <a-card :bordered="true" :body-style="{ padding: '0px' }" class="rounded-lg shadow-xs overflow-hidden">
      <a-table
        :columns="questionColumns"
        :data-source="items"
        :loading="loading"
        row-key="id"
        :pagination="{
          pageSize: 10,
          showSizeChanger: true,
          showTotal: (total: number) => `Tổng ${total} câu hỏi`
        }"
        :scroll="{ x: 920 }"
      >
        <template #emptyText>
          <a-empty
            :description="hasActiveFilters ? 'Không tìm thấy câu hỏi phù hợp' : 'Ngân hàng câu hỏi đang trống'"
          >
            <a-button v-if="hasActiveFilters" size="small" @click="resetFilters">Xóa bộ lọc</a-button>
            <a-button v-else type="primary" size="small" @click="openCreateModal">Thêm câu hỏi đầu tiên</a-button>
          </a-empty>
        </template>

        <template #bodyCell="{ column, record, index }">
          <template v-if="column.key === 'index'">
            <span class="font-mono text-xs text-[#8c8c8c]">#{{ index + 1 }}</span>
          </template>

          <template v-else-if="column.key === 'content'">
            <div class="space-y-2 py-1">
              <div class="font-medium text-sm text-[#1f2937] whitespace-pre-line break-words">
                {{ record.content }}
              </div>
              <div v-if="record.imageUrl" class="pt-1">
                <img
                  :src="resolveMediaUrl(record.imageUrl)"
                  alt="Hình minh họa câu hỏi"
                  class="max-h-28 rounded border border-[#f0f0f0] object-contain"
                />
              </div>
              <div class="grid grid-cols-1 sm:grid-cols-2 gap-2">
                <div
                  v-for="opt in parseOptionsList(record.optionsJSON)"
                  :key="opt.letter"
                  class="flex items-center gap-2.5 px-3 py-2 rounded-md border text-[13px] transition-colors"
                  :class="isCorrectOption(record.correctAnswer, opt.letter)
                    ? 'bg-[#e6f7ec] border-[#389e0d] text-[#135200] font-semibold'
                    : 'bg-[#f5f7fa] border-[#cbd5e1] text-[#1e293b] font-medium'"
                >
                  <span
                    class="inline-flex items-center justify-center w-5 h-5 rounded text-[11px] font-mono font-bold shrink-0"
                    :class="isCorrectOption(record.correctAnswer, opt.letter)
                      ? 'bg-[#237804] text-white'
                      : 'bg-[#e2e8f0] text-[#1e293b] border border-[#cbd5e1]'"
                  >
                    {{ opt.letter }}
                  </span>
                  <span class="min-w-0 break-words flex-1 leading-snug">{{ opt.text || '—' }}</span>
                  <a-tag
                    v-if="isCorrectOption(record.correctAnswer, opt.letter)"
                    color="#389e0d"
                    class="!m-0 shrink-0 font-semibold"
                  >
                    Đúng
                  </a-tag>
                </div>
              </div>
            </div>
          </template>

          <template v-else-if="column.key === 'meta'">
            <div class="flex flex-col items-center gap-1.5">
              <a-tag color="blue" class="!m-0 font-medium">{{ record.subject || 'Chưa phân môn' }}</a-tag>
              <span v-if="record.topic" class="text-xs text-[#595959] text-center leading-snug">
                {{ record.topic }}
              </span>
            </div>
          </template>

          <template v-else-if="column.key === 'difficulty'">
            <a-tag
              :color="difficultyTagColor(record.difficulty)"
              class="!m-0 font-semibold min-w-[84px] inline-flex items-center justify-center !text-center"
            >
              {{ difficultyLabel(record.difficulty) }}
            </a-tag>
          </template>

          <template v-else-if="column.key === 'actions'">
            <div class="flex items-center justify-start gap-2 whitespace-nowrap">
              <a-button size="small" @click="openEditModal(record as QuestionBankItem)">
                <template #icon><EditOutlined /></template>
                Sửa
              </a-button>
              <a-popconfirm
                placement="topRight"
                :overlay-style="{ width: '280px' }"
                title="Bạn có chắc muốn xóa câu hỏi này khỏi ngân hàng?"
                ok-text="Xóa"
                cancel-text="Hủy"
                :ok-button-props="{ danger: true, type: 'primary' }"
                @confirm="handleDelete(record as QuestionBankItem)"
              >
                <a-button size="small" danger :loading="deletingId === record.id">
                  <template #icon><DeleteOutlined /></template>
                  Xóa
                </a-button>
              </a-popconfirm>
            </div>
          </template>
        </template>
      </a-table>
    </a-card>

    <!-- MODAL 1: THÊM / SỬA CÂU HỎI -->
    <a-modal
      v-model:open="showEditModal"
      :title="editingId ? 'Chỉnh sửa câu hỏi' : 'Thêm câu hỏi mới'"
      width="700px"
      centered
      :ok-text="editingId ? 'Cập nhật' : 'Lưu câu hỏi'"
      cancel-text="Hủy"
      :confirm-loading="savingForm"
      @ok="submitQuestionForm"
    >
      <a-form layout="vertical" :required-mark="false" class="mt-4">
        <a-row :gutter="14">
          <a-col :xs="24" :sm="8">
            <a-form-item label="Môn học" required class="!mb-3.5">
              <a-auto-complete
                v-model:value="form.subject"
                :options="subjectAutoOptions"
                placeholder="VD: Toán rời rạc"
                allow-clear
                style="width: 100%"
              />
            </a-form-item>
          </a-col>
          <a-col :xs="24" :sm="8">
            <a-form-item label="Chủ đề / Chương" class="!mb-3.5">
              <a-input v-model:value="form.topic" placeholder="VD: Đồ thị" />
            </a-form-item>
          </a-col>
          <a-col :xs="24" :sm="8">
            <a-form-item label="Độ khó" class="!mb-3.5">
              <a-select
                v-model:value="form.difficulty"
                :options="difficultyFormOptions"
                style="width: 100%"
              />
            </a-form-item>
          </a-col>
        </a-row>

        <a-form-item label="Nội dung câu hỏi" required class="!mb-3.5">
          <a-textarea
            v-model:value="form.content"
            :rows="3"
            placeholder="Nhập nội dung câu hỏi..."
          />
        </a-form-item>

        <a-row :gutter="14">
          <a-col v-for="letter in (['A', 'B', 'C', 'D'] as const)" :key="letter" :xs="24" :sm="12">
            <a-form-item :label="`Đáp án ${letter}`" :required="letter === 'A' || letter === 'B'" class="!mb-3.5">
              <a-input
                v-model:value="form[`opt${letter}`]"
                :placeholder="`Nhập lựa chọn ${letter}...`"
              />
            </a-form-item>
          </a-col>
        </a-row>

        <a-row :gutter="14">
          <a-col :xs="24" :sm="10">
            <a-form-item label="Đáp án đúng" class="!mb-1">
              <a-segmented
                v-model:value="form.correctAnswer"
                :options="['A', 'B', 'C', 'D']"
                block
              />
            </a-form-item>
          </a-col>
          <a-col :xs="24" :sm="14">
            <a-form-item label="Hình ảnh minh họa (tùy chọn)" class="!mb-1">
              <div class="grid grid-cols-[1fr_auto] items-center gap-2">
                <a-input
                  v-model:value="form.imageUrl"
                  placeholder="Đường dẫn ảnh hoặc tải ảnh lên..."
                  allow-clear
                />
                <a-button :loading="uploadingImage" @click="imageInputRef?.click()">
                  <template #icon><PictureOutlined /></template>
                  Tải ảnh
                </a-button>
              </div>
              <input
                ref="imageInputRef"
                type="file"
                accept="image/*"
                style="display: none"
                @change="handleQuestionImageUpload"
              />
            </a-form-item>
          </a-col>
        </a-row>

        <div v-if="form.imageUrl" class="mt-3">
          <img
            :src="resolveMediaUrl(form.imageUrl)"
            alt="Xem trước ảnh câu hỏi"
            class="max-h-36 rounded-md border border-[#f0f0f0] object-contain p-1"
          />
        </div>
      </a-form>
    </a-modal>

    <!-- MODAL 2: NHẬP HÀNG LOẠT TỪ WORD / EXCEL -->
    <a-modal
      v-model:open="showBulkModal"
      title="Nhập hàng loạt từ Word / Excel"
      width="760px"
      centered
      :ok-text="`Nhập ${bulkPreview.length} câu hỏi`"
      cancel-text="Hủy"
      :confirm-loading="savingBulk"
      :ok-button-props="{ disabled: bulkPreview.length === 0 }"
      @ok="submitBulkImport"
    >
      <div class="flex flex-col gap-4 mt-2">
        <a-card size="small" title="Thông tin phân loại chung">
          <a-row :gutter="12">
            <a-col :xs="24" :sm="8">
              <div class="text-xs font-medium text-[#595959] mb-1">
                Môn học chung <span class="text-[#ff4d4f]">*</span>
              </div>
              <a-auto-complete
                v-model:value="bulkMeta.subject"
                :options="subjectAutoOptions"
                placeholder="VD: Cơ sở dữ liệu"
                class="w-full"
              />
            </a-col>
            <a-col :xs="24" :sm="8">
              <div class="text-xs font-medium text-[#595959] mb-1">Chủ đề chung</div>
              <a-input v-model:value="bulkMeta.topic" placeholder="VD: Chuẩn hóa SQL" />
            </a-col>
            <a-col :xs="24" :sm="8">
              <div class="text-xs font-medium text-[#595959] mb-1">Độ khó mặc định</div>
              <a-select
                v-model:value="bulkMeta.difficulty"
                :options="difficultyFormOptions"
                class="w-full"
              />
            </a-col>
          </a-row>
        </a-card>

        <a-tabs v-model:activeKey="bulkTab">
          <a-tab-pane key="word" tab="Dán văn bản Word">
            <p class="text-xs text-[#6b7280] mb-2">
              Hỗ trợ định dạng: <code class="font-mono">Câu 1: ...</code>, đáp án <code class="font-mono">A. ... B. ... C. ... D. ...</code>, đánh dấu <code class="font-mono">*A.</code> hoặc dòng <code class="font-mono">Đáp án: B</code>.
            </p>
            <a-textarea
              v-model:value="wordRawText"
              :rows="6"
              class="font-mono text-xs"
              placeholder="Câu 1: 1 + 1 bằng mấy?&#10;A. 1&#10;*B. 2&#10;C. 3&#10;D. 4"
              @change="handleParseWord"
            />
          </a-tab-pane>

          <a-tab-pane key="excel" tab="Tải lên tệp Excel (.xlsx)">
            <div class="flex flex-wrap items-center justify-between gap-3 p-4 rounded-lg border border-dashed border-[#d9d9d9] bg-[#fafafa]">
              <div>
                <p class="text-sm font-medium text-[#1f2937] m-0">Chọn tệp Excel (.xlsx, .xls, .csv)</p>
                <p class="text-xs text-[#6b7280] mt-1 mb-0">
                  Cột: Nội dung | Đáp án A | Đáp án B | Đáp án C | Đáp án D | Đáp án đúng (A/B/C/D)
                </p>
              </div>
              <a-space>
                <a-button @click="downloadExcelTemplate">
                  <template #icon><DownloadOutlined /></template>
                  Tải tệp mẫu
                </a-button>
                <a-button type="primary" @click="excelInputRef?.click()">
                  <template #icon><UploadOutlined /></template>
                  Chọn tệp
                </a-button>
                <input
                  ref="excelInputRef"
                  type="file"
                  accept=".xlsx,.xls,.csv"
                  style="display: none"
                  @change="handleExcelUpload"
                />
              </a-space>
            </div>
          </a-tab-pane>
        </a-tabs>

        <!-- Xem trước câu hỏi -->
        <div class="space-y-2">
          <div class="flex items-center justify-between">
            <span class="text-xs font-semibold text-[#1f2937]">
              Xem trước câu hỏi hợp lệ ({{ bulkPreview.length }})
            </span>
            <a-button v-if="bulkPreview.length > 0" type="link" danger size="small" @click="clearBulkPreview">
              Xóa danh sách
            </a-button>
          </div>

          <a-empty v-if="bulkPreview.length === 0" description="Chưa có câu hỏi nào được phân tích." />

          <div v-else class="max-h-56 overflow-y-auto space-y-2 pr-1">
            <div
              v-for="(pq, idx) in bulkPreview"
              :key="idx"
              class="p-3 rounded-lg bg-[#fafafa] border border-[#f0f0f0] text-xs space-y-1"
            >
              <div class="flex items-start justify-between gap-2">
                <p class="font-medium text-[#1f2937] m-0">
                  <span class="font-mono text-[#8c8c8c] mr-1">#{{ idx + 1 }}</span>
                  {{ pq.content }}
                </p>
                <a-tag color="success" class="m-0 font-mono font-bold shrink-0">{{ pq.correctAnswer }}</a-tag>
              </div>
              <p class="text-[#6b7280] truncate m-0">
                A. {{ pq.optA }} | B. {{ pq.optB }} | C. {{ pq.optC }} | D. {{ pq.optD }}
              </p>
            </div>
          </div>
        </div>
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import type { TableColumnsType } from 'ant-design-vue'
import {
  UploadOutlined,
  PlusOutlined,
  DatabaseOutlined,
  CheckCircleOutlined,
  ExclamationCircleOutlined,
  FireOutlined,
  EditOutlined,
  DeleteOutlined,
  PictureOutlined,
  DownloadOutlined
} from '@ant-design/icons-vue'
import { useToast } from 'vue-toastification'
import api, { resolveMediaUrl } from '../api/axios'
import { parseWordText, type QuestionForm } from '../utils/questionParser'

interface QuestionBankItem {
  id: number
  subject: string
  topic: string
  difficulty: 'Easy' | 'Medium' | 'Hard' | string
  content: string
  optionsJSON: string | string[]
  correctAnswer: string
  points: number
  imageUrl?: string | null
  createdAt?: string
}

interface QuestionBankStats {
  total: number
  easy: number
  medium: number
  hard: number
}

const toast = useToast()

const loading = ref(false)
const items = ref<QuestionBankItem[]>([])
const subjects = ref<string[]>([])
const stats = ref<QuestionBankStats>({ total: 0, easy: 0, medium: 0, hard: 0 })

const questionColumns: TableColumnsType = [
  { title: 'STT', key: 'index', width: 64, align: 'center' },
  { title: 'Nội dung & Đáp án', key: 'content', dataIndex: 'content' },
  { title: 'Môn học / Chủ đề', key: 'meta', width: 170, align: 'center' },
  { title: 'Độ khó', key: 'difficulty', width: 120, align: 'center' },
  { title: 'Thao tác', key: 'actions', width: 165, align: 'left' }
]

const searchQuery = ref('')
const selectedSubject = ref<string>('')
const selectedDifficulty = ref<string>('')

const difficultyFilterOptions = [
  { value: '', label: 'Tất cả mức độ' },
  { value: 'Easy', label: 'Dễ' },
  { value: 'Medium', label: 'Trung bình' },
  { value: 'Hard', label: 'Khó' }
]

const difficultyFormOptions = [
  { value: 'Easy', label: 'Dễ' },
  { value: 'Medium', label: 'Trung bình' },
  { value: 'Hard', label: 'Khó' }
]

const subjectFilterOptions = computed(() => [
  { value: '', label: 'Tất cả môn học' },
  ...subjects.value.map(s => ({ value: s, label: s }))
])

const subjectAutoOptions = computed(() =>
  subjects.value.map(s => ({ value: s }))
)

const hasActiveFilters = computed(() =>
  Boolean(searchQuery.value.trim() || selectedSubject.value || selectedDifficulty.value)
)

let searchTimer: ReturnType<typeof setTimeout> | null = null
const debouncedFetch = () => {
  if (searchTimer) clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    fetchQuestions()
  }, 250)
}

const fetchQuestions = async () => {
  loading.value = true
  try {
    const params: Record<string, string> = {}
    if (selectedSubject.value) params.subject = selectedSubject.value
    if (selectedDifficulty.value) params.difficulty = selectedDifficulty.value
    if (searchQuery.value.trim()) params.search = searchQuery.value.trim()

    const res = await api.get('/QuestionBank', { params })
    items.value = res.data?.items || []
    subjects.value = res.data?.subjects || []
    stats.value = res.data?.stats || { total: 0, easy: 0, medium: 0, hard: 0 }
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể tải ngân hàng câu hỏi.')
  } finally {
    loading.value = false
  }
}

const resetFilters = () => {
  searchQuery.value = ''
  selectedSubject.value = ''
  selectedDifficulty.value = ''
  fetchQuestions()
}

const parseOptionsList = (raw: string | string[]) => {
  let arr: string[] = []
  if (Array.isArray(raw)) {
    arr = raw
  } else if (typeof raw === 'string') {
    try {
      const parsed = JSON.parse(raw)
      if (Array.isArray(parsed)) arr = parsed
    } catch {
      arr = []
    }
  }

  const letters = ['A', 'B', 'C', 'D'] as const
  return letters.map((letter, idx) => {
    const rawStr = arr[idx] ? String(arr[idx]) : ''
    const match = rawStr.match(/^[A-D]\s*[\.:\)]\s*(.*)$/i)
    return {
      letter,
      text: match ? match[1].trim() : rawStr.trim()
    }
  })
}

const buildOptionsJSON = (q: { optA: string; optB: string; optC: string; optD: string }) => {
  const opts = [
    q.optA.trim() ? `A. ${q.optA.trim()}` : '',
    q.optB.trim() ? `B. ${q.optB.trim()}` : '',
    q.optC.trim() ? `C. ${q.optC.trim()}` : '',
    q.optD.trim() ? `D. ${q.optD.trim()}` : ''
  ].filter(Boolean)
  return JSON.stringify(opts)
}

const isCorrectOption = (correctAnswer: string, letter: string) => {
  const norm = (correctAnswer || '').trim().toUpperCase().charAt(0)
  return norm === letter
}

const difficultyLabel = (diff: string) => {
  if (diff === 'Easy') return 'Dễ'
  if (diff === 'Medium') return 'Trung bình'
  if (diff === 'Hard') return 'Khó'
  return diff || 'Trung bình'
}

const difficultyTagColor = (diff: string) => {
  if (diff === 'Easy') return 'green'
  if (diff === 'Hard') return 'red'
  return 'orange'
}

// Modal Thêm / Sửa câu hỏi
const showEditModal = ref(false)
const editingId = ref<number | null>(null)
const savingForm = ref(false)
const uploadingImage = ref(false)
const imageInputRef = ref<HTMLInputElement | null>(null)

const form = ref({
  subject: '',
  topic: '',
  difficulty: 'Medium',
  content: '',
  optA: '',
  optB: '',
  optC: '',
  optD: '',
  correctAnswer: 'A',
  imageUrl: ''
})

const openCreateModal = () => {
  editingId.value = null
  form.value = {
    subject: selectedSubject.value || '',
    topic: '',
    difficulty: selectedDifficulty.value || 'Medium',
    content: '',
    optA: '',
    optB: '',
    optC: '',
    optD: '',
    correctAnswer: 'A',
    imageUrl: ''
  }
  showEditModal.value = true
}

const openEditModal = (item: QuestionBankItem) => {
  editingId.value = item.id
  const parsed = parseOptionsList(item.optionsJSON)
  form.value = {
    subject: item.subject || '',
    topic: item.topic || '',
    difficulty: item.difficulty || 'Medium',
    content: item.content || '',
    optA: parsed[0]?.text || '',
    optB: parsed[1]?.text || '',
    optC: parsed[2]?.text || '',
    optD: parsed[3]?.text || '',
    correctAnswer: (item.correctAnswer || 'A').trim().toUpperCase().charAt(0) || 'A',
    imageUrl: item.imageUrl || ''
  }
  showEditModal.value = true
}

const closeEditModal = () => {
  showEditModal.value = false
}

const handleQuestionImageUpload = async (event: Event) => {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return

  uploadingImage.value = true
  try {
    const formData = new FormData()
    formData.append('file', file)
    const res = await api.post('/Question/upload-image', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
    form.value.imageUrl = res.data.imageUrl || res.data.ImageUrl || ''
    toast.success('Đã tải ảnh minh họa thành công!')
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể tải ảnh minh họa.')
  } finally {
    uploadingImage.value = false
    input.value = ''
  }
}

const submitQuestionForm = async () => {
  if (!form.value.subject.trim() || !form.value.content.trim()) {
    toast.warning('Vui lòng nhập môn học và nội dung câu hỏi.')
    return
  }
  if (!form.value.optA.trim() || !form.value.optB.trim()) {
    toast.warning('Vui lòng nhập ít nhất đáp án A và đáp án B.')
    return
  }

  savingForm.value = true
  try {
    const payload = {
      subject: form.value.subject.trim(),
      topic: form.value.topic.trim(),
      difficulty: form.value.difficulty || 'Medium',
      content: form.value.content.trim(),
      optionsJSON: buildOptionsJSON(form.value),
      correctAnswer: form.value.correctAnswer,
      points: 1,
      imageUrl: form.value.imageUrl.trim() || null
    }

    if (editingId.value) {
      await api.put(`/QuestionBank/${editingId.value}`, payload)
      toast.success('Đã cập nhật câu hỏi!')
    } else {
      await api.post('/QuestionBank', payload)
      toast.success('Đã thêm câu hỏi vào ngân hàng!')
    }
    closeEditModal()
    await fetchQuestions()
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể lưu câu hỏi.')
  } finally {
    savingForm.value = false
  }
}

// Xóa câu hỏi
const deletingId = ref<number | null>(null)
const handleDelete = async (item: QuestionBankItem) => {
  deletingId.value = item.id
  try {
    await api.delete(`/QuestionBank/${item.id}`)
    toast.success('Đã xóa câu hỏi.')
    await fetchQuestions()
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể xóa câu hỏi.')
  } finally {
    deletingId.value = null
  }
}

// Modal Nhập hàng loạt (Word / Excel)
const showBulkModal = ref(false)
const bulkTab = ref<'word' | 'excel'>('word')
const wordRawText = ref('')
const bulkPreview = ref<QuestionForm[]>([])
const savingBulk = ref(false)
const excelInputRef = ref<HTMLInputElement | null>(null)

const bulkMeta = ref({
  subject: '',
  topic: '',
  difficulty: 'Medium'
})

const openBulkModal = () => {
  bulkMeta.value = {
    subject: selectedSubject.value || '',
    topic: '',
    difficulty: selectedDifficulty.value || 'Medium'
  }
  wordRawText.value = ''
  bulkPreview.value = []
  bulkTab.value = 'word'
  showBulkModal.value = true
}

const closeBulkModal = () => {
  showBulkModal.value = false
}

const clearBulkPreview = () => {
  wordRawText.value = ''
  bulkPreview.value = []
}

const handleParseWord = () => {
  bulkPreview.value = parseWordText(wordRawText.value)
}

const downloadExcelTemplate = async () => {
  const XLSX = await import('xlsx')
  const ws = XLSX.utils.aoa_to_sheet([
    ['Nội dung câu hỏi', 'Đáp án A', 'Đáp án B', 'Đáp án C', 'Đáp án D', 'Đáp án đúng (A/B/C/D)'],
    ['1 + 1 bằng mấy?', '1', '2', '3', '4', 'B'],
    ['Thủ đô của Việt Nam là?', 'Hà Nội', 'Hồ Chí Minh', 'Đà Nẵng', 'Hải Phòng', 'A']
  ])
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'Template')
  XLSX.writeFile(wb, 'Mau_Ngan_Hang_Cau_Hoi.xlsx')
}

const handleExcelUpload = (event: Event) => {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  if (!file) return

  const reader = new FileReader()
  reader.onload = async (e) => {
    try {
      const XLSX = await import('xlsx')
      const data = new Uint8Array(e.target?.result as ArrayBuffer)
      const workbook = XLSX.read(data, { type: 'array' })
      const firstSheet = workbook.Sheets[workbook.SheetNames[0]]
      const rows = XLSX.utils.sheet_to_json(firstSheet, { header: 1 }) as any[][]

      const parsed: QuestionForm[] = []
      for (let i = 1; i < rows.length; i++) {
        const row = rows[i]
        if (!row || row.length < 6 || !row[0]) continue

        const rawAns = String(row[5] || 'A').trim().toUpperCase().replace(/[^A-D]/g, '')
        const normalizedAns = ['A', 'B', 'C', 'D'].includes(rawAns.charAt(0)) ? rawAns.charAt(0) : 'A'

        parsed.push({
          content: String(row[0] || '').trim(),
          optA: String(row[1] || '').trim(),
          optB: String(row[2] || '').trim(),
          optC: String(row[3] || '').trim(),
          optD: String(row[4] || '').trim(),
          correctAnswer: normalizedAns
        })
      }

      if (parsed.length > 0) {
        bulkPreview.value = parsed
        toast.success(`Đã đọc ${parsed.length} câu hỏi từ tệp Excel!`)
      } else {
        toast.warning('Không tìm thấy dữ liệu hợp lệ trong tệp Excel.')
      }
    } catch {
      toast.error('Lỗi khi đọc tệp Excel!')
    } finally {
      if (excelInputRef.value) excelInputRef.value.value = ''
    }
  }
  reader.readAsArrayBuffer(file)
}

const submitBulkImport = async () => {
  if (!bulkMeta.value.subject.trim()) {
    toast.warning('Vui lòng nhập Môn học chung trước khi lưu.')
    return
  }
  if (bulkPreview.value.length === 0) {
    toast.warning('Chưa có câu hỏi nào để nhập.')
    return
  }
  if (bulkPreview.value.length > 500) {
    toast.warning('Mỗi lần nhập tối đa 500 câu hỏi.')
    return
  }

  savingBulk.value = true
  try {
    await api.post('/QuestionBank/bulk', {
      subject: bulkMeta.value.subject.trim(),
      topic: bulkMeta.value.topic.trim(),
      difficulty: bulkMeta.value.difficulty || 'Medium',
      questions: bulkPreview.value.map(q => ({
        content: q.content,
        optionsJSON: buildOptionsJSON(q),
        correctAnswer: q.correctAnswer || 'A',
        points: 1,
        imageUrl: q.imageUrl || null
      }))
    })
    toast.success(`Đã nhập thành công ${bulkPreview.value.length} câu hỏi vào ngân hàng!`)
    closeBulkModal()
    await fetchQuestions()
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể nhập hàng loạt câu hỏi.')
  } finally {
    savingBulk.value = false
  }
}

onMounted(() => {
  fetchQuestions()
})
</script>
