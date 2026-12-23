<template>
  <div class="max-w-7xl mx-auto flex flex-col gap-4 pb-8">
    <!-- 1. Tiêu đề trang -->
    <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-3">
      <div class="min-w-0">
        <h1 class="text-xl sm:text-2xl font-semibold text-[#1f2937] tracking-tight leading-tight m-0">
          Quản lý lớp học phần
        </h1>
        <p class="text-sm text-[#6b7280] mt-1 mb-0">
          Tổ chức lớp tín chỉ, quản lý danh sách sinh viên theo MSSV và giao đề thi cho đúng lớp phụ trách.
        </p>
      </div>

      <a-space wrap>
        <a-button :loading="loading" @click="loadClasses">
          <template #icon><ReloadOutlined /></template>
          Làm mới
        </a-button>
        <a-button type="primary" @click="openCreateModal">
          <template #icon><PlusOutlined /></template>
          Tạo lớp mới
        </a-button>
      </a-space>
    </div>

    <!-- 2. Thống kê tổng quan lớp học phần (gọn, chuẩn Ant Design) -->
    <a-row :gutter="[16, 12]">
      <a-col :xs="24" :sm="8">
        <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-lg shadow-xs">
          <div class="flex items-center gap-3.5">
            <div class="w-10 h-10 rounded-lg bg-[#e6f4ff] text-[#1677ff] flex items-center justify-center shrink-0 text-lg">
              <BankOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Tổng số lớp học phần</div>
              <div class="text-xl font-bold text-[#1f1f1f] leading-tight mt-0.5 num">{{ classes.length }}</div>
            </div>
          </div>
        </a-card>
      </a-col>
      <a-col :xs="24" :sm="8">
        <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-lg shadow-xs">
          <div class="flex items-center gap-3.5">
            <div class="w-10 h-10 rounded-lg bg-[#f6ffed] text-[#52c41a] flex items-center justify-center shrink-0 text-lg">
              <TeamOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Tổng số sinh viên</div>
              <div class="text-xl font-bold text-[#1f1f1f] leading-tight mt-0.5 num">{{ totalStudentsCount }}</div>
            </div>
          </div>
        </a-card>
      </a-col>
      <a-col :xs="24" :sm="8">
        <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-lg shadow-xs">
          <div class="flex items-center gap-3.5">
            <div class="w-10 h-10 rounded-lg bg-[#fffbe6] text-[#faad14] flex items-center justify-center shrink-0 text-lg">
              <FileTextOutlined />
            </div>
            <div class="min-w-0">
              <div class="text-xs text-[#8c8c8c]">Đề thi đã gán lớp</div>
              <div class="text-xl font-bold text-[#1f1f1f] leading-tight mt-0.5 num">{{ totalClassExamsCount }}</div>
            </div>
          </div>
        </a-card>
      </a-col>
    </a-row>

    <!-- 3. Bố cục Master-Detail 2 cột cân bằng chiều cao -->
    <a-row :gutter="[16, 16]" align="stretch">
      <!-- Cột trái: Danh sách lớp -->
      <a-col :xs="24" :lg="8" class="flex">
        <a-card
          :bordered="true"
          :body-style="{ padding: '14px 16px' }"
          class="rounded-lg shadow-xs w-full h-full flex flex-col"
          :title="`Danh sách lớp (${filteredClasses.length})`"
        >
          <div class="mb-3">
            <a-input-search
              v-model:value="searchQuery"
              placeholder="Tìm theo mã lớp, tên lớp, học kỳ..."
              allow-clear
            />
          </div>

          <a-table
            :columns="classListColumns"
            :data-source="filteredClasses"
            :loading="loading && classes.length === 0"
            row-key="id"
            size="small"
            :pagination="filteredClasses.length > 8 ? { pageSize: 8, simple: true } : false"
            :custom-row="classRowProps"
            :row-class-name="classRowClassName"
          >
            <template #emptyText>
              <a-empty :description="classes.length === 0 ? 'Chưa có lớp học phần' : 'Không tìm thấy lớp học phần'" />
            </template>

            <template #bodyCell="{ column, record }">
              <template v-if="column.key === 'info'">
                <div class="min-w-0 py-0.5">
                  <div class="flex items-center gap-1.5 flex-wrap">
                    <a-tag color="blue" class="m-0 font-mono">{{ record.code }}</a-tag>
                    <a-tag v-if="record.isArchived" color="orange" class="m-0">Lưu trữ</a-tag>
                  </div>
                  <div class="font-semibold text-[#1f2937] text-sm mt-1 truncate">
                    {{ record.name }}
                  </div>
                  <div class="text-xs text-[#8c8c8c] mt-0.5 flex items-center justify-between gap-2">
                    <span>{{ record.membersCount }} SV • {{ record.examsCount }} đề</span>
                    <span v-if="record.semester" class="truncate">{{ record.semester }}</span>
                  </div>
                  <div v-if="isAdmin && record.teacherName" class="text-[11px] text-[#595959] mt-0.5 truncate">
                    GV: <strong>{{ record.teacherName }}</strong> ({{ record.teacherUsername }})
                  </div>
                </div>
              </template>

              <template v-else-if="column.key === 'joinCode'">
                <a-tag color="processing" class="font-mono m-0">{{ record.joinCode }}</a-tag>
              </template>
            </template>
          </a-table>
        </a-card>
      </a-col>

      <!-- Cột phải: Chi tiết lớp đang chọn (Header + Tabs gọn trong 1 khối thống nhất) -->
      <a-col :xs="24" :lg="16" class="flex">
        <a-card v-if="!selectedClassId" :bordered="true" class="rounded-lg shadow-xs w-full flex items-center justify-center min-h-[320px]">
          <a-empty description="Chọn một lớp học phần bên trái để quản lý danh sách sinh viên và đề thi" />
        </a-card>

        <div v-else class="w-full">
          <a-spin :spinning="loadingDetail" tip="Đang tải chi tiết lớp học phần...">
            <a-card
              v-if="classDetail"
              :bordered="true"
              :body-style="{ padding: '22px 24px' }"
              class="rounded-lg shadow-xs w-full h-full"
            >
              <!-- 1. Phần đầu: Tên lớp + mã lớp gọn trên 1 hàng, nút quản trị nhẹ bên phải -->
              <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                <div class="min-w-0">
                  <div class="flex items-center gap-2.5 flex-wrap">
                    <h2 class="text-lg font-semibold text-[#1f2937] !m-0 leading-tight break-words">{{ classDetail.name }}</h2>
                    <a-tag color="blue" class="font-mono font-semibold !m-0 inline-flex items-center">{{ classDetail.code }}</a-tag>
                    <a-tag v-if="classDetail.semester" class="!m-0 inline-flex items-center">{{ classDetail.semester }}</a-tag>
                    <a-tag v-if="classDetail.isArchived" color="orange" class="!m-0 inline-flex items-center">Đã lưu trữ</a-tag>
                  </div>
                  <p v-if="classDetail.description" class="text-xs text-[#6b7280] mt-1.5 mb-0 break-words">{{ classDetail.description }}</p>
                </div>

                <a-space :size="8" class="shrink-0">
                  <a-button size="small" @click="openEditModal(classDetail)">
                    <template #icon><EditOutlined /></template>
                    Sửa lớp
                  </a-button>
                  <a-popconfirm
                    placement="topRight"
                    :overlay-style="{ width: '280px' }"
                    :title="`Xác nhận xóa lớp &quot;${classDetail.code} - ${classDetail.name}&quot;?`"
                    ok-text="Xóa lớp"
                    cancel-text="Hủy"
                    :ok-button-props="{ danger: true, type: 'primary' }"
                    @confirm="deleteSelectedClass"
                  >
                    <a-button size="small" danger>
                      <template #icon><DeleteOutlined /></template>
                      Xóa
                    </a-button>
                  </a-popconfirm>
                </a-space>
              </div>

              <!-- 2. Dải thông tin lớp tách khung nền nhẹ, có khoảng thở rõ ràng -->
              <div class="mt-4 mb-5 px-4 py-3 rounded-lg bg-[#fafafa] border border-[#f0f0f0] flex flex-wrap items-center justify-between gap-3 text-xs">
                <div class="flex flex-wrap items-center gap-x-5 gap-y-1.5 text-[#595959]">
                  <span>
                    Giảng viên: <strong class="text-[#1f2937]">{{ classDetail.teacherName }}</strong>
                  </span>
                  <span class="text-[#d9d9d9] hidden sm:inline">|</span>
                  <span>
                    Sĩ số: <strong class="text-[#1f2937] num">{{ classDetail.members?.length || 0 }}</strong> sinh viên
                  </span>
                  <span class="text-[#d9d9d9] hidden sm:inline">|</span>
                  <span>
                    Đề thi: <strong class="text-[#1f2937] num">{{ classDetail.exams?.length || 0 }}</strong> đề
                  </span>
                </div>

                <a-tooltip title="Nhấn để sao chép mã tham gia lớp cho sinh viên">
                  <a-button size="small" @click="copyJoinCode(classDetail.joinCode)">
                    <span>Mã tham gia: <strong class="font-mono text-[#1677ff]">{{ classDetail.joinCode }}</strong></span>
                    <template #icon><CopyOutlined /></template>
                  </a-button>
                </a-tooltip>
              </div>

              <!-- 3. Tabs: Danh sách sinh viên & Đề thi thuộc lớp (chỉ 1 nút CTA chính theo từng tab) -->
              <a-tabs v-model:activeKey="activeDetailTab">
                <template #rightExtra>
                  <a-button
                    v-if="activeDetailTab === 'students'"
                    type="primary"
                    size="small"
                    @click="openImportModal"
                  >
                    <template #icon><UserAddOutlined /></template>
                    Thêm / Nhập danh sách SV
                  </a-button>
                  <a-button
                    v-else
                    type="primary"
                    size="small"
                    @click="router.push(`/teacher/create-exam?classId=${classDetail.id}`)"
                  >
                    <template #icon><PlusOutlined /></template>
                    Tạo đề cho lớp
                  </a-button>
                </template>

                <a-tab-pane key="students" :tab="`Danh sách sinh viên (${classDetail.members?.length || 0})`">
                  <p v-if="(classDetail.members?.length || 0) > 0" class="text-xs text-[#8c8c8c] mb-3 mt-0">
                    Chỉ sinh viên có trong danh sách này mới nhìn thấy và được dự thi các đề thi gán cho lớp.
                  </p>

                  <a-table
                    :columns="memberColumns"
                    :data-source="classDetail.members || []"
                    row-key="id"
                    size="small"
                    :pagination="(classDetail.members?.length || 0) > 10 ? { pageSize: 10, showTotal: (total: number) => `Tổng ${total} sinh viên` } : false"
                  >
                    <template #emptyText>
                      <a-empty :description="`Lớp chưa có sinh viên. Nhập danh sách MSSV hoặc gửi mã ${classDetail.joinCode} cho sinh viên tham gia.`" />
                    </template>

                    <template #bodyCell="{ column, record, index }">
                      <template v-if="column.key === 'index'">
                        {{ index + 1 }}
                      </template>

                      <template v-else-if="column.key === 'studentCode'">
                        <span class="font-mono font-semibold text-[#1f2937]">{{ record.studentCode }}</span>
                      </template>

                      <template v-else-if="column.key === 'hasAccount'">
                        <a-tag v-if="record.hasAccount" color="success">Đã liên kết tài khoản</a-tag>
                        <a-tooltip
                          v-else
                          title="Sinh viên chưa tạo tài khoản với MSSV này; khi đăng ký đúng MSSV sẽ tự liên kết"
                        >
                          <a-tag color="warning">Chờ đăng ký tài khoản</a-tag>
                        </a-tooltip>
                      </template>

                      <template v-else-if="column.key === 'actions'">
                        <a-popconfirm
                          :title="`Xóa sinh viên &quot;${record.studentCode} - ${record.fullName}&quot; khỏi lớp?`"
                          ok-text="Xóa"
                          cancel-text="Hủy"
                          ok-type="danger"
                          @confirm="removeMember(record)"
                        >
                          <a-button size="small" danger type="text">
                            <template #icon><DeleteOutlined /></template>
                            Xóa
                          </a-button>
                        </a-popconfirm>
                      </template>
                    </template>
                  </a-table>
                </a-tab-pane>

                <a-tab-pane key="exams" :tab="`Đề thi thuộc lớp (${classDetail.exams?.length || 0})`">
                  <a-empty
                    v-if="!classDetail.exams || classDetail.exams.length === 0"
                    description="Chưa có đề thi nào được gán cho lớp học phần này."
                  />

                  <a-table
                    v-else
                    :columns="assignedExamColumns"
                    :data-source="classDetail.exams"
                    row-key="id"
                    size="small"
                    :pagination="false"
                  >
                    <template #bodyCell="{ column, record }">
                      <template v-if="column.key === 'title'">
                        <span class="font-medium text-[#1f2937]">{{ record.title }}</span>
                      </template>
                      <template v-else-if="column.key === 'meta'">
                        <a-space :size="6">
                          <a-tag color="blue" class="font-mono m-0">{{ record.accessCode }}</a-tag>
                          <span class="text-xs text-[#6b7280]">{{ record.durationMinutes }} phút</span>
                        </a-space>
                      </template>
                      <template v-else-if="column.key === 'actions'">
                        <a-space>
                          <a-button
                            size="small"
                            type="primary"
                            ghost
                            @click="router.push(`/teacher/exam/${record.id}/live`)"
                          >
                            Giám sát
                          </a-button>
                          <a-button
                            size="small"
                            @click="router.push(`/teacher/exam/${record.id}/leaderboard`)"
                          >
                            Bảng điểm
                          </a-button>
                        </a-space>
                      </template>
                    </template>
                  </a-table>
                </a-tab-pane>
              </a-tabs>
            </a-card>
          </a-spin>
        </div>
      </a-col>
    </a-row>

    <!-- MODAL 1: TẠO / SỬA LỚP HỌC PHẦN -->
    <a-modal
      v-model:open="showClassModal"
      :title="editingClassId ? 'Chỉnh sửa lớp học phần' : 'Tạo lớp học phần mới'"
      :ok-text="editingClassId ? 'Lưu thay đổi' : 'Tạo lớp học phần'"
      cancel-text="Hủy"
      centered
      :confirm-loading="savingClass"
      @ok="submitClassForm"
    >
      <a-form layout="vertical" :required-mark="false" class="mt-3">
        <a-row :gutter="12">
          <a-col :xs="24" :sm="12">
            <a-form-item label="Mã lớp học phần" required>
              <a-input v-model:value="classForm.code" placeholder="VD: INT1306-01" />
            </a-form-item>
          </a-col>
          <a-col :xs="24" :sm="12">
            <a-form-item label="Học kỳ">
              <a-input v-model:value="classForm.semester" placeholder="VD: HK1 2026-2027" />
            </a-form-item>
          </a-col>
        </a-row>

        <a-form-item label="Tên lớp / Học phần" required>
          <a-input v-model:value="classForm.name" placeholder="VD: Mạng máy tính - Nhóm 01" />
        </a-form-item>

        <a-form-item v-if="isAdmin" label="Phân công giảng viên phụ trách">
          <a-select
            v-model:value="classForm.teacherId"
            :options="assignableTeacherOptions"
            show-search
            option-filter-prop="label"
            placeholder="Chọn giảng viên phụ trách"
          />
        </a-form-item>

        <a-form-item label="Mô tả (tùy chọn)">
          <a-textarea
            v-model:value="classForm.description"
            :rows="2"
            placeholder="Ghi chú lịch học hoặc phòng học..."
          />
        </a-form-item>

        <a-form-item v-if="editingClassId" class="mb-0">
          <a-checkbox v-model:checked="classForm.isArchived">
            Lưu trữ lớp học phần (ẩn khỏi danh sách lớp đang hoạt động của sinh viên)
          </a-checkbox>
        </a-form-item>
      </a-form>
    </a-modal>

    <!-- MODAL 2: THÊM / NHẬP DANH SÁCH SINH VIÊN -->
    <a-modal
      v-model:open="showImportModal"
      title="Thêm / Nhập danh sách sinh viên"
      width="640px"
      centered
      :ok-text="`Lưu ${parsedStudentsPreview.length} sinh viên vào lớp`"
      cancel-text="Hủy"
      :confirm-loading="importingMembers"
      :ok-button-props="{ disabled: parsedStudentsPreview.length === 0 }"
      @ok="submitImportMembers"
    >
      <div class="flex flex-col gap-4 mt-2">
        <a-alert
          type="info"
          show-icon
          message="Thêm từng sinh viên hoặc dán danh sách sao chép từ bảng tính Excel (cột MSSV và Họ tên)."
        />

        <!-- Thêm nhanh 1 sinh viên -->
        <a-card size="small" title="Thêm nhanh 1 sinh viên">
          <a-row :gutter="[8, 8]">
            <a-col :xs="24" :sm="8">
              <a-input
                v-model:value="singleStudent.studentCode"
                placeholder="MSSV / Tên đăng nhập"
              />
            </a-col>
            <a-col :xs="24" :sm="11">
              <a-input
                v-model:value="singleStudent.fullName"
                placeholder="Họ và tên sinh viên"
              />
            </a-col>
            <a-col :xs="24" :sm="5">
              <a-button block @click="appendSingleStudent">
                <template #icon><PlusOutlined /></template>
                Chèn dòng
              </a-button>
            </a-col>
          </a-row>
        </a-card>

        <!-- Dán hàng loạt -->
        <a-form layout="vertical">
          <a-form-item
            label="Dán hàng loạt (Mỗi dòng: MSSV, Họ tên hoặc sao chép từ Excel)"
            class="mb-2"
          >
            <a-textarea
              v-model:value="importRawText"
              :rows="6"
              class="font-mono text-xs"
              placeholder="B21DCCN001, Nguyễn Văn An&#10;B21DCCN002, Trần Thị Bình"
            />
          </a-form-item>
        </a-form>

        <div class="text-xs text-[#6b7280]">
          Nhận diện hợp lệ: <a-tag color="blue">{{ parsedStudentsPreview.length }} sinh viên</a-tag>
        </div>
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import type { TableColumnsType } from 'ant-design-vue'
import {
  ReloadOutlined,
  PlusOutlined,
  BankOutlined,
  TeamOutlined,
  FileTextOutlined,
  EditOutlined,
  DeleteOutlined,
  CopyOutlined,
  UserAddOutlined
} from '@ant-design/icons-vue'
import api from '../api/axios'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'

