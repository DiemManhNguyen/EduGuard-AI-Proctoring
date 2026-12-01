<template>
  <div class="max-w-7xl mx-auto space-y-6 pb-10">
    <!-- 1. Page Header -->
    <header class="flex flex-col md:flex-row justify-between items-start md:items-end gap-4 pb-4 border-b border-[var(--color-rule)]">
      <div class="min-w-0">
        <h1 class="text-2xl font-semibold text-[var(--color-ink)] tracking-tight leading-tight">
          Ngân hàng câu hỏi
        </h1>
        <p class="text-sm text-[var(--color-muted)] mt-1">
          Lưu trữ, phân loại theo môn học, chủ đề và mức độ khó để tái sử dụng hoặc sinh đề theo ma trận.
        </p>
      </div>

      <div class="flex items-center gap-2.5 flex-wrap md:shrink-0">
        <button
          @click="openBulkModal"
          type="button"
          class="dossier-btn-secondary inline-flex items-center gap-2 px-3.5 py-2 rounded-lg text-sm font-medium cursor-pointer whitespace-nowrap"
        >
          <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
            <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/>
            <polyline points="17 8 12 3 7 8"/>
            <line x1="12" x2="12" y1="3" y2="15"/>
          </svg>
          <span>Nhập Word / Excel</span>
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
          <span>Thêm câu hỏi</span>
        </button>
      </div>
    </header>

    <!-- 2. 4 KPI Cards -->
    <section class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
        <div class="flex items-center justify-between">
          <span class="text-xs font-medium text-[var(--color-muted)]">Tổng câu hỏi</span>
          <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)]" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
            <ellipse cx="12" cy="5" rx="9" ry="3"/>
            <path d="M3 5v14a9 3 0 0 0 18 0V5"/>
            <path d="M3 12a9 3 0 0 0 18 0"/>
          </svg>
        </div>
        <p class="text-2xl font-semibold text-[var(--color-ink)] num">{{ stats.total }}</p>
      </div>

      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
        <div class="flex items-center justify-between">
          <span class="text-xs font-medium text-[var(--color-muted)]">Dễ</span>
          <span class="inline-block w-2.5 h-2.5 rounded-full bg-[var(--color-ok)]"></span>
        </div>
        <p class="text-2xl font-semibold text-[var(--color-ok)] num">{{ stats.easy }}</p>
      </div>

      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
        <div class="flex items-center justify-between">
          <span class="text-xs font-medium text-[var(--color-muted)]">Trung bình</span>
          <span class="inline-block w-2.5 h-2.5 rounded-full bg-[var(--color-warn)]"></span>
        </div>
        <p class="text-2xl font-semibold text-[var(--color-warn)] num">{{ stats.medium }}</p>
      </div>

      <div class="dossier-sheet p-4 rounded-xl flex flex-col justify-between gap-2.5">
        <div class="flex items-center justify-between">
          <span class="text-xs font-medium text-[var(--color-muted)]">Khó</span>
          <span class="inline-block w-2.5 h-2.5 rounded-full bg-[var(--color-bad)]"></span>
        </div>
        <p class="text-2xl font-semibold text-[var(--color-bad)] num">{{ stats.hard }}</p>
      </div>
    </section>

    <!-- 3. Filter Bar -->
    <section class="dossier-sheet rounded-xl p-4 flex flex-col lg:flex-row items-stretch lg:items-center gap-3">
      <div class="relative flex-1 min-w-0">
        <svg aria-hidden="true" class="w-4 h-4 text-[var(--color-muted)] absolute left-3 top-1/2 -translate-y-1/2 pointer-events-none" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <circle cx="11" cy="11" r="8"/>
          <line x1="21" x2="16.65" y1="21" y2="16.65"/>
        </svg>
        <input
          v-model="searchQuery"
          @input="debouncedFetch"
          type="text"
          placeholder="Tìm theo nội dung câu hỏi, chủ đề, môn học..."
          class="w-full pl-9 pr-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
        />
      </div>

      <div class="flex flex-col sm:flex-row items-stretch sm:items-center gap-2.5 shrink-0">
        <div class="w-full sm:w-52">
          <BaseSelect
            v-model="selectedSubject"
            :options="subjectFilterOptions"
            placeholder="Tất cả môn học"
            size="sm"
            block
            searchable
            aria-label="Lọc theo môn học"
            @update:modelValue="fetchQuestions"
          />
        </div>

        <div class="w-full sm:w-44">
          <BaseSelect
            v-model="selectedDifficulty"
            :options="difficultyFilterOptions"
            placeholder="Tất cả mức độ"
            size="sm"
            block
            aria-label="Lọc theo độ khó"
            @update:modelValue="fetchQuestions"
          />
        </div>

        <button
          v-if="hasActiveFilters"
          @click="resetFilters"
          type="button"
          class="dossier-btn-secondary px-3 py-2 rounded-lg text-xs font-medium cursor-pointer whitespace-nowrap"
        >
          Xóa lọc
        </button>
      </div>
    </section>

    <!-- 4. Question List -->
    <section v-if="loading && items.length === 0" class="dossier-sheet rounded-xl p-10 text-center text-sm text-[var(--color-muted)]">
      Đang tải ngân hàng câu hỏi...
    </section>

    <section v-else-if="items.length === 0" class="dossier-sheet rounded-xl p-10 text-center space-y-3">
      <div class="w-11 h-11 rounded-full bg-[var(--color-paper-2)] border border-[var(--color-rule)] mx-auto flex items-center justify-center text-[var(--color-muted)]">
        <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
          <circle cx="12" cy="12" r="10"/>
          <path d="M9.09 9a3 3 0 0 1 5.83 1c0 2-3 3-3 3"/>
          <line x1="12" x2="12.01" y1="17" y2="17"/>
        </svg>
      </div>
      <div class="space-y-1">
        <p class="text-sm font-semibold text-[var(--color-ink)]">
          {{ hasActiveFilters ? 'Không tìm thấy câu hỏi phù hợp' : 'Ngân hàng câu hỏi đang trống' }}
        </p>
        <p class="text-xs text-[var(--color-muted)]">
          {{ hasActiveFilters ? 'Thử thay đổi từ khóa tìm kiếm hoặc bộ lọc môn học / độ khó.' : 'Thêm câu hỏi thủ công hoặc nhập hàng loạt từ Word / Excel để bắt đầu.' }}
        </p>
      </div>
    </section>

    <section v-else class="space-y-3">
      <article
        v-for="(item, idx) in items"
        :key="item.id"
        class="dossier-sheet rounded-xl p-4 sm:p-5 space-y-3 transition-colors"
      >
        <!-- Card Header -->
        <div class="flex flex-col sm:flex-row sm:items-start justify-between gap-3">
          <div class="flex items-center gap-2 flex-wrap min-w-0">
            <span class="text-xs font-mono font-semibold px-2 py-0.5 rounded bg-[var(--color-paper-2)] text-[var(--color-ink-2)] border border-[var(--color-rule)] num">
              #{{ idx + 1 }}
            </span>
            <span class="text-xs font-semibold px-2.5 py-0.5 rounded bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)]">
              {{ item.subject || 'Chưa phân môn' }}
            </span>
            <span v-if="item.topic" class="text-xs px-2.5 py-0.5 rounded bg-[var(--color-paper-2)] text-[var(--color-ink-2)] border border-[var(--color-rule)]">
              {{ item.topic }}
            </span>
            <span
              class="text-xs font-semibold px-2.5 py-0.5 rounded border"
              :class="difficultyBadgeClass(item.difficulty)"
            >
              {{ difficultyLabel(item.difficulty) }}
            </span>
          </div>

          <div class="flex items-center gap-2 shrink-0">
            <button
              @click="openEditModal(item)"
              type="button"
              class="dossier-btn-secondary inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium cursor-pointer"
            >
              <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M12 20h9"/>
                <path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"/>
              </svg>
              <span>Sửa</span>
            </button>

            <button
              @click="handleDelete(item)"
              type="button"
              :disabled="deletingId === item.id"
              class="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium border border-[var(--color-bad-border)] bg-[var(--color-bad-soft)] text-[var(--color-bad)] hover:brightness-95 transition cursor-pointer disabled:opacity-50"
            >
              <svg aria-hidden="true" class="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <polyline points="3 6 5 6 21 6"/>
                <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"/>
              </svg>
              <span>{{ deletingId === item.id ? 'Đang xóa...' : 'Xóa' }}</span>
            </button>
          </div>
        </div>

        <!-- Question Content -->
        <p class="text-sm sm:text-base font-medium text-[var(--color-ink)] leading-relaxed whitespace-pre-line break-words">
          {{ item.content }}
        </p>

        <!-- Options Grid (4 options, highlighting CorrectAnswer) -->
        <div class="grid grid-cols-1 sm:grid-cols-2 gap-2 pt-1">
          <div
            v-for="opt in parseOptionsList(item.optionsJSON)"
            :key="opt.letter"
            class="flex items-start gap-2.5 px-3 py-2 rounded-lg border text-xs sm:text-sm"
            :class="isCorrectOption(item.correctAnswer, opt.letter)
              ? 'bg-[var(--color-ok-soft)] border-[var(--color-ok-border)] text-[var(--color-ink)] font-medium'
              : 'bg-[var(--color-paper)] border-[var(--color-rule)] text-[var(--color-ink-2)]'"
          >
            <span
              class="inline-flex items-center justify-center w-5 h-5 rounded text-[11px] font-mono font-bold shrink-0 mt-0.5"
              :class="isCorrectOption(item.correctAnswer, opt.letter)
                ? 'bg-[var(--color-ok)] text-white'
                : 'bg-[var(--color-paper-2)] text-[var(--color-muted)] border border-[var(--color-rule)]'"
            >
              {{ opt.letter }}
            </span>
            <span class="min-w-0 break-words flex-1">{{ opt.text || '—' }}</span>
            <span
              v-if="isCorrectOption(item.correctAnswer, opt.letter)"
              class="text-[11px] font-semibold text-[var(--color-ok)] shrink-0"
            >
              Đúng
            </span>
          </div>
        </div>
      </article>
    </section>

    <!-- Modal 1: Thêm / Sửa câu hỏi -->
    <div
      v-if="showEditModal"
      class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-[1px]"
      @click.self="closeEditModal"
    >
      <div class="dossier-sheet rounded-2xl w-full max-w-2xl max-h-[90vh] overflow-y-auto p-5 sm:p-6 space-y-5">
        <div class="flex items-center justify-between pb-3 border-b border-[var(--color-rule)]">
          <h2 class="text-lg font-semibold text-[var(--color-ink)]">
            {{ editingId ? 'Chỉnh sửa câu hỏi' : 'Thêm câu hỏi mới' }}
          </h2>
          <button
            @click="closeEditModal"
            type="button"
            class="p-1.5 rounded-lg text-[var(--color-muted)] hover:text-[var(--color-ink)] hover:bg-[var(--color-paper-2)] cursor-pointer"
            aria-label="Đóng"
          >
            <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <line x1="18" x2="6" y1="6" y2="18"/>
              <line x1="6" x2="18" y1="6" y2="18"/>
            </svg>
          </button>
        </div>

        <form @submit.prevent="submitQuestionForm" class="space-y-4">
          <div class="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <div>
              <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">
                Môn học <span class="text-[var(--color-bad)]">*</span>
              </label>
              <input
                v-model="form.subject"
                type="text"
                list="qbank-subjects-list"
                required
                placeholder="VD: Toán rời rạc"
                class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              />
              <datalist id="qbank-subjects-list">
                <option v-for="s in subjects" :key="s" :value="s" />
              </datalist>
            </div>

            <div>
              <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">Chủ đề / Chương</label>
              <input
                v-model="form.topic"
                type="text"
                placeholder="VD: Đồ thị"
                class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              />
            </div>

            <div>
              <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">Độ khó</label>
              <BaseSelect
                v-model="form.difficulty"
                :options="difficultyFormOptions"
                size="sm"
                block
                aria-label="Chọn độ khó"
              />
            </div>
          </div>

          <div>
            <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">
              Nội dung câu hỏi <span class="text-[var(--color-bad)]">*</span>
            </label>
            <textarea
              v-model="form.content"
              rows="3"
              required
              placeholder="Nhập nội dung câu hỏi..."
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            ></textarea>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div v-for="letter in (['A', 'B', 'C', 'D'] as const)" :key="letter">
              <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">
                Đáp án {{ letter }} <span v-if="letter === 'A' || letter === 'B'" class="text-[var(--color-bad)]">*</span>
              </label>
              <input
                v-model="form[`opt${letter}`]"
                type="text"
                :required="letter === 'A' || letter === 'B'"
                :placeholder="`Nhập lựa chọn ${letter}...`"
                class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              />
            </div>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">Đáp án đúng</label>
              <div class="grid grid-cols-4 gap-2">
                <button
                  v-for="letter in (['A', 'B', 'C', 'D'] as const)"
                  :key="letter"
                  type="button"
                  @click="form.correctAnswer = letter"
                  class="py-2 rounded-lg text-xs font-semibold border transition cursor-pointer"
                  :class="form.correctAnswer === letter
                    ? 'bg-[var(--color-ok)] text-white border-[var(--color-ok)]'
                    : 'bg-[var(--color-paper)] text-[var(--color-ink-2)] border-[var(--color-rule-2)] hover:bg-[var(--color-paper-2)]'"
                >
                  {{ letter }}
                </button>
              </div>
            </div>

            <div>
              <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">URL hình ảnh (tùy chọn)</label>
              <input
                v-model="form.imageUrl"
                type="text"
                placeholder="https://..."
                class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
              />
            </div>
          </div>

          <div class="flex items-center justify-end gap-2.5 pt-3 border-t border-[var(--color-rule)]">
            <button
              @click="closeEditModal"
              type="button"
              class="dossier-btn-secondary px-4 py-2 rounded-lg text-sm font-medium cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              :disabled="savingForm"
              class="dossier-btn-primary px-5 py-2 rounded-lg text-sm font-medium cursor-pointer disabled:opacity-50"
            >
              {{ savingForm ? 'Đang lưu...' : (editingId ? 'Cập nhật' : 'Lưu câu hỏi') }}
            </button>
          </div>
        </form>
      </div>
    </div>

    <!-- Modal 2: Nhập hàng loạt từ Word/Excel -->
    <div
      v-if="showBulkModal"
      class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-[1px]"
      @click.self="closeBulkModal"
    >
      <div class="dossier-sheet rounded-2xl w-full max-w-3xl max-h-[90vh] overflow-y-auto p-5 sm:p-6 space-y-5">
        <div class="flex items-center justify-between pb-3 border-b border-[var(--color-rule)]">
          <div>
            <h2 class="text-lg font-semibold text-[var(--color-ink)]">Nhập hàng loạt từ Word / Excel</h2>
            <p class="text-xs text-[var(--color-muted)] mt-0.5">
              Phân tích nhanh câu hỏi trắc nghiệm từ văn bản Word hoặc file Excel (.xlsx, .xls, .csv).
            </p>
          </div>
          <button
            @click="closeBulkModal"
            type="button"
            class="p-1.5 rounded-lg text-[var(--color-muted)] hover:text-[var(--color-ink)] hover:bg-[var(--color-paper-2)] cursor-pointer"
            aria-label="Đóng"
          >
            <svg aria-hidden="true" class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <line x1="18" x2="6" y1="6" y2="18"/>
              <line x1="6" x2="18" y1="6" y2="18"/>
            </svg>
          </button>
        </div>

        <!-- Common Metadata -->
        <div class="grid grid-cols-1 sm:grid-cols-3 gap-3 p-3.5 rounded-xl bg-[var(--color-paper)] border border-[var(--color-rule)]">
          <div>
            <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">
              Môn học chung <span class="text-[var(--color-bad)]">*</span>
            </label>
            <input
              v-model="bulkMeta.subject"
              type="text"
              list="qbank-subjects-list"
              placeholder="VD: Cơ sở dữ liệu"
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            />
          </div>

          <div>
            <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">Chủ đề chung</label>
            <input
              v-model="bulkMeta.topic"
              type="text"
              placeholder="VD: Chuẩn hóa SQL"
              class="w-full px-3 py-2 rounded-lg text-sm bg-[var(--color-paper-card)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
            />
          </div>

          <div>
            <label class="block text-xs font-medium text-[var(--color-ink-2)] mb-1">Độ khó mặc định</label>
            <BaseSelect
              v-model="bulkMeta.difficulty"
              :options="difficultyFormOptions"
              size="sm"
              block
              aria-label="Chọn độ khó mặc định"
            />
          </div>
        </div>

        <!-- Source Mode Tabs -->
        <div class="flex items-center gap-2 border-b border-[var(--color-rule)] pb-3">
          <button
            type="button"
            @click="bulkTab = 'word'"
            class="px-3.5 py-1.5 rounded-lg text-xs font-semibold transition cursor-pointer"
            :class="bulkTab === 'word'
              ? 'bg-[var(--color-ink)] text-white'
              : 'bg-[var(--color-paper-2)] text-[var(--color-ink-2)] hover:bg-[var(--color-paper)]'"
          >
            Dán văn bản Word
          </button>
          <button
            type="button"
            @click="bulkTab = 'excel'"
            class="px-3.5 py-1.5 rounded-lg text-xs font-semibold transition cursor-pointer"
            :class="bulkTab === 'excel'
              ? 'bg-[var(--color-ink)] text-white'
              : 'bg-[var(--color-paper-2)] text-[var(--color-ink-2)] hover:bg-[var(--color-paper)]'"
          >
            Tải lên Excel (.xlsx)
          </button>
        </div>

        <!-- Tab 1: Word Text -->
        <div v-if="bulkTab === 'word'" class="space-y-2">
          <p class="text-xs text-[var(--color-muted)]">
            Hỗ trợ định dạng: <code class="font-mono">Câu 1: ...</code>, đáp án <code class="font-mono">A. ... B. ... C. ... D. ...</code>, đánh dấu <code class="font-mono">*A.</code> hoặc dòng <code class="font-mono">Đáp án: B</code>.
          </p>
          <textarea
            v-model="wordRawText"
            @input="handleParseWord"
            rows="6"
            placeholder="Câu 1: 1 + 1 bằng mấy?&#10;A. 1&#10;*B. 2&#10;C. 3&#10;D. 4"
            class="w-full px-3 py-2.5 rounded-lg text-xs sm:text-sm font-mono bg-[var(--color-paper)] border border-[var(--color-rule-2)] text-[var(--color-ink)] focus:outline-none focus:border-[var(--color-accent)]"
          ></textarea>
        </div>

        <!-- Tab 2: Excel Upload -->
        <div v-else class="space-y-3">
          <div class="flex flex-wrap items-center justify-between gap-3 p-4 rounded-xl border border-dashed border-[var(--color-rule-2)] bg-[var(--color-paper)]">
            <div class="space-y-0.5">
              <p class="text-sm font-medium text-[var(--color-ink)]">Chọn file Excel (.xlsx, .xls, .csv)</p>
              <p class="text-xs text-[var(--color-muted)]">Cột: Nội dung | Đáp án A | Đáp án B | Đáp án C | Đáp án D | Đáp án đúng (A/B/C/D)</p>
            </div>
            <div class="flex items-center gap-2">
              <button
                type="button"
                @click="downloadExcelTemplate"
                class="dossier-btn-secondary px-3 py-1.5 rounded-lg text-xs font-medium cursor-pointer"
              >
                Tải file mẫu
              </button>
              <button
                type="button"
                @click="excelInputRef?.click()"
                class="dossier-btn-primary px-3.5 py-1.5 rounded-lg text-xs font-medium cursor-pointer"
              >
                Chọn file
              </button>
              <input
                ref="excelInputRef"
                type="file"
                accept=".xlsx,.xls,.csv"
                class="hidden"
                @change="handleExcelUpload"
              />
            </div>
          </div>
        </div>

        <!-- Preview Parsed Questions -->
        <div class="space-y-2">
          <div class="flex items-center justify-between">
            <span class="text-xs font-semibold text-[var(--color-ink)]">
              Xem trước câu hỏi hợp lệ (<span class="num">{{ bulkPreview.length }}</span>)
            </span>
            <button
              v-if="bulkPreview.length > 0"
              type="button"
              @click="clearBulkPreview"
              class="text-xs text-[var(--color-bad)] hover:underline cursor-pointer"
            >
              Xóa danh sách
            </button>
          </div>

          <div
            v-if="bulkPreview.length === 0"
            class="p-5 rounded-xl bg-[var(--color-paper)] border border-[var(--color-rule)] text-center text-xs text-[var(--color-muted)]"
          >
            Chưa có câu hỏi nào được phân tích.
          </div>

          <div v-else class="max-h-56 overflow-y-auto space-y-2 pr-1">
            <div
              v-for="(pq, idx) in bulkPreview"
              :key="idx"
              class="p-3 rounded-lg bg-[var(--color-paper)] border border-[var(--color-rule)] text-xs space-y-1"
            >
              <div class="flex items-start justify-between gap-2">
                <p class="font-medium text-[var(--color-ink)]">
                  <span class="font-mono text-[var(--color-muted)] mr-1">#{{ idx + 1 }}</span>
                  {{ pq.content }}
                </p>
                <span class="px-1.5 py-0.5 rounded bg-[var(--color-ok-soft)] text-[var(--color-ok)] border border-[var(--color-ok-border)] font-mono font-bold shrink-0">
                  {{ pq.correctAnswer }}
                </span>
              </div>
              <p class="text-[var(--color-muted)] truncate">
                A. {{ pq.optA }} | B. {{ pq.optB }} | C. {{ pq.optC }} | D. {{ pq.optD }}
              </p>
            </div>
          </div>
        </div>

        <div class="flex items-center justify-end gap-2.5 pt-3 border-t border-[var(--color-rule)]">
          <button
            @click="closeBulkModal"
            type="button"
            class="dossier-btn-secondary px-4 py-2 rounded-lg text-sm font-medium cursor-pointer"
          >
            Hủy
          </button>
          <button
            type="button"
            @click="submitBulkImport"
            :disabled="savingBulk || bulkPreview.length === 0"
            class="dossier-btn-primary px-5 py-2 rounded-lg text-sm font-medium cursor-pointer disabled:opacity-50"
          >
            {{ savingBulk ? 'Đang nhập...' : `Nhập ${bulkPreview.length} câu hỏi` }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useToast } from 'vue-toastification'
