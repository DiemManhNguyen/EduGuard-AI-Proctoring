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
      <linearGradient :id="`eg-bg-${uid}`" x1="4" y1="2" x2="36" y2="38" gradientUnits="userSpaceOnUse">
        <stop offset="0%" :stop-color="variant === 'slate' ? '#1E293B' : '#2563EB'" />
        <stop offset="52%" :stop-color="variant === 'slate' ? '#0F172A' : '#1D4ED8'" />
        <stop offset="100%" :stop-color="variant === 'slate' ? '#090F1D' : '#172554'" />
      </linearGradient>
      <linearGradient :id="`eg-rim-${uid}`" x1="20" y1="0" x2="20" y2="40" gradientUnits="userSpaceOnUse">
        <stop offset="0%" stop-color="#FFFFFF" stop-opacity="0.34" />
        <stop offset="100%" stop-color="#FFFFFF" stop-opacity="0.04" />
      </linearGradient>
    </defs>

    <!-- Precision Squircle Tile -->
    <rect width="40" height="40" rx="10" :fill="`url(#eg-bg-${uid})`" />
    <rect
      x="0.625"
      y="0.625"
      width="38.75"
      height="38.75"
      rx="9.375"
      :stroke="`url(#eg-rim-${uid})`"
      stroke-width="1.25"
    />

    <!-- Left Wing: Open Academic Book Page curving into Protective Shield -->
    <path
      d="M9.4 10.9C9.4 9.95 10.35 9.33 11.22 9.67L18.8 12.6V32.2C13.1 30.15 9.4 26.35 9.4 20.65V10.9Z"
      fill="#FFFFFF"
    />

    <!-- Right Upper Wing: Folded Academic Page Facet -->
    <path
      d="M30.6 10.9C30.6 9.95 29.65 9.33 28.78 9.67L21.2 12.6V21.1L30.6 17.5V10.9Z"
      fill="#DBEAFE"
    />

    <!-- Right Lower Wing: Guard Shield Facet (parallel precision cut) -->
    <path
      d="M21.2 23.7L30.6 20.1V20.65C30.6 26.35 26.9 30.15 21.2 32.2V23.7Z"
      fill="#60A5FA"
    />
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
    size: 36,
    variant: 'primary'
  }
)

const uid = ++nextBrandMarkId
</script>
