<template>
  <div class="w-full max-w-full flex flex-col gap-5 pb-12 min-w-0">
    <!-- 1. Tiêu đề trang & Các nút thao tác chính -->
    <a-card :bordered="true" :body-style="{ padding: '18px 22px' }" class="rounded-xl shadow-xs">
      <div class="flex flex-col xl:flex-row xl:items-center justify-between gap-4">
        <div class="min-w-0">
          <h1 class="text-xl sm:text-2xl font-bold text-zinc-900 tracking-tight m-0">
            Nhật ký vi phạm
          </h1>
          <p class="text-xs sm:text-sm text-zinc-500 mt-1 mb-0">
            Danh sách sự vụ và bằng chứng bất thường được camera AI cùng hệ thống giám sát trình duyệt ghi nhận.
          </p>
        </div>

        <a-space wrap :size="8" class="shrink-0">
          <a-tooltip :title="autoRefresh ? 'Đang tự động cập nhật mỗi 15 giây' : 'Bật tự động cập nhật mỗi 15 giây'">
            <a-button :type="autoRefresh ? 'default' : 'dashed'" @click="toggleAutoRefresh">
              <template #icon>
                <a-badge :status="autoRefresh ? 'processing' : 'default'" />
              </template>
              {{ autoRefresh ? 'Tự động đồng bộ: Bật' : 'Tự động đồng bộ' }}
            </a-button>
          </a-tooltip>

          <a-button @click="exportCSV">
            <template #icon><DownloadOutlined /></template>
            Xuất tệp CSV
          </a-button>

          <a-button type="primary" :loading="loading" @click="fetchData">
            <template #icon><SyncOutlined /></template>
            Làm mới
          </a-button>
        </a-space>
      </div>
    </a-card>

    <!-- 2. 4 Thẻ Thống kê KPI & Lọc nhanh -->
    <a-row :gutter="[16, 16]">
      <a-col :xs="24" :sm="12" :xl="6">
        <a-card
          hoverable
          size="small"
          :bordered="true"
          class="rounded-xl h-full cursor-pointer transition-all"
          :class="activeFilter === 'all' ? 'border-blue-500 ring-2 ring-blue-500/15' : ''"
          @click="activeFilter = 'all'"
        >
          <a-statistic
            title="Tất cả sự vụ"
            :value="logs.length"
            :value-style="{ fontWeight: 700, fontSize: '26px' }"
          >
            <template #suffix>
              <SafetyCertificateOutlined class="text-zinc-400 text-lg ml-1" />
            </template>
          </a-statistic>
          <p class="text-xs text-zinc-500 mt-1 mb-0">{{ groupedCandidates.length }} thí sinh liên quan</p>
        </a-card>
      </a-col>

      <a-col :xs="24" :sm="12" :xl="6">
        <a-card
          hoverable
          size="small"
          :bordered="true"
          class="rounded-xl h-full cursor-pointer transition-all"
          :class="activeFilter === 'hard' ? 'border-rose-500 ring-2 ring-rose-500/15' : ''"
          @click="activeFilter = 'hard'"
        >
          <a-statistic
            title="Vi phạm cứng"
            :value="hardLogsCount"
            :value-style="{ color: '#e11d48', fontWeight: 700, fontSize: '26px' }"
          >
            <template #suffix>
              <ExclamationCircleOutlined class="text-rose-500 text-lg ml-1" />
            </template>
          </a-statistic>
          <p class="text-xs text-zinc-500 mt-1 mb-0">{{ faceLogsCount }} Khuôn mặt · {{ tabLogsCount }} Chuyển thẻ/Màn hình</p>
        </a-card>
      </a-col>

      <a-col :xs="24" :sm="12" :xl="6">
        <a-card
          hoverable
          size="small"
          :bordered="true"
          class="rounded-xl h-full cursor-pointer transition-all"
          :class="activeFilter === 'soft' ? 'border-amber-500 ring-2 ring-amber-500/15' : ''"
          @click="activeFilter = 'soft'"
        >
          <a-statistic
            title="Cảnh báo mềm"
            :value="softLogsCount"
            :value-style="{ color: '#d97706', fontWeight: 700, fontSize: '26px' }"
          >
            <template #suffix>
              <WarningOutlined class="text-amber-500 text-lg ml-1" />
            </template>
          </a-statistic>
          <p class="text-xs text-zinc-500 mt-1 mb-0">Âm thanh, quay đầu, liếc mắt</p>
        </a-card>
      </a-col>

      <a-col :xs="24" :sm="12" :xl="6">
        <a-card
          hoverable
          size="small"
          :bordered="true"
          class="rounded-xl h-full cursor-pointer transition-all"
          :class="activeFilter === 'highRisk' ? 'border-red-600 ring-2 ring-red-600/15' : ''"
          @click="activeFilter = 'highRisk'"
        >
          <a-statistic
            title="Cần xử lý gấp"
            :value="highRiskCandidatesCount"
            :value-style="{ color: '#b91c1c', fontWeight: 700, fontSize: '26px' }"
          >
            <template #suffix>
              <TeamOutlined class="text-red-600 text-lg ml-1" />
            </template>
          </a-statistic>
          <p class="text-xs text-zinc-500 mt-1 mb-0">Thí sinh có chỉ số rủi ro ≥ 55 điểm</p>
        </a-card>
      </a-col>
    </a-row>

    <!-- 3. Thanh tìm kiếm, chọn bài thi, ẩn ca đã duyệt & chuyển chế độ xem -->
    <a-card :bordered="true" :body-style="{ padding: '14px 16px' }" class="rounded-xl shadow-xs">
      <div class="flex flex-col lg:flex-row items-stretch lg:items-center justify-between gap-3">
        <a-input-search
          v-model:value="searchQuery"
          placeholder="Tìm theo tên thí sinh, mã sinh viên (MSSV), bài thi..."
          allow-clear
          class="flex-1 min-w-[240px]"
        />

        <div class="flex flex-wrap items-center gap-3">
          <a-select
            v-model:value="selectedExamId"
            show-search
            :filter-option="filterExamOption"
            :options="examSelectOptions"
            placeholder="Chọn bài thi"
            class="min-w-[220px]"
          />

          <div class="inline-flex items-center gap-2 px-2.5 py-1 rounded-lg bg-zinc-50 border border-zinc-200">
            <a-switch
              :checked="hideReviewed"
              size="small"
              @change="toggleHideReviewed"
            />
            <span class="text-xs font-medium text-zinc-700 select-none">Ẩn ca đã duyệt</span>
          </div>

          <a-segmented
            :value="viewMode"
            :options="viewModeOptions"
            @change="handleViewModeChange"
          />
        </div>
      </div>
    </a-card>

    <!-- 4A. CHẾ ĐỘ XEM 1: THEO THÍ SINH -->
    <div v-if="viewMode === 'grouped'" class="flex flex-col gap-4">
      <a-card v-if="displayedGroupedCandidates.length === 0" :bordered="true" class="rounded-xl">
        <a-empty
          :description="hideReviewed && groupedCandidates.length > 0 ? 'Đã rà soát xong các ca hiện tại' : 'Không có dữ liệu thí sinh vi phạm'"
        >
          <p class="text-xs text-zinc-500 mb-3">
            {{ hideReviewed && groupedCandidates.length > 0
              ? 'Các ca thi đã duyệt đang được tạm ẩn khỏi danh sách.'
              : 'Không tìm thấy hồ sơ thí sinh nào phù hợp với bài thi hoặc bộ lọc đang chọn.' }}
          </p>
          <a-button v-if="hideReviewed" type="primary" @click="toggleHideReviewed">
            Hiện lại các ca đã duyệt
          </a-button>
        </a-empty>
      </a-card>

      <div v-else class="flex flex-col gap-4">
        <!-- Thanh công cụ chọn hàng loạt -->
        <a-card :bordered="true" :body-style="{ padding: '12px 16px' }" class="rounded-xl shadow-xs">
          <div class="flex flex-wrap items-center justify-between gap-3">
            <div class="flex flex-wrap items-center gap-3">
              <a-checkbox
                :checked="isAllDisplayedSelected"
                :indeterminate="selectedSessionIds.length > 0 && !isAllDisplayedSelected"
                @change="toggleSelectAllDisplayed"
              >
                <span class="text-xs sm:text-sm font-semibold text-zinc-800">
                  Chọn tất cả ({{ displayedGroupedCandidates.length }} thí sinh)
                </span>
              </a-checkbox>

              <a-tag v-if="selectedSessionIds.length > 0" color="blue" class="m-0 font-semibold">
                Đã chọn {{ selectedSessionIds.length }}
              </a-tag>
            </div>

            <a-space v-if="selectedSessionIds.length > 0" wrap :size="8">
              <a-popconfirm
                :title="`Bỏ qua toàn bộ lưu ý nhẹ của ${selectedSessionIds.length} thí sinh đã chọn?`"
                ok-text="Xác nhận"
                cancel-text="Hủy"
                @confirm="bulkDismissLogs(true)"
              >
                <a-button size="small" :loading="bulkActionLoading">
                  Bỏ qua lưu ý nhẹ
                </a-button>
              </a-popconfirm>

              <a-button
                v-if="selectedInProgressCount > 0"
                size="small"
                type="primary"
                ghost
                :loading="bulkActionLoading"
                @click="openBulkWarnModal"
              >
                <template #icon><MessageOutlined /></template>
                Nhắc nhở ({{ selectedInProgressCount }} đang thi)
              </a-button>

              <a-popconfirm
                v-if="selectedInProgressCount > 0"
                :title="`Xác nhận đình chỉ ${selectedInProgressCount} thí sinh đang thi đã chọn?`"
                ok-text="Đình chỉ ngay"
                cancel-text="Hủy"
                ok-type="danger"
                @confirm="bulkDisqualifySelected"
              >
                <a-button danger type="primary" size="small" :loading="bulkActionLoading">
                  Đình chỉ ({{ selectedInProgressCount }} đang thi)
                </a-button>
              </a-popconfirm>

              <a-popconfirm
                :title="`Xác nhận xóa toàn bộ nhật ký vi phạm của ${selectedSessionIds.length} thí sinh đã chọn?`"
                ok-text="Xóa toàn bộ"
                cancel-text="Hủy"
                ok-type="danger"
                @confirm="bulkDismissLogs(false)"
              >
                <a-button danger size="small" :loading="bulkActionLoading">
                  Xóa toàn bộ nhật ký đã chọn
                </a-button>
              </a-popconfirm>
            </a-space>
          </div>
        </a-card>

        <!-- Danh sách thẻ thí sinh vi phạm -->
        <a-card
          v-for="candidate in displayedGroupedCandidates"
          :key="candidate.examSessionId"
          :bordered="true"
          :body-style="{ padding: '0px' }"
          class="rounded-xl shadow-xs overflow-hidden transition-all"
          :class="selectedSessionIds.includes(candidate.examSessionId) ? 'border-blue-500 ring-2 ring-blue-500/15' : ''"
        >
          <!-- Đầu thẻ: Thông tin thí sinh & Thao tác -->
          <div class="p-4 sm:p-5 border-b border-zinc-100 flex flex-col xl:flex-row xl:items-center justify-between gap-4 bg-zinc-50/60">
            <div class="flex items-center gap-3.5 min-w-0 flex-1">
              <a-checkbox
                :checked="selectedSessionIds.includes(candidate.examSessionId)"
                @change="toggleSelectSession(candidate.examSessionId)"
              />

              <a-avatar
                :size="48"
                shape="square"
                :src="candidate.checkinSnapshotUrl ? resolveMediaUrl(candidate.checkinSnapshotUrl) : (candidate.studentAvatar ? resolveMediaUrl(candidate.studentAvatar) : undefined)"
                class="shrink-0 rounded-xl border border-zinc-200 bg-zinc-200 text-zinc-800 font-bold"
              >
                {{ candidate.studentName.charAt(0).toUpperCase() }}
              </a-avatar>

              <div class="min-w-0 flex-1">
                <div class="flex items-center gap-2 flex-wrap">
                  <h3 class="text-base font-bold text-zinc-900 leading-snug m-0">
                    {{ candidate.studentName }}
                  </h3>
                  <span v-if="candidate.studentUsername" class="font-mono text-xs text-zinc-500">
                    ({{ candidate.studentUsername }})
                  </span>

                  <a-tag :color="candidate.sessionStatusColor" class="m-0 font-semibold">
                    {{ candidate.sessionStatusText }}
                  </a-tag>

                  <a-tag :color="candidate.criTagColor" class="m-0 font-semibold">
                    Rủi ro: {{ candidate.cri }}đ ({{ candidate.criLevelLabel }})
                  </a-tag>

                  <a-tag v-if="candidate.sessionIsReviewed" color="success" class="m-0 font-semibold">
                    Đã duyệt
                  </a-tag>

                  <a-tag v-if="candidate.sessionPenaltyPercent > 0" color="error" class="m-0 font-semibold">
                    Trừ {{ candidate.sessionPenaltyPercent }}% (Còn {{ candidate.totalScore }}đ)
                  </a-tag>
                </div>

                <div class="flex items-center gap-2 text-xs text-zinc-600 mt-1 flex-wrap">
                  <span class="font-semibold text-zinc-800">{{ candidate.examTitle }}</span>
                  <span>·</span>
                  <span v-if="candidate.hardCount > 0" class="font-bold text-rose-600">
                    {{ candidate.hardCount }} vi phạm
                  </span>
                  <span v-if="candidate.hardCount > 0 && candidate.softCount > 0" class="text-zinc-400">·</span>
                  <span v-if="candidate.softCount > 0" class="font-semibold text-amber-700">
                    {{ candidate.softCount }} lưu ý nhẹ
                  </span>
                  <span>·</span>
                  <span class="text-zinc-500">
                    Cập nhật: {{ new Date(candidate.latestLogTime).toLocaleTimeString('vi-VN') }}
                  </span>
                </div>
              </div>
            </div>

            <!-- Các nút thao tác từng thí sinh -->
            <a-space wrap :size="6" class="shrink-0">
              <a-tooltip v-if="candidate.logs.length > 0" title="Xem đối soát danh tính 3 chiều và chi tiết vi phạm">
                <a-button type="primary" size="small" @click="openModal(candidate.logs[0])">
                  <template #icon><EyeOutlined /></template>
                  Đối soát ({{ candidate.logs.length }})
                </a-button>
              </a-tooltip>

              <a-tooltip title="Đánh dấu đã xem xong ca thi này">
                <a-button
                  size="small"
                  :type="candidate.sessionIsReviewed ? 'dashed' : 'default'"
                  @click="toggleReviewStatus(candidate.examSessionId)"
                >
                  <template #icon><CheckOutlined v-if="candidate.sessionIsReviewed" /></template>
                  {{ candidate.sessionIsReviewed ? 'Đã duyệt' : 'Đánh dấu duyệt' }}
                </a-button>
              </a-tooltip>

              <!-- Chọn mức trừ % điểm (chỉ hiện khi đã nộp bài) -->
              <a-select
                v-if="candidate.sessionStatus === 'Submitted'"
                :value="candidate.sessionPenaltyPercent"
                :options="penaltyOptions"
                size="small"
                style="width: 138px"
                @change="(val: any) => applyPenalty(candidate.examSessionId, Number(val))"
              />

              <a-tooltip title="In biên bản sự vụ mẫu A4 chuẩn Bộ GD&ĐT">
                <router-link :to="'/teacher/incident-report/' + candidate.examSessionId">
                  <a-button size="small">
                    <template #icon><FileTextOutlined /></template>
                    Biên bản
                  </a-button>
                </router-link>
              </a-tooltip>

              <a-tooltip title="Xem bản đồ nhiệt và tua dòng thời gian chi tiết">
                <a-button size="small" @click="openCandidateTimeline(candidate.examSessionId)">
                  <template #icon><ClockCircleOutlined /></template>
                  Dòng thời gian
                </a-button>
              </a-tooltip>

              <a-popconfirm
                v-if="candidate.sessionStatus !== 'Submitted' && candidate.sessionStatus !== 'Banned'"
                :title="`Xác nhận đình chỉ ca thi của thí sinh ${candidate.studentName}? Thí sinh sẽ bị đóng bài ngay lập tức.`"
                ok-text="Đình chỉ ngay"
                cancel-text="Hủy"
                ok-type="danger"
                @confirm="confirmDisqualify(candidate)"
              >
                <a-button danger size="small">
                  <template #icon><StopOutlined /></template>
                  Đình chỉ
                </a-button>
              </a-popconfirm>
            </a-space>
          </div>

          <!-- Thân thẻ: Danh sách hành vi & Bộ sưu tập ảnh bằng chứng -->
          <div class="p-4 sm:p-5 space-y-4">
            <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
              <div v-if="candidate.hardItems.length > 0" class="space-y-1.5">
                <p class="font-bold text-rose-700 uppercase tracking-wider text-[11px] m-0">Vi phạm nghiêm trọng</p>
                <ul class="space-y-1 list-none p-0 m-0">
                  <li
                    v-for="item in candidate.hardItems"
                    :key="'h-' + item.type"
                    class="flex items-center justify-between gap-2 text-zinc-800 bg-rose-50/50 border border-rose-100 px-2.5 py-1.5 rounded-lg"
                  >
                    <span class="flex items-center gap-1.5 min-w-0 truncate">
                      <a-badge status="error" />
                      <span class="truncate">{{ item.type }}</span>
                    </span>
                    <span class="font-mono font-bold text-rose-700 shrink-0">{{ item.count }} lần</span>
                  </li>
                </ul>
              </div>

              <div v-if="candidate.softItems.length > 0" class="space-y-1.5">
                <p class="font-bold text-amber-700 uppercase tracking-wider text-[11px] flex items-center justify-between m-0">
                  <span>Lưu ý nhẹ (AI nhắc nhở)</span>
                  <a-tag v-if="candidate.audioCount > 0" color="blue" class="m-0 text-[10px]">
                    {{ candidate.audioCount }} tệp ghi âm
                  </a-tag>
                </p>
                <ul class="space-y-1 list-none p-0 m-0">
                  <li
                    v-for="item in candidate.softItems"
                    :key="'s-' + item.type"
                    class="flex items-center justify-between gap-2 text-zinc-700 bg-amber-50/50 border border-amber-100 px-2.5 py-1.5 rounded-lg"
                  >
                    <span class="flex items-center gap-1.5 min-w-0 truncate">
                      <a-badge status="warning" />
                      <span class="truncate">{{ item.type }}</span>
                    </span>
                    <span class="font-mono font-bold text-amber-800 shrink-0">{{ item.count }} lần</span>
                  </li>
                </ul>
              </div>
            </div>

            <!-- Hàng ảnh bằng chứng -->
            <div>
              <div v-if="candidate.logsWithPhoto.length > 0" class="flex items-center gap-3 overflow-x-auto pb-1.5 w-full max-w-full min-w-0">
                <div
                  v-for="log in candidate.logsWithPhoto"
                  :key="log.id"
                  @click="openModal(log)"
                  class="group flex flex-col items-start cursor-pointer shrink-0 w-32"
                >
                  <div class="w-32 h-20 rounded-lg overflow-hidden border border-zinc-200 group-hover:border-blue-500 group-hover:shadow-md transition-all bg-zinc-100 relative">
                    <img
                      :src="resolveMediaUrl(log.snapshotUrl)"
                      class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-200"
                      alt="Ảnh bằng chứng"
                    />
                    <span
                      class="absolute top-1.5 left-1.5 px-1.5 py-0.5 rounded text-[9px] font-bold text-white"
                      :class="isSoftLog(log) ? 'bg-amber-600/90' : 'bg-rose-600/90'"
                    >
                      {{ shortLogLabel(log.cheatingType) }}
                    </span>
                  </div>
                  <span class="text-[11px] font-mono text-zinc-500 mt-1">
                    {{ new Date(log.createdAt).toLocaleTimeString('vi-VN') }}
                  </span>
                </div>
              </div>

              <div v-else class="py-2.5 px-3 bg-zinc-50 rounded-lg border border-zinc-200 text-xs text-zinc-500 italic flex items-center gap-2">
                <InfoCircleOutlined class="text-zinc-400" />
                <span>Sự vụ trình duyệt ghi nhận (không có ảnh chụp camera).</span>
              </div>
            </div>
          </div>
        </a-card>
      </div>
    </div>

    <!-- 4B. CHẾ ĐỘ XEM 2: KHÔNG GIAN RÀ SOÁT 2 CỘT (HÀNG ĐỢI + DÒNG THỜI GIAN) -->
    <a-row v-else-if="viewMode === 'heatmap'" :gutter="[16, 16]" align="top">
      <!-- Cột trái: Hàng đợi rà soát ưu tiên -->
      <a-col :xs="24" :lg="8">
        <a-card :bordered="true" :body-style="{ padding: '0px' }" class="rounded-xl shadow-xs overflow-hidden">
          <div class="p-4 border-b border-zinc-100 bg-zinc-50/70 space-y-3">
            <div class="flex items-center justify-between gap-2">
              <div>
                <h3 class="font-bold text-sm text-zinc-900 m-0">Hàng đợi rà soát</h3>
                <p class="text-[11px] text-zinc-500 m-0">Ưu tiên thí sinh có vi phạm cứng lên đầu</p>
              </div>
              <a-tag color="blue" class="m-0 font-mono font-bold">
                {{ priorityQueueCandidates.length }} ca
              </a-tag>
            </div>

            <div class="flex items-center justify-between px-3 py-1.5 rounded-lg bg-white border border-zinc-200">
              <span class="text-xs font-medium text-zinc-700">Chỉ hiện có vi phạm cứng</span>
              <a-switch v-model:checked="onlyHardInQueue" size="small" />
            </div>
          </div>

          <div v-if="priorityQueueCandidates.length === 0" class="p-8">
            <a-empty description="Không có thí sinh nào phù hợp với bộ lọc hiện tại." />
          </div>

          <div v-else class="divide-y divide-zinc-100 max-h-[680px] overflow-y-auto">
            <button
              v-for="(c, idx) in priorityQueueCandidates"
              :key="'q-' + c.examSessionId"
              type="button"
              @click="selectedHeatmapSessionId = c.examSessionId"
              class="w-full p-3.5 text-left transition-colors flex items-start gap-3 cursor-pointer border-0"
              :class="selectedHeatmapSessionId === c.examSessionId ? 'bg-blue-50 text-zinc-900 border-l-4 border-l-blue-600' : 'bg-white hover:bg-zinc-50 text-zinc-900'"
            >
              <span
                class="w-6 h-6 rounded-full inline-flex items-center justify-center text-[11px] font-mono font-bold shrink-0 mt-0.5"
                :class="selectedHeatmapSessionId === c.examSessionId
                  ? 'bg-blue-600 text-white'
                  : (c.hardCount > 0 ? 'bg-rose-100 text-rose-700' : 'bg-zinc-100 text-zinc-600')"
              >
                {{ idx + 1 }}
              </span>

              <a-avatar
                :size="36"
                shape="square"
                :src="c.checkinSnapshotUrl ? resolveMediaUrl(c.checkinSnapshotUrl) : (c.studentAvatar ? resolveMediaUrl(c.studentAvatar) : undefined)"
                class="shrink-0 rounded-lg bg-zinc-200 text-zinc-800 font-bold text-xs"
              >
                {{ c.studentName.charAt(0) }}
              </a-avatar>

              <div class="min-w-0 flex-1">
                <div class="flex items-center justify-between gap-2">
                  <span class="font-bold text-sm truncate">{{ c.studentName }}</span>
                  <a-tag
                    :color="c.cri >= 55 ? 'error' : (c.hardCount > 0 || c.cri >= 25 ? 'warning' : 'default')"
                    class="m-0 text-[10px] shrink-0"
                  >
                    {{ c.cri >= 55 ? 'Nghiêm trọng' : (c.hardCount > 0 || c.cri >= 25 ? 'Cần xem xét' : 'Nhẹ') }}
                  </a-tag>
                </div>

                <p class="text-[11px] truncate mt-0.5 mb-0 text-zinc-500">
                  {{ c.studentUsername || 'Chưa có' }} · {{ c.examTitle }}
                </p>

                <div class="flex items-center gap-2 mt-1.5 text-[11px] font-semibold">
                  <span v-if="c.hardCount > 0" class="text-rose-600">
                    {{ c.hardCount }} vi phạm
                  </span>
                  <span v-if="c.softCount > 0" class="text-amber-700">
                    {{ c.softCount }} lưu ý
                  </span>
                  <span class="ml-auto text-[10px] font-normal text-zinc-400">
                    {{ c.sessionStatusText }}
                  </span>
                </div>
              </div>
            </button>
          </div>
        </a-card>
      </a-col>

      <!-- Cột phải: Trình phát dòng thời gian & 12 phân đoạn nhiệt -->
      <a-col :xs="24" :lg="16" class="min-w-0">
        <SessionTimelinePlayer
          v-if="selectedHeatmapSessionId"
          :sessionId="selectedHeatmapSessionId"
          :refreshKey="timelineRefreshKey"
          @openForensic="openModal"
          @dismissEvent="deleteLog"
        />
        <a-card v-else :bordered="true" class="rounded-xl">
          <a-empty description="Chọn một thí sinh từ Hàng đợi rà soát bên trái để xem chi tiết diễn biến ca thi." />
        </a-card>
      </a-col>
    </a-row>

    <!-- 5. HỘP THOẠI ĐỐI SOÁT DANH TÍNH 3 CHIỀU & BẰNG CHỨNG CHI TIẾT -->
    <a-modal
      :open="Boolean(selectedLog)"
      :width="920"
      :footer="null"
      centered
      @cancel="selectedLog = null"
    >
      <template #title>
        <div v-if="selectedLog" class="space-y-1">
          <div class="flex items-center gap-2 flex-wrap">
            <span class="text-base font-bold text-zinc-900">Đối soát &amp; Thẩm định vi phạm khảo thí</span>
            <a-tag class="m-0 font-mono">Sự vụ #{{ selectedLog.id }}</a-tag>
            <a-tag :color="isSoftLog(selectedLog) ? 'warning' : 'error'" class="m-0 font-semibold">
              {{ isSoftLog(selectedLog) ? 'Lưu ý nhẹ' : 'Vi phạm cứng' }}
            </a-tag>
          </div>
          <p class="text-xs text-zinc-600 font-normal m-0 flex flex-wrap items-center gap-x-2 gap-y-0.5">
            <strong class="text-zinc-900">{{ selectedLog.studentName || 'Chưa rõ' }}</strong>
            <span v-if="selectedLog.studentUsername" class="font-mono text-zinc-500">({{ selectedLog.studentUsername }})</span>
            <span>·</span>
            <span>{{ selectedLog.examTitle }}</span>
            <span>·</span>
            <span class="font-semibold" :class="isSoftLog(selectedLog) ? 'text-amber-700' : 'text-rose-700'">{{ selectedLog.cheatingType }}</span>
            <span>·</span>
            <span class="font-mono text-zinc-500">{{ new Date(selectedLog.createdAt).toLocaleString('vi-VN') }}</span>
          </p>
        </div>
      </template>

      <div v-if="selectedLog" class="flex flex-col gap-5 pt-2">
        <!-- Đối chiếu 3 ảnh -->
        <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <!-- 1. Bằng chứng lúc ghi nhận -->
          <div class="bg-zinc-900 rounded-xl p-3 border border-zinc-800 flex flex-col items-center justify-between">
            <div class="w-full h-48 rounded-lg overflow-hidden bg-black flex items-center justify-center relative">
              <img
                v-if="selectedLog.snapshotUrl && !imageErrors[selectedLog.id]"
                :src="resolveMediaUrl(selectedLog.snapshotUrl)"
                @error="handleImageError(selectedLog.id)"
                class="w-full h-full object-contain"
                alt="Bằng chứng sự vụ"
              />
              <div v-else class="text-center text-zinc-400 p-3 text-xs">
                Không có ảnh chụp
              </div>
            </div>
            <div class="w-full text-center mt-2.5">
              <a-tag color="error" class="m-0 font-semibold">
                1. Lúc ghi nhận ({{ selectedLog.evidenceSource === 'screen' ? 'Màn hình' : 'Camera' }})
              </a-tag>
            </div>
          </div>

          <!-- 2. Ảnh điểm danh lúc vào phòng thi -->
          <div class="bg-zinc-50 rounded-xl p-3 border border-zinc-200 flex flex-col items-center justify-between">
            <div class="w-full h-48 rounded-lg overflow-hidden bg-zinc-100 flex items-center justify-center border border-zinc-200">
              <img
                v-if="selectedLog.checkinSnapshotUrl"
                :src="resolveMediaUrl(selectedLog.checkinSnapshotUrl)"
                class="w-full h-full object-contain"
                alt="Ảnh điểm danh vào thi"
              />
              <div v-else class="text-center text-zinc-400 p-3 text-xs">
                Chưa có ảnh điểm danh
              </div>
            </div>
            <div class="w-full text-center mt-2.5">
              <a-tag color="blue" class="m-0 font-semibold">
                2. Quét mặt vào thi
              </a-tag>
            </div>
          </div>

          <!-- 3. Ảnh thẻ hồ sơ đăng ký -->
          <div class="bg-zinc-50 rounded-xl p-3 border border-zinc-200 flex flex-col items-center justify-between">
            <div class="w-full h-48 rounded-lg overflow-hidden bg-zinc-100 flex items-center justify-center border border-zinc-200">
              <img
                v-if="selectedLog.studentAvatar"
                :src="resolveMediaUrl(selectedLog.studentAvatar)"
                class="w-full h-full object-contain"
                alt="Ảnh hồ sơ gốc"
              />
              <div v-else class="text-center text-zinc-400 p-3">
                <a-avatar :size="56" class="bg-zinc-200 text-zinc-700 font-bold mb-1">
                  {{ (selectedLog.studentName || 'T').charAt(0).toUpperCase() }}
                </a-avatar>
                <div class="text-xs">Chưa có ảnh hồ sơ</div>
              </div>
            </div>
            <div class="w-full text-center mt-2.5">
              <a-tag class="m-0 font-semibold">
                3. Ảnh hồ sơ gốc
              </a-tag>
            </div>
          </div>
        </div>

        <!-- Bằng chứng âm thanh (6 giây WAV) -->
        <div v-if="selectedLog.audioUrl" class="bg-blue-50/70 border border-blue-200 rounded-xl p-4 flex flex-col gap-2">
          <span class="text-blue-900 font-bold text-sm">Bằng chứng âm thanh (6 giây)</span>
          <audio
            v-if="!audioErrors[selectedLog.id]"
            :key="selectedLog.audioUrl"
            :src="resolveMediaUrl(selectedLog.audioUrl)"
            controls
            preload="metadata"
            @error="audioErrors[selectedLog.id] = true"
            class="w-full"
          ></audio>
          <a-alert
            v-else
            type="error"
            message="Không thể phát tệp ghi âm cũ này."
            show-icon
          />
        </div>

        <!-- Chân hộp thoại -->
        <div class="pt-3 border-t border-zinc-200 flex flex-wrap items-center justify-between gap-3">
          <a-space wrap :size="8">
            <a-button
              v-if="selectedLog.snapshotUrl && !imageErrors[selectedLog.id]"
              @click="downloadSnapshot(selectedLog)"
            >
              <template #icon><DownloadOutlined /></template>
              Tải ảnh
            </a-button>

            <a-popconfirm
              title="Xóa bản ghi này nếu giám thị xác nhận AI nhận diện nhầm?"
              ok-text="Hủy sự vụ"
              cancel-text="Giữ lại"
              ok-type="danger"
              @confirm="deleteLog(selectedLog.id, true)"
            >
              <a-button danger>
                <template #icon><DeleteOutlined /></template>
                Hủy sự vụ (Báo sai)
              </a-button>
            </a-popconfirm>
          </a-space>

          <a-space wrap :size="8">
            <router-link :to="'/teacher/incident-report/' + selectedLog.examSessionId">
              <a-button>
                <template #icon><FileTextOutlined /></template>
                Lập biên bản A4
              </a-button>
            </router-link>

            <a-button type="primary" @click="selectedLog = null">
              Đóng
            </a-button>
          </a-space>
        </div>
      </div>
    </a-modal>

    <!-- 6. HỘP THOẠI NHẮC NHỞ HÀNG LOẠT -->
    <a-modal
      v-model:open="bulkWarnModalOpen"
      title="Gửi nhắc nhở hàng loạt"
      ok-text="Gửi nhắc nhở"
      cancel-text="Hủy"
      centered
      :confirm-loading="bulkActionLoading"
      :ok-button-props="{ disabled: !bulkWarnMessage.trim() }"
      @ok="submitBulkWarn"
    >
      <div class="space-y-3 pt-1">
        <p class="text-xs text-zinc-600 m-0">
          Nhập nội dung nhắc nhở gửi tới <strong>{{ selectedInProgressCount }}</strong> thí sinh đang làm bài:
        </p>
        <a-textarea
          v-model:value="bulkWarnMessage"
          :rows="3"
          placeholder="Nhập nội dung nhắc nhở..."
        />
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, computed } from 'vue'
import {
  DownloadOutlined,
  SyncOutlined,
  SafetyCertificateOutlined,
  ExclamationCircleOutlined,
  WarningOutlined,
  TeamOutlined,
  EyeOutlined,
  CheckOutlined,
  FileTextOutlined,
  ClockCircleOutlined,
  StopOutlined,
  InfoCircleOutlined,
  DeleteOutlined,
  MessageOutlined
} from '@ant-design/icons-vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import SessionTimelinePlayer from '../components/SessionTimelinePlayer.vue'