import api from '../api/axios'
import BaseSelect, { type SelectOption } from '../components/BaseSelect.vue'
import { parseWordText, type QuestionForm } from '../utils/questionParser'

interface QuestionBankItem {
  id: number
  subject: string
  topic: string
  difficulty: 'Easy' | 'Medium' | 'Hard' | string
  content: string
  optionsJSON: string | string[]
  correctAnswer: string
  points: number
  imageUrl?: string | null
  createdAt?: string
}

interface QuestionBankStats {
  total: number
  easy: number
  medium: number
  hard: number
}

const toast = useToast()

const loading = ref(false)
const items = ref<QuestionBankItem[]>([])
const subjects = ref<string[]>([])
const stats = ref<QuestionBankStats>({ total: 0, easy: 0, medium: 0, hard: 0 })

// Filters
const searchQuery = ref('')
const selectedSubject = ref<string>('')
const selectedDifficulty = ref<string>('')

const difficultyFilterOptions: SelectOption[] = [
  { value: '', label: 'Tất cả' },
  { value: 'Easy', label: 'Dễ (Easy)' },
  { value: 'Medium', label: 'Trung bình (Medium)' },
  { value: 'Hard', label: 'Khó (Hard)' }
]

const difficultyFormOptions: SelectOption[] = [
  { value: 'Easy', label: 'Dễ (Easy)' },
  { value: 'Medium', label: 'Trung bình (Medium)' },
  { value: 'Hard', label: 'Khó (Hard)' }
]

