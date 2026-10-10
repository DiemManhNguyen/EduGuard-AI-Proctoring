import { createRouter, createWebHistory } from 'vue-router';
import Login from '../views/Login.vue';
import Register from '../views/Register.vue';
import TeacherDashboard from '../views/TeacherDashboard.vue';
import StudentDashboard from '../views/StudentDashboard.vue';
import ExamTaking from '../views/ExamTaking.vue';
import ExamBuilder from '../views/ExamBuilder.vue';
import { useAuthStore } from '../stores/auth';

const routes = [
    { path: '/', redirect: '/login' },
    { path: '/login', component: Login },
    { path: '/register', component: Register },
    { path: '/teacher', component: TeacherDashboard, meta: { requiresAuth: true, role: 'Teacher' } },
    { path: '/teacher/create-exam', component: ExamBuilder, meta: { requiresAuth: true, role: 'Teacher' } },
    { path: '/student', component: StudentDashboard, meta: { requiresAuth: true, role: 'Student' } },
    { path: '/exam/:id', component: ExamTaking, meta: { requiresAuth: true, role: 'Student' } }
];

const router = createRouter({
    history: createWebHistory(),
    routes
});

// Chặn truy cập nếu chưa đăng nhập hoặc sai Role
router.beforeEach((to, from, next) => {
    const auth = useAuthStore();
    if (to.meta.requiresAuth && !auth.token) {
        next('/login');
    } else if (to.meta.requiresAuth && to.meta.role !== auth.role && to.meta.role !== 'Admin') {
        next(auth.role === 'Teacher' ? '/teacher' : '/student');
    } else {
        next();
    }
});

export default router;
