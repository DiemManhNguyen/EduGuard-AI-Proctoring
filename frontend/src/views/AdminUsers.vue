<template>
  <div class="max-w-7xl mx-auto space-y-5 pb-10">
    <!-- 1. Tiêu đề trang -->
    <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
      <div class="min-w-0">
        <h1 class="text-2xl font-semibold text-[#1f2937] tracking-tight leading-tight m-0">
          Quản trị tài khoản
        </h1>
        <p class="text-sm text-[#6b7280] mt-1 mb-0">
          Quản lý người dùng, phân quyền Giảng viên / Sinh viên, đặt lại mật khẩu và khóa tài khoản vi phạm.
        </p>
      </div>

      <a-space wrap>
        <a-button :loading="loading" @click="fetchUsers">
          <template #icon><ReloadOutlined /></template>
          Làm mới
        </a-button>
        <a-button type="primary" @click="openCreateModal">
          <template #icon><UserAddOutlined /></template>
          Tạo tài khoản
        </a-button>
      </a-space>
    </div>

    <!-- 2. Thẻ chỉ số KPI tài khoản -->
    <a-row :gutter="[16, 16]">
      <a-col :xs="12" :sm="8" :lg="4">
        <a-card :bordered="false" class="shadow-xs">
          <a-statistic title="Tổng tài khoản" :value="summary.totalUsers" />
        </a-card>
      </a-col>
      <a-col :xs="12" :sm="8" :lg="5">
        <a-card :bordered="false" class="shadow-xs">
          <a-statistic title="Quản trị viên" :value="summary.adminCount" :value-style="{ color: '#1677ff' }" />
        </a-card>
      </a-col>
      <a-col :xs="12" :sm="8" :lg="5">
        <a-card :bordered="false" class="shadow-xs">
          <a-statistic title="Giảng viên" :value="summary.teacherCount" :value-style="{ color: '#722ed1' }" />
        </a-card>
      </a-col>
      <a-col :xs="12" :sm="12" :lg="5">
        <a-card :bordered="false" class="shadow-xs">
          <a-statistic title="Sinh viên" :value="summary.studentCount" :value-style="{ color: '#52c41a' }" />
        </a-card>
      </a-col>
      <a-col :xs="24" :sm="12" :lg="5">
        <a-card :bordered="false" class="shadow-xs">
          <a-statistic
            title="Đang bị khóa"
            :value="summary.lockedCount"
            :value-style="summary.lockedCount > 0 ? { color: '#ff4d4f' } : undefined"
          />
        </a-card>
      </a-col>
    </a-row>

    <!-- 3. Bảng danh sách tài khoản -->
    <a-card :bordered="false" class="shadow-xs">
      <template #title>
        <span>Danh sách tài khoản người dùng ({{ users.length }})</span>
      </template>

      <template #extra>
        <a-space wrap>
          <a-input-search
            v-model:value="searchQuery"
            placeholder="Tìm theo tên đăng nhập / MSSV hoặc họ tên..."
            allow-clear
            style="width: 280px"
            @change="debouncedFetchUsers"
            @search="fetchUsers"
          />
          <a-select
            v-model:value="roleFilter"
            :options="roleFilterOptions"
            style="width: 170px"
            @change="fetchUsers"
          />
          <a-select
            v-model:value="statusFilter"
            :options="statusFilterOptions"
            style="width: 165px"
            @change="fetchUsers"
          />
        </a-space>
      </template>

      <a-table
        :columns="userColumns"
        :data-source="users"
        :loading="loading"
        row-key="id"
        :pagination="{
          pageSize: 10,
          showSizeChanger: true,
          showTotal: (total: number) => `Tổng ${total} tài khoản`
        }"
        :scroll="{ x: 920 }"
      >
        <template #emptyText>
          <a-empty description="Không tìm thấy tài khoản phù hợp" />
        </template>

        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'fullName'">
            <div class="flex items-center gap-3">
              <a-avatar
                v-if="record.avatarUrl"
                :src="resolveMediaUrl(record.avatarUrl)"
                :size="36"
              />
              <a-avatar v-else :size="36" style="background-color: #1677ff">
                {{ (record.fullName || record.username || 'U').charAt(0).toUpperCase() }}
              </a-avatar>
              <div class="min-w-0 flex items-center gap-1.5">
                <span class="font-semibold text-[#1f2937]">{{ record.fullName }}</span>
                <a-tag v-if="record.id === auth.userId" color="blue" class="m-0">Bạn</a-tag>
              </div>
            </div>
          </template>

          <template v-else-if="column.key === 'username'">
            <span class="font-mono font-semibold text-[#595959]">{{ record.username }}</span>
          </template>

          <template v-else-if="column.key === 'role'">
            <a-space :size="6">
              <a-tag :color="roleTagColor(record.role)">{{ roleLabel(record.role) }}</a-tag>
              <a-tooltip
                :title="record.id === auth.userId ? 'Không thể tự đổi vai trò của chính mình' : 'Đổi vai trò tài khoản'"
              >
                <a-button
                  size="small"
                  type="text"
                  :disabled="record.id === auth.userId || busyUserId === record.id"
                  @click="openRoleModal(record as AdminUserRow)"
                >
                  <template #icon><SwapOutlined /></template>
                </a-button>
              </a-tooltip>
            </a-space>
          </template>

          <template v-else-if="column.key === 'activity'">
            <span class="text-xs text-[#6b7280]">
              {{ record.examsCreatedCount }} đề • {{ record.sessionsCount }} lượt thi
            </span>
          </template>

          <template v-else-if="column.key === 'status'">
            <a-space>
              <a-badge
                :status="record.isActive ? 'success' : 'error'"
                :text="record.isActive ? 'Hoạt động' : 'Đã khóa'"
              />
            </a-space>
          </template>

          <template v-else-if="column.key === 'actions'">
            <a-space>
              <a-button size="small" @click="openResetModal(record as AdminUserRow)">
                <template #icon><KeyOutlined /></template>
                Đặt lại mật khẩu
              </a-button>

              <a-popconfirm
                :title="`Bạn chắc chắn muốn ${record.isActive ? 'khóa' : 'mở khóa'} tài khoản &quot;${record.username}&quot;?`"
                :ok-text="record.isActive ? 'Khóa tài khoản' : 'Mở khóa'"
                cancel-text="Hủy"
                :ok-type="record.isActive ? 'danger' : 'primary'"
                :disabled="record.id === auth.userId || busyUserId === record.id"
                @confirm="toggleUserActive(record as AdminUserRow)"
              >
                <a-tooltip
                  :title="record.id === auth.userId ? 'Không thể tự khóa tài khoản đang đăng nhập' : (record.isActive ? 'Khóa tài khoản' : 'Mở khóa tài khoản')"
                >
                  <a-button
                    size="small"
                    :danger="record.isActive"
                    :loading="busyUserId === record.id"
                    :disabled="record.id === auth.userId"
                  >
                    <template #icon>
                      <LockOutlined v-if="record.isActive" />
                      <UnlockOutlined v-else />
                    </template>
                    {{ record.isActive ? 'Khóa' : 'Mở khóa' }}
                  </a-button>
                </a-tooltip>
              </a-popconfirm>
            </a-space>
          </template>
        </template>
      </a-table>
    </a-card>

    <!-- 4. Quản trị lưu trữ & dọn dữ liệu phương tiện -->
    <a-card :bordered="false" class="shadow-xs">
      <template #title>
        <a-space wrap>
          <span>Quản trị lưu trữ &amp; dọn dữ liệu phương tiện</span>
          <a-tag :color="storageSummary.cloudStorageEnabled ? 'blue' : 'default'">
            <template #icon>
              <CloudOutlined v-if="storageSummary.cloudStorageEnabled" />
              <HddOutlined v-else />
            </template>
            {{ storageSummary.cloudStorageEnabled ? 'Lưu trữ đám mây (S3)' : 'Lưu trữ cục bộ' }}
          </a-tag>
        </a-space>
      </template>

      <template #extra>
        <a-space wrap>
          <a-select
            v-model:value="retentionDays"
            :options="retentionOptions"
            :disabled="loadingStorage || cleaningMedia"
            style="width: 150px"
            @change="fetchStorageSummary"
          />
          <a-button
            :loading="loadingStorage"
            :disabled="cleaningMedia"
            @click="fetchStorageSummary"
          >
            <template #icon><ReloadOutlined /></template>
            Kiểm tra
          </a-button>
          <a-popconfirm
            :title="`Xác nhận xóa ${storageSummary.totalMediaFiles} tệp phương tiện của các kỳ thi đã kết thúc quá ${retentionDays} ngày?`"
            description="Điểm số bài thi và nhật ký vi phạm dạng văn bản sẽ được giữ nguyên."
            ok-text="Xác nhận dọn"
            cancel-text="Hủy"
            ok-type="danger"
            :disabled="loadingStorage || cleaningMedia || storageSummary.totalMediaFiles === 0"
            @confirm="cleanupOldMedia"
          >
            <a-button
              type="primary"
              danger
              :loading="cleaningMedia"
              :disabled="loadingStorage || storageSummary.totalMediaFiles === 0"
            >
              <template #icon><DeleteOutlined /></template>
              Dọn dữ liệu cũ
            </a-button>
          </a-popconfirm>
        </a-space>
      </template>

      <p class="text-xs text-[#6b7280] mb-4 mt-0">
        Giải phóng ảnh điểm danh, ảnh và âm thanh vi phạm của các kỳ thi đã kết thúc quá hạn. Điểm số và nhật ký vi phạm dạng văn bản luôn được bảo toàn.
      </p>

      <a-spin :spinning="loadingStorage" :tip="`Đang thống kê dung lượng tệp quá ${retentionDays} ngày...`">
        <a-row :gutter="[16, 16]">
          <a-col :xs="12" :sm="8" :lg="4">
            <a-card size="small">
              <a-statistic title="Kỳ thi đã kết thúc" :value="storageSummary.endedExamsCount" />
            </a-card>
          </a-col>
          <a-col :xs="12" :sm="8" :lg="5">
            <a-card size="small">
              <a-statistic title="Ảnh điểm danh" :value="storageSummary.checkinSnapshotsCount" />
            </a-card>
          </a-col>
          <a-col :xs="12" :sm="8" :lg="5">
            <a-card size="small">
              <a-statistic title="Ảnh vi phạm" :value="storageSummary.violationSnapshotsCount" />
            </a-card>
          </a-col>
          <a-col :xs="12" :sm="12" :lg="5">
            <a-card size="small">
              <a-statistic title="Âm thanh vi phạm" :value="storageSummary.violationAudioCount" />
            </a-card>
          </a-col>
          <a-col :xs="24" :sm="12" :lg="5">
            <a-card size="small">
              <a-statistic
                title="Tổng tệp phương tiện cũ"
                :value="storageSummary.totalMediaFiles"
                :value-style="{ color: storageSummary.totalMediaFiles > 0 ? '#ff4d4f' : '#52c41a' }"
              />
            </a-card>
          </a-col>
        </a-row>
      </a-spin>
    </a-card>

    <!-- MODAL 1: TẠO TÀI KHOẢN MỚI -->
    <a-modal
      v-model:open="showCreateModal"
      title="Tạo tài khoản mới"
      ok-text="Xác nhận tạo"
      cancel-text="Hủy"
      centered
      :confirm-loading="creatingUser"
      @ok="submitCreateUser"
    >
      <a-form layout="vertical" :required-mark="false" class="mt-3">
        <a-form-item label="Họ và tên" required>
          <a-input v-model:value="createForm.fullName" placeholder="VD: Nguyễn Văn A" />
        </a-form-item>

        <a-form-item label="Tên đăng nhập / MSSV" required>
          <a-input v-model:value="createForm.username" placeholder="VD: gv.nguyenvana hoặc B21DCCN001" />
        </a-form-item>

        <a-form-item label="Vai trò hệ thống" required>
          <a-select v-model:value="createForm.role" :options="createRoleOptions" class="w-full" />
        </a-form-item>

        <a-form-item label="Mật khẩu khởi tạo" required class="mb-0">
          <a-input-password v-model:value="createForm.password" placeholder="VD: EduGuard@2026" />
          <PasswordStrengthMeter :password="createForm.password" />
        </a-form-item>
      </a-form>
    </a-modal>

    <!-- MODAL 2: ĐẶT LẠI MẬT KHẨU -->
    <a-modal
      v-model:open="showResetModal"
      title="Đặt lại mật khẩu"
      ok-text="Đặt lại mật khẩu"
      cancel-text="Hủy"
      centered
      :confirm-loading="resettingPassword"
      @ok="submitResetPassword"
      @cancel="resetTargetUser = null"
    >
      <div v-if="resetTargetUser" class="space-y-3 mt-2">
        <a-alert
          type="info"
          show-icon
          :message="`Tài khoản: ${resetTargetUser.fullName} (${resetTargetUser.username})`"
        />
        <a-form layout="vertical" :required-mark="false">
          <a-form-item label="Mật khẩu mới" required>
            <a-input-password v-model:value="resetPasswordForm.newPassword" placeholder="VD: EduGuard@2026" />
            <PasswordStrengthMeter :password="resetPasswordForm.newPassword" />
          </a-form-item>

          <a-form-item label="Xác nhận mật khẩu mới" required class="mb-0">
            <a-input-password v-model:value="resetPasswordForm.confirmPassword" placeholder="Nhập lại mật khẩu mới..." />
          </a-form-item>
        </a-form>
      </div>
    </a-modal>

    <!-- MODAL 3: PHÂN QUYỀN VAI TRÒ -->
    <a-modal
      v-model:open="showRoleModal"
      title="Thay đổi vai trò tài khoản"
      ok-text="Lưu vai trò"
      cancel-text="Hủy"
      centered
      :confirm-loading="updatingRole"
      @ok="submitRoleChange"
      @cancel="roleTargetUser = null"
    >
      <div v-if="roleTargetUser" class="space-y-3 mt-2">
        <a-alert
          type="warning"
          show-icon
          :message="`Tài khoản: ${roleTargetUser.fullName} (${roleTargetUser.username})`"
          description="Hệ thống luôn bảo vệ tối thiểu 1 tài khoản Quản trị viên hoạt động."
        />
        <a-form layout="vertical">
          <a-form-item label="Chọn vai trò mới" required class="mb-0">
            <a-select v-model:value="nextRoleValue" :options="createRoleOptions" class="w-full" />
          </a-form-item>
        </a-form>
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import type { TableColumnsType } from 'ant-design-vue'
import {
  ReloadOutlined,
  UserAddOutlined,
  SwapOutlined,
  KeyOutlined,
  LockOutlined,
  UnlockOutlined,
  CloudOutlined,
  HddOutlined,
  DeleteOutlined
} from '@ant-design/icons-vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import PasswordStrengthMeter from '../components/PasswordStrengthMeter.vue'
import { getPasswordErrorMessage } from '../utils/passwordPolicy'

