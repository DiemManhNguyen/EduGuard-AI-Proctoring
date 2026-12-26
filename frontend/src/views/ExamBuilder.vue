<template>
  <div class="max-w-5xl mx-auto flex flex-col gap-5 pb-10">
    <!-- 1. Tiêu đề trang -->
    <div class="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
      <div class="min-w-0">
        <div class="flex items-center gap-2 flex-wrap">
          <h1 class="text-2xl font-semibold text-[#1f2937] tracking-tight leading-tight m-0">
            {{ isEditMode ? 'Chỉnh sửa đề thi' : 'Soạn đề thi mới' }}
          </h1>
          <a-tag v-if="isEditMode" color="blue">Mã #{{ editId }}</a-tag>
        </div>
        <p class="text-sm text-[#6b7280] mt-1 mb-0">
          {{ isEditMode ? 'Cập nhật cấu hình khung giờ, quy tắc chống gian lận và ngân hàng câu hỏi.' : 'Thiết lập khung giờ ca thi, cơ chế xáo trộn đề và nhập câu hỏi trắc nghiệm.' }}
        </p>
      </div>

      <a-button @click="router.push('/teacher')">
        <template #icon><ArrowLeftOutlined /></template>
        Quay lại
      </a-button>
    </div>

    <!-- Trạng thái tải dữ liệu khi chỉnh sửa -->
    <a-card v-if="isLoadingExam" :bordered="false" class="shadow-xs text-center py-12">
      <a-spin size="large" tip="Đang nạp cấu hình đề thi và ngân hàng câu hỏi..." />
    </a-card>

    <template v-else>
      <!-- PHẦN 01: CẤU HÌNH CA THI -->
      <a-card :bordered="true" class="rounded-lg shadow-xs">
        <template #title>
          <a-space>
            <a-tag color="blue" class="!m-0">01</a-tag>
            <span>Cấu hình ca thi, khung giờ và xáo trộn đề</span>
          </a-space>
        </template>

        <a-form layout="vertical" :required-mark="false" class="exam-builder-form">
          <a-row :gutter="[16, 4]">
            <a-col :xs="24" :md="16">
              <a-form-item label="Tên kỳ thi / Học phần" required>
                <a-input
                  v-model:value="exam.title"
                  placeholder="VD: Kiểm tra Giữa kỳ Mạng Máy Tính..."
                />
              </a-form-item>
            </a-col>
            <a-col :xs="24" :md="8">
              <a-form-item label="Thời lượng làm bài (phút)" required>
                <a-input-number
                  v-model:value="exam.durationMinutes"
                  :min="1"
                  :max="300"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>

          <a-divider class="!my-4" />

          <a-row :gutter="[16, 4]">
            <a-col :xs="24" :md="8">
              <a-form-item
                label="Giờ mở ca thi"
                extra="Hệ thống mở cổng cho thí sinh bắt đầu vào phòng thi."
              >
                <a-input v-model:value="exam.startTime" type="datetime-local" />
              </a-form-item>
            </a-col>

            <a-col :xs="24" :md="8">
              <a-form-item
                label="Giờ đóng ca thi"
                extra="Đóng toàn bộ ca thi, mọi thí sinh đều bị thu bài."
              >
                <a-input v-model:value="exam.endTime" type="datetime-local" />
              </a-form-item>
            </a-col>

            <a-col :xs="24" :md="8">
              <a-form-item
                label="Vào trễ tối đa (0 = Tự do)"
                extra="Đặt 0 để mở tự do, đặt 15 nếu là ca thi tập trung cố định."
              >
                <a-input-number
                  v-model:value="exam.lateToleranceMinutes"
                  :min="0"
                  :max="120"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>

          <a-divider class="!my-4" />

          <a-row :gutter="[16, 16]">
            <a-col :xs="24" :md="12">
              <div class="p-3.5 rounded-lg border border-[#e5e7eb] bg-[#fafafa] flex items-start justify-between gap-3 h-full">
                <div>
                  <div class="text-sm font-medium text-[#1f2937]">Xáo trộn thứ tự câu hỏi ngẫu nhiên</div>
                  <div class="text-xs text-[#6b7280] mt-1 leading-relaxed">
                    Mỗi sinh viên nhận một mã đề với thứ tự câu hỏi khác nhau hoàn toàn.
                  </div>
                </div>
                <a-switch v-model:checked="exam.shuffleQuestions" />
              </div>
            </a-col>

            <a-col :xs="24" :md="12">
              <div class="p-3.5 rounded-lg border border-[#e5e7eb] bg-[#fafafa] flex items-start justify-between gap-3 h-full">
                <div>
                  <div class="text-sm font-medium text-[#1f2937]">Xáo trộn các đáp án A, B, C, D</div>
                  <div class="text-xs text-[#6b7280] mt-1 leading-relaxed">
                    Thứ tự các lựa chọn trong mỗi câu được hoán vị để chống nhìn trộm bài.
                  </div>
                </div>
                <a-switch v-model:checked="exam.shuffleOptions" />
              </div>
            </a-col>

            <a-col :xs="24" :md="12">
              <a-form-item
                label="Lớp học phần áp dụng (tùy chọn)"
                extra="Nếu chọn lớp, mọi sinh viên thuộc lớp đó tự động thấy đề thi."
                class="!mb-0"
              >
                <a-select
                  v-model:value="exam.courseClassId"
                  :options="courseClassOptions"
                  show-search
                  option-filter-prop="label"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>

            <a-col :xs="24" :md="12">
              <div class="p-3.5 rounded-lg border border-[#e5e7eb] bg-[#fafafa] flex items-start justify-between gap-3 h-full">
                <div>
                  <div class="text-sm font-medium text-[#1f2937]">Khóa phòng theo danh sách lớp tín chỉ</div>
                  <div class="text-xs text-[#6b7280] mt-1 leading-relaxed">
                    Chỉ sinh viên có trong danh sách MSSV được cấp phép mới được vào thi.
                  </div>
                </div>
                <a-switch v-model:checked="exam.requireWhitelist" />
              </div>
            </a-col>

            <a-col :xs="24" :md="12">
              <div class="p-3.5 rounded-lg border border-[#e5e7eb] bg-[#fafafa] flex items-start justify-between gap-3 h-full">
                <div>
                  <div class="text-sm font-medium text-[#1f2937]">Giám sát AI (Camera, Toàn màn hình, Âm thanh)</div>
                  <div class="text-xs text-[#6b7280] mt-1 leading-relaxed">
                    Tắt nếu là bài ôn tập / tự luyện không cần bật camera và khóa màn hình.
                  </div>
                </div>
                <a-switch v-model:checked="exam.requireAiProctoring" />
              </div>
            </a-col>

            <a-col :xs="24" :md="12">
              <a-form-item
                label="Ngưỡng vi phạm tối đa trước khi tự thu bài"
                extra="0 = Chỉ ghi nhận (không tự thu bài), từ 1 đến 20 lần."
                class="!mb-0"
              >
                <a-input-number
                  v-model:value="exam.maxViolations"
                  :min="0"
                  :max="20"
                  :disabled="!exam.requireAiProctoring"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </a-form>
      </a-card>

      <!-- PHẦN 02: DANH SÁCH CÂU HỎI -->
      <a-card :bordered="true" class="rounded-lg shadow-xs">
        <template #title>
          <a-space>
            <a-tag color="blue" class="!m-0">02</a-tag>
            <span>Danh sách câu hỏi ({{ questions.length }})</span>
          </a-space>
        </template>

        <template v-if="!isQuestionsLocked" #extra>
          <a-button size="small" type="primary" @click="addEmptyQuestion">
            <template #icon><PlusOutlined /></template>
            Thêm 1 câu
          </a-button>
        </template>

        <!-- Thanh công cụ nhập câu hỏi nhanh (tách riêng để không đè lên tiêu đề thẻ) -->
        <div
          v-if="!isQuestionsLocked"
          class="flex flex-wrap items-center justify-between gap-2 pb-4 mb-4 border-b border-[#f0f0f0]"
        >
          <span class="text-xs text-[#8c8c8c]">
            Nhập nhanh từ tệp hoặc lấy từ ngân hàng câu hỏi:
          </span>
          <a-space wrap :size="8">
            <input
              ref="excelInputRef"
              type="file"
              accept=".xlsx, .xls, .csv"
              class="hidden"
              @change="handleExcelUpload"
            />
            <a-dropdown placement="bottomLeft" :trigger="['click']">
              <a-button
                size="small"
                class="!border-[#52c41a] !text-[#135200] !bg-[#f6ffed] hover:!bg-[#d9f7be]/75 font-medium"
              >
                <template #icon><FileExcelFilled style="color: #1d6f42" /></template>
                Nhập Excel
                <DownOutlined class="text-[10px] ml-1" />
              </a-button>
              <template #overlay>
                <a-menu>
                  <a-menu-item key="upload-excel" @click="triggerExcelUpload">
                    <template #icon><UploadOutlined style="color: #1d6f42" /></template>
                    <span>Chọn tệp Excel tải lên (.xlsx, .csv)</span>
                  </a-menu-item>
                  <a-menu-item key="download-template" @click="downloadTemplate">
                    <template #icon><DownloadOutlined style="color: #595959" /></template>
                    <span>Tải tệp Excel mẫu</span>
                  </a-menu-item>
                </a-menu>
              </template>
            </a-dropdown>
            <a-button
              size="small"
              class="!border-[#91caff] !text-[#0958d9] !bg-[#e6f4ff]/70 hover:!bg-[#e6f4ff] hover:!border-[#1677ff] font-medium"
              @click="openWordImportModal"
            >
              <template #icon><FileWordFilled style="color: #185abd" /></template>
              Nhập từ Word / Dán văn bản
            </a-button>
            <a-button
              size="small"
              class="!border-[#d3adf7] !text-[#531dab] !bg-[#f9f0ff] hover:!bg-[#efdbff]/70 hover:!border-[#722ed1] font-medium"
              @click="openMatrixModal"
            >
              <template #icon><AppstoreOutlined style="color: #722ed1" /></template>
              Sinh đề theo ma trận
            </a-button>
          </a-space>
        </div>

        <a-alert
          v-if="isQuestionsLocked"
          type="warning"
          show-icon
          class="mb-4"
          :message="`Đề thi đã phát sinh ${sessionCount} lượt thí sinh làm bài nên danh sách câu hỏi đã được khóa để đảm bảo công bằng.`"
          description="Bạn vẫn có thể chỉnh sửa tên kỳ thi, thời lượng, khung giờ và chế độ khóa danh sách lớp."
        />

        <div class="flex flex-col gap-4">
          <a-card
            v-for="(q, index) in questions"
            :key="index"
            size="small"
            :title="`Câu hỏi ${index + 1}`"
            class="rounded-lg border-[#e5e7eb]"
          >
            <template v-if="!isQuestionsLocked" #extra>
              <div class="flex items-center gap-1">
                <a-button
                  size="small"
                  type="text"
                  class="!text-[#1677ff] hover:!bg-[#e6f4ff]"
                  :loading="uploadingQuestionIndex === index"
                  @click="triggerQuestionImageInput(index)"
                >
                  <template #icon><PictureOutlined style="color: #1677ff" /></template>
                  {{ q.imageUrl ? 'Đổi ảnh' : 'Thêm ảnh' }}
                </a-button>
                <a-divider type="vertical" class="!mx-0.5" />
                <a-button size="small" danger type="text" @click="removeQuestion(index)">
                  <template #icon><DeleteOutlined /></template>
                  Xóa câu
                </a-button>
              </div>
            </template>

            <div class="flex flex-col gap-3">
              <a-textarea
                v-model:value="q.content"
                :disabled="isQuestionsLocked"
                :rows="2"
                placeholder="Nhập nội dung câu hỏi trắc nghiệm..."
              />

              <!-- Input tải ảnh ẩn -->
              <input
                v-if="!isQuestionsLocked"
                :id="`question-img-input-${index}`"
                type="file"
                accept="image/*"
                style="display: none"
                @change="handleQuestionImageUpload(index, $event)"
              />

              <!-- Xem trước ảnh minh họa (chỉ hiển thị khi câu hỏi có ảnh) -->
              <div
                v-if="q.imageUrl"
                class="flex flex-wrap items-center justify-between gap-3 p-2.5 rounded-lg bg-[#fafafa] border border-[#e5e7eb]"
              >
                <img
                  :src="resolveMediaUrl(q.imageUrl)"
                  alt="Ảnh minh họa câu hỏi"
                  class="max-h-40 rounded-md border border-[#e5e7eb] bg-white object-contain p-1"
                />
                <a-space v-if="!isQuestionsLocked" :size="8">
                  <a-button
                    size="small"
                    :loading="uploadingQuestionIndex === index"
                    @click="triggerQuestionImageInput(index)"
                  >
                    <template #icon><PictureOutlined /></template>
                    Đổi ảnh
                  </a-button>
                  <a-button size="small" danger @click="q.imageUrl = ''">
                    <template #icon><DeleteOutlined /></template>
                    Xóa ảnh
                  </a-button>
                </a-space>
              </div>

              <!-- 4 Đáp án A/B/C/D -->
              <a-radio-group v-model:value="q.correctAnswer" :disabled="isQuestionsLocked" class="w-full">
                <a-row :gutter="[12, 12]">
                  <a-col v-for="opt in (['A', 'B', 'C', 'D'] as const)" :key="opt" :xs="24" :md="12">
                    <div
                      class="flex items-center gap-1.5 px-2.5 py-2 rounded-lg border transition-colors"
                      :class="q.correctAnswer === opt
                        ? 'border-[#1677ff] bg-[#e6f4ff]'
                        : 'border-[#d9d9d9] bg-[#f8fafc]'"
                    >
                      <a-radio :value="opt" class="!mr-0 shrink-0">
                        <a-tag :color="q.correctAnswer === opt ? 'blue' : 'default'" class="!m-0 font-mono font-semibold">
                          {{ opt }}
                        </a-tag>
                      </a-radio>
                      <a-input
                        v-model:value="q[`opt${opt}`]"
                        :disabled="isQuestionsLocked"
                        :bordered="false"
                        size="small"
                        class="flex-1 !px-1"
                        :placeholder="`Nội dung đáp án ${opt}`"
                      />
                    </div>
                  </a-col>
                </a-row>
              </a-radio-group>
            </div>
          </a-card>
        </div>
      </a-card>

      <!-- Nút lưu / xuất bản -->
      <div>
        <a-button
          type="primary"
          size="large"
          block
          :loading="isSaving"
          :disabled="isLoadingExam"
          @click="saveExam"
        >
          <template #icon><SaveOutlined /></template>
          {{
            isSaving
              ? (isEditMode ? 'Đang lưu cập nhật...' : 'Đang xuất bản đề thi...')
              : (isEditMode
                ? (isQuestionsLocked ? 'Lưu cấu hình ca thi (câu hỏi đã khóa)' : `Lưu cập nhật đề thi (${questions.length} câu hỏi)`)
                : `Xuất bản đề thi (${questions.length} câu hỏi)`)
          }}
        </a-button>
      </div>
    </template>

    <!-- MODAL 1: NHẬP NHANH TỪ VĂN BẢN WORD -->
    <a-modal
      v-model:open="showWordModal"
      title="Bóc tách đề thi từ Word / Văn bản"
      width="740px"
      centered
      :ok-text="`Chèn ${parsedQuestionsPreview.length} câu hỏi vào đề`"
      cancel-text="Hủy"
      :ok-button-props="{ disabled: parsedQuestionsPreview.length === 0 }"
      @ok="applyParsedQuestions"
    >
      <div class="space-y-3 mt-2">
        <div class="flex items-center justify-between gap-2 flex-wrap text-xs">
          <span class="text-[#6b7280]">
            Cú pháp hỗ trợ: <code class="bg-[#f5f5f5] px-1.5 py-0.5 rounded">Câu 1: ... A. ... B. ... Đáp án: A</code>
          </span>
          <a-button type="link" size="small" @click="loadSampleWordText">
            Nạp mẫu đề thử nghiệm
          </a-button>
        </div>

        <a-textarea
          v-model:value="wordRawText"
          :rows="8"
          class="font-mono text-xs"
          placeholder="Dán nội dung đề thi vào đây... Ví dụ:&#10;Câu 1: Thủ đô của Việt Nam là gì?&#10;A. Hà Nội&#10;B. TP. Hồ Chí Minh&#10;C. Đà Nẵng&#10;D. Cần Thơ&#10;Đáp án: A"
          @change="parseWordText"
        />

        <div>
          <div class="text-xs font-semibold text-[#1f2937] mb-2">
            Bản xem trước nhận diện:
            <a-tag color="blue" class="ml-1">{{ parsedQuestionsPreview.length }} câu hỏi hợp lệ</a-tag>
          </div>

          <a-empty
            v-if="parsedQuestionsPreview.length === 0"
            description='Chưa nhận diện được câu hỏi nào. Hãy dán đề thi theo mẫu hoặc bấm "Nạp mẫu đề thử nghiệm".'
          />

          <div v-else class="max-h-52 overflow-y-auto space-y-2 border border-[#f0f0f0] rounded-lg p-3 bg-[#fafafa]">
            <div
              v-for="(pq, pidx) in parsedQuestionsPreview"
              :key="pidx"
              class="p-2.5 bg-white rounded-md border border-[#f0f0f0] text-xs space-y-1"
            >
              <div class="font-semibold text-[#1f2937]">Câu {{ pidx + 1 }}: {{ pq.content }}</div>
              <div class="grid grid-cols-2 gap-1 text-[#6b7280]">
                <span :class="pq.correctAnswer === 'A' ? 'font-semibold text-[#52c41a]' : ''">A. {{ pq.optA }}</span>
                <span :class="pq.correctAnswer === 'B' ? 'font-semibold text-[#52c41a]' : ''">B. {{ pq.optB }}</span>
                <span :class="pq.correctAnswer === 'C' ? 'font-semibold text-[#52c41a]' : ''">C. {{ pq.optC }}</span>
                <span :class="pq.correctAnswer === 'D' ? 'font-semibold text-[#52c41a]' : ''">D. {{ pq.optD }}</span>
              </div>
              <div>
                <a-tag color="success" class="m-0">Đáp án đúng: {{ pq.correctAnswer }}</a-tag>
              </div>
            </div>
          </div>
        </div>
      </div>
    </a-modal>

    <!-- MODAL 2: SINH ĐỀ THEO MA TRẬN -->
    <a-modal
      v-model:open="showMatrixModal"
      title="Sinh đề theo ma trận từ ngân hàng câu hỏi"
      width="620px"
      centered
      :ok-text="`Sinh ${totalMatrixRequested} câu vào đề`"
      cancel-text="Hủy"
      :confirm-loading="isGeneratingMatrix"
      :ok-button-props="{ disabled: isLoadingBank || totalMatrixRequested <= 0 }"
      @ok="generateFromMatrix"
    >
      <a-spin :spinning="isLoadingBank" tip="Đang tải dữ liệu ngân hàng câu hỏi...">
        <a-form layout="vertical" :required-mark="false" class="exam-builder-form mt-4">
          <a-row :gutter="16">
            <a-col :xs="24" :sm="12">
              <a-form-item label="Môn học / Học phần (tùy chọn)">
                <a-select
                  v-model:value="matrixForm.subject"
                  :options="matrixSubjectOptions"
                  show-search
                  option-filter-prop="label"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :xs="24" :sm="12">
              <a-form-item label="Chủ đề / Chương (tùy chọn)">
                <a-input
                  v-model:value="matrixForm.topic"
                  placeholder="VD: Chương 1, OSI..."
                />
              </a-form-item>
            </a-col>
          </a-row>

          <a-alert type="info" show-icon style="margin-bottom: 18px">
            <template #message>
              <div class="flex flex-wrap items-center justify-between gap-2">
                <span class="font-medium">Kho câu hỏi phù hợp ({{ availableMatrixStats.total }} câu):</span>
                <a-space :size="6">
                  <a-tag color="green" class="!m-0">Dễ: {{ availableMatrixStats.easy }}</a-tag>
                  <a-tag color="orange" class="!m-0">Trung bình: {{ availableMatrixStats.medium }}</a-tag>
                  <a-tag color="red" class="!m-0">Khó: {{ availableMatrixStats.hard }}</a-tag>
                </a-space>
              </div>
            </template>
          </a-alert>

          <a-row :gutter="16">
            <a-col :xs="24" :sm="8">
              <a-form-item label="Số câu Dễ" :extra="`Tối đa ${availableMatrixStats.easy} câu`" class="!mb-4">
                <a-input-number
                  v-model:value="matrixForm.easyCount"
                  :min="0"
                  :max="availableMatrixStats.easy"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :xs="24" :sm="8">
              <a-form-item label="Số câu Trung bình" :extra="`Tối đa ${availableMatrixStats.medium} câu`" class="!mb-4">
                <a-input-number
                  v-model:value="matrixForm.mediumCount"
                  :min="0"
                  :max="availableMatrixStats.medium"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :xs="24" :sm="8">
              <a-form-item label="Số câu Khó" :extra="`Tối đa ${availableMatrixStats.hard} câu`" class="!mb-4">
                <a-input-number
                  v-model:value="matrixForm.hardCount"
                  :min="0"
                  :max="availableMatrixStats.hard"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>

          <div class="px-3.5 py-2.5 rounded-lg bg-[#fafafa] border border-[#f0f0f0] flex items-center justify-between text-xs sm:text-sm text-[#595959]">
            <span>Tổng số câu sẽ thêm vào đề thi:</span>
            <a-tag color="blue" class="!m-0 font-semibold text-sm px-2.5 py-0.5 num">
              {{ totalMatrixRequested }} câu
            </a-tag>
          </div>
        </a-form>
      </a-spin>
    </a-modal>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  ArrowLeftOutlined,
  FileExcelFilled,
  FileWordFilled,
  UploadOutlined,
  DownloadOutlined,
  DownOutlined,
  AppstoreOutlined,
  PlusOutlined,
  DeleteOutlined,
  PictureOutlined,
  SaveOutlined
} from '@ant-design/icons-vue'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import { parseWordText as parseQuestionText, type QuestionForm } from '../utils/questionParser'

