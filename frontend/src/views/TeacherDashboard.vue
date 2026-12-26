<template>
  <div class="max-w-7xl mx-auto flex flex-col gap-5 pb-8">
    <!-- 1. Tiêu đề trang -->
    <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
      <div class="min-w-0">
        <h1 class="text-2xl font-semibold text-[#1f2937] tracking-tight leading-tight m-0">
          Tổng quan hệ thống
        </h1>
        <p class="text-sm text-[#6b7280] mt-1 mb-0">
          Xin chào <span class="font-medium text-[#1f2937]">{{ auth.fullName || 'Giám thị' }}</span>, theo dõi danh sách ca thi và tình trạng an ninh khảo thí AI.
        </p>
      </div>

      <a-space wrap>
        <a-button @click="exportCSV">
          <template #icon><DownloadOutlined /></template>
          Xuất báo cáo CSV
        </a-button>
        <a-button type="primary" @click="router.push('/teacher/create-exam')">
          <template #icon><PlusOutlined /></template>
          Tạo đề thi
        </a-button>
      </a-space>
    </div>

    <!-- 2. Thẻ chỉ số KPI (icon có màu phân biệt chuẩn Ant Design) -->
    <a-row :gutter="[16, 16]">
      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '16px 20px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-4">
            <div
              class="w-11 h-11 rounded-xl flex items-center justify-center shrink-0 text-xl"
              style="background-color: #e6f4ff; color: #1677ff"
            >
              <BookOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Tổng đề thi</div>
              <div class="text-2xl font-bold text-[#1f1f1f] leading-tight mt-0.5 num">{{ exams.length }}</div>
            </div>
          </div>
        </a-card>
      </a-col>

      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '16px 20px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-4">
            <div
              class="w-11 h-11 rounded-xl flex items-center justify-center shrink-0 text-xl"
              style="background-color: #f6ffed; color: #52c41a"
            >
              <TeamOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Lượt làm bài</div>
              <div class="text-2xl font-bold text-[#1f1f1f] leading-tight mt-0.5 num">{{ totalSessionsCount }}</div>
            </div>
          </div>
        </a-card>
      </a-col>

      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '16px 20px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-4">
            <div
              class="w-11 h-11 rounded-xl flex items-center justify-center shrink-0 text-xl"
              style="background-color: #fff1f0; color: #ff4d4f"
            >
              <AlertOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Cảnh báo AI</div>
              <div
                class="text-2xl font-bold leading-tight mt-0.5 num"
                :style="{ color: logs.length > 0 ? '#ff4d4f' : '#1f1f1f' }"
              >
                {{ logs.length }}
              </div>
            </div>
          </div>
        </a-card>
      </a-col>

      <a-col :xs="24" :sm="12" :lg="6">
        <a-card :bordered="true" :body-style="{ padding: '16px 20px' }" class="rounded-lg shadow-xs h-full">
          <div class="flex items-center gap-4">
            <div
              class="w-11 h-11 rounded-xl flex items-center justify-center shrink-0 text-xl"
              style="background-color: #fff7e6; color: #fa8c16"
            >
              <RiseOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Tỷ lệ vi phạm</div>
              <div class="text-2xl font-bold text-[#1f1f1f] leading-tight mt-0.5 num">
                {{ safeViolationRateNumber }}<span class="text-base font-semibold ml-0.5">%</span>
              </div>
            </div>
          </div>
        </a-card>
      </a-col>
    </a-row>

    <!-- 3. Phân tích tuân thủ và vi phạm AI -->
    <a-card :bordered="false" class="shadow-xs" title="Phân tích tuân thủ và vi phạm AI">
      <template #extra>
        <a-button type="link" size="small" @click="router.push('/teacher/logs')">
          Mở nhật ký vi phạm và bản đồ nhiệt
          <template #icon><ArrowRightOutlined /></template>
        </a-button>
      </template>

      <a-row :gutter="[24, 24]" align="middle">
        <a-col :xs="24" :lg="10">
          <div class="flex items-center gap-6">
            <div class="w-28 h-28 shrink-0 relative">
              <Doughnut v-if="chartData.datasets[0].data.length" :data="chartData" :options="chartOptions" />
              <div class="absolute inset-0 flex flex-col items-center justify-center pointer-events-none">
                <span class="text-lg font-semibold text-[#1f2937] leading-none">{{ safeComplianceRate }}</span>
                <span class="text-[11px] text-[#8c8c8c] mt-1">{{ totalSessionsCount > 0 ? 'Tuân thủ' : 'Chưa có ca' }}</span>
              </div>
            </div>

            <div class="flex-1 min-w-0 space-y-3 text-sm">
              <div class="flex items-center justify-between gap-2 pb-2 border-b border-[#f0f0f0]">
                <a-badge status="success" text="Phiên hợp lệ" />
                <span class="font-semibold text-[#1f2937]">{{ cleanSessionsCount }} ca</span>
              </div>
              <div class="flex items-center justify-between gap-2">
                <a-badge status="error" text="Phiên có cảnh báo" />
                <span class="font-semibold text-[#1f2937]">{{ flaggedSessionsCount }} ca</span>
              </div>
            </div>
          </div>
        </a-col>

        <a-col :xs="24" :lg="14">
          <div class="space-y-3">
            <div class="flex items-center justify-between text-sm">
              <span class="font-medium text-[#1f2937]">Phân loại sự vụ AI ghi nhận</span>
              <a-tag color="blue">{{ logs.length }} sự vụ</a-tag>
            </div>

            <div class="space-y-2.5">
              <div>
                <div class="flex items-center justify-between text-xs mb-1">
                  <span class="text-[#595959]">Khuôn mặt sinh trắc</span>
                  <span class="font-medium text-[#1f2937]">{{ faceLogsCount }} vụ ({{ facePercent }}%)</span>
                </div>
                <a-progress :percent="facePercent" :show-info="false" stroke-color="#ff4d4f" size="small" />
              </div>

              <div>
                <div class="flex items-center justify-between text-xs mb-1">
                  <span class="text-[#595959]">Rời màn hình / chuyển thẻ</span>
                  <span class="font-medium text-[#1f2937]">{{ tabLogsCount }} vụ ({{ tabPercent }}%)</span>
                </div>
                <a-progress :percent="tabPercent" :show-info="false" stroke-color="#faad14" size="small" />
              </div>

              <div>
                <div class="flex items-center justify-between text-xs mb-1">
                  <span class="text-[#595959]">Âm thanh môi trường</span>
                  <span class="font-medium text-[#1f2937]">{{ audioLogsCount }} vụ ({{ audioPercent }}%)</span>
                </div>
                <a-progress :percent="audioPercent" :show-info="false" stroke-color="#1677ff" size="small" />
              </div>
            </div>
          </div>
        </a-col>
      </a-row>
    </a-card>

    <!-- 4. Bảng danh sách đề thi -->
    <a-card :bordered="false" class="shadow-xs">
      <template #title>
        <div class="flex items-center gap-2">
          <span>Danh sách đề thi</span>
          <a-tag color="blue">{{ filteredExams.length }} đề</a-tag>
        </div>
      </template>

      <template #extra>
        <a-space wrap>
          <a-input-search
            v-model:value="examSearchQuery"
            placeholder="Tìm theo tên đề, mã phòng..."
            allow-clear
            style="width: 260px"
          />
          <a-button @click="router.push('/teacher/create-exam')">
            <template #icon><PlusOutlined /></template>
            Thêm đề thi
          </a-button>
        </a-space>
      </template>

      <div class="mb-4 overflow-x-auto">
        <a-segmented v-model:value="examFilterStatus" :options="filterSegmentOptions" />
      </div>

      <a-table
        :columns="examColumns"
        :data-source="filteredExams"
        :loading="loading"
        row-key="id"
        :pagination="{
          pageSize: 10,
          showSizeChanger: true,
          showTotal: (total: number) => `Tổng ${total} đề thi`
        }"
        :scroll="{ x: 960 }"
      >
        <template #emptyText>
          <a-empty description="Không tìm thấy đề thi phù hợp">
            <a-button v-if="examSearchQuery || examFilterStatus !== 'all'" size="small" @click="resetExamFilters">
              Xem tất cả đề thi
            </a-button>
          </a-empty>
        </template>

        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'title'">
            <div class="min-w-0">
              <div class="flex items-center gap-1.5 flex-wrap">
                <span class="font-semibold text-[#1f2937]">{{ record.title }}</span>
                <a-tag v-if="record.courseClassCode" color="blue" :title="record.courseClassName">
                  Lớp {{ record.courseClassCode }}
                </a-tag>
                <a-tag v-if="record.requireWhitelist" color="orange">
                  Khóa danh sách lớp
                </a-tag>
                <a-tag v-if="record.activeSessionsCount > 0" color="green">
                  {{ record.activeSessionsCount }} đang thi
                </a-tag>
              </div>
              <div v-if="(isAdmin && record.createdByName) || record.description" class="flex items-center gap-2 text-xs text-[#8c8c8c] mt-0.5 min-w-0">
                <span v-if="isAdmin && record.createdByName" class="text-[#595959] font-medium shrink-0">
                  GV: {{ record.createdByName }}<span v-if="record.createdByUsername" class="text-[#8c8c8c] font-normal"> (@{{ record.createdByUsername }})</span>
                </span>
                <span v-if="isAdmin && record.createdByName && record.description" class="text-[#d9d9d9] shrink-0">•</span>
                <span v-if="record.description" class="truncate max-w-md">
                  {{ record.description }}
                </span>
              </div>
            </div>
          </template>

          <template v-else-if="column.key === 'status'">
            <a-badge
              :status="getExamStatus(record).badgeStatus"
              :text="getExamStatus(record).text"
            />
          </template>

          <template v-else-if="column.key === 'specs'">
            <a-space :size="4" split="|">
              <span class="text-xs"><strong>{{ record.durationMinutes }}</strong> phút</span>
              <span class="text-xs"><strong>{{ record.questions?.length || 0 }}</strong> câu</span>
              <span class="text-xs"><strong>{{ record.sessionsCount || 0 }}</strong> lượt thi</span>
            </a-space>
          </template>

          <template v-else-if="column.key === 'accessCode'">
            <a-tooltip title="Nhấn để sao chép mã phòng">
              <a-button size="small" @click="copyPin(record.accessCode)">
                <span class="font-mono font-semibold">{{ record.accessCode }}</span>
                <template #icon><CopyOutlined /></template>
              </a-button>
            </a-tooltip>
          </template>

          <template v-else-if="column.key === 'actions'">
            <div class="flex items-center justify-start gap-2 whitespace-nowrap">
              <a-tooltip title="Vào phòng giám sát trực tiếp thí sinh">
                <a-button size="small" type="primary" ghost @click="router.push('/teacher/exam/' + record.id + '/live')">
                  <template #icon><VideoCameraOutlined /></template>
                  Giám sát
                </a-button>
              </a-tooltip>

              <a-tooltip title="Xem bảng điểm và phân tích câu hỏi">
                <a-button size="small" type="primary" @click="router.push('/teacher/exam/' + record.id + '/leaderboard')">
                  <template #icon><BarChartOutlined /></template>
                  Bảng điểm
                </a-button>
              </a-tooltip>

              <a-dropdown placement="bottomRight" :trigger="['click']">
                <a-tooltip title="Thêm thao tác">
                  <a-button
                    size="small"
                    :loading="deletingExamId === record.id"
                    aria-label="Thêm thao tác cho đề thi"
                  >
                    <template #icon><MoreOutlined /></template>
                  </a-button>
                </a-tooltip>

                <template #overlay>
                  <a-menu @click="({ key }: any) => handleExamActionMenu(String(key), record)">
                    <a-menu-item key="preview">
                      <template #icon><EyeOutlined /></template>
                      <span>Xem trước đề thi</span>
                    </a-menu-item>
                    <a-menu-item key="edit">
                      <template #icon><EditOutlined /></template>
                      <span>Chỉnh sửa đề thi</span>
                    </a-menu-item>
                    <a-menu-divider />
                    <a-menu-item v-if="record.isArchived" key="restore">
                      <template #icon><UndoOutlined /></template>
                      <span>Khôi phục ca thi</span>
                    </a-menu-item>
                    <a-menu-item v-else-if="record.sessionsCount > 0" key="archive">
                      <template #icon><InboxOutlined /></template>
                      <span>Lưu trữ ca thi</span>
                    </a-menu-item>
                    <a-menu-item v-else key="delete" danger>
                      <template #icon><DeleteOutlined /></template>
                      <span>Xóa đề thi nháp</span>
                    </a-menu-item>
                  </a-menu>
                </template>
              </a-dropdown>
            </div>
          </template>
        </template>
      </a-table>
    </a-card>

    <!-- MODAL XEM TRƯỚC ĐỀ THI -->
    <a-modal
      v-model:open="showPreviewModal"
      :title="previewExamData?.title || 'Xem trước đề thi'"
      width="780px"
      centered
      :footer="null"
    >
      <a-spin :spinning="isPreviewLoading" tip="Đang tải chi tiết đề thi...">
        <div v-if="previewExamData" class="space-y-4">
          <div class="flex flex-wrap items-center gap-2">
            <a-tag color="blue">Mã phòng: {{ previewExamData.accessCode }}</a-tag>
            <a-tag>{{ previewExamData.durationMinutes }} phút</a-tag>
            <a-tag>{{ previewExamData.questions?.length || 0 }} câu hỏi</a-tag>
            <a-tag v-if="previewExamData.shuffleQuestions" color="cyan">Xáo trộn câu hỏi</a-tag>
            <a-tag v-if="previewExamData.requireWhitelist" color="orange">Khóa danh sách lớp</a-tag>
          </div>

          <p class="text-xs text-[#6b7280] m-0">
            {{ previewExamData.description || 'Không có mô tả bổ sung' }}
          </p>

          <a-empty
            v-if="!previewExamData.questions || previewExamData.questions.length === 0"
            description="Đề thi này hiện chưa có câu hỏi nào."
          />

          <div v-else class="max-h-[55vh] overflow-y-auto flex flex-col gap-3 pr-1">
            <a-card
              v-for="(q, idx) in previewExamData.questions"
              :key="q.id || idx"
              size="small"
            >
              <template #title>
                <span class="text-sm font-medium whitespace-normal">
                  <span class="text-[#1677ff] mr-1">Câu {{ Number(idx) + 1 }}:</span>
                  {{ q.content }}
                </span>
              </template>
              <template #extra>
                <a-tag>{{ q.points || 1 }} điểm</a-tag>
              </template>

              <a-row :gutter="[8, 8]">
                <a-col
                  v-for="(opt, optIdx) in parseOptions(q.optionsJSON)"
                  :key="optIdx"
                  :xs="24"
                  :sm="12"
                >
                  <div
                    class="p-2.5 rounded-md border text-xs flex items-center justify-between gap-2"
                    :class="isCorrectOption(opt, q.correctAnswer)
                      ? 'bg-[#f6ffed] border-[#b7eb8f] text-[#1f2937] font-semibold'
                      : 'bg-[#fafafa] border-[#f0f0f0] text-[#595959]'"
                  >
                    <span class="truncate">{{ opt }}</span>
                    <a-tag v-if="isCorrectOption(opt, q.correctAnswer)" color="success" class="m-0 shrink-0">
                      Đáp án đúng
                    </a-tag>
                  </div>
                </a-col>
              </a-row>
            </a-card>
          </div>

          <a-divider class="my-3" />

          <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <span class="text-xs text-[#6b7280]">
              Khung giờ thi: {{ formatDateTime(previewExamData.startTime) }} đến {{ formatDateTime(previewExamData.endTime) }}
            </span>
            <a-space>
              <a-button @click="showPreviewModal = false">Đóng</a-button>
              <a-button
                type="primary"
                @click="router.push('/teacher/create-exam?edit=' + previewExamData.id)"
              >
                <template #icon><EditOutlined /></template>
                Chỉnh sửa đề thi
              </a-button>
            </a-space>
          </div>
        </div>
      </a-spin>
    </a-modal>

    <!-- MODAL XÁC NHẬN LƯU TRỮ CA THI -->
    <a-modal
      v-model:open="showArchiveModal"
      title="Lưu trữ ca thi"
      ok-text="Xác nhận lưu trữ"
      cancel-text="Hủy bỏ"
      centered
      :confirm-loading="isArchiving"
      @ok="handleExecuteArchive"
    >
      <div class="space-y-3">
        <p class="text-sm text-[#1f2937] m-0">
          Đề thi <strong>“{{ examToArchive?.title }}”</strong> (Mã phòng: <strong class="font-mono">{{ examToArchive?.accessCode }}</strong>) đã ghi nhận <strong>{{ examToArchive?.sessionsCount || 0 }}</strong> lượt làm bài.
        </p>
        <a-alert
          type="warning"
          show-icon
          message="Bảo toàn quy chế khảo thí và bằng chứng AI"
          description="Theo quy định thanh tra khảo thí, ca thi không thể xóa cứng nhằm bảo vệ dữ liệu điểm số và bằng chứng AI phục vụ phúc khảo. Ca thi sẽ được chuyển vào mục Lưu trữ và có thể khôi phục bất cứ lúc nào."
        />
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Modal, type TableColumnsType } from 'ant-design-vue'
import {
  DownloadOutlined,
  PlusOutlined,
  BookOutlined,
  TeamOutlined,
  AlertOutlined,
  RiseOutlined,
  ArrowRightOutlined,
  CopyOutlined,
  EyeOutlined,
  EditOutlined,
  VideoCameraOutlined,
  BarChartOutlined,
  UndoOutlined,
  InboxOutlined,
  DeleteOutlined,
  MoreOutlined
} from '@ant-design/icons-vue'
import { useAuthStore } from '../stores/auth'
import api from '../api/axios'
import { useToast } from 'vue-toastification'