const router = useRouter()
const auth = useAuthStore()
const toast = useToast()

const isAdmin = computed(() => auth.role === 'Admin')

const loading = ref(false)
const loadingDetail = ref(false)
const classes = ref<any[]>([])
const selectedClassId = ref<number | null>(null)
const classDetail = ref<any>(null)
const searchQuery = ref('')
const activeDetailTab = ref<'students' | 'exams'>('students')

const totalStudentsCount = computed(() =>
  classes.value.reduce((sum, cls) => sum + (Number(cls.membersCount) || 0), 0)
)
const totalClassExamsCount = computed(() =>
  classes.value.reduce((sum, cls) => sum + (Number(cls.examsCount) || 0), 0)
)

const classListColumns: TableColumnsType = [
  { title: 'Lớp học phần', key: 'info' },
  { title: 'Mã lớp', key: 'joinCode', width: 96, align: 'right' }
]

const memberColumns: TableColumnsType = [
  { title: 'STT', key: 'index', width: 54, align: 'center' },
  { title: 'MSSV', key: 'studentCode', dataIndex: 'studentCode', width: 135 },
  { title: 'Họ và tên', key: 'fullName', dataIndex: 'fullName' },
  { title: 'Trạng thái', key: 'hasAccount', align: 'center', width: 155 },
  { title: 'Thao tác', key: 'actions', align: 'right', width: 80 }
]

