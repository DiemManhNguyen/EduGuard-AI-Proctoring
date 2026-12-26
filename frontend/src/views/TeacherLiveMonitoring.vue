<template>
  <div class="flex flex-col gap-5 max-w-7xl mx-auto pb-8">
    <!-- Đầu trang & Điều hướng trực tiếp -->
    <a-card :bordered="true" :body-style="{ padding: '20px 24px' }" class="rounded-xl shadow-xs">
      <div class="flex flex-col lg:flex-row lg:items-center justify-between gap-4">
        <div class="min-w-0">
          <div class="flex items-center gap-2.5 mb-2.5 flex-wrap">
            <router-link to="/teacher" class="text-xs font-semibold text-zinc-500 hover:text-blue-600 transition-colors inline-flex items-center gap-1">
              <ArrowLeftOutlined />
              <span>Bảng điều khiển</span>
            </router-link>
            <span class="text-zinc-300">•</span>
            <a-tag color="error" class="!m-0 font-semibold inline-flex items-center gap-1.5">
              <a-badge status="processing" color="#ff4d4f" />
              <span>Phòng giám sát trực tiếp</span>
            </a-tag>
          </div>

          <div class="flex flex-wrap items-center gap-2.5">
            <h1 class="text-xl sm:text-2xl font-bold text-[#0f172a] tracking-tight m-0 leading-tight">
              {{ examData?.title || 'Đang tải thông tin phòng thi...' }}
            </h1>
            <a-tag v-if="examData?.accessCode" color="blue" class="!m-0 font-mono font-semibold text-xs inline-flex items-center">
              Mã phòng: {{ examData.accessCode }}
            </a-tag>
          </div>

          <p class="text-xs sm:text-sm text-[#6b7280] mt-2 mb-0">
            Thời lượng: {{ examData?.durationMinutes || 0 }} phút · {{ examData?.totalQuestions || 0 }} câu hỏi · Tự động cập nhật dữ liệu mỗi 4 giây.
          </p>
        </div>

        <a-space wrap :size="8" class="shrink-0">
          <a-button
            :type="autoRefresh ? 'default' : 'dashed'"
            @click="toggleAutoRefresh"
          >
            <template #icon>
              <a-badge :status="autoRefresh ? 'processing' : 'default'" />
            </template>
            {{ autoRefresh ? 'Tự động làm mới: Bật' : 'Tự động làm mới: Tắt' }}
          </a-button>

          <a-button :loading="loading" @click="fetchLiveStatus">
            <template #icon><SyncOutlined /></template>
            Làm mới
          </a-button>

          <router-link :to="'/teacher/exam/' + examId + '/leaderboard'">
            <a-button type="primary">
              <template #icon><BarChartOutlined /></template>
              Bảng điểm
            </a-button>
          </router-link>
        </a-space>
      </div>
    </a-card>

    <!-- Dải thẻ KPI thống kê -->
    <a-row :gutter="[16, 16]">
      <a-col :xs="12" :sm="8" :lg="4" class="lg:flex-1">
        <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
          <a-statistic
            title="Ghi danh"
            :value="stats.totalEnrolled"
            suffix="thí sinh"
            :value-style="{ fontWeight: 700, fontSize: '22px' }"
          />
        </a-card>
      </a-col>

      <a-col :xs="12" :sm="8" :lg="5" class="lg:flex-1">
        <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full border-emerald-200 bg-emerald-50/20">
          <a-statistic
            :value="stats.inProgressCount"
            :value-style="{ color: '#059669', fontWeight: 700, fontSize: '22px' }"
          >
            <template #title>
              <span class="inline-flex items-center gap-1.5 text-emerald-700 font-semibold">
                <a-badge status="processing" color="#10b981" />
                Đang làm bài
              </span>
            </template>
          </a-statistic>
        </a-card>
      </a-col>

      <a-col :xs="12" :sm="8" :lg="5" class="lg:flex-1">
        <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full border-rose-200 bg-rose-50/20">
          <a-statistic
            :value="stats.violatingStudentsCount"
            :suffix="`(${stats.totalViolations} lỗi)`"
            :value-style="{ color: '#e11d48', fontWeight: 700, fontSize: '22px' }"
          >
            <template #title>
              <span class="inline-flex items-center gap-1 text-rose-700 font-semibold">
                <WarningOutlined />
                Có cảnh báo AI
              </span>
            </template>
          </a-statistic>
        </a-card>
      </a-col>

      <a-col :xs="12" :sm="12" :lg="5" class="lg:flex-1">
        <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full border-blue-200 bg-blue-50/20">
          <a-statistic
            title="Đã nộp bài"
            :value="stats.submittedCount"
            :value-style="{ color: '#1677ff', fontWeight: 700, fontSize: '22px' }"
          />
        </a-card>
      </a-col>

      <a-col :xs="24" :sm="12" :lg="5" class="lg:flex-1">
        <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
          <a-statistic
            title="Bị đình chỉ"
            :value="stats.bannedCount"
            :value-style="{ color: '#3f3f46', fontWeight: 700, fontSize: '22px' }"
          />
        </a-card>
      </a-col>
    </a-row>

    <!-- Thanh bộ lọc & Tìm kiếm -->
    <a-card :bordered="true" :body-style="{ padding: '14px 18px' }" class="rounded-xl shadow-xs">
      <div class="flex flex-col xl:flex-row xl:items-center justify-between gap-3">
        <div class="overflow-x-auto pb-0.5">
          <a-segmented
            v-model:value="filterStatus"
            :options="statusFilterOptions"
          />
        </div>

        <div class="flex flex-wrap sm:flex-nowrap items-center gap-2.5 shrink-0">
          <a-segmented
            v-model:value="viewMode"
            :options="viewModeOptions"
            class="shrink-0"
          />

          <a-input-search
            v-model:value="searchQuery"
            placeholder="Tìm theo tên hoặc MSSV..."
            allow-clear
            style="width: 230px"
          />
        </div>
      </div>
    </a-card>

    <!-- Chế độ Tường Camera (Lưới hình ảnh trực tiếp cho thí sinh đang thi) -->
    <div v-if="viewMode === 'wall'">
      <a-card v-if="cameraWallStudents.length === 0" :bordered="true" class="rounded-xl">
        <a-empty description="Chưa có thí sinh nào đang làm bài">
          <p class="text-xs text-zinc-500 mt-1">
            Tường camera tự động hiển thị khung hình camera và màn hình của các thí sinh ở trạng thái Đang thi.
          </p>
        </a-empty>
      </a-card>

      <a-row v-else :gutter="[16, 16]">
        <a-col
          v-for="s in cameraWallStudents"
          :key="'wall-' + s.userId"
          :xs="24"
          :md="12"
          :xl="8"
        >
          <a-card
            size="small"
            :bordered="true"
            class="rounded-xl shadow-xs h-full"
            :class="(s.hardViolationsCount ?? s.violationsCount) > 0 ? 'border-rose-400' : ''"
          >
            <div class="space-y-3">
              <div class="flex items-center justify-between gap-2">
                <div class="min-w-0">
                  <h3 class="font-bold text-zinc-900 text-sm truncate m-0">{{ s.fullName }}</h3>
                  <p class="text-[11px] font-mono text-zinc-500 truncate m-0">
                    {{ s.username || 'MSSV' }} · {{ s.answeredCount }}/{{ s.totalQuestions }} câu
                  </p>
                </div>
                <a-space :size="4" class="shrink-0">
                  <a-tooltip v-if="(s.softWarningsCount ?? 0) > 0" title="Cảnh báo mềm (hành vi)">
                    <a-tag color="warning" class="m-0 text-[11px] font-semibold">
                      Lưu ý: {{ s.softWarningsCount }}
                    </a-tag>
                  </a-tooltip>
                  <a-tag
                    :color="(s.hardViolationsCount ?? s.violationsCount) > 0 ? 'error' : 'success'"
                    class="m-0 text-[11px] font-semibold"
                  >
                    Vi phạm: {{ s.hardViolationsCount ?? s.violationsCount }}
                  </a-tag>
                </a-space>
              </div>

              <div class="grid grid-cols-2 gap-2">
                <div
                  v-if="s.liveWebcamUrl"
                  @click="openLightbox(s.liveWebcamUrl)"
                  class="aspect-video rounded-lg overflow-hidden bg-zinc-900 border border-emerald-300 relative cursor-pointer"
                >
                  <img :src="resolveMediaUrl(s.liveWebcamUrl)" class="w-full h-full object-cover" alt="Camera trực tiếp" />
                  <span class="absolute bottom-0 inset-x-0 bg-black/70 text-white text-[10px] text-center font-semibold py-0.5">Camera</span>
                </div>
                <div v-else class="aspect-video rounded-lg border border-dashed border-zinc-300 bg-zinc-50 flex items-center justify-center text-[11px] text-zinc-400">
                  Chờ camera…
                </div>

                <div
                  v-if="s.liveScreenUrl"
                  @click="openLightbox(s.liveScreenUrl)"
                  class="aspect-video rounded-lg overflow-hidden bg-zinc-900 border border-blue-300 relative cursor-pointer"
                >
                  <img :src="resolveMediaUrl(s.liveScreenUrl)" class="w-full h-full object-cover" alt="Màn hình trực tiếp" />
                  <span class="absolute bottom-0 inset-x-0 bg-blue-900/80 text-white text-[10px] text-center font-semibold py-0.5">Màn hình</span>
                </div>
                <div v-else class="aspect-video rounded-lg border border-dashed border-zinc-300 bg-zinc-50 flex items-center justify-center text-[11px] text-zinc-400">
                  Chưa chia sẻ
                </div>
              </div>

              <div class="flex items-center justify-between gap-2 pt-2 border-t border-zinc-100 flex-wrap">
                <span class="text-[11px] font-mono text-zinc-400">
                  {{ s.lastLiveSnapshotAt ? `Cập nhật ${formatTime(s.lastLiveSnapshotAt)}` : 'Đang đồng bộ…' }}
                </span>
                <a-space :size="4" wrap>
                  <a-button
                    v-if="s.violationsCount > 0"
                    size="small"
                    @click="openDetailsModal(s)"
                  >
                    Nhật ký ({{ s.violationsCount }})
                  </a-button>
                  <a-button
                    v-if="s.sessionId"
                    size="small"
                    @click="openWarnModal(s)"
                  >
                    Nhắc nhở
                  </a-button>
                  <a-tooltip v-if="s.sessionId && s.status === 'InProgress'" title="Gia hạn thêm thời gian làm bài">
                    <a-button size="small" @click="openExtendModal(s)">
                      +Giờ<span v-if="s.extraMinutes > 0"> (+{{ s.extraMinutes }}p)</span>
                    </a-button>
                  </a-tooltip>
                  <a-popconfirm
                    v-if="s.sessionId"
                    placement="topRight"
                    :title="`Xác nhận đình chỉ phiên thi của ${s.fullName}?`"
                    ok-text="Đình chỉ ngay"
                    cancel-text="Hủy"
                    :ok-button-props="{ danger: true, type: 'primary' }"
                    @confirm="disqualify(s)"
                  >
                    <a-button danger size="small">Đình chỉ</a-button>
                  </a-popconfirm>
                </a-space>
              </div>
            </div>
          </a-card>
        </a-col>
      </a-row>
    </div>

    <!-- Chế độ Lưới Chi Tiết Thí Sinh -->
    <a-card v-else-if="filteredStudents.length === 0" :bordered="true" class="rounded-xl">
      <a-empty description="Không tìm thấy thí sinh nào">
        <p class="text-xs text-zinc-500 mt-1">
          Chưa có thí sinh nào tham gia hoặc không khớp với bộ lọc hiện tại.
        </p>
      </a-empty>
    </a-card>

    <a-row v-else :gutter="[16, 16]">
      <a-col
        v-for="s in filteredStudents"
        :key="s.userId"
        :xs="24"
        :md="12"
        :xl="8"
      >
        <a-card
          :bordered="true"
          :body-style="{ padding: '18px', display: 'flex', flexDirection: 'column', justifyContent: 'space-between', height: '100%' }"
          class="rounded-xl shadow-xs hover:shadow-md transition-shadow h-full"
          :class="getCardBorderClass(s)"
        >
          <div>
            <!-- Đầu thẻ: Đối chiếu 2 ảnh chân dung & Trạng thái -->
            <div class="flex items-start justify-between gap-2.5 mb-3">
              <div class="flex items-start gap-2.5 min-w-0">
                <!-- Khung 2 ảnh: Ảnh thẻ hồ sơ và Ảnh quét mặt vào thi -->
                <div class="flex items-center gap-1 shrink-0 p-1 bg-zinc-50 rounded-lg border border-zinc-200">
                  <a-tooltip title="Ảnh thẻ sinh viên gốc (Dữ liệu trường) - Nhấn để phóng to">
                    <div
                      v-if="s.avatarUrl"
                      @click="openLightbox(s.avatarUrl)"
                      class="w-9 h-11 rounded overflow-hidden border border-blue-300 shrink-0 cursor-pointer relative bg-zinc-100"
                    >
                      <img :src="resolveMediaUrl(s.avatarUrl)" class="w-full h-full object-cover" alt="Ảnh hồ sơ" />
                      <span class="absolute bottom-0 inset-x-0 bg-blue-900/85 text-[8px] text-white text-center font-bold">Hồ sơ</span>
                    </div>
                    <div
                      v-else
                      class="w-9 h-11 rounded border border-dashed border-zinc-300 flex items-center justify-center text-[8px] font-bold text-zinc-400 bg-white text-center leading-tight"
                    >
                      Chưa có
                    </div>
                  </a-tooltip>

                  <span class="text-zinc-400 text-[9px] font-bold">↔</span>

                  <a-tooltip title="Ảnh quét mặt điểm danh đầu vào - Nhấn để phóng to">
                    <div
                      v-if="s.checkinSnapshotUrl"
                      @click="openLightbox(s.checkinSnapshotUrl)"
                      class="w-9 h-11 rounded overflow-hidden border border-emerald-400 shrink-0 cursor-pointer relative bg-zinc-100"
                    >
                      <img :src="resolveMediaUrl(s.checkinSnapshotUrl)" class="w-full h-full object-cover" alt="Ảnh vào thi" />
                      <span class="absolute bottom-0 inset-x-0 bg-emerald-800/80 text-[8px] text-white text-center font-bold">Vào thi</span>
                    </div>
                    <div
                      v-else
                      class="w-9 h-11 rounded border border-dashed border-zinc-300 flex items-center justify-center text-[8px] font-bold text-zinc-400 bg-white text-center"
                    >
                      Chưa
                    </div>
                  </a-tooltip>
                </div>

                <div class="min-w-0">
                  <h3 class="font-bold text-zinc-900 text-sm leading-snug truncate m-0">{{ s.fullName }}</h3>
                  <p class="text-zinc-500 text-xs font-mono m-0 mt-0.5">{{ s.username || 'MSSV' }}</p>
                  <div class="flex flex-wrap items-center gap-1 mt-1">
                    <a-tag v-if="s.checkinSnapshotUrl" color="success" class="m-0 text-[10px] leading-4 px-1.5">
                      Đã điểm danh
                    </a-tag>
                    <a-tooltip v-if="s.avatarUrl && s.checkinSnapshotUrl" title="Có đầy đủ ảnh thẻ và ảnh điểm danh để đối chiếu">
                      <a-tag color="blue" class="m-0 text-[10px] leading-4 px-1.5">
                        Đủ ảnh đối chiếu
                      </a-tag>
                    </a-tooltip>
                  </div>
                </div>
              </div>

              <!-- Nhãn trạng thái -->
              <a-tag v-if="s.status === 'InProgress'" color="success" class="m-0 shrink-0 font-semibold inline-flex items-center gap-1">
                <a-badge status="processing" color="#10b981" />
                <span>Đang thi</span>
              </a-tag>
              <a-tag v-else-if="s.status === 'Submitted'" color="blue" class="m-0 shrink-0 font-semibold">
                Đã nộp ({{ s.totalScore }}đ)
              </a-tag>
              <a-tag v-else-if="s.status === 'Banned'" color="error" class="m-0 shrink-0 font-semibold">
                Đình chỉ thi
              </a-tag>
              <a-tag v-else class="m-0 shrink-0">
                Chưa vào thi
              </a-tag>
            </div>

            <!-- Thanh tiến độ làm bài -->
            <div class="mb-3.5">
              <div class="flex items-center justify-between text-xs text-zinc-600 mb-1">
                <span>Tiến độ làm bài</span>
                <span class="font-bold text-zinc-900 font-mono">{{ s.answeredCount }}/{{ s.totalQuestions }} câu</span>
              </div>
              <a-progress
                :percent="Math.min(100, Math.round((s.answeredCount / (s.totalQuestions || 1)) * 100))"
                :show-info="false"
                size="small"
                :stroke-color="s.status === 'Submitted' ? '#1677ff' : '#10b981'"
              />
            </div>

            <!-- Khung hình Camera & Màn hình trực tiếp (15 giây) -->
            <div v-if="s.status === 'InProgress'" class="mb-3.5 p-2.5 rounded-lg border border-emerald-200 bg-emerald-50/30">
              <div class="flex items-center justify-between mb-2">
                <span class="text-[11px] font-semibold text-emerald-800 inline-flex items-center gap-1.5">
                  <a-badge status="processing" color="#10b981" />
                  Khung hình trực tiếp (15 giây)
                </span>
                <span v-if="s.lastLiveSnapshotAt" class="text-[10px] font-mono text-emerald-700">
                  {{ formatTime(s.lastLiveSnapshotAt) }}
                </span>
              </div>

              <div class="grid grid-cols-2 gap-2">
                <a-tooltip v-if="s.liveWebcamUrl" title="Camera thí sinh trực tiếp - Nhấn phóng to">
                  <div
                    @click="openLightbox(s.liveWebcamUrl)"
                    class="aspect-video rounded-md overflow-hidden bg-zinc-900 border border-emerald-300 relative cursor-pointer"
                  >
                    <img :src="resolveMediaUrl(s.liveWebcamUrl)" class="w-full h-full object-cover" alt="Camera trực tiếp" />
                    <span class="absolute bottom-0 inset-x-0 bg-black/70 text-white text-[9px] text-center font-semibold py-0.5">
                      Camera
                    </span>
                  </div>
                </a-tooltip>
                <div
                  v-else
                  class="aspect-video rounded-md border border-dashed border-zinc-300 bg-white flex items-center justify-center text-[10px] text-zinc-400 text-center px-1"
                >
                  Đang chờ camera…
                </div>

                <a-tooltip v-if="s.liveScreenUrl" title="Màn hình bài làm đang chia sẻ - Nhấn phóng to">
                  <div
                    @click="openLightbox(s.liveScreenUrl)"
                    class="aspect-video rounded-md overflow-hidden bg-zinc-900 border border-blue-300 relative cursor-pointer"
                  >
                    <img :src="resolveMediaUrl(s.liveScreenUrl)" class="w-full h-full object-cover" alt="Màn hình trực tiếp" />
                    <span class="absolute bottom-0 inset-x-0 bg-blue-900/80 text-white text-[9px] text-center font-semibold py-0.5">
                      Màn hình
                    </span>
                  </div>
                </a-tooltip>
                <div
                  v-else
                  class="aspect-video rounded-md border border-dashed border-zinc-300 bg-white flex items-center justify-center text-[10px] text-zinc-400 text-center px-1"
                >
                  Chưa chia sẻ màn hình
                </div>
              </div>
            </div>

            <!-- Hộp cảnh báo giám sát AI -->
            <div class="mb-3.5 p-3 rounded-lg border text-xs" :class="s.violationsCount > 0 ? 'bg-rose-50/50 border-rose-200' : 'bg-zinc-50 border-zinc-200/80'">
              <div class="flex items-center justify-between gap-2">
                <span class="font-semibold inline-flex items-center gap-1.5 flex-wrap" :class="s.violationsCount > 0 ? 'text-rose-700' : 'text-zinc-700'">
                  <WarningOutlined v-if="s.violationsCount > 0" class="text-rose-600" />
                  <CheckCircleOutlined v-else class="text-emerald-600" />
                  <span>{{ s.violationsCount > 0 ? `${s.hardViolationsCount ?? s.violationsCount} vi phạm cứng` : 'Tình trạng bình thường' }}</span>
                  <a-tag v-if="(s.softWarningsCount ?? 0) > 0" color="warning" class="m-0 text-[10px] leading-4 px-1.5">
                    +{{ s.softWarningsCount }} lưu ý
                  </a-tag>
                </span>

                <a-button
                  v-if="s.violationsCount > 0"
                  type="link"
                  danger
                  size="small"
                  class="p-0 h-auto text-xs font-semibold"
                  @click="openDetailsModal(s)"
                >
                  Chi tiết ảnh
                </a-button>
              </div>

              <!-- Xem nhanh bằng chứng vi phạm gần nhất -->
              <div v-if="s.latestLog" class="flex items-center gap-2.5 mt-2 pt-2 border-t border-rose-200/60">
                <a-tooltip v-if="s.latestLog.snapshotUrl" title="Nhấn để phóng to ảnh chụp vi phạm">
                  <div
                    @click="openLightbox(s.latestLog.snapshotUrl)"
                    class="w-12 h-9 rounded bg-zinc-200 overflow-hidden border border-rose-300 shrink-0 cursor-pointer relative"
                  >
                    <img :src="resolveMediaUrl(s.latestLog.snapshotUrl)" class="w-full h-full object-cover" alt="Ảnh vi phạm gần nhất" />
                    <span v-if="s.latestLog.evidenceSource" class="absolute bottom-0 inset-x-0 bg-black/75 text-white text-[7px] text-center font-bold">
                      {{ s.latestLog.evidenceSource === 'screen' ? 'Màn hình' : 'Camera' }}
                    </span>
                  </div>
                </a-tooltip>
                <div class="flex-1 min-w-0">
                  <div class="flex items-center gap-1.5 flex-wrap">
                    <p class="font-bold text-rose-900 truncate text-[11px] m-0">{{ s.latestLog.cheatingType }}</p>
                    <a-tag v-if="s.latestLog.audioUrl" color="blue" class="m-0 text-[9px] leading-4 px-1">
                      Âm thanh
                    </a-tag>
                  </div>
                  <p class="text-rose-600 text-[10px] font-mono m-0">{{ formatTime(s.latestLog.createdAt) }}</p>
                </div>
              </div>
            </div>
          </div>

          <!-- Các nút thao tác của giám thị -->
          <div class="pt-2.5 border-t border-zinc-100">
            <a-space wrap :size="6" class="w-full">
              <a-tooltip v-if="s.sessionId && s.status === 'InProgress'" title="Gửi thông điệp nhắc nhở trực tiếp tới thí sinh này">
                <a-button size="small" @click="openWarnModal(s)">
                  <template #icon><MessageOutlined /></template>
                  Nhắc nhở
                </a-button>
              </a-tooltip>

              <a-tooltip v-if="s.sessionId && s.status === 'InProgress'" title="Cộng thêm phút làm bài khi thí sinh gặp sự cố mạng hoặc thiết bị">
                <a-button size="small" @click="openExtendModal(s)">
                  <template #icon><ClockCircleOutlined /></template>
                  {{ s.extraMinutes > 0 ? `+${s.extraMinutes}p` : 'Cộng giờ' }}
                </a-button>
              </a-tooltip>

              <a-tooltip v-if="s.sessionId && s.violationsCount > 0" title="In biên bản sự vụ vi phạm thi cử chuẩn Bộ GD&ĐT">
                <router-link :to="'/teacher/incident-report/' + s.sessionId">
                  <a-button size="small">
                    <template #icon><FileTextOutlined /></template>
                    Biên bản
                  </a-button>
                </router-link>
              </a-tooltip>

              <a-popconfirm
                v-if="s.sessionId && s.status === 'InProgress'"
                placement="topLeft"
                :title="`Xác nhận đình chỉ thi thí sinh ${s.fullName}? Thí sinh sẽ bị dừng làm bài ngay lập tức.`"
                ok-text="Đình chỉ ngay"
                cancel-text="Hủy"
                :ok-button-props="{ danger: true, type: 'primary' }"
                @confirm="disqualify(s)"
              >
                <a-button danger size="small">
                  <template #icon><StopOutlined /></template>
                  Đình chỉ
                </a-button>
              </a-popconfirm>

              <a-popconfirm
                v-if="s.sessionId && (s.status === 'Banned' || s.status === 'Submitted')"
                placement="topLeft"
                :title="`Đặt lại phiên thi của ${s.fullName} sẽ xóa toàn bộ bài làm, điểm số và nhật ký vi phạm cũ. Tiếp tục?`"
                ok-text="Cho phép thi lại"
                cancel-text="Hủy"
                @confirm="resetStudentSession(s)"
              >
                <a-button
                  size="small"
                  :loading="resettingUserId === s.userId"
                >
                  <template #icon><RedoOutlined /></template>
                  Cho phép thi lại
                </a-button>
              </a-popconfirm>
            </a-space>
          </div>
        </a-card>
      </a-col>
    </a-row>

    <!-- Hộp thoại 1: Gửi tin nhắn nhắc nhở thí sinh -->
    <a-modal
      :open="Boolean(selectedStudentForWarn)"
      title="Gửi nhắc nhở giám thị"
      ok-text="Gửi cảnh báo ngay"
      cancel-text="Hủy"
      centered
      :confirm-loading="isSubmittingWarn"
      :ok-button-props="{ disabled: !customWarningMessage.trim() }"
      @ok="submitWarn"
      @cancel="selectedStudentForWarn = null"
    >
      <div v-if="selectedStudentForWarn" class="space-y-3.5 pt-1">
        <p class="text-xs text-zinc-600 m-0">
          Thông điệp sẽ xuất hiện tức thì trên màn hình làm bài của thí sinh
          <strong class="text-zinc-900">{{ selectedStudentForWarn.fullName }}</strong>:
        </p>

        <div class="space-y-1.5">
          <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider m-0">Mẫu cảnh báo nhanh:</p>
          <div class="flex flex-wrap gap-1.5">
            <a-tag
              v-for="template in warningTemplates"
              :key="template"
              class="cursor-pointer whitespace-normal py-1 text-xs"
              :color="customWarningMessage === template ? 'blue' : 'default'"
              @click="customWarningMessage = template"
            >
              {{ template }}
            </a-tag>
          </div>
        </div>

        <a-textarea
          v-model:value="customWarningMessage"
          :rows="3"
          placeholder="Nhập nội dung nhắc nhở thí sinh..."
        />
      </div>
    </a-modal>

    <!-- Hộp thoại 2: Gia hạn thêm thời gian làm bài -->
    <a-modal
      :open="Boolean(selectedStudentForExtend)"
      title="Gia hạn thời gian làm bài"
      :ok-text="`Cộng +${extendMinutes || 0} phút`"
      cancel-text="Hủy"
      centered
      :confirm-loading="isSubmittingExtend"
      :ok-button-props="{ disabled: !extendMinutes || extendMinutes < 1 || extendMinutes > 120 }"
      @ok="submitExtendTime"
      @cancel="selectedStudentForExtend = null"
    >
      <div v-if="selectedStudentForExtend" class="space-y-4 pt-1">
        <p class="text-xs text-zinc-600 m-0">
          Cộng thêm thời gian cho thí sinh
          <strong class="text-zinc-900">{{ selectedStudentForExtend.fullName }}</strong>
          <span v-if="selectedStudentForExtend.extraMinutes > 0" class="text-emerald-700 font-semibold">
            (đã gia hạn +{{ selectedStudentForExtend.extraMinutes }} phút)
          </span>:
        </p>

        <div class="space-y-1.5">
          <p class="text-[11px] font-bold text-zinc-500 uppercase tracking-wider m-0">Chọn nhanh số phút cộng thêm:</p>
          <div class="grid grid-cols-4 gap-2">
            <a-button
              v-for="mins in [5, 10, 15, 30]"
              :key="mins"
              :type="extendMinutes === mins ? 'primary' : 'default'"
              @click="extendMinutes = mins"
            >
              +{{ mins }} phút
            </a-button>
          </div>
        </div>

        <div>
          <label class="block text-[11px] font-bold text-zinc-500 uppercase tracking-wider mb-1.5">
            Hoặc nhập số phút (1–120):
          </label>
          <a-input-number
            v-model:value="extendMinutes"
            :min="1"
            :max="120"
            addon-after="phút"
            style="width: 100%"
          />
        </div>
      </div>
    </a-modal>

    <!-- Hộp thoại 3: Chi tiết các lần vi phạm & Đối soát danh tính -->
    <a-modal
      :open="Boolean(selectedStudentDetails)"
      :width="760"
      :footer="null"
      centered
      @cancel="selectedStudentDetails = null"
    >
      <template #title>
        <div v-if="selectedStudentDetails">
          <div class="text-base font-bold text-zinc-900">
            Chi tiết vi phạm: {{ selectedStudentDetails.fullName }}
          </div>
          <div class="text-xs text-zinc-500 font-normal">
            Tổng số: {{ selectedStudentDetails.violationsCount }} sự vụ vi phạm AI
          </div>
        </div>
      </template>

      <div v-if="selectedStudentDetails" class="space-y-4 pt-2">
        <!-- Khu vực đối chiếu danh tính chống thi hộ -->
        <div class="p-3.5 bg-blue-50/50 rounded-xl border border-blue-200">
          <div class="flex items-center justify-between mb-2.5 flex-wrap gap-2">
            <span class="text-xs font-bold uppercase tracking-wider text-blue-900">
              Xác minh danh tính chống thi hộ
            </span>
            <a-tag color="blue" class="m-0 text-[11px]">Đối chiếu song song</a-tag>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-3 items-center">
            <!-- 1. Ảnh thẻ hồ sơ gốc -->
            <div class="bg-white p-2.5 rounded-lg border border-blue-200 flex items-center justify-between gap-2">
              <div class="flex items-center gap-2.5 min-w-0">
                <div
                  v-if="selectedStudentDetails.avatarUrl"
                  @click="openLightbox(selectedStudentDetails.avatarUrl)"
                  class="w-12 h-14 rounded bg-zinc-100 overflow-hidden border border-blue-200 shrink-0 cursor-pointer"
                >
                  <img :src="resolveMediaUrl(selectedStudentDetails.avatarUrl)" class="w-full h-full object-cover" alt="Ảnh thẻ sinh viên gốc" />
                </div>
                <div v-else class="w-12 h-14 rounded border border-dashed border-zinc-300 flex items-center justify-center text-zinc-400 text-[9px] font-bold text-center p-1 bg-zinc-50 shrink-0">
                  Chưa có ảnh thẻ
                </div>
                <div class="min-w-0">
                  <span class="text-[10px] font-bold text-blue-700 uppercase block">1. Ảnh thẻ SV gốc</span>
                  <p class="text-[11px] text-zinc-600 truncate m-0">Dữ liệu trường</p>
                </div>
              </div>

              <div class="shrink-0">
                <input
                  type="file"
                  ref="proctorAvatarInputRef"
                  accept="image/*"
                  @change="handleProctorUploadAvatar"
                  class="hidden"
                />
                <a-tooltip title="Cán bộ giám thị cập nhật ảnh thẻ chuẩn cho thí sinh">
                  <a-button size="small" @click="proctorAvatarInputRef?.click()">
                    <template #icon><UploadOutlined /></template>
                    Đổi ảnh
                  </a-button>
                </a-tooltip>
              </div>
            </div>

            <!-- 2. Ảnh quét mặt lúc vào phòng thi -->
            <div class="bg-white p-2.5 rounded-lg border border-emerald-200 flex items-center gap-2.5">
              <div
                v-if="selectedStudentDetails.checkinSnapshotUrl"
                @click="openLightbox(selectedStudentDetails.checkinSnapshotUrl)"
                class="w-12 h-14 rounded bg-zinc-100 overflow-hidden border border-emerald-400 shrink-0 cursor-pointer"
              >
                <img :src="resolveMediaUrl(selectedStudentDetails.checkinSnapshotUrl)" class="w-full h-full object-cover" alt="Ảnh quét mặt vào thi" />
              </div>
              <div v-else class="w-12 h-14 rounded border border-dashed border-zinc-300 flex items-center justify-center text-zinc-400 text-[9px] font-bold text-center p-1 bg-zinc-50 shrink-0">
                Chưa điểm danh
              </div>
              <div class="min-w-0">
                <span class="text-[10px] font-bold text-emerald-700 uppercase block">2. Quét mặt vào thi</span>
                <p class="text-[11px] text-zinc-600 truncate m-0">Camera thí sinh</p>
              </div>
            </div>

            <!-- 3. Xử lý khẩn cấp nghi vấn thi hộ -->
            <div class="bg-white p-2.5 rounded-lg border border-zinc-200 flex flex-col justify-between h-full gap-1.5">
              <p class="text-[11px] text-zinc-500 leading-tight m-0">
                Nếu phát hiện người quét mặt không phải sinh viên chính chủ:
              </p>
              <a-popconfirm
                v-if="selectedStudentDetails.sessionId && selectedStudentDetails.status === 'InProgress'"
                placement="topRight"
                :title="`Xác nhận thí sinh ${selectedStudentDetails.fullName} không khớp ảnh thẻ và đình chỉ thi ngay lập tức?`"
                ok-text="Đình chỉ ngay"
                cancel-text="Hủy"
                :ok-button-props="{ danger: true, type: 'primary' }"
                @confirm="disqualifyForImpersonation(selectedStudentDetails)"
              >
                <a-button danger type="primary" size="small" block>
                  <template #icon><WarningOutlined /></template>
                  Đình chỉ: Nghi vấn thi hộ
                </a-button>
              </a-popconfirm>
              <a-tag v-else class="m-0 text-center">Phiên đã nộp / dừng</a-tag>
            </div>
          </div>
        </div>

        <!-- Danh sách sự vụ vi phạm gần nhất -->
        <div class="max-h-[45vh] overflow-y-auto space-y-2.5 pr-1">
          <div
            v-for="log in selectedStudentDetails.recentLogs"
            :key="log.id"
            class="p-3 bg-zinc-50 rounded-xl border border-zinc-200 flex items-start gap-3"
          >
            <div
              v-if="log.snapshotUrl"
              @click="openLightbox(log.snapshotUrl)"
              class="w-20 h-14 bg-zinc-200 rounded-lg overflow-hidden border border-zinc-300 shrink-0 cursor-pointer relative"
            >
              <img :src="resolveMediaUrl(log.snapshotUrl)" class="w-full h-full object-cover" alt="Ảnh chụp vi phạm" />
              <span v-if="log.evidenceSource" class="absolute bottom-0 inset-x-0 bg-black/70 text-white text-[8px] text-center font-bold py-0.5">
                {{ log.evidenceSource === 'screen' ? 'Màn hình' : 'Camera' }}
              </span>
            </div>

            <div class="flex-1 min-w-0">
              <div class="flex items-center justify-between gap-2 flex-wrap mb-1">
                <a-space :size="4" wrap>
                  <a-tag :color="log.severity === 'Soft' ? 'warning' : 'error'" class="m-0 text-[11px] font-semibold">
                    {{ log.severity === 'Soft' ? 'Cảnh báo mềm' : 'Vi phạm cứng' }} · {{ log.cheatingType }}
                  </a-tag>
                  <a-tag v-if="log.evidenceSource" :color="log.evidenceSource === 'screen' ? 'blue' : 'default'" class="m-0 text-[10px]">
                    {{ log.evidenceSource === 'screen' ? 'Màn hình' : 'Camera' }}
                  </a-tag>
                </a-space>

                <a-popconfirm
                  title="Xác nhận bỏ qua cảnh báo này? Bản ghi sẽ được xóa khỏi nhật ký và biên bản."
                  ok-text="Bỏ qua"
                  cancel-text="Hủy"
                  @confirm="dismissLog(log.id)"
                >
                  <a-button
                    size="small"
                    danger
                    type="text"
                    :loading="dismissingLogId === log.id"
                  >
                    Bỏ qua cảnh báo
                  </a-button>
                </a-popconfirm>
              </div>

              <p class="text-xs text-zinc-500 font-mono m-0">{{ new Date(log.createdAt).toLocaleString('vi-VN') }}</p>

              <!-- Trình phát tệp ghi âm nếu có -->
              <div v-if="log.audioUrl" class="mt-2 flex items-center gap-2 bg-blue-50 p-1.5 rounded-lg border border-blue-200">
                <template v-if="!audioErrors[log.id]">
                  <audio
                    :key="log.audioUrl"
                    :src="resolveMediaUrl(log.audioUrl)"
                    controls
                    preload="metadata"
                    @error="audioErrors[log.id] = true"
                    class="h-6 w-full max-w-[240px]"
                  ></audio>
                  <span class="text-[10px] text-blue-700 font-semibold shrink-0">Tệp ghi âm</span>
                </template>
                <span v-else class="text-[11px] text-rose-600 font-medium px-1">
                  Tệp ghi âm cũ bị lỗi định dạng — các bản ghi mới sẽ phát đầy đủ.
                </span>
              </div>
            </div>
          </div>
        </div>

        <!-- Chân hộp thoại -->
        <div class="pt-3 border-t border-zinc-200 flex justify-between items-center flex-wrap gap-2">
          <a-space :size="12" wrap>
            <router-link to="/teacher/logs">
              <a-button type="link" class="p-0">
                Xem dòng thời gian &amp; Chỉ số rủi ro
              </a-button>
            </router-link>
            <router-link :to="'/teacher/incident-report/' + selectedStudentDetails.sessionId">
              <a-button type="link" class="p-0">
                Lập biên bản A4 →
              </a-button>
            </router-link>
          </a-space>

          <a-button type="primary" @click="selectedStudentDetails = null">
            Đóng
          </a-button>
        </div>
      </div>
    </a-modal>

    <!-- Hộp thoại 4: Phóng to ảnh trực tiếp -->
    <a-modal
      :open="Boolean(lightboxUrl)"
      :footer="null"
      :width="820"
      title="Xem ảnh phóng to"
      centered
      @cancel="lightboxUrl = null"
    >
      <div class="flex items-center justify-center bg-zinc-950 rounded-lg p-2">
        <img
          v-if="lightboxUrl"
          :src="lightboxUrl"
          class="max-w-full max-h-[75vh] rounded object-contain"
          alt="Ảnh phóng to"
        />
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import {
  ArrowLeftOutlined,
  SyncOutlined,
  BarChartOutlined,
  WarningOutlined,
  CheckCircleOutlined,
  MessageOutlined,
  ClockCircleOutlined,
  FileTextOutlined,
  StopOutlined,
  RedoOutlined,
  UploadOutlined
} from '@ant-design/icons-vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'

