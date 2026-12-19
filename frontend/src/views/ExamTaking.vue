<template>
  <!-- Pre-Exam Onboarding Modal OR Schedule Window Screens -->
  <div v-if="!hasStarted" class="min-h-screen flex items-center justify-center bg-zinc-100/80 p-4 sm:p-6 font-sans text-zinc-800">
    
    <!-- CASE A: Phòng chờ ca thi (Chưa đến giờ mở) -->
    <div v-if="timingStatus === 'waiting'" class="w-full max-w-2xl bg-white rounded-3xl shadow-xl border border-zinc-200 overflow-hidden text-center">
      <!-- Waiting Header -->
      <div class="bg-[var(--color-board)] text-[var(--color-board-type)] p-8 sm:p-10 relative">
        <div class="inline-flex items-center gap-2 px-3.5 py-1.5 rounded-full bg-white/10 border border-white/20 text-xs font-semibold text-[var(--color-graphite-muted)] mb-4">
          <span class="w-2 h-2 rounded-full bg-emerald-400"></span>
          Phòng chờ khảo thí trực tuyến EduGuard
        </div>
        <h1 class="text-2xl sm:text-3xl font-semibold text-white leading-tight">
          {{ examData?.title || 'Phòng thi trực tuyến' }}
        </h1>
        <p class="text-[var(--color-graphite-muted)] text-xs sm:text-sm mt-2 max-w-lg mx-auto">
          Ca thi chưa đến giờ mở. Hệ thống sẽ tự động kích hoạt phòng thi và chuyển vào bước điểm danh ngay khi đồng hồ đếm ngược kết thúc.
        </p>

        <!-- Big Countdown Clock -->
        <div class="mt-8 flex items-center justify-center gap-3 sm:gap-4 num">
          <div class="bg-white/10 border border-white/20 rounded-xl p-3 sm:p-4 min-w-[70px] sm:min-w-[85px]">
            <span class="text-3xl sm:text-4xl font-semibold text-white block">{{ formatWaitingCountdown(waitingCountdownSeconds).h }}</span>
            <span class="text-[11px] font-medium text-[var(--color-graphite-muted)]">Giờ</span>
          </div>
          <span class="text-2xl sm:text-3xl font-semibold text-[var(--color-graphite-muted)]">:</span>
          <div class="bg-white/10 border border-white/20 rounded-xl p-3 sm:p-4 min-w-[70px] sm:min-w-[85px]">
            <span class="text-3xl sm:text-4xl font-semibold text-white block">{{ formatWaitingCountdown(waitingCountdownSeconds).m }}</span>
            <span class="text-[11px] font-medium text-[var(--color-graphite-muted)]">Phút</span>
          </div>
          <span class="text-2xl sm:text-3xl font-semibold text-[var(--color-graphite-muted)]">:</span>
          <div class="bg-white/10 border border-white/20 rounded-xl p-3 sm:p-4 min-w-[70px] sm:min-w-[85px]">
            <span class="text-3xl sm:text-4xl font-semibold text-amber-300 block">{{ formatWaitingCountdown(waitingCountdownSeconds).s }}</span>
            <span class="text-[11px] font-medium text-[var(--color-graphite-muted)]">Giây</span>
          </div>
        </div>
      </div>

      <!-- Schedule Details & Instructions -->
      <div class="p-6 sm:p-8 space-y-5 text-left">
        <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs bg-zinc-50 p-4 rounded-2xl border border-zinc-200">
          <div>
            <span class="font-semibold text-zinc-500 block mb-0.5">Thời gian mở ca thi:</span>
            <span class="font-bold text-zinc-900 text-sm">{{ formatDateTime(examData?.startTime) }}</span>
          </div>
          <div>
            <span class="font-semibold text-zinc-500 block mb-0.5">Thời gian đóng ca thi:</span>
            <span class="font-bold text-zinc-900 text-sm">{{ formatDateTime(examData?.endTime) }}</span>
          </div>
          <div class="pt-2 border-t border-zinc-200 sm:col-span-2 flex items-center justify-between">
            <span class="text-zinc-600 font-semibold">Thời lượng làm bài: <strong class="text-[var(--color-accent)]">{{ examData?.durationMinutes }} phút</strong></span>
            <span class="text-amber-800 font-bold bg-amber-50 px-2.5 py-1 rounded-lg border border-amber-200">
              Vào trễ tối đa: {{ examData?.lateToleranceMinutes || 15 }} phút
            </span>
          </div>
        </div>

        <div class="p-4 rounded-2xl bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] text-xs text-[var(--color-ink)] space-y-1.5">
          <p class="font-bold flex items-center gap-1.5 text-[var(--color-accent)]">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
            Chuẩn bị trước khi ca thi mở cổng:
          </p>
          <ul class="list-disc list-inside space-y-1 text-[var(--color-ink)] text-[11px] leading-relaxed">
            <li>Đảm bảo webcam và micro hoạt động tốt để quét khuôn mặt điểm danh.</li>
            <li>Sắp xếp không gian yên tĩnh, đủ ánh sáng và ổn định đường truyền mạng.</li>
            <li>Trang web sẽ tự chuyển bước điểm danh khi hết giờ đếm ngược, bạn không cần nhấn F5.</li>
          </ul>
        </div>

        <div class="pt-2 flex justify-center">
          <button 
            @click="$router.push('/student')" 
            class="px-6 py-2.5 bg-zinc-100 hover:bg-zinc-200 text-zinc-700 font-bold text-xs rounded-xl transition-colors cursor-pointer"
          >
            ← Quay lại Cổng Thí Sinh
          </button>
        </div>
      </div>
    </div>

    <!-- CASE B: Từ chối do đến trễ quá thời gian quy định (Late Entry Policy) -->
    <div v-else-if="timingStatus === 'too_late'" class="w-full max-w-xl bg-white rounded-3xl shadow-xl border border-rose-200 overflow-hidden text-center p-8 sm:p-10">
      <div class="w-16 h-16 rounded-full bg-rose-100 text-rose-600 flex items-center justify-center mx-auto mb-4 border border-rose-200">
        <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
        </svg>
      </div>

      <div class="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-rose-50 border border-rose-200 text-rose-700 font-bold text-xs uppercase tracking-wider mb-2">
        Quy chế thi chuẩn Đại học
      </div>

      <h1 class="text-2xl font-black text-zinc-900 mb-2">
        Đã quá thời gian cho phép vào phòng thi
      </h1>

      <p class="text-zinc-600 text-xs sm:text-sm leading-relaxed max-w-md mx-auto mb-6">
        Căn cứ theo quy chế khảo thí, thí sinh đến trễ quá <strong class="text-rose-700">{{ examData?.lateToleranceMinutes || 15 }} phút</strong> sau giờ mở đề thi (<span class="font-bold text-zinc-800">{{ formatDateTime(examData?.startTime) }}</span>) sẽ không được phép tham gia bài thi. Cổng phòng thi đã tự động khóa.
      </p>

      <div class="bg-zinc-50 p-4 rounded-2xl border border-zinc-200 text-xs text-left mb-6 space-y-1.5">
        <div class="flex justify-between">
          <span class="text-zinc-500">Kỳ thi / Học phần:</span>
          <span class="font-bold text-zinc-900">{{ examData?.title }}</span>
        </div>
        <div class="flex justify-between">
          <span class="text-zinc-500">Thời gian mở ca thi:</span>
          <span class="font-bold text-zinc-800">{{ formatDateTime(examData?.startTime) }}</span>
        </div>
        <div class="flex justify-between">
          <span class="text-zinc-500">Hạn chót vào thi:</span>
          <span class="font-bold text-rose-700">{{ formatLateLimitTime() }}</span>
        </div>
      </div>

      <button 
        @click="$router.push('/student')" 
        class="w-full sm:w-auto px-8 py-3 bg-zinc-900 hover:bg-zinc-800 text-white font-bold text-xs rounded-xl shadow-md transition-colors cursor-pointer"
      >
        Quay lại Cổng Thí Sinh
      </button>
    </div>

    <!-- CASE C: Ca thi đã kết thúc -->
    <div v-else-if="timingStatus === 'ended'" class="w-full max-w-lg bg-white rounded-3xl shadow-xl border border-zinc-200 text-center p-8">
      <div class="w-14 h-14 rounded-full bg-zinc-100 text-zinc-500 flex items-center justify-center mx-auto mb-3">
        <svg class="w-7 h-7" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
        </svg>
      </div>
      <h1 class="text-xl font-bold text-zinc-900 mb-1">Ca thi đã kết thúc</h1>
      <p class="text-xs text-zinc-500 mb-6">Thời gian làm bài cho ca thi này đã kết thúc lúc {{ formatDateTime(examData?.endTime) }}.</p>
      <button @click="$router.push('/student')" class="px-6 py-2.5 bg-zinc-900 text-white font-bold text-xs rounded-xl cursor-pointer">
        Quay lại Cổng Thí Sinh
      </button>
    </div>

    <!-- STEP 1: Nội quy & Cam kết -->
    <div v-else-if="onboardingStep === 1" class="w-full max-w-4xl bg-white rounded-2xl shadow-sm border border-zinc-200 overflow-hidden">
      <!-- Card Header: Title & Info Strip -->
      <div class="px-6 py-4 border-b border-zinc-100 flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-white">
        <div>
          <div class="flex items-center gap-2 text-xs font-bold uppercase tracking-wider text-[var(--color-accent)] mb-0.5">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
            </svg>
            Phòng thi trực tuyến EduGuard • Bước 1/2
          </div>
          <h1 class="text-2xl font-black text-zinc-900 leading-tight">
            {{ examData?.title || 'Nội quy & Hướng dẫn làm bài' }}
          </h1>
        </div>
        
        <div class="flex items-center gap-3 text-sm font-semibold text-zinc-700 bg-zinc-50 border border-zinc-200/80 px-4 py-2 rounded-xl shrink-0">
          <span class="flex items-center gap-1.5 text-[var(--color-accent)] font-bold">
            <svg class="w-4 h-4 text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>
            {{ examData?.durationMinutes || 60 }} phút
          </span>
          <span class="text-zinc-300">|</span>
          <span class="flex items-center gap-1.5 text-zinc-800 font-bold">
            <svg class="w-4 h-4 text-zinc-500" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" /></svg>
            {{ questions.length }} câu hỏi
          </span>
        </div>
      </div>

      <!-- Mode badges strip (Shuffle questions / Shuffle options) -->
      <div v-if="examData?.shuffleQuestions || examData?.shuffleOptions" class="px-6 py-2.5 bg-zinc-50 border-b border-zinc-100 flex flex-wrap items-center gap-2 text-xs">
        <span class="text-zinc-500 font-semibold">Chế độ khảo thí:</span>
        <span v-if="examData?.shuffleQuestions" class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] text-[var(--color-accent)] font-bold">
          🔀 Xáo trộn câu hỏi ngẫu nhiên
        </span>
        <span v-if="examData?.shuffleOptions" class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full bg-[var(--color-warn-soft)] border border-[var(--color-warn-border)] text-[var(--color-warn)] font-bold">
          🔀 Xáo trộn thứ tự đáp án (A,B,C,D)
        </span>
      </div>

      <!-- Card Body: 2-Column Rules Grid + Notice -->
      <div class="p-6 py-5 space-y-4">
        <div class="flex items-center justify-between">
          <p class="text-sm font-bold text-zinc-700 uppercase tracking-wider">Nội quy bắt buộc đối với thí sinh:</p>
          <span class="text-xs text-zinc-500 font-medium">Vui lòng đọc kỹ trước khi tiếp tục</span>
        </div>
        
        <!-- 2x2 Grid for Rules -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-3 text-sm">
          <div class="flex items-start gap-3 p-3.5 rounded-xl bg-zinc-50/80 border border-zinc-100 hover:border-zinc-200 transition-colors">
            <div class="w-6 h-6 rounded-full bg-[var(--color-accent-soft)] text-[var(--color-accent)] flex items-center justify-center text-xs font-bold shrink-0 mt-0.5">1</div>
            <div>
              <p class="font-bold text-zinc-900 text-sm leading-snug">Bật toàn màn hình (Fullscreen)</p>
              <p class="text-xs text-zinc-600 mt-1 leading-relaxed">
                Hệ thống tự động bật toàn màn hình khi bắt đầu. Mọi thao tác thoát chế độ này sẽ bị tính vi phạm.
              </p>
            </div>
          </div>

          <div class="flex items-start gap-3 p-3.5 rounded-xl bg-zinc-50/80 border border-zinc-100 hover:border-zinc-200 transition-colors">
            <div class="w-6 h-6 rounded-full bg-[var(--color-accent-soft)] text-[var(--color-accent)] flex items-center justify-center text-xs font-bold shrink-0 mt-0.5">2</div>
            <div>
              <p class="font-bold text-zinc-900 text-sm leading-snug">Không chuyển Tab hoặc thu nhỏ trình duyệt</p>
              <p class="text-xs text-zinc-600 mt-1 leading-relaxed">
                Nghiêm cấm mở tab mới, tra cứu tài liệu hoặc chuyển sang bất kỳ cửa sổ hay phần mềm nào khác.
              </p>
            </div>
          </div>

          <div class="flex items-start gap-3 p-3.5 rounded-xl bg-zinc-50/80 border border-zinc-100 hover:border-zinc-200 transition-colors">
            <div class="w-6 h-6 rounded-full bg-[var(--color-accent-soft)] text-[var(--color-accent)] flex items-center justify-center text-xs font-bold shrink-0 mt-0.5">3</div>
            <div>
              <p class="font-bold text-zinc-900 text-sm leading-snug">Tự động lưu bài đám mây</p>
              <p class="text-xs text-zinc-600 mt-1 leading-relaxed">
                Mỗi câu trả lời đều được lưu tức thời. Nếu gặp sự cố mạng hoặc tắt nhầm máy, bài làm được khôi phục 100%.
              </p>
            </div>
          </div>

          <div class="flex items-start gap-3 p-3.5 rounded-xl bg-zinc-50/80 border border-zinc-100 hover:border-zinc-200 transition-colors">
            <div class="w-6 h-6 rounded-full bg-[var(--color-accent-soft)] text-[var(--color-accent)] flex items-center justify-center text-xs font-bold shrink-0 mt-0.5">4</div>
            <div>
              <p class="font-bold text-zinc-900 text-sm leading-snug">Điểm danh khuôn mặt & Giám sát AI</p>
              <p class="text-xs text-zinc-600 mt-1 leading-relaxed">
                Chụp ảnh điểm danh đối soát danh tính trước khi vào thi và giữ camera luôn nhận diện thí sinh.
              </p>
            </div>
          </div>

          <div class="flex items-start gap-3 p-3.5 rounded-xl bg-rose-50/70 border border-rose-200 hover:border-rose-300 transition-colors md:col-span-2">
            <div class="w-6 h-6 rounded-full bg-rose-600 text-white flex items-center justify-center text-xs font-bold shrink-0 mt-0.5">5</div>
            <div>
              <p class="font-bold text-rose-900 text-sm leading-snug">Vô hiệu hóa chuột phải &amp; chặn phím tắt gian lận</p>
              <p class="text-xs text-rose-700 mt-1 leading-relaxed">
                Chuột phải được vô hiệu hóa tự động trong suốt thời gian làm bài. Nghiêm cấm sao chép/dán (Ctrl+C, Ctrl+V, Ctrl+A), in ấn (Ctrl+P) và mở DevTools (F12/Inspect). Mọi hành vi cố tình dùng phím tắt cấm sẽ bị chụp ảnh màn hình và gửi biên bản cho Giám thị.
              </p>
            </div>
          </div>
        </div>

        <!-- Compact Notice Box -->
        <div
          v-if="requireAiProctoring"
          class="p-3.5 rounded-xl bg-amber-50 border border-amber-200/80 flex items-center gap-3 text-xs text-amber-950 font-medium leading-relaxed"
        >
          <svg class="w-5 h-5 text-amber-600 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
          </svg>
          <div>
            <strong>Lưu ý:</strong> Hệ thống tự động ghi lại bằng chứng khi phát hiện bất thường.
            <span v-if="maxViolations > 0">
              Vi phạm nghiêm trọng (rời tab, thoát toàn màn hình, nhiều người, đổi người, mất mặt lâu) <strong class="text-red-700 font-bold">từ {{ maxViolations }} lần</strong> sẽ tự động đình chỉ và nộp bài. Các cảnh báo hành vi (âm thanh môi trường, quay đầu, liếc mắt) chỉ lưu nhật ký để Giám thị hậu kiểm, không tự khóa bài.
            </span>
            <span v-else>
              Hệ thống ghi nhận toàn bộ vi phạm và cảnh báo vào nhật ký để Giám thị hậu kiểm (không tự thu bài).
            </span>
          </div>
        </div>
        <div
          v-else
          class="p-3.5 rounded-xl bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] flex items-center gap-3 text-xs text-[var(--color-ink)] font-medium leading-relaxed"
        >
          <svg class="w-5 h-5 text-[var(--color-accent)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
          <div>
            <strong>Chế độ thi tiêu chuẩn:</strong> Kỳ thi này không yêu cầu bật Camera, Micro hoặc Chia sẻ màn hình giám sát AI. Bạn có thể bắt đầu làm bài ngay sau khi xác nhận nội quy.
          </div>
        </div>

        <!-- Privacy & Personal Data Consent Notice -->
        <div
          v-if="requireAiProctoring"
          class="p-4 rounded-xl bg-zinc-50 border border-zinc-200 space-y-2 text-xs text-zinc-700"
        >
          <div class="flex items-center gap-2 font-bold text-zinc-900">
            <svg class="w-4 h-4 text-[var(--color-accent)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
            </svg>
            <span>Thông báo Quyền riêng tư &amp; Bảo vệ Dữ liệu Cá nhân</span>
          </div>
          <ul class="space-y-1 pl-6 list-disc text-zinc-600 leading-relaxed">
            <li><strong class="text-zinc-800">Dữ liệu ghi nhận:</strong> Ảnh khuôn mặt điểm danh, khung hình webcam, ảnh chụp màn hình và đoạn âm thanh ngắn <em>chỉ khi phát hiện bất thường</em>.</li>
            <li><strong class="text-zinc-800">Mục đích &amp; Phạm vi:</strong> Chỉ phục vụ xác minh danh tính và đảm bảo công bằng kỳ thi; chỉ Giảng viên phụ trách và Hội đồng thi được quyền xem.</li>
            <li><strong class="text-zinc-800">Bảo mật lưu trữ:</strong> Dữ liệu được truyền tải mã hóa và lưu trữ bảo mật trên Cloud Storage; không chia sẻ cho bên thứ ba ngoài mục đích khảo thí.</li>
          </ul>
        </div>
      </div>

      <!-- Card Footer: Integrity Pledge + Privacy Consent + Next Button -->
      <div class="px-6 py-4 bg-zinc-50/80 border-t border-zinc-100 flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div class="space-y-2.5">
          <label class="flex items-start gap-2.5 cursor-pointer select-none">
            <input type="checkbox" v-model="hasAgreedRules" class="w-4 h-4 mt-0.5 rounded border-zinc-300 text-[var(--color-accent)] focus:ring-[var(--color-accent)] cursor-pointer shrink-0">
            <span class="text-sm font-semibold text-zinc-800 leading-snug">
              Tôi đã đọc, hiểu rõ nội quy và cam kết làm bài trung thực.
            </span>
          </label>

          <label v-if="requireAiProctoring" class="flex items-start gap-2.5 cursor-pointer select-none">
            <input type="checkbox" v-model="hasAgreedPrivacy" class="w-4 h-4 mt-0.5 rounded border-zinc-300 text-[var(--color-accent)] focus:ring-[var(--color-accent)] cursor-pointer shrink-0">
            <span class="text-sm font-semibold text-zinc-800 leading-snug">
              Tôi đồng ý cho phép hệ thống ghi nhận dữ liệu camera, màn hình và âm thanh phục vụ giám sát thi theo thông báo trên.
            </span>
          </label>
        </div>

        <div class="flex items-center gap-3 w-full sm:w-auto shrink-0 justify-end">
          <button 
            @click="$router.back()" 
            class="px-4 py-2 text-sm font-semibold text-zinc-600 hover:text-zinc-900 transition-colors cursor-pointer"
          >
            ← Quay lại
          </button>

          <div v-if="isLoadingExam" class="flex items-center gap-2 px-5 py-2 rounded-xl bg-zinc-200 text-zinc-600 text-sm font-semibold">
            <svg class="animate-spin w-4 h-4 text-[var(--color-accent)]" fill="none" viewBox="0 0 24 24">
              <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
              <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
            </svg>
            Đang nạp đề...
          </div>

          <button 
            v-else-if="requireAiProctoring"
            @click="goToStep2Checkin" 
            :disabled="!canProceedStep1"
            class="px-6 py-2 rounded-xl font-bold text-sm text-white transition-all shadow-sm flex items-center justify-center gap-2 disabled:opacity-40 disabled:cursor-not-allowed cursor-pointer"
            :class="canProceedStep1 ? 'bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] shadow-none' : 'bg-zinc-400'"
          >
            <span>ĐIỂM DANH KHUÔN MẶT →</span>
          </button>

          <button
            v-else
            @click="startExamWithoutProctoring"
            :disabled="!canProceedStep1"
            class="px-6 py-2 rounded-xl font-bold text-sm text-white transition-all shadow-sm flex items-center justify-center gap-2 disabled:opacity-40 disabled:cursor-not-allowed cursor-pointer"
            :class="canProceedStep1 ? 'bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] shadow-none' : 'bg-zinc-400'"
          >
            <span>BẮT ĐẦU LÀM BÀI →</span>
          </button>
        </div>
      </div>
    </div>

    <!-- STEP 2: Điểm danh khuôn mặt đầu vào (Face Check-in Onboarding) -->
    <div v-else-if="onboardingStep === 2" class="w-full max-w-4xl bg-white rounded-2xl shadow-sm border border-zinc-200 overflow-hidden">
      <!-- Card Header -->
      <div class="px-6 py-4 border-b border-zinc-100 flex items-center justify-between bg-white">
        <div>
          <div class="flex items-center gap-2 text-xs font-bold uppercase tracking-wider text-emerald-600 mb-0.5">
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5.121 17.804A13.937 13.937 0 0112 16c2.5 0 4.847.655 6.879 1.804M15 10a3 3 0 11-6 0 3 3 0 016 0zm6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            Bước 2/2: Điểm danh Khuôn mặt & Đối soát Danh tính
          </div>
          <h2 class="text-xl font-black text-zinc-900 leading-tight">
            Xác thực thí sinh trước khi vào làm bài
          </h2>
        </div>

        <button 
          @click="backToStep1" 
          class="text-xs font-bold text-zinc-500 hover:text-zinc-900 transition-colors flex items-center gap-1 cursor-pointer"
        >
          ← Quay lại Bước 1
        </button>
      </div>

      <!-- Card Body: Webcam Box & Information -->
      <div class="p-6 grid grid-cols-1 md:grid-cols-12 gap-6 items-center">
        <!-- Left: Webcam Camera Frame with Oval Guide -->
        <div class="md:col-span-7 flex flex-col items-center">
          <div class="relative w-full max-w-md aspect-4/3 rounded-2xl overflow-hidden bg-black border-2 transition-all flex items-center justify-center shadow-inner"
               :class="faceMatchStatus === 'matched' ? 'border-emerald-500 ring-4 ring-emerald-400/20' : (faceMatchStatus === 'mismatched' ? 'border-rose-600 ring-4 ring-rose-500/30' : (checkinFaceCount === 1 ? 'border-amber-400 ring-4 ring-amber-300/20' : (checkinFaceCount > 1 ? 'border-rose-500 ring-4 ring-rose-400/20' : 'border-zinc-300')))">
            
            <video ref="checkinVideoRef" autoplay muted playsinline class="w-full h-full object-cover transform -scale-x-100"></video>

            <!-- Oval Face Silhouette Guide Overlay -->
            <div class="absolute inset-0 pointer-events-none flex flex-col items-center justify-center">
              <div class="w-44 h-56 rounded-[50%] border-2 border-dashed transition-all"
                   :class="faceMatchStatus === 'matched' ? 'border-emerald-400 shadow-[0_0_25px_rgba(52,211,153,0.3)]' : (faceMatchStatus === 'mismatched' ? 'border-rose-500 shadow-[0_0_25px_rgba(244,63,94,0.4)]' : (checkinFaceCount === 1 ? 'border-amber-400' : 'border-white/50'))">
              </div>
            </div>

            <!-- Status Indicator Overlay Badge -->
            <div class="absolute bottom-3 inset-x-3 py-2 px-3 rounded-xl text-center text-xs font-bold backdrop-blur-md transition-all flex items-center justify-center gap-2 shadow-sm"
                 :class="faceMatchStatus === 'matched' ? 'bg-emerald-600/95 text-white' : (faceMatchStatus === 'mismatched' || faceMatchStatus === 'invalid_reference' ? 'bg-rose-600/95 text-white animate-pulse' : (checkinFaceCount > 1 ? 'bg-rose-600/90 text-white animate-pulse' : (checkinFaceCount === 1 ? 'bg-amber-600/90 text-white' : 'bg-zinc-900/80 text-zinc-200')))">
              
              <svg v-if="faceMatchStatus === 'matched'" class="w-4 h-4 text-emerald-200 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
              </svg>
              <svg v-else-if="faceMatchStatus === 'mismatched' || faceMatchStatus === 'invalid_reference' || checkinFaceCount > 1" class="w-4 h-4 text-rose-200 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
              </svg>
              <svg v-else class="animate-spin w-3.5 h-3.5 text-zinc-400 shrink-0" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
              </svg>

              <span class="truncate">
                {{ 
                  faceMatchStatus === 'invalid_reference'
                    ? '⛔ Ảnh hồ sơ chưa rõ khuôn mặt! Vui lòng cập nhật ảnh chân dung trong Hồ sơ'
                    : (faceMatchStatus === 'matched'
                        ? `✓ Trùng khớp ảnh hồ sơ (${faceSimilarityPercent}%) - Sẵn sàng vào thi`
                        : (faceMatchStatus === 'mismatched'
                            ? `⚠️ CẢNH BÁO: Không trùng khớp! (${faceSimilarityPercent}% khớp - Nghi vấn thi hộ)`
                            : (checkinFaceCount > 1 
                                ? 'Cảnh báo: Phát hiện nhiều người trong khung hình' 
                                : (checkinFaceCount === 1 
                                    ? (avatarDescriptor ? 'Đang phân tích vector khuôn mặt đối soát...' : 'Khuôn mặt hợp lệ! Sẵn sàng chụp ảnh điểm danh')
                                    : (checkinFaceCount === 0 ? 'Đang căn chỉnh: Hãy nhìn thẳng vào giữa camera' : 'Đang khởi động camera AI...')))))
                }}
              </span>
            </div>
          </div>

          <!-- Camera Error Alert (If Denied/Missing) -->
          <div v-if="cameraError" class="mt-3 p-3 rounded-xl bg-rose-50 border border-rose-200 text-rose-700 text-xs w-full max-w-md flex items-center justify-between">
            <span class="truncate">{{ cameraError }}</span>
            <button @click="startCheckinCamera" class="font-bold underline ml-2 shrink-0 cursor-pointer">Thử lại</button>
          </div>

          <!-- Micro & Camera Permission Tip -->
          <div class="mt-2.5 px-3.5 py-2.5 rounded-xl bg-[var(--color-accent-soft)] border border-[var(--color-accent-border)] text-[11px] text-[var(--color-ink)] w-full max-w-md flex items-center gap-2.5 shadow-2xs">
            <svg class="w-4 h-4 text-[var(--color-accent)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            <span>Vui lòng chọn <strong>"Cho phép" (Allow)</strong> cả Camera và Micro trên thông báo trình duyệt để chuẩn bị thiết bị vào phòng thi.</span>
          </div>
        </div>

        <!-- Right: Candidate Profile & Verification Checklist -->
        <div class="md:col-span-5 space-y-3.5">
          <!-- Ground Truth Photo from Profile -->
          <div class="bg-zinc-50 p-4 rounded-xl border border-zinc-200 text-xs">
            <h3 class="font-bold text-zinc-900 uppercase text-[11px] tracking-wider border-b border-zinc-200 pb-2 mb-3 flex items-center justify-between">
              <span>ẢNH ĐẠI DIỆN HỒ SƠ</span>
              <span v-if="hasProfileAvatar" class="text-emerald-700 bg-emerald-100 font-bold px-2 py-0.5 rounded-full text-[10px]">
                ✓ Đã có ảnh hồ sơ
              </span>
              <span v-else class="text-amber-800 bg-amber-100 font-bold px-2 py-0.5 rounded-full text-[10px]">
                Ảnh đăng ký đầu vào
              </span>
            </h3>

            <div class="flex items-center gap-3.5">
              <div class="w-16 h-20 rounded-lg overflow-hidden bg-zinc-200 border-2 border-zinc-300 shrink-0 shadow-2xs flex items-center justify-center">
                <img v-if="hasProfileAvatar" :src="resolveMediaUrl(examData?.userAvatarUrl || auth.avatarUrl)" class="w-full h-full object-cover" />
                <div v-else class="text-center p-1">
                  <svg class="w-6 h-6 text-zinc-400 mx-auto mb-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                  </svg>
                  <span class="text-[9px] font-bold text-zinc-400 uppercase leading-none">Chưa có</span>
                </div>
              </div>

              <div class="space-y-1 text-zinc-700 min-w-0">
                <p class="truncate"><span class="font-semibold text-zinc-500">Thí sinh:</span> <strong class="text-zinc-900 text-sm ml-1">{{ auth.fullName || 'Thí sinh' }}</strong></p>
                <p><span class="font-semibold text-zinc-500">Mã kỳ thi:</span> <span class="font-mono font-bold text-zinc-900 ml-1">#{{ examId }}</span></p>
                <p><span class="font-semibold text-zinc-500">Thời lượng:</span> <span class="font-bold text-[var(--color-accent)] ml-1">{{ examData?.durationMinutes }} phút</span></p>
                <p class="text-[11px] text-zinc-500 leading-tight pt-0.5">
                  {{ hasProfileAvatar ? 'Hệ thống AI và Giám thị trực tiếp đối soát sinh trắc học khuôn mặt webcam với ảnh hồ sơ này.' : 'Ảnh webcam này sẽ được lưu làm ảnh hồ sơ và cán bộ giám thị đối soát trực tiếp.' }}
                </p>
              </div>
            </div>
          </div>

          <!-- Kết quả đối soát sinh trắc học AI (Biometric Match Card) -->
          <div class="p-3.5 rounded-xl border text-xs space-y-2 transition-all"
               :class="faceMatchStatus === 'matched' ? 'bg-emerald-50/80 border-emerald-200 text-emerald-950' : (faceMatchStatus === 'mismatched' || faceMatchStatus === 'invalid_reference' ? 'bg-rose-50 border-rose-300 text-rose-950' : 'bg-[var(--color-accent-soft)] border-[var(--color-accent-border)] text-[var(--color-ink)]')">
            <div class="flex items-center justify-between font-bold">
              <span class="flex items-center gap-1.5">
                <svg v-if="faceMatchStatus === 'matched'" class="w-4 h-4 text-emerald-600 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
                </svg>
                <svg v-else-if="faceMatchStatus === 'mismatched' || faceMatchStatus === 'invalid_reference'" class="w-4 h-4 text-rose-600 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                </svg>
                <svg v-else class="w-4 h-4 text-[var(--color-accent)] shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                <span>{{ faceMatchStatus === 'matched' ? 'ĐỐI SOÁT SINH TRẮC HỌC: ĐÃ TRÙNG KHỚP' : (faceMatchStatus === 'mismatched' ? 'CẢNH BÁO: KHÔNG TRÙNG KHỚP HỒ SƠ' : (faceMatchStatus === 'invalid_reference' ? 'ẢNH HỒ SƠ KHÔNG HỢP LỆ' : 'ĐỐI SOÁT DANH TÍNH ĐẦU VÀO')) }}</span>
              </span>
              <span v-if="faceSimilarityPercent > 0 && faceMatchStatus !== 'invalid_reference'" class="text-xs font-black font-mono"
                    :class="faceMatchStatus === 'matched' ? 'text-emerald-700' : 'text-rose-700'">
                {{ faceSimilarityPercent }}% khớp
              </span>
            </div>

            <!-- Match Progress Meter -->
            <div v-if="avatarDescriptor" class="w-full bg-black/10 h-2 rounded-full overflow-hidden">
              <div class="h-full transition-all duration-300"
                   :class="faceMatchStatus === 'matched' ? 'bg-emerald-500' : (faceMatchStatus === 'mismatched' ? 'bg-rose-500' : 'bg-amber-400')"
                   :style="{ width: `${faceSimilarityPercent}%` }"></div>
            </div>

            <div class="text-[11px] leading-relaxed">
              <p v-if="faceMatchStatus === 'matched'">
                ✓ Khuôn mặt trước webcam hoàn toàn trùng khớp với ảnh hồ sơ sinh viên. Thí sinh đủ điều kiện vào làm bài thi.
              </p>
              <p v-else-if="faceMatchStatus === 'mismatched'">
                ⛔ CẢNH BÁO: Khuôn mặt người trước camera KHÔNG PHẢI là thí sinh trong ảnh đại diện hồ sơ. Bạn KHÔNG ĐƯỢC PHÉP vào làm bài thi. Hành vi thi hộ sẽ bị lập biên bản kỷ luật.
              </p>
              <div v-else-if="faceMatchStatus === 'invalid_reference'" class="space-y-1.5">
                <p>
                  ⛔ Ảnh đại diện trong hồ sơ bị mờ, chụp quá xa hoặc không rõ khuôn mặt nên AI không thể đối soát danh tính.
                </p>
                <router-link to="/profile" class="inline-flex items-center gap-1 font-bold text-rose-700 underline">
                  Đi tới Hồ sơ cập nhật ảnh chân dung rõ nét &rarr;
                </router-link>
              </div>
              <p v-else>
                {{ avatarDescriptor ? 'Vui lòng ngồi thẳng, hướng mặt vào giữa camera để hệ thống AI nhận diện và đối soát với ảnh thẻ.' : 'Thí sinh chưa có ảnh thẻ gốc trong hồ sơ. Ảnh chụp điểm danh sẽ được gửi cho Giám thị đối chiếu trực tiếp.' }}
              </p>
            </div>
          </div>

          <!-- Bước 1: Chia sẻ toàn bộ màn hình & Bước 2: Bắt đầu thi (Tách 2 bước để giữ User Activation cho Fullscreen) -->
          <div class="pt-2 space-y-2.5">
            <!-- Screen Share Pre-Flight Step -->
            <div v-if="supportsScreenShare" class="p-3 rounded-xl border text-xs space-y-2" :class="isScreenShareActive ? 'bg-[var(--color-ok-soft)] border-[var(--color-ok-border)] text-[var(--color-ok)]' : 'bg-[var(--color-paper)] border-[var(--color-rule-2)] text-[var(--color-ink)]'">
              <div v-if="isScreenShareActive" class="flex items-center justify-between gap-2 font-semibold">
                <span class="flex items-center gap-2">
                  <svg class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.2">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M5 13l4 4L19 7" />
                  </svg>
                  <span>Đã kết nối chia sẻ toàn bộ màn hình</span>
                </span>
                <span class="text-[11px] font-medium px-2 py-0.5 rounded bg-white/80 border border-[var(--color-ok-border)]">Sẵn sàng</span>
              </div>

              <template v-else>
                <button
                  type="button"
                  @click="requestScreenShare"
                  :disabled="isRequestingScreenShare || !canStartExam"
                  class="w-full py-2.5 px-3.5 rounded-lg font-semibold text-xs border border-[var(--color-accent-border)] bg-[var(--color-accent-soft)] text-[var(--color-accent)] hover:bg-[var(--color-paper-3)] transition-colors flex items-center justify-center gap-2 cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  <svg class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <rect x="2" y="3" width="20" height="14" rx="2" ry="2" />
                    <line x1="8" y1="21" x2="16" y2="21" />
                    <line x1="12" y1="17" x2="12" y2="21" />
                  </svg>
                  <span>{{ isRequestingScreenShare ? 'Đang chờ chọn toàn bộ màn hình...' : '1. Chia sẻ toàn bộ màn hình' }}</span>
                </button>

                <div v-if="screenShareError && !skippedScreenShare" class="space-y-1.5 text-[11px]">
                  <p class="text-[var(--color-bad)] font-medium leading-snug">{{ screenShareError }}</p>
                  <button
                    type="button"
                    @click="skippedScreenShare = true"
                    class="text-[var(--color-muted)] hover:text-[var(--color-ink)] underline font-medium cursor-pointer"
                  >
                    Bỏ qua (chỉ giám sát Camera)
                  </button>
                </div>

                <div v-else-if="skippedScreenShare" class="flex items-center justify-between gap-2 text-[11px] text-[var(--color-warn)] font-medium">
                  <span>Đang dùng chế độ chỉ giám sát Camera</span>
                  <button
                    type="button"
                    @click="requestScreenShare"
                    class="text-[var(--color-accent)] hover:underline font-semibold cursor-pointer shrink-0"
                  >
                    Bật chia sẻ màn hình
                  </button>
                </div>
              </template>
            </div>

            <!-- Capture & Start Exam Action Button -->
            <button 
              type="button"
              @click="captureAndStartExam"
              :disabled="!canEnterExamRoom"
              class="w-full py-3 px-4 rounded-xl font-bold text-sm text-white transition-all shadow-md flex items-center justify-center gap-2 cursor-pointer disabled:opacity-40 disabled:cursor-not-allowed"
              :class="canEnterExamRoom ? 'bg-emerald-600 hover:bg-emerald-700 shadow-emerald-600/25' : (faceMatchStatus === 'mismatched' || faceMatchStatus === 'invalid_reference' ? 'bg-rose-600' : 'bg-zinc-400')"
            >
              <template v-if="faceMatchStatus === 'mismatched'">
                <svg class="w-5 h-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M18.364 18.364A9 9 0 005.636 5.636m12.728 12.728A9 9 0 015.636 5.636m12.728 12.728L5.636 5.636" />
                </svg>
                <span>KHÔNG THỂ VÀO THI (ẢNH KHÔNG TRÙNG KHỚP)</span>
              </template>
              <template v-else-if="faceMatchStatus === 'invalid_reference'">
                <svg class="w-5 h-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M18.364 18.364A9 9 0 005.636 5.636m12.728 12.728A9 9 0 015.636 5.636m12.728 12.728L5.636 5.636" />
                </svg>
                <span>KHÔNG THỂ VÀO THI (CẦN CẬP NHẬT ẢNH HỒ SƠ)</span>
              </template>
              <template v-else>
                <svg class="w-5 h-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                </svg>
                <span>{{ supportsScreenShare ? '2. BẬT TOÀN MÀN HÌNH & BẮT ĐẦU THI' : 'BẬT TOÀN MÀN HÌNH & BẮT ĐẦU THI' }}</span>
              </template>
            </button>
            <p v-if="faceMatchStatus === 'mismatched'" class="text-center text-[11px] text-rose-600 font-bold mt-2">
              Hệ thống đã khóa nút chia sẻ màn hình và vào thi do phát hiện sai lệch khuôn mặt so với ảnh hồ sơ.
            </p>
            <p v-else-if="faceMatchStatus === 'invalid_reference'" class="text-center text-[11px] text-rose-600 font-bold mt-2">
              Vui lòng cập nhật ảnh chân dung rõ khuôn mặt trong Hồ sơ trước khi vào phòng thi.
            </p>
            <p v-else-if="canStartExam && !canEnterExamRoom" class="text-center text-[11px] text-[var(--color-muted)] mt-2">
              Vui lòng hoàn tất bước 1 (Chia sẻ toàn bộ màn hình) trước khi bật chế độ toàn màn hình và vào thi.
            </p>
            <p v-else-if="!canStartExam && !cameraError" class="text-center text-[11px] text-zinc-500 mt-2">
              Vui lòng nhìn thẳng camera để hệ thống hoàn tất so khớp sinh trắc học trước khi chia sẻ màn hình và vào thi.
            </p>
          </div>
        </div>
      </div>
    </div>

  </div>

  <!-- Main Active Exam Taking View (Fixed App Layout: Pinned Header + Independent Question Scroll + Pinned Proctoring Sidebar) -->
  <div v-else class="h-screen w-screen overflow-hidden flex flex-col bg-zinc-100/60 font-sans selection:bg-[var(--color-accent-soft)] text-zinc-900"
       @contextmenu.prevent 
       @copy.prevent 
       @paste.prevent 
       @selectstart.prevent>
       
    <!-- Top Fixed Navigation & Header (Never scrolls away) -->
    <header class="bg-white border-b border-zinc-200 shrink-0 z-30 shadow-xs h-16">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 h-full flex items-center justify-between gap-4">
        <!-- Exam Title & Auto-Save Status -->
        <div class="flex items-center gap-3.5 min-w-0">
          <BrandMark :size="36" class="shrink-0" />
          <div class="truncate">
            <h1 class="text-base font-bold text-zinc-900 truncate">{{ examData?.title || 'Phòng thi trực tuyến' }}</h1>
            <div class="flex items-center gap-2 text-xs">
              <span class="inline-flex items-center gap-1.5 font-medium text-emerald-600" v-if="saveStatus === 'saved'">
                <span class="w-1.5 h-1.5 rounded-full bg-emerald-500"></span>
                {{ lastSavedText }}
              </span>
              <span class="inline-flex items-center gap-1.5 font-medium text-amber-600 animate-pulse" v-else-if="saveStatus === 'saving'">
                <span class="w-1.5 h-1.5 rounded-full bg-amber-500"></span>
                Đang đồng bộ đám mây...
              </span>
              <span class="inline-flex items-center gap-1.5 font-medium text-zinc-500" v-else>
                Tự động lưu câu trả lời
              </span>
            </div>
          </div>
        </div>

        <!-- Timer & Submit Actions -->
        <div class="flex items-center gap-3 shrink-0">
          <!-- Countdown Badge -->
          <div class="flex items-center gap-2 px-3.5 py-1.5 rounded-xl font-mono text-sm font-bold border transition-colors shadow-2xs"
               :class="timeLeft < 300 ? 'bg-red-50 border-red-200 text-red-600 animate-pulse' : 'bg-zinc-50 border-zinc-200 text-zinc-800'">
            <svg class="w-4 h-4 text-zinc-500" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            <span>{{ formatTime(timeLeft) }}</span>
          </div>

          <!-- Submit Button -->
          <button 
            @click="promptSubmitModal" 
            class="bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] text-white px-4.5 py-2 rounded-xl text-sm font-bold transition-all shadow-md shadow-none active:scale-[0.98] cursor-pointer flex items-center gap-2"
          >
            <span>Nộp bài</span>
            <svg class="w-4 h-4 text-[var(--color-graphite-muted)]" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
          </button>
        </div>
      </div>
    </header>
     
    <!-- Lost Fullscreen Urgent Alert Banner (Only shown after student genuinely entered Fullscreen at least once) -->
    <div v-if="requireAiProctoring && !isFullscreen && isAntiCheatActive && hasEnteredFullscreenOnce" class="bg-rose-600 text-white px-4 py-2.5 flex items-center justify-between text-xs font-bold shrink-0 z-30 shadow-md animate-pulse">
      <div class="flex items-center gap-2">
        <svg class="w-5 h-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
        </svg>
        <span>CẢNH BÁO: BẠN ĐÃ THOÁT TOÀN MÀN HÌNH! Vui lòng bấm vào đây để bật lại toàn màn hình và tiếp tục làm bài.</span>
      </div>
      <button @click="reenterFullscreen" type="button" class="bg-white text-rose-700 px-3.5 py-1.5 rounded-lg font-black hover:bg-rose-50 transition-colors shadow-sm cursor-pointer whitespace-nowrap text-xs">
        BẬT LẠI TOÀN MÀN HÌNH
      </button>
    </div>

    <!-- Startup Grace Period Alert Bar -->
    <div v-if="requireAiProctoring && !isAntiCheatActive" class="bg-amber-500 text-white px-4 py-2 flex items-center justify-center text-xs font-semibold shrink-0 gap-2.5 shadow-xs z-30">
      <span class="w-2 h-2 rounded-full bg-white animate-ping"></span>
      <span>Hệ thống đang ổn định thiết bị và kiểm tra phòng thi... Giám sát AI sẽ bắt đầu ghi nhận sau giây lát.</span>
    </div>

    <!-- Live Proctor Warning Notification Banner (if any) -->
    <div v-if="activeProctorWarning" class="max-w-7xl mx-auto px-4 sm:px-6 pt-3 shrink-0 w-full z-20">
      <div class="bg-gradient-to-r from-amber-500 to-rose-600 text-white p-3.5 rounded-2xl shadow-lg flex items-center justify-between border border-amber-300 animate-pulse">
        <div class="flex items-center gap-3">
          <div class="w-8 h-8 rounded-full bg-white text-rose-600 flex items-center justify-center shrink-0 shadow-sm">
            <svg class="w-4.5 h-4.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
            </svg>
          </div>
          <div>
            <p class="text-[10px] font-black uppercase tracking-wider text-amber-100">CẢNH BÁO TỪ GIÁM THỊ PHÒNG THI</p>
            <p class="text-xs sm:text-sm font-bold text-white mt-0.5">{{ activeProctorWarning }}</p>
          </div>
        </div>
        <button 
          @click="activeProctorWarning = ''"
          class="px-3.5 py-1.5 bg-white/20 hover:bg-white/30 text-white font-bold text-xs rounded-xl transition-colors cursor-pointer shrink-0 ml-3"
        >
          Đã hiểu ✕
        </button>
      </div>
    </div>

    <!-- Main Content Area: Takes remaining viewport height -->
    <main class="flex-1 min-h-0 w-full max-w-7xl mx-auto px-4 sm:px-6 py-4 overflow-hidden">
      <div class="h-full grid grid-cols-1 lg:grid-cols-12 gap-6 items-stretch">
        
        <!-- Left Column: Questions Feed (Span 8) - INDEPENDENT SCROLL CONTAINER -->
        <section 
          id="exam-questions-scroll-container"
          class="lg:col-span-8 h-full overflow-y-auto pr-2 sm:pr-3 space-y-5 select-none custom-exam-scrollbar overscroll-contain"
        >
          <div 
            v-for="(q, index) in questions" 
            :key="q.id" 
            :id="'question-' + q.id"
            class="bg-white p-5 sm:p-6 rounded-2xl border transition-all scroll-mt-4 shadow-2xs"
            :class="flaggedQuestions.has(q.id) ? 'border-amber-300 ring-2 ring-amber-100' : 'border-zinc-200 hover:border-zinc-300'"
          >
            <!-- Question Header: Number + Flag for Review -->
            <div class="flex items-center justify-between pb-3.5 mb-3.5 border-b border-zinc-100">
              <div class="flex items-center gap-2.5">
                <span class="w-7 h-7 rounded-lg bg-zinc-100 border border-zinc-200 text-zinc-800 font-bold text-xs flex items-center justify-center">
                  {{ index + 1 }}
                </span>
                <span class="text-xs font-semibold text-zinc-500 uppercase tracking-wider">
                  Câu hỏi trắc nghiệm ({{ q.points || 1 }} điểm)
                </span>
              </div>

              <!-- Flag Button -->
              <button 
                type="button"
                @click="toggleFlag(q.id)" 
                class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-lg text-xs font-semibold transition-colors cursor-pointer"
                :class="flaggedQuestions.has(q.id) ? 'bg-amber-100 text-amber-800 font-bold' : 'text-zinc-500 hover:bg-zinc-100 hover:text-zinc-800'"
              >
                <svg class="w-3.5 h-3.5" :fill="flaggedQuestions.has(q.id) ? 'currentColor' : 'none'" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 21v-4m0 0V5a2 2 0 012-2h6.5l1 1H21l-3 6 3 6h-8.5l-1-1H5a2 2 0 00-2 2zm9-13.5V9" />
                </svg>
                <span>{{ flaggedQuestions.has(q.id) ? 'Đã đánh dấu' : 'Xem lại sau' }}</span>
              </button>
            </div>

            <!-- Question Content -->
            <h3 class="font-bold text-base text-zinc-900 leading-relaxed mb-4">
              {{ q.content }}
            </h3>
            <div v-if="q.imageUrl" class="mb-4">
              <img
                :src="resolveMediaUrl(q.imageUrl)"
                alt="Hình minh họa câu hỏi"
                @click="zoomedQuestionImage = resolveMediaUrl(q.imageUrl)"
                class="max-h-72 rounded-xl border border-zinc-200 object-contain bg-zinc-50 p-1.5 cursor-zoom-in"
              />
            </div>

            <!-- Options List -->
            <div class="space-y-2.5">
              <label 
                v-for="(opt, optIdx) in q.parsedOptions" 
                :key="optIdx" 
                class="flex items-start gap-3 p-3.5 rounded-xl border transition-all cursor-pointer"
                :class="answers[q.id] === opt.originalKey 
                  ? 'border-[var(--color-accent)] bg-[var(--color-accent-soft)] text-[var(--color-ink)] font-semibold ring-1 ring-[var(--color-accent)] shadow-2xs' 
                  : 'border-zinc-200 hover:border-zinc-300 hover:bg-zinc-50 text-zinc-800 font-medium'"
              >
                <input 
                  type="radio" 
                  :name="'question_' + q.id" 
                  :value="opt.originalKey" 
                  :checked="answers[q.id] === opt.originalKey"
                  @change="onAnswerSelected(q.id, opt.originalKey)"
                  class="mt-1 w-4 h-4 text-[var(--color-accent)] focus:ring-[var(--color-accent)] cursor-pointer"
                >
                <div class="flex-1 min-w-0 flex items-baseline gap-2">
                  <span class="w-5 h-5 rounded-md flex items-center justify-center text-xs font-bold shrink-0"
                        :class="answers[q.id] === opt.originalKey ? 'bg-[var(--color-accent)] text-white' : 'bg-zinc-100 text-zinc-600'">
                    {{ opt.displayLetter }}
                  </span>
                  <span class="text-sm leading-relaxed">{{ opt.text }}</span>
                </div>
              </label>
            </div>
          </div>

          <!-- Bottom spacing cushion -->
          <div class="h-16"></div>
        </section>

        <!-- Right Column: AI Camera & Question Palette Sidebar (Span 4) - PINNED IN VIEW -->
        <aside class="hidden lg:flex lg:col-span-4 h-full flex-col gap-4 overflow-y-auto custom-exam-scrollbar pr-1 select-none">
          
          <!-- 1. AI Proctoring Feed Card -->
          <div v-if="requireAiProctoring" class="bg-white p-4.5 rounded-2xl border border-zinc-200 shadow-2xs shrink-0">
            <div class="flex items-center justify-between mb-3">
              <h3 class="font-bold text-xs uppercase tracking-wider text-zinc-700 flex items-center gap-1.5">
                <span class="w-2 h-2 rounded-full bg-emerald-500 animate-pulse"></span>
                Giám sát AI Camera
              </h3>
              <div class="flex items-center gap-2">
                <span v-if="softWarnings > 0" class="text-[11px] font-semibold text-amber-700 bg-amber-50 border border-amber-200 px-1.5 py-0.5 rounded" title="Cảnh báo hành vi đã lưu cho giám thị hậu kiểm (không tự khóa bài)">
                  Lưu ý: {{ softWarnings }}
                </span>
                <span class="text-xs font-semibold" :class="cheatViolations > 0 ? 'text-rose-600 font-bold' : 'text-zinc-500'">
                  {{ maxViolations > 0 ? `Vi phạm: ${cheatViolations}/${maxViolations}` : `Vi phạm: ${cheatViolations}` }}
                </span>
              </div>
            </div>

            <!-- Video Stream with Landmark Canvas -->
            <div class="relative rounded-xl overflow-hidden bg-black aspect-video border border-zinc-200 shadow-inner">
              <video ref="videoRef" autoplay muted playsinline class="w-full h-full object-cover transform -scale-x-100"></video>
              <canvas ref="canvasRef" class="absolute inset-0 w-full h-full object-cover"></canvas>
              <!-- Offscreen decoded video for Screen Share Stream (Used for forensic screen capture on tab leave; display:none stalls decoding) -->
              <video ref="screenVideoRef" autoplay muted playsinline class="fixed -left-[9999px] top-0 w-px h-px opacity-0 pointer-events-none"></video>
            </div>

            <!-- Real-time AI Status Indicator -->
            <div v-if="!isAntiCheatActive" class="mt-3 p-2.5 rounded-xl text-center font-bold text-xs flex items-center justify-center gap-2 bg-amber-50 text-amber-800 border border-amber-200">
              <span class="w-2 h-2 rounded-full bg-amber-500 animate-ping"></span>
              <span>Đang ổn định thiết bị (4s)...</span>
            </div>
            <div v-else class="mt-3 p-2.5 rounded-xl text-center font-bold text-xs flex items-center justify-center gap-2 transition-colors"
                 :class="isCheating ? 'bg-rose-50 text-rose-700 border border-rose-200 animate-pulse' : 'bg-emerald-50 text-emerald-800 border border-emerald-200/60'">
              <svg v-if="!isCheating" class="w-4 h-4 text-emerald-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <svg v-else class="w-4 h-4 text-rose-600 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
              </svg>
              <span>{{ statusMessage }}</span>
            </div>
          </div>

          <div v-else class="bg-white p-4.5 rounded-2xl border border-zinc-200 shadow-2xs shrink-0 text-xs text-zinc-600 font-medium">
            Chế độ thi tiêu chuẩn &mdash; Không yêu cầu Camera AI
          </div>

          <!-- 2. Question Navigation Palette Grid Card -->
          <div class="bg-white p-4.5 rounded-2xl border border-zinc-200 shadow-2xs flex-1 flex flex-col min-h-0">
            <!-- Palette Header & Progress Counter -->
            <div class="flex items-center justify-between mb-2">
              <h3 class="font-bold text-xs uppercase tracking-wider text-zinc-700">Bảng câu hỏi</h3>
              <span class="text-xs font-bold text-[var(--color-accent)]">
                {{ answeredCount }} / {{ questions.length }} câu ({{ Math.round((answeredCount / (questions.length || 1)) * 100) }}%)
              </span>
            </div>

            <!-- Animated Progress Bar -->
            <div class="w-full bg-zinc-100 h-1.5 rounded-full overflow-hidden mb-4 shrink-0">
              <div 
                class="bg-[var(--color-accent)] h-full rounded-full transition-all duration-300"
                :style="{ width: `${(answeredCount / (questions.length || 1)) * 100}%` }"
              ></div>
            </div>

            <!-- Legend Bar -->
            <div class="flex items-center justify-between text-[11px] font-medium text-zinc-500 mb-3.5 pb-2.5 border-b border-zinc-100 shrink-0">
              <span class="flex items-center gap-1">
                <span class="w-2.5 h-2.5 rounded-sm bg-[var(--color-accent)]"></span> Đã làm
              </span>
              <span class="flex items-center gap-1">
                <span class="w-2.5 h-2.5 rounded-sm bg-amber-400"></span> Xem lại
              </span>
              <span class="flex items-center gap-1">
                <span class="w-2.5 h-2.5 rounded-sm bg-zinc-100 border border-zinc-200"></span> Chưa làm
              </span>
            </div>

            <!-- Question Number Tiles Grid -->
            <div class="grid grid-cols-5 gap-2 content-start auto-rows-max overflow-y-auto pt-1 pr-1 flex-1 min-h-[120px] max-h-56 custom-exam-scrollbar">
              <button 
                v-for="(q, index) in questions" 
                :key="q.id"
                type="button"
                @click="scrollToQuestion(q.id)"
                class="h-9 rounded-lg font-bold text-xs flex items-center justify-center transition-all cursor-pointer relative"
                :class="getPaletteClass(q.id)"
              >
                {{ index + 1 }}
                <span v-if="flaggedQuestions.has(q.id)" class="absolute -top-1 -right-1 w-2.5 h-2.5 rounded-full bg-amber-500 ring-2 ring-white"></span>
              </button>
            </div>

            <!-- Final Submit Button in Palette -->
            <button 
              type="button"
              @click="promptSubmitModal"
              class="w-full mt-4 py-2.5 bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] text-white rounded-xl text-xs font-bold transition-all shadow-md shadow-none active:scale-[0.98] flex items-center justify-center gap-1.5 cursor-pointer shrink-0"
            >
              Nộp bài thi ngay
            </button>
          </div>

        </aside>
      </div>
    </main>

    <!-- Non-punitive Fullscreen Entry Gate (when browser blocked auto-fullscreen, e.g. F5 resume) -->
    <div v-if="needsFullscreenGate" class="fixed inset-0 z-50 bg-[var(--color-board)]/90 backdrop-blur-xs flex items-center justify-center p-4">
      <div class="bg-[var(--color-paper-card)] border border-[var(--color-rule)] rounded-2xl max-w-md w-full p-6 shadow-2xl text-center space-y-4">
        <div class="w-12 h-12 rounded-xl bg-[var(--color-accent-soft)] text-[var(--color-accent)] border border-[var(--color-accent-border)] flex items-center justify-center mx-auto">
          <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M8 3H5a2 2 0 00-2 2v3m18 0V5a2 2 0 00-2-2h-3m0 18h3a2 2 0 002-2v-3M3 16v3a2 2 0 002 2h3" />
          </svg>
        </div>
        <div class="space-y-1.5">
          <h3 class="text-lg font-bold text-[var(--color-ink)]">Kích hoạt chế độ Toàn màn hình</h3>
          <p class="text-xs text-[var(--color-muted)] leading-relaxed">
            Trình duyệt yêu cầu thao tác bấm trực tiếp để đưa phòng thi vào chế độ toàn màn hình trước khi giám sát AI bắt đầu ghi nhận.
          </p>
        </div>
        <button
          type="button"
          @click="enterFullscreenAndActivate"
          class="dossier-btn-primary w-full py-3 px-4 rounded-xl font-bold text-sm cursor-pointer"
        >
          Vào Toàn màn hình &amp; Tiếp tục làm bài
        </button>
        <p class="text-[11px] font-medium text-[var(--color-ok)]">
          Thao tác này không bị tính vi phạm.
        </p>
      </div>
    </div>

    <!-- Submit Confirmation Modal -->
    <div v-if="showConfirmModal" class="fixed inset-0 z-50 flex items-center justify-center bg-zinc-900/60 backdrop-blur-xs p-4" @click="showConfirmModal = false">
      <div class="bg-white rounded-2xl max-w-md w-full p-6 shadow-2xl border border-zinc-200 text-center" @click.stop>
        <div class="w-12 h-12 rounded-full bg-[var(--color-accent-soft)] text-[var(--color-accent)] flex items-center justify-center mx-auto mb-3.5">
          <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
        </div>

        <h3 class="text-lg font-black text-zinc-900 mb-1.5">Xác nhận nộp bài thi</h3>
        
        <p class="text-sm text-zinc-600 mb-4" v-if="unansweredCount > 0">
          Bạn còn <strong class="text-rose-600">{{ unansweredCount }} câu</strong> chưa hoàn thành. Bạn có chắc chắn muốn nộp bài bây giờ không?
        </p>
        <p class="text-sm text-zinc-600 mb-4" v-else>
          Bạn đã hoàn thành toàn bộ <strong>{{ questions.length }} câu hỏi</strong>. Bạn có chắc chắn muốn nộp bài ngay bây giờ?
        </p>

        <div class="p-3 bg-zinc-50 rounded-xl mb-5 text-xs text-zinc-600 flex justify-between font-medium">
          <span>Đã hoàn thành: <strong>{{ answeredCount }}/{{ questions.length }}</strong></span>
          <span v-if="flaggedQuestions.size > 0" class="text-amber-700">Đang đánh dấu: <strong>{{ flaggedQuestions.size }}</strong></span>
        </div>

        <div class="flex items-center gap-3">
          <button 
            type="button" 
            @click="showConfirmModal = false" 
            class="flex-1 py-2.5 bg-zinc-100 hover:bg-zinc-200 text-zinc-800 rounded-xl font-bold text-xs transition-colors cursor-pointer"
          >
            Tiếp tục làm bài
          </button>
          <button 
            type="button" 
            @click="confirmAndSubmit" 
            :disabled="isSubmitting"
            class="flex-1 py-2.5 bg-[var(--color-accent)] hover:bg-[var(--color-accent-hover)] disabled:opacity-50 text-white rounded-xl font-bold text-xs transition-colors cursor-pointer flex items-center justify-center gap-1.5 shadow-md shadow-none active:scale-[0.98]"
          >
            <svg v-if="isSubmitting" class="animate-spin w-3.5 h-3.5 text-white" fill="none" viewBox="0 0 24 24">
              <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
              <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
            </svg>
            <span>{{ isSubmitting ? 'Đang nộp bài...' : 'Đồng ý nộp bài' }}</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Question Image Lightbox -->
    <div
      v-if="zoomedQuestionImage"
      class="fixed inset-0 z-50 bg-black/80 flex items-center justify-center p-4"
      @click="zoomedQuestionImage = null"
    >
      <div class="relative max-w-4xl max-h-[90vh]" @click.stop>
        <button
          @click="zoomedQuestionImage = null"
          type="button"
          class="absolute -top-3 -right-3 w-8 h-8 rounded-full bg-white text-zinc-900 font-bold shadow-md flex items-center justify-center cursor-pointer"
          aria-label="Đóng ảnh"
        >
          &times;
        </button>
        <img :src="zoomedQuestionImage" alt="Phóng to hình minh họa câu hỏi" class="max-h-[85vh] rounded-xl bg-white p-1.5 object-contain" />
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, nextTick, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useToast } from 'vue-toastification'
import api, { resolveMediaUrl } from '../api/axios'
import { useAuthStore } from '../stores/auth'
import BrandMark from '../components/BrandMark.vue'
import { initEyeGazeTracker, analyzeEyeGaze, disposeEyeGazeTracker } from '../services/eyeGazeTracker'
import { SpeechVadDetector, DEFAULT_SPEECH_VAD_CONFIG } from '../services/speechVad'

