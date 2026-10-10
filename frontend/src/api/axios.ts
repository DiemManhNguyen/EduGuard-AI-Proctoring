import axios from 'axios';

const api = axios.create({
    baseURL: 'http://localhost:5038/api', // Cổng Backend của bạn
});

// Interceptor: Tự động đính kèm Token vào Header của mọi request
api.interceptors.request.use(config => {
    const token = localStorage.getItem('token');
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

export default api;
