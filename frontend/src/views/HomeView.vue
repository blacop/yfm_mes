<script setup lang="ts">
import { useTabsStore } from '@/stores/tabs'
import { useRouter } from 'vue-router'

const tabs = useTabsStore()
const router = useRouter()

const shortcuts = [
  { title: '系统参数', name: 'sys-params', path: '/system/params', icon: 'Setting' },
  { title: '部门管理', name: 'departments', path: '/basic/departments', icon: 'OfficeBuilding' },
  { title: '员工管理', name: 'employees', path: '/basic/employees', icon: 'User' },
]

function open(item: typeof shortcuts[0]) {
  tabs.open({ title: item.title, name: item.name, path: item.path })
  router.push(item.path)
}
</script>

<template>
  <div class="home">
    <el-card>
      <template #header>
        <div class="card-header">
          <span>常用功能</span>
          <el-icon><Setting /></el-icon>
        </div>
      </template>
      <div class="shortcuts">
        <div
          v-for="s in shortcuts"
          :key="s.name"
          class="shortcut-item"
          @click="open(s)"
        >
          <el-icon class="shortcut-icon"><component :is="s.icon" /></el-icon>
          <span>{{ s.title }}</span>
        </div>
        <div class="shortcut-item add">
          <el-icon><Plus /></el-icon>
          <span>添加</span>
        </div>
      </div>
    </el-card>
  </div>
</template>

<style scoped>
.home { padding: 12px; }
.card-header { display: flex; justify-content: space-between; align-items: center; }
.shortcuts { display: flex; flex-wrap: wrap; gap: 16px; }
.shortcut-item {
  width: 80px; height: 80px; display: flex; flex-direction: column;
  align-items: center; justify-content: center; gap: 6px;
  border: 1px solid #e4e7ed; border-radius: 8px; cursor: pointer;
  font-size: 12px; transition: all 0.2s;
}
.shortcut-item:hover { border-color: #f97316; color: #f97316; }
.shortcut-icon { font-size: 28px; color: #f97316; }
.shortcut-item.add { border-style: dashed; color: #909399; }
.shortcut-item.add:hover { border-color: #f97316; color: #f97316; }
</style>