type FaceApiModule = typeof import('face-api.js')
let faceapiPromise: Promise<FaceApiModule> | null = null
const getFaceApi = (): Promise<FaceApiModule> => {
  if (!faceapiPromise) {
    faceapiPromise = import('face-api.js').catch((err) => {
      faceapiPromise = null
      throw err
    })
  }
  return faceapiPromise
}

const router = useRouter()
const route = useRoute()
const toast = useToast()
const auth = useAuthStore()
const examId = route.params.id

// Trạng thái chung
const hasStarted = ref(false)
const isSubmitting = ref(false)
const isLoadingExam = ref(true)
const hasAgreedRules = ref(false)
const hasAgreedPrivacy = ref(false)
const canProceedStep1 = computed(() => hasAgreedRules.value && (!requireAiProctoring.value || hasAgreedPrivacy.value))
const showConfirmModal = ref(false)
const activeProctorWarning = ref('')

// Khung giờ ca thi chuẩn Đại học (Scheduled Exam Window & Late Tolerance)
const timingStatus = ref<'valid' | 'waiting' | 'too_late' | 'ended'>('valid')
const waitingCountdownSeconds = ref<number>(0)
let waitingTimer: any = null

// Onboarding & Điểm danh khuôn mặt đầu vào
const onboardingStep = ref<1 | 2>(1)
const checkinVideoRef = ref<HTMLVideoElement | null>(null)
let checkinStream: MediaStream | null = null
const isModelLoaded = ref(false)
const checkinFaceCount = ref<number>(-1) // -1: đang nạp, 0: không thấy mặt, 1: 1 mặt hợp lệ, >1: nhiều mặt
const cameraError = ref<string>('')
let checkinDetectionInterval: any = null