const subjectFilterOptions = computed<SelectOption[]>(() => [
  { value: '', label: 'Tất cả môn học' },
  ...subjects.value.map(s => ({ value: s, label: s }))
])

const hasActiveFilters = computed(() =>
  Boolean(searchQuery.value.trim() || selectedSubject.value || selectedDifficulty.value)
)

let searchTimer: ReturnType<typeof setTimeout> | null = null
const debouncedFetch = () => {
  if (searchTimer) clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    fetchQuestions()
  }, 250)
}

const fetchQuestions = async () => {
  loading.value = true
  try {
    const params: Record<string, string> = {}
    if (selectedSubject.value) params.subject = selectedSubject.value
    if (selectedDifficulty.value) params.difficulty = selectedDifficulty.value
    if (searchQuery.value.trim()) params.search = searchQuery.value.trim()

    const res = await api.get('/QuestionBank', { params })
    items.value = res.data?.items || []
    subjects.value = res.data?.subjects || []
    stats.value = res.data?.stats || { total: 0, easy: 0, medium: 0, hard: 0 }
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể tải ngân hàng câu hỏi.')
  } finally {
    loading.value = false
  }
}

const resetFilters = () => {
  searchQuery.value = ''
  selectedSubject.value = ''
  selectedDifficulty.value = ''
  fetchQuestions()
}