const route = useRoute()
const toast = useToast()
const examId = route.params.id

const loading = ref(true)
const autoRefresh = ref(true)
let refreshInterval: ReturnType<typeof setInterval> | null = null

const examData = ref<any>(null)
const stats = ref<any>({
  totalEnrolled: 0,
  inProgressCount: 0,
  submittedCount: 0,
  bannedCount: 0,
  notStartedCount: 0,
  violatingStudentsCount: 0,
  totalViolations: 0
})
const students = ref<any[]>([])

const filterStatus = ref<'all' | 'in_progress' | 'violating' | 'submitted' | 'banned'>('all')
const viewMode = ref<'grid' | 'wall'>('grid')
const searchQuery = ref('')
const resettingUserId = ref<number | null>(null)

const statusFilterOptions = computed(() => [
  { label: `Tất cả (${students.value.length})`, value: 'all' },
  { label: `Đang làm (${stats.value.inProgressCount})`, value: 'in_progress' },
  { label: `Cảnh báo AI (${stats.value.violatingStudentsCount})`, value: 'violating' },
  { label: `Đã nộp bài (${stats.value.submittedCount})`, value: 'submitted' },
  { label: `Đình chỉ (${stats.value.bannedCount})`, value: 'banned' }
])

const viewModeOptions = computed(() => [
  { label: 'Chi tiết', value: 'grid' },
  { label: `Tường camera (${stats.value.inProgressCount})`, value: 'wall' }
])

