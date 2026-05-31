<script setup lang="ts">
defineProps<{
  /** 可见按钮列表，默认全部显示 */
  buttons?: ('add' | 'view' | 'search' | 'import' | 'delete' | 'enable' | 'disable' | 'audit' | 'reject' | 'refresh' | 'export')[]
}>()

const emit = defineEmits<{
  add: []
  view: []
  search: []
  import: []
  delete: []
  enable: []
  disable: []
  audit: []
  reject: []
  refresh: []
  export: []
}>()
</script>

<template>
  <div class="crud-toolbar">
    <el-button type="primary" plain icon="Plus" @click="emit('add')">新增</el-button>
    <el-button plain icon="View" @click="emit('view')">查看</el-button>
    <el-button plain icon="Filter" @click="emit('search')">查找</el-button>
    <el-button plain icon="Upload" @click="emit('import')">导入</el-button>
    <el-button plain icon="Delete" type="danger" @click="emit('delete')">删除</el-button>
    <el-divider direction="vertical" />
    <el-button plain icon="VideoPlay" @click="emit('enable')">启用</el-button>
    <el-button plain icon="VideoPause" @click="emit('disable')">停用</el-button>
    <el-divider direction="vertical" />
    <el-button plain icon="Select" @click="emit('audit')">审核</el-button>
    <el-button plain icon="RefreshLeft" @click="emit('reject')">弃审</el-button>
    <el-divider direction="vertical" />
    <el-button plain icon="Refresh" @click="emit('refresh')">刷新</el-button>
    <el-button plain icon="FullScreen">全屏</el-button>
    <el-button plain icon="CloseBold">关闭</el-button>
  </div>
</template>

<style scoped>
.crud-toolbar {
  padding: 8px 12px;
  background: #fff;
  border-bottom: 1px solid #e4e7ed;
  display: flex;
  align-items: center;
  gap: 4px;
  flex-wrap: wrap;
}
</style>
