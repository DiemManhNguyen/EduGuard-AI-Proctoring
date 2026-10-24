import { defineStore } from 'pinia';
import { ref } from 'vue';
import api from '../api/axios';

// Chuẩn hóa tên Role để tránh lỗi hoa/thường hoặc khoảng trắng
export const normalizeRole = (r: string | null | undefined): string => {
    if (!r) return '';
    const clean = r.trim().toLowerCase();
    if (clean === 'teacher') return 'Teacher';
    if (clean === 'student') return 'Student';
    if (clean === 'admin') return 'Admin';
    return r.trim();
};

// Trích xuất Role chuẩn xác trực tiếp từ Payload của JWT Token
export const decodeRoleFromJwt = (jwtToken: string): string => {
    try {
        if (!jwtToken) return '';
        const parts = jwtToken.split('.');
        if (parts.length !== 3) return '';
        const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(
            atob(base64)
                .split('')
                .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
                .join('')
        );
        const payload = JSON.parse(jsonPayload);
        return (
            payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
            payload['role'] ||
            payload['Role'] ||
            ''
        );
    } catch {
        return '';
    }
};

// Trích xuất UserId chuẩn xác từ Payload của JWT Token
export const decodeUserIdFromJwt = (jwtToken: string): number => {
    try {
        if (!jwtToken) return 0;
        const parts = jwtToken.split('.');
        if (parts.length !== 3) return 0;
        const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(
            atob(base64)
                .split('')
                .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
                .join('')
        );
        const payload = JSON.parse(jsonPayload);
        const id = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
                   payload['nameid'] ||
                   payload['sub'] ||
                   0;
        return Number(id) || 0;
    } catch {
        return 0;
    }
};

// Kiểm tra token có bị hết hạn hay không
export const isTokenExpired = (jwtToken: string): boolean => {
    try {
        if (!jwtToken) return true;
        const parts = jwtToken.split('.');
        if (parts.length !== 3) return true;
        const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(
            atob(base64)
                .split('')
                .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
                .join('')
        );
        const payload = JSON.parse(jsonPayload);
        if (!payload.exp) return false;
        return (Date.now() / 1000) >= payload.exp;
    } catch {
        return true;
    }
};

const getStoredItem = (key: string): string => {
    return sessionStorage.getItem(key) || localStorage.getItem(key) || '';
};

export const useAuthStore = defineStore('auth', () => {
    const rawStoredToken = getStoredItem('token');
    const isExpired = isTokenExpired(rawStoredToken);

    if (isExpired && rawStoredToken) {
        sessionStorage.removeItem('token');
        sessionStorage.removeItem('fullName');
        sessionStorage.removeItem('role');
        sessionStorage.removeItem('avatarUrl');

        localStorage.removeItem('token');
        localStorage.removeItem('fullName');
        localStorage.removeItem('role');
        localStorage.removeItem('avatarUrl');
    }

    const token = ref(isExpired ? '' : rawStoredToken);
    const fullName = ref(isExpired ? '' : getStoredItem('fullName'));
    const avatarUrl = ref(isExpired ? '' : getStoredItem('avatarUrl'));
    const userId = ref<number>(isExpired ? 0 : decodeUserIdFromJwt(token.value));
    
    // Ưu tiên đọc role từ token để đảm bảo tính toàn vẹn 100%
    const tokenRole = isExpired ? '' : decodeRoleFromJwt(token.value);
    const storedRole = isExpired ? '' : getStoredItem('role');
    const role = ref(normalizeRole(tokenRole || storedRole));

    // Đồng bộ ngay sang sessionStorage của tab này nếu tab chưa có phiên riêng
    if (token.value && !sessionStorage.getItem('token')) {
        sessionStorage.setItem('token', token.value);
        if (fullName.value) sessionStorage.setItem('fullName', fullName.value);
        if (role.value) sessionStorage.setItem('role', role.value);
        if (avatarUrl.value) sessionStorage.setItem('avatarUrl', avatarUrl.value);
    }

    const login = async (username: string, password: string) => {
        const res = await api.post('/Auth/login', { username, password });
        const rawToken = res.data.token || res.data.Token || '';
        const rawFullName = res.data.fullName || res.data.FullName || '';
        const rawAvatarUrl = res.data.avatarUrl || res.data.AvatarUrl || '';
        let rawRole = res.data.role || res.data.Role || '';

        if (!rawRole && rawToken) {
            rawRole = decodeRoleFromJwt(rawToken);
        }

        token.value = rawToken;
        fullName.value = rawFullName;
        role.value = normalizeRole(rawRole);
        userId.value = decodeUserIdFromJwt(rawToken);
        avatarUrl.value = rawAvatarUrl;
        
        // Lưu đồng thời vào sessionStorage (cô lập phiên riêng từng tab khi F5)
        // và localStorage (lưu phiên khi mở lại tab)
        sessionStorage.setItem('token', token.value);
        sessionStorage.setItem('fullName', fullName.value);
        sessionStorage.setItem('role', role.value);
        sessionStorage.setItem('avatarUrl', avatarUrl.value);

        localStorage.setItem('token', token.value);
        localStorage.setItem('fullName', fullName.value);
        localStorage.setItem('role', role.value);
        localStorage.setItem('avatarUrl', avatarUrl.value);
    };

    const logout = () => {
        token.value = '';
        fullName.value = '';
        role.value = '';
        userId.value = 0;
        avatarUrl.value = '';

        sessionStorage.removeItem('token');
        sessionStorage.removeItem('fullName');
        sessionStorage.removeItem('role');
        sessionStorage.removeItem('avatarUrl');

        localStorage.removeItem('token');
        localStorage.removeItem('fullName');
        localStorage.removeItem('role');
        localStorage.removeItem('avatarUrl');
    };

    return { token, fullName, role, userId, avatarUrl, login, logout };
});