// Các hộp thoại
const selectedStudentForWarn = ref<any>(null)
const customWarningMessage = ref('')
const isSubmittingWarn = ref(false)
const selectedStudentForExtend = ref<any>(null)
const extendMinutes = ref<number>(5)
const isSubmittingExtend = ref(false)

const selectedStudentDetails = ref<any>(null)
const lightboxUrl = ref<string | null>(null)
const audioErrors = ref<Record<number, boolean>>({})
const dismissingLogId = ref<number | null>(null)

const warningTemplates = [
  'Cảnh báo: Khuôn mặt trước camera không khớp với ảnh thẻ hồ sơ! Yêu cầu xác thực lại.',
  'Yêu cầu em ngồi thẳng lại trước camera, không nhìn lệch sang bên!',
  'Hệ thống ghi nhận âm thanh lạ, vui lòng giữ trật tự tuyệt đối trong phòng thi.',
  'Cảnh cáo: Không được phép chuyển thẻ trình duyệt hoặc thu nhỏ màn hình thi!',
  'Không che khuất camera hoặc cúi đầu quá thấp!'
]

// Tải dữ liệu phòng giám sát (4 giây/lần)
const fetchLiveStatus = async () => {
  try {
    const res = await api.get(`/Exam/${examId}/live-status`)
    examData.value = res.data.exam
    stats.value = res.data.stats
    students.value = res.data.students
  } catch (err: any) {
    console.error('Lỗi khi tải trạng thái phòng thi:', err)
  } finally {
    loading.value = false
  }
}