import { Chart as ChartJS, ArcElement, Tooltip, Legend } from 'chart.js'
import { Doughnut } from 'vue-chartjs'
ChartJS.register(ArcElement, Tooltip, Legend)

const router = useRouter()
const toast = useToast()
const auth = useAuthStore()
const isAdmin = computed(() => auth.role === 'Admin')

const loading = ref(false)
const logs = ref<any[]>([])
const exams = ref<any[]>([])
const examSearchQuery = ref('')
const examFilterStatus = ref<'all' | 'active' | 'completed' | 'whitelist' | 'archived'>('all')

const archivedExamsCount = computed(() => exams.value.filter(e => e.isArchived).length)
const activeExamsCount = computed(() => exams.value.filter(e => !e.isArchived).length)

const filterSegmentOptions = computed(() => [
  { value: 'all', label: `Tất cả (${activeExamsCount.value})` },
  { value: 'active', label: 'Đang mở thi' },
  { value: 'completed', label: 'Đã kết thúc' },
  { value: 'whitelist', label: 'Khóa danh sách lớp' },
  { value: 'archived', label: `Lưu trữ (${archivedExamsCount.value})` }
])

const examColumns: TableColumnsType = [
  { title: 'Đề thi', key: 'title', dataIndex: 'title', width: 320 },
  { title: 'Trạng thái', key: 'status', width: 135 },
  { title: 'Thông số', key: 'specs', width: 210 },
  { title: 'Mã phòng', key: 'accessCode', dataIndex: 'accessCode', width: 125 },
  { title: 'Thao tác', key: 'actions', align: 'left', width: 250 }
]