const penaltyOptions = [
  { value: 0, label: 'Điểm gốc (0%)' },
  { value: 25, label: 'Trừ 25% điểm' },
  { value: 50, label: 'Trừ 50% điểm' }
]

const viewModeOptions = [
  { label: 'Theo thí sinh', value: 'grouped' },
  { label: 'Dòng thời gian chi tiết', value: 'heatmap' }
]

const toast = useToast()
const logs = ref<any[]>([])
const loading = ref(false)
const searchQuery = ref('')
const activeFilter = ref<'all' | 'hard' | 'soft' | 'highRisk'>('all')
const onlyHardInQueue = ref(false)
const hideReviewed = ref(localStorage.getItem('eduguard_hide_reviewed_logs') === 'true')

const toggleHideReviewed = () => {
  hideReviewed.value = !hideReviewed.value
  localStorage.setItem('eduguard_hide_reviewed_logs', hideReviewed.value ? 'true' : 'false')
}

const timelineRefreshKey = ref(0)
const selectedSessionIds = ref<number[]>([])
const bulkActionLoading = ref(false)
const selectedExamId = ref<string | number>('all')
const viewMode = ref<'grouped' | 'heatmap'>('grouped')
const selectedHeatmapSessionId = ref<number | null>(null)
const selectedLog = ref<any | null>(null)
const imageErrors = ref<Record<number, boolean>>({})
const audioErrors = ref<Record<number, boolean>>({})
const autoRefresh = ref(false)
let refreshTimer: ReturnType<typeof setInterval> | null = null

