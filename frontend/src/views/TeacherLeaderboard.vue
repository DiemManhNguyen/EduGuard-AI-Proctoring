<template>
  <div v-if="loading" class="flex flex-col justify-center items-center py-24 gap-3">
    <a-spin size="large" />
    <p class="text-xs font-medium text-zinc-500">
      Đang đồng bộ dữ liệu khảo thí và chỉ số sư phạm...
    </p>
  </div>

  <div v-else class="max-w-6xl mx-auto w-full flex flex-col gap-4 pb-12">
    <!-- Đầu trang & Điều hướng -->
    <a-card :bordered="true" :body-style="{ padding: '20px 24px' }" class="rounded-xl shadow-xs">
      <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
        <div class="min-w-0">
          <div class="flex items-center gap-2.5 mb-2.5 flex-wrap">
            <router-link to="/teacher" class="text-xs font-semibold text-zinc-500 hover:text-blue-600 transition-colors inline-flex items-center gap-1">
              <ArrowLeftOutlined />
              <span>Bảng điều khiển</span>
            </router-link>
            <span class="text-zinc-300">•</span>
            <router-link :to="'/teacher/exam/' + route.params.id + '/live'" class="text-xs font-semibold text-rose-600 hover:text-rose-700 transition-colors inline-flex items-center gap-1.5">
              <a-badge status="processing" color="#ff4d4f" />
              <span>Phòng giám sát trực tiếp →</span>
            </router-link>
          </div>

          <div class="flex flex-wrap items-center gap-2.5">
            <h1 class="text-xl sm:text-2xl font-bold tracking-tight text-[#0f172a] m-0 leading-tight">
              {{ examTitle || 'Báo cáo kết quả thi' }}
            </h1>
            <a-tag color="blue" class="!m-0 font-mono font-semibold inline-flex items-center">
              Mã phòng: {{ accessCode || '------' }}
            </a-tag>
            <a-tag v-if="requireWhitelist" color="warning" class="!m-0 font-semibold inline-flex items-center">
              Khóa danh sách MSSV
            </a-tag>
            <a-tag v-else color="success" class="!m-0 font-semibold inline-flex items-center">
              Phòng mở tự do
            </a-tag>
          </div>
        </div>

        <a-space wrap :size="8" class="shrink-0">
          <a-tooltip title="Tải lại dữ liệu mới nhất">
            <a-button :loading="refreshing" @click="refreshData">
              <template #icon><SyncOutlined /></template>
              Làm mới
            </a-button>
          </a-tooltip>

          <a-button type="primary" @click="exportToExcel">
            <template #icon><DownloadOutlined /></template>
            Xuất bảng điểm (Excel)
          </a-button>
        </a-space>
      </div>
    </a-card>

    <!-- Các thẻ điều hướng chính -->
    <a-tabs v-model:activeKey="activeTab" class="bg-transparent">
      <!-- ======================================================== -->
      <!-- TAB 1: BẢNG ĐIỂM & PHỔ ĐIỂM                              -->
      <!-- ======================================================== -->
      <a-tab-pane key="grades">
        <template #tab>
          <span class="inline-flex items-center gap-2 font-semibold">
            <BarChartOutlined />
            <span>Bảng điểm &amp; Phổ điểm</span>
            <a-tag class="m-0 text-[11px]">{{ leaderboard.length }}</a-tag>
          </span>
        </template>

        <div class="flex flex-col gap-5 pt-1">
          <!-- 4 Thẻ chỉ số KPI -->
          <a-row :gutter="[16, 16]">
            <a-col :xs="12" :lg="6">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Bài nộp"
                  :value="leaderboard.length"
                  :value-style="{ fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-xs text-zinc-500 mt-1 mb-0">
                  Đã hoàn thành<span v-if="classStats?.bannedCount > 0"> ({{ classStats.bannedCount }} đình chỉ)</span>
                </p>
              </a-card>
            </a-col>

            <a-col :xs="12" :lg="6">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Điểm trung bình (Hệ 10)"
                  :value="classStats?.averageScore10 ? Number(classStats.averageScore10.toFixed(1)) : 0"
                  :precision="1"
                  :value-style="{ color: '#1677ff', fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-xs text-zinc-500 mt-1 mb-0">
                  Cao nhất {{ classStats?.highestScore10 ?? 0 }} · Thấp nhất {{ classStats?.lowestScore10 ?? 0 }}
                </p>
              </a-card>
            </a-col>

            <a-col :xs="12" :lg="6">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Tỷ lệ đạt (≥ 4.0đ)"
                  :value="classStats?.passRatePercent ?? 0"
                  suffix="%"
                  :value-style="{ color: '#059669', fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-xs text-emerald-700 font-medium mt-1 mb-0">Đạt chuẩn qua môn</p>
              </a-card>
            </a-col>

            <a-col :xs="12" :lg="6">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Không đạt (< 4.0đ)"
                  :value="classStats?.failCount ?? 0"
                  :value-style="{ color: '#e11d48', fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-xs text-rose-600 font-medium mt-1 mb-0">
                  {{ classStats?.bannedCount > 0 ? `Gồm ${classStats.bannedCount} đình chỉ` : 'Cần thi lại' }}
                </p>
              </a-card>
            </a-col>
          </a-row>

          <!-- Phổ điểm (Chart.js) & Cơ cấu học lực -->
          <a-row v-if="leaderboard.length > 0" :gutter="[16, 16]">
            <a-col :xs="24" :lg="16">
              <a-card
                title="Phổ điểm theo thang chữ (A – F)"
                :bordered="true"
                class="rounded-xl shadow-xs h-full"
              >
                <template #extra>
                  <span class="text-xs text-zinc-500">Phân bố điểm sinh viên theo quy chuẩn tín chỉ</span>
                </template>
                <div class="h-64">
                  <Bar :data="chartData" :options="chartOptions" />
                </div>
              </a-card>
            </a-col>

            <a-col :xs="24" :lg="8">
              <a-card
                title="Cơ cấu học lực lớp học phần"
                :bordered="true"
                class="rounded-xl shadow-xs h-full"
              >
                <div class="space-y-2.5">
                  <div class="flex items-center justify-between p-2.5 rounded-lg bg-emerald-50 border border-emerald-100">
                    <div class="flex items-center gap-2">
                      <a-tag color="success" class="m-0 font-bold">A</a-tag>
                      <span class="text-xs font-semibold text-emerald-950">Giỏi / Xuất sắc (8.5 - 10)</span>
                    </div>
                    <span class="font-mono font-bold text-emerald-900 text-xs">{{ classStats?.countA ?? 0 }} SV</span>
                  </div>

                  <div class="flex items-center justify-between p-2.5 rounded-lg bg-blue-50 border border-blue-100">
                    <div class="flex items-center gap-2">
                      <a-tag color="blue" class="m-0 font-bold">B</a-tag>
                      <span class="text-xs font-semibold text-blue-950">Khá (7.0 - 8.4)</span>
                    </div>
                    <span class="font-mono font-bold text-blue-900 text-xs">{{ classStats?.countB ?? 0 }} SV</span>
                  </div>

                  <div class="flex items-center justify-between p-2.5 rounded-lg bg-amber-50 border border-amber-100">
                    <div class="flex items-center gap-2">
                      <a-tag color="warning" class="m-0 font-bold">C</a-tag>
                      <span class="text-xs font-semibold text-amber-950">Trung bình (5.5 - 6.9)</span>
                    </div>
                    <span class="font-mono font-bold text-amber-900 text-xs">{{ classStats?.countC ?? 0 }} SV</span>
                  </div>

                  <div class="flex items-center justify-between p-2.5 rounded-lg bg-orange-50 border border-orange-100">
                    <div class="flex items-center gap-2">
                      <a-tag color="orange" class="m-0 font-bold">D</a-tag>
                      <span class="text-xs font-semibold text-orange-950">TB Yếu / Đạt (4.0 - 5.4)</span>
                    </div>
                    <span class="font-mono font-bold text-orange-900 text-xs">{{ classStats?.countD ?? 0 }} SV</span>
                  </div>

                  <div class="flex items-center justify-between p-2.5 rounded-lg bg-rose-50 border border-rose-100">
                    <div class="flex items-center gap-2">
                      <a-tag color="error" class="m-0 font-bold">F</a-tag>
                      <span class="text-xs font-semibold text-rose-950">Kém / Không đạt (&lt; 4.0)</span>
                    </div>
                    <span class="font-mono font-bold text-rose-900 text-xs">{{ classStats?.countF ?? 0 }} SV</span>
                  </div>
                </div>

                <div class="mt-4 pt-3 border-t border-zinc-100 text-[11px] text-zinc-500">
                  * Điểm GPA 4.0 quy đổi tương ứng: A=4.0, B=3.0, C=2.0, D=1.0, F=0.0.
                </div>
              </a-card>
            </a-col>
          </a-row>

          <!-- Bảng điểm chi tiết -->
          <a-card v-if="leaderboard.length === 0" :bordered="true" class="rounded-xl">
            <a-empty description="Chưa có bài thi nào hoàn thành nộp bài.">
              <p class="text-xs text-zinc-500">
                Khi sinh viên nộp bài, hệ thống sẽ tự động cập nhật phổ điểm và bảng điểm tín chỉ tại đây.
              </p>
            </a-empty>
          </a-card>

          <a-card
            v-else
            :title="`Bảng điểm thí sinh (${leaderboard.length})`"
            :bordered="true"
            :body-style="{ padding: '0px' }"
            class="rounded-xl shadow-xs overflow-hidden"
          >
            <template #extra>
              <span class="text-xs text-zinc-500">Xếp từ cao xuống thấp</span>
            </template>

            <a-table
              :columns="leaderboardColumns"
              :data-source="leaderboardWithRank"
              :row-key="(record: any) => record.sessionId"
              :pagination="vietnamesePagination"
              :scroll="{ x: 820 }"
              size="middle"
            >
              <template #bodyCell="{ column, record }">
                <template v-if="column.key === 'student'">
                  <div class="flex items-center gap-3">
                    <span
                      v-if="record.isBanned"
                      class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-zinc-900 text-white font-bold text-xs shrink-0"
                      title="Bị đình chỉ thi"
                    >
                      —
                    </span>
                    <span
                      v-else-if="record._rank === 1"
                      class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-yellow-100 text-yellow-800 font-black text-xs border border-yellow-300 shrink-0"
                    >
                      1
                    </span>
                    <span
                      v-else-if="record._rank === 2"
                      class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-zinc-200 text-zinc-800 font-black text-xs border border-zinc-300 shrink-0"
                    >
                      2
                    </span>
                    <span
                      v-else-if="record._rank === 3"
                      class="inline-flex items-center justify-center w-6 h-6 rounded-full bg-amber-100 text-amber-900 font-black text-xs border border-amber-300 shrink-0"
                    >
                      3
                    </span>
                    <span
                      v-else
                      class="inline-flex items-center justify-center w-6 h-6 rounded-full text-zinc-700 font-bold text-xs bg-zinc-100 shrink-0"
                    >
                      {{ record._rank }}
                    </span>
                    <div>
                      <div class="font-bold text-zinc-900 text-xs sm:text-sm">{{ record.studentName }}</div>
                      <div class="font-mono text-[11px] text-zinc-500">
                        {{ record.studentCode || record.studentUsername || 'SV' + record.sessionId }}
                      </div>
                    </div>
                  </div>
                </template>

                <template v-else-if="column.key === 'score10'">
                  <span class="font-mono font-bold text-sm" :class="record.score10 >= 4.0 ? 'text-zinc-900' : 'text-rose-600'">
                    {{ record.score10 }}
                  </span>
                  <span class="text-[11px] text-zinc-400 font-mono ml-1">({{ record.totalScore }}/{{ maxScore }})</span>
                </template>

                <template v-else-if="column.key === 'grade'">
                  <a-space :size="6">
                    <a-tag :color="getLetterGradeColor(record.letterGrade)" class="m-0 font-bold">
                      {{ record.letterGrade }}
                    </a-tag>
                    <span class="text-xs text-zinc-600 font-medium">
                      {{ record.classification }} · {{ Number(record.gpa4).toFixed(1) }}
                    </span>
                  </a-space>
                </template>

                <template v-else-if="column.key === 'status'">
                  <a-tag v-if="record.isBanned" color="error" class="m-0 font-semibold">
                    Đình chỉ (0đ)
                  </a-tag>
                  <a-tag v-else :color="record.score10 >= 4.0 ? 'success' : 'error'" class="m-0 font-semibold">
                    {{ record.passStatus }}
                  </a-tag>
                </template>

                <template v-else-if="column.key === 'duration'">
                  <span class="text-xs text-zinc-600 font-mono tabular-nums">
                    {{ formatDuration(record.startTime, record.submitTime) }}
                  </span>
                </template>

                <template v-else-if="column.key === 'actions'">
                  <a-space :size="6">
                    <a-tooltip title="Xem và in biên bản sự vụ quy chế thi">
                      <router-link :to="'/teacher/incident-report/' + record.sessionId">
                        <a-button size="small">
                          <template #icon><FileTextOutlined /></template>
                          Biên bản
                        </a-button>
                      </router-link>
                    </a-tooltip>

                    <a-popconfirm
                      v-if="record.studentId"
                      placement="topRight"
                      :overlay-style="{ width: '320px' }"
                      :title="`Đặt lại phiên làm bài của ${record.studentName || record.studentCode || 'thí sinh này'} sẽ xóa điểm số, câu trả lời và nhật ký vi phạm cũ để sinh viên làm bài lại từ đầu. Tiếp tục?`"
                      ok-text="Cho phép thi lại"
                      cancel-text="Hủy"
                      @confirm="resetStudentSession(record)"
                    >
                      <a-button
                        size="small"
                        :loading="resettingStudentId === record.studentId"
                      >
                        <template #icon><RedoOutlined /></template>
                        Thi lại
                      </a-button>
                    </a-popconfirm>
                  </a-space>
                </template>
              </template>
            </a-table>
          </a-card>
        </div>
      </a-tab-pane>

      <!-- ======================================================== -->
      <!-- TAB 2: PHÂN TÍCH CÂU HỎI (CTT KELLEY 27%)                -->
      <!-- ======================================================== -->
      <a-tab-pane key="psychometrics">
        <template #tab>
          <span class="inline-flex items-center gap-2 font-semibold">
            <FundOutlined />
            <span>Phân tích câu hỏi</span>
            <a-tag class="m-0 text-[11px]">{{ itemAnalysisQuestions.length }} câu</a-tag>
          </span>
        </template>

        <div class="flex flex-col gap-5 pt-1">
          <!-- 4 Thẻ KPI Phân tích câu hỏi -->
          <a-row :gutter="[16, 16]">
            <a-col :xs="12" :lg="6">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Tổng số câu hỏi"
                  :value="itemStats.total"
                  :value-style="{ fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-[11px] text-zinc-500 mt-1 mb-0">
                  Kelley 27% · {{ itemAnalysisSummary?.kelleyGroupSize ?? 0 }} SV mỗi nhóm
                </p>
              </a-card>
            </a-col>

            <a-col :xs="12" :lg="6">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Đạt chuẩn (P & D)"
                  :value="itemStats.standard"
                  :value-style="{ color: '#059669', fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-[11px] text-zinc-500 mt-1 mb-0">P 0.40–0.84 · D ≥ 0.20</p>
              </a-card>
            </a-col>

            <a-col :xs="12" :lg="6">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Cần xem xét"
                  :value="itemStats.attention"
                  :value-style="{ color: '#d97706', fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-[11px] text-zinc-500 mt-1 mb-0">Quá dễ/khó hoặc ít phân hóa</p>
              </a-card>
            </a-col>

            <a-col :xs="12" :lg="6">
              <a-card
                size="small"
                :bordered="true"
                class="rounded-xl shadow-xs h-full"
                :class="itemStats.inverted > 0 ? 'border-rose-200 bg-rose-50/40' : ''"
              >
                <a-statistic
                  title="Đảo chiều (D < 0)"
                  :value="itemStats.inverted"
                  :value-style="{ color: itemStats.inverted > 0 ? '#e11d48' : '#18181b', fontWeight: 700, fontSize: '24px' }"
                />
                <p class="text-[11px] text-zinc-500 mt-1 mb-0">Nhóm cao làm sai nhiều hơn</p>
              </a-card>
            </a-col>
          </a-row>

          <!-- Thanh lọc câu hỏi & Chú giải thang đo Kelley -->
          <a-card :bordered="true" :body-style="{ padding: '14px 16px' }" class="rounded-xl shadow-xs">
            <div class="flex flex-wrap items-center justify-between gap-3">
              <a-segmented
                v-model:value="itemFilter"
                :options="itemFilterOptions"
              />

              <a-button size="small" @click="showLegend = !showLegend">
                <template #icon><InfoCircleOutlined /></template>
                {{ showLegend ? 'Ẩn thang đo' : 'Thang đo P & D' }}
              </a-button>
            </div>

            <div v-show="showLegend" class="mt-3 pt-3 border-t border-zinc-100 grid grid-cols-1 md:grid-cols-2 gap-3 text-xs">
              <div class="flex flex-wrap items-center gap-1.5">
                <span class="font-bold text-zinc-800 mr-1">Độ khó (P):</span>
                <a-tag color="success" class="m-0">≥ 0.85 Rất dễ</a-tag>
                <a-tag color="blue" class="m-0">0.40–0.84 Chuẩn</a-tag>
                <a-tag color="warning" class="m-0">0.20–0.39 Khó</a-tag>
                <a-tag color="error" class="m-0">&lt; 0.20 Rất khó</a-tag>
              </div>

              <div class="flex flex-wrap items-center gap-1.5">
                <span class="font-bold text-zinc-800 mr-1">Phân cách (D):</span>
                <a-tag color="success" class="m-0">≥ 0.40 Xuất sắc</a-tag>
                <a-tag color="cyan" class="m-0">0.30–0.39 Tốt</a-tag>
                <a-tag color="warning" class="m-0">0.20–0.29 Tạm</a-tag>
                <a-tag color="error" class="m-0">&lt; 0 Đảo chiều</a-tag>
              </div>
            </div>
          </a-card>

          <!-- Danh sách câu hỏi phân tích -->
          <a-card v-if="itemAnalysisQuestions.length === 0" :bordered="true" class="rounded-xl">
            <a-empty description="Chưa có dữ liệu câu hỏi." />
          </a-card>

          <a-card v-else-if="filteredItemQuestions.length === 0" :bordered="true" class="rounded-xl">
            <a-empty description="Không có câu hỏi nào thuộc nhóm lọc này.">
              <a-button type="primary" size="small" @click="itemFilter = 'all'">
                Xem tất cả câu hỏi
              </a-button>
            </a-empty>
          </a-card>

          <div v-else class="flex flex-col gap-4">
            <a-card
              v-for="q in filteredItemQuestions"
              :key="q.id"
              :bordered="true"
              :body-style="{ padding: '18px' }"
              class="rounded-xl shadow-xs"
              :class="q.discriminationD < 0 ? 'border-rose-300 bg-rose-50/10' : ''"
            >
              <div class="flex flex-col gap-3.5">
                <!-- Dòng đầu: Thông tin câu hỏi + Chỉ số P & D -->
                <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-2.5">
                  <a-space wrap :size="6">
                    <a-tag color="default" class="m-0 font-bold text-zinc-900 bg-zinc-100">
                      Câu {{ q.questionIndex }}
                    </a-tag>
                    <a-tag color="success" class="m-0 font-semibold">
                      Đáp án {{ q.correctAnswer }}
                    </a-tag>
                    <span class="text-xs text-zinc-500">{{ q.points }} điểm</span>
                    <a-tag v-if="q.discriminationD < 0" color="error" class="m-0 font-bold">
                      Đảo chiều
                    </a-tag>
                  </a-space>

                  <a-space wrap :size="6" class="shrink-0">
                    <a-tag :color="getDifficultyTagColor(q.difficultyP)" class="m-0 font-mono font-semibold">
                      P = {{ q.difficultyP.toFixed(2) }} · {{ q.difficultyLabel }}
                    </a-tag>
                    <a-tag :color="getDiscriminationTagColor(q.discriminationD)" class="m-0 font-mono font-semibold">
                      D = {{ q.discriminationD.toFixed(2) }} · {{ q.discriminationLabel }}
                    </a-tag>
                  </a-space>
                </div>

                <!-- Nội dung câu hỏi -->
                <p class="text-sm sm:text-[15px] font-semibold text-zinc-900 leading-snug m-0">
                  {{ q.content }}
                </p>

                <!-- Tỷ lệ chọn phương án (Distractor analysis) -->
                <div class="space-y-2">
                  <div class="flex items-center justify-between text-[11px] text-zinc-500">
                    <span class="font-semibold uppercase tracking-wider text-zinc-600">Tỷ lệ chọn phương án</span>
                    <span class="font-medium tabular-nums">
                      {{ q.correctCount }} / {{ q.totalAnswers }} thí sinh làm đúng
                    </span>
                  </div>

                  <div class="grid grid-cols-2 sm:grid-cols-5 gap-2.5">
                    <div
                      v-for="opt in ['A', 'B', 'C', 'D']"
                      :key="opt"
                      class="rounded-lg border px-3 py-2"
                      :class="
                        opt === q.correctAnswer
                          ? 'bg-emerald-50/70 border-emerald-300 text-emerald-950'
                          : (q.distractorCounts?.[opt] || 0) > 0
                            ? 'bg-white border-zinc-200 text-zinc-800'
                            : 'bg-zinc-50/70 border-zinc-200/80 text-zinc-400'
                      "
                    >
                      <div class="flex items-center justify-between text-xs font-bold mb-1">
                        <span class="inline-flex items-center gap-1">
                          <span>{{ opt }}</span>
                          <CheckOutlined v-if="opt === q.correctAnswer" class="text-emerald-600 text-[10px]" />
                        </span>
                        <span class="font-mono tabular-nums">
                          {{ getOptionPercent(q, opt) }}%
                          <span class="font-normal opacity-70">({{ q.distractorCounts?.[opt] || 0 }})</span>
                        </span>
                      </div>
                      <a-progress
                        :percent="getOptionPercent(q, opt)"
                        :show-info="false"
                        size="small"
                        :stroke-color="opt === q.correctAnswer ? '#10b981' : '#94a3b8'"
                      />
                    </div>

                    <div class="rounded-lg border border-zinc-200/80 bg-zinc-50/70 px-3 py-2 text-zinc-500">
                      <div class="flex items-center justify-between text-xs font-semibold mb-1">
                        <span>Bỏ trống</span>
                        <span class="font-mono tabular-nums">
                          {{ getOptionPercent(q, 'Trống') }}%
                          <span class="font-normal opacity-70">({{ q.distractorCounts?.['Trống'] || 0 }})</span>
                        </span>
                      </div>
                      <a-progress
                        :percent="getOptionPercent(q, 'Trống')"
                        :show-info="false"
                        size="small"
                        stroke-color="#cbd5e1"
                      />
                    </div>
                  </div>
                </div>

                <!-- Khuyến nghị sư phạm -->
                <a-alert
                  :type="q.discriminationD < 0 ? 'error' : 'info'"
                  show-icon
                  class="py-2"
                >
                  <template #message>
                    <span class="text-xs">
                      <strong>Khuyến nghị:</strong> {{ q.recommendation }}
                    </span>
                  </template>
                </a-alert>
              </div>
            </a-card>
          </div>
        </div>
      </a-tab-pane>

      <!-- ======================================================== -->
      <!-- TAB 3: QUẢN LÝ LỚP TÍN CHỈ & ĐIỂM DANH (DANH SÁCH MSSV)  -->
      <!-- ======================================================== -->
      <a-tab-pane key="whitelist">
        <template #tab>
          <span class="inline-flex items-center gap-2 font-semibold">
            <TeamOutlined />
            <span>Danh sách thí sinh (MSSV)</span>
            <a-tag color="warning" class="m-0 text-[11px]">{{ whitelistStudents.length }} SV</a-tag>
          </span>
        </template>

        <div class="flex flex-col gap-5 pt-1">
          <!-- Thẻ điều khiển chế độ khóa danh sách MSSV -->
          <a-card :bordered="true" :body-style="{ padding: '18px 20px' }" class="rounded-xl shadow-xs">
            <div class="flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div class="space-y-1">
                <div class="flex items-center gap-2 flex-wrap">
                  <span class="font-bold text-sm text-zinc-900">Chế độ bảo mật lớp tín chỉ:</span>
                  <a-tag :color="requireWhitelist ? 'warning' : 'default'" class="m-0 font-semibold">
                    {{ requireWhitelist ? 'ĐANG BẬT: CHỈ MSSV TRONG DANH SÁCH MỚI ĐƯỢC VÀO THI' : 'ĐANG TẮT: VÀO THI TỰ DO BẰNG MÃ PHÒNG' }}
                  </a-tag>
                </div>
                <p class="text-xs text-zinc-500 m-0">
                  Khi bật, hệ thống đối soát MSSV của thí sinh khi nhập mã phòng. Người ngoài lớp hoặc không có tên sẽ bị chặn ngay tại cửa phòng thi.
                </p>
              </div>

              <a-space wrap :size="8" class="shrink-0">
                <a-button
                  :type="requireWhitelist ? 'default' : 'primary'"
                  @click="toggleWhitelistMode"
                >
                  <template #icon><LockOutlined /></template>
                  {{ requireWhitelist ? 'Tắt chế độ khóa phòng' : 'Bật khóa danh sách MSSV' }}
                </a-button>

                <a-button type="primary" ghost @click="openImportModal">
                  <template #icon><PlusOutlined /></template>
                  Nhập danh sách lớp
                </a-button>

                <a-popconfirm
                  v-if="whitelistStudents.length > 0"
                  placement="topRight"
                  :overlay-style="{ width: '300px' }"
                  title="Bạn có chắc chắn muốn xóa toàn bộ danh sách lớp của ca thi này?"
                  ok-text="Xóa toàn bộ"
                  cancel-text="Hủy"
                  :ok-button-props="{ danger: true, type: 'primary' }"
                  @confirm="clearWhitelistConfirm"
                >
                  <a-button danger>
                    <template #icon><DeleteOutlined /></template>
                    Dọn dẹp
                  </a-button>
                </a-popconfirm>
              </a-space>
            </div>
          </a-card>

          <!-- 5 Thẻ KPI điểm danh -->
          <a-row :gutter="[12, 12]">
            <a-col :xs="12" :sm="8" :lg="4" class="lg:flex-1">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Tổng sĩ số"
                  :value="whitelistStats?.totalWhitelisted ?? whitelistStudents.length"
                  :value-style="{ fontWeight: 700, fontSize: '22px' }"
                />
                <p class="text-[11px] text-zinc-400 mt-0.5 mb-0">Sinh viên trong lớp</p>
              </a-card>
            </a-col>

            <a-col :xs="12" :sm="8" :lg="5" class="lg:flex-1">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Có mặt / Điểm danh"
                  :value="whitelistStats?.presentCount ?? 0"
                  :value-style="{ color: '#059669', fontWeight: 700, fontSize: '22px' }"
                />
                <p class="text-[11px] text-emerald-600 font-medium mt-0.5 mb-0">Đã vào phòng thi</p>
              </a-card>
            </a-col>

            <a-col :xs="12" :sm="8" :lg="5" class="lg:flex-1">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Đã nộp bài"
                  :value="whitelistStats?.submittedCount ?? 0"
                  :value-style="{ color: '#1677ff', fontWeight: 700, fontSize: '22px' }"
                />
                <p class="text-[11px] text-zinc-400 mt-0.5 mb-0">Hoàn tất thi</p>
              </a-card>
            </a-col>

            <a-col :xs="12" :sm="12" :lg="5" class="lg:flex-1">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Vắng thi"
                  :value="whitelistStats?.absentCount ?? 0"
                  :value-style="{ color: '#e11d48', fontWeight: 700, fontSize: '22px' }"
                />
                <p class="text-[11px] text-rose-500 font-medium mt-0.5 mb-0">Chưa vào phòng</p>
              </a-card>
            </a-col>

            <a-col :xs="24" :sm="12" :lg="5" class="lg:flex-1">
              <a-card size="small" :bordered="true" class="rounded-xl shadow-xs h-full">
                <a-statistic
                  title="Tỷ lệ dự thi"
                  :value="whitelistStats?.attendanceRate ?? 0"
                  suffix="%"
                  :value-style="{ color: '#d97706', fontWeight: 700, fontSize: '22px' }"
                />
                <p class="text-[11px] text-zinc-400 mt-0.5 mb-0">Chuyên cần ca thi</p>
              </a-card>
            </a-col>
          </a-row>

          <!-- Bảng danh sách sinh viên lớp học phần -->
          <a-card v-if="whitelistStudents.length === 0" :bordered="true" class="rounded-xl">
            <a-empty description="Chưa có danh sách lớp tín chỉ được gán cho ca thi này.">
              <p class="text-xs text-zinc-500 mb-3">
                Bấm "Nhập danh sách lớp" để nạp danh sách MSSV từ tệp Excel hoặc dán danh sách sinh viên.
              </p>
              <a-button type="primary" @click="openImportModal">
                <template #icon><PlusOutlined /></template>
                Nhập danh sách ngay
              </a-button>
            </a-empty>
          </a-card>

          <a-card
            v-else
            title="Danh sách sinh viên lớp học phần & Trạng thái tham gia"
            :bordered="true"
            :body-style="{ padding: '0px' }"
            class="rounded-xl shadow-xs overflow-hidden"
          >
            <template #extra>
              <a-tag color="blue" class="m-0 font-semibold">{{ whitelistStudents.length }} sinh viên</a-tag>
            </template>

            <a-table
              :columns="whitelistColumns"
              :data-source="whitelistStudents"
              :row-key="(record: any) => record.id"
              :pagination="vietnamesePagination"
              :scroll="{ x: 860 }"
              size="middle"
            >
              <template #bodyCell="{ column, record, index }">
                <template v-if="column.key === 'index'">
                  <span class="font-bold text-zinc-400 text-xs">{{ index + 1 }}</span>
                </template>

                <template v-else-if="column.key === 'studentCode'">
                  <span class="font-mono font-bold text-blue-600 text-xs">{{ record.studentCode }}</span>
                </template>

                <template v-else-if="column.key === 'fullName'">
                  <span class="font-bold text-zinc-900 text-xs">{{ record.fullName }}</span>
                </template>

                <template v-else-if="column.key === 'classRoom'">
                  <span class="text-xs text-zinc-600">{{ record.classRoom || 'Chưa phân lớp' }}</span>
                </template>

                <template v-else-if="column.key === 'status'">
                  <a-tag v-if="record.status === 'Submitted'" color="success" class="m-0 font-semibold">
                    Đã nộp bài
                  </a-tag>
                  <a-tag v-else-if="record.status === 'InProgress'" color="processing" class="m-0 font-semibold">
                    Đang làm bài
                  </a-tag>
                  <a-tag v-else-if="record.status === 'Banned'" color="error" class="m-0 font-semibold">
                    Đã bị đình chỉ
                  </a-tag>
                  <a-tag v-else class="m-0">
                    Vắng thi
                  </a-tag>
                </template>

                <template v-else-if="column.key === 'score10'">
                  <span class="font-mono font-bold text-sm">
                    {{ record.score10 !== null ? record.score10 : '-' }}
                  </span>
                </template>

                <template v-else-if="column.key === 'letterGrade'">
                  <a-tag v-if="record.letterGrade" :color="getLetterGradeColor(record.letterGrade)" class="m-0 font-bold">
                    {{ record.letterGrade }}
                  </a-tag>
                  <span v-else class="text-zinc-400">-</span>
                </template>

                <template v-else-if="column.key === 'checkin'">
                  <a-avatar
                    v-if="record.checkinSnapshotUrl"
                    :size="28"
                    :src="resolveMediaUrl(record.checkinSnapshotUrl)"
                    class="border border-emerald-400"
                  />
                  <span v-else class="text-[11px] text-zinc-400 italic">Chưa quét</span>
                </template>

                <template v-else-if="column.key === 'actions'">
                  <a-popconfirm
                    placement="topRight"
                    :overlay-style="{ width: '290px' }"
                    title="Bạn có chắc chắn muốn xóa sinh viên này khỏi danh sách lớp ca thi?"
                    ok-text="Xóa"
                    cancel-text="Hủy"
                    :ok-button-props="{ danger: true, type: 'primary' }"
                    @confirm="removeWhitelistStudent(record.id)"
                  >
                    <a-button danger type="text" size="small">
                      <template #icon><DeleteOutlined /></template>
                    </a-button>
                  </a-popconfirm>
                </template>
              </template>
            </a-table>
          </a-card>
        </div>
      </a-tab-pane>
    </a-tabs>

    <!-- Hộp thoại nhập danh sách lớp tín chỉ theo MSSV -->
    <a-modal
      v-model:open="showImportModal"
      title="Nhập danh sách lớp tín chỉ theo MSSV"
      :width="620"
      centered
      :ok-text="`Lưu ${parsedImportPreview.length} sinh viên vào lớp`"
      cancel-text="Hủy"
      :confirm-loading="importSubmitting"
      :ok-button-props="{ disabled: parsedImportPreview.length === 0 }"
      @ok="submitImportWhitelist"
    >
      <div class="flex flex-col gap-3.5 pt-1">
        <div class="flex items-center justify-between flex-wrap gap-2">
          <span class="text-xs font-bold text-zinc-700 uppercase tracking-wider">
            Dán danh sách sinh viên:
          </span>
          <a-button size="small" type="dashed" @click="loadSampleWhitelist">
            <template #icon><PlusOutlined /></template>
            Nạp danh sách mẫu nhanh
          </a-button>
        </div>

        <a-alert type="info" show-icon>
          <template #message>
            <div class="text-xs leading-relaxed">
              <strong>Cú pháp hỗ trợ:</strong> Mỗi sinh viên trên 1 dòng, định dạng:
              <code class="text-blue-700 font-mono">Mã_SV, Họ và Tên, Lớp_Sinh_Hoạt</code>
              (phân cách bằng dấu phẩy, dấu chấm phẩy hoặc phím Tab từ Excel).
            </div>
          </template>
        </a-alert>

        <a-textarea
          v-model:value="importRawText"
          :rows="8"
          class="font-mono text-xs"
          placeholder="Ví dụ:
B21DCCN001, Nguyễn Thị Mai, D21CQCN01-B
B21DCCN002, Lê Hoàng Nam, D21CQCN01-B
sv01, Sinh Viên Thử Nghiệm 1, Lớp CNTT
vanmanh, Nguyễn Văn Mạnh, D21CQCN02"
        />

        <div v-if="parsedImportPreview.length > 0" class="text-xs text-zinc-600 font-medium">
          Đã nhận diện: <strong class="text-emerald-600 font-bold">{{ parsedImportPreview.length }}</strong> sinh viên hợp lệ.
        </div>
      </div>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import {
  ArrowLeftOutlined,
  SyncOutlined,
  DownloadOutlined,
  BarChartOutlined,
  FundOutlined,
  TeamOutlined,
  FileTextOutlined,
  RedoOutlined,
  InfoCircleOutlined,
  CheckOutlined,
  LockOutlined,
  PlusOutlined,
  DeleteOutlined
} from '@ant-design/icons-vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import { Bar } from 'vue-chartjs'
import { isQuestionStandard, isQuestionAttention, getOptionPercent } from '../utils/examMetrics'
import {
  Chart as ChartJS,
  Title,
  Tooltip,
  Legend,
  BarElement,
  CategoryScale,
  LinearScale
} from 'chart.js'