const assignedExamColumns: TableColumnsType = [
  { title: 'Tên đề thi', key: 'title', dataIndex: 'title' },
  { title: 'Mã phòng / Thời lượng', key: 'meta', width: 200 },
  { title: 'Thao tác', key: 'actions', align: 'right', width: 180 }
]

const classRowProps = (record: any) => ({
  onClick: () => selectClass(record.id),
  style: { cursor: 'pointer' }
})

const classRowClassName = (record: any) =>
  selectedClassId.value === record.id ? 'bg-[#e6f4ff]' : ''

const assignableTeachers = ref<any[]>([])
const assignableTeacherOptions = computed(() =>
  assignableTeachers.value.map(t => ({
    value: t.id,
    label: `${t.fullName} (${t.username}) — ${t.role}`
  }))
)

const showClassModal = ref(false)
const savingClass = ref(false)
const editingClassId = ref<number | null>(null)
const classForm = ref({
  code: '',
  name: '',
  semester: '',
  description: '',
  isArchived: false,
  teacherId: 0
})

const showImportModal = ref(false)
const importingMembers = ref(false)
const importRawText = ref('')
const singleStudent = ref({
  studentCode: '',
  fullName: ''
})

const extractError = (err: any) => {
  const data = err.response?.data
  if (data?.message) return data.message
  if (typeof data === 'string' && data.trim()) return data.trim()
  if (err.response?.status) return `HTTP ${err.response.status} (${err.message || 'Lỗi máy chủ'})`
  return err.message || 'Không rõ nguyên nhân'
}