const bulkWarnModalOpen = ref(false)
const bulkWarnMessage = ref('Cảnh báo: Vui lòng tập trung làm bài nghiêm túc, không chuyển thẻ trình duyệt hoặc trao đổi!')

const switchViewMode = (mode: 'grouped' | 'heatmap') => {
  viewMode.value = mode
  if (mode === 'heatmap') {
    if (!selectedHeatmapSessionId.value && priorityQueueCandidates.value.length > 0) {
      selectedHeatmapSessionId.value = priorityQueueCandidates.value[0].examSessionId
    }
  }
}

const handleViewModeChange = (val: string | number) => {
  switchViewMode(val as 'grouped' | 'heatmap')
}

const openCandidateTimeline = (sessionId: number) => {
  selectedHeatmapSessionId.value = sessionId
  viewMode.value = 'heatmap'
}

// Tải dữ liệu nhật ký vi phạm
const fetchData = async () => {
  loading.value = true
  try {
    const resLogs = await api.get('/CheatingLog')
    logs.value = resLogs.data
    imageErrors.value = {}
  } catch (error) {
    toast.error('Không thể tải dữ liệu nhật ký vi phạm.')
  } finally {
    loading.value = false
  }
}

// Tự động đồng bộ 15 giây
const toggleAutoRefresh = () => {
  autoRefresh.value = !autoRefresh.value
  if (autoRefresh.value) {
    toast.info('Đã bật tự động cập nhật nhật ký mỗi 15 giây.')
    refreshTimer = setInterval(() => {
      fetchData()
    }, 15000)
  } else {
    if (refreshTimer) {
      clearInterval(refreshTimer)
      refreshTimer = null
    }
    toast.info('Đã tắt tự động cập nhật.')
  }
}