// Đối soát sinh trắc học khuôn mặt AI (Biometric Face Verification)
const FACE_MATCH_DISTANCE_THRESHOLD = 0.44
const LIVE_REVERIFY_DISTANCE_THRESHOLD = 0.48
const REQUIRED_CONSECUTIVE_MATCHES = 3
const REQUIRED_CONSECUTIVE_MISMATCHES = 2

const computeFaceSimilarityPercent = (distance: number): number => {
  if (distance <= FACE_MATCH_DISTANCE_THRESHOLD) {
    return Math.max(60, Math.min(99, Math.round(99 - (distance / FACE_MATCH_DISTANCE_THRESHOLD) * 39)))
  }
  return Math.max(5, Math.min(59, Math.round(59 - ((distance - FACE_MATCH_DISTANCE_THRESHOLD) / 0.41) * 54)))
}

const faceMatchStatus = ref<'idle' | 'verifying' | 'matched' | 'mismatched' | 'no_face' | 'multiple_faces' | 'no_reference' | 'invalid_reference'>('idle')
const faceSimilarityPercent = ref<number>(0)
const avatarExtractionStatus = ref<'idle' | 'extracting' | 'ready' | 'no_face' | 'error'>('idle')
const avatarDescriptor = ref<Float32Array | null>(null)
const hasProfileAvatar = computed(() => Boolean(examData.value?.userAvatarUrl || auth.avatarUrl))
let consecutiveMismatchCount = 0
let recentMatchDistances: number[] = []
let isDetectingCheckinFrame = false

