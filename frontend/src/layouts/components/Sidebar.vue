<script setup lang="ts">
import { useRouter } from 'vue-router'
import { useTabsStore } from '@/stores/tabs'

const router = useRouter()
const tabs = useTabsStore()

const menus = [
  {
    title: '基础数据管理',
    icon: 'Grid',
    children: [
      {
        title: '组织信息',
        children: [
          { title: '部门管理', name: 'departments', path: '/basic/departments', icon: 'OfficeBuilding' },
          { title: '员工管理', name: 'employees', path: '/basic/employees', icon: 'User' },
        ],
      },
    ],
  },
  {
    title: '客商信息',
    icon: 'Connection',
    children: [
      {
        title: '客商管理',
        children: [
          { title: '客户管理', name: 'customers', path: '/commerce/customers', icon: 'ShoppingCart' },
          { title: '供应商管理', name: 'suppliers', path: '/commerce/suppliers', icon: 'Van' },
        ],
      },
    ],
  },
  { title: 'WMS仓储管理', icon: 'Box', children: [] },
  { title: '生产订单管理', icon: 'Document', children: [] },
  {
    title: 'MES制造执行',
    icon: 'Setting',
    badge: 4790,
    children: [
      {
        title: '流程卡管理',
        children: [
          { title: '流程卡列表(管道)', name: 'process-card-pipeline', path: '/mes/process-card/pipeline', icon: 'Tickets' },
          { title: '流程卡列表(阀门)', name: 'process-card-valve',    path: '/mes/process-card/valve',    icon: 'Tickets' },
        ],
      },
      {
        title: '生产报工',
        children: [
          { title: '生产工序报工', name: 'production-report', path: '/mes/production-report', icon: 'VideoPlay' },
        ],
      },
    ],
  },
  { title: 'QMS质量管理', icon: 'CircleCheck', badge: 3, children: [] },
  { title: 'TPM设备管理', icon: 'Tools', children: [] },
  { title: 'MMS模具管理', icon: 'Histogram', children: [] },
  { title: '业务报表管理', icon: 'DataLine', children: [] },
  { title: '看板中心', icon: 'Monitor', children: [] },
  {
    title: '开发工具',
    icon: 'Tools',
    children: [
      {
        title: 'AI 工具',
        children: [
          { title: 'AI 代码审查', name: 'code-review', path: '/tools/code-review', icon: 'MagicStick' },
        ],
      },
    ],
  },
]

function navigate(item: { name: string; path: string; title: string }) {
  tabs.open({ title: item.title, name: item.name, path: item.path })
  router.push(item.path)
}
</script>

<template>
  <div class="sidebar-wrap">
    <div class="logo">
      <span class="logo-text">有氟密集团</span>
    </div>
    <el-input placeholder="搜索" prefix-icon="Search" class="sidebar-search" />
    <el-scrollbar>
      <el-menu
        background-color="#1a1a2e"
        text-color="#c8c8d0"
        active-text-color="#f97316"
        :default-openeds="[]"
      >
        <template v-for="menu in menus" :key="menu.title">
          <el-sub-menu :index="menu.title">
            <template #title>
              <el-icon><component :is="menu.icon" /></el-icon>
              <span>{{ menu.title }}</span>
              <el-badge v-if="menu.badge" :value="menu.badge" class="menu-badge" />
            </template>
            <template v-for="group in menu.children" :key="group.title">
              <el-sub-menu v-if="group.children?.length" :index="group.title">
                <template #title>{{ group.title }}</template>
                <el-menu-item
                  v-for="item in group.children"
                  :key="item.name"
                  :index="item.name"
                  @click="navigate(item)"
                >
                  <el-icon><component :is="item.icon" /></el-icon>
                  {{ item.title }}
                </el-menu-item>
              </el-sub-menu>
            </template>
          </el-sub-menu>
        </template>
      </el-menu>
    </el-scrollbar>
  </div>
</template>

<style scoped>
.sidebar-wrap { height: 100%; display: flex; flex-direction: column; }
.logo {
  height: 56px; display: flex; align-items: center; justify-content: center;
  background: #c0392b; color: #fff; font-weight: bold; font-size: 15px; flex-shrink: 0;
}
.sidebar-search { padding: 8px; flex-shrink: 0; }
.sidebar-search :deep(.el-input__wrapper) { background: #2a2a3e; border: none; }
.sidebar-search :deep(.el-input__inner) { color: #c8c8d0; }
.menu-badge { margin-left: auto; }
</style>