// Phân loại hành vi
const isFaceType = (type: string) => {
  const t = (type || '').toLowerCase()
  return t.includes('khuôn mặt') || t.includes('face') || t.includes('mặt') || t.includes('người')
}

const isTabType = (type: string) => {
  const t = (type || '').toLowerCase()
  return t.includes('tab') || t.includes('màn hình') || t.includes('fullscreen') || t.includes('cửa sổ')
}

// Danh sách bài thi duy nhất
const uniqueExams = computed(() => {
  const map = new Map<number, { id: number; title: string; count: number }>()
  logs.value.forEach(l => {
    if (l.examId && l.examTitle) {
      const existing = map.get(l.examId)
      if (existing) {
        existing.count++
      } else {
        map.set(l.examId, { id: l.examId, title: l.examTitle, count: 1 })
      }
    }
  })
  return Array.from(map.values())
})

const examSelectOptions = computed(() => [
  { value: 'all', label: `Tất cả bài thi (${uniqueExams.value.length})` },
  ...uniqueExams.value.map(e => ({ value: e.id, label: e.title }))
])

const filterExamOption = (input: string, option: any) => {
  return (option?.label || '').toLowerCase().includes(input.toLowerCase())
}

const isSoftLog = (log: any) => {
  if (log?.severity === 'Soft') return true
  const t = (log?.cheatingType || '').toLowerCase()
  return t.includes('âm thanh') || t.includes('tiếng') || t.includes('quay đầu') || t.includes('liếc mắt')
}