const filteredClasses = computed(() => {
  const q = searchQuery.value.trim().toLowerCase()
  if (!q) return classes.value
  return classes.value.filter(c =>
    (c.code || '').toLowerCase().includes(q) ||
    (c.name || '').toLowerCase().includes(q) ||
    (c.semester || '').toLowerCase().includes(q) ||
    (c.teacherName || '').toLowerCase().includes(q)
  )
})

const parsedStudentsPreview = computed(() => {
  const lines = importRawText.value.split(/\r?\n/)
  const results: { studentCode: string; fullName: string }[] = []

  for (const rawLine of lines) {
    const line = rawLine.trim()
    if (!line) continue
    const parts = line.includes('\t')
      ? line.split('\t')
      : line.includes(',')
        ? line.split(',')
        : line.split(';')
    if (parts.length < 2) continue
    const studentCode = (parts[0] || '').trim()
    const fullName = parts.slice(1).join(' ').trim()
    if (studentCode && fullName) {
      results.push({ studentCode, fullName })
    }
  }
  return results
})

const loadClasses = async () => {
  loading.value = true
  try {
    const res = await api.get('/CourseClass')
    classes.value = res.data || []

    if (selectedClassId.value && !classes.value.some(c => c.id === selectedClassId.value)) {
      selectedClassId.value = null
      classDetail.value = null
    }

    if (!selectedClassId.value && classes.value.length > 0) {
      await selectClass(classes.value[0].id)
    } else if (selectedClassId.value) {
      await selectClass(selectedClassId.value)
    }
  } catch (err: any) {
    toast.error('Không thể tải danh sách lớp học phần: ' + extractError(err))
  } finally {
    loading.value = false
  }
}

