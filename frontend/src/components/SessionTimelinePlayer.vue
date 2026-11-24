<template>
  <div class="bg-white rounded-3xl border border-zinc-200 shadow-sm overflow-hidden text-zinc-900">
    
    <!-- Loading State -->
    <div v-if="loading" class="py-16 text-center">
      <div class="animate-spin rounded-full h-8 w-8 border-b-2 border-zinc-900 mx-auto"></div>
      <p class="text-xs font-semibold text-zinc-500 mt-3">Đang đồng bộ dòng thời gian và tính toán chỉ số rủi ro CRI...</p>
    </div>

    <!-- Error State -->
    <div v-else-if="error" class="p-8 text-center">
      <div class="w-10 h-10 rounded-xl bg-rose-50 text-rose-600 mx-auto flex items-center justify-center mb-2">
        <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
        </svg>
      </div>
      <p class="text-sm font-bold text-zinc-800">{{ error }}</p>
      <button @click="loadData" class="mt-3 px-4 py-1.5 text-xs font-bold bg-zinc-900 text-white rounded-xl">Thử lại</button>
    </div>

    <!-- Timeline Body -->
    <div v-else-if="timelineData" class="p-5 sm:p-7 space-y-6">
      
      <!-- Top Section: Student Header & CRI Risk Gauge -->
      <div class="flex flex-col lg:flex-row lg:items-center justify-between gap-4 pb-5 border-b border-zinc-100">
        
        <!-- Left: Student Info -->
        <div class="flex items-center gap-3.5">
          <div class="w-12 h-12 rounded-2xl bg-zinc-100 border border-zinc-200 overflow-hidden flex items-center justify-center text-zinc-800 font-extrabold text-base shrink-0 shadow-2xs">
            <img 
              v-if="timelineData.student.checkinSnapshotUrl" 
              :src="resolveMediaUrl(timelineData.student.checkinSnapshotUrl)" 
              class="w-full h-full object-cover" 
              alt="Face" 
            />
            <img 
              v-else-if="timelineData.student.avatarUrl" 
              :src="resolveMediaUrl(timelineData.student.avatarUrl)" 
              class="w-full h-full object-cover" 
              alt="Avatar" 
            />
            <span v-else>{{ timelineData.student.fullName?.charAt(0) || 'U' }}</span>
          </div>

          <div>
            <div class="flex items-center gap-2 flex-wrap">
              <h3 class="text-base sm:text-lg font-bold text-zinc-900">{{ timelineData.student.fullName }}</h3>
              <span v-if="timelineData.student.username" class="font-mono text-xs font-semibold px-2 py-0.5 rounded-md bg-zinc-100 border border-zinc-200 text-zinc-700">
                MSSV: {{ timelineData.student.username }}
              </span>
              <span class="text-xs px-2 py-0.5 rounded-md font-bold" :class="statusBadgeClass">
                Ca #{{ timelineData.sessionId }} &bull; {{ statusText }}
              </span>
            </div>
            <p class="text-xs text-zinc-500 mt-1">
              Đề thi: <strong class="text-zinc-700">{{ timelineData.exam.title }}</strong> &bull; Thời lượng quy định: {{ timelineData.exam.durationMinutes }} phút
            </p>
          </div>
        </div>

        <!-- Right: Cheating Risk Index (CRI) Card -->
        <div class="flex items-center gap-3 bg-zinc-50 border rounded-2xl p-3 sm:px-4" :class="criCardBorderClass">
          <!-- CRI Circular Dial -->
          <div class="relative w-14 h-14 shrink-0 flex items-center justify-center">
            <svg class="w-full h-full -rotate-90" viewBox="0 0 36 36">
              <path
                class="text-zinc-200"
                stroke-width="3.5"
                stroke="currentColor"
                fill="none"
                d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"
              />
              <path
                :class="criRingColorClass"
                :stroke-dasharray="`${timelineData.cri}, 100`"
                stroke-width="3.5"
                stroke-linecap="round"
                stroke="currentColor"
                fill="none"
                d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"
              />
            </svg>
            <div class="absolute inset-0 flex flex-col items-center justify-center text-center">
              <span class="text-xs font-black" :class="criTextColorClass">{{ timelineData.cri }}%</span>
              <span class="text-[8px] font-bold text-zinc-400 uppercase tracking-tighter">CRI</span>
            </div>
          </div>

          <div>
            <div class="flex items-center gap-1.5">
              <span class="text-xs font-black uppercase tracking-wider" :class="criTextColorClass">
                {{ criTitle }}
              </span>
              <span v-if="timelineData.hasClusteredViolations" class="inline-flex items-center px-1.5 py-0.5 rounded text-[10px] font-bold bg-rose-100 text-rose-700">
                Dồn dập
              </span>
            </div>
            <p class="text-[11px] text-zinc-500 font-medium leading-tight mt-0.5 max-w-[220px]">
              {{ timelineData.stats.total }} vi phạm ghi nhận ({{ timelineData.stats.faceViolations }} AI Mặt, {{ timelineData.stats.tabViolations }} Chuyển Tab)
            </p>
          </div>
        </div>

      </div>

      <!-- Recommendation Notice -->
      <div class="p-3.5 rounded-2xl border text-xs flex items-start gap-2.5" :class="recommendationBoxClass">
        <svg class="w-4 h-4 shrink-0 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
        </svg>
        <div class="leading-relaxed font-medium">
          <strong>Đánh giá giám sát AI:</strong> {{ timelineData.recommendation }}
        </div>
      </div>

      <!-- Heatmap & Timeline Tracks Container -->
      <div class="space-y-3 pt-2">
        
        <div class="flex items-center justify-between">
          <h4 class="text-xs font-black uppercase tracking-wider text-zinc-500 flex items-center gap-1.5">
            <svg class="w-3.5 h-3.5 text-zinc-700" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            Bản đồ nhiệt & Dòng thời gian phân bổ vi phạm (Timeline Heatmap)
          </h4>
          <span class="text-xs font-mono font-semibold text-zinc-500">
            00:00 &rarr; {{ formatMinutes(timelineData.exam.durationMinutes) }}
          </span>
        </div>

        <!-- Track 1: Risk Heatmap Grid (12 Bins) -->
        <div class="space-y-1">
          <div class="grid grid-cols-12 gap-1.5">
            <div 
              v-for="bin in timelineData.heatmapBins" 
              :key="bin.binIndex"
              @mouseenter="hoveredBin = bin"
              @mouseleave="hoveredBin = null"
              class="h-7 rounded-lg transition-all cursor-pointer relative group flex items-center justify-center"
              :class="getBinBg(bin)"
            >
              <span v-if="bin.count > 0" class="text-[10px] font-black" :class="bin.count >= 3 ? 'text-white' : 'text-zinc-800'">
                {{ bin.count }}
              </span>

              <!-- Hover Tooltip for Bin -->
              <div class="absolute bottom-full mb-2 left-1/2 -translate-x-1/2 hidden group-hover:block z-30 pointer-events-none">
                <div class="bg-zinc-900 text-white text-[11px] rounded-lg px-2.5 py-1 whitespace-nowrap shadow-lg">
                  Phút {{ bin.startMinute }} - {{ bin.endMinute }}: <strong>{{ bin.count }} vi phạm</strong>
                </div>
              </div>
            </div>
          </div>
          <div class="flex items-center justify-between text-[10px] text-zinc-400 font-mono px-1">
            <span>Bắt đầu</span>
            <span>25%</span>
            <span>50% (Nửa bài thi)</span>
            <span>75%</span>
            <span>Nộp bài</span>
          </div>
        </div>

        <!-- Track 2: Interactive Event Scrubbing Bar -->
        <div class="relative pt-6 pb-2">
          
          <!-- Continuous Rail Bar -->
          <div 
            ref="railRef"
            @click="handleRailClick"
            class="h-3 bg-zinc-100 border border-zinc-200 rounded-full relative cursor-pointer overflow-visible"
          >
            <!-- Progress Fill to Playhead -->
            <div 
              class="h-full bg-zinc-900/10 rounded-full transition-all"
              :style="{ width: `${currentProgressPercent}%` }"
            ></div>

            <!-- Event Pin Markers -->
            <div 
              v-for="ev in timelineData.timelineEvents" 
              :key="ev.id"
              @click.stop="selectEvent(ev)"
              class="absolute top-1/2 -translate-y-1/2 -translate-x-1/2 z-10 cursor-pointer group"
              :style="{ left: `${ev.progressPercent}%` }"
            >
              <!-- Pin Dot with Pulse on Active -->
              <div 
                class="w-4 h-4 rounded-full border-2 border-white shadow-md transition-transform group-hover:scale-130 flex items-center justify-center"
                :class="[
                  getMarkerColor(ev),
                  activeEvent?.id === ev.id ? 'ring-3 ring-zinc-900 scale-125' : ''
                ]"
              >
                <div class="w-1.5 h-1.5 rounded-full bg-white"></div>
              </div>

              <!-- Pin Hover Tooltip -->
              <div class="absolute bottom-full mb-2.5 left-1/2 -translate-x-1/2 hidden group-hover:block z-40 pointer-events-none">
                <div class="bg-zinc-900/95 text-white rounded-xl p-2.5 text-xs shadow-xl w-48 backdrop-blur-xs">
                  <div class="flex items-center justify-between text-[10px] text-zinc-400 mb-1">
                    <span>Phút thứ {{ ev.relativeMinutes }}'</span>
                    <span class="font-mono">{{ formatTimeOnly(ev.createdAt) }}</span>
                  </div>
                  <p class="font-bold text-white leading-tight line-clamp-1">{{ ev.cheatingType }}</p>
                  <div v-if="ev.snapshotUrl" class="mt-2 w-full h-20 rounded-lg overflow-hidden bg-black border border-zinc-700">
                    <img :src="resolveMediaUrl(ev.snapshotUrl)" class="w-full h-full object-cover" alt="Thumb" />
                  </div>
                </div>
              </div>
            </div>

            <!-- Draggable Playhead Scrubber -->
            <div 
              class="absolute top-1/2 -translate-y-1/2 -translate-x-1/2 z-20 pointer-events-none"
              :style="{ left: `${currentProgressPercent}%` }"
            >
              <div class="w-5 h-5 rounded-full bg-zinc-950 border-2 border-white shadow-xl flex items-center justify-center">
                <div class="w-1.5 h-1.5 rounded-full bg-rose-500"></div>
              </div>
            </div>

          </div>

          <!-- Time Markers Legend -->
          <div class="flex items-center justify-between text-[11px] font-mono text-zinc-500 mt-2 px-1">
            <span>00:00</span>
            <span class="font-bold text-zinc-900">
              Điểm đang chọn: Phút thứ {{ currentScrubMinute }} ({{ currentProgressPercent.toFixed(1) }}%)
            </span>
            <span>{{ formatMinutes(timelineData.exam.durationMinutes) }}</span>
          </div>

        </div>

      </div>

      <!-- Timeline Player Controls & Filter Row -->
      <div class="bg-zinc-50 p-3.5 rounded-2xl border border-zinc-200 flex flex-wrap items-center justify-between gap-3">
        
        <!-- Left: Playback Controls -->
        <div class="flex items-center gap-2">
          <button 
            @click="togglePlay"
            class="px-3.5 py-1.5 rounded-xl font-bold text-xs flex items-center gap-1.5 transition-all cursor-pointer shadow-2xs"
            :class="isPlaying ? 'bg-rose-600 text-white' : 'bg-zinc-900 text-white hover:bg-zinc-800'"
          >
            <svg v-if="!isPlaying" class="w-3.5 h-3.5 fill-current" viewBox="0 0 24 24">
              <path d="M8 5v14l11-7z"/>
            </svg>
            <svg v-else class="w-3.5 h-3.5 fill-current" viewBox="0 0 24 24">
              <path d="M6 19h4V5H6v14zm8-14v14h4V5h-4z"/>
            </svg>
            {{ isPlaying ? 'Tạm dừng tua' : 'Tua tự động ca thi' }}
          </button>

          <!-- Speed Selector -->
          <div class="inline-flex rounded-lg border border-zinc-200 bg-white p-0.5 text-xs font-semibold">
            <button 
              v-for="speed in [1, 2, 5]" 
              :key="speed"
              @click="playbackSpeed = speed"
              class="px-2 py-1 rounded-md transition-colors cursor-pointer"
              :class="playbackSpeed === speed ? 'bg-zinc-900 text-white' : 'text-zinc-600 hover:text-zinc-900'"
            >
              {{ speed }}x
            </button>
          </div>

          <!-- Step Buttons -->
          <button 
            @click="jumpPrevEvent" 
            :disabled="timelineData.timelineEvents.length === 0"
            class="p-1.5 bg-white border border-zinc-200 rounded-lg text-zinc-700 hover:bg-zinc-100 disabled:opacity-40 cursor-pointer"
            title="Đến vi phạm trước"
          >
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
            </svg>
          </button>

          <button 
            @click="jumpNextEvent" 
            :disabled="timelineData.timelineEvents.length === 0"
            class="p-1.5 bg-white border border-zinc-200 rounded-lg text-zinc-700 hover:bg-zinc-100 disabled:opacity-40 cursor-pointer"
            title="Đến vi phạm tiếp theo"
          >
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
            </svg>
          </button>
        </div>

        <!-- Right: Event Type Legend -->
        <div class="flex items-center gap-3 text-xs font-medium text-zinc-600">
          <span class="inline-flex items-center gap-1.5">
            <span class="w-2.5 h-2.5 rounded-full bg-rose-600"></span> Khuôn mặt AI
          </span>
          <span class="inline-flex items-center gap-1.5">
            <span class="w-2.5 h-2.5 rounded-full bg-amber-500"></span> Chuyển Tab/Cửa sổ
          </span>
          <span class="inline-flex items-center gap-1.5">
            <span class="w-2.5 h-2.5 rounded-full bg-[var(--color-accent)]"></span> Âm thanh lạ
          </span>
        </div>

      </div>

      <!-- Active Event Inspector Card -->
      <div v-if="activeEvent" class="bg-zinc-950 text-white rounded-2xl p-5 border border-zinc-800 shadow-md">
        <div class="flex flex-col md:flex-row items-center gap-5">
          
          <!-- Event Snapshot -->
          <div class="w-full md:w-56 h-36 rounded-xl overflow-hidden bg-black border border-zinc-800 shrink-0 relative flex items-center justify-center">
            <img 
              v-if="activeEvent.snapshotUrl" 
              :src="resolveMediaUrl(activeEvent.snapshotUrl)" 
              class="w-full h-full object-contain" 
              alt="Snapshot"
            />
            <div v-else class="text-zinc-500 text-xs flex flex-col items-center">
              <svg class="w-6 h-6 mb-1 text-zinc-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L28 20" />
              </svg>
              Không có ảnh chụp
            </div>
            <span class="absolute top-2 left-2 px-2 py-0.5 rounded text-[10px] font-mono font-bold bg-black/75 text-white border border-white/20">
              Sự vụ #{{ activeEvent.id }}
            </span>
          </div>

          <!-- Event Details -->
          <div class="flex-1 min-w-0 space-y-2">
            <div class="flex items-center gap-2 flex-wrap">
              <span class="px-2.5 py-0.5 rounded-md text-xs font-bold" :class="getActiveEventBadgeClass(activeEvent)">
                {{ activeEvent.cheatingType }}
              </span>
              <span class="text-xs text-zinc-400 font-mono">
                Xảy ra lúc: {{ formatDateTime(activeEvent.createdAt) }} &bull; Phút thứ {{ activeEvent.relativeMinutes }}' ({{ activeEvent.progressPercent }}% ca thi)
              </span>
            </div>

            <p class="text-xs text-zinc-300 leading-relaxed">
              Thời điểm này AI phát hiện dấu hiệu vi phạm quy chế. Giám thị có thể so khớp khuôn mặt với hồ sơ điểm danh ban đầu để xác định có gian lận hoặc thi hộ hay không.
            </p>

            <div class="pt-2 flex items-center gap-2.5 flex-wrap">
              <button 
                @click="$emit('openForensic', activeEvent)" 
                class="px-4 py-2 bg-white text-zinc-950 font-bold text-xs rounded-xl hover:bg-zinc-200 transition-colors flex items-center gap-1.5 cursor-pointer"
              >
                <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                </svg>
                Đối soát 3 ảnh chi tiết
              </button>

              <router-link 
                :to="'/teacher/incident-report/' + timelineData.sessionId"
                class="px-4 py-2 bg-zinc-800 hover:bg-zinc-700 text-zinc-200 font-bold text-xs rounded-xl transition-colors flex items-center gap-1.5"
              >
                <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
                In biên bản A4
              </router-link>
            </div>
          </div>

        </div>
      </div>

    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, watch } from 'vue'
