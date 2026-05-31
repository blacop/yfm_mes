<script setup lang="ts">
import { useTabsStore } from '@/stores/tabs'

const emit = defineEmits<{ change: [name: string] }>()
const tabs = useTabsStore()

function handleTabClick(name: string) {
  tabs.active = name
  emit('change', name)
}

function handleClose(name: string) {
  const prevName = tabs.active
  tabs.close(name)
  if (prevName === name) emit('change', tabs.active)
}
</script>

<template>
  <div class="tabs-bar">
    <el-tabs
      v-model="tabs.active"
      type="card"
      @tab-click="(tab: any) => handleTabClick(tab.paneName)"
      @tab-remove="handleClose"
    >
      <el-tab-pane
        v-for="tab in tabs.tabs"
        :key="tab.name"
        :label="tab.title"
        :name="tab.name"
        :closable="tab.closable !== false"
      />
    </el-tabs>
  </div>
</template>

<style scoped>
.tabs-bar {
  background: #fff;
  border-bottom: 1px solid #e4e7ed;
  padding: 0 8px;
  flex-shrink: 0;
}
.tabs-bar :deep(.el-tabs__header) { margin: 0; }
.tabs-bar :deep(.el-tabs__item.is-active) { color: #f97316; border-bottom-color: #f97316; }
</style>
