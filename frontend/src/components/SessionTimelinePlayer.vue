<template>
  <a-card :bordered="true" :body-style="{ padding: '20px' }" class="rounded-xl shadow-xs">
    <!-- Trạng thái đang tải -->
    <div v-if="loading" class="py-14 flex flex-col items-center justify-center gap-3">
      <a-spin size="large" />
      <p class="text-xs font-medium text-zinc-500">
        Đang đồng bộ dòng thời gian và tính toán chỉ số rủi ro...
      </p>
    </div>

    <!-- Trạng thái lỗi -->
    <a-result
      v-else-if="error"
      status="warning"
      :title="error"
    >
      <template #extra>
        <a-button type="primary" @click="loadData">
          <template #icon><ReloadOutlined /></template>
          Thử lại
        </a-button>
      </template>
    </a-result>

    <!-- Nội dung dòng thời gian -->
    <div v-else-if="timelineData" class="space-y-5">
      <!-- Phần đầu: Thông tin thí sinh & Mức độ rủi ro CRI -->
      <div class="flex flex-col lg:flex-row lg:items-center justify-between gap-4 pb-4 border-b border-zinc-100">
        <!-- Trái: Thông tin thí sinh -->
        <div class="flex items-center gap-3.5 min-w-0">
          <a-avatar
            :size="48"
            shape="square"
            :src="timelineData.student.checkinSnapshotUrl ? resolveMediaUrl(timelineData.student.checkinSnapshotUrl) : (timelineData.student.avatarUrl ? resolveMediaUrl(timelineData.student.avatarUrl) : undefined)"
            class="shrink-0 rounded-xl border border-zinc-200 bg-zinc-100 text-zinc-800 font-bold"
          >
            {{ timelineData.student.fullName?.charAt(0) || 'T' }}
          </a-avatar>

          <div class="min-w-0">
            <div class="flex items-center gap-2 flex-wrap">
              <h3 class="text-base font-bold text-zinc-900 m-0">{{ timelineData.student.fullName }}</h3>
              <a-tag v-if="timelineData.student.username" class="font-mono m-0">
                MSSV: {{ timelineData.student.username }}
              </a-tag>
              <a-tag :color="statusTagColor" class="m-0 font-semibold">
                Ca #{{ timelineData.sessionId }} · {{ statusText }}
              </a-tag>
            </div>
            <p class="text-xs text-zinc-500 mt-1 mb-0">
              Đề thi: <strong class="text-zinc-700">{{ timelineData.exam.title }}</strong> · Thời lượng quy định: {{ timelineData.exam.durationMinutes }} phút
            </p>
          </div>
        </div>

        <!-- Phải: Thẻ tóm tắt mức độ rủi ro -->
        <div
          class="flex items-center gap-3 border rounded-xl px-4 py-2.5 shrink-0"
          :class="criCardBorderClass"
        >
          <a-badge :status="criBadgeStatus" />
          <div>
            <div class="flex items-center gap-2">
              <span class="text-xs font-bold uppercase tracking-wide" :class="criTextColorClass">
                {{ criTitle }}
              </span>
              <a-tag v-if="timelineData.hasClusteredViolations" color="error" class="m-0 text-[11px]">
                Dồn dập
              </a-tag>
            </div>
            <p class="text-[11px] text-zinc-600 font-medium leading-tight mt-0.5 mb-0 max-w-[280px]">
              {{ timelineData.stats.total }} sự vụ: {{ timelineData.stats.faceViolations }} Khuôn mặt · {{ timelineData.stats.tabViolations }} Chuyển thẻ/Màn hình · {{ timelineData.stats.softWarnings ?? timelineData.stats.audioViolations }} Cảnh báo mềm
            </p>
          </div>
        </div>
      </div>

      <!-- Khung xem chi tiết sự vụ đang chọn -->
      <div v-if="activeEvent" class="bg-zinc-950 text-white rounded-xl p-4 sm:p-5 border border-zinc-800">
        <div class="flex flex-col md:flex-row items-center gap-5">
          <!-- Ảnh chụp sự vụ -->
          <div class="w-full md:w-56 h-36 rounded-lg overflow-hidden bg-black border border-zinc-800 shrink-0 relative flex items-center justify-center">
            <img
              v-if="activeEvent.snapshotUrl"
              :src="resolveMediaUrl(activeEvent.snapshotUrl)"
              class="w-full h-full object-contain"
              alt="Ảnh chụp sự vụ"
            />
            <div v-else class="text-zinc-500 text-xs flex flex-col items-center gap-1">
              <CameraOutlined class="text-lg text-zinc-600" />
              <span>Không có ảnh chụp</span>
            </div>
            <span class="absolute top-2 left-2 px-2 py-0.5 rounded text-[10px] font-mono font-bold bg-black/75 text-white border border-white/20">
              {{ activeEventIndex + 1 }}/{{ timelineData.timelineEvents.length }}
            </span>
          </div>

          <!-- Thông tin & thao tác sự vụ -->
          <div class="flex-1 min-w-0 space-y-3 w-full">
            <div class="flex items-center gap-2 flex-wrap">
              <a-tag :color="getActiveEventTagColor(activeEvent)" class="m-0 font-semibold">
                {{ activeEvent.cheatingType }}
              </a-tag>
              <span class="text-xs text-zinc-400 font-mono">
                {{ formatDateTime(activeEvent.createdAt) }} · Phút thứ {{ activeEvent.relativeMinutes }}'
              </span>
            </div>

            <a-space wrap :size="8">
              <a-button
                size="small"
                :disabled="timelineData.timelineEvents.length <= 1"
                @click="jumpPrevEvent"
              >
                <template #icon><LeftOutlined /></template>
                Trước
              </a-button>
              <a-button
                size="small"
                :disabled="timelineData.timelineEvents.length <= 1"
                @click="jumpNextEvent"
              >
                Sau
                <template #icon><RightOutlined /></template>
              </a-button>
              <a-button
                type="primary"
                size="small"
                @click="$emit('openForensic', activeEvent)"
              >
                <template #icon><EyeOutlined /></template>
                Đối soát 3 ảnh
              </a-button>
              <router-link :to="'/teacher/incident-report/' + timelineData.sessionId">
                <a-button size="small">
                  <template #icon><FileTextOutlined /></template>
                  Biên bản A4
                </a-button>
              </router-link>
              <a-button
                danger
                size="small"
                @click="$emit('dismissEvent', activeEvent.id)"
              >
                <template #icon><DeleteOutlined /></template>
                Bỏ qua
              </a-button>
            </a-space>
          </div>
        </div>
      </div>

      <!-- Thanh nhiệt phân bố 12 đoạn (CRI Heatmap) & Thanh tua mốc sự vụ -->
      <div class="space-y-3">
        <div class="flex items-center justify-between text-xs text-zinc-500">
          <span class="font-bold uppercase tracking-wider text-zinc-700">Mốc sự vụ trong ca thi</span>
          <span class="font-mono">00:00 → {{ formatMinutes(timelineData.exam.durationMinutes) }}</span>
        </div>

        <!-- 12-segment CRI heatmap bar (hiển thị mật độ sự vụ theo 12 phân đoạn thời gian) -->
        <div v-if="heatmapSegments.length > 0" class="grid grid-cols-12 gap-1">
          <a-tooltip
            v-for="(seg, idx) in heatmapSegments"
            :key="'seg-' + idx"
            :title="`Phân đoạn ${idx + 1}/12: ${seg.count} sự vụ`"
          >
            <div
              class="h-2 rounded-sm transition-colors cursor-pointer"
              :class="seg.barClass"
              @click="selectSegment(idx)"
            />
          </a-tooltip>
        </div>

        <!-- Thanh tua tương tác với các chấm mốc sự vụ -->
        <div class="relative pt-3 pb-1">
          <div
            ref="railRef"
            @click="handleRailClick"
            class="h-2.5 bg-zinc-100 border border-zinc-200 rounded-full relative cursor-pointer overflow-visible"
          >
            <a-tooltip
              v-for="ev in timelineData.timelineEvents"
              :key="ev.id"
              :title="`${ev.cheatingType} — Phút ${ev.relativeMinutes}' (${formatDateTime(ev.createdAt)})`"
            >
              <div
                @click.stop="selectEvent(ev)"
                class="absolute top-1/2 -translate-y-1/2 -translate-x-1/2 z-10 cursor-pointer group"
                :style="{ left: `${ev.progressPercent}%` }"
              >
                <div
                  class="w-3.5 h-3.5 rounded-full border-2 border-white shadow-sm transition-transform group-hover:scale-125"
                  :class="[
                    getMarkerColor(ev),
                    activeEvent?.id === ev.id ? 'ring-2 ring-blue-600 scale-125' : ''
                  ]"
                ></div>
              </div>
            </a-tooltip>
          </div>
        </div>

        <a-space wrap :size="16" class="text-xs text-zinc-600">
          <a-badge color="#e11d48" text="Khuôn mặt AI" />
          <a-badge color="#f59e0b" text="Chuyển thẻ / Màn hình" />
          <a-badge color="#1677ff" text="Cảnh báo mềm" />
        </a-space>
      </div>
    </div>
  </a-card>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import {
  ReloadOutlined,
  CameraOutlined,
  LeftOutlined,
  RightOutlined,
  EyeOutlined,
  FileTextOutlined,
  DeleteOutlined
} from '@ant-design/icons-vue'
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