const router = useRouter()
const route = useRoute()
const toast = useToast()

const isSaving = ref(false)
const isLoadingExam = ref(false)
const sessionCount = ref(0)
const uploadingQuestionIndex = ref<number | null>(null)
const courseClasses = ref<any[]>([])

const courseClassOptions = computed(() => [
  { value: null, label: 'Không gắn lớp cố định (Dùng mã phòng / danh sách riêng)' },
  ...courseClasses.value.map(cls => ({
    value: cls.id,
    label: `${cls.code} — ${cls.name}${cls.semester ? ` (${cls.semester})` : ''}`
  }))
])

const editId = computed(() => {
  const q = route.query.edit
  return q ? Number(q) : null
})
const isEditMode = computed(() => !!editId.value && !isNaN(editId.value))
const isQuestionsLocked = computed(() => isEditMode.value && sessionCount.value > 0)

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
  requireWhitelist: false,
  maxViolations: 3,
  requireAiProctoring: true,
  courseClassId: null as number | null
})

const questions = ref<QuestionForm[]>([
  { content: '', optA: '', optB: '', optC: '', optD: '', correctAnswer: 'A', imageUrl: '' }
])

const addEmptyQuestion = () => {
  questions.value.push({ content: '', optA: '', optB: '', optC: '', optD: '', correctAnswer: 'A', imageUrl: '' })
}

