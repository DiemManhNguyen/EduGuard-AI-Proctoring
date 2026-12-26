<template>
  <div
    v-if="password || alwaysVisible"
    class="mt-2.5 rounded-lg border border-[#f0f0f0] bg-[#fafafa] px-3 py-2.5 flex flex-col gap-2"
  >
    <div class="flex items-center justify-between gap-2 text-xs">
      <span class="text-[#595959] font-medium">Độ mạnh mật khẩu</span>
      <span class="font-semibold" :style="{ color: result.strengthColor }">
        {{ result.strengthLabel }}
      </span>
    </div>

    <a-progress
      :percent="result.percent"
      :show-info="false"
      :stroke-color="result.strengthColor"
      :size="5"
      class="!m-0"
    />

    <div class="grid grid-cols-1 sm:grid-cols-2 gap-x-3 gap-y-1 text-xs pt-0.5">
      <div
        v-for="item in checklist"
        :key="item.key"
        class="flex items-center gap-1.5"
        :class="item.passed ? 'text-[#389e0d]' : 'text-[#8c8c8c]'"
      >
        <CheckCircleFilled v-if="item.passed" class="shrink-0 text-[12px]" style="color: #52c41a" />
        <CloseCircleOutlined v-else class="shrink-0 text-[12px]" style="color: #bfbfbf" />
        <span>{{ item.label }}</span>
      </div>
    </div>

    <div
      v-if="password && !result.noSpaces"
      class="text-xs text-[#ff4d4f] flex items-center gap-1.5"
    >
      <CloseCircleOutlined class="shrink-0 text-[12px]" />
      <span>Mật khẩu không được chứa khoảng trắng</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { CheckCircleFilled, CloseCircleOutlined } from '@ant-design/icons-vue'
import { evaluatePasswordPolicy } from '../utils/passwordPolicy'

const props = withDefaults(
  defineProps<{
    password: string
    alwaysVisible?: boolean
  }>(),
  {
    alwaysVisible: false
  }
)

const result = computed(() => evaluatePasswordPolicy(props.password))

const checklist = computed(() => [
  { key: 'len', label: 'Tối thiểu 8 ký tự', passed: result.value.minLength },
  { key: 'upper', label: 'Chữ cái viết hoa (A–Z)', passed: result.value.hasUpper },
  { key: 'lower', label: 'Chữ cái viết thường (a–z)', passed: result.value.hasLower },
  { key: 'num', label: 'Chữ số (0–9)', passed: result.value.hasNumber },
  { key: 'special', label: 'Ký tự đặc biệt (!@#$...)', passed: result.value.hasSpecial }
])
</script>