ChartJS.register(Title, Tooltip, Legend, BarElement, CategoryScale, LinearScale)

const route = useRoute()
const toast = useToast()

const activeTab = ref<'grades' | 'psychometrics' | 'whitelist'>('grades')
const loading = ref(true)
const refreshing = ref(false)

const examTitle = ref('')
const accessCode = ref('')
const maxScore = ref(10)
const requireWhitelist = ref(false)

// Cấu hình phân trang tiếng Việt dùng chung cho bảng
const vietnamesePagination = {
  pageSize: 15,
  showSizeChanger: true,
  pageSizeOptions: ['10', '15', '30', '50'],
  showTotal: (total: number, range: [number, number]) => `Hiển thị ${range[0]}–${range[1]} / ${total} thí sinh`
}

// Tab 1: Bảng điểm & Phổ điểm
const leaderboard = ref<any[]>([])
const classStats = ref<any>(null)
const resettingStudentId = ref<number | null>(null)

const leaderboardWithRank = computed(() =>
  leaderboard.value.map((item, idx) => ({ ...item, _rank: idx + 1 }))
)

const leaderboardColumns = [
  { title: 'Thí sinh', key: 'student', width: 240 },
  { title: 'Điểm (Hệ 10)', key: 'score10', align: 'center' as const, width: 140 },
  { title: 'Xếp loại & GPA', key: 'grade', align: 'center' as const, width: 180 },
  { title: 'Kết quả', key: 'status', align: 'center' as const, width: 130 },
  { title: 'Thời gian', key: 'duration', align: 'center' as const, width: 110 },
  { title: 'Thao tác', key: 'actions', align: 'left' as const, width: 180 }
]