const roleFilterOptions = [
  { value: 'all', label: 'Tất cả vai trò' },
  { value: 'Admin', label: 'Quản trị viên' },
  { value: 'Teacher', label: 'Giảng viên' },
  { value: 'Student', label: 'Sinh viên' }
]

const statusFilterOptions = [
  { value: 'all', label: 'Tất cả trạng thái' },
  { value: 'active', label: 'Đang hoạt động' },
  { value: 'locked', label: 'Đã khóa' }
]

const createRoleOptions = [
  { value: 'Student', label: 'Sinh viên' },
  { value: 'Teacher', label: 'Giảng viên' },
  { value: 'Admin', label: 'Quản trị viên' }
]

const retentionOptions = [
  { value: 30, label: 'Trên 30 ngày' },
  { value: 60, label: 'Trên 60 ngày' },
  { value: 90, label: 'Trên 90 ngày' },
  { value: 180, label: 'Trên 180 ngày' }
]

const userColumns: TableColumnsType = [
  { title: 'Người dùng', key: 'fullName', dataIndex: 'fullName', width: 240 },
  { title: 'Tên đăng nhập / MSSV', key: 'username', dataIndex: 'username', width: 180 },
  { title: 'Vai trò', key: 'role', dataIndex: 'role', width: 170 },
  { title: 'Hoạt động', key: 'activity', align: 'center', width: 170 },
  { title: 'Trạng thái', key: 'status', align: 'center', width: 130 },
  { title: 'Thao tác', key: 'actions', align: 'left', width: 240 }
]