// Bật / tắt tự động làm mới
const toggleAutoRefresh = () => {
  autoRefresh.value = !autoRefresh.value
  if (autoRefresh.value) {
    startAutoRefresh()
    toast.info('Đã bật tự động làm mới phòng thi')
  } else {
    stopAutoRefresh()
    toast.info('Đã dừng tự động làm mới')
  }
}

const startAutoRefresh = () => {
  stopAutoRefresh()
  refreshInterval = setInterval(fetchLiveStatus, 4000)
}

const stopAutoRefresh = () => {
  if (refreshInterval) {
    clearInterval(refreshInterval)
    refreshInterval = null
  }
}

// Mở hộp thoại gửi nhắc nhở
const openWarnModal = (student: any) => {
  selectedStudentForWarn.value = student
  customWarningMessage.value = warningTemplates[0]
}

const submitWarn = async () => {
  if (!selectedStudentForWarn.value?.sessionId) return
  isSubmittingWarn.value = true
  try {
    await api.post(`/ExamSession/${selectedStudentForWarn.value.sessionId}/warn`, {
      message: customWarningMessage.value
    })
    toast.success(`Đã gửi cảnh báo tới thí sinh ${selectedStudentForWarn.value.fullName}!`)
    selectedStudentForWarn.value = null
  } catch (err: any) {
    toast.error('Lỗi gửi cảnh báo: ' + (err.response?.data?.message || err.message))
  } finally {
    isSubmittingWarn.value = false
  }
}