const triggerQuestionImageInput = (index: number) => {
  const el = document.getElementById(`question-img-input-${index}`) as HTMLInputElement | null
  el?.click()
}

const handleQuestionImageUpload = async (index: number, event: Event) => {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return

  uploadingQuestionIndex.value = index
  try {
    const formData = new FormData()
    formData.append('file', file)
    const res = await api.post('/Question/upload-image', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
    questions.value[index].imageUrl = res.data.imageUrl || res.data.ImageUrl || ''
    toast.success(`Đã tải ảnh minh họa cho Câu ${index + 1}`)
  } catch (err: any) {
    const msg = err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
    toast.error('Lỗi tải ảnh câu hỏi: ' + msg)
  } finally {
    uploadingQuestionIndex.value = null
    input.value = ''
  }
}

const removeQuestion = (idx: number) => {
  if (questions.value.length === 1) return toast.warning('Phải có ít nhất 1 câu hỏi!')
  questions.value.splice(idx, 1)
}

const parseBackendQuestion = (q: any, includeId = false): QuestionForm => {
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
      if (ans === optA.toUpperCase() || ans === String(opts[0] || '').trim().toUpperCase()) ans = 'A'
      else if (ans === optB.toUpperCase() || ans === String(opts[1] || '').trim().toUpperCase()) ans = 'B'
      else if (ans === optC.toUpperCase() || ans === String(opts[2] || '').trim().toUpperCase()) ans = 'C'
      else if (ans === optD.toUpperCase() || ans === String(opts[3] || '').trim().toUpperCase()) ans = 'D'
    }
  }

  const mapped: QuestionForm = {
    content: q.content || '',
    optA,
    optB,
    optC,
    optD,
    correctAnswer: ans,
    imageUrl: q.imageUrl || ''
  }
  if (includeId && q.id !== undefined) {
    ;(mapped as any).id = q.id
  }
  return mapped
}

