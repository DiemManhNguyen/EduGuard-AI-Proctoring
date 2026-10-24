<template>
  <div class="min-h-screen flex font-sans selection:bg-blue-100 bg-white">
    <!-- Left: Brand / Visual (Hidden on mobile) -->
    <div class="hidden lg:flex lg:w-1/2 bg-zinc-950 text-white p-12 flex-col justify-between relative overflow-hidden">
      <!-- Ambient light blobs -->
      <div class="absolute -top-[20%] -right-[10%] w-[70%] h-[70%] bg-blue-600/20 rounded-full blur-[120px] mix-blend-screen pointer-events-none"></div>
      <div class="absolute -bottom-[20%] -left-[10%] w-[70%] h-[70%] bg-blue-500/10 rounded-full blur-[120px] mix-blend-screen pointer-events-none"></div>
      
      <router-link to="/" class="relative z-10 flex items-center gap-3 font-black text-2xl tracking-tight text-white cursor-pointer group">
        <div class="w-10 h-10 rounded-xl bg-blue-600 flex items-center justify-center text-white shadow-md shadow-blue-500/25 group-hover:scale-105 transition-all">
          <svg class="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/>
            <path d="m9 12 2 2 4-4"/>
          </svg>
        </div>
        <span>EduGuard</span>
      </router-link>
      
      <div class="relative z-10">
        <div class="inline-flex items-center gap-2 px-3 py-1.5 rounded-full bg-blue-900/40 border border-blue-500/30 text-xs font-bold tracking-widest text-blue-200 uppercase mb-6 backdrop-blur-md">
          <span class="w-2 h-2 rounded-full bg-emerald-400 animate-pulse"></span>
          Bắt đầu miễn phí
        </div>
        <h2 class="text-4xl sm:text-5xl font-black mb-6 leading-[1.1] tracking-tight">Tham gia cùng <br/>Hàng ngàn Thí sinh</h2>
        <p class="text-zinc-400 text-base sm:text-lg max-w-md leading-relaxed">
          Đăng ký tài khoản ngay hôm nay để trải nghiệm hệ thống thi trực tuyến bảo mật thông minh hàng đầu.
        </p>
      </div>
      
      <div class="relative z-10 text-xs sm:text-sm font-medium text-zinc-500">
        © 2026-2027 Đồ án Tốt nghiệp EduGuard.
      </div>
    </div>

    <!-- Right: Register Form -->
    <div class="w-full lg:w-1/2 flex flex-col justify-center relative bg-white">
      <div class="w-full max-w-sm mx-auto px-6 mt-12 lg:mt-0">
        <router-link to="/" class="inline-flex items-center gap-1.5 text-sm font-semibold text-zinc-400 hover:text-blue-600 transition-colors mb-8 group">
          <svg class="w-4 h-4 group-hover:-translate-x-1 transition-transform" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" /></svg>
          Trở về Trang chủ
        </router-link>

        <div class="mb-8 text-center lg:text-left">
          <h1 class="text-2xl font-black tracking-tight text-zinc-900 mb-1.5">Đăng ký</h1>
          <p class="text-zinc-500 text-sm font-medium">Tạo tài khoản mới trong 30 giây</p>
        </div>
        
        <form @submit.prevent="register" class="space-y-3.5">
          <div>
            <label class="block font-bold text-zinc-800 text-xs uppercase tracking-wider mb-1.5">Họ và tên</label>
            <input 
              v-model="form.fullName" 
              type="text" 
              required 
              class="w-full border border-zinc-200 p-3 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all bg-zinc-50 hover:bg-white focus:bg-white text-zinc-900" 
              placeholder="Nguyễn Văn A"
            >
          </div>
          <div>
            <label class="block font-bold text-zinc-800 text-xs uppercase tracking-wider mb-1.5">Tên đăng nhập</label>
            <input 
              v-model="form.username" 
              type="text" 
              required 
              class="w-full border border-zinc-200 p-3 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all bg-zinc-50 hover:bg-white focus:bg-white text-zinc-900" 
              placeholder="Nhập username..."
            >
          </div>
          <div>
            <label class="block font-bold text-zinc-800 text-xs uppercase tracking-wider mb-1.5">Mật khẩu</label>
            <div class="relative">
              <input 
                v-model="form.password" 
                :type="showPassword ? 'text' : 'password'" 
                required 
                class="w-full border border-zinc-200 p-3 pr-11 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all bg-zinc-50 hover:bg-white focus:bg-white text-zinc-900" 
                placeholder="••••••••"
              >
              <button type="button" @click="showPassword = !showPassword" class="absolute right-3.5 top-1/2 -translate-y-1/2 text-zinc-400 hover:text-zinc-600 focus:outline-none transition-colors">
                <svg v-if="!showPassword" class="w-4.5 h-4.5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" /><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" /></svg>
                <svg v-else class="w-4.5 h-4.5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.542-7a9.978 9.978 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.29 3.29m0 0a9.953 9.953 0 015.71-2.29c4.478 0 8.268 2.943 9.542 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" /></svg>
              </button>
            </div>
          </div>
          <div>
            <label class="block font-bold text-zinc-800 text-xs uppercase tracking-wider mb-1.5">Vai trò</label>
            <select 
              v-model="form.role" 
              class="w-full border border-zinc-200 p-3 rounded-xl text-sm focus:outline-none focus:border-blue-600 focus:ring-2 focus:ring-blue-500/20 transition-all bg-zinc-50 hover:bg-white focus:bg-white text-zinc-900 font-medium cursor-pointer"
            >
              <option value="Student">Học sinh / Thí sinh</option>
              <option value="Teacher">Giáo viên / Giám thị</option>
            </select>
          </div>
          
          <button 
            type="submit" 
            class="w-full bg-blue-600 hover:bg-blue-700 text-white font-bold text-sm py-3 rounded-xl transition-all hover:scale-[1.01] active:scale-[0.98] shadow-md shadow-blue-600/20 mt-2 flex items-center justify-center gap-2 cursor-pointer"
          >
            <span>Đăng ký tài khoản</span>
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M14 5l7 7m0 0l-7 7m7-7H3" /></svg>
          </button>
        </form>
        
        <p class="mt-8 text-center text-zinc-500 font-medium text-sm">
          Đã có tài khoản? 
          <router-link to="/login" class="text-blue-600 font-bold hover:underline transition-all">Đăng nhập ngay</router-link>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import api from '../api/axios'
import { useToast } from 'vue-toastification'

const form = ref({ username: '', password: '', fullName: '', role: 'Student' })
const showPassword = ref(false)
const router = useRouter()
const toast = useToast()

const register = async () => {
  try {
    await api.post('/Auth/register', form.value)
    toast.success('Đăng ký thành công! Vui lòng đăng nhập.')
    router.push('/login')
  } catch (error: any) {
    if (error.response?.data) {
      toast.error(error.response.data)
    } else {
      toast.error('Đăng ký thất bại. Vui lòng thử lại.')
    }
  }
}
</script>