import api, { resolveMediaUrl } from '../api/axios'

const props = defineProps<{
  sessionId: number
}>()

defineEmits<{
  (e: 'openForensic', event: any): void
  (e: 'close'): void
}>()

const loading = ref(false)
const error = ref<string | null>(null)
const timelineData = ref<any | null>(null)
const activeEvent = ref<any | null>(null)
const hoveredBin = ref<any | null>(null)

// Playhead Scrubbing & Playback
const currentProgressPercent = ref(0)
const isPlaying = ref(false)
const playbackSpeed = ref<number>(2)
let playInterval: any = null
const railRef = ref<HTMLElement | null>(null)

const loadData = async () => {
  if (!props.sessionId) return
  loading.value = true
  error.value = null
  try {
    const res = await api.get(`/CheatingLog/session/${props.sessionId}/timeline`)
    timelineData.value = res.data
    if (timelineData.value.timelineEvents?.length > 0) {
      activeEvent.value = timelineData.value.timelineEvents[0]
      currentProgressPercent.value = activeEvent.value.progressPercent || 0
    } else {
      currentProgressPercent.value = 0
    }
  } catch (err: any) {
    error.value = err.response?.data?.message || 'Không thể tải dữ liệu dòng thời gian ca thi.'
  } finally {
    loading.value = false
  }
}

