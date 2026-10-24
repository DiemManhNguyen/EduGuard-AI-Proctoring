import { createRouter, createWebHistory } from 'vue-router';
import Login from '../views/Login.vue';
import Register from '../views/Register.vue';
import TeacherDashboard from '../views/TeacherDashboard.vue'
import TeacherCheatingLogs from '../views/TeacherCheatingLogs.vue';
import StudentDashboard from '../views/StudentDashboard.vue';
import ExamTaking from '../views/ExamTaking.vue';
import ExamBuilder from '../views/ExamBuilder.vue';
import { useAuthStore, normalizeRole } from '../stores/auth';

const routes = [
    {
      path: '/teacher/logs',
      name: 'TeacherCheatingLogs',
      component: TeacherCheatingLogs,
      meta: { requiresAuth: true, role: 'Teacher' }
    },
    { path: '/', component: () => import('../views/Landing.vue'), meta: { requiresAuth: false } },
    { path: '/login', component: Login },
    { path: '/register', component: Register },
    { path: '/teacher', component: TeacherDashboard, meta: { requiresAuth: true, role: 'Teacher' } },
    { path: '/teacher/create-exam', component: ExamBuilder, meta: { requiresAuth: true, role: 'Teacher' } },
    { path: '/teacher/exam/:id/live', component: () => import('../views/TeacherLiveMonitoring.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
    { path: '/teacher/exam/:id/leaderboard', component: () => import('../views/TeacherLeaderboard.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
    { path: '/teacher/incident-report/:sessionId', component: () => import('../views/TeacherIncidentReport.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
    { path: '/student', component: StudentDashboard, meta: { requiresAuth: true, role: 'Student' } },
    { path: '/exam/:id', component: ExamTaking, meta: { requiresAuth: true, role: 'Student' } },
    { path: '/exam-result/:id', component: () => import('../views/ExamResult.vue'), meta: { requiresAuth: true, role: 'Student' } },
    { path: '/profile', component: () => import('../views/Profile.vue'), meta: { requiresAuth: true } }
];

const router = createRouter({
    history: createWebHistory(),
    routes
});

// Chặn truy cập nếu chưa đăng nhập hoặc sai Role
router.beforeEach((to, _from, next) => {
    const auth = useAuthStore();
    const userRole = normalizeRole(auth.role);
    const targetRole = normalizeRole(to.meta.role as string);

    // 1. Tuyến đường yêu cầu đăng nhập
    if (to.meta.requiresAuth) {
        if (!auth.token || !userRole) {
            return next('/login');
        }

        // Kiểm tra đúng quyền (Admin được duyệt mọi trang)
        if (targetRole && userRole !== targetRole && userRole !== 'Admin') {
            if (userRole === 'Teacher') {
                return next('/teacher');
            } else if (userRole === 'Student') {
                return next('/student');
            } else {
                return next('/login');
            }
        }
    }

    // 2. Đã đăng nhập mà truy cập trang /login hoặc /register thì chuyển thẳng vào dashboard
    if ((to.path === '/login' || to.path === '/register') && auth.token && userRole) {
        if (userRole === 'Teacher') {
            return next('/teacher');
        } else if (userRole === 'Student') {
            return next('/student');
        }
    }

    next();
});

export default router;
