import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [
    vue(),
    tailwindcss(),
  ],
  server: {
    proxy: {
      '/avatars': 'http://localhost:5038',
      '/snapshots': 'http://localhost:5038',
      '/audio_evidence': 'http://localhost:5038',
    }
  }
})