const whitelistColumns = [
  { title: 'STT', key: 'index', align: 'center' as const, width: 64 },
  { title: 'Mã SV / MSSV', key: 'studentCode', width: 130 },
  { title: 'Họ và tên', key: 'fullName', width: 180 },
  { title: 'Lớp sinh hoạt', key: 'classRoom', width: 140 },
  { title: 'Trạng thái ca thi', key: 'status', align: 'center' as const, width: 140 },
  { title: 'Điểm hệ 10', key: 'score10', align: 'center' as const, width: 100 },
  { title: 'Điểm chữ', key: 'letterGrade', align: 'center' as const, width: 90 },
  { title: 'Ảnh điểm danh', key: 'checkin', align: 'center' as const, width: 110 },
  { title: 'Thao tác', key: 'actions', align: 'left' as const, width: 80 }
]

// Tab 2: Phân tích câu hỏi CTT Kelley 27%
const itemAnalysisSummary = ref<any>(null)
const itemAnalysisQuestions = ref<any[]>([])
const itemFilter = ref<'all' | 'attention' | 'good' | 'inverted'>('all')
const showLegend = ref(false)

const itemStats = computed(() => {
  const list = itemAnalysisQuestions.value
  return {
    total: list.length,
    standard: list.filter(isQuestionStandard).length,
    attention: list.filter(isQuestionAttention).length,
    inverted: list.filter((q) => q.discriminationD < 0).length
  }
})

