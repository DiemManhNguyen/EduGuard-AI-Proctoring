<template>
  <div class="max-w-7xl mx-auto space-y-6 pb-10">
    <!-- 1. Page Header -->
    <header class="flex flex-col md:flex-row justify-between items-start md:items-end gap-4 pb-4 border-b border-[var(--color-rule)]">
      <div class="min-w-0">
        <h1 class="text-2xl font-semibold text-[var(--color-ink)] tracking-tight leading-tight">
          Quản trị tài khoản
        </h1>
        <p class="text-sm text-[var(--color-muted)] mt-1">
          Quản lý người dùng, phân quyền Giảng viên / Sinh viên, đặt lại mật khẩu và khóa tài khoản vi phạm.
        </p>
      </div>

      <div class="flex items-center gap-2.5 shrink-0 flex-wrap">
        <button
          @click="fetchUsers"
          type="button"
          :disabled="loading"
          class="dossier-btn-secondary inline-flex items-center gap-2 px-3.5 py-2 rounded-lg text-sm font-medium cursor-pointer whitespace-nowrap disabled:opacity-50"
        >
          <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" :class="{ 'animate-spin': loading }" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
            <path d="M21 12a9 9 0 1 1-9-9c2.52 0 4.93 1 6.74 2.74L21 8"/>
            <path d="M21 3v5h-5"/>
          </svg>
          <span>Làm mới</span>
        </button>

        <button
          @click="openCreateModal"
          type="button"
          class="dossier-btn-primary inline-flex items-center gap-2 px-4 py-2 rounded-lg text-sm font-medium cursor-pointer whitespace-nowrap"
        >
          <svg aria-hidden="true" class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/>
            <circle cx="9" cy="7" r="4"/>
            <line x1="19" x2="19" y1="8" y2="14"/>
            <line x1="22" x2="16" y1="11" y2="11"/>
          </svg>
          <span>Tạo tài khoản</span>
        </button>
      </div>
    </header>

    <!-- 2. 5-Card Summary KPI Strip -->
    <div class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3.5">
      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2">
        <span class="text-xs font-medium text-[var(--color-muted)]">Tổng tài khoản</span>
        <p class="text-2xl font-semibold text-[var(--color-ink)] num">{{ summary.totalUsers }}</p>
      </div>

      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2">
        <span class="text-xs font-medium text-[var(--color-muted)]">Quản trị viên</span>
        <p class="text-2xl font-semibold text-[var(--color-accent)] num">{{ summary.adminCount }}</p>
      </div>

      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2">
        <span class="text-xs font-medium text-[var(--color-muted)]">Giảng viên</span>
        <p class="text-2xl font-semibold text-[var(--color-ink)] num">{{ summary.teacherCount }}</p>
      </div>

      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2">
        <span class="text-xs font-medium text-[var(--color-muted)]">Sinh viên</span>
        <p class="text-2xl font-semibold text-[var(--color-ok)] num">{{ summary.studentCount }}</p>
      </div>

      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2 col-span-2 sm:col-span-1">
        <span class="text-xs font-medium text-[var(--color-muted)]">Đang bị khóa</span>
        <p class="text-2xl font-semibold num" :class="summary.lockedCount > 0 ? 'text-[var(--color-bad)]' : 'text-[var(--color-ink)]'">
          {{ summary.lockedCount }}
        </p>
      </div>
    </div>

    <!-- 3. Filter Toolbar & Users Table Ledger -->
    <section class="dossier-sheet rounded-xl overflow-hidden flex flex-col" aria-label="Danh sách tài khoản người dùng">
      <!-- Toolbar -->
      <div class="p-4 sm:p-5 border-b border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col lg:flex-row lg:items-center justify-between gap-3">
        <div class="relative flex-1 min-w-[220px]">
          <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)] absolute left-3 top-1/2 -translate-y-1/2 pointer-events-none" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <circle cx="11" cy="11" r="8"/>
            <line x1="21" x2="16.65" y1="21" y2="16.65"/>
          </svg>
          <input
            v-model="searchQuery"
            @input="debouncedFetchUsers"
            type="text"
            placeholder="Tìm theo tên đăng nhập / MSSV hoặc họ tên..."
            class="w-full pl-9 pr-3 py-2 rounded-lg text-sm bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)] transition-colors"
          >
        </div>

        <div class="flex flex-wrap items-center gap-2.5 shrink-0">
          <BaseSelect
            v-model="roleFilter"
            :options="roleFilterOptions"
            size="sm"
            :block="false"
            ariaLabel="Lọc theo vai trò"
            @change="fetchUsers"
          />

          <BaseSelect
            v-model="statusFilter"
            :options="statusFilterOptions"
            size="sm"
            :block="false"
            ariaLabel="Lọc theo trạng thái"
            @change="fetchUsers"
          />
        </div>
      </div>

      <!-- Loading State -->
      <div v-if="loading && users.length === 0" class="p-12 text-center space-y-2">
        <p class="text-sm font-medium text-[var(--color-ink)]">Đang tải danh sách tài khoản...</p>
        <p class="text-xs text-[var(--color-muted)]">Vui lòng chờ trong giây lát.</p>
      </div>

      <!-- Empty State -->
      <div v-else-if="users.length === 0" class="p-12 text-center space-y-2">
        <p class="text-sm font-semibold text-[var(--color-ink)]">Không tìm thấy tài khoản phù hợp</p>
        <p class="text-xs text-[var(--color-muted)]">Hãy thử điều chỉnh từ khóa tìm kiếm hoặc bộ lọc vai trò/trạng thái.</p>
      </div>

      <!-- Table -->
      <div v-else class="overflow-x-auto">
        <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
          <thead>
            <tr class="bg-[var(--color-paper-2)] border-b border-[var(--color-rule)] text-xs font-semibold text-[var(--color-ink-2)]">
              <th class="py-3 px-4">Người dùng</th>
              <th class="py-3 px-4">Tên đăng nhập / MSSV</th>
              <th class="py-3 px-4">Vai trò</th>
              <th class="py-3 px-4 text-center">Hoạt động</th>
              <th class="py-3 px-4 text-center">Trạng thái</th>
              <th class="py-3 px-4 text-right">Thao tác</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-[var(--color-rule)] text-xs">
            <tr
              v-for="u in users"
              :key="u.id"
              class="hover:bg-[var(--color-paper)] transition-colors"
              :class="{ 'bg-[var(--color-bad-soft)]/35': !u.isActive }"
            >
              <!-- Full Name & Avatar -->
              <td class="py-3.5 px-4">
                <div class="flex items-center gap-3">
                  <div class="w-9 h-9 rounded-lg overflow-hidden border border-[var(--color-rule-2)] bg-[var(--color-paper-2)] flex items-center justify-center shrink-0 font-semibold text-[var(--color-ink)] text-xs">
                    <img
                      v-if="u.avatarUrl"
                      :src="resolveMediaUrl(u.avatarUrl)"
                      :alt="u.fullName"
                      class="w-full h-full object-cover"
                    />
                    <span v-else>{{ (u.fullName || u.username || 'U').charAt(0).toUpperCase() }}</span>
                  </div>
                  <div class="min-w-0">
                    <div class="flex items-center gap-1.5">
                      <span class="font-semibold text-[var(--color-ink)] text-sm">{{ u.fullName }}</span>
                      <span
                        v-if="u.id === auth.userId"
                        class="px-1.5 py-0.5 rounded text-[10px] font-semibold bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]"
                      >
                        Bạn
                      </span>
                    </div>
                  </div>
                </div>
              </td>

              <!-- Username -->
              <td class="py-3.5 px-4 font-mono font-semibold text-[var(--color-ink-2)]">
                {{ u.username }}
              </td>

              <!-- Inline Role Selector -->
              <td class="py-3.5 px-4">
                <BaseSelect
                  :modelValue="u.role"
                  :options="inlineRoleOptions"
                  size="xs"
                  :block="false"
                  :disabled="u.id === auth.userId || busyUserId === u.id"
                  ariaLabel="Phân quyền vai trò"
                  @change="onRoleChange(u, $event)"
                />
              </td>

              <!-- Activity -->
              <td class="py-3.5 px-4 text-center text-[var(--color-muted)] num">
                <span>{{ u.examsCreatedCount }} đề</span>
                <span class="mx-1.5">&bull;</span>
                <span>{{ u.sessionsCount }} lượt thi</span>
              </td>

              <!-- Status -->
              <td class="py-3.5 px-4 text-center">
                <span
                  v-if="u.isActive"
                  class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-[11px] font-semibold bg-[var(--color-ok-soft)] text-[var(--color-ok)] border border-[var(--color-ok-border)]"
                >
                  <span class="w-1.5 h-1.5 rounded-full bg-[var(--color-ok)]"></span>
                  Hoạt động
                </span>
                <span
                  v-else
                  class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-[11px] font-semibold bg-[var(--color-bad-soft)] text-[var(--color-bad)] border border-[var(--color-bad-border)]"
                >
                  <span class="w-1.5 h-1.5 rounded-full bg-[var(--color-bad)]"></span>
                  Đã khóa
                </span>
              </td>

              <!-- Actions -->
              <td class="py-3.5 px-4 text-right">
                <div class="flex items-center justify-end gap-2">
                  <button
                    @click="openResetModal(u)"
                    type="button"
                    class="dossier-btn-secondary px-2.5 py-1.5 rounded-lg text-xs font-medium cursor-pointer"
                    title="Đặt lại mật khẩu mới cho tài khoản này"
                  >
                    Đặt lại MK
                  </button>

                  <button
                    @click="toggleUserActive(u)"
                    type="button"
                    :disabled="u.id === auth.userId || busyUserId === u.id"
                    class="px-2.5 py-1.5 rounded-lg text-xs font-semibold border transition-opacity cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed"
                    :class="u.isActive
                      ? 'bg-[var(--color-bad-soft)] text-[var(--color-bad)] border-[var(--color-bad-border)] hover:opacity-90'
                      : 'bg-[var(--color-ok-soft)] text-[var(--color-ok)] border-[var(--color-ok-border)] hover:opacity-90'"
                    :title="u.id === auth.userId ? 'Không thể tự khóa tài khoản đang đăng nhập' : (u.isActive ? 'Khóa tài khoản' : 'Mở khóa tài khoản')"
                  >
                    {{ busyUserId === u.id ? 'Đang xử lý...' : (u.isActive ? 'Khóa' : 'Mở khóa') }}
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Footer -->
      <div class="px-4 sm:px-5 py-3 bg-[var(--color-paper)] border-t border-[var(--color-rule)] flex items-center justify-between text-xs text-[var(--color-muted)]">
        <span>Hiển thị <strong class="text-[var(--color-ink)] num">{{ users.length }}</strong> tài khoản</span>
        <span>Chỉ Quản trị viên có quyền truy cập mục này</span>
      </div>
    </section>

    <!-- 4. Quản trị Lưu trữ & Dọn dữ liệu Media -->
    <section class="dossier-sheet rounded-xl overflow-hidden flex flex-col" aria-label="Quản trị Lưu trữ và Dọn dữ liệu Media">
      <div class="p-4 sm:p-5 border-b border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col lg:flex-row lg:items-center justify-between gap-4">
        <div class="space-y-1 min-w-0">
          <div class="flex flex-wrap items-center gap-2.5">
            <h2 class="text-base font-semibold text-[var(--color-ink)] tracking-tight">
              Quản trị Lưu trữ &amp; Dọn dữ liệu Media
            </h2>
            <span
              class="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-xs font-medium border"
              :class="storageSummary.cloudStorageEnabled
                ? 'bg-[var(--color-accent-soft)] text-[var(--color-accent)] border-[var(--color-accent-border)]'
                : 'bg-[var(--color-paper-2)] text-[var(--color-ink-2)] border-[var(--color-rule-2)]'"
            >
              <svg aria-hidden="true" class="w-3.5 h-3.5 shrink-0" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                <path v-if="storageSummary.cloudStorageEnabled" d="M17.5 19H9a7 7 0 1 1 6.71-9h1.79a4.5 4.5 0 1 1 0 9Z"/>
                <rect v-else x="3" y="4" width="18" height="16" rx="2"/>
                <line v-if="!storageSummary.cloudStorageEnabled" x1="3" x2="21" y1="10" y2="10"/>
              </svg>
              <span>{{ storageSummary.cloudStorageEnabled ? 'Cloud Storage (S3/Supabase)' : 'Lưu trữ cục bộ' }}</span>
            </span>
          </div>
          <p class="text-xs text-[var(--color-muted)]">
            Giải phóng ảnh check-in, ảnh và âm thanh vi phạm của các kỳ thi đã kết thúc quá hạn. Điểm số và nhật ký vi phạm dạng văn bản luôn được bảo toàn.
          </p>
        </div>

        <div class="flex flex-wrap items-center gap-2.5 shrink-0">
          <BaseSelect
            v-model="retentionDays"
            :options="retentionOptions"
            size="sm"
            :block="false"
            :disabled="loadingStorage || cleaningMedia"
            ariaLabel="Chọn ngưỡng thời gian lưu trữ"
            @change="fetchStorageSummary"
          />

          <button
            @click="fetchStorageSummary"
            type="button"
            :disabled="loadingStorage || cleaningMedia"
            class="dossier-btn-secondary inline-flex items-center gap-1.5 px-3 py-2 rounded-lg text-xs font-medium cursor-pointer whitespace-nowrap disabled:opacity-50"
          >
            <svg aria-hidden="true" class="w-3.5 h-3.5 text-[var(--color-muted)]" :class="{ 'animate-spin': loadingStorage }" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
              <path d="M21 12a9 9 0 1 1-9-9c2.52 0 4.93 1 6.74 2.74L21 8"/>
              <path d="M21 3v5h-5"/>
            </svg>
            <span>Kiểm tra</span>
          </button>

          <button
            @click="cleanupOldMedia"
            type="button"
            :disabled="loadingStorage || cleaningMedia || storageSummary.totalMediaFiles === 0"
            class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-lg text-xs font-semibold cursor-pointer whitespace-nowrap transition-colors bg-[var(--color-bad)] text-white hover:opacity-90 disabled:opacity-45 disabled:cursor-not-allowed"
          >
            <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M3 6h18"/>
              <path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/>
              <path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/>
            </svg>
            <span>{{ cleaningMedia ? 'Đang dọn...' : 'Dọn media cũ' }}</span>
          </button>
        </div>
      </div>

      <div class="p-4 sm:p-5">
        <div v-if="loadingStorage" class="py-6 text-center text-xs text-[var(--color-muted)]">
          Đang thống kê dung lượng media quá {{ retentionDays }} ngày...
        </div>

        <div v-else class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3">
          <div class="p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col justify-between gap-1.5">
            <span class="text-xs font-medium text-[var(--color-muted)]">Kỳ thi đã kết thúc</span>
            <p class="text-xl font-semibold text-[var(--color-ink)] num">{{ storageSummary.endedExamsCount }}</p>
          </div>

          <div class="p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col justify-between gap-1.5">
            <span class="text-xs font-medium text-[var(--color-muted)]">Ảnh check-in</span>
            <p class="text-xl font-semibold text-[var(--color-ink)] num">{{ storageSummary.checkinSnapshotsCount }}</p>
          </div>

          <div class="p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col justify-between gap-1.5">
            <span class="text-xs font-medium text-[var(--color-muted)]">Ảnh vi phạm</span>
            <p class="text-xl font-semibold text-[var(--color-ink)] num">{{ storageSummary.violationSnapshotsCount }}</p>
          </div>

          <div class="p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col justify-between gap-1.5">
            <span class="text-xs font-medium text-[var(--color-muted)]">Âm thanh vi phạm</span>
            <p class="text-xl font-semibold text-[var(--color-ink)] num">{{ storageSummary.violationAudioCount }}</p>
          </div>

          <div class="p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col justify-between gap-1.5 col-span-2 sm:col-span-1">
            <span class="text-xs font-medium text-[var(--color-muted)]">Tổng tệp media cũ</span>
            <p
              class="text-xl font-semibold num"
              :class="storageSummary.totalMediaFiles > 0 ? 'text-[var(--color-bad)]' : 'text-[var(--color-ok)]'"
            >
              {{ storageSummary.totalMediaFiles }}
            </p>
          </div>
        </div>
      </div>
    </section>

    <!-- MODAL 1: TẠO TÀI KHOẢN MỚI -->
    <div
      v-if="showCreateModal"
      class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4"
      @click="showCreateModal = false"
    >
      <div
        class="dossier-sheet rounded-xl max-w-md w-full p-6 space-y-4"
        @click.stop
      >
        <div class="flex items-center justify-between pb-3 border-b border-[var(--color-rule)]">
          <div>
            <h2 class="text-base font-semibold text-[var(--color-ink)]">Tạo tài khoản mới</h2>
            <p class="text-xs text-[var(--color-muted)] mt-0.5">Cấp tài khoản trực tiếp không cần mã mời giảng viên.</p>
          </div>
          <button
            @click="showCreateModal = false"
            type="button"
            class="text-[var(--color-muted)] hover:text-[var(--color-ink)] text-xl font-semibold cursor-pointer"
            aria-label="Đóng"
          >&times;</button>
        </div>

        <form @submit.prevent="submitCreateUser" class="space-y-3.5">
          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Họ và tên</label>
            <input
              v-model="createForm.fullName"
              type="text"
              required
              placeholder="VD: Nguyễn Văn A"
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            >
          </div>

          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Tên đăng nhập / MSSV</label>
            <input
              v-model="createForm.username"
              type="text"
              required
              placeholder="VD: gv.nguyenvana hoặc B21DCCN001"
              class="w-full px-3 py-2 rounded-lg text-sm font-mono bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            >
          </div>

          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Vai trò hệ thống</label>
            <BaseSelect
              v-model="createForm.role"
              :options="createRoleOptions"
              size="md"
            />
          </div>

          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Mật khẩu khởi tạo (tối thiểu 6 ký tự)</label>
            <input
              v-model="createForm.password"
              type="password"
              required
              minlength="6"
              placeholder="Nhập mật khẩu..."
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            >
          </div>

          <div class="pt-3 border-t border-[var(--color-rule)] flex items-center justify-end gap-2">
            <button
              @click="showCreateModal = false"
              type="button"
              class="dossier-btn-secondary px-4 py-2 rounded-lg text-xs font-medium cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              :disabled="creatingUser"
              class="dossier-btn-primary px-4 py-2 rounded-lg text-xs font-semibold cursor-pointer disabled:opacity-50"
            >
              {{ creatingUser ? 'Đang tạo...' : 'Xác nhận tạo' }}
            </button>
          </div>
        </form>
      </div>
    </div>

    <!-- MODAL 2: ĐẶT LẠI MẬT KHẨU -->
    <div
      v-if="resetTargetUser"
      class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4"
      @click="resetTargetUser = null"
    >
      <div
        class="dossier-sheet rounded-xl max-w-md w-full p-6 space-y-4"
        @click.stop
      >
        <div class="flex items-center justify-between pb-3 border-b border-[var(--color-rule)]">
          <div>
            <h2 class="text-base font-semibold text-[var(--color-ink)]">Đặt lại mật khẩu</h2>
            <p class="text-xs text-[var(--color-muted)] mt-0.5">
              Tài khoản: <strong class="text-[var(--color-ink)]">{{ resetTargetUser.fullName }}</strong>
              (<span class="font-mono">{{ resetTargetUser.username }}</span>)
            </p>
          </div>
          <button
            @click="resetTargetUser = null"
            type="button"
            class="text-[var(--color-muted)] hover:text-[var(--color-ink)] text-xl font-semibold cursor-pointer"
            aria-label="Đóng"
          >&times;</button>
        </div>

        <form @submit.prevent="submitResetPassword" class="space-y-3.5">
          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Mật khẩu mới (tối thiểu 6 ký tự)</label>
            <input
              v-model="resetPasswordForm.newPassword"
              type="password"
              required
              minlength="6"
              placeholder="Nhập mật khẩu mới..."
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            >
          </div>

          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Xác nhận mật khẩu mới</label>
            <input
              v-model="resetPasswordForm.confirmPassword"
              type="password"
              required
              minlength="6"
              placeholder="Nhập lại mật khẩu mới..."
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            >
          </div>

          <div class="pt-3 border-t border-[var(--color-rule)] flex items-center justify-end gap-2">
            <button
              @click="resetTargetUser = null"
              type="button"
              class="dossier-btn-secondary px-4 py-2 rounded-lg text-xs font-medium cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              :disabled="resettingPassword"
              class="dossier-btn-primary px-4 py-2 rounded-lg text-xs font-semibold cursor-pointer disabled:opacity-50"
            >
              {{ resettingPassword ? 'Đang lưu...' : 'Đặt lại mật khẩu' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import BaseSelect from '../components/BaseSelect.vue'

const roleFilterOptions = [
  { value: 'all', label: 'Tất cả vai trò' },
  { value: 'Admin', label: 'Quản trị viên (Admin)' },
  { value: 'Teacher', label: 'Giảng viên (Teacher)' },
  { value: 'Student', label: 'Sinh viên (Student)' }
]

const statusFilterOptions = [
  { value: 'all', label: 'Tất cả trạng thái' },
  { value: 'active', label: 'Đang hoạt động' },
  { value: 'locked', label: 'Đã khóa' }
]

const inlineRoleOptions = [
  { value: 'Student', label: 'Sinh viên' },
  { value: 'Teacher', label: 'Giảng viên' },
  { value: 'Admin', label: 'Quản trị viên' }
]

const createRoleOptions = [
  { value: 'Student', label: 'Sinh viên (Student)' },
  { value: 'Teacher', label: 'Giảng viên (Teacher)' },
  { value: 'Admin', label: 'Quản trị viên (Admin)' }
]

const retentionOptions = [
  { value: 30, label: 'Trên 30 ngày' },
  { value: 60, label: 'Trên 60 ngày' },
  { value: 90, label: 'Trên 90 ngày' },
  { value: 180, label: 'Trên 180 ngày' }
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
const resettingPassword = ref(false)
const resetPasswordForm = ref({
  newPassword: '',
  confirmPassword: ''
})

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
  if (createForm.value.password.trim().length < 6) {
    return toast.error('Mật khẩu phải có tối thiểu 6 ký tự.')
  }

  creatingUser.value = true
  try {
    const res = await api.post('/Admin/users', {
      fullName: createForm.value.fullName.trim(),
      username: createForm.value.username.trim(),
      role: createForm.value.role,
      password: createForm.value.password.trim()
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

const onRoleChange = async (user: AdminUserRow, nextRole: string) => {
  if (!nextRole || nextRole === user.role) return

  if (!confirm(`Xác nhận chuyển quyền tài khoản "${user.username}" từ ${user.role} sang ${nextRole}?`)) {
    return
  }

  busyUserId.value = user.id
  try {
    const res = await api.put(`/Admin/users/${user.id}/role`, { role: nextRole })
    toast.success(res.data?.message || 'Đã cập nhật vai trò tài khoản.')
    await fetchUsers()
  } catch (err: any) {
    toast.error('Không thể đổi vai trò: ' + extractErrorMessage(err))
  } finally {
    busyUserId.value = null
  }
}

const toggleUserActive = async (user: AdminUserRow) => {
  const actionLabel = user.isActive ? 'KHÓA' : 'MỞ KHÓA'
  if (!confirm(`XÁC NHẬN ${actionLabel} TÀI KHOẢN: Bạn chắc chắn muốn ${actionLabel.toLowerCase()} tài khoản "${user.username}" (${user.fullName})?`)) {
    return
  }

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
  const pwd = resetPasswordForm.value.newPassword.trim()
  const confirmPwd = resetPasswordForm.value.confirmPassword.trim()

  if (pwd.length < 6) {
    return toast.error('Mật khẩu mới phải có tối thiểu 6 ký tự.')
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
  const confirmed = confirm(
    `Xác nhận xóa ${storageSummary.value.totalMediaFiles} tệp media (ảnh check-in, ảnh và âm thanh vi phạm) của các kỳ thi đã kết thúc quá ${retentionDays.value} ngày?\n\nLưu ý: Điểm số bài thi và nhật ký vi phạm dạng văn bản sẽ được GIỮ NGUYÊN.`
  )
  if (!confirmed) return

  cleaningMedia.value = true
  try {
    const res = await api.post('/Admin/cleanup-media', {
      olderThanDays: retentionDays.value
    })
    toast.success(res.data?.message || 'Đã dọn dẹp dữ liệu media cũ thành công.')
    await fetchStorageSummary()
  } catch (err: any) {
    toast.error('Không thể dọn dữ liệu media: ' + extractErrorMessage(err))
  } finally {
    cleaningMedia.value = false
  }
}

onMounted(() => {
  fetchUsers()
  fetchStorageSummary()
})
</script>