// Helpers for optionsJSON & difficulty display
const parseOptionsList = (raw: string | string[]) => {
  let arr: string[] = []
  if (Array.isArray(raw)) {
    arr = raw
  } else if (typeof raw === 'string') {
    try {
      const parsed = JSON.parse(raw)
      if (Array.isArray(parsed)) arr = parsed
    } catch {
      arr = []
    }
  }

  const letters = ['A', 'B', 'C', 'D'] as const
  return letters.map((letter, idx) => {
    const rawStr = arr[idx] ? String(arr[idx]) : ''
    const match = rawStr.match(/^[A-D]\s*[\.:\)]\s*(.*)$/i)
    return {
      letter,
      text: match ? match[1].trim() : rawStr.trim()
    }
  })
}

const buildOptionsJSON = (q: { optA: string; optB: string; optC: string; optD: string }) => {
  const opts = [
    q.optA.trim() ? `A. ${q.optA.trim()}` : '',
    q.optB.trim() ? `B. ${q.optB.trim()}` : '',
    q.optC.trim() ? `C. ${q.optC.trim()}` : '',
    q.optD.trim() ? `D. ${q.optD.trim()}` : ''
  ].filter(Boolean)
  return JSON.stringify(opts)
}

const isCorrectOption = (correctAnswer: string, letter: string) => {
  const norm = (correctAnswer || '').trim().toUpperCase().charAt(0)
  return norm === letter
}

