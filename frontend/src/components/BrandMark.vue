<template>
  <svg
    :width="size"
    :height="size"
    viewBox="0 0 40 40"
    fill="none"
    xmlns="http://www.w3.org/2000/svg"
    aria-hidden="true"
  >
    <defs>
      <linearGradient :id="`eg-ant-blue-${uid}`" x1="6" y1="4" x2="34" y2="36" gradientUnits="userSpaceOnUse">
        <stop offset="0%" stop-color="#4096ff" />
        <stop offset="55%" stop-color="#1677ff" />
        <stop offset="100%" stop-color="#0958d9" />
      </linearGradient>
      <linearGradient :id="`eg-ant-coral-${uid}`" x1="16" y1="16" x2="25" y2="26" gradientUnits="userSpaceOnUse">
        <stop offset="0%" stop-color="#ff7875" />
        <stop offset="100%" stop-color="#f5222d" />
      </linearGradient>
    </defs>

    <!-- Open-Right Geometric Shield (Ant Design signature open-frame geometry) -->
    <path
      d="M32.4 12.6L21.3 5.2C20.5 4.7 19.5 4.7 18.7 5.2L7.2 11.4C6.4 11.8 6 12.6 6 13.5V21.2C6 28.6 11.8 33.4 19.2 35.8C19.7 36 20.3 36 20.8 35.8C26.4 33.9 31.1 30.2 33 24.8"
      :stroke="`url(#eg-ant-blue-${uid})`"
      stroke-width="4.4"
      stroke-linecap="round"
      stroke-linejoin="round"
    />

    <!-- Inner Academic Chevron Crest (Edu) -->
    <path
      d="M13.6 16.4L20 12.7L26.4 16.4"
      stroke="#69b1ff"
      stroke-width="2.8"
      stroke-linecap="round"
      stroke-linejoin="round"
    />

    <!-- Signature Ant Design Coral-Red Optical Core (AI Proctoring Lens) -->
    <circle cx="20" cy="21.3" r="4.5" :fill="`url(#eg-ant-coral-${uid})`" />
  </svg>
</template>

<script lang="ts">
let nextBrandMarkId = 0
</script>

<script setup lang="ts">
withDefaults(
  defineProps<{
    size?: number | string
    variant?: 'primary' | 'slate'
  }>(),
  {
    size: 32,
    variant: 'primary'
  }
)

const uid = ++nextBrandMarkId
</script>