interface StorageSummary {
  olderThanDays: number
  endedExamsCount: number
  checkinSnapshotsCount: number
  violationSnapshotsCount: number
  violationAudioCount: number
  totalMediaFiles: number
  cloudStorageEnabled: boolean
}

interface AdminUserRow {
  id: number
  username: string
  fullName: string
  role: string
  isActive: boolean
  avatarUrl: string | null
  examsCreatedCount: number
  sessionsCount: number
}

const auth = useAuthStore()
const toast = useToast()

const loading = ref(false)
const busyUserId = ref<number | null>(null)
const users = ref<AdminUserRow[]>([])
const summary = ref({
  totalUsers: 0,
  adminCount: 0,
  teacherCount: 0,
  studentCount: 0,
  activeCount: 0,
  lockedCount: 0
})

const searchQuery = ref('')
const roleFilter = ref('all')
const statusFilter = ref('all')

let searchDebounceTimer: ReturnType<typeof setTimeout> | null = null

const showCreateModal = ref(false)
const creatingUser = ref(false)
const createForm = ref({
  fullName: '',
  username: '',
  role: 'Student',
  password: ''
})

const resetTargetUser = ref<AdminUserRow | null>(null)
const showResetModal = computed({
  get: () => Boolean(resetTargetUser.value),
  set: (v: boolean) => { if (!v) resetTargetUser.value = null }
})
const resettingPassword = ref(false)
const resetPasswordForm = ref({
  newPassword: '',
  confirmPassword: ''
})

