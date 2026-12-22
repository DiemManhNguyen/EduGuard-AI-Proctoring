<template>
  <a-select
    :value="internalValue"
    :options="mappedOptions"
    :placeholder="placeholder"
    :disabled="disabled"
    :size="antdSize"
    :show-search="showSearch"
    :filter-option="filterOption"
    :placement="align === 'right' ? 'bottomRight' : 'bottomLeft'"
    :dropdown-match-select-width="false"
    :aria-label="ariaLabel"
    not-found-content="Không tìm thấy mục phù hợp"
    :class="block ? 'w-full' : 'min-w-[140px]'"
    @change="handleChange"
  />
</template>

<script setup lang="ts">
import { computed } from 'vue'

export interface SelectOption {
  value: string | number | null
  label: string
}

const NULL_SENTINEL = '__EDUGUARD_NULL_OPTION__'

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
    ariaLabel: undefined,
  }
)

const emit = defineEmits<{
  (e: 'update:modelValue', value: any): void
  (e: 'change', value: any): void
}>()

const hasNullOption = computed(() => props.options.some(o => o.value === null))

const mappedOptions = computed(() =>
  props.options.map(o => ({
    label: o.label,
    value: o.value === null ? NULL_SENTINEL : o.value,
  }))
)

const internalValue = computed(() => {
  if (props.modelValue === null) {
    return hasNullOption.value ? NULL_SENTINEL : undefined
  }
  return props.modelValue
})

const antdSize = computed<'small' | 'middle'>(() => {
  if (props.size === 'xs' || props.size === 'sm') return 'small'
  return 'middle'
})

const showSearch = computed(() => {
  if (typeof props.searchable === 'boolean') return props.searchable
  return props.options.length > 5
})

const filterOption = (input: string, option: any) => {
  const label = String(option?.label ?? '').toLowerCase()
  return label.includes(input.trim().toLowerCase())
}

const handleChange = (val: any) => {
  const normalized = val === NULL_SENTINEL ? null : val
  emit('update:modelValue', normalized)
  emit('change', normalized)
}
</script>
