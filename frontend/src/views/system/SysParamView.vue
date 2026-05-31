<script setup lang="ts">
import { ref } from 'vue'

const activeTab = ref('import')
const tabs = [
  { name: 'import', label: '导入' },
  { name: 'sms', label: '短信' },
  { name: 'cache', label: '缓存' },
  { name: 'plan', label: '计划' },
  { name: 'task', label: '任务' },
  { name: 'datetime', label: '日期时间格式' },
  { name: 'log', label: '日志' },
  { name: 'approval', label: '审批流' },
  { name: 'network', label: '网络' },
  { name: 'account', label: '账号' },
]
</script>

<template>
  <div class="sys-param-view">
    <div class="toolbar">
      <el-button icon="DocumentChecked" plain>保存</el-button>
      <el-button icon="Refresh" plain>刷新</el-button>
    </div>
    <div class="content">
      <el-tabs v-model="activeTab" type="card">
        <el-tab-pane v-for="t in tabs" :key="t.name" :label="t.label" :name="t.name">
          <div class="param-panel">
            <el-form label-width="160px" label-position="left">
              <template v-if="t.name === 'import'">
                <el-form-item label="默认模板格式">
                  <el-select placeholder="" style="width:100%" />
                </el-form-item>
                <el-form-item label="最大导入文件大小(兆)">
                  <el-input-number :min="1" :max="500" />
                </el-form-item>
              </template>
              <template v-else>
                <el-empty description="功能建设中" :image-size="80" />
              </template>
            </el-form>
          </div>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<style scoped>
.sys-param-view { height: 100%; display: flex; flex-direction: column; background: #fff; border-radius: 4px; }
.toolbar { padding: 8px 12px; border-bottom: 1px solid #e4e7ed; display: flex; gap: 8px; }
.content { flex: 1; padding: 12px; overflow: auto; }
.param-panel { padding: 16px 0; max-width: 600px; }
</style>