const roleTargetUser = ref<AdminUserRow | null>(null)
const showRoleModal = computed({
  get: () => Boolean(roleTargetUser.value),
  set: (v: boolean) => { if (!v) roleTargetUser.value = null }
})
const nextRoleValue = ref('Student')
const updatingRole = ref(false)

const retentionDays = ref(30)
const loadingStorage = ref(false)
const cleaningMedia = ref(false)
const storageSummary = ref<StorageSummary>({
  olderThanDays: 30,
  endedExamsCount: 0,
  checkinSnapshotsCount: 0,
  violationSnapshotsCount: 0,
  violationAudioCount: 0,
  totalMediaFiles: 0,
  cloudStorageEnabled: false
})

const roleLabel = (role: string) => {
  if (role === 'Admin') return 'Quản trị viên'
  if (role === 'Teacher') return 'Giảng viên'
  return 'Sinh viên'
}

const roleTagColor = (role: string) => {
  if (role === 'Admin') return 'blue'
  if (role === 'Teacher') return 'purple'
  return 'green'
}

const extractErrorMessage = (err: any) => {
  return err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
}

const fetchUsers = async () => {
  loading.value = true
  try {
    const res = await api.get('/Admin/users', {
      params: {
        search: searchQuery.value.trim() || undefined,
        role: roleFilter.value !== 'all' ? roleFilter.value : undefined,
        status: statusFilter.value !== 'all' ? statusFilter.value : undefined
      }
    })
    users.value = res.data.users || []
    if (res.data.summary) {
      summary.value = res.data.summary
    }
  } catch (err: any) {
    toast.error('Không thể tải danh sách tài khoản: ' + extractErrorMessage(err))
  } finally {
    loading.value = false
  }
}