const selectClass = async (id: number) => {
  selectedClassId.value = id
  loadingDetail.value = true
  try {
    const res = await api.get(`/CourseClass/${id}`)
    classDetail.value = res.data
  } catch (err: any) {
    toast.error('Không thể tải chi tiết lớp học phần: ' + extractError(err))
  } finally {
    loadingDetail.value = false
  }
}

const fetchTeachersIfAdmin = async () => {
  if (!isAdmin.value) return
  try {
    const res = await api.get('/CourseClass/teachers')
    assignableTeachers.value = res.data || []
  } catch {
    assignableTeachers.value = []
  }
}

const openCreateModal = async () => {
  editingClassId.value = null
  if (isAdmin.value && assignableTeachers.value.length === 0) {
    await fetchTeachersIfAdmin()
  }
  classForm.value = {
    code: '',
    name: '',
    semester: '',
    description: '',
    isArchived: false,
    teacherId: assignableTeachers.value[0]?.id || auth.userId || 0
  }
  showClassModal.value = true
}

const openEditModal = async (cls: any) => {
  editingClassId.value = cls.id
  if (isAdmin.value && assignableTeachers.value.length === 0) {
    await fetchTeachersIfAdmin()
  }
  classForm.value = {
    code: cls.code || '',
    name: cls.name || '',
    semester: cls.semester || '',
    description: cls.description || '',
    isArchived: Boolean(cls.isArchived),
    teacherId: cls.teacherId || auth.userId || 0
  }
  showClassModal.value = true
}

