<template>
  <div ref="rootRef" class="relative inline-block" :class="block ? 'w-full' : ''">
    <button
      type="button"
      :disabled="disabled"
      :aria-label="ariaLabel"
      @click="toggleOpen"
      class="w-full flex items-center justify-between gap-2 border transition-all cursor-pointer disabled:opacity-55 disabled:cursor-not-allowed text-left"
      :class="[
        sizeClasses,
        isOpen
          ? 'bg-white border-zinc-900 ring-2 ring-zinc-900/10 text-zinc-900'
          : 'bg-zinc-50 hover:bg-white border-zinc-200 text-zinc-800'
      ]"
    >
      <span class="truncate">{{ selectedLabel }}</span>
      <svg
        aria-hidden="true"
        class="w-3.5 h-3.5 text-zinc-500 transition-transform duration-150 shrink-0"
        :class="{ 'rotate-180': isOpen }"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        stroke-width="2"
        stroke-linecap="round"
        stroke-linejoin="round"
      >
        <polyline points="6 9 12 15 18 9" />
      </svg>
    </button>

    <div
      v-if="isOpen"
      class="absolute mt-1.5 min-w-full w-max max-w-[300px] bg-white rounded-2xl border border-zinc-200 shadow-xl z-50 overflow-hidden"
      :class="align === 'right' ? 'right-0' : 'left-0'"
    >
      <div v-if="showSearch" class="p-2 border-b border-zinc-100 bg-zinc-50/70">
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Tìm nhanh..."
          class="w-full px-2.5 py-1.5 bg-white border border-zinc-200 rounded-lg text-xs text-zinc-900 outline-none focus:border-zinc-900"
        />
      </div>

      <div class="max-h-60 overflow-y-auto p-1.5 space-y-0.5">
        <button
          v-for="opt in filteredOptions"
          :key="String(opt.value)"
          type="button"
          @click="selectOption(opt.value)"
          class="w-full px-3 py-2 rounded-xl text-left text-xs sm:text-sm flex items-center justify-between gap-3 transition-colors cursor-pointer"
          :class="isSelected(opt.value) ? 'bg-zinc-900 text-white font-bold' : 'text-zinc-800 hover:bg-zinc-100 font-medium'"
        >
          <span class="truncate">{{ opt.label }}</span>
          <svg
            v-if="isSelected(opt.value)"
            aria-hidden="true"
            class="w-3.5 h-3.5 shrink-0"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2.5"
            stroke-linecap="round"
            stroke-linejoin="round"
          >
            <polyline points="20 6 9 17 4 12" />
          </svg>
        </button>

        <div v-if="filteredOptions.length === 0" class="py-3 px-3 text-center text-xs text-zinc-400">
          Không tìm thấy mục phù hợp
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'

export interface SelectOption {
  value: string | number | null
  label: string
}

const props = withDefaults(
  defineProps<{
    modelValue: string | number | null | undefined
    options: SelectOption[]
    placeholder?: string
    disabled?: boolean
    block?: boolean
    size?: 'xs' | 'sm' | 'md'
    align?: 'left' | 'right'
    searchable?: boolean
    ariaLabel?: string
  }>(),
  {
    placeholder: 'Chọn...',
    disabled: false,
    block: true,
    size: 'md',
    align: 'left',
    searchable: undefined,
    ariaLabel: undefined
  }
)

const emit = defineEmits<{
  (e: 'update:modelValue', value: any): void
  (e: 'change', value: any): void
}>()

const isOpen = ref(false)
const searchQuery = ref('')
const rootRef = ref<HTMLElement | null>(null)

const sizeClasses = computed(() => {
  if (props.size === 'xs') return 'px-2.5 py-1.5 rounded-xl text-xs font-semibold'
  if (props.size === 'sm') return 'px-3 py-2 rounded-xl text-xs font-semibold'
  return 'px-3.5 py-2.5 rounded-xl text-sm font-semibold'
})

const showSearch = computed(() => {
  if (typeof props.searchable === 'boolean') return props.searchable
  return props.options.length > 5
})

const isSelected = (val: string | number | null) => {
  return props.modelValue === val
}

const selectedLabel = computed(() => {
  const found = props.options.find(o => o.value === props.modelValue)
  return found ? found.label : props.placeholder
})

const filteredOptions = computed(() => {
  const q = searchQuery.value.trim().toLowerCase()
  if (!q) return props.options
  return props.options.filter(o => o.label.toLowerCase().includes(q))
})

const toggleOpen = () => {
  if (props.disabled) return
  isOpen.value = !isOpen.value
  if (!isOpen.value) {
    searchQuery.value = ''
  }
}

const selectOption = (val: string | number | null) => {
  emit('update:modelValue', val)
  emit('change', val)
  isOpen.value = false
  searchQuery.value = ''
}

const handleDocumentClick = (e: MouseEvent) => {
  if (isOpen.value && rootRef.value && !rootRef.value.contains(e.target as Node)) {
    isOpen.value = false
    searchQuery.value = ''
  }
}

const handleKeyDown = (e: KeyboardEvent) => {
  if (e.key === 'Escape' && isOpen.value) {
    isOpen.value = false
    searchQuery.value = ''
  }
}

onMounted(() => {
  document.addEventListener('click', handleDocumentClick)
  document.addEventListener('keydown', handleKeyDown)
})

onUnmounted(() => {
  document.removeEventListener('click', handleDocumentClick)
  document.removeEventListener('keydown', handleKeyDown)
})
</script>