const shortLogLabel = (type: string) => {
  const t = (type || '').toLowerCase()
  if (t.includes('tab') || t.includes('cửa sổ') || t.includes('blur')) return 'Chuyển thẻ'
  if (t.includes('toàn màn hình')) return 'Thoát toàn màn hình'
  if (t.includes('âm thanh') || t.includes('tiếng')) return 'Âm thanh'
  if (t.includes('liếc mắt')) return 'Liếc mắt'
  if (t.includes('quay đầu')) return 'Quay đầu'
  if (t.includes('nhiều người')) return 'Nhiều người'
  if (t.includes('đổi người') || t.includes('không khớp')) return 'Đổi người'
  if (t.includes('không thấy')) return 'Mất mặt'
  return 'Cảnh báo'
}

// Thống kê số lượng
const faceLogsCount = computed(() => logs.value.filter(l => !isSoftLog(l) && isFaceType(l.cheatingType)).length)
const tabLogsCount = computed(() => logs.value.filter(l => !isSoftLog(l) && isTabType(l.cheatingType)).length)
const softLogsCount = computed(() => logs.value.filter(l => isSoftLog(l)).length)
const hardLogsCount = computed(() => logs.value.filter(l => !isSoftLog(l)).length)

// Gom nhóm nhật ký theo từng ca thi thí sinh & tính chỉ số CRI
const groupedCandidates = computed(() => {
  const map = new Map<number, any>()

  logs.value.forEach(log => {
    const sid = log.examSessionId
    if (!map.has(sid)) {
      map.set(sid, {
        examSessionId: sid,
        studentName: log.studentName || 'Thí sinh ẩn danh',
        studentUsername: log.studentUsername || '',
        studentAvatar: log.studentAvatar || null,
        checkinSnapshotUrl: log.checkinSnapshotUrl || null,
        examId: log.examId,
        examTitle: log.examTitle || 'Chưa xác định',
        examDurationMinutes: log.examDurationMinutes || 45,
        sessionStartTime: log.sessionStartTime || null,
        sessionSubmitTime: log.sessionSubmitTime || null,
        sessionStatus: log.sessionStatus || 'InProgress',
        totalScore: log.totalScore || 0,
        sessionIsReviewed: !!log.sessionIsReviewed,
        sessionPenaltyPercent: log.sessionPenaltyPercent || 0,
        logs: [],
        logsWithPhoto: [],
        typeCounts: {} as Record<string, { count: number; isSoft: boolean }>,
        hasFaceViolation: false,
        faceCount: 0,
        tabCount: 0,
        hardCount: 0,
        softCount: 0,
        audioCount: 0,
        latestLogTime: log.createdAt
      })
    }

    const c = map.get(sid)
    const soft = isSoftLog(log)
    c.logs.push(log)
    if (log.snapshotUrl) {
      c.logsWithPhoto.push(log)
    }
    if (log.audioUrl) {
      c.audioCount++
    }
    if (!c.typeCounts[log.cheatingType]) {
      c.typeCounts[log.cheatingType] = { count: 0, isSoft: soft }
    }
    c.typeCounts[log.cheatingType].count++
    if (soft) {
      c.softCount++
    } else {
      c.hardCount++
      if (isFaceType(log.cheatingType)) {
        c.hasFaceViolation = true
        c.faceCount++
      } else if (isTabType(log.cheatingType)) {
        c.tabCount++
      }
    }
  })

  return Array.from(map.values()).map(c => {
    // Tính chỉ số rủi ro CRI (0-100 điểm)
    const hardOtherCount = Math.max(0, c.hardCount - c.faceCount - c.tabCount)
    let rawScore = (c.faceCount * 25) + (c.tabCount * 15) + (hardOtherCount * 10) + (c.softCount * 5)

    // Kiểm tra cụm vi phạm cứng dồn dập trong 5 phút
    let hasClusteredViolations = false
    const sortedHardLogs = [...c.logs]
      .filter((l: any) => !isSoftLog(l))
      .sort((a: any, b: any) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime())
    for (let i = 0; i < sortedHardLogs.length - 2; i++) {
      const diffMin = (new Date(sortedHardLogs[i + 2].createdAt).getTime() - new Date(sortedHardLogs[i].createdAt).getTime()) / 60000
      if (diffMin <= 5.0) {
        hasClusteredViolations = true
        rawScore += 15
        break
      }
    }
    const cri = Math.min(Math.max(rawScore, 0), 100)
    const isHigh = c.sessionStatus === 'Banned' || cri >= 55

    let criTagColor = 'success'
    let criLevelLabel = 'An toàn'
    if (cri >= 55) {
      criTagColor = 'error'
      criLevelLabel = 'Cao'
    } else if (cri >= 25) {
      criTagColor = 'warning'
      criLevelLabel = 'Trung bình'
    }

    const sessionStatusColor = c.sessionStatus === 'Banned' ? 'error' : c.sessionStatus === 'Submitted' ? 'blue' : 'success'
    const sessionStatusText = c.sessionStatus === 'Banned' ? 'Đã đình chỉ' : c.sessionStatus === 'Submitted' ? 'Đã nộp bài' : 'Đang làm bài'

    const entries = Object.entries(c.typeCounts).map(([type, info]: [string, any]) => ({
      type,
      count: info.count,
      isSoft: info.isSoft
    }))
    const hardItems = entries.filter(e => !e.isSoft)
    const softItems = entries.filter(e => e.isSoft)

    return {
      ...c,
      hardItems,
      softItems,
      isHighRisk: isHigh,
      cri,
      criTagColor,
      criLevelLabel,
      hasClusteredViolations,
      sessionStatusColor,
      sessionStatusText
    }
  })
})