const openExtendModal = (student: any) => {
  selectedStudentForExtend.value = student
  extendMinutes.value = 5
}

const submitExtendTime = async () => {
  if (!selectedStudentForExtend.value?.sessionId) return
  isSubmittingExtend.value = true
  try {
    const res = await api.post(`/ExamSession/${selectedStudentForExtend.value.sessionId}/extend-time`, {
      additionalMinutes: Number(extendMinutes.value)
    })
    selectedStudentForExtend.value.extraMinutes =
      res.data.extraMinutes ?? ((selectedStudentForExtend.value.extraMinutes || 0) + Number(extendMinutes.value))
    toast.success(res.data.message || `Đã gia hạn thêm ${extendMinutes.value} phút!`)
    selectedStudentForExtend.value = null
  } catch (err: any) {
    toast.error('Lỗi gia hạn thời gian: ' + (err.response?.data?.message || err.message))
  } finally {
    isSubmittingExtend.value = false
  }
}

// Đình chỉ thi thí sinh
const disqualify = async (student: any) => {
  try {
    await api.post(`/ExamSession/${student.sessionId}/disqualify`)
    toast.success(`Đã đình chỉ bài thi của thí sinh ${student.fullName}`)
    fetchLiveStatus()
  } catch (err: any) {
    toast.error('Lỗi khi đình chỉ thi: ' + (err.response?.data?.message || err.message))
  }
}

