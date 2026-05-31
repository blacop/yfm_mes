<script setup lang="ts">
const model = defineModel<'active' | 'inactive' | 'all'>({ default: 'active' })
</script>

<template>
  <div class="status-tabs">
    <el-button
      :type="model === 'active' ? 'warning' : ''"
      :plain="model !== 'active'"
      @click="model = 'active'"
    >在用</el-button>
    <el-button
      :type="model === 'inactive' ? 'warning' : ''"
      :plain="model !== 'inactive'"
      @click="model = 'inactive'"
    >停用</el-button>
    <el-button
      :type="model === 'all' ? 'warning' : ''"
      :plain="model !== 'all'"
      @click="model = 'all'"
    >所有</el-button>
  </div>
</template>

<style scoped>
.status-tabs { display: flex; gap: 4px; padding: 8px 0; }
</style>