const itemFilterOptions = computed(() => {
  const opts = [
    { label: `Tất cả (${itemStats.value.total})`, value: 'all' },
    { label: `Cần lưu ý (${itemStats.value.attention})`, value: 'attention' },
    { label: `Đạt chuẩn (${itemStats.value.standard})`, value: 'good' }
  ]
  if (itemStats.value.inverted > 0) {
    opts.push({ label: `Đảo chiều (${itemStats.value.inverted})`, value: 'inverted' })
  }
  return opts
})

const filteredItemQuestions = computed(() => {
  const list = itemAnalysisQuestions.value
  if (itemFilter.value === 'inverted') return list.filter((q) => q.discriminationD < 0)
  if (itemFilter.value === 'attention') return list.filter(isQuestionAttention)
  if (itemFilter.value === 'good') return list.filter(isQuestionStandard)
  return list
})

// Tab 3: Danh sách lớp & Điểm danh
const whitelistStudents = ref<any[]>([])
const whitelistStats = ref<any>(null)
const showImportModal = ref(false)
const importRawText = ref('')
const importSubmitting = ref(false)

// Màu thẻ theo điểm chữ & chỉ số CTT
const getLetterGradeColor = (grade: string) => {
  switch (grade) {
    case 'A': return 'success'
    case 'B': return 'blue'
    case 'C': return 'warning'
    case 'D': return 'orange'
    default: return 'error'
  }
}