// Đình chỉ ngay do nghi vấn thi hộ / mạo danh
const disqualifyForImpersonation = async (student: any) => {
  try {
    await api.post(`/ExamSession/${student.sessionId}/disqualify`)
    toast.error(`Đã đình chỉ thi do nghi vấn thi hộ: ${student.fullName}`)
    selectedStudentDetails.value = null
    fetchLiveStatus()
  } catch (err: any) {
    toast.error('Lỗi khi đình chỉ thi: ' + (err.response?.data?.message || err.message))
  }
}

// Cho phép thí sinh thi lại (đặt lại phiên thi)
const resetStudentSession = async (student: any) => {
  if (!student?.userId) return
  resettingUserId.value = student.userId
  try {
    await api.post(`/ExamSession/reset/${examId}?studentId=${student.userId}`)
    toast.success(`Đã đặt lại phiên thi cho thí sinh ${student.fullName}`)
    await fetchLiveStatus()
  } catch (err: any) {
    const msg = err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
    toast.error('Lỗi khi đặt lại phiên thi: ' + msg)
  } finally {
    resettingUserId.value = null
  }
}

// Cán bộ giám thị cập nhật ảnh thẻ hồ sơ cho thí sinh
const proctorAvatarInputRef = ref<HTMLInputElement | null>(null)
const handleProctorUploadAvatar = async (e: Event) => {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (!file || !selectedStudentDetails.value) return

  if (!file.type.startsWith('image/')) {
    return toast.error('Vui lòng chọn tệp hình ảnh hợp lệ (.jpg, .png).')
  }

  const reader = new FileReader()
  reader.onload = async () => {
    const base64 = reader.result as string
    try {
      const res = await api.post('/Auth/upload-avatar', {
        base64Image: base64,
        targetUserId: selectedStudentDetails.value.userId
      })
      toast.success(`Đã cập nhật ảnh hồ sơ cho ${selectedStudentDetails.value.fullName}!`)
      selectedStudentDetails.value.avatarUrl = res.data.avatarUrl
      fetchLiveStatus()
    } catch (err: any) {
      toast.error('Không thể cập nhật ảnh: ' + (err.response?.data?.message || err.message))
    }
  }
  reader.readAsDataURL(file)
}