const highRiskCandidatesCount = computed(() => {
  return groupedCandidates.value.filter(c => c.isHighRisk).length
})

const priorityQueueCandidates = computed(() => {
  let list = [...displayedGroupedCandidates.value]
  if (onlyHardInQueue.value) {
    list = list.filter(c => c.hardCount > 0)
  }
  return list.sort((a, b) => {
    const aHasHard = a.hardCount > 0 ? 1 : 0
    const bHasHard = b.hardCount > 0 ? 1 : 0
    if (bHasHard !== aHasHard) return bHasHard - aHasHard
    if (b.cri !== a.cri) return b.cri - a.cri
    return new Date(b.latestLogTime).getTime() - new Date(a.latestLogTime).getTime()
  })
})

const displayedGroupedCandidates = computed(() => {
  let list = groupedCandidates.value

  if (selectedExamId.value !== 'all') {
    list = list.filter(c => c.examId == selectedExamId.value)
  }

  if (activeFilter.value === 'hard') {
    list = list.filter(c => c.hardCount > 0)
  } else if (activeFilter.value === 'highRisk') {
    list = list.filter(c => c.isHighRisk)
  } else if (activeFilter.value === 'soft') {
    list = list.filter(c => c.softCount > 0)
  }

  if (hideReviewed.value) {
    list = list.filter(c => !c.sessionIsReviewed)
  }

  if (searchQuery.value.trim()) {
    const q = searchQuery.value.toLowerCase().trim()
    list = list.filter(c =>
      c.studentName.toLowerCase().includes(q) ||
      c.studentUsername.toLowerCase().includes(q) ||
      c.examTitle.toLowerCase().includes(q) ||
      c.examSessionId.toString().includes(q)
    )
  }

  return list
})