const debouncedFetchUsers = () => {
  if (searchDebounceTimer) clearTimeout(searchDebounceTimer)
  searchDebounceTimer = setTimeout(() => {
    fetchUsers()
  }, 250)
}

const openCreateModal = () => {
  createForm.value = {
    fullName: '',
    username: '',
    role: 'Student',
    password: ''
  }
  showCreateModal.value = true
}

const submitCreateUser = async () => {
  if (!createForm.value.fullName.trim() || !createForm.value.username.trim()) {
    return toast.warning('Vui lòng nhập đầy đủ họ tên và tên đăng nhập.')
  }
  const passwordError = getPasswordErrorMessage(createForm.value.password)
  if (passwordError) {
    return toast.error(passwordError)
  }

  creatingUser.value = true
  try {
    const res = await api.post('/Admin/users', {
      fullName: createForm.value.fullName.trim(),
      username: createForm.value.username.trim(),
      role: createForm.value.role,
      password: createForm.value.password
    })
    toast.success(res.data?.message || 'Tạo tài khoản thành công!')
    showCreateModal.value = false
    await fetchUsers()
  } catch (err: any) {
    toast.error('Không thể tạo tài khoản: ' + extractErrorMessage(err))
  } finally {
    creatingUser.value = false
  }
}

const openRoleModal = (user: AdminUserRow) => {
  roleTargetUser.value = user
  nextRoleValue.value = user.role
}