const canStartExam = computed(() => {
  if (cameraError.value) return false
  if (checkinFaceCount.value !== 1) return false

  // Nếu thí sinh có ảnh hồ sơ -> BẮT BUỘC trích xuất được vector hợp lệ và đối soát trùng khớp
  if (hasProfileAvatar.value) {
    return (
      Boolean(avatarDescriptor.value) &&
      avatarExtractionStatus.value === 'ready' &&
      faceMatchStatus.value === 'matched'
    )
  }

  // Nếu thí sinh chưa có ảnh đại diện hồ sơ: Cho phép vào và ghi nhận ảnh điểm danh làm hồ sơ
  return true
})


// Dữ liệu Đề thi & Đáp án
const examData = ref<any>(null)
const questions = ref<any[]>([])
const answers = ref<{ [key: number]: string }>({})
const flaggedQuestions = ref<Set<number>>(new Set())
const zoomedQuestionImage = ref<string | null>(null)

const requireAiProctoring = computed(() => examData.value?.requireAiProctoring !== false)
const maxViolations = computed(() => {
  const raw = examData.value?.maxViolations
  const v = Number(raw)
  return raw !== undefined && raw !== null && Number.isFinite(v) && v >= 0 ? v : 3
})

// PRNG Seeded Linear Congruential Generator (LCG)
function createRng(seed: number) {
  let s = Math.floor(Math.abs(seed)) || 1
  return function() {
    s = (s * 1664525 + 1013904223) % 4294967296
    return s / 4294967296
  }
}

function shuffleArray<T>(array: T[], rng: () => number): T[] {
  const result = [...array]
  for (let i = result.length - 1; i > 0; i--) {
    const j = Math.floor(rng() * (i + 1))
    const temp = result[i]
    result[i] = result[j]
    result[j] = temp
  }
  return result
}

const cleanOptionText = (text: string): string => {
  if (!text) return ''
  return text.replace(/^[A-Da-d][\.\:\)]\s*/, '').trim()
}

// Lưu tiến độ & Auto-save status
const saveStatus = ref<'idle' | 'saving' | 'saved'>('idle')
const lastSavedText = ref('Đã lưu bài')
let autoSaveDebounceTimer: any = null

// Timer & Server Heartbeat
const timeLeft = ref(60 * 60)
let timer: any = null
let heartbeatInterval: any = null
let liveSnapshotInterval: any = null
let liveSnapshotInitialTimeout: any = null

// AI Proctoring Refs & Counters
const videoRef = ref<HTMLVideoElement | null>(null)
const canvasRef = ref<HTMLCanvasElement | null>(null)
const isCheating = ref(false)
const cheatViolations = ref(0)
const softWarnings = ref(0)
const statusMessage = ref('Đang khởi động camera AI...')
let currentSessionId = 0
let lastLogTimeByCategory: Record<string, number> = {}

// Anti-Cheat Engine, Fullscreen & Screen Share State
const isFullscreen = ref(false)
const hasEnteredFullscreenOnce = ref(false)
const isAntiCheatActive = ref(false)
let startupGraceTimer: any = null
let lastViolationTimestamp = 0
let lastSoftWarningByCategory: Record<string, number> = {}
const VIOLATION_DEBOUNCE_MS = 3500 // 3.5s cooldown giữa 2 vi phạm cứng để chống phạt chùm
const SOFT_WARNING_DEBOUNCE_MS = 6000 // 6s cooldown tách riêng từng nhóm cảnh báo mềm (Âm thanh / Liếc mắt / Quay đầu không chặn chéo nhau)

const getViolationCategory = (type: string): string => {
  const lower = type.toLowerCase()
  if (lower.includes('âm thanh') || lower.includes('tiếng')) return 'audio'
  if (lower.includes('liếc mắt')) return 'gaze'
  if (lower.includes('quay đầu')) return 'head'
  return 'hard'
}

