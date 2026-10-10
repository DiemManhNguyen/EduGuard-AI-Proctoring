import { defineStore } from 'pinia';
import { ref } from 'vue';
import api from '../api/axios';

export const useAuthStore = defineStore('auth', () => {
    const token = ref(localStorage.getItem('token') || '');
    const fullName = ref(localStorage.getItem('fullName') || '');
    const role = ref(localStorage.getItem('role') || '');

    const login = async (username: string, password: string) => {
        const res = await api.post('/Auth/login', { username, password });
        token.value = res.data.token;
        fullName.value = res.data.fullName;
        role.value = res.data.role;
        
        localStorage.setItem('token', token.value);
        localStorage.setItem('fullName', fullName.value);
        localStorage.setItem('role', role.value);
    };

    const logout = () => {
        token.value = '';
        fullName.value = '';
        role.value = '';
        localStorage.removeItem('token');
        localStorage.removeItem('fullName');
        localStorage.removeItem('role');
    };

    return { token, fullName, role, login, logout };
});