const openDetailsModal = (student: any) => {
  selectedStudentDetails.value = student
}

const dismissLog = async (logId: number) => {
  dismissingLogId.value = logId
  try {
    await api.delete(`/CheatingLog/${logId}`)
    toast.success('Đã bỏ qua cảnh báo oan.')
    await fetchLiveStatus()
    if (selectedStudentDetails.value) {
      const updated = students.value.find(s => s.userId === selectedStudentDetails.value.userId)
      selectedStudentDetails.value = updated || null
    }
  } catch (err: any) {
    toast.error('Không thể bỏ qua cảnh báo: ' + (err.response?.data?.message || err.message))
  } finally {
    dismissingLogId.value = null
  }
}

const openLightbox = (url: string) => {
  lightboxUrl.value = resolveMediaUrl(url)
}

const formatTime = (dateStr: string) => {
  if (!dateStr) return ''
  return new Date(dateStr).toLocaleTimeString('vi-VN')
}

const getCardBorderClass = (s: any) => {
  if (s.violationsCount > 0) return 'border-rose-300'
  if (s.status === 'InProgress') return 'border-emerald-200'
  if (s.status === 'Submitted') return 'border-blue-200'
  return ''
}

// Lọc danh sách
const filteredStudents = computed(() => {
  return students.value.filter(s => {
    if (filterStatus.value === 'in_progress' && s.status !== 'InProgress') return false
    if (filterStatus.value === 'violating' && s.violationsCount === 0) return false
    if (filterStatus.value === 'submitted' && s.status !== 'Submitted') return false
    if (filterStatus.value === 'banned' && s.status !== 'Banned') return false

    if (searchQuery.value.trim()) {
      const q = searchQuery.value.trim().toLowerCase()
      const matchName = s.fullName?.toLowerCase().includes(q)
      const matchUsername = s.username?.toLowerCase().includes(q)
      if (!matchName && !matchUsername) return false
    }

    return true
  })
})

const cameraWallStudents = computed(() => {
  return students.value.filter(s => {
    if (s.status !== 'InProgress') return false
    if (searchQuery.value.trim()) {
      const q = searchQuery.value.trim().toLowerCase()
      const matchName = s.fullName?.toLowerCase().includes(q)
      const matchUsername = s.username?.toLowerCase().includes(q)
      if (!matchName && !matchUsername) return false
    }
    return true
  })
})

onMounted(() => {
  fetchLiveStatus()
  startAutoRefresh()
})

onUnmounted(() => {
  stopAutoRefresh()
})
</script>