// Screen Share Stream (chụp toàn màn hình khi rời tab / chuyển app)
const screenVideoRef = ref<HTMLVideoElement | null>(null)
let screenStream: MediaStream | null = null
const isScreenShareActive = ref(false)
const supportsScreenShare = typeof navigator !== 'undefined' && !!navigator.mediaDevices?.getDisplayMedia
const screenShareError = ref('')
const skippedScreenShare = ref(false)
const isRequestingScreenShare = ref(false)

const canEnterExamRoom = computed(() => {
  return canStartExam.value && (!supportsScreenShare || isScreenShareActive.value || skippedScreenShare.value)
})

const needsFullscreenGate = computed(() => {
  if (!requireAiProctoring.value) return false
  return hasStarted.value && !isSubmitting.value && !isFullscreen.value && !hasEnteredFullscreenOnce.value
})

// Audio Evidence Buffer (PCM Ring Buffer 6s -> WAV 16kHz Mono để luôn phát được mượt mà)
const AUDIO_BUFFER_SECONDS = 6
const WAV_TARGET_SAMPLE_RATE = 16000
let pcmRingBuffer: Float32Array | null = null
let pcmWriteIndex = 0
let pcmFilledSamples = 0
let pcmSourceSampleRate = 48000
let audioProcessorNode: ScriptProcessorNode | null = null
let audioMuteGainNode: GainNode | null = null

// Smart AI Debounce Filters (Chống bắt oan)
let consecutiveNoFaceCount = 0      // Cần >= 4s liên tục mất mặt mới log
let consecutiveMultiFaceCount = 0   // Cần >= 3s liên tục nhiều người mới log
const speechVad = new SpeechVadDetector() // Bộ lọc VAD thích nghi phân biệt tiếng nói người với tiếng click/ồn nền
let consecutiveTurnHeadCount = 0    // Cần >= 3s liên tục quay đầu nghe nhắc bài mới log
let consecutiveEyeGazeCount = 0     // Cần >= 4s liên tục liếc mắt mới log
let lastEyeGazeDirection: 'center' | 'left' | 'right' | 'down' = 'center'
let faceDetectionInterval: any = null
let lastIdentityCheckAt = 0
let consecutiveIdentityMismatchCount = 0
let isCheckingIdentity = false

// Web Audio Detection
let audioContext: AudioContext | null = null
let analyser: AnalyserNode | null = null
let microphone: MediaStreamAudioSourceNode | null = null
let audioInterval: any = null

// Computed Helpers
const answeredCount = computed(() => Object.keys(answers.value).length)
const unansweredCount = computed(() => Math.max(0, questions.value.length - answeredCount.value))

const formatTime = (seconds: number) => {
  const m = Math.floor(seconds / 60).toString().padStart(2, '0')
  const s = (seconds % 60).toString().padStart(2, '0')
  return `${m}:${s}`
}

const parseApiDate = (dateStr: string | null | undefined): Date => {
  if (!dateStr) return new Date()
  if (typeof dateStr === 'string' && !dateStr.endsWith('Z') && !/[+-]\d{2}:\d{2}$/.test(dateStr)) {
    return new Date(dateStr + 'Z')
  }
  return new Date(dateStr)
}

const formatDateTime = (dateStr?: string) => {
  if (!dateStr) return ''
  const d = parseApiDate(dateStr)
  return d.toLocaleString('vi-VN', {
    hour: '2-digit',
    minute: '2-digit',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric'
  })
}

const formatLateLimitTime = () => {
  if (!examData.value?.startTime) return ''
  const start = parseApiDate(examData.value.startTime)
  const lateTol = examData.value.lateToleranceMinutes !== undefined ? Number(examData.value.lateToleranceMinutes) : 0
  const lateLimit = new Date(start.getTime() + lateTol * 60 * 1000)
  return formatDateTime(lateLimit.toISOString())
}

const formatWaitingCountdown = (totalSeconds: number) => {
  const h = Math.floor(totalSeconds / 3600).toString().padStart(2, '0')
  const m = Math.floor((totalSeconds % 3600) / 60).toString().padStart(2, '0')
  const s = (totalSeconds % 60).toString().padStart(2, '0')
  return { h, m, s }
}

// Đánh giá khung giờ ca thi chuẩn Đại học
const evaluateExamTiming = () => {
  if (!examData.value) return

  const now = new Date()
  const start = parseApiDate(examData.value.startTime)
  const end = parseApiDate(examData.value.endTime)
  const lateTolerance = examData.value.lateToleranceMinutes !== undefined ? Number(examData.value.lateToleranceMinutes) : 0

  // 1. Chưa đến giờ mở ca thi
  if (now < start) {
    timingStatus.value = 'waiting'
    startWaitingCountdown(start)
    return
  }

  // 2. Ca thi đã kết thúc
  if (now > end) {
    timingStatus.value = 'ended'
    return
  }

  // 3. Thí sinh đến trễ quá thời gian quy định (CHỈ khi lateTolerance > 0)
  if (lateTolerance > 0) {
    const lateLimit = new Date(start.getTime() + lateTolerance * 60 * 1000)
    if (now > lateLimit) {
      timingStatus.value = 'too_late'
      return
    }
  }

  // 4. Hợp lệ để vào thi
  timingStatus.value = 'valid'

  // Giới hạn thời lượng còn lại theo giờ đóng ca thi
  const secondsToEnd = Math.floor((end.getTime() - now.getTime()) / 1000)
  if (secondsToEnd > 0 && secondsToEnd < timeLeft.value) {
    timeLeft.value = secondsToEnd
  }
}

const startWaitingCountdown = (startTime: Date) => {
  clearInterval(waitingTimer)

  const updateCountdown = () => {
    const diffSeconds = Math.floor((startTime.getTime() - Date.now()) / 1000)
    if (diffSeconds <= 0) {
      clearInterval(waitingTimer)
      waitingCountdownSeconds.value = 0
      timingStatus.value = 'valid'
      toast.success('Ca thi đã chính thức mở cổng! Vui lòng đọc nội quy và điểm danh khuôn mặt để bắt đầu.')
    } else {
      waitingCountdownSeconds.value = diffSeconds
    }
  }

  updateCountdown()
  waitingTimer = setInterval(updateCountdown, 1000)
}

const getPaletteClass = (qId: number) => {
  if (answers.value[qId]) {
    return 'bg-[var(--color-accent)] text-white shadow-2xs'
  }
  if (flaggedQuestions.value.has(qId)) {
    return 'bg-amber-50 text-amber-900 border border-amber-300'
  }
  return 'bg-zinc-100 text-zinc-700 hover:bg-zinc-200 border border-zinc-200/80'
}

// 1. Tải đề thi, Xáo trộn ngẫu nhiên & Khôi phục phiên thi (Crash Recovery)
onMounted(async () => {
  try {
    const res = await api.get(`/Exam/${examId}`)
    examData.value = res.data

    // Candidate Seed đảm bảo thí sinh giữ nguyên trật tự đã xáo trộn khi F5
    const candidateSeed = (Number(auth.userId) || 1) * 10007 + Number(examId)

    let processedQuestions = (res.data.questions || []).map((q: any) => {
      let rawOpts: string[] = []
      try {
        rawOpts = JSON.parse(q.optionsJSON || '[]')
      } catch (_) {
        rawOpts = []
      }

      const originalOpts = rawOpts.map((text: string, idx: number) => ({
        originalKey: ['A', 'B', 'C', 'D'][idx] || String.fromCharCode(65 + idx),
        text: cleanOptionText(text)
      }))

      let parsedOptions: any[] = []
      if (res.data.shuffleOptions) {
        const optRng = createRng(candidateSeed + Number(q.id) * 37)
        const shuffled = shuffleArray(originalOpts, optRng)
        parsedOptions = shuffled.map((item, idx) => ({
          displayLetter: ['A', 'B', 'C', 'D'][idx] || String.fromCharCode(65 + idx),
          originalKey: item.originalKey,
          text: item.text
        }))
      } else {
        parsedOptions = originalOpts.map((item, idx) => ({
          displayLetter: ['A', 'B', 'C', 'D'][idx] || String.fromCharCode(65 + idx),
          originalKey: item.originalKey,
          text: item.text
        }))
      }

      return {
        ...q,
        parsedOptions
      }
    })

    if (res.data.shuffleQuestions) {
      const qRng = createRng(candidateSeed)
      processedQuestions = shuffleArray(processedQuestions, qRng)
    }

    questions.value = processedQuestions
    timeLeft.value = examData.value.durationMinutes * 60

    // Tải danh sách đánh dấu xem lại từ localStorage
    try {
      const storedFlags = localStorage.getItem(`exam_flags_${examId}`)
      if (storedFlags) {
        flaggedQuestions.value = new Set(JSON.parse(storedFlags))
      }
    } catch (_) {}

    // Kiểm tra xem thí sinh đã có phiên thi dở dang không (F5 hoặc rớt mạng)
    const hasResumed = await checkAndResumeSession()
    if (!hasResumed) {
      evaluateExamTiming()
    }
  } catch (err: any) {
    toast.error("Không thể tải đề thi hoặc đề thi không tồn tại!")
    router.push('/student')
  } finally {
    isLoadingExam.value = false
  }
})

// Kiểm tra phiên làm việc dở dang từ Backend
const checkAndResumeSession = async (): Promise<boolean> => {
  try {
    const res = await api.get(`/ExamSession/current/${examId}`)
    if (res.data.hasSession) {
      if (res.data.status === 'Submitted') {
        toast.info('Bạn đã hoàn thành và nộp bài cho kỳ thi này. Đang chuyển tới trang xem kết quả...')
        router.push(`/exam-result/${res.data.sessionId}`)
        return true
      }

      if (res.data.status === 'Banned') {
        toast.error('Bạn đã bị đình chỉ thi do vi phạm quy chế.')
        router.push('/student')
        return true
      }

      if (res.data.status === 'InProgress') {
        currentSessionId = res.data.sessionId
        timeLeft.value = res.data.remainingSeconds
        cheatViolations.value = res.data.violationsCount || 0

        if (res.data.proctorWarning) {
          activeProctorWarning.value = res.data.proctorWarning
          toast.warning(`GIÁM THỊ NHẮC NHỞ: ${res.data.proctorWarning}`)
        }

        // Hợp nhất đáp án từ máy chủ và bản lưu tạm localStorage
        const localBackup = JSON.parse(localStorage.getItem(`exam_answers_${examId}`) || '{}')
        answers.value = { ...res.data.savedAnswers, ...localBackup }

        if (res.data.remainingSeconds <= 0) {
          toast.warning('Thời gian làm bài của bạn đã kết thúc!')
          submitExam()
          return true
        }

        // Tự động khôi phục vào thẳng phòng thi
        hasAgreedRules.value = true
        hasAgreedPrivacy.value = true
        await startExamProcess(true)
        return true
      }
    }
    return false
  } catch (e) {
    console.error("Lỗi khi kiểm tra phiên thi hiện tại:", e)
    return false
  }
}

// 2. Tự động lưu bài tức thời (Auto-Save on Answer Select)
const onAnswerSelected = (questionId: number, option: string) => {
  answers.value[questionId] = option

  // Lưu ngay vào localStorage của thiết bị (bảo vệ tức thời 0ms)
  localStorage.setItem(`exam_answers_${examId}`, JSON.stringify(answers.value))

  // Debounce gửi lên máy chủ lưu ngầm
  saveStatus.value = 'saving'
  clearTimeout(autoSaveDebounceTimer)
  autoSaveDebounceTimer = setTimeout(async () => {
    try {
      const res = await api.post('/ExamSession/save-progress', {
        examId: parseInt(examId.toString()),
        answers: answers.value
      })
      saveStatus.value = 'saved'
      lastSavedText.value = `Đã lưu lúc ${new Date().toLocaleTimeString('vi-VN')}`

      if (res.data?.proctorWarning) {
        activeProctorWarning.value = res.data.proctorWarning
        toast.warning(`GIÁM THỊ NHẮC NHỞ: ${res.data.proctorWarning}`)
      }
    } catch (e: any) {
      if (e.response?.data?.isBanned) {
        toast.error('BẠN ĐÃ BỊ GIÁM THỊ ĐÌNH CHỈ THI DO VI PHẠM QUY CHẾ!')
        router.push('/student')
      }
      console.warn("Lỗi đồng bộ đám mây:", e)
    }
  }, 600)
}

// Đánh dấu câu hỏi để xem lại sau
const toggleFlag = (questionId: number) => {
  if (flaggedQuestions.value.has(questionId)) {
    flaggedQuestions.value.delete(questionId)
  } else {
    flaggedQuestions.value.add(questionId)
  }
  localStorage.setItem(`exam_flags_${examId}`, JSON.stringify(Array.from(flaggedQuestions.value)))
}

// Cuộn mượt đến câu hỏi từ Bảng điều hướng
const scrollToQuestion = (questionId: number) => {
  const el = document.getElementById(`question-${questionId}`)
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }
}

// Trích xuất vector đặc trưng khuôn mặt từ ảnh hồ sơ (Ground Truth Face Descriptor)
const extractAvatarDescriptor = async () => {
  const avatarUrl = examData.value?.userAvatarUrl || auth.avatarUrl
  if (!avatarUrl) {
    avatarDescriptor.value = null
    avatarExtractionStatus.value = 'ready'
    faceMatchStatus.value = 'no_reference'
    return
  }

  try {
    avatarExtractionStatus.value = 'extracting'

    const faceapi = await getFaceApi()

    // Nạp đầy đủ 3 mô hình Face-API (Detection, Landmarks, Recognition)
    if (!isModelLoaded.value) {
      await Promise.all([
        faceapi.nets.tinyFaceDetector.loadFromUri('/models'),
        faceapi.nets.faceLandmark68TinyNet.loadFromUri('/models'),
        faceapi.nets.faceRecognitionNet.loadFromUri('/models')
      ])
      isModelLoaded.value = true
    }

    const img = new Image()
    img.crossOrigin = 'anonymous'
    img.src = resolveMediaUrl(avatarUrl)
    await new Promise((resolve, reject) => {
      img.onload = resolve
      img.onerror = () => reject(new Error('Không tải được ảnh hồ sơ'))
    })

    const detections = await faceapi
      .detectAllFaces(img, new faceapi.TinyFaceDetectorOptions({ inputSize: 416, scoreThreshold: 0.5 }))
      .withFaceLandmarks(true)
      .withFaceDescriptors()

    if (detections.length === 1 && detections[0]?.descriptor) {
      const det = detections[0]
      const box = det.detection.box
      const widthRatio = img.naturalWidth > 0 ? box.width / img.naturalWidth : 0
      if (box.width >= 45 && box.height >= 45 && widthRatio >= 0.12) {
        avatarDescriptor.value = det.descriptor
        avatarExtractionStatus.value = 'ready'
        return
      }
    }

    avatarDescriptor.value = null
    avatarExtractionStatus.value = 'no_face'
    faceMatchStatus.value = 'invalid_reference'
    console.warn('Ảnh hồ sơ không có đúng 1 khuôn mặt rõ nét để đối soát')
  } catch (err: any) {
    console.error('Lỗi khi trích xuất vector khuôn mặt ảnh hồ sơ:', err)
    avatarDescriptor.value = null
    avatarExtractionStatus.value = 'error'
    faceMatchStatus.value = 'invalid_reference'
  }
}

// Chuyển sang Bước 2: Điểm danh khuôn mặt
const goToStep2Checkin = async () => {
  onboardingStep.value = 2
  await nextTick()
  await startCheckinCamera()
}

// Bắt đầu ngay khi đề thi không yêu cầu AI Proctoring
const startExamWithoutProctoring = async () => {
  if (!canProceedStep1.value) return
  await startExamProcess(false)
}

// Dừng luồng chia sẻ màn hình (dùng khi quay lại bước 1 hoặc hủy)
const stopScreenShareStream = () => {
  if (screenStream) {
    screenStream.getTracks().forEach(track => track.stop())
    screenStream = null
  }
  isScreenShareActive.value = false
}

// Quay lại Bước 1: Đọc nội quy
const backToStep1 = () => {
  stopCheckinCamera()
  stopScreenShareStream()
  screenShareError.value = ''
  skippedScreenShare.value = false
  onboardingStep.value = 1
}

// Bước 1 của Điểm danh: Yêu cầu chia sẻ Toàn bộ màn hình TRƯỚC khi bấm Vào thi (tách riêng User Activation khỏi Fullscreen)
const requestScreenShare = async () => {
  if (!supportsScreenShare || isRequestingScreenShare.value) return
  if (!canStartExam.value) {
    toast.error('Vui lòng hoàn tất xác thực khuôn mặt trùng khớp trước khi chia sẻ màn hình!')
    return
  }
  screenShareError.value = ''
  skippedScreenShare.value = false
  isRequestingScreenShare.value = true

  stopScreenShareStream()

  try {
    const stream = await navigator.mediaDevices.getDisplayMedia({
      video: { displaySurface: 'monitor' } as any,
      audio: false
    })

    const videoTrack = stream.getVideoTracks()[0]
    const settings = videoTrack?.getSettings?.() as (MediaTrackSettings & { displaySurface?: string }) | undefined

    // Nếu trình duyệt trả về thông tin vùng chia sẻ mà không phải Toàn bộ màn hình (monitor), yêu cầu chọn lại nhẹ nhàng (không phạt)
    if (settings?.displaySurface && settings.displaySurface !== 'monitor') {
      stream.getTracks().forEach(t => t.stop())
      isScreenShareActive.value = false
      screenShareError.value = 'Bạn vừa chọn Cửa sổ/Tab thay vì Toàn bộ màn hình. Vui lòng chọn tab "Toàn bộ màn hình" (Entire Screen).'
      toast.warning('Vui lòng chọn tab "Toàn bộ màn hình" (Entire Screen) để tiếp tục!')
      return
    }

    screenStream = stream
    isScreenShareActive.value = true
    screenShareError.value = ''

    if (videoTrack) {
      videoTrack.onended = () => {
        isScreenShareActive.value = false
        screenStream = null
        if (hasStarted.value && !isSubmitting.value && isAntiCheatActive.value) {
          recordViolation('Cố ý dừng chia sẻ màn hình', 'CẢNH BÁO ĐẶC BIỆT: Bạn đã dừng chia sẻ màn hình!', false, 'screen')
        } else if (!hasStarted.value) {
          toast.warning('Bạn vừa dừng chia sẻ màn hình. Vui lòng bật lại trước khi vào thi.')
        }
      }
    }
  } catch (errScreen) {
    console.warn("Chưa kích hoạt được chia sẻ màn hình:", errScreen)
    isScreenShareActive.value = false
    screenShareError.value = 'Chưa cấp quyền chia sẻ màn hình. Vui lòng bấm thử lại và chọn "Toàn bộ màn hình".'
  } finally {
    isRequestingScreenShare.value = false
  }
}