const submitClassForm = async () => {
  if (!classForm.value.code.trim() || !classForm.value.name.trim()) {
    toast.warning('Vui lòng nhập đầy đủ mã lớp và tên lớp học phần!')
    return
  }

  savingClass.value = true
  try {
    const payload: Record<string, any> = {
      code: classForm.value.code.trim(),
      name: classForm.value.name.trim(),
      semester: classForm.value.semester.trim() || null,
      description: classForm.value.description.trim() || null,
      isArchived: classForm.value.isArchived
    }
    if (isAdmin.value && classForm.value.teacherId > 0) {
      payload.teacherId = classForm.value.teacherId
    }

    if (editingClassId.value) {
      await api.put(`/CourseClass/${editingClassId.value}`, payload)
      toast.success('Đã cập nhật lớp học phần!')
      showClassModal.value = false
      await loadClasses()
    } else {
      const res = await api.post('/CourseClass', payload)
      toast.success(res.data?.message || 'Đã tạo lớp học phần thành công!')
      showClassModal.value = false
      const createdId = res.data?.courseClass?.id
      if (createdId) selectedClassId.value = createdId
      await loadClasses()
    }
  } catch (err: any) {
    toast.error('Lỗi lưu lớp học phần: ' + extractError(err))
  } finally {
    savingClass.value = false
  }
}