const loadExistingExam = async () => {
  if (!editId.value) return
  isLoadingExam.value = true
  try {
    const res = await api.get(`/Exam/${editId.value}`)
    const data = res.data
    if (!data) throw new Error('Không tìm thấy dữ liệu đề thi')

    sessionCount.value = Number(data.sessionCount || 0)
    exam.value.title = data.title || ''
    exam.value.durationMinutes = data.durationMinutes || 60
    if (data.startTime) exam.value.startTime = toLocalDatetimeInput(new Date(data.startTime))
    if (data.endTime) exam.value.endTime = toLocalDatetimeInput(new Date(data.endTime))
    exam.value.lateToleranceMinutes = data.lateToleranceMinutes ?? 0
    exam.value.shuffleQuestions = data.shuffleQuestions ?? true
    exam.value.shuffleOptions = data.shuffleOptions ?? true
    exam.value.requireWhitelist = data.requireWhitelist ?? false
    exam.value.maxViolations = data.maxViolations ?? 3
    exam.value.requireAiProctoring = data.requireAiProctoring ?? true
    exam.value.courseClassId = data.courseClassId ?? null

    if (data.questions && data.questions.length > 0) {
      questions.value = data.questions.map((q: any) => parseBackendQuestion(q, true))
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

const fetchCourseClasses = async () => {
  try {
    const res = await api.get('/CourseClass')
    courseClasses.value = (res.data || []).filter((c: any) => !c.isArchived)
  } catch {
    courseClasses.value = []
  }
}

onMounted(async () => {
  await fetchCourseClasses()
  if (isEditMode.value) {
    loadExistingExam()
  } else if (route.query.classId) {
    const cid = Number(route.query.classId)
    if (!isNaN(cid) && cid > 0) {
      exam.value.courseClassId = cid
    }
  }
})

// 1. Nhập Excel
const excelInputRef = ref<HTMLInputElement | null>(null)

const triggerExcelUpload = () => {
  excelInputRef.value?.click()
}

const downloadTemplate = async () => {
  const XLSX = await import('xlsx')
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
  reader.onload = async (e) => {
    try {
      const XLSX = await import('xlsx')
      const data = new Uint8Array(e.target?.result as ArrayBuffer)
      const workbook = XLSX.read(data, { type: 'array' })
      const firstSheet = workbook.Sheets[workbook.SheetNames[0]]
      const rows = XLSX.utils.sheet_to_json(firstSheet, { header: 1 })

      let importedCount = 0
      const newQuestions: QuestionForm[] = []

      for (let i = 1; i < rows.length; i++) {
        const row = rows[i] as any[]
        if (!row || row.length < 6 || !row[0]) continue

        const rawAns = String(row[5] || 'A').trim().toUpperCase().replace(/[^A-D]/g, '')
        const normalizedAns = ['A', 'B', 'C', 'D'].includes(rawAns.charAt(0)) ? rawAns.charAt(0) : 'A'

        newQuestions.push({
          content: String(row[0] || '').trim(),
          optA: String(row[1] || '').trim(),
          optB: String(row[2] || '').trim(),
          optC: String(row[3] || '').trim(),
          optD: String(row[4] || '').trim(),
          correctAnswer: normalizedAns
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

// 2. Nhập nhanh từ văn bản Word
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

const parseWordText = () => {
  parsedQuestionsPreview.value = parseQuestionText(wordRawText.value)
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

// 3. Sinh đề theo Ma trận từ Ngân hàng câu hỏi
const showMatrixModal = ref(false)
const isLoadingBank = ref(false)
const isGeneratingMatrix = ref(false)
const bankSubjects = ref<string[]>([])
const bankItems = ref<any[]>([])
const matrixForm = ref({
  subject: '',
  topic: '',
  easyCount: 0,
  mediumCount: 0,
  hardCount: 0
})

const matrixSubjectOptions = computed(() => [
  { value: '', label: 'Tất cả môn học' },
  ...bankSubjects.value.map(s => ({ value: s, label: s }))
])

const availableMatrixStats = computed(() => {
  const subjFilter = matrixForm.value.subject.trim().toLowerCase()
  const topicFilter = matrixForm.value.topic.trim().toLowerCase()
  let easy = 0
  let medium = 0
  let hard = 0

  for (const item of bankItems.value) {
    if (subjFilter && String(item.subject || '').trim().toLowerCase() !== subjFilter) continue
    if (topicFilter && !String(item.topic || '').toLowerCase().includes(topicFilter)) continue

    const diff = String(item.difficulty || '').trim().toLowerCase()
    if (diff === 'easy') easy++
    else if (diff === 'medium') medium++
    else if (diff === 'hard') hard++
  }

  return { easy, medium, hard, total: easy + medium + hard }
})

const totalMatrixRequested = computed(() => {
  const e = Math.max(0, Number(matrixForm.value.easyCount) || 0)
  const m = Math.max(0, Number(matrixForm.value.mediumCount) || 0)
  const h = Math.max(0, Number(matrixForm.value.hardCount) || 0)
  return e + m + h
})

const openMatrixModal = async () => {
  showMatrixModal.value = true
  isLoadingBank.value = true
  try {
    const res = await api.get('/QuestionBank')
    const data = res.data || {}
    bankItems.value = Array.isArray(data.items) ? data.items : []
    bankSubjects.value = Array.isArray(data.subjects) ? data.subjects : []
  } catch (err: any) {
    const msg = err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
    toast.error('Không thể tải ngân hàng câu hỏi: ' + msg)
  } finally {
    isLoadingBank.value = false
  }
}

const generateFromMatrix = async () => {
  const easyCount = Math.max(0, Math.floor(Number(matrixForm.value.easyCount) || 0))
  const mediumCount = Math.max(0, Math.floor(Number(matrixForm.value.mediumCount) || 0))
  const hardCount = Math.max(0, Math.floor(Number(matrixForm.value.hardCount) || 0))

  if (easyCount + mediumCount + hardCount <= 0) {
    return toast.warning('Vui lòng nhập ít nhất 1 câu hỏi cần sinh!')
  }

  isGeneratingMatrix.value = true
  try {
    const res = await api.post('/QuestionBank/generate-matrix', {
      subject: matrixForm.value.subject.trim() || null,
      topic: matrixForm.value.topic.trim() || null,
      easyCount,
      mediumCount,
      hardCount
    })
    const returnedQuestions = Array.isArray(res.data?.questions) ? res.data.questions : []
    if (returnedQuestions.length === 0) {
      toast.warning('Không có câu hỏi nào được sinh từ ma trận.')
      return
    }

    const mapped = returnedQuestions.map((q: any) => parseBackendQuestion(q, false))
    if (questions.value.length === 1 && !questions.value[0].content) {
      questions.value = mapped
    } else {
      questions.value.push(...mapped)
    }

    toast.success(`Đã sinh và chèn thành công ${mapped.length} câu hỏi theo ma trận!`)
    showMatrixModal.value = false
  } catch (err: any) {
    const msg = err.response?.data?.message || (typeof err.response?.data === 'string' ? err.response.data : err.message)
    toast.error('Lỗi sinh đề theo ma trận: ' + msg)
  } finally {
    isGeneratingMatrix.value = false
  }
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

  if (!isQuestionsLocked.value) {
    for (let i = 0; i < questions.value.length; i++) {
      const q = questions.value[i]
      if (!q.content || !q.optA || !q.optB) {
        return toast.error(`Câu hỏi ${i + 1} chưa điền đủ nội dung!`)
      }
    }
  }

  isSaving.value = true
  const clampedMaxViolations = Math.min(20, Math.max(0, Number(exam.value.maxViolations ?? 3)))
  try {
    if (isEditMode.value) {
      const updatePayload: Record<string, any> = {
        title: exam.value.title,
        description: 'Bài thi trắc nghiệm trực tuyến EduGuard',
        startTime: startDate.toISOString(),
        endTime: endDate.toISOString(),
        durationMinutes: Number(exam.value.durationMinutes) || 60,
        lateToleranceMinutes: Number(exam.value.lateToleranceMinutes) >= 0 ? Number(exam.value.lateToleranceMinutes) : 0,
        shuffleQuestions: exam.value.shuffleQuestions,
        shuffleOptions: exam.value.shuffleOptions,
        requireWhitelist: exam.value.requireWhitelist,
        maxViolations: clampedMaxViolations,
        requireAiProctoring: exam.value.requireAiProctoring,
        courseClassId: exam.value.courseClassId || null
      }

      if (!isQuestionsLocked.value) {
        updatePayload.questions = questions.value.map(q => {
          const optionsArray = [`A. ${q.optA}`, `B. ${q.optB}`, `C. ${q.optC}`, `D. ${q.optD}`]
          return {
            id: (q as any).id,
            content: q.content,
            optionsJSON: JSON.stringify(optionsArray.filter(o => o.length > 3)),
            correctAnswer: q.correctAnswer,
            points: 1,
            imageUrl: q.imageUrl || null
          }
        })
      }

      await api.put(`/Exam/${editId.value}`, updatePayload)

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
      requireWhitelist: exam.value.requireWhitelist,
      maxViolations: clampedMaxViolations,
      requireAiProctoring: exam.value.requireAiProctoring,
      courseClassId: exam.value.courseClassId || null
    })

    const newExamId = examRes.data.id

    const bulkQuestionsPayload = questions.value.map(q => {
      const optionsArray = [`A. ${q.optA}`, `B. ${q.optB}`, `C. ${q.optC}`, `D. ${q.optD}`]
      return {
        content: q.content,
        optionsJSON: JSON.stringify(optionsArray.filter(o => o.length > 3)),
        correctAnswer: q.correctAnswer,
        points: 1,
        imageUrl: q.imageUrl || null
      }
    })

    await api.post('/Question/bulk', {
      examId: newExamId,
      questions: bulkQuestionsPayload
    })

    toast.success('Đã xuất bản đề thi thành công!')
    router.push('/teacher')
  } catch (err: any) {
    toast.error('Có lỗi xảy ra: ' + (err.response?.data?.message || err.message))
  } finally {
    isSaving.value = false
  }
}
</script>

<style scoped>
.exam-builder-form :deep(.ant-form-item-extra) {
  margin-top: 6px;
  font-size: 12px;
  line-height: 1.45;
  color: #6b7280;
}

.exam-builder-form :deep(.ant-form-item-label > label) {
  font-weight: 500;
  color: #1f2937;
}
</style>
