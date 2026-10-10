<template>
  <div class="min-h-screen flex items-center justify-center bg-zinc-50 font-sans p-4 selection:bg-zinc-200">
    <div class="bg-white p-10 rounded-2xl shadow-sm border border-zinc-200 w-full max-w-md">
      <div class="mb-8">
        <h1 class="text-2xl font-bold tracking-tight text-zinc-900 mb-1">Đăng nhập hệ thống</h1>
        <p class="text-zinc-500 text-sm">Hệ thống Giám sát thi trực tuyến tích hợp AI</p>
      </div>
      
      <form @submit.prevent="login" class="space-y-5">
        <div>
          <label class="block font-medium text-zinc-700 text-sm mb-2">Tên đăng nhập</label>
          <input v-model="username" type="text" required class="w-full border border-zinc-200 p-3 rounded-lg focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors" placeholder="Nhập username...">
        </div>
        <div>
          <label class="block font-medium text-zinc-700 text-sm mb-2">Mật khẩu</label>
          <input v-model="password" type="password" required class="w-full border border-zinc-200 p-3 rounded-lg focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors" placeholder="••••••••">
        </div>
        
        <button type="submit" class="w-full bg-zinc-900 text-white font-semibold py-3 rounded-lg hover:bg-zinc-800 transition-colors mt-2">
          Đăng nhập
        </button>
      </form>
      
      <p class="mt-6 text-center text-sm text-zinc-500">
        Chưa có tài khoản? 
        <router-link to="/register" class="text-zinc-900 font-semibold hover:underline">Đăng ký ngay</router-link>
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'

const username = ref('')
const password = ref('')
const router = useRouter()
const auth = useAuthStore()
const toast = useToast()

const login = async () => {
  try {
    await auth.login(username.value, password.value)
    toast.success(`Xin chào, ${auth.user?.fullName}!`)
    
    if (auth.user?.role === 'Teacher') router.push('/teacher')
    else router.push('/student')
  } catch (error) {
    toast.error('Sai tài khoản hoặc mật khẩu!')
  }
}
</script>