// Khởi chạy camera quét khuôn mặt điểm danh
const startCheckinCamera = async () => {
  cameraError.value = ''
  checkinFaceCount.value = -1
  faceMatchStatus.value = 'idle'
  faceSimilarityPercent.value = 0
  consecutiveMismatchCount = 0
  recentMatchDistances = []
  
  try {
    const faceapi = await getFaceApi()
    if (!isModelLoaded.value) {
      await Promise.all([
        faceapi.nets.tinyFaceDetector.loadFromUri('/models'),
        faceapi.nets.faceLandmark68TinyNet.loadFromUri('/models'),
        faceapi.nets.faceRecognitionNet.loadFromUri('/models')
      ])
      isModelLoaded.value = true
    }

    // Trích xuất vector đặc trưng từ ảnh hồ sơ nếu chưa có
    if (!avatarDescriptor.value && avatarExtractionStatus.value !== 'ready') {
      await extractAvatarDescriptor()
    }

    let stream: MediaStream
    try {
      // Yêu cầu CẢ Camera và Microphone ngay tại Bước 2 (chế độ bình thường, chưa Fullscreen)
      // Giúp trình duyệt cấp quyền trước, tránh việc popup quyền vi phạm toàn màn hình khi vào thi
      stream = await navigator.mediaDevices.getUserMedia({
        video: { width: { ideal: 640 }, height: { ideal: 480 }, facingMode: 'user' },
        audio: true
      })
    } catch (errWithAudio) {
      console.warn("Không thể mở Micro ở bước điểm danh (thử lại với chỉ Camera):", errWithAudio)
      stream = await navigator.mediaDevices.getUserMedia({
        video: { width: { ideal: 640 }, height: { ideal: 480 }, facingMode: 'user' },
        audio: false
      })
    }
    checkinStream = stream
    if (checkinVideoRef.value) {
      checkinVideoRef.value.srcObject = stream
      checkinVideoRef.value.onplay = () => {
        runCheckinDetection(faceapi)
      }
    }
  } catch (err: any) {
    console.error("Checkin camera error:", err)
    cameraError.value = "Không thể mở camera: " + (err.message || 'Quyền camera bị từ chối hoặc thiết bị không có webcam')
  }
}

// Quét nhận diện & đối soát sinh trắc học khuôn mặt điểm danh
const runCheckinDetection = (faceapi: FaceApiModule) => {
  if (checkinDetectionInterval) clearInterval(checkinDetectionInterval)
  checkinDetectionInterval = setInterval(async () => {
    if (isDetectingCheckinFrame) return
    if (!checkinVideoRef.value || checkinVideoRef.value.paused || checkinVideoRef.value.ended) return
    isDetectingCheckinFrame = true

    try {
      // 1. Quét số lượng khuôn mặt trong khung hình
      const detections = await faceapi.detectAllFaces(
        checkinVideoRef.value,
        new faceapi.TinyFaceDetectorOptions({ inputSize: 224, scoreThreshold: 0.5 })
      )
      checkinFaceCount.value = detections.length

      if (detections.length === 0) {
        faceMatchStatus.value = hasProfileAvatar.value && !avatarDescriptor.value ? 'invalid_reference' : 'no_face'
        faceSimilarityPercent.value = 0
        consecutiveMismatchCount = 0
        recentMatchDistances = []
      } else if (detections.length > 1) {
        faceMatchStatus.value = hasProfileAvatar.value && !avatarDescriptor.value ? 'invalid_reference' : 'multiple_faces'
        faceSimilarityPercent.value = 0
        consecutiveMismatchCount = 0
        recentMatchDistances = []
      } else {
        // 2. Đúng 1 khuôn mặt: So khớp sinh trắc học với ảnh đại diện hồ sơ
        if (avatarDescriptor.value) {
          const webcamFace = await faceapi
            .detectSingleFace(
              checkinVideoRef.value,
              new faceapi.TinyFaceDetectorOptions({ inputSize: 224, scoreThreshold: 0.5 })
            )
            .withFaceLandmarks(true)
            .withFaceDescriptor()

          if (webcamFace && webcamFace.descriptor) {
            const distance = faceapi.euclideanDistance(avatarDescriptor.value, webcamFace.descriptor)

            if (distance <= FACE_MATCH_DISTANCE_THRESHOLD) {
              recentMatchDistances.push(distance)
              if (recentMatchDistances.length > REQUIRED_CONSECUTIVE_MATCHES) {
                recentMatchDistances.shift()
              }
              const avgDistance = recentMatchDistances.reduce((sum, d) => sum + d, 0) / recentMatchDistances.length
              faceSimilarityPercent.value = computeFaceSimilarityPercent(avgDistance)
              consecutiveMismatchCount = 0

              if (recentMatchDistances.length >= REQUIRED_CONSECUTIVE_MATCHES && avgDistance <= FACE_MATCH_DISTANCE_THRESHOLD) {
                faceMatchStatus.value = 'matched'
              } else if (faceMatchStatus.value !== 'matched') {
                faceMatchStatus.value = 'verifying'
              }
            } else {
              recentMatchDistances = []
              consecutiveMismatchCount++
              faceSimilarityPercent.value = computeFaceSimilarityPercent(distance)

              if (consecutiveMismatchCount >= REQUIRED_CONSECUTIVE_MISMATCHES) {
                faceMatchStatus.value = 'mismatched'
              } else if (faceMatchStatus.value !== 'mismatched') {
                faceMatchStatus.value = 'verifying'
              }
            }
          }
        } else if (hasProfileAvatar.value) {
          faceMatchStatus.value = 'invalid_reference'
          faceSimilarityPercent.value = 0
        } else {
          // Thí sinh chưa có ảnh đại diện hồ sơ gốc
          faceMatchStatus.value = 'no_reference'
        }
      }
    } catch (e) {
      console.warn("Lỗi đối soát khuôn mặt điểm danh:", e)
    } finally {
      isDetectingCheckinFrame = false
    }
  }, 500)
}

// Dừng camera điểm danh
const stopCheckinCamera = () => {
  if (checkinDetectionInterval) {
    clearInterval(checkinDetectionInterval)
    checkinDetectionInterval = null
  }
  if (checkinStream) {
    checkinStream.getTracks().forEach(t => t.stop())
    checkinStream = null
  }
  isDetectingCheckinFrame = false
}

// Hẹn giờ 4s ổn định rồi mới bật Anti-Cheat (chỉ bật khi thực sự đã ở chế độ Toàn màn hình)
const scheduleAntiCheatActivation = () => {
  if (startupGraceTimer) {
    clearTimeout(startupGraceTimer)
    startupGraceTimer = null
  }
  startupGraceTimer = setTimeout(() => {
    startupGraceTimer = null
    if (!hasStarted.value || isSubmitting.value) return

    const currentlyFs = !!document.fullscreenElement
    isFullscreen.value = currentlyFs
    if (!currentlyFs) {
      // Nếu trình duyệt vẫn chưa vào toàn màn hình, giữ tạm tắt Anti-Cheat để hiển thị Gate không phạt lỗi
      isAntiCheatActive.value = false
      return
    }

    hasEnteredFullscreenOnce.value = true
    isAntiCheatActive.value = true
    toast.success("Phòng thi đã ổn định. Hệ thống giám sát AI chính thức kích hoạt!", { timeout: 3000 })
  }, 4000)
}

// Chụp ảnh điểm danh và vào thi (Click #2: requestFullscreen NGAY LẬP TỨC trên User Gesture sạch)
const captureMirroredWebcamSnapshot = (videoEl: HTMLVideoElement, quality = 0.85): string => {
  const canvas = document.createElement('canvas')
  canvas.width = videoEl.videoWidth
  canvas.height = videoEl.videoHeight
  const ctx = canvas.getContext('2d')
  if (ctx) {
    ctx.translate(canvas.width, 0)
    ctx.scale(-1, 1)
    ctx.drawImage(videoEl, 0, 0, canvas.width, canvas.height)
  }
  return canvas.toDataURL('image/jpeg', quality)
}

const captureScaledThumbnail = (
  videoEl: HTMLVideoElement,
  mirror = false,
  maxWidth = 360,
  quality = 0.55
): string => {
  if (!videoEl.videoWidth || !videoEl.videoHeight) return ''
  const targetWidth = Math.min(maxWidth, videoEl.videoWidth)
  const targetHeight = Math.max(1, Math.round((videoEl.videoHeight / videoEl.videoWidth) * targetWidth))
  const canvas = document.createElement('canvas')
  canvas.width = targetWidth
  canvas.height = targetHeight
  const ctx = canvas.getContext('2d')
  if (!ctx) return ''
  if (mirror) {
    ctx.translate(targetWidth, 0)
    ctx.scale(-1, 1)
  }
  ctx.drawImage(videoEl, 0, 0, targetWidth, targetHeight)
  return canvas.toDataURL('image/jpeg', quality)
}

const sendLiveSnapshot = async () => {
  if (!requireAiProctoring.value || !hasStarted.value || isSubmitting.value || currentSessionId <= 0) return

  const webcamBase64 =
    videoRef.value && videoRef.value.videoWidth > 0
      ? captureScaledThumbnail(videoRef.value, true, 320, 0.55)
      : ''

  const screenBase64 =
    screenVideoRef.value && screenVideoRef.value.videoWidth > 0 && isScreenShareActive.value
      ? captureScaledThumbnail(screenVideoRef.value, false, 480, 0.55)
      : ''

  if (!webcamBase64 && !screenBase64) return

  try {
    await api.post(`/ExamSession/${currentSessionId}/live-snapshot`, {
      webcamBase64: webcamBase64 || null,
      screenBase64: screenBase64 || null
    })
  } catch {
    // Bỏ qua lỗi mạng tạm thời ở chu kỳ ảnh thu nhỏ
  }
}

const startLiveSnapshotLoop = () => {
  if (liveSnapshotInitialTimeout) {
    clearTimeout(liveSnapshotInitialTimeout)
    liveSnapshotInitialTimeout = null
  }
  if (liveSnapshotInterval) {
    clearInterval(liveSnapshotInterval)
    liveSnapshotInterval = null
  }
  liveSnapshotInitialTimeout = setTimeout(() => {
    void sendLiveSnapshot()
  }, 3000)
  liveSnapshotInterval = setInterval(() => {
    void sendLiveSnapshot()
  }, 15000)
}

const captureAndStartExam = async () => {
  if (!canEnterExamRoom.value) return

  let snapshotBase64 = ''
  if (checkinVideoRef.value && checkinVideoRef.value.videoWidth > 0) {
    snapshotBase64 = captureMirroredWebcamSnapshot(checkinVideoRef.value, 0.85)
  }

  // Gọi requestFullscreen NGAY LẬP TỨC trước bất kỳ await khác để không mất User Activation
  try {
    if (!document.fullscreenElement) {
      await document.documentElement.requestFullscreen()
    }
  } catch (e) {
    console.warn("Trình duyệt không cho phép bật Fullscreen tự động:", e)
  }

  const enteredFs = !!document.fullscreenElement
  isFullscreen.value = enteredFs
  if (enteredFs) {
    hasEnteredFullscreenOnce.value = true
  }

  stopCheckinCamera()
  await startExamProcess(false, snapshotBase64)
}

// 3. Khởi tạo quy trình thi & Fullscreen
const startExamProcess = async (isResuming = false, checkinSnapshotBase64?: string) => {
  hasStarted.value = true
  isAntiCheatActive.value = false // Tạm thời khóa Anti-cheat cho tới khi Fullscreen & AI ổn định

  if (requireAiProctoring.value) {
    // Dự phòng nếu chưa ở Fullscreen (VD: gọi trực tiếp từ F5 resume)
    if (!document.fullscreenElement) {
      try {
        await document.documentElement.requestFullscreen()
      } catch (e) {
        console.warn("Trình duyệt chặn tự động bật Fullscreen (sẽ hiển thị nút kích hoạt an toàn):", e)
      }
    }

    const currentlyFs = !!document.fullscreenElement
    isFullscreen.value = currentlyFs
    if (currentlyFs) {
      hasEnteredFullscreenOnce.value = true
    }

    // Kích hoạt toàn diện bộ lọc phím tắt, chuột phải, clipboard & devtools
    registerAntiCheatListeners()
  }

  // Nếu không phải là khôi phục phiên cũ thì gọi start kèm ảnh điểm danh
  if (!isResuming) {
    try {
      const res = await api.post(`/ExamSession/start/${examId}`, {
        checkinSnapshotBase64: checkinSnapshotBase64 || null,
        consentAccepted: hasAgreedPrivacy.value || !requireAiProctoring.value
      })
      currentSessionId = res.data.id || res.data.Id
    } catch (err: any) {
      const errData = err.response?.data
      if (errData?.code === 'NOT_IN_CLASS' || errData?.code === 'NOT_IN_WHITELIST') {
        toast.error(errData.message || 'Bạn không nằm trong danh sách sinh viên được cấp phép dự thi ca thi này!')
        hasStarted.value = false
        removeAntiCheatListeners()
        router.push('/student')
        return
      }
      if (errData?.code === 'TOO_LATE') {
        toast.error(errData.message || 'Bạn đã vào trễ quá thời gian quy định!')
        timingStatus.value = 'too_late'
        hasStarted.value = false
        removeAntiCheatListeners()
        return
      }
      if (errData?.code === 'NOT_STARTED') {
        toast.warning(errData.message || 'Ca thi chưa bắt đầu!')
        timingStatus.value = 'waiting'
        hasStarted.value = false
        removeAntiCheatListeners()
        return
      }
      if (errData?.code === 'EXPIRED') {
        toast.error(errData.message || 'Ca thi đã kết thúc!')
        timingStatus.value = 'ended'
        hasStarted.value = false
        removeAntiCheatListeners()
        return
      }
      console.log("Phiên thi đã tồn tại trước đó hoặc có lỗi:", err)
    }
  }

  // Đếm ngược thời gian
  clearInterval(timer)
  timer = setInterval(() => {
    if (timeLeft.value > 0) {
      timeLeft.value--
    } else {
      clearInterval(timer)
      toast.warning("Hết giờ làm bài! Hệ thống đang tự động nộp bài...")
      submitExam()
    }
  }, 1000)

  // Khởi chạy nhịp tim 6 giây/lần để nhận lệnh Giám thị tức thì và đồng bộ đồng hồ máy chủ
  startHeartbeat()

  await nextTick()

  if (requireAiProctoring.value) {
    // Gắn screenStream vào thẻ <video> sau khi DOM phòng thi đã mount để chụp bằng chứng màn hình hoạt động
    if (screenStream && screenVideoRef.value) {
      screenVideoRef.value.srcObject = screenStream
      screenVideoRef.value.play().catch(() => {})
    }

    await startAI()
    startLiveSnapshotLoop()

    // 4. Grace Period 4 giây: Chỉ hẹn giờ kích hoạt Anti-Cheat nếu thực sự đang ở Toàn màn hình
    if (document.fullscreenElement) {
      scheduleAntiCheatActivation()
    }
  }
}

// Bật toàn màn hình từ Non-punitive Gate (khi resume sau F5 hoặc trình duyệt chặn requestFullscreen ban đầu)
const enterFullscreenAndActivate = async () => {
  try {
    if (!document.fullscreenElement) {
      await document.documentElement.requestFullscreen()
    }
  } catch (e) {
    toast.warning('Trình duyệt không cho phép bật Toàn màn hình. Vui lòng nhấn F11 hoặc thử lại.')
    console.warn("Lỗi bật Fullscreen tại Entry Gate:", e)
  }

  const currentlyFs = !!document.fullscreenElement
  isFullscreen.value = currentlyFs
  if (currentlyFs) {
    hasEnteredFullscreenOnce.value = true
    if (!isAntiCheatActive.value) {
      scheduleAntiCheatActivation()
    }
  }
}