const difficultyLabel = (diff: string) => {
  if (diff === 'Easy') return 'Dễ'
  if (diff === 'Medium') return 'Trung bình'
  if (diff === 'Hard') return 'Khó'
  return diff || 'Trung bình'
}

const difficultyBadgeClass = (diff: string) => {
  if (diff === 'Easy') return 'bg-[var(--color-ok-soft)] text-[var(--color-ok)] border-[var(--color-ok-border)]'
  if (diff === 'Hard') return 'bg-[var(--color-bad-soft)] text-[var(--color-bad)] border-[var(--color-bad-border)]'
  return 'bg-[var(--color-warn-soft)] text-[var(--color-warn)] border-[var(--color-warn-border)]'
}

// Create / Edit Modal
const showEditModal = ref(false)
const editingId = ref<number | null>(null)
const savingForm = ref(false)

const form = ref({
  subject: '',
  topic: '',
  difficulty: 'Medium',
  content: '',
  optA: '',
  optB: '',
  optC: '',
  optD: '',
  correctAnswer: 'A',
  imageUrl: ''
})

const openCreateModal = () => {
  editingId.value = null
  form.value = {
    subject: selectedSubject.value || '',
    topic: '',
    difficulty: selectedDifficulty.value || 'Medium',
    content: '',
    optA: '',
    optB: '',
    optC: '',
    optD: '',
    correctAnswer: 'A',
    imageUrl: ''
  }
  showEditModal.value = true
}

