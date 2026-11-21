<script setup lang="ts">
import { AnimateUIProvider } from '@animate-ui/vue/provider';
</script>

<template>
  <AnimateUIProvider :tempo="1.0">
    <router-view></router-view>
  </AnimateUIProvider>
</template>