const deleteSelectedClass = async () => {
  if (!classDetail.value) return
  try {
    await api.delete(`/CourseClass/${classDetail.value.id}`)
    toast.success('Đã xóa lớp học phần thành công.')
    selectedClassId.value = null
    classDetail.value = null
    await loadClasses()
  } catch (err: any) {
    toast.error('Không thể xóa lớp: ' + extractError(err))
  }
}

const copyJoinCode = async (code: string) => {
  try {
    await navigator.clipboard.writeText(code)
    toast.success(`Đã sao chép mã lớp ${code}`)
  } catch {
    toast.info(`Mã lớp: ${code}`)
  }
}

const openImportModal = () => {
  importRawText.value = ''
  singleStudent.value = { studentCode: '', fullName: '' }
  showImportModal.value = true
}

const appendSingleStudent = () => {
  const c = singleStudent.value.studentCode.trim()
  const n = singleStudent.value.fullName.trim()
  if (!c || !n) {
    return toast.warning('Vui lòng nhập đủ MSSV và Họ tên!')
  }
  importRawText.value = importRawText.value.trim()
    ? `${importRawText.value.trim()}\n${c}, ${n}`
    : `${c}, ${n}`
  singleStudent.value = { studentCode: '', fullName: '' }
}

const submitImportMembers = async () => {
  if (!selectedClassId.value || parsedStudentsPreview.value.length === 0) return
  importingMembers.value = true
  try {
    const res = await api.post(`/CourseClass/${selectedClassId.value}/members/import`, {
      students: parsedStudentsPreview.value
    })
    toast.success(res.data?.message || 'Đã nhập danh sách sinh viên thành công!')
    showImportModal.value = false
    await loadClasses()
  } catch (err: any) {
    toast.error('Lỗi nhập danh sách sinh viên: ' + extractError(err))
  } finally {
    importingMembers.value = false
  }
}

const removeMember = async (member: any) => {
  if (!selectedClassId.value) return
  try {
    await api.delete(`/CourseClass/${selectedClassId.value}/members/${member.id}`)
    toast.success('Đã xóa sinh viên khỏi lớp.')
    await loadClasses()
  } catch (err: any) {
    toast.error('Không thể xóa sinh viên: ' + extractError(err))
  }
}

onMounted(async () => {
  await Promise.all([loadClasses(), fetchTeachersIfAdmin()])
})
</script>