watch(() => props.sessionId, () => {
  stopPlay()
  loadData()
})

onMounted(() => {
  loadData()
})

onUnmounted(() => {
  stopPlay()
})

// Helpers
const currentScrubMinute = computed(() => {
  if (!timelineData.value) return '0.0'
  const duration = timelineData.value.exam.durationMinutes || 60
  return ((currentProgressPercent.value / 100) * duration).toFixed(1)
})

const criTitle = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'Nguy cơ cao (CRI Cao)'
  if (cri >= 25) return 'Mức độ cảnh báo (CRI Trung bình)'
  return 'Mức độ an toàn (CRI Thấp)'
})

const criTextColorClass = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'text-rose-600'
  if (cri >= 25) return 'text-amber-600'
  return 'text-emerald-600'
})

const criRingColorClass = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'text-rose-600'
  if (cri >= 25) return 'text-amber-500'
  return 'text-emerald-500'
})

const criCardBorderClass = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'border-rose-200 bg-rose-50/40'
  if (cri >= 25) return 'border-amber-200 bg-amber-50/40'
  return 'border-emerald-200 bg-emerald-50/40'
})

const recommendationBoxClass = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'bg-rose-50 border-rose-200 text-rose-800'
  if (cri >= 25) return 'bg-amber-50 border-amber-200 text-amber-800'
  return 'bg-emerald-50 border-emerald-200 text-emerald-800'
})