const getDifficultyTagColor = (p: number) => {
  if (p >= 0.85) return 'success'
  if (p >= 0.40) return 'blue'
  if (p >= 0.20) return 'warning'
  return 'error'
}

const getDiscriminationTagColor = (d: number) => {
  if (d >= 0.40) return 'success'
  if (d >= 0.30) return 'cyan'
  if (d >= 0.20) return 'warning'
  if (d >= 0) return 'default'
  return 'error'
}

// Biểu đồ phân bố điểm theo thang chữ (A, B, C, D, F)
const chartData = computed(() => {
  const counts = [
    classStats.value?.countA ?? 0,
    classStats.value?.countB ?? 0,
    classStats.value?.countC ?? 0,
    classStats.value?.countD ?? 0,
    classStats.value?.countF ?? 0
  ]

  return {
    labels: [
      'A (8.5 - 10) Giỏi',
      'B (7.0 - 8.4) Khá',
      'C (5.5 - 6.9) TB',
      'D (4.0 - 5.4) Đạt',
      'F (< 4.0) Học lại'
    ],
    datasets: [
      {
        label: 'Số lượng sinh viên',
        backgroundColor: ['#10b981', '#1677ff', '#f59e0b', '#f97316', '#ef4444'],
        borderRadius: 8,
        data: counts
      }
    ]
  }
})

