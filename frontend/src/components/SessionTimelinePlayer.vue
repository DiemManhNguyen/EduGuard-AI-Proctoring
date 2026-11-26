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
              <span class="inline-flex items-center whitespace-nowrap text-xs px-2 py-0.5 rounded-md font-bold" :class="statusBadgeClass">
                Ca #{{ timelineData.sessionId }} &bull; {{ statusText }}
              </span>
            </div>
            <p class="text-xs text-zinc-500 mt-1">
              Đề thi: <strong class="text-zinc-700">{{ timelineData.exam.title }}</strong> &bull; Thời lượng quy định: {{ timelineData.exam.durationMinutes }} phút
            </p>
          </div>
        </div>

        <!-- Right: Summary Status Card (không hiển thị điểm số gây rối) -->
        <div class="flex items-center gap-3 bg-zinc-50 border rounded-2xl p-3 sm:px-4" :class="criCardBorderClass">
          <div class="w-3 h-3 rounded-full shrink-0" :class="timelineData.cri >= 55 ? 'bg-rose-600' : (timelineData.cri >= 25 ? 'bg-amber-500' : 'bg-emerald-500')"></div>
          <div>
            <div class="flex items-center gap-1.5">
              <span class="text-xs font-black uppercase tracking-wider" :class="criTextColorClass">
                {{ criTitle }}
              </span>
              <span v-if="timelineData.hasClusteredViolations" class="inline-flex items-center px-1.5 py-0.5 rounded text-[10px] font-bold bg-rose-100 text-rose-700">
                Dồn dập
              </span>
            </div>
            <p class="text-[11px] text-zinc-600 font-medium leading-tight mt-0.5 max-w-[280px]">
              {{ timelineData.stats.total }} sự vụ: {{ timelineData.stats.faceViolations }} Khuôn mặt · {{ timelineData.stats.tabViolations }} Tab/Màn hình · {{ timelineData.stats.softWarnings ?? timelineData.stats.audioViolations }} Cảnh báo mềm
            </p>
          </div>
        </div>

      </div>

      <!-- Active Event Inspector Card (Đặt lên trên cùng để thấy ngay bằng chứng không cần cuộn) -->
      <div v-if="activeEvent" class="bg-zinc-950 text-white rounded-2xl p-4 sm:p-5 border border-zinc-800 shadow-md">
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
              {{ activeEventIndex + 1 }}/{{ timelineData.timelineEvents.length }}
            </span>
          </div>

          <!-- Event Details -->
          <div class="flex-1 min-w-0 space-y-2">
            <div class="flex items-center gap-2 flex-wrap">
              <span class="px-2.5 py-0.5 rounded-md text-xs font-bold" :class="getActiveEventBadgeClass(activeEvent)">
                {{ activeEvent.cheatingType }}
              </span>
              <span class="text-xs text-zinc-400 font-mono">
                {{ formatDateTime(activeEvent.createdAt) }} &bull; Phút thứ {{ activeEvent.relativeMinutes }}'
              </span>
            </div>

            <div class="pt-2 flex items-center gap-2 flex-wrap">
              <button
                @click="jumpPrevEvent"
                :disabled="timelineData.timelineEvents.length <= 1"
                class="px-3 py-1.5 bg-zinc-800 hover:bg-zinc-700 disabled:opacity-40 text-zinc-200 font-bold text-xs rounded-xl cursor-pointer"
              >
                &larr; Trước
              </button>
              <button
                @click="jumpNextEvent"
                :disabled="timelineData.timelineEvents.length <= 1"
                class="px-3 py-1.5 bg-zinc-800 hover:bg-zinc-700 disabled:opacity-40 text-zinc-200 font-bold text-xs rounded-xl cursor-pointer"
              >
                Sau &rarr;
              </button>
              <button 
                @click="$emit('openForensic', activeEvent)" 
                class="px-3.5 py-1.5 bg-white text-zinc-950 font-bold text-xs rounded-xl hover:bg-zinc-200 transition-colors flex items-center gap-1.5 cursor-pointer"
              >
                Đối soát 3 ảnh
              </button>
              <router-link 
                :to="'/teacher/incident-report/' + timelineData.sessionId"
                class="px-3.5 py-1.5 bg-zinc-800 hover:bg-zinc-700 text-zinc-200 font-bold text-xs rounded-xl transition-colors"
              >
                Biên bản A4
              </router-link>
              <button
                type="button"
                @click="$emit('dismissEvent', activeEvent.id)"
                class="px-3 py-1.5 bg-zinc-900 hover:bg-rose-950 text-rose-300 border border-rose-500/30 font-bold text-xs rounded-xl transition-colors cursor-pointer"
              >
                Bỏ qua
              </button>
            </div>
          </div>

        </div>
      </div>

      <!-- Compact Event Distribution Strip -->
      <div class="space-y-2.5">
        <div class="flex items-center justify-between text-xs text-zinc-500">
          <span class="font-bold uppercase tracking-wider">Mốc sự vụ trong ca thi</span>
          <span class="font-mono">00:00 &rarr; {{ formatMinutes(timelineData.exam.durationMinutes) }}</span>
        </div>

        <div class="relative pt-4 pb-1">
          <div 
            ref="railRef"
            @click="handleRailClick"
            class="h-2.5 bg-zinc-100 border border-zinc-200 rounded-full relative cursor-pointer overflow-visible"
          >
            <div 
              v-for="ev in timelineData.timelineEvents" 
              :key="ev.id"
              @click.stop="selectEvent(ev)"
              class="absolute top-1/2 -translate-y-1/2 -translate-x-1/2 z-10 cursor-pointer group"
              :style="{ left: `${ev.progressPercent}%` }"
            >
              <div 
                class="w-3.5 h-3.5 rounded-full border-2 border-white shadow-sm transition-transform group-hover:scale-125"
                :class="[
                  getMarkerColor(ev),
                  activeEvent?.id === ev.id ? 'ring-2 ring-zinc-900 scale-125' : ''
                ]"
              ></div>
            </div>
          </div>
        </div>

        <div class="flex flex-wrap items-center gap-3 text-xs font-medium text-zinc-600">
          <span class="inline-flex items-center gap-1.5">
            <span class="w-2.5 h-2.5 rounded-full bg-rose-600"></span> Khuôn mặt AI
          </span>
          <span class="inline-flex items-center gap-1.5">
            <span class="w-2.5 h-2.5 rounded-full bg-amber-500"></span> Chuyển Tab
          </span>
          <span class="inline-flex items-center gap-1.5">
            <span class="w-2.5 h-2.5 rounded-full bg-[var(--color-accent)]"></span> Cảnh báo mềm
          </span>
        </div>
      </div>

    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import api, { resolveMediaUrl } from '../api/axios'