const handleExamActionMenu = (key: string, record: any) => {
  if (key === 'preview') {
    openExamPreview(record.id)
  } else if (key === 'edit') {
    router.push('/teacher/create-exam?edit=' + record.id)
  } else if (key === 'archive') {
    confirmArchiveExam(record)
  } else if (key === 'restore') {
    Modal.confirm({
      title: 'Khôi phục ca thi',
      content: `Khôi phục ca thi "${record.title}" về danh sách hoạt động?`,
      okText: 'Khôi phục',
      cancelText: 'Hủy',
      centered: true,
      onOk: () => handleToggleArchive(record)
    })
  } else if (key === 'delete') {
    Modal.confirm({
      title: `Xóa vĩnh viễn đề thi nháp "${record.title}"?`,
      content: 'Toàn bộ câu hỏi và lịch sử liên kết với đề thi nháp này sẽ bị xóa.',
      okText: 'Xóa vĩnh viễn',
      cancelText: 'Hủy bỏ',
      okButtonProps: { danger: true, type: 'primary' },
      centered: true,
      onOk: () => handleDeleteExamDirect(record)
    })
  }
}

const resetExamFilters = () => {
  examSearchQuery.value = ''
  examFilterStatus.value = 'all'
}

const copyPin = (pin: string) => {
  if (!pin) return
  navigator.clipboard.writeText(pin)
  toast.success(`Đã sao chép mã phòng ${pin} vào bộ nhớ tạm!`)
}

