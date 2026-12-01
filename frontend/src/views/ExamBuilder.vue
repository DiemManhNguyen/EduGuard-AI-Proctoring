<template>
    <div class="max-w-5xl mx-auto">
    <header class="flex justify-between items-start sm:items-center gap-4 pb-5 border-b border-[var(--color-rule)]">
      <div>
        <h1 class="text-2xl font-semibold tracking-tight text-[var(--color-ink)] flex items-center gap-2.5 flex-wrap">
          {{ isEditMode ? 'Chỉnh sửa đề thi' : 'Soạn đề thi mới' }}
          <span v-if="isEditMode" class="text-xs num font-semibold px-2 py-0.5 rounded-md bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]">
            ID #{{ editId }}
          </span>
        </h1>
        <p class="text-sm text-[var(--color-muted)] mt-1">
          {{ isEditMode ? 'Cập nhật cấu hình khung giờ, quy tắc chống gian lận và ngân hàng câu hỏi.' : 'Thiết lập khung giờ ca thi, cơ chế xáo trộn đề và nhập câu hỏi trắc nghiệm.' }}
        </p>
      </div>
      <router-link to="/teacher" class="dossier-btn-secondary text-xs font-medium px-3.5 py-2 rounded-lg shrink-0 whitespace-nowrap">
        &larr; Quay lại
      </router-link>
    </header>

    <!-- Loading State for Edit Mode -->
    <div v-if="isLoadingExam" class="dossier-sheet p-12 rounded-xl mt-6 text-center space-y-3">
      <svg class="w-7 h-7 animate-spin text-[var(--color-accent)] mx-auto" fill="none" viewBox="0 0 24 24">
        <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
        <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
      </svg>
      <h3 class="text-sm font-semibold text-[var(--color-ink)]">Đang nạp cấu hình đề thi và ngân hàng câu hỏi...</h3>
      <p class="text-xs text-[var(--color-muted)]">Vui lòng chờ trong giây lát trong khi EduGuard đồng bộ dữ liệu.</p>
    </div>

    <template v-else>
      <!-- Form Info -->
    <section class="dossier-sheet p-5 md:p-6 rounded-xl mt-6">
      <h2 class="text-base font-semibold tracking-tight mb-5 flex items-center gap-2 text-[var(--color-ink)]">
        <span class="bg-[var(--color-paper-2)] text-[var(--color-ink)] border border-[var(--color-rule)] px-2 py-0.5 rounded-md text-xs font-semibold num">01</span> 
        Cấu hình ca thi, khung giờ và xáo trộn đề
      </h2>
      <div class="grid grid-cols-1 md:grid-cols-3 gap-5">
        <div class="md:col-span-2">
          <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5">Tên kỳ thi / Học phần</label>
          <input v-model="exam.title" type="text" class="w-full border border-[var(--color-rule-2)] p-2.5 rounded-lg text-sm focus:outline-none focus:border-[var(--color-accent)] transition-colors font-medium bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)]" placeholder="VD: Kiểm tra Giữa kỳ Mạng Máy Tính...">
        </div>
        <div>
          <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5">Thời lượng làm bài (phút)</label>
          <input v-model="exam.durationMinutes" type="number" min="1" class="w-full border border-[var(--color-rule-2)] p-2.5 rounded-lg text-sm num focus:outline-none focus:border-[var(--color-accent)] transition-colors font-medium bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)]">
        </div>
      </div>

      <!-- Khung giờ ca thi chuẩn Đại học (Scheduled Exam Window & Late Tolerance) -->
      <div class="mt-5 pt-4 border-t border-[var(--color-rule)] grid grid-cols-1 md:grid-cols-3 gap-5">
        <div>
          <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5 flex items-center gap-1.5">
            <svg class="w-4 h-4 text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
            </svg>
            Giờ mở ca thi
          </label>
          <input 
            v-model="exam.startTime" 
            type="datetime-local" 
            class="w-full border border-[var(--color-rule-2)] p-2.5 rounded-lg text-xs num focus:outline-none focus:border-[var(--color-accent)] transition-colors font-medium text-[var(--color-ink)] bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)]"
          >
          <p class="text-[11px] text-[var(--color-muted)] mt-1">Hệ thống mở cổng cho thí sinh bắt đầu vào phòng thi.</p>
        </div>

        <div>
          <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5 flex items-center gap-1.5">
            <svg class="w-4 h-4 text-[var(--color-bad)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            Giờ đóng ca thi
          </label>
          <input 
            v-model="exam.endTime" 
            type="datetime-local" 
            class="w-full border border-[var(--color-rule-2)] p-2.5 rounded-lg text-xs num focus:outline-none focus:border-[var(--color-accent)] transition-colors font-medium text-[var(--color-ink)] bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)]"
          >
          <p class="text-[11px] text-[var(--color-muted)] mt-1">Đóng toàn bộ ca thi, mọi thí sinh đều bị thu bài.</p>
        </div>

        <div>
          <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5 flex items-center gap-1.5">
            <svg class="w-4 h-4 text-[var(--color-warn)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
            </svg>
            Vào trễ tối đa (0 = Tự do)
          </label>
          <input 
            v-model="exam.lateToleranceMinutes" 
            type="number" 
            min="0" 
            max="120"
            class="w-full border border-[var(--color-rule-2)] p-2.5 rounded-lg text-xs num focus:outline-none focus:border-[var(--color-accent)] transition-colors font-medium text-[var(--color-ink)] bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)]"
            placeholder="0: Tự do, 15: Khóa sau 15p"
          >
          <p class="text-[11px] text-[var(--color-muted)] mt-1">
            Đặt <strong>0</strong> để mở tự do (bài tập tuần/ngày). Đặt <strong>15</strong> nếu là ca thi tập trung cố định.
          </p>
        </div>
      </div>

      <!-- University Shuffle Security Toggles -->
      <div class="mt-5 pt-4 border-t border-[var(--color-rule)] grid grid-cols-1 sm:grid-cols-2 gap-3.5">
        <label class="flex items-start gap-3 p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] hover:border-[var(--color-rule-2)] cursor-pointer transition-colors">
          <input type="checkbox" v-model="exam.shuffleQuestions" class="mt-0.5 w-4 h-4 accent-[var(--color-accent)] rounded cursor-pointer">
          <div>
            <p class="text-xs font-semibold text-[var(--color-ink)] flex items-center gap-1.5">
              <svg class="w-4 h-4 text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
              </svg>
              Xáo trộn thứ tự câu hỏi ngẫu nhiên
            </p>
            <p class="text-[11px] text-[var(--color-muted)] mt-0.5">Mỗi sinh viên sẽ nhận một mã đề với thứ tự câu hỏi khác nhau hoàn toàn.</p>
          </div>
        </label>

        <label class="flex items-start gap-3 p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] hover:border-[var(--color-rule-2)] cursor-pointer transition-colors">
          <input type="checkbox" v-model="exam.shuffleOptions" class="mt-0.5 w-4 h-4 accent-[var(--color-accent)] rounded cursor-pointer">
          <div>
            <p class="text-xs font-semibold text-[var(--color-ink)] flex items-center gap-1.5">
              <svg class="w-4 h-4 text-[var(--color-ok)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4" />
              </svg>
              Xáo trộn các đáp án A, B, C, D
            </p>
            <p class="text-[11px] text-[var(--color-muted)] mt-0.5">Thứ tự các lựa chọn trong mỗi câu được hoán vị để chống nhìn trộm bài.</p>
          </div>
        </label>

        <div>
          <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5">Lớp học phần áp dụng (tùy chọn)</label>
          <BaseSelect
            v-model="exam.courseClassId"
            :options="courseClassOptions"
            size="sm"
          />
          <p class="text-[11px] text-[var(--color-muted)] mt-1">
            Nếu chọn lớp, mọi sinh viên thuộc lớp đó tự động thấy đề thi mà không cần nhập Whitelist lại.
          </p>
        </div>

        <label class="flex items-start gap-3 p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] hover:border-[var(--color-rule-2)] cursor-pointer transition-colors sm:col-span-2">
          <input type="checkbox" v-model="exam.requireWhitelist" class="mt-0.5 w-4 h-4 accent-[var(--color-accent)] rounded cursor-pointer">
          <div>
            <p class="text-xs font-semibold text-[var(--color-ink)] flex items-center gap-1.5">
              <svg class="w-4 h-4 text-[var(--color-warn)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
              </svg>
              Khóa phòng theo Danh sách Lớp tín chỉ (Whitelist bảo mật MSSV)
            </p>
            <p class="text-[11px] text-[var(--color-muted)] mt-0.5">Chỉ những sinh viên có trong danh sách lớp được cấp phép mới được vào thi (có thể nhập danh sách MSSV sau khi tạo đề).</p>
          </div>
        </label>

        <!-- Per-Exam AI Proctoring & Violation Limit -->
        <label class="flex items-start gap-3 p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] hover:border-[var(--color-rule-2)] cursor-pointer transition-colors">
          <input type="checkbox" v-model="exam.requireAiProctoring" class="mt-0.5 w-4 h-4 accent-[var(--color-accent)] rounded cursor-pointer">
          <div>
            <p class="text-xs font-semibold text-[var(--color-ink)]">Giám sát AI Proctoring (Camera, Toàn màn hình, Âm thanh &amp; Chống chuyển tab)</p>
            <p class="text-[11px] text-[var(--color-muted)] mt-0.5">Bỏ chọn nếu là bài ôn tập / tự luyện không cần bật webcam và khóa màn hình.</p>
          </div>
        </label>

        <div class="p-3.5 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)] space-y-1.5">
          <label class="block text-xs font-semibold text-[var(--color-ink)]">
            Ngưỡng vi phạm tối đa trước khi tự thu bài
          </label>
          <div class="flex items-center gap-2.5">
            <input
              v-model="exam.maxViolations"
              type="number"
              min="0"
              max="20"
              :disabled="!exam.requireAiProctoring"
              class="w-28 border border-[var(--color-rule-2)] px-3 py-1.5 rounded-lg text-xs num font-semibold focus:outline-none focus:border-[var(--color-accent)] bg-[var(--color-paper-card)] text-[var(--color-ink)] disabled:opacity-50 disabled:cursor-not-allowed"
            >
            <span class="text-[11px] text-[var(--color-muted)]">0 = Chỉ ghi nhận (không tự thu bài), 1–20 lần</span>
          </div>
        </div>
      </div>
    </section>

    <!-- Questions Section -->
    <section class="dossier-sheet p-5 md:p-6 rounded-xl mt-6">
      <div class="flex flex-col md:flex-row justify-between items-start md:items-center mb-5 border-b border-[var(--color-rule)] pb-4 gap-4">
        <div>
          <h2 class="text-base font-semibold tracking-tight flex items-center gap-2 text-[var(--color-ink)]">
            <span class="bg-[var(--color-paper-2)] text-[var(--color-ink)] border border-[var(--color-rule)] px-2 py-0.5 rounded-md text-xs font-semibold num">02</span>
            Ngân hàng câu hỏi (<span class="num">{{ questions.length }}</span>)
          </h2>
          <p class="text-xs text-[var(--color-muted)] mt-0.5">Hỗ trợ soạn thủ công, nhập nhanh từ file Excel hoặc dán đề từ file Word.</p>
        </div>

        <div v-if="!isQuestionsLocked" class="flex flex-wrap gap-2">
          <input type="file" ref="excelInputRef" accept=".xlsx, .xls, .csv" class="hidden" @change="handleExcelUpload">
          <button @click="downloadTemplate" type="button" class="text-xs font-medium text-[var(--color-ok)] bg-[var(--color-ok-soft)] px-3 py-2 rounded-lg hover:opacity-90 transition-opacity flex items-center gap-1.5 border border-[var(--color-ok-border)] cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" /></svg>
            Mẫu Excel
          </button>

          <button @click="triggerExcelUpload" type="button" class="text-xs font-medium text-[var(--color-ok)] bg-[var(--color-ok-soft)] px-3 py-2 rounded-lg hover:opacity-90 transition-opacity flex items-center gap-1.5 border border-[var(--color-ok-border)] cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12" /></svg>
            Nhập Excel
          </button>

          <!-- Nút Nhập từ Word / Dán văn bản -->
          <button @click="openWordImportModal" type="button" class="text-xs font-medium text-[var(--color-accent)] bg-[var(--color-accent-soft)] px-3.5 py-2 rounded-lg hover:opacity-90 transition-opacity flex items-center gap-1.5 border border-[var(--color-accent-border)] cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
            </svg>
            Nhập từ Word / Dán Text
          </button>

          <!-- Nút Sinh đề theo Ma trận (Ngân hàng) -->
          <button @click="openMatrixModal" type="button" class="text-xs font-medium text-[var(--color-ink)] bg-[var(--color-paper-2)] px-3.5 py-2 rounded-lg hover:border-[var(--color-accent)] transition-colors flex items-center gap-1.5 border border-[var(--color-rule-2)] cursor-pointer">
            <svg class="w-4 h-4 text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
            </svg>
            Sinh đề theo Ma trận (Ngân hàng)
          </button>

          <button @click="addEmptyQuestion" type="button" class="dossier-btn-secondary text-xs font-medium px-3.5 py-2 rounded-lg flex items-center gap-1.5 cursor-pointer">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" /></svg>
            Thêm 1 câu
          </button>
        </div>
      </div>

      <div
        v-if="isQuestionsLocked"
        class="bg-[var(--color-warn-soft)] border border-[var(--color-warn-border)] text-[var(--color-warn)] rounded-lg p-3.5 mb-4 text-xs font-medium"
      >
        Đề thi đã phát sinh <strong>{{ sessionCount }}</strong> lượt thí sinh làm bài nên ngân hàng câu hỏi đã được khóa để đảm bảo công bằng. Bạn vẫn có thể chỉnh sửa tên kỳ thi, thời lượng, khung giờ và chế độ danh sách lớp (Whitelist).
      </div>

      <!-- Question List -->
      <div class="space-y-4">
        <div v-for="(q, index) in questions" :key="index" class="relative bg-[var(--color-paper)] border border-[var(--color-rule)] rounded-xl p-4 sm:p-5 group transition-colors hover:border-[var(--color-rule-2)]">
          <button v-if="!isQuestionsLocked" @click="removeQuestion(index)" type="button" class="absolute top-4 right-4 text-xs font-medium text-[var(--color-bad)] bg-[var(--color-bad-soft)] border border-[var(--color-bad-border)] px-2.5 py-1 rounded-md hover:opacity-90 transition-opacity opacity-0 group-hover:opacity-100 focus:opacity-100 cursor-pointer">
            Xóa câu
          </button>
          
          <label class="block text-sm font-semibold text-[var(--color-ink)] mb-2">Câu hỏi <span class="num">{{ index + 1 }}</span></label>
          <textarea v-model="q.content" :disabled="isQuestionsLocked" class="w-full bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] p-3 rounded-lg mb-3 focus:outline-none focus:border-[var(--color-accent)] transition-colors text-sm text-[var(--color-ink)] disabled:opacity-75 disabled:cursor-not-allowed" rows="2" placeholder="Nhập nội dung câu hỏi trắc nghiệm..."></textarea>

          <!-- Question Illustration Attachment -->
          <div class="mb-3 space-y-2">
            <div v-if="!isQuestionsLocked" class="flex flex-wrap items-center gap-2">
              <label
                class="dossier-btn-secondary inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium cursor-pointer"
                :class="{ 'opacity-60 pointer-events-none': uploadingQuestionIndex === index }"
              >
                <svg class="w-3.5 h-3.5 text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z" />
                </svg>
                <span>{{ uploadingQuestionIndex === index ? 'Đang tải ảnh...' : (q.imageUrl ? 'Đổi ảnh minh họa' : 'Đính kèm ảnh minh họa') }}</span>
                <input
                  type="file"
                  accept="image/*"
                  class="hidden"
                  @change="handleQuestionImageUpload(index, $event)"
                >
              </label>

              <button
                v-if="q.imageUrl"
                @click="q.imageUrl = ''"
                type="button"
                class="text-xs font-medium text-[var(--color-bad)] bg-[var(--color-bad-soft)] border border-[var(--color-bad-border)] px-2.5 py-1.5 rounded-lg hover:opacity-90 cursor-pointer"
              >
                Xóa ảnh
              </button>
            </div>

            <div v-if="q.imageUrl" class="inline-block">
              <img
                :src="resolveMediaUrl(q.imageUrl)"
                alt="Ảnh minh họa câu hỏi"
                class="max-h-48 rounded-lg border border-[var(--color-rule)] object-contain bg-[var(--color-paper-card)] p-1"
              >
            </div>
          </div>
          
          <div class="grid grid-cols-1 md:grid-cols-2 gap-2.5">
            <div v-for="opt in ['A', 'B', 'C', 'D']" :key="opt" class="flex items-center gap-2.5 bg-[var(--color-paper-card)] border p-2.5 rounded-lg focus-within:border-[var(--color-accent)] transition-colors" :class="q.correctAnswer === opt ? 'border-[var(--color-accent-border)] bg-[var(--color-accent-soft)]' : 'border-[var(--color-rule)]'">
              <input type="radio" :name="'correct_' + index" :value="opt" v-model="q.correctAnswer" :disabled="isQuestionsLocked" class="w-4 h-4 accent-[var(--color-accent)] cursor-pointer disabled:cursor-not-allowed">
              <span class="font-semibold text-xs w-5 h-5 rounded flex items-center justify-center shrink-0" :class="q.correctAnswer === opt ? 'bg-[var(--color-accent)] text-[var(--color-accent-ink)]' : 'bg-[var(--color-paper-2)] text-[var(--color-muted)]'">
                {{ opt }}
              </span> 
              <input v-model="q['opt' + opt]" :disabled="isQuestionsLocked" type="text" class="flex-1 bg-transparent border-none focus:outline-none text-xs text-[var(--color-ink)] font-medium disabled:opacity-75 disabled:cursor-not-allowed" :placeholder="'Nội dung đáp án ' + opt">
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Submit Action Bar -->
    <div class="mt-6">
      <button 
        @click="saveExam" 
        type="button"
        :disabled="isSaving || isLoadingExam" 
        class="dossier-btn-primary w-full font-semibold py-3.5 rounded-lg disabled:opacity-60 flex justify-center items-center gap-2 text-sm cursor-pointer"
      >
        <svg v-if="isSaving" class="animate-spin h-4 w-4 text-current" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
        </svg>
        {{ isSaving ? (isEditMode ? 'Đang lưu cập nhật...' : 'Đang xuất bản đề thi...') : (isEditMode ? (isQuestionsLocked ? 'Lưu cấu hình ca thi (câu hỏi đã khóa)' : `Lưu cập nhật đề thi (${questions.length} câu hỏi)`) : `Xuất bản đề thi (${questions.length} câu hỏi)`) }}
      </button>
    </div>
    </template>
    </div>

    <!-- MODAL: Nhập nhanh từ văn bản Word / Text Parser -->
    <div v-if="showWordModal" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="dossier-sheet rounded-xl max-w-3xl w-full p-6 max-h-[90vh] flex flex-col">
        <div class="flex items-center justify-between pb-4 border-b border-[var(--color-rule)] mb-4 shrink-0">
          <div class="flex items-center gap-2.5">
            <span class="w-8 h-8 rounded-lg bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] flex items-center justify-center font-semibold">
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
            </span>
            <div>
              <h3 class="text-base font-semibold text-[var(--color-ink)]">Bóc tách đề thi từ Word / Văn bản</h3>
              <p class="text-xs text-[var(--color-muted)]">Dán trực tiếp nội dung đề thi từ Microsoft Word hoặc file Text</p>
            </div>
          </div>
          <button @click="showWordModal = false" type="button" class="text-[var(--color-muted)] hover:text-[var(--color-ink)] text-2xl font-semibold cursor-pointer">&times;</button>
        </div>

        <div class="space-y-3 overflow-y-auto flex-1 pr-1">
          <div class="flex items-center justify-between text-xs gap-2 flex-wrap">
            <span class="text-[var(--color-muted)] font-medium">Cú pháp hỗ trợ: <code class="text-[var(--color-ink)] bg-[var(--color-paper-2)] px-1.5 py-0.5 rounded">Câu 1: ... A. ... B. ... Đáp án: A</code></span>
            <button @click="loadSampleWordText" type="button" class="text-[var(--color-accent)] hover:underline font-semibold cursor-pointer">
              Nạp mẫu đề thử nghiệm
            </button>
          </div>

          <textarea 
            v-model="wordRawText" 
            @input="parseWordText"
            rows="8" 
            placeholder="Dán nội dung đề thi vào đây... Ví dụ:&#10;Câu 1: Thủ đô của Việt Nam là gì?&#10;A. Hà Nội&#10;B. TP. Hồ Chí Minh&#10;C. Đà Nẵng&#10;D. Cần Thơ&#10;Đáp án: A&#10;&#10;Câu 2: 1 + 1 bằng mấy?&#10;A. 1&#10;B. 2&#10;C. 3&#10;D. 4&#10;Đáp án: B"
            class="w-full border border-[var(--color-rule-2)] bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] rounded-lg p-3 text-xs font-mono focus:outline-none focus:border-[var(--color-accent)]"
          ></textarea>

          <!-- Live Parsed Preview -->
          <div class="mt-2">
            <div class="flex items-center justify-between mb-2">
              <span class="text-xs font-semibold text-[var(--color-ink-2)]">
                Bản xem trước nhận diện: 
                <span class="text-[var(--color-accent)] font-semibold num">({{ parsedQuestionsPreview.length }} câu hỏi hợp lệ)</span>
              </span>
            </div>

            <div v-if="parsedQuestionsPreview.length === 0" class="p-6 bg-[var(--color-paper)] border border-[var(--color-rule)] rounded-lg text-center text-xs text-[var(--color-muted)]">
              Chưa nhận diện được câu hỏi nào. Hãy dán đề thi theo mẫu hoặc bấm "Nạp mẫu đề thử nghiệm".
            </div>

            <div v-else class="max-h-48 overflow-y-auto space-y-2 border border-[var(--color-rule)] rounded-lg p-3 bg-[var(--color-paper)]">
              <div v-for="(pq, pidx) in parsedQuestionsPreview" :key="pidx" class="p-2.5 bg-[var(--color-paper-card)] rounded-lg border border-[var(--color-rule)] text-xs">
                <p class="font-semibold text-[var(--color-ink)] mb-1">Câu {{ pidx + 1 }}: {{ pq.content }}</p>
                <div class="grid grid-cols-2 gap-1 text-[11px] text-[var(--color-muted)]">
                  <span :class="pq.correctAnswer === 'A' ? 'font-semibold text-[var(--color-ok)]' : ''">A. {{ pq.optA }}</span>
                  <span :class="pq.correctAnswer === 'B' ? 'font-semibold text-[var(--color-ok)]' : ''">B. {{ pq.optB }}</span>
                  <span :class="pq.correctAnswer === 'C' ? 'font-semibold text-[var(--color-ok)]' : ''">C. {{ pq.optC }}</span>
                  <span :class="pq.correctAnswer === 'D' ? 'font-semibold text-[var(--color-ok)]' : ''">D. {{ pq.optD }}</span>
                </div>
                <div class="mt-1 text-[11px] font-semibold text-[var(--color-ok)]">Đáp án đúng: {{ pq.correctAnswer }}</div>
              </div>
            </div>
          </div>
        </div>

        <div class="pt-4 border-t border-[var(--color-rule)] mt-4 flex items-center justify-end gap-2.5 shrink-0">
          <button @click="showWordModal = false" type="button" class="dossier-btn-secondary px-4 py-2 font-medium text-xs rounded-lg cursor-pointer">
            Hủy
          </button>
          <button 
            @click="applyParsedQuestions" 
            type="button"
            :disabled="parsedQuestionsPreview.length === 0"
            class="dossier-btn-primary px-5 py-2 disabled:opacity-40 font-semibold text-xs rounded-lg cursor-pointer"
          >
            Chèn {{ parsedQuestionsPreview.length }} câu hỏi vào đề
          </button>
        </div>
      </div>
    </div>

    <!-- MODAL: Sinh đề theo Ma trận từ Ngân hàng câu hỏi -->
    <div v-if="showMatrixModal" class="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="dossier-sheet rounded-xl max-w-xl w-full p-6 max-h-[90vh] flex flex-col">
        <div class="flex items-center justify-between pb-4 border-b border-[var(--color-rule)] mb-4 shrink-0">
          <div class="flex items-center gap-2.5">
            <span class="w-8 h-8 rounded-lg bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] flex items-center justify-center font-semibold">
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
              </svg>
            </span>
            <div>
              <h3 class="text-base font-semibold text-[var(--color-ink)]">Sinh đề theo Ma trận (Ngân hàng)</h3>
              <p class="text-xs text-[var(--color-muted)]">Chọn môn học, chủ đề và số lượng câu hỏi ngẫu nhiên theo mức độ khó</p>
            </div>
          </div>
          <button @click="showMatrixModal = false" type="button" class="text-[var(--color-muted)] hover:text-[var(--color-ink)] text-2xl font-semibold cursor-pointer">&times;</button>
        </div>

        <div v-if="isLoadingBank" class="py-10 text-center space-y-2.5">
          <svg class="w-6 h-6 animate-spin text-[var(--color-accent)] mx-auto" fill="none" viewBox="0 0 24 24">
            <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
            <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
          </svg>
          <p class="text-xs text-[var(--color-muted)]">Đang tải dữ liệu ngân hàng câu hỏi...</p>
        </div>

        <div v-else class="space-y-4 overflow-y-auto flex-1 pr-1">
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5">Môn học / Học phần (tùy chọn)</label>
              <BaseSelect
                v-model="matrixForm.subject"
                :options="matrixSubjectOptions"
                size="sm"
                block
                searchable
              />
            </div>

            <div>
              <label class="block text-xs font-semibold text-[var(--color-ink-2)] mb-1.5">Chủ đề / Chương (tùy chọn)</label>
              <input
                v-model="matrixForm.topic"
                type="text"
                placeholder="VD: Chương 1, OSI... (trống = tất cả)"
                class="w-full border border-[var(--color-rule-2)] bg-[var(--color-paper)] focus:bg-[var(--color-paper-card)] text-[var(--color-ink)] rounded-lg px-3 py-2 text-xs focus:outline-none focus:border-[var(--color-accent)]"
              >
            </div>
          </div>

          <!-- Available counts banner -->
          <div class="p-3.5 rounded-lg bg-[var(--color-paper)] border border-[var(--color-rule)] flex flex-wrap items-center justify-between gap-2">
            <span class="text-xs font-semibold text-[var(--color-ink-2)]">
              Kho câu hỏi phù hợp (<span class="num">{{ availableMatrixStats.total }}</span> câu):
            </span>
            <div class="flex flex-wrap items-center gap-2 text-[11px] font-semibold">
              <span class="px-2 py-0.5 rounded bg-[var(--color-ok-soft)] text-[var(--color-ok)] border border-[var(--color-ok-border)] num">
                Dễ: {{ availableMatrixStats.easy }}
              </span>
              <span class="px-2 py-0.5 rounded bg-[var(--color-warn-soft)] text-[var(--color-warn)] border border-[var(--color-warn-border)] num">
                Trung bình: {{ availableMatrixStats.medium }}
              </span>
              <span class="px-2 py-0.5 rounded bg-[var(--color-bad-soft)] text-[var(--color-bad)] border border-[var(--color-bad-border)] num">
                Khó: {{ availableMatrixStats.hard }}
              </span>
            </div>
          </div>

          <!-- Matrix counts -->
          <div class="grid grid-cols-1 sm:grid-cols-3 gap-3.5">
            <div class="p-3 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)]">
              <label class="block text-xs font-semibold text-[var(--color-ok)] mb-1.5">Số câu Dễ</label>
              <input
                v-model.number="matrixForm.easyCount"
                type="number"
                min="0"
                :max="availableMatrixStats.easy"
                class="w-full border border-[var(--color-rule-2)] bg-[var(--color-paper-card)] text-[var(--color-ink)] rounded-lg px-3 py-2 text-sm num font-semibold focus:outline-none focus:border-[var(--color-accent)]"
              >
              <p class="text-[11px] text-[var(--color-muted)] mt-1 num">Tối đa {{ availableMatrixStats.easy }} câu</p>
            </div>

            <div class="p-3 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)]">
              <label class="block text-xs font-semibold text-[var(--color-warn)] mb-1.5">Số câu Trung bình</label>
              <input
                v-model.number="matrixForm.mediumCount"
                type="number"
                min="0"
                :max="availableMatrixStats.medium"
                class="w-full border border-[var(--color-rule-2)] bg-[var(--color-paper-card)] text-[var(--color-ink)] rounded-lg px-3 py-2 text-sm num font-semibold focus:outline-none focus:border-[var(--color-accent)]"
              >
              <p class="text-[11px] text-[var(--color-muted)] mt-1 num">Tối đa {{ availableMatrixStats.medium }} câu</p>
            </div>

            <div class="p-3 rounded-lg border border-[var(--color-rule)] bg-[var(--color-paper)]">
              <label class="block text-xs font-semibold text-[var(--color-bad)] mb-1.5">Số câu Khó</label>
              <input
                v-model.number="matrixForm.hardCount"
                type="number"
                min="0"
                :max="availableMatrixStats.hard"
                class="w-full border border-[var(--color-rule-2)] bg-[var(--color-paper-card)] text-[var(--color-ink)] rounded-lg px-3 py-2 text-sm num font-semibold focus:outline-none focus:border-[var(--color-accent)]"
              >
              <p class="text-[11px] text-[var(--color-muted)] mt-1 num">Tối đa {{ availableMatrixStats.hard }} câu</p>
            </div>
          </div>
        </div>

        <div class="pt-4 border-t border-[var(--color-rule)] mt-4 flex items-center justify-between gap-2.5 shrink-0">
          <span class="text-xs text-[var(--color-muted)]">
            Tổng số câu sẽ thêm: <strong class="text-[var(--color-ink)] num">{{ totalMatrixRequested }}</strong>
          </span>
          <div class="flex items-center gap-2.5">
            <button @click="showMatrixModal = false" type="button" class="dossier-btn-secondary px-4 py-2 font-medium text-xs rounded-lg cursor-pointer">
              Hủy
            </button>
            <button
              @click="generateFromMatrix"
              type="button"
              :disabled="isGeneratingMatrix || isLoadingBank || totalMatrixRequested <= 0"
              class="dossier-btn-primary px-5 py-2 disabled:opacity-40 font-semibold text-xs rounded-lg cursor-pointer flex items-center gap-1.5"
            >
              <svg v-if="isGeneratingMatrix" class="animate-spin h-3.5 w-3.5" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
              </svg>
              {{ isGeneratingMatrix ? 'Đang sinh đề...' : `Sinh ${totalMatrixRequested} câu vào đề` }}
            </button>
          </div>
        </div>
      </div>
    </div>

</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import api, { resolveMediaUrl } from '../api/axios'
import { useToast } from 'vue-toastification'
import BaseSelect from '../components/BaseSelect.vue'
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
  { value: null, label: 'Không gắn lớp cố định (Dùng mã PIN / Whitelist riêng)' },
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

// Chuyển đổi 1 câu hỏi từ API (Exam hoặc QuestionBank) sang QuestionForm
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

// Nạp dữ liệu ca thi & câu hỏi khi ở chế độ chỉnh sửa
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
        toast.warning('Không tìm thấy dữ liệu hợp lệ trong file Excel.')
      }
    } catch (err) {
      toast.error('Lỗi khi đọc file Excel!')
    } finally {
      if (excelInputRef.value) excelInputRef.value.value = ''
    }
  }
  reader.readAsArrayBuffer(file)
}

// 2. Nhập nhanh từ văn bản Word / Smart Parser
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

// Bộ phân tích cú pháp đề thi đa định dạng (hỗ trợ cả nhiều đáp án trên 1 dòng & dấu * đánh dấu đáp án đúng)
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