const chartOptions = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: { display: false },
    tooltip: {
      callbacks: {
        label: (context: any) => ` ${context.raw} sinh viên`
      }
    }
  },
  scales: {
    y: {
      beginAtZero: true,
      ticks: { stepSize: 1, precision: 0 },
      grid: { color: '#f3f4f6' }
    },
    x: {
      grid: { display: false }
    }
  }
}

const formatDuration = (start: string, end: string) => {
  if (!start || !end) return '-'
  const diff = new Date(end).getTime() - new Date(start).getTime()
  const m = Math.floor(diff / 60000)
  const s = Math.floor((diff % 60000) / 1000)
  return `${m}p ${s}s`
}

// Xuất tệp Bảng điểm CSV/Excel chuẩn Bộ GD&ĐT
const exportToExcel = () => {
  if (!leaderboard.value || leaderboard.value.length === 0) {
    return toast.warning('Chưa có dữ liệu điểm để xuất!')
  }

  const headers = [
    'Hạng',
    'Mã SV / MSSV',
    'Họ và tên thí sinh',
    'Điểm gốc',
    'Thang điểm gốc',
    'Điểm thang 10',
    'Điểm Chữ',
    'GPA Thang 4',
    'Xếp loại',
    'Kết quả',
    'Trạng thái',
    'Thời gian làm bài',
    'Thời điểm nộp bài'
  ]

  const rows = leaderboard.value.map((s, idx) => [
    s.isBanned ? '-' : idx + 1,
    `"${s.studentCode || s.studentUsername || ''}"`,
    `"${s.studentName}"`,
    s.totalScore,
    maxScore.value,
    s.score10,
    `"${s.letterGrade}"`,
    s.gpa4,
    `"${s.classification}"`,
    `"${s.passStatus}"`,
    `"${s.isBanned || s.status === 'Banned' ? 'Đình chỉ thi' : 'Đã nộp bài'}"`,
    `"${formatDuration(s.startTime, s.submitTime)}"`,
    `"${s.submitTime ? new Date(s.submitTime).toLocaleString('vi-VN') : '-'}"`
  ])

  const csvContent = '\uFEFF' + [headers.join(','), ...rows.map(r => r.join(','))].join('\n')
  const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' })
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.setAttribute('href', url)
  link.setAttribute('download', `BangDiem_TinChi_${examTitle.value || 'BaiThi'}_${Date.now()}.csv`)
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  URL.revokeObjectURL(url)
  toast.success('Đã xuất bảng điểm tín chỉ đại học thành công!')
}