// Mã hóa PCM Float32 sang tệp WAV 16-bit Mono (tự động nén về 16kHz, luôn có header RIFF/WAVE chuẩn)
const encodePcmToWavBlob = (
  samples: Float32Array,
  sourceSampleRate: number,
  targetSampleRate = WAV_TARGET_SAMPLE_RATE
): Blob => {
  const outSampleRate = sourceSampleRate > targetSampleRate ? targetSampleRate : sourceSampleRate
  const ratio = sourceSampleRate / outSampleRate
  const outLength = Math.max(1, Math.floor(samples.length / ratio))
  const dataByteLength = outLength * 2
  const buffer = new ArrayBuffer(44 + dataByteLength)
  const view = new DataView(buffer)

  const writeAscii = (offset: number, text: string) => {
    for (let i = 0; i < text.length; i++) {
      view.setUint8(offset + i, text.charCodeAt(i))
    }
  }

  writeAscii(0, 'RIFF')
  view.setUint32(4, 36 + dataByteLength, true)
  writeAscii(8, 'WAVE')
  writeAscii(12, 'fmt ')
  view.setUint32(16, 16, true) // PCM fmt chunk size
  view.setUint16(20, 1, true)  // AudioFormat = 1 (PCM)
  view.setUint16(22, 1, true)  // NumChannels = 1 (Mono)
  view.setUint32(24, outSampleRate, true)
  view.setUint32(28, outSampleRate * 2, true) // ByteRate
  view.setUint16(32, 2, true)  // BlockAlign
  view.setUint16(34, 16, true) // BitsPerSample
  writeAscii(36, 'data')
  view.setUint32(40, dataByteLength, true)

  let byteOffset = 44
  for (let i = 0; i < outLength; i++) {
    const pos = i * ratio
    const idx = Math.min(samples.length - 1, Math.floor(pos))
    const nextIdx = Math.min(samples.length - 1, idx + 1)
    const frac = pos - idx
    const s0 = samples[idx] ?? 0
    const s1 = samples[nextIdx] ?? s0
    const interpolated = s0 * (1 - frac) + s1 * frac
    const clamped = Math.max(-1, Math.min(1, interpolated))
    const pcm16 = Math.round(clamped * (clamped < 0 ? 0x8000 : 0x7FFF))
    view.setInt16(byteOffset, pcm16, true)
    byteOffset += 2
  }

  return new Blob([buffer], { type: 'audio/wav' })
}

// Khởi chạy bộ ghi âm ngầm dạng Circular PCM Ring Buffer (luôn giữ 6s gần nhất, không bao giờ mất header)
const startAudioRecorder = (ctx: AudioContext, source: MediaStreamAudioSourceNode) => {
  try {
    if (audioProcessorNode) {
      try { audioProcessorNode.disconnect() } catch {}
      audioProcessorNode = null
    }
    if (audioMuteGainNode) {
      try { audioMuteGainNode.disconnect() } catch {}
      audioMuteGainNode = null
    }

    pcmSourceSampleRate = ctx.sampleRate || 48000
    pcmRingBuffer = new Float32Array(Math.floor(pcmSourceSampleRate * AUDIO_BUFFER_SECONDS))
    pcmWriteIndex = 0
    pcmFilledSamples = 0

    audioProcessorNode = ctx.createScriptProcessor(4096, 1, 1)
    audioMuteGainNode = ctx.createGain()
    audioMuteGainNode.gain.value = 0 // Tắt tiếng đầu ra để tránh vọng âm nhưng vẫn giữ đồ thị WebAudio chạy

    audioProcessorNode.onaudioprocess = (event) => {
      if (!pcmRingBuffer) return
      const input = event.inputBuffer.getChannelData(0)
      const ringLen = pcmRingBuffer.length
      for (let i = 0; i < input.length; i++) {
        pcmRingBuffer[pcmWriteIndex] = input[i] ?? 0
        pcmWriteIndex = (pcmWriteIndex + 1) % ringLen
        if (pcmFilledSamples < ringLen) {
          pcmFilledSamples++
        }
      }
    }

    source.connect(audioProcessorNode)
    audioProcessorNode.connect(audioMuteGainNode)
    audioMuteGainNode.connect(ctx.destination)
  } catch (e) {
    console.warn("Không thể khởi tạo PCM Ring Buffer ghi âm:", e)
  }
}

// Trích xuất đoạn audio 6s gần nhất dạng base64 audio/wav
const getAudioBufferBase64 = (): Promise<string> => {
  return new Promise((resolve) => {
    if (!pcmRingBuffer || pcmFilledSamples < Math.floor(pcmSourceSampleRate * 0.5)) {
      resolve('')
      return
    }
    try {
      const ringLen = pcmRingBuffer.length
      const ordered = new Float32Array(pcmFilledSamples)
      if (pcmFilledSamples < ringLen) {
        ordered.set(pcmRingBuffer.subarray(0, pcmFilledSamples), 0)
      } else {
        const tailLen = ringLen - pcmWriteIndex
        ordered.set(pcmRingBuffer.subarray(pcmWriteIndex), 0)
        if (pcmWriteIndex > 0) {
          ordered.set(pcmRingBuffer.subarray(0, pcmWriteIndex), tailLen)
        }
      }

      const wavBlob = encodePcmToWavBlob(ordered, pcmSourceSampleRate, WAV_TARGET_SAMPLE_RATE)
      const reader = new FileReader()
      reader.onloadend = () => {
        resolve((reader.result as string) || '')
      }
      reader.onerror = () => resolve('')
      reader.readAsDataURL(wavBlob)
    } catch {
      resolve('')
    }
  })
}

// 4. Khởi động AI với Bộ lọc chống phạt oan (Smart Debouncing Filter)
const startAI = async () => {
  try {
    const faceapi = await getFaceApi()
    await Promise.all([
      faceapi.nets.tinyFaceDetector.loadFromUri('/models'),
      faceapi.nets.faceLandmark68TinyNet.loadFromUri('/models')
    ])
    
    let stream: MediaStream
    try {
      // Tắt autoGainControl để tránh trình duyệt tự khuếch đại tiếng quạt, gõ phím, bấm chuột trong phòng yên tĩnh
      stream = await navigator.mediaDevices.getUserMedia({
        video: true,
        audio: {
          echoCancellation: true,
          noiseSuppression: true,
          autoGainControl: false
        }
      })
    } catch {
      try {
        stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: true })
      } catch (eAudio) {
        console.warn("Không thể kích hoạt Micro trong bài thi, tiếp tục chỉ với Camera:", eAudio)
        stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: false })
      }
    }

    // Audio Context Setup nếu có âm thanh (kích hoạt cả Adaptive Speech-Band VAD lẫn Circular PCM Ring Buffer)
    if (stream.getAudioTracks().length > 0) {
      try {
        audioContext = new (window.AudioContext || (window as any).webkitAudioContext)()
        if (audioContext.state === 'suspended') {
          await audioContext.resume().catch(() => {})
        }
        analyser = audioContext.createAnalyser()
        analyser.fftSize = 1024
        analyser.smoothingTimeConstant = 0.25
        microphone = audioContext.createMediaStreamSource(stream)
        microphone.connect(analyser)
        startAudioRecorder(audioContext, microphone)
        speechVad.reset()

        const timeData = new Float32Array(analyser.fftSize)
        const freqDbData = new Float32Array(analyser.frequencyBinCount)
        const sampleRate = audioContext.sampleRate || 48000
        let isRecordingAudioAlert = false

        // Phân tích Adaptive Speech-Band VAD mỗi 100ms (hiệu chuẩn nền ồn ngay trong thời gian ổn định đầu giờ để phản hồi tức thì)
        audioInterval = setInterval(async () => {
          if (!analyser || !hasStarted.value || isSubmitting.value || isRecordingAudioAlert) return
          if (audioContext && audioContext.state === 'suspended') {
            audioContext.resume().catch(() => {})
            return
          }
          analyser.getFloatTimeDomainData(timeData)
          analyser.getFloatFrequencyData(freqDbData)

          const evaluation = speechVad.evaluateFrame(
            timeData,
            freqDbData,
            sampleRate,
            analyser.fftSize,
            Date.now(),
            isAntiCheatActive.value
          )

          if (evaluation.triggered && isAntiCheatActive.value) {
            isRecordingAudioAlert = true
            try {
              isCheating.value = true
              statusMessage.value = '⚠️ CẢNH BÁO: Phát hiện tiếng nói / trao đổi trong phòng thi!'
              const audioBase64 = await getAudioBufferBase64()
              recordViolation(
                'Âm thanh / Tiếng nói trong phòng thi',
                'Lưu ý: Phát hiện tiếng nói / trao đổi trong phòng thi.',
                false,
                'camera',
                audioBase64,
                'soft'
              )
            } finally {
              isRecordingAudioAlert = false
            }
          }
        }, DEFAULT_SPEECH_VAD_CONFIG.frameIntervalMs)
      } catch (errAudioCtx) {
        console.warn("Lỗi khởi tạo AudioContext:", errAudioCtx)
      }
    }

    if (videoRef.value) {
      videoRef.value.srcObject = stream
      videoRef.value.onplay = () => {
        statusMessage.value = 'Hệ thống AI giám sát bình thường'
        detectFaces(faceapi)
      }
    }
  } catch (err) {
    statusMessage.value = 'Vui lòng cấp quyền Camera & Micro!'
  }
}

// Phát hiện khuôn mặt thông minh & Head Pose Yaw Tracking (Quay đầu sang trái / phải)
const detectFaces = (faceapi: FaceApiModule) => {
  if (!videoRef.value || !canvasRef.value) return
  const displaySize = { width: videoRef.value.clientWidth, height: videoRef.value.clientHeight }
  faceapi.matchDimensions(canvasRef.value, displaySize)

  lastIdentityCheckAt = Date.now()
  consecutiveIdentityMismatchCount = 0
  isCheckingIdentity = false
  consecutiveEyeGazeCount = 0
  lastEyeGazeDirection = 'center'
  void initEyeGazeTracker()

  faceDetectionInterval = setInterval(async () => {
    if (!videoRef.value || !canvasRef.value || isSubmitting.value || !hasStarted.value) return
    
    // Quét khuôn mặt kèm 68 điểm mốc đặc trưng (Landmarks)
    const detections = await faceapi.detectAllFaces(
      videoRef.value, 
      new faceapi.TinyFaceDetectorOptions({ inputSize: 224, scoreThreshold: 0.5 })
    ).withFaceLandmarks(true)

    const resizedDetections = faceapi.resizeResults(detections, displaySize)
    canvasRef.value.getContext('2d')?.clearRect(0, 0, canvasRef.value.width, canvasRef.value.height)
    for (const det of resizedDetections) {
      const box = det.detection.box
      const mirroredBox = new faceapi.Box({
        x: displaySize.width - box.x - box.width,
        y: box.y,
        width: box.width,
        height: box.height
      })
      new faceapi.draw.DrawBox(mirroredBox, {
        label: det.detection.score.toFixed(2)
      }).draw(canvasRef.value)
    }

    // A. Không thấy khuôn mặt
    if (detections.length === 0) {
      consecutiveNoFaceCount++
      consecutiveMultiFaceCount = 0
      consecutiveTurnHeadCount = 0
      consecutiveEyeGazeCount = 0
      lastEyeGazeDirection = 'center'
      isCheating.value = true
      statusMessage.value = `⚠️ Không phát hiện khuôn mặt (${consecutiveNoFaceCount}/4s)`

      if (consecutiveNoFaceCount >= 4) {
        if (isAntiCheatActive.value) {
          recordViolation('Không thấy khuôn mặt (>3s liên tục)', 'CẢNH BÁO: Không phát hiện khuôn mặt trước camera!', false, 'camera')
        }
        consecutiveNoFaceCount = 0
      }
    } 
    // B. Nhiều người trong khung hình
    else if (detections.length > 1) {
      consecutiveMultiFaceCount++
      consecutiveNoFaceCount = 0
      consecutiveTurnHeadCount = 0
      consecutiveEyeGazeCount = 0
      lastEyeGazeDirection = 'center'
      isCheating.value = true
      statusMessage.value = `⚠️ Phát hiện nhiều người (${consecutiveMultiFaceCount}/3s)`

      if (consecutiveMultiFaceCount >= 3) {
        if (isAntiCheatActive.value) {
          recordViolation('Phát hiện nhiều người trong khung hình', 'CẢNH BÁO: Phát hiện nhiều người trong khung hình camera!', false, 'camera')
        }
        consecutiveMultiFaceCount = 0
      }
    } 
    // C. Đúng 1 khuôn mặt: Kiểm tra góc quay đầu (Head Pose Yaw Tracking) & hướng liếc mắt (Eye Gaze)
    else {
      consecutiveNoFaceCount = 0
      consecutiveMultiFaceCount = 0

      // Phân tích góc quay đầu từ tọa độ Mũi và 2 Mép Má
      const landmarks = detections[0].landmarks
      let isTurningHead = false
      if (landmarks) {
        const nose = landmarks.getNose()
        const jaw = landmarks.getJawOutline()
        if (nose && jaw && nose.length >= 4 && jaw.length >= 17) {
          const noseTipX = nose[3].x
          const leftJawX = jaw[0].x
          const rightJawX = jaw[16].x
          const faceSpan = rightJawX - leftJawX
          if (faceSpan > 25) {
            const ratio = (noseTipX - leftJawX) / faceSpan
            // Nhìn thẳng: ratio ~ 0.45 - 0.55
            // Quay đầu sang bên: ratio < 0.35 hoặc ratio > 0.65
            if (ratio < 0.35 || ratio > 0.65) {
              isTurningHead = true
              consecutiveTurnHeadCount++
              consecutiveEyeGazeCount = 0
              lastEyeGazeDirection = 'center'
              const dir = ratio < 0.35 ? 'phải' : 'trái'
              isCheating.value = true
              statusMessage.value = `⚠️ Quay đầu sang ${dir} (${consecutiveTurnHeadCount}/4s)`

              if (consecutiveTurnHeadCount >= 4) {
                if (isAntiCheatActive.value) {
                  recordViolation(
                    `Quay đầu sang ${dir} (>4s)`,
                    `Lưu ý: Vui lòng nhìn thẳng vào màn hình, hạn chế quay đầu sang ${dir}.`,
                    false,
                    'camera',
                    undefined,
                    'soft'
                  )
                }
                consecutiveTurnHeadCount = 0
              }
            }
          }
        }
      }

      if (!isTurningHead) {
        consecutiveTurnHeadCount = 0

        const gaze = analyzeEyeGaze(videoRef.value, performance.now())
        if (gaze && !gaze.isBlinking && gaze.direction !== 'center') {
          if (gaze.direction === lastEyeGazeDirection) {
            consecutiveEyeGazeCount++
          } else {
            lastEyeGazeDirection = gaze.direction
            consecutiveEyeGazeCount = 1
          }

          isCheating.value = true
          if (gaze.direction === 'down') {
            statusMessage.value = `⚠️ Nhìn xuống dưới (${consecutiveEyeGazeCount}/4s)`
          } else {
            const dirText = gaze.direction === 'left' ? 'trái' : 'phải'
            statusMessage.value = `⚠️ Liếc mắt sang ${dirText} (${consecutiveEyeGazeCount}/4s)`
          }

          if (consecutiveEyeGazeCount >= 4) {
            if (isAntiCheatActive.value) {
              if (gaze.direction === 'down') {
                recordViolation(
                  'Liếc mắt nhìn xuống dưới (>4s nghi vấn xem tài liệu/điện thoại)',
                  'Lưu ý: Vui lòng hạn chế nhìn xuống bàn hoặc thiết bị khác trong khi làm bài.',
                  false,
                  'camera',
                  undefined,
                  'soft'
                )
              } else {
                const dirText = gaze.direction === 'left' ? 'trái' : 'phải'
                recordViolation(
                  `Liếc mắt sang ${dirText} (>4s nghi vấn nhìn tài liệu)`,
                  `Lưu ý: Vui lòng tập trung nhìn vào màn hình, hạn chế liếc mắt sang ${dirText}.`,
                  false,
                  'camera',
                  undefined,
                  'soft'
                )
              }
            }
            consecutiveEyeGazeCount = 0
            lastEyeGazeDirection = 'center'
          }
        } else {
          consecutiveEyeGazeCount = 0
          lastEyeGazeDirection = 'center'
          isCheating.value = false
          statusMessage.value = 'Hệ thống AI giám sát bình thường'
        }

        // Đối soát lại danh tính định kỳ mỗi 45 giây giữa giờ thi (chống đổi người sau điểm danh)
        if (avatarDescriptor.value && isAntiCheatActive.value && !isCheckingIdentity && Date.now() - lastIdentityCheckAt >= 45000) {
          isCheckingIdentity = true
          try {
            const liveFace = await faceapi
              .detectSingleFace(
                videoRef.value,
                new faceapi.TinyFaceDetectorOptions({ inputSize: 224, scoreThreshold: 0.5 })
              )
              .withFaceLandmarks(true)
              .withFaceDescriptor()

            if (liveFace && liveFace.descriptor) {
              const distance = faceapi.euclideanDistance(avatarDescriptor.value, liveFace.descriptor)
              const now = Date.now()
              if (distance > LIVE_REVERIFY_DISTANCE_THRESHOLD) {
                consecutiveIdentityMismatchCount++
                if (consecutiveIdentityMismatchCount === 1) {
                  // Kiểm tra xác nhận lại sau 5 giây để tránh báo oan do lệch sáng nhất thời
                  lastIdentityCheckAt = now - 40000
                } else {
                  isCheating.value = true
                  statusMessage.value = '⚠️ Khuôn mặt không khớp hồ sơ!'
                  recordViolation(
                    'Nghi vấn đổi người làm bài (khuôn mặt không khớp ảnh hồ sơ)',
                    'CẢNH BÁO NGHIÊM TRỌNG: Khuôn mặt trước camera không khớp với ảnh hồ sơ thí sinh!',
                    false,
                    'camera'
                  )
                  consecutiveIdentityMismatchCount = 0
                  lastIdentityCheckAt = now
                }
              } else {
                consecutiveIdentityMismatchCount = 0
                lastIdentityCheckAt = now
              }
            }
          } catch (errReverify) {
            console.warn('Lỗi đối soát định kỳ khuôn mặt trong khi thi:', errReverify)
          } finally {
            isCheckingIdentity = false
          }
        }
      }
    }
  }, 1000)
}

