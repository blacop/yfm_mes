import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: () => import('@/views/LoginView.vue'),
      meta: { public: true },
    },
    {
      path: '/',
      component: () => import('@/layouts/MainLayout.vue'),
      children: [
        {
          path: '',
          name: 'home',
          component: () => import('@/views/HomeView.vue'),
          meta: { title: '首页' },
        },
        // 基础数据管理
        {
          path: 'basic/departments',
          name: 'departments',
          component: () => import('@/views/basic/DepartmentView.vue'),
          meta: { title: '部门管理', module: '基础数据管理' },
        },
        {
          path: 'basic/employees',
          name: 'employees',
          component: () => import('@/views/basic/EmployeeView.vue'),
          meta: { title: '员工管理', module: '基础数据管理' },
        },
        // 系统参数
        {
          path: 'system/params',
          name: 'sys-params',
          component: () => import('@/views/system/SysParamView.vue'),
          meta: { title: '系统参数', module: '系统' },
        },
        // 客商信息
        {
          path: 'commerce/customers',
          name: 'customers',
          component: () => import('@/views/commerce/CustomerView.vue'),
          meta: { title: '客户管理', module: '客商信息' },
        },
        {
          path: 'commerce/suppliers',
          name: 'suppliers',
          component: () => import('@/views/commerce/SupplierView.vue'),
          meta: { title: '供应商管理', module: '客商信息' },
        },
        // MES制造执行
        {
          path: 'mes/process-card/:type',
          name: 'process-card',
          component: () => import('@/views/mes/ProcessCardView.vue'),
          meta: { title: '流程卡列表', module: 'MES制造执行' },
        },
        {
          path: 'mes/production-report',
          name: 'production-report',
          component: () => import('@/views/mes/ProductionReportView.vue'),
          meta: { title: '生产工序报工', module: 'MES制造执行' },
        },
        // AI 工具
        {
          path: 'tools/code-review',
          name: 'code-review',
          component: () => import('@/views/tools/CodeReviewView.vue'),
          meta: { title: 'AI 代码审查', module: '开发工具' },
        },
      ],
    },
  ],
})

router.beforeEach((to) => {
  if (!to.meta.public) {
    const auth = useAuthStore()
    if (!auth.token) return '/login'
  }
})

export default router
