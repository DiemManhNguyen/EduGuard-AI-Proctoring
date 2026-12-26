import { createRouter, createWebHistory } from 'vue-router';
import { useAuthStore, normalizeRole } from '../stores/auth';

const routes = [
    { path: '/', name: 'Landing', component: () => import('../views/Landing.vue'), meta: { requiresAuth: false } },
    {
        path: '/',
        component: () => import('../components/AuthLayout.vue'),
        children: [
            { path: 'login', name: 'Login', component: () => import('../views/Login.vue') },
            { path: 'register', name: 'Register', component: () => import('../views/Register.vue') }
        ]
    },
    {
        path: '/',
        component: () => import('../components/MainLayout.vue'),
        children: [
            { path: 'teacher', name: 'TeacherDashboard', component: () => import('../views/TeacherDashboard.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'teacher/logs', name: 'TeacherCheatingLogs', component: () => import('../views/TeacherCheatingLogs.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'teacher/classes', name: 'TeacherClasses', component: () => import('../views/TeacherClasses.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'teacher/question-bank', name: 'TeacherQuestionBank', component: () => import('../views/TeacherQuestionBank.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'teacher/create-exam', name: 'ExamBuilder', component: () => import('../views/ExamBuilder.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'teacher/exam/:id/live', name: 'TeacherLiveMonitoring', component: () => import('../views/TeacherLiveMonitoring.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'teacher/exam/:id/leaderboard', name: 'TeacherLeaderboard', component: () => import('../views/TeacherLeaderboard.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'teacher/incident-report/:sessionId', name: 'TeacherIncidentReport', component: () => import('../views/TeacherIncidentReport.vue'), meta: { requiresAuth: true, role: 'Teacher' } },
            { path: 'student', name: 'StudentDashboard', component: () => import('../views/StudentDashboard.vue'), meta: { requiresAuth: true, role: 'Student' } },
            { path: 'exam-result/:id', name: 'ExamResult', component: () => import('../views/ExamResult.vue'), meta: { requiresAuth: true, role: 'Student' } },
            { path: 'admin/users', name: 'AdminUsers', component: () => import('../views/AdminUsers.vue'), meta: { requiresAuth: true, role: 'Admin' } },
            { path: 'profile', name: 'Profile', component: () => import('../views/Profile.vue'), meta: { requiresAuth: true } }
        ]
    },
    { path: '/exam/:id', name: 'ExamTaking', component: () => import('../views/ExamTaking.vue'), meta: { requiresAuth: true, role: 'Student' } },
    { path: '/:pathMatch(.*)*', name: 'NotFound', component: () => import('../views/NotFound.vue') }
];

const router = createRouter({
    history: createWebHistory(),
    routes,
    scrollBehavior(_to, _from, savedPosition) {
        if (savedPosition) return savedPosition;
        return { top: 0 };
    }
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
        if (userRole === 'Teacher' || userRole === 'Admin') {
            return next('/teacher');
        } else if (userRole === 'Student') {
            return next('/student');
        }
    }

    next();
});

export default router;