const statusBadgeClass = computed(() => {
  const status = timelineData.value?.session?.status
  if (status === 'Banned') return 'bg-rose-100 text-rose-800'
  if (status === 'Submitted') return 'bg-[var(--color-accent-soft)] text-[var(--color-accent)]'
  return 'bg-emerald-100 text-emerald-800'
})

const statusText = computed(() => {
  const status = timelineData.value?.session?.status
  if (status === 'Banned') return 'Đình chỉ'
  if (status === 'Submitted') return 'Đã nộp bài'
  return 'Đang thi'
})

const getBinBg = (bin: any) => {
  if (bin.count >= 3) return 'bg-rose-500 hover:bg-rose-600 shadow-xs'
  if (bin.count >= 1) return 'bg-amber-400 hover:bg-amber-500 shadow-2xs'
  return 'bg-zinc-100 hover:bg-zinc-200'
}

const getMarkerColor = (ev: any) => {
  if (ev.severity === 'critical') return 'bg-rose-600'
  if (ev.severity === 'warning') return 'bg-amber-500'
  return 'bg-[var(--color-accent)]'
}

const getActiveEventBadgeClass = (ev: any) => {
  if (ev.severity === 'critical') return 'bg-rose-500 text-white'
  if (ev.severity === 'warning') return 'bg-amber-500 text-zinc-900'
  return 'bg-[var(--color-accent)] text-white'
}