const props = defineProps<{
  sessionId: number
  refreshKey?: number
}>()

defineEmits<{
  (e: 'openForensic', event: any): void
  (e: 'dismissEvent', eventId: number): void
  (e: 'close'): void
}>()

const loading = ref(false)
const error = ref<string | null>(null)
const timelineData = ref<any | null>(null)
const activeEvent = ref<any | null>(null)

// Playhead Scrubbing
const currentProgressPercent = ref(0)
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

watch(() => [props.sessionId, props.refreshKey], () => {
  loadData()
})

onMounted(() => {
  loadData()
})

// Helpers
const activeEventIndex = computed(() => {
  if (!timelineData.value?.timelineEvents?.length || !activeEvent.value) return -1
  return timelineData.value.timelineEvents.findIndex((e: any) => e.id === activeEvent.value.id)
})

const criTitle = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'Mức độ: Nghiêm trọng'
  if (cri >= 25) return 'Mức độ: Cần xem xét'
  return 'Mức độ: Lưu ý nhẹ'
})

const criTextColorClass = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'text-rose-600'
  if (cri >= 25) return 'text-amber-600'
  return 'text-emerald-600'
})

const criCardBorderClass = computed(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'border-rose-200 bg-rose-50/40'
  if (cri >= 25) return 'border-amber-200 bg-amber-50/40'
  return 'border-emerald-200 bg-emerald-50/40'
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