const resetStudentSession = async (student: any) => {
  if (!student?.studentId) return
  const name = student.studentName || student.studentCode || 'thí sinh này'

  resettingStudentId.value = student.studentId
  try {
    await api.post(`/ExamSession/reset/${route.params.id}?studentId=${student.studentId}`)
    toast.success(`Đã đặt lại phiên thi cho ${name}. Sinh viên có thể vào thi lại!`)
    await loadAllData()
  } catch (err: any) {
    const msg = err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
    toast.error('Không thể đặt lại phiên thi: ' + msg)
  } finally {
    resettingStudentId.value = null
  }
}

// Tải tất cả dữ liệu khảo thí
const loadAllData = async () => {
  const examId = route.params.id
  try {
    const lbRes = await api.get(`/Exam/${examId}/leaderboard`)
    examTitle.value = lbRes.data.examTitle
    maxScore.value = lbRes.data.maxScore || 10
    leaderboard.value = lbRes.data.leaderboard || []
    classStats.value = lbRes.data.classStats || null

    const examRes = await api.get(`/Exam/${examId}`)
    accessCode.value = examRes.data.accessCode || ''
    requireWhitelist.value = examRes.data.requireWhitelist || false

    const iaRes = await api.get(`/Exam/${examId}/item-analysis`)
    itemAnalysisSummary.value = iaRes.data.classSummary || null
    itemAnalysisQuestions.value = iaRes.data.questions || []

    const wlRes = await api.get(`/Exam/${examId}/whitelist`)
    whitelistStudents.value = wlRes.data.students || []
    whitelistStats.value = wlRes.data.stats || null
    if (wlRes.data.requireWhitelist !== undefined) {
      requireWhitelist.value = wlRes.data.requireWhitelist
    }
  } catch (err: any) {
    toast.error(err.response?.data?.message || 'Không thể tải dữ liệu khảo thí')
  }
}

const refreshData = async () => {
  refreshing.value = true
  await loadAllData()
  refreshing.value = false
  toast.info('Đã làm mới dữ liệu mới nhất!')
}

const toggleWhitelistMode = async () => {
  const examId = route.params.id
  try {
    const res = await api.post(`/Exam/${examId}/whitelist/toggle`)
    requireWhitelist.value = res.data.requireWhitelist
    toast.success(res.data.message)
  } catch (err: any) {
    toast.error('Không thể thay đổi chế độ bảo mật: ' + (err.response?.data?.message || err.message))
  }
}

const parsedImportPreview = computed(() => {
  if (!importRawText.value.trim()) return []
  const lines = importRawText.value.split('\n')
  const results: any[] = []

  for (const line of lines) {
    const trimmed = line.trim()
    if (!trimmed) continue

    const parts = trimmed.split(/[\t,;]+/).map(p => p.trim()).filter(Boolean)
    if (parts.length >= 2) {
      results.push({
        studentCode: parts[0],
        fullName: parts[1],
        classRoom: parts[2] || '',
        notes: parts[3] || ''
      })
    } else if (parts.length === 1 && parts[0]) {
      results.push({
        studentCode: parts[0],
        fullName: parts[0],
        classRoom: '',
        notes: ''
      })
    }
  }
  return results
})

const openImportModal = () => {
  importRawText.value = ''
  showImportModal.value = true
}

const loadSampleWhitelist = () => {
  importRawText.value = `B21DCCN001, Nguyễn Thị Mai, D21CQCN01-B
B21DCCN002, Lê Hoàng Nam, D21CQCN01-B
B21DCCN003, Vũ Đức Anh, D21CQCN02
vanmanh, Nguyễn Văn Mạnh, D21CQCN01
student1, Thí Sinh Mẫu 1, Lớp CNTT
sv01, Sinh Viên Thử Nghiệm, Lớp KTPM`
}

const submitImportWhitelist = async () => {
  if (parsedImportPreview.value.length === 0) {
    return toast.warning('Chưa có thông tin sinh viên hợp lệ!')
  }

  importSubmitting.value = true
  const examId = route.params.id
  try {
    const res = await api.post(`/Exam/${examId}/whitelist/import`, {
      students: parsedImportPreview.value
    })
    toast.success(res.data.message)
    showImportModal.value = false
    await loadAllData()
  } catch (err: any) {
    toast.error('Lỗi khi nhập danh sách: ' + (err.response?.data?.message || err.message))
  } finally {
    importSubmitting.value = false
  }
}

const removeWhitelistStudent = async (studentId: number) => {
  const examId = route.params.id
  try {
    await api.delete(`/Exam/${examId}/whitelist/${studentId}`)
    toast.success('Đã xóa sinh viên khỏi danh sách')
    await loadAllData()
  } catch (err: any) {
    toast.error('Lỗi khi xóa sinh viên')
  }
}

const clearWhitelistConfirm = async () => {
  const examId = route.params.id
  try {
    await api.delete(`/Exam/${examId}/whitelist/clear`)
    toast.success('Đã xóa toàn bộ danh sách lớp')
    await loadAllData()
  } catch (err: any) {
    toast.error('Lỗi khi dọn dẹp danh sách')
  }
}

onMounted(async () => {
  loading.value = true
  await loadAllData()
  loading.value = false
})
</script>