// ==================== XEM TRƯỚC ĐỀ THI ====================
const showPreviewModal = ref(false)
const isPreviewLoading = ref(false)
const previewExamData = ref<any>(null)

const openExamPreview = async (examId: number) => {
  showPreviewModal.value = true
  isPreviewLoading.value = true
  previewExamData.value = null
  try {
    const res = await api.get(`/Exam/${examId}`)
    previewExamData.value = res.data
  } catch (err: any) {
    console.error('Failed to fetch exam details for preview:', err)
    toast.error('Không thể tải chi tiết đề thi.')
    showPreviewModal.value = false
  } finally {
    isPreviewLoading.value = false
  }
}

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

const isCorrectOption = (opt: string, correctAnswer: string): boolean => {
  if (!opt || !correctAnswer) return false
  const trimmedOpt = opt.trim().toLowerCase()
  const trimmedAns = correctAnswer.trim().toLowerCase()
  if (trimmedOpt === trimmedAns) return true
  const prefixMatch = trimmedOpt.match(/^([a-d])\s*[\.:\)]\s*(.*)$/i)
  if (prefixMatch) {
    const letter = prefixMatch[1]
    const text = prefixMatch[2].trim()
    if (letter === trimmedAns || text === trimmedAns) return true
  }
  return false
}