const filteredLogs = computed(() => {
  let list = logs.value

  if (selectedExamId.value !== 'all') {
    list = list.filter(l => l.examId == selectedExamId.value)
  }

  if (activeFilter.value === 'hard') {
    list = list.filter(l => !isSoftLog(l))
  } else if (activeFilter.value === 'highRisk') {
    const highRiskSessionIds = new Set(groupedCandidates.value.filter(c => c.isHighRisk).map(c => c.examSessionId))
    list = list.filter(l => highRiskSessionIds.has(l.examSessionId))
  } else if (activeFilter.value === 'soft') {
    list = list.filter(l => isSoftLog(l))
  }

  if (searchQuery.value.trim()) {
    const q = searchQuery.value.toLowerCase().trim()
    list = list.filter(log =>
      (log.studentName && log.studentName.toLowerCase().includes(q)) ||
      (log.studentUsername && log.studentUsername.toLowerCase().includes(q)) ||
      (log.examTitle && log.examTitle.toLowerCase().includes(q)) ||
      (log.cheatingType && log.cheatingType.toLowerCase().includes(q)) ||
      log.examSessionId.toString().includes(q)
    )
  }

  return list
})

// Hộp thoại & tải ảnh
const handleImageError = (id: number) => {
  imageErrors.value[id] = true
}

const openModal = (log: any) => {
  selectedLog.value = log
}

