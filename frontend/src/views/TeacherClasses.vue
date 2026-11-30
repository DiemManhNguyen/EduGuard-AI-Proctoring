<template>
  <div class="max-w-7xl mx-auto space-y-6 pb-10">
    <!-- 1. Page Header -->
    <header class="flex flex-col md:flex-row justify-between items-start md:items-end gap-4 pb-4 border-b border-[var(--color-rule)]">
      <div class="min-w-0">
        <h1 class="text-2xl font-semibold text-[var(--color-ink)] tracking-tight leading-tight">
          Quản lý lớp học phần
        </h1>
        <p class="text-sm text-[var(--color-muted)] mt-1">
          Tổ chức lớp tín chỉ, quản lý danh sách sinh viên theo MSSV và giao đề thi cho đúng lớp phụ trách.
        </p>
      </div>

      <div class="flex items-center gap-2.5 flex-wrap md:shrink-0">
        <button
          @click="loadClasses"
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
            <line x1="12" x2="12" y1="5" y2="19"/>
            <line x1="5" x2="19" y1="12" y2="12"/>
          </svg>
          <span>Tạo lớp mới</span>
        </button>
      </div>
    </header>

    <!-- 2. Main Split Layout -->
    <div class="grid grid-cols-1 lg:grid-cols-12 gap-5 items-start">
      <!-- Left Column: Classes List -->
      <aside class="lg:col-span-4 min-w-0 dossier-sheet rounded-xl overflow-hidden flex flex-col">
        <div class="p-4 border-b border-[var(--color-rule)] bg-[var(--color-paper)] space-y-2.5">
          <div class="flex items-center justify-between">
            <h2 class="text-sm font-semibold text-[var(--color-ink)]">Danh sách lớp ({{ filteredClasses.length }})</h2>
          </div>

          <div class="relative">
            <svg aria-hidden="true" class="w-3.5 h-3.5 text-[var(--color-muted)] absolute left-3 top-1/2 -translate-y-1/2 pointer-events-none" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <circle cx="11" cy="11" r="8"/>
              <line x1="21" x2="16.65" y1="21" y2="16.65"/>
            </svg>
            <input
              v-model="searchQuery"
              type="text"
              placeholder="Tìm theo mã lớp, tên lớp, học kỳ..."
              class="w-full pl-8.5 pr-3 py-2 rounded-lg text-xs bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            >
          </div>
        </div>

        <div v-if="loading && classes.length === 0" class="p-8 text-center text-xs text-[var(--color-muted)]">
          Đang tải danh sách lớp học phần...
        </div>

        <div v-else-if="filteredClasses.length === 0" class="p-8 text-center space-y-2">
          <p class="text-sm font-semibold text-[var(--color-ink)]">
            {{ classes.length === 0 ? 'Chưa có lớp học phần' : 'Không tìm thấy lớp học phần' }}
          </p>
          <p class="text-xs text-[var(--color-muted)]">
            {{ classes.length === 0 ? 'Bấm "Tạo lớp mới" để khởi tạo lớp học phần và thêm danh sách sinh viên.' : 'Không có lớp nào khớp với từ khóa tìm kiếm.' }}
          </p>
        </div>

        <div v-else class="divide-y divide-[var(--color-rule)] max-h-[360px] lg:max-h-[640px] overflow-y-auto">
          <button
            v-for="cls in filteredClasses"
            :key="cls.id"
            @click="selectClass(cls.id)"
            type="button"
            class="w-full text-left p-4 transition-colors cursor-pointer block"
            :class="selectedClassId === cls.id ? 'bg-[var(--color-accent-soft)]' : 'bg-[var(--color-paper-card)] hover:bg-[var(--color-paper)]'"
          >
            <div class="flex items-start justify-between gap-2">
              <div class="min-w-0">
                <div class="flex items-center gap-1.5 flex-wrap">
                  <span class="text-xs font-mono font-semibold px-2 py-0.5 rounded bg-[var(--color-paper-2)] text-[var(--color-ink)] border border-[var(--color-rule)]">
                    {{ cls.code }}
                  </span>
                  <span
                    v-if="cls.isArchived"
                    class="text-[11px] font-medium px-1.5 py-0.5 rounded bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)]"
                  >
                    Lưu trữ
                  </span>
                </div>
                <p class="text-sm font-semibold text-[var(--color-ink)] mt-1.5 line-clamp-1">{{ cls.name }}</p>
              </div>
              <span class="text-[11px] font-mono font-semibold text-[var(--color-accent)] shrink-0">
                {{ cls.joinCode }}
              </span>
            </div>

            <div class="mt-2 flex items-center justify-between gap-2 text-xs text-[var(--color-muted)]">
              <span class="num">{{ cls.membersCount }} SV &bull; {{ cls.examsCount }} đề</span>
              <span v-if="cls.semester" class="truncate">{{ cls.semester }}</span>
            </div>

            <p v-if="isAdmin && cls.teacherName" class="text-[11px] text-[var(--color-ink-2)] mt-1 truncate">
              GV: <strong>{{ cls.teacherName }}</strong> ({{ cls.teacherUsername }})
            </p>
          </button>
        </div>
      </aside>

      <!-- Right Column: Selected Class Detail -->
      <main class="lg:col-span-8 min-w-0 space-y-5">
        <div v-if="!selectedClassId" class="dossier-sheet rounded-xl p-8 sm:p-12 text-center space-y-2">
          <p class="text-sm font-semibold text-[var(--color-ink)]">Chọn một lớp học phần để quản lý</p>
          <p class="text-xs text-[var(--color-muted)]">Danh sách sinh viên, mã tham gia lớp và các đề thi gắn với lớp sẽ hiển thị tại đây.</p>
        </div>

        <div v-else-if="loadingDetail && !classDetail" class="dossier-sheet rounded-xl p-8 sm:p-12 text-center text-xs text-[var(--color-muted)]">
          Đang tải chi tiết lớp học phần...
        </div>

        <template v-else-if="classDetail">
          <!-- Class Summary Card -->
          <section class="dossier-sheet rounded-xl p-4 sm:p-5 space-y-4">
            <div class="flex flex-col sm:flex-row sm:items-start justify-between gap-4">
              <div class="space-y-1 min-w-0">
                <div class="flex items-center gap-2 flex-wrap">
                  <span class="text-xs font-mono font-semibold px-2.5 py-0.5 rounded bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]">
                    {{ classDetail.code }}
                  </span>
                  <span v-if="classDetail.semester" class="text-xs px-2 py-0.5 rounded bg-[var(--color-paper-2)] text-[var(--color-ink-2)] border border-[var(--color-rule)]">
                    {{ classDetail.semester }}
                  </span>
                  <span
                    v-if="classDetail.isArchived"
                    class="text-xs font-medium px-2 py-0.5 rounded bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)]"
                  >
                    Đã lưu trữ
                  </span>
                </div>
                <h2 class="text-lg font-semibold text-[var(--color-ink)] break-words">{{ classDetail.name }}</h2>
                <p v-if="classDetail.description" class="text-xs text-[var(--color-muted)] break-words">{{ classDetail.description }}</p>
              </div>

              <div class="flex flex-wrap items-center gap-2 sm:shrink-0">
                <router-link
                  :to="`/teacher/create-exam?classId=${classDetail.id}`"
                  class="dossier-btn-primary px-3.5 py-1.5 rounded-lg text-xs font-medium cursor-pointer whitespace-nowrap"
                >
                  + Tạo đề cho lớp này
                </router-link>
                <button
                  @click="openEditModal(classDetail)"
                  type="button"
                  class="dossier-btn-secondary px-3 py-1.5 rounded-lg text-xs font-medium cursor-pointer whitespace-nowrap"
                >
                  Sửa lớp
                </button>
                <button
                  @click="deleteSelectedClass"
                  type="button"
                  class="px-3 py-1.5 rounded-lg text-xs font-medium bg-[var(--color-bad-soft)] text-[var(--color-bad)] border border-[var(--color-bad-border)] hover:opacity-90 cursor-pointer whitespace-nowrap"
                >
                  Xóa lớp
                </button>
              </div>
            </div>

            <div class="pt-3 border-t border-[var(--color-rule)] flex flex-wrap items-center justify-between gap-3 text-xs">
              <div class="flex flex-wrap items-center gap-x-4 gap-y-1.5 min-w-0">
                <span class="text-[var(--color-muted)]">
                  Giảng viên phụ trách: <strong class="text-[var(--color-ink)]">{{ classDetail.teacherName }}</strong>
                </span>
                <span class="text-[var(--color-muted)]">
                  Sĩ số: <strong class="text-[var(--color-ink)] num">{{ classDetail.members?.length || 0 }}</strong> sinh viên
                </span>
              </div>

              <button
                @click="copyJoinCode(classDetail.joinCode)"
                type="button"
                class="inline-flex items-center flex-wrap gap-1.5 px-2.5 py-1 rounded-md bg-[var(--color-paper)] border border-[var(--color-rule-2)] hover:bg-[var(--color-paper-2)] text-[var(--color-ink)] font-mono font-semibold cursor-pointer max-w-full"
                title="Sao chép mã để sinh viên tự tham gia lớp"
              >
                <span class="text-[var(--color-muted)] font-sans font-normal">Mã tham gia lớp:</span>
                <span>{{ classDetail.joinCode }}</span>
              </button>
            </div>
          </section>

          <!-- Members Ledger -->
          <section class="dossier-sheet rounded-xl overflow-hidden">
            <div class="p-4 sm:p-5 border-b border-[var(--color-rule)] bg-[var(--color-paper)] flex flex-col sm:flex-row sm:items-center justify-between gap-3">
              <div>
                <h3 class="text-base font-semibold text-[var(--color-ink)]">
                  Danh sách sinh viên lớp (<span class="num">{{ classDetail.members?.length || 0 }}</span>)
                </h3>
                <p class="text-xs text-[var(--color-muted)] mt-0.5">
                  Chỉ sinh viên có trong danh sách này mới nhìn thấy và được dự thi các đề thi gán cho lớp.
                </p>
              </div>
              <button
                @click="openImportModal"
                type="button"
                class="dossier-btn-primary px-3.5 py-1.5 rounded-lg text-xs font-medium cursor-pointer whitespace-nowrap self-start sm:self-auto"
              >
                + Thêm / Nhập danh sách SV
              </button>
            </div>

            <div v-if="!classDetail.members || classDetail.members.length === 0" class="p-10 text-center space-y-1.5">
              <p class="text-sm font-semibold text-[var(--color-ink)]">Lớp học phần chưa có sinh viên</p>
              <p class="text-xs text-[var(--color-muted)]">Hãy nhập danh sách MSSV hoặc gửi mã <strong class="font-mono text-[var(--color-ink)]">{{ classDetail.joinCode }}</strong> cho sinh viên tham gia.</p>
            </div>

            <div v-else class="overflow-x-auto">
              <table class="w-full text-left border-collapse text-xs whitespace-nowrap">
                <thead>
                  <tr class="bg-[var(--color-paper-2)] border-b border-[var(--color-rule)] text-[var(--color-ink-2)] font-semibold">
                    <th class="py-2.5 px-4 w-12 text-center">#</th>
                    <th class="py-2.5 px-4">MSSV / Tên đăng nhập</th>
                    <th class="py-2.5 px-4">Họ và tên</th>
                    <th class="py-2.5 px-4 text-center">Trạng thái tài khoản</th>
                    <th class="py-2.5 px-4 text-right">Thao tác</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-[var(--color-rule)]">
                  <tr v-for="(m, idx) in classDetail.members" :key="m.id" class="hover:bg-[var(--color-paper)] transition-colors">
                    <td class="py-2.5 px-4 text-center text-[var(--color-muted)] num">{{ Number(idx) + 1 }}</td>
                    <td class="py-2.5 px-4 font-mono font-semibold text-[var(--color-ink)]">{{ m.studentCode }}</td>
                    <td class="py-2.5 px-4 font-medium text-[var(--color-ink)]">{{ m.fullName }}</td>
                    <td class="py-2.5 px-4 text-center">
                      <span
                        v-if="m.hasAccount"
                        class="inline-flex items-center px-2 py-0.5 rounded-full text-[11px] font-medium bg-[var(--color-ok-soft)] text-[var(--color-ok)] border border-[var(--color-ok-border)]"
                      >
                        Đã liên kết TK
                      </span>
                      <span
                        v-else
                        class="inline-flex items-center px-2 py-0.5 rounded-full text-[11px] font-medium bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)]"
                        title="Sinh viên chưa tạo tài khoản với MSSV này; khi đăng ký đúng MSSV sẽ tự liên kết"
                      >
                        Chưa đăng ký TK
                      </span>
                    </td>
                    <td class="py-2.5 px-4 text-right">
                      <button
                        @click="removeMember(m)"
                        type="button"
                        class="px-2.5 py-1 rounded text-[11px] font-medium bg-[var(--color-bad-soft)] text-[var(--color-bad)] border border-[var(--color-bad-border)] hover:opacity-90 cursor-pointer"
                      >
                        Xóa
                      </button>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </section>

          <!-- Assigned Exams Section -->
          <section class="dossier-sheet rounded-xl overflow-hidden">
            <div class="p-4 sm:p-5 border-b border-[var(--color-rule)] bg-[var(--color-paper)] flex items-center justify-between">
              <h3 class="text-base font-semibold text-[var(--color-ink)]">
                Đề thi thuộc lớp này (<span class="num">{{ classDetail.exams?.length || 0 }}</span>)
              </h3>
            </div>

            <div v-if="!classDetail.exams || classDetail.exams.length === 0" class="p-8 text-center text-xs text-[var(--color-muted)]">
              Chưa có đề thi nào được gán cho lớp học phần này.
            </div>

            <div v-else class="divide-y divide-[var(--color-rule)]">
              <div
                v-for="ex in classDetail.exams"
                :key="ex.id"
                class="p-4 flex flex-col sm:flex-row sm:items-center justify-between gap-3"
              >
                <div class="min-w-0">
                  <p class="text-sm font-semibold text-[var(--color-ink)] truncate">{{ ex.title }}</p>
                  <p class="text-xs text-[var(--color-muted)] mt-0.5 num">
                    PIN: {{ ex.accessCode }} &bull; {{ ex.durationMinutes }} phút
                  </p>
                </div>

                <div class="flex flex-wrap items-center gap-2 shrink-0">
                  <router-link
                    :to="`/teacher/exam/${ex.id}/live`"
                    class="px-2.5 py-1.5 rounded-lg text-xs font-medium bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] cursor-pointer whitespace-nowrap"
                  >
                    Giám sát
                  </router-link>
                  <router-link
                    :to="`/teacher/exam/${ex.id}/leaderboard`"
                    class="dossier-btn-secondary px-2.5 py-1.5 rounded-lg text-xs font-medium cursor-pointer whitespace-nowrap"
                  >
                    Bảng điểm
                  </router-link>
                </div>
              </div>
            </div>
          </section>
        </template>
      </main>
    </div>

    <!-- MODAL 1: TẠO / SỬA LỚP HỌC PHẦN -->
    <div
      v-if="showClassModal"
      class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4"
      @click="showClassModal = false"
    >
      <div class="dossier-sheet rounded-xl max-w-lg w-full p-4 sm:p-6 space-y-4 max-h-[90vh] overflow-y-auto" @click.stop>
        <div class="flex items-center justify-between gap-3 pb-3 border-b border-[var(--color-rule)]">
          <h2 class="text-base font-semibold text-[var(--color-ink)]">
            {{ editingClassId ? 'Chỉnh sửa lớp học phần' : 'Tạo lớp học phần mới' }}
          </h2>
          <button @click="showClassModal = false" type="button" class="text-[var(--color-muted)] hover:text-[var(--color-ink)] text-xl font-semibold cursor-pointer shrink-0">&times;</button>
        </div>

        <form @submit.prevent="submitClassForm" class="space-y-3.5">
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Mã lớp học phần</label>
              <input
                v-model="classForm.code"
                type="text"
                required
                placeholder="VD: INT1306-01"
                class="w-full px-3 py-2 rounded-lg text-sm font-mono bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              >
            </div>
            <div>
              <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Học kỳ</label>
              <input
                v-model="classForm.semester"
                type="text"
                placeholder="VD: HK1 2026-2027"
                class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              >
            </div>
          </div>

          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Tên lớp / Học phần</label>
            <input
              v-model="classForm.name"
              type="text"
              required
              placeholder="VD: Mạng máy tính - Nhóm 01"
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            >
          </div>

          <div v-if="isAdmin">
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Phân công Giảng viên phụ trách</label>
            <BaseSelect
              v-model="classForm.teacherId"
              :options="assignableTeacherOptions"
              size="md"
            />
          </div>

          <div>
            <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1">Mô tả (tùy chọn)</label>
            <textarea
              v-model="classForm.description"
              rows="2"
              placeholder="Ghi chú lịch học hoặc phòng học..."
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            ></textarea>
          </div>

          <label v-if="editingClassId" class="flex items-center gap-2 text-xs font-medium text-[var(--color-ink-2)] cursor-pointer">
            <input type="checkbox" v-model="classForm.isArchived" class="w-4 h-4 accent-[var(--color-accent)]">
            <span>Lưu trữ lớp học phần (ẩn khỏi danh sách lớp đang hoạt động của sinh viên)</span>
          </label>

          <div class="pt-3 border-t border-[var(--color-rule)] flex items-center justify-end gap-2">
            <button @click="showClassModal = false" type="button" class="dossier-btn-secondary px-4 py-2 rounded-lg text-xs font-medium cursor-pointer">Hủy</button>
            <button type="submit" :disabled="savingClass" class="dossier-btn-primary px-4 py-2 rounded-lg text-xs font-semibold cursor-pointer disabled:opacity-50">
              {{ savingClass ? 'Đang lưu...' : (editingClassId ? 'Lưu thay đổi' : 'Tạo lớp học phần') }}
            </button>
          </div>
        </form>
      </div>
    </div>

    <!-- MODAL 2: THÊM / NHẬP DANH SÁCH SINH VIÊN -->
    <div
      v-if="showImportModal"
      class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4"
      @click="showImportModal = false"
    >
      <div class="dossier-sheet rounded-xl max-w-2xl w-full p-4 sm:p-6 space-y-4 max-h-[90vh] flex flex-col" @click.stop>
        <div class="flex items-center justify-between gap-3 pb-3 border-b border-[var(--color-rule)] shrink-0">
          <div class="min-w-0">
            <h2 class="text-base font-semibold text-[var(--color-ink)]">Thêm / Nhập danh sách sinh viên</h2>
            <p class="text-xs text-[var(--color-muted)] mt-0.5">Thêm từng sinh viên hoặc dán danh sách từ Excel (cột MSSV và Họ tên).</p>
          </div>
          <button @click="showImportModal = false" type="button" class="text-[var(--color-muted)] hover:text-[var(--color-ink)] text-xl font-semibold cursor-pointer shrink-0">&times;</button>
        </div>

        <div class="space-y-4 overflow-y-auto flex-1 pr-1">
          <!-- Quick single add -->
          <div class="p-3.5 rounded-lg bg-[var(--color-paper)] border border-[var(--color-rule)] space-y-2">
            <span class="text-xs font-semibold text-[var(--color-ink)] block">Thêm nhanh 1 sinh viên</span>
            <div class="flex flex-col sm:flex-row gap-2">
              <input
                v-model="singleStudent.studentCode"
                type="text"
                placeholder="MSSV / Username"
                class="sm:w-44 px-3 py-1.5 rounded-lg text-xs font-mono bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              >
              <input
                v-model="singleStudent.fullName"
                type="text"
                placeholder="Họ và tên sinh viên"
                class="flex-1 px-3 py-1.5 rounded-lg text-xs bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              >
              <button
                @click="appendSingleStudent"
                type="button"
                class="dossier-btn-secondary px-3 py-1.5 rounded-lg text-xs font-medium cursor-pointer shrink-0"
              >
                + Chèn dòng
              </button>
            </div>
          </div>

          <!-- Bulk paste -->
          <div class="space-y-1.5">
            <label class="block text-xs font-semibold text-[var(--color-ink-2)]">
              Hoặc dán hàng loạt (Mỗi dòng: <code class="bg-[var(--color-paper-2)] px-1 py-0.5 rounded">MSSV, Họ tên</code> hoặc copy từ Excel)
            </label>
            <textarea
              v-model="importRawText"
              rows="6"
              placeholder="B21DCCN001, Nguyễn Văn An&#10;B21DCCN002, Trần Thị Bình"
              class="w-full p-3 rounded-lg text-xs font-mono bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            ></textarea>
          </div>

          <div class="text-xs text-[var(--color-muted)]">
            Nhận diện hợp lệ: <strong class="text-[var(--color-accent)] num">{{ parsedStudentsPreview.length }}</strong> sinh viên.
          </div>
        </div>

        <div class="pt-3 border-t border-[var(--color-rule)] flex items-center justify-end gap-2 shrink-0">
          <button @click="showImportModal = false" type="button" class="dossier-btn-secondary px-4 py-2 rounded-lg text-xs font-medium cursor-pointer">Hủy</button>
          <button
            @click="submitImportMembers"
            type="button"
            :disabled="importingMembers || parsedStudentsPreview.length === 0"
            class="dossier-btn-primary px-4 py-2 rounded-lg text-xs font-semibold cursor-pointer disabled:opacity-50"
          >
            {{ importingMembers ? 'Đang nhập...' : `Lưu ${parsedStudentsPreview.length} sinh viên vào lớp` }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import api from '../api/axios'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import BaseSelect from '../components/BaseSelect.vue'

const auth = useAuthStore()
const toast = useToast()

const isAdmin = computed(() => auth.role === 'Admin')

const loading = ref(false)
const loadingDetail = ref(false)
const classes = ref<any[]>([])
const selectedClassId = ref<number | null>(null)
const classDetail = ref<any>(null)
const searchQuery = ref('')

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
  if (!confirm(`XÁC NHẬN XÓA LỚP: Bạn chắc chắn muốn xóa lớp "${classDetail.value.code} - ${classDetail.value.name}"?`)) {
    return
  }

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
  if (!confirm(`Xóa sinh viên "${member.studentCode} - ${member.fullName}" khỏi lớp học phần?`)) return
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