const submitRoleChange = async () => {
  if (!roleTargetUser.value) return
  if (nextRoleValue.value === roleTargetUser.value.role) {
    roleTargetUser.value = null
    return
  }

  updatingRole.value = true
  busyUserId.value = roleTargetUser.value.id
  try {
    const res = await api.put(`/Admin/users/${roleTargetUser.value.id}/role`, {
      role: nextRoleValue.value
    })
    toast.success(res.data?.message || 'Đã cập nhật vai trò tài khoản.')
    roleTargetUser.value = null
    await fetchUsers()
  } catch (err: any) {
    toast.error('Không thể đổi vai trò: ' + extractErrorMessage(err))
  } finally {
    updatingRole.value = false
    busyUserId.value = null
  }
}

const toggleUserActive = async (user: AdminUserRow) => {
  busyUserId.value = user.id
  try {
    const res = await api.put(`/Admin/users/${user.id}/toggle-active`)
    toast.success(res.data?.message || 'Đã cập nhật trạng thái tài khoản.')
    await fetchUsers()
  } catch (err: any) {
    toast.error('Thao tác thất bại: ' + extractErrorMessage(err))
  } finally {
    busyUserId.value = null
  }
}

const openResetModal = (user: AdminUserRow) => {
  resetTargetUser.value = user
  resetPasswordForm.value = {
    newPassword: '',
    confirmPassword: ''
  }
}

const submitResetPassword = async () => {
  if (!resetTargetUser.value) return
  const pwd = resetPasswordForm.value.newPassword
  const confirmPwd = resetPasswordForm.value.confirmPassword

  const passwordError = getPasswordErrorMessage(pwd)
  if (passwordError) {
    return toast.error(passwordError)
  }
  if (pwd !== confirmPwd) {
    return toast.error('Mật khẩu xác nhận không khớp!')
  }

  resettingPassword.value = true
  try {
    const res = await api.put(`/Admin/users/${resetTargetUser.value.id}/reset-password`, {
      newPassword: pwd
    })
    toast.success(res.data?.message || 'Đã đặt lại mật khẩu thành công!')
    resetTargetUser.value = null
  } catch (err: any) {
    toast.error('Không thể đặt lại mật khẩu: ' + extractErrorMessage(err))
  } finally {
    resettingPassword.value = false
  }
}

const fetchStorageSummary = async () => {
  loadingStorage.value = true
  try {
    const res = await api.get('/Admin/storage-summary', {
      params: { olderThanDays: retentionDays.value }
    })
    storageSummary.value = {
      olderThanDays: res.data?.olderThanDays ?? retentionDays.value,
      endedExamsCount: res.data?.endedExamsCount ?? 0,
      checkinSnapshotsCount: res.data?.checkinSnapshotsCount ?? 0,
      violationSnapshotsCount: res.data?.violationSnapshotsCount ?? 0,
      violationAudioCount: res.data?.violationAudioCount ?? 0,
      totalMediaFiles: res.data?.totalMediaFiles ?? 0,
      cloudStorageEnabled: Boolean(res.data?.cloudStorageEnabled)
    }
  } catch (err: any) {
    toast.error('Không thể tải thống kê lưu trữ: ' + extractErrorMessage(err))
  } finally {
    loadingStorage.value = false
  }
}

const cleanupOldMedia = async () => {
  if (storageSummary.value.totalMediaFiles === 0) return

  cleaningMedia.value = true
  try {
    const res = await api.post('/Admin/cleanup-media', {
      olderThanDays: retentionDays.value
    })
    toast.success(res.data?.message || 'Đã dọn dẹp dữ liệu phương tiện cũ thành công.')
    await fetchStorageSummary()
  } catch (err: any) {
    toast.error('Không thể dọn dữ liệu phương tiện: ' + extractErrorMessage(err))
  } finally {
    cleaningMedia.value = false
  }
}

onMounted(() => {
  fetchUsers()
  fetchStorageSummary()
})
</script>
