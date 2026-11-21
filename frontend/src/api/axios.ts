import axios from 'axios';

export const API_ORIGIN = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5038').replace(/\/+$/, '');

export const resolveMediaUrl = (url?: string | null): string => {
    if (!url) return '';
    if (/^(https?:|data:|blob:)/i.test(url)) return url;
    return `${API_ORIGIN}${url.startsWith('/') ? url : '/' + url}`;
};

const api = axios.create({
    baseURL: `${API_ORIGIN}/api`,
});

// Interceptor Request: Tự động đính kèm Token vào Header của mọi request
api.interceptors.request.use(config => {
    const token = sessionStorage.getItem('token') || localStorage.getItem('token');
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

// Interceptor Response: Tự động dọn dẹp và chuyển hướng khi Token hết hạn (401 Unauthorized)
api.interceptors.response.use(
    response => response,
    error => {
        if (error.response && error.response.status === 401) {
            // Xóa token và phiên làm việc đã hết hạn
            sessionStorage.removeItem('token');
            sessionStorage.removeItem('fullName');
            sessionStorage.removeItem('role');
            sessionStorage.removeItem('avatarUrl');

            localStorage.removeItem('token');
            localStorage.removeItem('fullName');
            localStorage.removeItem('role');
            localStorage.removeItem('avatarUrl');

            // Nếu không phải đang ở trang login, register hoặc trang chủ thì chuyển hướng
            const path = window.location.pathname;
            if (path !== '/login' && path !== '/register' && path !== '/') {
                window.location.href = '/login?expired=1';
            }
        }
        return Promise.reject(error);
    }
);

export default api;