const openEditModal = (item: QuestionBankItem) => {
  editingId.value = item.id
  const parsed = parseOptionsList(item.optionsJSON)
  form.value = {
    subject: item.subject || '',
    topic: item.topic || '',
    difficulty: item.difficulty || 'Medium',
    content: item.content || '',
    optA: parsed[0]?.text || '',
    optB: parsed[1]?.text || '',
    optC: parsed[2]?.text || '',
    optD: parsed[3]?.text || '',
    correctAnswer: (item.correctAnswer || 'A').trim().toUpperCase().charAt(0) || 'A',
    imageUrl: item.imageUrl || ''
  }
  showEditModal.value = true
}

const closeEditModal = () => {
  showEditModal.value = false
}

const submitQuestionForm = async () => {
  if (!form.value.subject.trim() || !form.value.content.trim()) {
    toast.warning('Vui lòng nhập môn học và nội dung câu hỏi.')
    return
  }

  savingForm.value = true
  try {
    const payload = {
      subject: form.value.subject.trim(),
      topic: form.value.topic.trim(),
      difficulty: form.value.difficulty || 'Medium',
      content: form.value.content.trim(),
      optionsJSON: buildOptionsJSON(form.value),
      correctAnswer: form.value.correctAnswer,
      points: 1,
      imageUrl: form.value.imageUrl.trim() || null
    }

    if (editingId.value) {
      await api.put(`/QuestionBank/${editingId.value}`, payload)
      toast.success('Đã cập nhật câu hỏi!')
    } else {
      await api.post('/QuestionBank', payload)
      toast.success('Đã thêm câu hỏi vào ngân hàng!')
    }
    closeEditModal()
    await fetchQuestions()
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể lưu câu hỏi.')
  } finally {
    savingForm.value = false
  }
}

