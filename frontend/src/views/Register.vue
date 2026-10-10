<template>
  <div class="min-h-screen flex items-center justify-center bg-zinc-50 font-sans p-4 selection:bg-zinc-200">
    <div class="bg-white p-10 rounded-2xl shadow-sm border border-zinc-200 w-full max-w-md">
      <div class="mb-8">
        <h1 class="text-2xl font-bold tracking-tight text-zinc-900 mb-1">Tạo tài khoản</h1>
        <p class="text-zinc-500 text-sm">Tham gia hệ thống Online Proctoring</p>
      </div>
      
      <form @submit.prevent="registerUser" class="space-y-5">
        <div>
          <label class="block font-medium text-zinc-700 text-sm mb-2">Họ và tên</label>
          <input v-model="form.fullName" type="text" required class="w-full border border-zinc-200 p-3 rounded-lg focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors" placeholder="Nguyễn Văn A">
        </div>
        <div>
          <label class="block font-medium text-zinc-700 text-sm mb-2">Tên đăng nhập</label>
          <input v-model="form.username" type="text" required class="w-full border border-zinc-200 p-3 rounded-lg focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors" placeholder="username123">
        </div>
        <div>
          <label class="block font-medium text-zinc-700 text-sm mb-2">Mật khẩu</label>
          <input v-model="form.password" type="password" required class="w-full border border-zinc-200 p-3 rounded-lg focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors" placeholder="••••••••">
        </div>
        <div>
          <label class="block font-medium text-zinc-700 text-sm mb-2">Vai trò</label>
          <select v-model="form.role" class="w-full border border-zinc-200 p-3 rounded-lg focus:outline-none focus:border-zinc-900 focus:ring-1 focus:ring-zinc-900 transition-colors bg-white">
            <option value="Student">Học sinh (Thí sinh)</option>
            <option value="Teacher">Giáo viên (Giám thị)</option>
          </select>
        </div>
        
        <button type="submit" class="w-full bg-zinc-900 text-white font-semibold py-3 rounded-lg hover:bg-zinc-800 transition-colors mt-2">
          Đăng ký
        </button>
      </form>
      
      <p class="mt-6 text-center text-sm text-zinc-500">
        Đã có tài khoản? 
        <router-link to="/login" class="text-zinc-900 font-semibold hover:underline">Đăng nhập</router-link>
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import api from '../api/axios'
import { useToast } from 'vue-toastification'

const form = ref({ username: '', password: '', fullName: '', role: 'Student' })
const router = useRouter()
const toast = useToast()

const registerUser = async () => {
  try {
    await api.post('/Auth/register', form.value)
    toast.success('Đăng ký thành công! Đang chuyển hướng...')
    setTimeout(() => router.push('/login'), 1500)
  } catch (error) {
    toast.error('Đăng ký thất bại. Tên đăng nhập có thể đã tồn tại.')
  }
}
</script>