const formatDateTime = (dateStr?: string) => {
  if (!dateStr) return '---'
  try {
    return new Date(dateStr).toLocaleString('vi-VN', {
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

// ==================== XÓA ĐỀ THI NHÁP ====================
const deletingExamId = ref<number | null>(null)

const handleDeleteExamDirect = async (exam: any) => {
  if (!exam) return
  deletingExamId.value = exam.id
  try {
    await api.delete(`/Exam/${exam.id}`)
    toast.success(`Đã xóa vĩnh viễn đề thi "${exam.title}" thành công!`)
    await fetchData()
  } catch (err: any) {
    console.error('Failed to delete exam:', err)
    const msg = err?.response?.data?.message || 'Không thể xóa đề thi này.'
    toast.error(msg)
  } finally {
    deletingExamId.value = null
  }
}

// ==================== LƯU TRỮ / KHÔI PHỤC CA THI ====================
const showArchiveModal = ref(false)
const examToArchive = ref<any>(null)
const isArchiving = ref(false)

const confirmArchiveExam = (exam: any) => {
  examToArchive.value = exam
  showArchiveModal.value = true
}

const handleExecuteArchive = async () => {
  if (!examToArchive.value) return
  isArchiving.value = true
  try {
    const res = await api.put(`/Exam/${examToArchive.value.id}/archive`)
    toast.success(res.data?.message || 'Đã lưu trữ ca thi thành công! Bằng chứng AI và điểm số được bảo toàn an toàn.')
    showArchiveModal.value = false
    examToArchive.value = null
    await fetchData()
  } catch (err: any) {
    console.error('Failed to archive exam:', err)
    toast.error(err?.response?.data?.message || 'Không thể lưu trữ ca thi này.')
  } finally {
    isArchiving.value = false
  }
}

const handleToggleArchive = async (exam: any) => {
  try {
    const res = await api.put(`/Exam/${exam.id}/archive`)
    toast.success(res.data?.message || 'Đã cập nhật trạng thái ca thi!')
    await fetchData()
  } catch (err: any) {
    console.error('Failed to toggle archive:', err)
    toast.error(err?.response?.data?.message || 'Không thể thao tác lúc này.')
  }
}

const getExamStatus = (exam: any): { text: string; badgeStatus: 'warning' | 'processing' | 'success' | 'default'; type: string } => {
  if (exam.isArchived) {
    return { text: 'Đã lưu trữ', badgeStatus: 'warning', type: 'archived' }
  }
  const now = new Date()
  const start = new Date(exam.startTime)
  const end = new Date(exam.endTime)
  if (now < start) {
    return { text: 'Sắp diễn ra', badgeStatus: 'processing', type: 'upcoming' }
  } else if (now >= start && now <= end) {
    return { text: 'Đang mở thi', badgeStatus: 'success', type: 'active' }
  } else {
    return { text: 'Đã kết thúc', badgeStatus: 'default', type: 'completed' }
  }
}

const filteredExams = computed(() => {
  let list = exams.value

  if (examFilterStatus.value === 'archived') {
    list = list.filter(e => e.isArchived)
  } else {
    list = list.filter(e => !e.isArchived)

    if (examFilterStatus.value === 'active') {
      list = list.filter(e => getExamStatus(e).type === 'active')
    } else if (examFilterStatus.value === 'completed') {
      list = list.filter(e => getExamStatus(e).type === 'completed')
    } else if (examFilterStatus.value === 'whitelist') {
      list = list.filter(e => e.requireWhitelist)
    }
  }

  if (examSearchQuery.value.trim()) {
    const q = examSearchQuery.value.toLowerCase().trim()
    list = list.filter(e =>
      (e.title && e.title.toLowerCase().includes(q)) ||
      (e.accessCode && e.accessCode.toLowerCase().includes(q)) ||
      (e.createdByName && e.createdByName.toLowerCase().includes(q)) ||
      (e.createdByUsername && e.createdByUsername.toLowerCase().includes(q))
    )
  }

  return list
})

const faceLogsCount = computed(() => {
  return logs.value.filter(l => {
    const t = (l.cheatingType || '').toLowerCase()
    return t.includes('mặt') || t.includes('face') || t.includes('người')
  }).length
})

const tabLogsCount = computed(() => {
  return logs.value.filter(l => {
    const t = (l.cheatingType || '').toLowerCase()
    return t.includes('tab') || t.includes('màn hình') || t.includes('cửa sổ')
  }).length
})

const audioLogsCount = computed(() => {
  return logs.value.filter(l => {
    const t = (l.cheatingType || '').toLowerCase()
    return t.includes('âm thanh') || t.includes('ồn') || t.includes('audio') || t.includes('nói')
  }).length
})

const facePercent = computed(() => {
  if (logs.value.length === 0) return 0
  return Math.round((faceLogsCount.value / logs.value.length) * 100)
})

const tabPercent = computed(() => {
  if (logs.value.length === 0) return 0
  return Math.round((tabLogsCount.value / logs.value.length) * 100)
})

const audioPercent = computed(() => {
  if (logs.value.length === 0) return 0
  return Math.round((audioLogsCount.value / logs.value.length) * 100)
})

const totalSessionsCount = computed(() => {
  return exams.value.reduce((sum, exam) => sum + (Number(exam.sessionsCount) || 0), 0)
})

const flaggedSessionsCount = computed(() => {
  const uniqueFlaggedSessions = new Set(
    logs.value
      .map(l => l.examSessionId)
      .filter((id): id is number => typeof id === 'number' && id > 0)
  )
  if (totalSessionsCount.value > 0) {
    return Math.min(uniqueFlaggedSessions.size, totalSessionsCount.value)
  }
  return uniqueFlaggedSessions.size
})

const cleanSessionsCount = computed(() => {
  return Math.max(0, totalSessionsCount.value - flaggedSessionsCount.value)
})

const safeViolationRateNumber = computed(() => {
  if (totalSessionsCount.value === 0) return 0
  const rate = Math.round((flaggedSessionsCount.value / totalSessionsCount.value) * 100)
  return isNaN(rate) ? 0 : rate
})

const safeComplianceRate = computed(() => {
  if (totalSessionsCount.value === 0) return '—'
  const rate = Math.round((cleanSessionsCount.value / totalSessionsCount.value) * 100)
  return `${isNaN(rate) ? 0 : rate}%`
})

const chartData = computed(() => {
  if (totalSessionsCount.value === 0) {
    return {
      labels: ['Chưa có lượt thi'],
      datasets: [{
        data: [1],
        backgroundColor: ['#e5e7eb'],
        borderWidth: 0,
        hoverOffset: 0
      }]
    }
  }
  return {
    labels: ['Phiên hợp lệ', 'Phiên có cảnh báo'],
    datasets: [{
      data: [cleanSessionsCount.value, flaggedSessionsCount.value],
      backgroundColor: ['#52c41a', '#ff4d4f'],
      borderWidth: 0,
      hoverOffset: 3
    }]
  }
})

const chartOptions = computed(() => ({
  responsive: true,
  maintainAspectRatio: false,
  cutout: '76%',
  plugins: {
    legend: { display: false },
    tooltip: {
      enabled: totalSessionsCount.value > 0,
      backgroundColor: '#1f2937',
      padding: 10,
      titleFont: { size: 13, family: 'Be Vietnam Pro, sans-serif' },
      bodyFont: { size: 12, family: 'Be Vietnam Pro, sans-serif' },
      cornerRadius: 8,
      displayColors: false
    }
  }
}))

const fetchData = async () => {
  loading.value = true
  try {
    const [resLogs, resExams] = await Promise.all([
      api.get('/CheatingLog'),
      api.get('/Exam')
    ])
    logs.value = resLogs.data || []
    exams.value = resExams.data || []
  } catch (error: any) {
    console.error('fetchData error in TeacherDashboard:', error)
    if (error?.response?.status === 401) {
      toast.error('Phiên đăng nhập đã hết hạn. Đang chuyển hướng…')
    } else {
      toast.error('Không thể tải dữ liệu từ máy chủ.')
    }
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchData()
})

const exportCSV = () => {
  if (logs.value.length === 0) return toast.warning('Không có dữ liệu để xuất!')

  const headers = ['ID', 'Ca Thi', 'Loai Vi Pham', 'Thoi Gian']
  const rows = logs.value.map(log => [
    log.id,
    log.examSessionId,
    `"${log.cheatingType}"`,
    `"${new Date(log.createdAt).toLocaleString('vi-VN')}"`
  ])

  const csvContent = 'data:text/csv;charset=utf-8,\uFEFF'
    + headers.join(',') + '\n'
    + rows.map(e => e.join(',')).join('\n')

  const encodedUri = encodeURI(csvContent)
  const link = document.createElement('a')
  link.setAttribute('href', encodedUri)
  link.setAttribute('download', 'BaoCao_ViPham.csv')
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  toast.success('Đã tải xuống báo cáo CSV!')
}
</script>