// Ghi nhận vi phạm tập trung: phân tách Vi phạm cứng (cộng ngưỡng đình chỉ) và Cảnh báo mềm (chỉ lưu bằng chứng hậu kiểm)
const recordViolation = (
  type: string,
  message: string,
  force = false,
  source: 'screen' | 'camera' = 'camera',
  base64Audio?: string,
  severity: 'hard' | 'soft' = 'hard'
) => {
  if (!requireAiProctoring.value || !hasStarted.value || !isAntiCheatActive.value || isSubmitting.value) {
    return
  }

  const now = Date.now()

  if (severity === 'soft') {
    const category = getViolationCategory(type)
    const lastSoftAt = lastSoftWarningByCategory[category] ?? 0
    if (!force && now - lastSoftAt < SOFT_WARNING_DEBOUNCE_MS) {
      return
    }
    lastSoftWarningByCategory[category] = now
    softWarnings.value++
    logCheating(type, source, base64Audio, 'soft')
    toast.info(`${message} (Đã ghi nhận cảnh báo mềm cho giám thị hậu kiểm)`, { timeout: 3500 })
    return
  }

  if (!force && now - lastViolationTimestamp < VIOLATION_DEBOUNCE_MS) {
    console.warn(`[AntiCheat] Bỏ qua vi phạm liên đới '${type}' trong chu kỳ hạ nhiệt (3.5s)`)
    return
  }
  lastViolationTimestamp = now

  cheatViolations.value++
  logCheating(type, source, base64Audio, 'hard')

  const limit = maxViolations.value
  if (limit > 0 && cheatViolations.value >= limit) {
    toast.error(`CẢNH BÁO TỐI ĐA: Bạn đã vi phạm nội quy ${limit} lần. Hệ thống tự động thu bài!`, { timeout: 6000 })
    setTimeout(() => {
      submitExam()
    }, 1500)
  } else {
    const countLabel = limit > 0 ? `${cheatViolations.value}/${limit}` : `lần ${cheatViolations.value}`
    toast.warning(`${message} (Vi phạm ${countLabel})`, { timeout: 4000 })
  }
}

// Ghi nhật ký gian lận gửi kèm ảnh chụp (Màn hình hoặc Camera) và Audio (nếu có)
const logCheating = async (
  type: string,
  source: 'screen' | 'camera' = 'camera',
  base64Audio?: string,
  severity: 'hard' | 'soft' = 'hard'
) => {
  if (isSubmitting.value || !hasStarted.value) return
  const now = Date.now()
  const category = getViolationCategory(type)
  const lastCatLog = lastLogTimeByCategory[category] ?? 0
  if (now - lastCatLog < 3000) return
  lastLogTimeByCategory[category] = now
  if (currentSessionId === 0) return

  let base64Image = ''
  // 1. Chụp màn hình máy tính nếu vi phạm liên quan đến Màn hình / Tab / Cửa sổ và có luồng Screen Share
  if (source === 'screen' && screenVideoRef.value && screenVideoRef.value.videoWidth > 0 && isScreenShareActive.value) {
    const tempCanvas = document.createElement('canvas')
    tempCanvas.width = screenVideoRef.value.videoWidth
    tempCanvas.height = screenVideoRef.value.videoHeight
    const ctx = tempCanvas.getContext('2d')
    ctx?.drawImage(screenVideoRef.value, 0, 0, tempCanvas.width, tempCanvas.height)
    base64Image = tempCanvas.toDataURL('image/jpeg', 0.8)
  } 
  // 2. Chụp camera webcam cho vi phạm thể lý (mặt, người, quay đầu) hoặc fallback
  else if (videoRef.value && videoRef.value.videoWidth > 0) {
    base64Image = captureMirroredWebcamSnapshot(videoRef.value, 0.8)
  }

  try {
    await api.post('/CheatingLog', {
      ExamSessionId: currentSessionId,
      CheatingType: type,
      Base64Image: base64Image,
      Base64Audio: base64Audio || null,
      EvidenceSource: source === 'screen' ? 'Screen' : 'Webcam',
      Severity: severity === 'soft' ? 'Soft' : 'Hard'
    })
  } catch (e) {
    console.error("Lỗi khi ghi nhật ký vi phạm:", e)
  }
}

// Bắt sự kiện chuyển Tab hoặc ẩn trình duyệt -> CHỤP MÀN HÌNH
const handleVisibilityChange = () => {
  if (document.hidden && hasStarted.value && isAntiCheatActive.value && !isSubmitting.value) {
    recordViolation('Chuyển Tab / Rời cửa sổ thi', 'CẢNH BÁO: Bạn vừa chuyển Tab hoặc ẩn trình duyệt!', false, 'screen')
  }
}

// Bắt sự kiện thoát Fullscreen -> CHỤP MÀN HÌNH (Chỉ phạt nếu thí sinh thực sự đã vào Fullscreen trước đó)
const handleFullscreenChange = () => {
  const currentlyFs = !!document.fullscreenElement
  isFullscreen.value = currentlyFs

  if (currentlyFs) {
    hasEnteredFullscreenOnce.value = true
    if (hasStarted.value && !isAntiCheatActive.value && !isSubmitting.value && !startupGraceTimer) {
      scheduleAntiCheatActivation()
    }
    return
  }

  if (hasEnteredFullscreenOnce.value && hasStarted.value && isAntiCheatActive.value && !isSubmitting.value) {
    recordViolation('Thoát Toàn màn hình', 'CẢNH BÁO: Bạn vừa thoát chế độ toàn màn hình!', false, 'screen')
  }
}

// Bật lại toàn màn hình khi thí sinh bị thoát ngoài ý muốn
const reenterFullscreen = async () => {
  try {
    if (!document.fullscreenElement) {
      await document.documentElement.requestFullscreen()
    }
    const currentlyFs = !!document.fullscreenElement
    isFullscreen.value = currentlyFs
    if (currentlyFs) {
      hasEnteredFullscreenOnce.value = true
    }
  } catch (e) {
    console.warn("Lỗi khi bật lại toàn màn hình:", e)
  }
}

// 1. Vô hiệu hóa chuột phải (Context Menu) âm thầm — không cảnh báo đỏ tránh phạt oan khi chạm nhầm touchpad/chuột
const handleContextMenu = (e: MouseEvent) => {
  if (!hasStarted.value) return
  e.preventDefault()
  e.stopPropagation()
  return false
}

// 2. Chặn Clipboard (Copy, Cut, Paste) -> CHỤP MÀN HÌNH
const handleClipboardEvent = (e: ClipboardEvent) => {
  if (!hasStarted.value) return
  e.preventDefault()
  e.stopPropagation()
  if (!isAntiCheatActive.value) return
  const typeName = e.type === 'copy' ? 'Sao chép (Copy)' : e.type === 'cut' ? 'Cắt (Cut)' : 'Dán (Paste)'
  recordViolation(`Cố ý thao tác Clipboard: ${typeName}`, `CẢNH BÁO: Nghiêm cấm ${typeName} nội dung đề thi!`, false, 'screen')
  return false
}

// 3. Chặn phím tắt DevTools, View Source, Copy/Paste, In ấn -> CHỤP MÀN HÌNH
const handleKeyDown = (e: KeyboardEvent) => {
  if (!hasStarted.value) return

  const key = e.key.toUpperCase()
  const isCtrlOrMeta = e.ctrlKey || e.metaKey
  const isShift = e.shiftKey

  // F12 -> DevTools
  if (e.key === 'F12' || e.keyCode === 123) {
    e.preventDefault()
    e.stopPropagation()
    if (isAntiCheatActive.value) {
      recordViolation('Cố ý mở công cụ nhà phát triển DevTools (F12)', 'CẢNH BÁO ĐẶC BIỆT: Mở DevTools F12 bị nghiêm cấm!', false, 'screen')
    }
    return false
  }

  // Ctrl + Shift + I / J / C -> DevTools Inspect / Console
  if (isCtrlOrMeta && isShift && (key === 'I' || key === 'J' || key === 'C')) {
    e.preventDefault()
    e.stopPropagation()
    if (isAntiCheatActive.value) {
      recordViolation(`Cố ý mở DevTools Inspect (Ctrl+Shift+${key})`, 'CẢNH BÁO ĐẶC BIỆT: Cố ý Inspect mã nguồn!', false, 'screen')
    }
    return false
  }

  // Ctrl + U -> View Source
  if (isCtrlOrMeta && key === 'U') {
    e.preventDefault()
    e.stopPropagation()
    if (isAntiCheatActive.value) {
      recordViolation('Cố ý xem mã nguồn đề thi (Ctrl+U)', 'CẢNH BÁO: Cố ý xem mã nguồn đề thi!', false, 'screen')
    }
    return false
  }

  // Ctrl + C / V / X / A
  if (isCtrlOrMeta && (key === 'C' || key === 'V' || key === 'X' || key === 'A')) {
    e.preventDefault()
    e.stopPropagation()
    if (isAntiCheatActive.value) {
      recordViolation(`Cố ý dùng phím tắt Clipboard/SelectAll (Ctrl+${key})`, `CẢNH BÁO: Phím tắt Ctrl+${key} bị vô hiệu hóa trong phòng thi!`, false, 'screen')
    }
    return false
  }

  // Ctrl + P / S -> Print / Save
  if (isCtrlOrMeta && (key === 'P' || key === 'S')) {
    e.preventDefault()
    e.stopPropagation()
    if (isAntiCheatActive.value) {
      recordViolation(`Cố ý in hoặc lưu đề thi (Ctrl+${key})`, 'CẢNH BÁO: Không được phép in hoặc lưu đề thi!', false, 'screen')
    }
    return false
  }
}

// 4. Window Blur (mất focus / chuyển app) -> CHỤP MÀN HÌNH
const handleWindowBlur = () => {
  if (!hasStarted.value || !isAntiCheatActive.value || isSubmitting.value) return
  recordViolation('Rời tiêu điểm cửa sổ thi (Window Blur / Chuyển ứng dụng)', 'CẢNH BÁO: Cửa sổ làm bài bị mất tiêu điểm!', false, 'screen')
}

const registerAntiCheatListeners = () => {
  document.addEventListener('fullscreenchange', handleFullscreenChange)
  document.addEventListener('visibilitychange', handleVisibilityChange)
  document.addEventListener('contextmenu', handleContextMenu, true)
  document.addEventListener('copy', handleClipboardEvent, true)
  document.addEventListener('cut', handleClipboardEvent, true)
  document.addEventListener('paste', handleClipboardEvent, true)
  window.addEventListener('keydown', handleKeyDown, true)
  window.addEventListener('blur', handleWindowBlur)
}

const removeAntiCheatListeners = () => {
  document.removeEventListener('fullscreenchange', handleFullscreenChange)
  document.removeEventListener('visibilitychange', handleVisibilityChange)
  document.removeEventListener('contextmenu', handleContextMenu, true)
  document.removeEventListener('copy', handleClipboardEvent, true)
  document.removeEventListener('cut', handleClipboardEvent, true)
  document.removeEventListener('paste', handleClipboardEvent, true)
  window.removeEventListener('keydown', handleKeyDown, true)
  window.removeEventListener('blur', handleWindowBlur)
}

// 5. Nộp bài thi & Dọn dẹp tài nguyên phòng thi
const stopAllExamRuntimes = () => {
  if (startupGraceTimer) {
    clearTimeout(startupGraceTimer)
    startupGraceTimer = null
  }
  removeAntiCheatListeners()
  clearInterval(timer)
  clearInterval(waitingTimer)
  clearInterval(heartbeatInterval)
  heartbeatInterval = null
  if (liveSnapshotInitialTimeout) {
    clearTimeout(liveSnapshotInitialTimeout)
    liveSnapshotInitialTimeout = null
  }
  if (liveSnapshotInterval) {
    clearInterval(liveSnapshotInterval)
    liveSnapshotInterval = null
  }
  clearInterval(faceDetectionInterval)
  disposeEyeGazeTracker()
  clearInterval(audioInterval)
  speechVad.reset()
  clearTimeout(autoSaveDebounceTimer)
  if (audioContext && audioContext.state !== 'closed') {
    try { audioContext.close() } catch (e) {}
  }
  if (videoRef.value && videoRef.value.srcObject) {
    const stream = videoRef.value.srcObject as MediaStream
    stream.getTracks().forEach(track => track.stop())
  }
  if (screenStream) {
    screenStream.getTracks().forEach(track => track.stop())
    screenStream = null
  }
  if (audioProcessorNode) {
    try { audioProcessorNode.disconnect() } catch (e) {}
    audioProcessorNode = null
  }
  if (audioMuteGainNode) {
    try { audioMuteGainNode.disconnect() } catch (e) {}
    audioMuteGainNode = null
  }
  pcmRingBuffer = null
  pcmWriteIndex = 0
  pcmFilledSamples = 0
}

const handleForcedDisqualification = async () => {
  if (isSubmitting.value) return
  isSubmitting.value = true
  hasStarted.value = false
  isAntiCheatActive.value = false
  stopAllExamRuntimes()
  localStorage.removeItem(`exam_answers_${examId}`)
  localStorage.removeItem(`exam_flags_${examId}`)

  if (document.fullscreenElement) {
    try { await document.exitFullscreen() } catch {}
  }

  toast.error('Bạn đã bị giám thị đình chỉ thi do vi phạm quy chế!', { timeout: 6000 })
  router.push('/student')
}

const startHeartbeat = () => {
  if (heartbeatInterval) {
    clearInterval(heartbeatInterval)
    heartbeatInterval = null
  }
  heartbeatInterval = setInterval(async () => {
    if (!hasStarted.value || isSubmitting.value || currentSessionId <= 0) return
    try {
      const res = await api.get(`/ExamSession/${currentSessionId}/heartbeat`)
      const data = res.data || {}

      if (data.isBanned || data.status === 'Banned') {
        await handleForcedDisqualification()
        return
      }

      if (data.status === 'Submitted') {
        isSubmitting.value = true
        hasStarted.value = false
        isAntiCheatActive.value = false
        stopAllExamRuntimes()
        if (document.fullscreenElement) {
          try { await document.exitFullscreen() } catch {}
        }
        router.push(`/exam-result/${currentSessionId}`)
        return
      }

      if (data.proctorWarning) {
        activeProctorWarning.value = data.proctorWarning
        toast.warning(`GIÁM THỊ NHẮC NHỞ: ${data.proctorWarning}`, { timeout: 6000 })
      }

      if (typeof data.remainingSeconds === 'number') {
        if (data.remainingSeconds <= 0) {
          toast.warning('Hết giờ làm bài theo đồng hồ máy chủ! Hệ thống đang tự động nộp bài...')
          submitExam()
        } else if (Math.abs(timeLeft.value - data.remainingSeconds) > 5) {
          timeLeft.value = data.remainingSeconds
        }
      }
    } catch {
      // Mạng chập chờn tạm thời — giữ nguyên bộ đếm cục bộ và thử lại ở nhịp tiếp theo
    }
  }, 6000)
}

const promptSubmitModal = () => {
  showConfirmModal.value = true
}

const confirmAndSubmit = () => {
  showConfirmModal.value = false
  submitExam()
}

const submitExam = async () => {
  if (isSubmitting.value) return
  isSubmitting.value = true
  hasStarted.value = false // Dừng ngay trạng thái thi để mọi event chống gian lận bị vô hiệu hóa
  isAntiCheatActive.value = false
  stopAllExamRuntimes()

  try {
    const res = await api.post('/ExamSession/submit', {
      examId: parseInt(examId.toString()),
      answers: answers.value
    })

    // Dọn dẹp cache lưu tạm bài làm
    localStorage.removeItem(`exam_answers_${examId}`)
    localStorage.removeItem(`exam_flags_${examId}`)
    
    // Thoát toàn màn hình một cách an toàn và êm đẹp
    if (document.fullscreenElement) {
      try {
        await document.exitFullscreen()
      } catch (e) {
        // Trình duyệt có thể đã tự thoát
      }
    }
    
    toast.success('Nộp bài thi thành công!')
    router.push(`/exam-result/${res.data.sessionId}`)
  } catch (err) {
    if (document.fullscreenElement) {
      try {
        await document.exitFullscreen()
      } catch (e) {}
    }
    toast.error("Có lỗi xảy ra hoặc bạn đã nộp bài trước đó!")
    router.push('/student')
  }
}

onUnmounted(() => {
  stopCheckinCamera()
  stopAllExamRuntimes()
})
</script>

<style scoped>
.custom-exam-scrollbar::-webkit-scrollbar {
  width: 6px;
}
.custom-exam-scrollbar::-webkit-scrollbar-track {
  background: transparent;
}
.custom-exam-scrollbar::-webkit-scrollbar-thumb {
  background-color: #d4d4d8;
  border-radius: 9999px;
}
.custom-exam-scrollbar::-webkit-scrollbar-thumb:hover {
  background-color: #a1a1aa;
}
</style>