const formatMinutes = (mins: number) => {
  return `${mins}:00`
}

const formatDateTime = (dateStr: string) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', second: '2-digit' })
}

const formatTimeOnly = (dateStr: string) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', second: '2-digit' })
}

// Interactive Scrubbing
const handleRailClick = (e: MouseEvent) => {
  if (!railRef.value) return
  const rect = railRef.value.getBoundingClientRect()
  const clickX = e.clientX - rect.left
  const percent = Math.min(Math.max((clickX / rect.width) * 100, 0), 100)
  currentProgressPercent.value = percent
  syncActiveEventToProgress()
}

const selectEvent = (ev: any) => {
  activeEvent.value = ev
  currentProgressPercent.value = ev.progressPercent || 0
}

const syncActiveEventToProgress = () => {
  if (!timelineData.value?.timelineEvents?.length) return
  const events = timelineData.value.timelineEvents
  // Find event closest to currentProgressPercent
  let closest = events[0]
  let minDiff = Math.abs(closest.progressPercent - currentProgressPercent.value)
  for (let i = 1; i < events.length; i++) {
    const diff = Math.abs(events[i].progressPercent - currentProgressPercent.value)
    if (diff < minDiff) {
      minDiff = diff
      closest = events[i]
    }
  }
  activeEvent.value = closest
}