// Delete
const deletingId = ref<number | null>(null)
const handleDelete = async (item: QuestionBankItem) => {
  if (!window.confirm('Bạn có chắc muốn xóa câu hỏi này khỏi ngân hàng?')) return
  deletingId.value = item.id
  try {
    await api.delete(`/QuestionBank/${item.id}`)
    toast.success('Đã xóa câu hỏi.')
    await fetchQuestions()
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể xóa câu hỏi.')
  } finally {
    deletingId.value = null
  }
}

// Bulk Import Modal (Word / Excel)
const showBulkModal = ref(false)
const bulkTab = ref<'word' | 'excel'>('word')
const wordRawText = ref('')
const bulkPreview = ref<QuestionForm[]>([])
const savingBulk = ref(false)
const excelInputRef = ref<HTMLInputElement | null>(null)

const bulkMeta = ref({
  subject: '',
  topic: '',
  difficulty: 'Medium'
})

const openBulkModal = () => {
  bulkMeta.value = {
    subject: selectedSubject.value || '',
    topic: '',
    difficulty: selectedDifficulty.value || 'Medium'
  }
  wordRawText.value = ''
  bulkPreview.value = []
  bulkTab.value = 'word'
  showBulkModal.value = true
}

const closeBulkModal = () => {
  showBulkModal.value = false
}