const downloadSnapshot = (log: any) => {
  if (!log.snapshotUrl) return
  const link = document.createElement('a')
  link.href = resolveMediaUrl(log.snapshotUrl)
  link.download = `BangChung_${log.studentName || 'ThiSinh'}_${log.id}.jpg`
  link.target = '_blank'
  link.click()
}

// Hủy sự vụ báo sai
const deleteLog = async (id: number, skipConfirm = false) => {
  if (!skipConfirm && !confirm('Giám thị có chắc chắn muốn hủy / xóa sự vụ này không? (Sử dụng khi xác nhận AI nhận diện nhầm)')) {
    return
  }

  try {
    await api.delete(`/CheatingLog/${id}`)
    toast.success('Đã xóa bản ghi sự vụ thành công.')
    if (selectedLog.value && selectedLog.value.id === id) {
      selectedLog.value = null
    }
    timelineRefreshKey.value++
    await fetchData()
  } catch (error) {
    toast.error('Không thể xóa bản ghi vi phạm.')
  }
}

const isAllDisplayedSelected = computed(() => {
  if (displayedGroupedCandidates.value.length === 0) return false
  return displayedGroupedCandidates.value.every(c => selectedSessionIds.value.includes(c.examSessionId))
})

const selectedInProgressCount = computed(() => {
  return displayedGroupedCandidates.value.filter(
    c => selectedSessionIds.value.includes(c.examSessionId) && c.sessionStatus === 'InProgress'
  ).length
})

const toggleSelectSession = (sessionId: number) => {
  const idx = selectedSessionIds.value.indexOf(sessionId)
  if (idx >= 0) {
    selectedSessionIds.value.splice(idx, 1)
  } else {
    selectedSessionIds.value.push(sessionId)
  }
}

const toggleSelectAllDisplayed = () => {
  if (isAllDisplayedSelected.value) {
    selectedSessionIds.value = []
  } else {
    selectedSessionIds.value = displayedGroupedCandidates.value.map(c => c.examSessionId)
  }
}

const toggleReviewStatus = async (sessionId: number) => {
  try {
    const res = await api.post(`/ExamSession/${sessionId}/toggle-review`)
    toast.success(res.data?.message || 'Đã cập nhật trạng thái rà soát.')
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể cập nhật trạng thái rà soát.')
  }
}

const applyPenalty = async (sessionId: number, penaltyPercent: number) => {
  const confirmMsg = penaltyPercent > 0
    ? `Xác nhận trừ ${penaltyPercent}% tổng số điểm của ca thi #${sessionId}?`
    : `Khôi phục điểm gốc (0% phạt) cho ca thi #${sessionId}?`
  if (!confirm(confirmMsg)) {
    await fetchData()
    return
  }

  try {
    const res = await api.post(`/ExamSession/${sessionId}/apply-penalty`, { penaltyPercent })
    toast.success(res.data?.message || 'Đã cập nhật mức xử lý điểm.')
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể áp dụng trừ điểm.')
    await fetchData()
  }
}

const bulkDismissLogs = async (onlySoft: boolean) => {
  if (selectedSessionIds.value.length === 0) return
  bulkActionLoading.value = true
  try {
    const res = await api.post('/CheatingLog/bulk-dismiss', {
      sessionIds: selectedSessionIds.value,
      onlySoft
    })
    toast.success(res.data?.message || 'Đã xử lý hàng loạt thành công.')
    selectedSessionIds.value = []
    timelineRefreshKey.value++
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể xử lý hàng loạt.')
  } finally {
    bulkActionLoading.value = false
  }
}

const openBulkWarnModal = () => {
  if (selectedInProgressCount.value === 0) return
  bulkWarnMessage.value = 'Cảnh báo: Vui lòng tập trung làm bài nghiêm túc, không chuyển thẻ trình duyệt hoặc trao đổi!'
  bulkWarnModalOpen.value = true
}

const submitBulkWarn = async () => {
  if (selectedInProgressCount.value === 0 || !bulkWarnMessage.value.trim()) return
  bulkActionLoading.value = true
  try {
    const res = await api.post('/ExamSession/bulk-warn', {
      sessionIds: selectedSessionIds.value,
      message: bulkWarnMessage.value.trim()
    })
    toast.success(res.data?.message || 'Đã gửi nhắc nhở hàng loạt.')
    bulkWarnModalOpen.value = false
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể gửi nhắc nhở hàng loạt.')
  } finally {
    bulkActionLoading.value = false
  }
}

const bulkDisqualifySelected = async () => {
  if (selectedInProgressCount.value === 0) return
  bulkActionLoading.value = true
  try {
    const res = await api.post('/ExamSession/bulk-disqualify', {
      sessionIds: selectedSessionIds.value
    })
    toast.success(res.data?.message || 'Đã đình chỉ hàng loạt.')
    selectedSessionIds.value = []
    await fetchData()
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể đình chỉ hàng loạt.')
  } finally {
    bulkActionLoading.value = false
  }
}

const confirmDisqualify = async (candidate: any) => {
  try {
    await api.post(`/ExamSession/${candidate.examSessionId}/disqualify`)
    toast.success(`Đã đình chỉ bài thi của thí sinh ${candidate.studentName}.`)
    await fetchData()
  } catch (error) {
    toast.error('Không thể đình chỉ ca thi.')
  }
}

// Xuất tệp CSV
const exportCSV = () => {
  if (filteredLogs.value.length === 0) {
    return toast.warning('Không có dữ liệu để xuất!')
  }

  const headers = ['ID', 'Ca Thi', 'MSSV', 'Thi Sinh', 'Bai Thi', 'Loai Vi Pham', 'Muc Do', 'Thoi Gian']
  const rows = filteredLogs.value.map(log => [
    log.id,
    log.examSessionId,
    `"${log.studentUsername || ''}"`,
    `"${log.studentName || 'Chưa có'}"`,
    `"${log.examTitle || 'Chưa có'}"`,
    `"${log.cheatingType}"`,
    isFaceType(log.cheatingType) ? '"Nghiem trong (Khuon mat AI)"' : '"Canh bao (Man hinh/The)"',
    `"${new Date(log.createdAt).toLocaleString('vi-VN')}"`
  ])

  const csvContent = 'data:text/csv;charset=utf-8,\uFEFF'
    + headers.join(',') + '\n'
    + rows.map(e => e.join(',')).join('\n')

  const encodedUri = encodeURI(csvContent)
  const link = document.createElement('a')
  link.setAttribute('href', encodedUri)
  link.setAttribute('download', `BaoCao_ViPham_EduGuard_${new Date().toISOString().slice(0, 10)}.csv`)
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  toast.success('Đã xuất báo cáo vi phạm khảo thí thành công!')
}

onMounted(() => {
  fetchData()
})

onUnmounted(() => {
  if (refreshTimer) {
    clearInterval(refreshTimer)
    refreshTimer = null
  }
})
</script>