// Thanh tua vị trí hiện tại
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
      activeEvent.value = null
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

// Hỗ trợ hiển thị 12 phân đoạn nhiệt mật độ vi phạm
const heatmapSegments = computed(() => {
  const events = timelineData.value?.timelineEvents || []
  const buckets = Array.from({ length: 12 }, () => ({ count: 0, hasCritical: false }))
  for (const ev of events) {
    const pct = Math.min(Math.max(Number(ev.progressPercent) || 0, 0), 99.9)
    const idx = Math.floor((pct / 100) * 12)
    buckets[idx].count++
    if (ev.severity === 'critical') buckets[idx].hasCritical = true
  }
  return buckets.map((b) => {
    let barClass = 'bg-zinc-100 hover:bg-zinc-200'
    if (b.count > 0) {
      if (b.hasCritical || b.count >= 3) {
        barClass = 'bg-rose-500 hover:bg-rose-600'
      } else if (b.count === 2) {
        barClass = 'bg-amber-400 hover:bg-amber-500'
      } else {
        barClass = 'bg-blue-400 hover:bg-blue-500'
      }
    }
    return { ...b, barClass }
  })
})

const selectSegment = (segIndex: number) => {
  const centerPercent = ((segIndex + 0.5) / 12) * 100
  currentProgressPercent.value = centerPercent
  syncActiveEventToProgress()
}

// Hàm phụ trợ trạng thái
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

const criBadgeStatus = computed<'error' | 'warning' | 'success'>(() => {
  const cri = timelineData.value?.cri || 0
  if (cri >= 55) return 'error'
  if (cri >= 25) return 'warning'
  return 'success'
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

const statusTagColor = computed(() => {
  const status = timelineData.value?.session?.status
  if (status === 'Banned') return 'error'
  if (status === 'Submitted') return 'blue'
  return 'success'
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
  return 'bg-blue-500'
}

const getActiveEventTagColor = (ev: any) => {
  if (ev.severity === 'critical') return 'error'
  if (ev.severity === 'warning') return 'warning'
  return 'processing'
}

const formatMinutes = (mins: number) => {
  return `${mins}:00`
}

const formatDateTime = (dateStr: string) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', second: '2-digit' })
}

// Tua tương tác trên thanh thời gian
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