const clearBulkPreview = () => {
  wordRawText.value = ''
  bulkPreview.value = []
}

const handleParseWord = () => {
  bulkPreview.value = parseWordText(wordRawText.value)
}

const downloadExcelTemplate = async () => {
  const XLSX = await import('xlsx')
  const ws = XLSX.utils.aoa_to_sheet([
    ['Nội dung câu hỏi', 'Đáp án A', 'Đáp án B', 'Đáp án C', 'Đáp án D', 'Đáp án đúng (A/B/C/D)'],
    ['1 + 1 bằng mấy?', '1', '2', '3', '4', 'B'],
    ['Thủ đô của Việt Nam là?', 'Hà Nội', 'Hồ Chí Minh', 'Đà Nẵng', 'Hải Phòng', 'A']
  ])
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'Template')
  XLSX.writeFile(wb, 'Mau_Ngan_Hang_Cau_Hoi.xlsx')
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
      const rows = XLSX.utils.sheet_to_json(firstSheet, { header: 1 }) as any[][]

      const parsed: QuestionForm[] = []
      for (let i = 1; i < rows.length; i++) {
        const row = rows[i]
        if (!row || row.length < 6 || !row[0]) continue

        const rawAns = String(row[5] || 'A').trim().toUpperCase().replace(/[^A-D]/g, '')
        const normalizedAns = ['A', 'B', 'C', 'D'].includes(rawAns.charAt(0)) ? rawAns.charAt(0) : 'A'

        parsed.push({
          content: String(row[0] || '').trim(),
          optA: String(row[1] || '').trim(),
          optB: String(row[2] || '').trim(),
          optC: String(row[3] || '').trim(),
          optD: String(row[4] || '').trim(),
          correctAnswer: normalizedAns
        })
      }

      if (parsed.length > 0) {
        bulkPreview.value = parsed
        toast.success(`Đã đọc ${parsed.length} câu hỏi từ file Excel!`)
      } else {
        toast.warning('Không tìm thấy dữ liệu hợp lệ trong file Excel.')
      }
    } catch {
      toast.error('Lỗi khi đọc file Excel!')
    } finally {
      if (excelInputRef.value) excelInputRef.value.value = ''
    }
  }
  reader.readAsArrayBuffer(file)
}

const submitBulkImport = async () => {
  if (!bulkMeta.value.subject.trim()) {
    toast.warning('Vui lòng nhập Môn học chung trước khi lưu.')
    return
  }
  if (bulkPreview.value.length === 0) {
    toast.warning('Chưa có câu hỏi nào để nhập.')
    return
  }
  if (bulkPreview.value.length > 500) {
    toast.warning('Mỗi lần nhập tối đa 500 câu hỏi.')
    return
  }

  savingBulk.value = true
  try {
    await api.post('/QuestionBank/bulk', {
      subject: bulkMeta.value.subject.trim(),
      topic: bulkMeta.value.topic.trim(),
      difficulty: bulkMeta.value.difficulty || 'Medium',
      questions: bulkPreview.value.map(q => ({
        content: q.content,
        optionsJSON: buildOptionsJSON(q),
        correctAnswer: q.correctAnswer || 'A',
        points: 1,
        imageUrl: q.imageUrl || null
      }))
    })
    toast.success(`Đã nhập thành công ${bulkPreview.value.length} câu hỏi vào ngân hàng!`)
    closeBulkModal()
    await fetchQuestions()
  } catch (err: any) {
    toast.error(err?.response?.data?.message || 'Không thể nhập hàng loạt câu hỏi.')
  } finally {
    savingBulk.value = false
  }
}

onMounted(() => {
  fetchQuestions()
})
</script>