// Playback Controls
const togglePlay = () => {
  if (isPlaying.value) {
    stopPlay()
  } else {
    startPlay()
  }
}

const startPlay = () => {
  isPlaying.value = true
  if (currentProgressPercent.value >= 99) {
    currentProgressPercent.value = 0
  }
  playInterval = setInterval(() => {
    currentProgressPercent.value += 0.5 * playbackSpeed.value
    syncActiveEventToProgress()
    if (currentProgressPercent.value >= 100) {
      currentProgressPercent.value = 100
      stopPlay()
    }
  }, 100)
}

const stopPlay = () => {
  isPlaying.value = false
  if (playInterval) {
    clearInterval(playInterval)
    playInterval = null
  }
}

const jumpPrevEvent = () => {
  if (!timelineData.value?.timelineEvents?.length) return
  const events = timelineData.value.timelineEvents
  const curIndex = events.findIndex((e: any) => e.id === activeEvent.value?.id)
  if (curIndex > 0) {
    selectEvent(events[curIndex - 1])
  } else {
    selectEvent(events[events.length - 1])
  }
}

const jumpNextEvent = () => {
  if (!timelineData.value?.timelineEvents?.length) return
  const events = timelineData.value.timelineEvents
  const curIndex = events.findIndex((e: any) => e.id === activeEvent.value?.id)
  if (curIndex >= 0 && curIndex < events.length - 1) {
    selectEvent(events[curIndex + 1])
  } else {
    selectEvent(events[0])
  }
}
</script>
